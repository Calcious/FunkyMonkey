using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>What a place on the stage is measured from.</summary>
    public enum ShowAnchor
    {
        /// <summary>Where Funky will stand when the fight goes on.</summary>
        Home,
        /// <summary>The floor under the boss.</summary>
        Floor,
        /// <summary>The middle of the boss, wherever he hangs.</summary>
        Boss
    }

    /// <summary>A place on the stage. X points from Funky to the boss, so every show also works from the other side.</summary>
    public readonly struct ShowSpot
    {
        public readonly ShowAnchor Anchor;
        public readonly Vector2 Shift;
        public ShowSpot(ShowAnchor anchor, float x, float y) { Anchor = anchor; Shift = new Vector2(x, y); }
        public static ShowSpot Home(float x = 0f, float y = 0f) => new ShowSpot(ShowAnchor.Home, x, y);
        public static ShowSpot Floor(float x, float y = 0f) => new ShowSpot(ShowAnchor.Floor, x, y);
        public static ShowSpot Boss(float x, float y) => new ShowSpot(ShowAnchor.Boss, x, y);
    }

    /// <summary>The room a Remix Attack has in the arena, measured once when the show begins; the world stands still from then on.</summary>
    public readonly struct ShowStage
    {
        public const float Side = 0.5f, Head = 1.7f;   // Funky keeps this far from the edges

        public readonly Vector2 Home, Boss;
        public readonly float Way;                     // 1: the boss is to the right
        public readonly Rect Room;                     // free space; its lower edge is the floor

        public ShowStage(Vector2 home, Vector2 bossMiddle, float way, Rect room)
        {
            Home = home;
            Boss = bossMiddle;
            Way = way < 0f ? -1f : 1f;
            Room = room;
        }

        /// <summary>Spots at least this far to the side of the boss lie beyond the edge of the screen: he comes from there or leaves that way.</summary>
        public const float OffScreen = 12f;

        /// <summary>Where Funky may be: never outside the room. Home itself is always allowed, and so is beyond the edge of the screen.</summary>
        public Vector2 At(ShowSpot spot)
        {
            Vector2 raw = Raw(spot);
            return spot.Anchor == ShowAnchor.Home && spot.Shift == Vector2.zero || Mathf.Abs(spot.Shift.x) >= OffScreen ? raw : Keep(raw);
        }

        /// <summary>For pictures, which may reach behind walls and above the ceiling.</summary>
        public Vector2 Raw(ShowSpot spot)
        {
            Vector2 from = spot.Anchor == ShowAnchor.Home ? Home : spot.Anchor == ShowAnchor.Boss ? Boss : new Vector2(Boss.x, Room.yMin);
            return from + new Vector2(spot.Shift.x * Way, spot.Shift.y);
        }

        public Vector2 Keep(Vector2 at) => new Vector2(Axis(at.x, Room.xMin + Side, Room.xMax - Side), Axis(at.y, Room.yMin, Room.yMax - Head));

        private static float Axis(float v, float min, float max) => min > max ? (min + max) * 0.5f : Mathf.Clamp(v, min, max);
    }

    public enum ShowEase { Even, Rush, Settle, Smooth }
    public enum ShowLook { Boss, Away, Travel }

    /// <summary>Funky goes somewhere, or stays, with part of one of his clips stretched over the time.</summary>
    public sealed class ShowMove
    {
        public float At, Seconds, Arc, Turns;
        public string Clip;
        public float First, Last;      // shares of the clip
        public ShowSpot To;
        public ShowSpot? From;         // null: from where he is
        public ShowEase Ease;
        public ShowLook Look;
        public bool Ghosts, Hidden;
    }

    public enum ShowCueKind { Effect, Hit, Shake, Dim, Camera, Line, Streaks, Copy, Sound }

    /// <summary>Something happens at one moment of the show.</summary>
    public sealed class ShowCue
    {
        public float At, Seconds, Size = 1f, Angle, Amount;
        public ShowCueKind Kind;
        public string Name;            // effect or sound
        public ShowSpot Spot, End;
        public Vector2 Drift;          // units per second, x toward the boss
        public int Order;
        public bool Bright, OnFunky;
        /// <summary>It belongs to a place where Funky stands, so it stays inside the room as he does.</summary>
        public bool Kept;
        public Color? Tint;
    }

    public struct ShowPose
    {
        public Vector2 Position;
        public string Clip;
        public float Frame;            // share of the clip
        public float Facing, Angle;
        public bool Ghosts, Hidden;
    }

    /// <summary>
    /// The choreography of one Remix Attack in the arena, as data. RemixPerformance keeps its time, the presentation shows its cues.
    /// All timings and shares are provisional. Nothing in here deals damage: the shares of the hits are parts of the one blow at the end.
    /// </summary>
    public sealed class RemixShow
    {
        /// <summary>The short version, with scenes off: from the start to the strike, and after it.</summary>
        public const float ShortStrike = 0.45f, ShortRest = 0.4f;

        public readonly string Id;
        /// <summary>Seconds until the finisher goes off, and until the world moves again and the boss takes it.</summary>
        public readonly float Strike, Length;
        /// <summary>The short version begins here.</summary>
        public readonly float ShortFrom;
        public readonly Color Tint, Second, Shade;
        public readonly List<ShowMove> Moves = new List<ShowMove>();
        public readonly List<ShowCue> Cues = new List<ShowCue>();

        public RemixShow(string id, float strike, float length, float shortFrom, Color tint, Color second, Color shade)
        {
            Id = id; Strike = strike; Length = length; ShortFrom = shortFrom; Tint = tint; Second = second; Shade = shade;
        }

        /// <summary>The finisher itself: the bright picture at the strike.</summary>
        public ShowCue Finisher => Cues.Find(c => c.Kind == ShowCueKind.Effect && c.Bright && Mathf.Approximately(c.At, Strike));

        /// <summary>What the numbers on the way show, as a share of the whole blow. The rest belongs to the last one.</summary>
        public float SharesBefore(float from, float to)
        {
            float sum = 0f;
            foreach (ShowCue c in Cues) if (c.Kind == ShowCueKind.Hit && c.At >= from && c.At <= to) sum += c.Amount;
            return sum;
        }

        public ShowPose PoseAt(float time, in ShowStage stage)
        {
            int now = 0;
            for (int i = 0; i < Moves.Count; i++) if (Moves[i].At <= time) now = i;
            ShowMove m = Moves[now];
            Vector2 from = m.From.HasValue ? stage.At(m.From.Value) : now > 0 ? stage.At(Moves[now - 1].To) : stage.Home, to = stage.At(m.To);
            float t = Mathf.Clamp01((time - m.At) / Mathf.Max(0.01f, m.Seconds)), along = Eased(t, m.Ease);
            Vector2 at = Vector2.Lerp(from, to, along);
            // The arc bends less under a low ceiling; on the ground he never sinks.
            float room = Mathf.Max(0f, stage.Room.yMax - ShowStage.Head - at.y);
            at.y += m.Arc >= 0f ? Mathf.Min(room, 4f * m.Arc * t * (1f - t)) : -Mathf.Min(Mathf.Max(0f, at.y - stage.Room.yMin), -4f * m.Arc * t * (1f - t));
            float toBoss = Mathf.Abs(stage.Boss.x - at.x) > 0.3f ? Mathf.Sign(stage.Boss.x - at.x) : stage.Way;
            float travel = Mathf.Abs(to.x - from.x) > 0.05f ? Mathf.Sign(to.x - from.x) : stage.Way;
            float facing = m.Look == ShowLook.Boss ? toBoss : m.Look == ShowLook.Away ? -toBoss : travel;
            return new ShowPose
            {
                Position = at, Clip = m.Clip, Frame = Mathf.Lerp(m.First, m.Last, t), Facing = facing, Angle = -360f * m.Turns * along * facing,
                Ghosts = m.Ghosts && t < 1f, Hidden = m.Hidden && t < 1f
            };
        }

        private static float Eased(float t, ShowEase ease)
        {
            switch (ease)
            {
                case ShowEase.Rush: return t * t * t;
                case ShowEase.Settle: return 1f - (1f - t) * (1f - t) * (1f - t);
                case ShowEase.Smooth: return t * t * (3f - 2f * t);
                default: return t;
            }
        }

        // ---------------------------------------------------------------- writing a show

        internal RemixShow Move(float at, float seconds, string clip, float first, float last, ShowSpot to, ShowEase ease = ShowEase.Even, float arc = 0f, bool ghosts = false,
            ShowLook look = ShowLook.Boss, ShowSpot? from = null, float turns = 0f, bool hidden = false)
        {
            Moves.Add(new ShowMove { At = at, Seconds = seconds, Clip = clip, First = first, Last = last, To = to, Ease = ease, Arc = arc, Ghosts = ghosts, Look = look, From = from, Turns = turns, Hidden = hidden });
            return this;
        }

        /// <param name="size">Whole numbers keep the pixels square.</param>
        /// <param name="seconds">For pictures that loop: how long they stay.</param>
        internal RemixShow Fx(float at, string effect, ShowSpot where, int order, float size = 1f, float angle = 0f, float seconds = 0f, Vector2 drift = default, bool bright = false, Color? tint = null, bool onFunky = false, bool kept = false)
        {
            Cues.Add(new ShowCue { At = at, Kind = ShowCueKind.Effect, Name = effect, Spot = where, Order = order, Size = size, Angle = angle, Seconds = seconds, Drift = drift, Bright = bright, Tint = tint, OnFunky = onFunky, Kept = kept });
            return this;
        }

        internal RemixShow Hit(float at, float share, float x = 0f, float y = 0f) => Add(new ShowCue { At = at, Kind = ShowCueKind.Hit, Amount = share, Spot = ShowSpot.Boss(x, y) });
        internal RemixShow Shake(float at, float trauma) => Add(new ShowCue { At = at, Kind = ShowCueKind.Shake, Amount = trauma });
        internal RemixShow Dim(float at, float darkness, float seconds = 0.15f) => Add(new ShowCue { At = at, Kind = ShowCueKind.Dim, Amount = darkness, Seconds = seconds });
        /// <param name="zoom">1 is the usual view, 2 twice as near.</param>
        internal RemixShow Cam(float at, float seconds, ShowSpot focus, float zoom, float tilt = 0f) => Add(new ShowCue { At = at, Kind = ShowCueKind.Camera, Seconds = seconds, Spot = focus, Amount = zoom, Angle = tilt });
        internal RemixShow Line(float at, float seconds, ShowSpot from, ShowSpot to, float width) => Add(new ShowCue { At = at, Kind = ShowCueKind.Line, Seconds = seconds, Spot = from, End = to, Size = width });
        internal RemixShow Streaks(float at, float seconds, float angle = 0f) => Add(new ShowCue { At = at, Kind = ShowCueKind.Streaks, Seconds = seconds, Angle = angle });
        /// <summary>A picture of him stays behind until the strike.</summary>
        internal RemixShow Copy(float at, Color color) => Add(new ShowCue { At = at, Kind = ShowCueKind.Copy, Tint = color });
        internal RemixShow Say(float at, string sound) => Add(new ShowCue { At = at, Kind = ShowCueKind.Sound, Name = sound });

        private RemixShow Add(ShowCue cue) { Cues.Add(cue); return this; }
        internal RemixShow Done() { Cues.Sort((a, b) => a.At.CompareTo(b.At)); return this; }
    }
}
