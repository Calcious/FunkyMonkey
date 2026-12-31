using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Rendering.Universal;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    public enum EndingState { Dark, Record, Riff, Alone, Joining, Concert, LastPicture, Leaving }

    /// <summary>
    /// The last concert: Funky cuts the stolen record, plays alone, the eight join him one by one, the credits roll, and then the title
    /// screen. Everything after the first note is read off the song, see EndingSong. Progress was saved long before this scene.
    /// </summary>
    public class EndingDirector : MonoBehaviour
    {
        public const string SceneName = "Ending";
        /// <summary>Does a victory over this boss lead to the concert? Until it was heard or skipped once, every one over Mainstream Mantis does.</summary>
        public static bool Follows(string bossId) => bossId == BossIds.MainstreamMantis && !GameProgress.EndingSeen;
        /// <summary>Half the width that has to fit on every screen, in units.</summary>
        private const float HalfWidth = 10f, HalfHeight = 5.625f;
        private const float RiffBeats = 107f / 60f;

        [Header("Filled by EndingBuilder")]
        public Camera view;
        public EndingPlayer funky;
        public List<EndingPlayer> rivals = new List<EndingPlayer>();
        [Tooltip("Painted stage: gets dark and bright.")] public List<SpriteRenderer> scenery = new List<SpriteRenderer>();
        [Tooltip("Lamps and the mirror ball: never quite dark.")] public List<SpriteRenderer> lamps = new List<SpriteRenderer>();
        [Tooltip("Beams from the roof: only with the big light.")] public List<SpriteRenderer> beams = new List<SpriteRenderer>();
        public EndingConfetti confetti;
        [Tooltip("Dance on the beat.")] public List<LoopingStrip> crowd = new List<LoopingStrip>();
        public List<Light2D> lights = new List<Light2D>();
        public SpriteRenderer record, recordTop, recordBottom;
        public Sprite[] recordArrives, recordTurns;

        [Header("Before the song (seconds, provisional)")]
        public float lightAt = 0.8f;
        public float recordAt = 1.6f, cutAt = 3.4f, breakAfter = 0.12f;
        [Tooltip("From the break of the record to the first note. Its sound ends with his riff.")] public float riffSeconds = 3.5f;

        [Header("After it")]
        public float holdSeconds = 3f;
        public float skipSeconds = 1f, promptSeconds = 2.5f;

        public EndingState State { get; private set; } = EndingState.Dark;
        /// <summary>Seconds into the song. Negative before the first note.</summary>
        public float Song { get; private set; } = -1f;
        public float Beat => Song < 0f ? -1f : EndingSong.Beat(Song);
        /// <summary>Light on the painted stage, 0 to 1.</summary>
        public float Level { get; private set; }
        /// <summary>0 to 1 while a key is held.</summary>
        public float SkipShare { get; private set; }
        public EndingUi Ui { get; private set; }
        public EndingPause Pause { get; private set; }

        /// <summary>Tests run the show faster than the recording and turn this off.</summary>
        public bool FollowMusic { get; set; } = true;
        /// <summary>Is any key held down? Tests replace it.</summary>
        public Func<bool> Holding { get; set; } = AnyKey;

        private EndingPart idle, draw, groove, riff, slide, leap, bow;
        private float time, sinceState, prompt, musicAt = -1f, musicStill;
        private float[] lightBase;
        private bool armed, cheered, lastPicture, cheeredAgain;   // armed: no key is still held from the scene or the menu before
        private Vector3 topHome, bottomHome;

        // ---------------------------------------------------------------- setup

        private void Awake()
        {
            DressFunky();
            foreach (LoopingStrip strip in crowd) strip.enabled = false;
            lightBase = new float[lights.Count];
            for (int i = 0; i < lights.Count; i++) lightBase[i] = lights[i].intensity;
            topHome = recordTop.transform.position;
            bottomHome = recordBottom.transform.position;
            recordTop.sprite = Half(true);
            recordBottom.sprite = Half(false);
            record.enabled = recordTop.enabled = recordBottom.enabled = false;
            Ui = gameObject.AddComponent<EndingUi>();
            Pause = gameObject.AddComponent<EndingPause>();
            Pause.Show = this;
            Light(0f, 0f);
            Fit();
        }

        private void Start() => Cursor.visible = false;

        /// <summary>The record cut across: the same picture twice, so nothing new has to be drawn.</summary>
        private Sprite Half(bool upper)
        {
            Sprite whole = recordTurns[0];
            Rect r = whole.rect;
            return Sprite.Create(whole.texture, new Rect(r.x, r.y + (upper ? r.height / 2f : 0f), r.width, r.height / 2f), new Vector2(0.5f, upper ? 0f : 1f), whole.pixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        /// <summary>He wears what he wore in the fight. All outfits share the names of their clips.</summary>
        private void DressFunky()
        {
            OutfitLibrary outfits = OutfitLibrary.Load();
            SpriteAnimSet set = outfits == null ? null : outfits.Find(GameProgress.Outfit) ?? outfits.Find(OutfitIds.Classic);
            idle = Part(set, "idle", 2);
            draw = Part(set, "quick_draw", 1);
            groove = Part(set, "remix_feedback", 2, 1, 7, true);
            riff = Part(set, "remix_final_transmission", 2, 6, 6, true);
            slide = Part(set, "remix_apocalypse", 4);
            leap = Part(set, "remix_feedback", 4);
            bow = Part(set, "remix_final_transmission", 1, 21, 1);
            KatanaInHand.For(funky.picture, set, GameProgress.Katana);
        }

        private static EndingPart Part(SpriteAnimSet set, string clip, int beats, int from = 0, int count = 0, bool thereAndBack = false)
        {
            Sprite[] all = set != null ? set.Find(clip)?.frames : null;
            var part = new EndingPart { beats = beats, thereAndBack = thereAndBack, frames = all };
            if (all == null || count == 0 || from + count > all.Length) return part;
            part.frames = new Sprite[count];
            Array.Copy(all, from, part.frames, 0, count);
            return part;
        }

        // ---------------------------------------------------------------- frame

        private void Update()
        {
            Fit();
            float dt = Time.deltaTime;
            if (dt <= 0f || State == EndingState.Leaving) return;   // paused
            time += dt;
            sinceState += dt;
            TickSkip();
            if (State == EndingState.Leaving) return;
            if (Song < 0f) TickRecord(dt); else TickSong(dt);
        }

        private void Enter(EndingState next)
        {
            if (State == next) return;
            State = next;
            sinceState = 0f;
        }

        /// <summary>A dark stage, one light, and between it and the audience the record with his face and another's name on it.</summary>
        private void TickRecord(float dt)
        {
            if (time >= lightAt && !funky.OnStage) { funky.Join(); AudioDirector.Play("sfx.pop.spotlight_on"); }
            if (State == EndingState.Dark && time >= recordAt) { Enter(EndingState.Record); AudioDirector.Play("sfx.mantis.record_flip"); }
            if (State == EndingState.Record)
            {
                int shown = Mathf.FloorToInt((time - recordAt) * 14f);
                record.enabled = true;
                record.sprite = shown < recordArrives.Length ? recordArrives[shown] : recordTurns[(shown - recordArrives.Length) % recordTurns.Length];
                if (time >= cutAt + breakAfter)
                {
                    record.enabled = false;
                    recordTop.enabled = recordBottom.enabled = true;
                    AudioDirector.Play("sfx.mantis.record_break");
                    Enter(EndingState.Riff);
                }
            }
            if (State == EndingState.Riff)
            {
                float t = sinceState;
                recordTop.transform.position = PixelMath.Snap(topHome + new Vector3(t * 1.6f, t * 2.2f - t * t * 5f));
                recordBottom.transform.position = PixelMath.Snap(bottomHome + new Vector3(t * 0.5f, -t * t * 5f));
                recordTop.enabled = recordBottom.enabled = t < 0.9f;
                if (t >= riffSeconds) { Begin(); return; }
            }
            float beat = time * RiffBeats, cut = (time - cutAt) / 0.5f;
            if (cut >= 0f && cut < 1f) funky.groove = draw; else funky.groove = idle;
            Light(State == EndingState.Riff ? 0.06f : 0f, dt);
            Dance(cut >= 0f && cut < 1f ? cut : beat, 0f, 1f, dt);
        }

        private void Begin()
        {
            Song = 0f;
            Enter(EndingState.Alone);
            AudioDirector director = AudioDirector.Instance;
            if (director != null && !director.PlayMusic(AudioRoutes.CreditsMusic, 0.05f)) director.PlayMusic(AudioRoutes.TitleMusic, 0.05f);
        }

        private void TickSong(float dt)
        {
            Song += dt;
            Listen(dt);
            float beat = Beat;
            EndingState due = beat >= EndingSong.LastPicture ? EndingState.LastPicture : beat >= EndingSong.FullLights ? EndingState.Concert : beat >= EndingSong.FirstJoin ? EndingState.Joining : EndingState.Alone;
            if (due > State) Enter(due);

            foreach (EndingPlayer rival in rivals)
            {
                if (rival.OnStage || beat < rival.joinsAt) continue;
                rival.Join();
                AudioDirector.Play("sfx.pop.spotlight_on");
                if (AudioDirector.Instance != null) AudioDirector.Instance.PlayAmbience(AudioRoutes.CrowdAmbience, 2f);
            }
            bool big = beat >= EndingSong.FullLights && beat < EndingSong.RollFrom || State == EndingState.LastPicture, quiet = EndingSong.Breakdown(beat), hush = EndingSong.Hushed(beat);
            if (big && !cheered) { cheered = true; confetti.Shoot(180); AudioDirector.Play(AudioRoutes.CrowdCheer); }
            if (State == EndingState.LastPicture && !lastPicture) { lastPicture = true; confetti.Shoot(60); }
            if (beat >= EndingSong.LastChord && !cheeredAgain) { cheeredAgain = true; confetti.Shoot(180); AudioDirector.Play(AudioRoutes.CrowdCheer); }

            // Whose turn it is: whoever just came on, everybody in the big light, or the one whose name is passing by.
            Ui.Roll(Mathf.InverseLerp(EndingSong.RollFrom, EndingSong.RollTo, beat), beat >= EndingSong.RollFrom && beat < EndingSong.RollTo, Tall, dt);
            string named = Ui.Featured;
            foreach (EndingPlayer rival in rivals) rival.Solo(big || rival.bossId == named || beat >= rival.joinsAt && beat < rival.joinsAt + EndingSong.JoinEvery, beat);
            funky.groove = FunkyPart(beat, named);
            Ui.Thanks(State == EndingState.LastPicture, dt);

            float level = hush ? 0.06f : big ? 1f : quiet ? 0.14f : State == EndingState.Concert ? 0.4f : 0.06f + 0.03f * Mathf.Clamp((beat - EndingSong.FirstJoin) / EndingSong.JoinEvery + 1f, 0f, 9f);
            Light(level, dt);
            bool rolling = beat >= EndingSong.RollFrom && beat < EndingSong.RollTo;
            confetti.Tick(dt, hush ? 0f : big ? 24f : State == EndingState.Concert ? 7f : 0f, rolling);
            float lit = hush ? 0.3f : big ? 1f : quiet ? 0.45f : State == EndingState.Concert ? 0.85f : 0.15f;
            Dance(EndingSong.Playing(beat), lit, hush ? 0.35f : big ? 0.5f : State == EndingState.Concert ? 0.3f : 0.9f, dt, named, hush ? 0.6f : 1f);
            if (Song >= EndingSong.Seconds) GameProgress.RememberEnding();
            if (Song >= EndingSong.Seconds + holdSeconds) Leave();
        }

        /// <summary>Someone's feathers reach into the space of the credits.</summary>
        private bool Tall => rivals.Exists(r => r.bossId == BossIds.BassPeacock && r.Soloing);

        /// <summary>The recording leads: a slow frame, a closed window or a pause cannot pull picture and music apart. Muted music runs all the same.</summary>
        private void Listen(float dt)
        {
            float at = FollowMusic && AudioDirector.Instance != null ? AudioDirector.Instance.MusicSeconds : -1f;
            musicStill = at == musicAt ? musicStill + dt : 0f;
            musicAt = at;
            if (at < 0f || musicStill > 0.5f) return;   // no sound device, or the song is over
            float off = at - Song;
            Song = Mathf.Abs(off) > 0.25f ? at : Song + off * Mathf.Min(1f, dt * 4f);
        }

        private EndingPart FunkyPart(float beat, string named)
        {
            if (beat >= EndingSong.LastChord) return bow;
            int bars = Mathf.FloorToInt(beat) % 16;
            if (named == BossCatalog.FunkyId || State == EndingState.LastPicture) return bars % 8 < 4 ? slide : leap;
            return bars < 8 ? groove : bars < 12 ? riff : State == EndingState.Alone ? riff : bars < 14 ? groove : riff;
        }

        /// <param name="lit">Light on the band without their own spots.</param>
        /// <param name="own">Light of the one who is named. In a hush it is low as well.</param>
        private void Dance(float beat, float lit, float spot, float dt, string named = null, float own = 1f)
        {
            funky.Play(beat, lit, spot > 0f && (named == null || named == BossCatalog.FunkyId) ? Mathf.Max(spot, 0.6f * own) : spot, dt);
            foreach (EndingPlayer rival in rivals) rival.Play(beat, lit, rival.bossId == named ? own : spot, dt);
            for (int i = 0; i < crowd.Count; i++)
            {
                Sprite[] frames = crowd[i].frames;
                crowd[i].GetComponent<SpriteRenderer>().sprite = frames[Mathf.FloorToInt(Mathf.Repeat(beat / 2f + i * 0.0625f, 1f) * frames.Length) % frames.Length];
            }
        }

        // ---------------------------------------------------------------- light

        private void Light(float target, float dt)
        {
            bool calm = PresentationSettings.ReducedFlashing;
            Level = Mathf.MoveTowards(Level, target, dt * (calm ? 0.8f : target > Level ? 4f : 2.5f));
            float shown = Level + (calm || Song < 0f || Level < 0.1f ? 0f : 0.05f * EndingSong.Pulse(Beat));
            Color night = new Color(0.07f, 0.06f, 0.14f), dusk = new Color(0.36f, 0.27f, 0.46f);
            Color tint = shown < 0.4f ? Color.Lerp(night, dusk, shown / 0.4f) : Color.Lerp(dusk, Color.white, (shown - 0.4f) / 0.6f);
            foreach (SpriteRenderer r in scenery) r.color = tint;
            foreach (SpriteRenderer r in lamps) r.color = Color.Lerp(tint, Color.white, Mathf.Clamp01(shown * 1.5f));
            foreach (SpriteRenderer r in beams) r.color = Palette.Alpha(Color.white, Mathf.Clamp01(shown * 1.2f - 0.2f));
            for (int i = 0; i < lights.Count; i++) lights[i].intensity = lightBase[i] * Level;
        }

        /// <summary>A narrow screen sees the whole band too, with bars above and below.</summary>
        private void Fit() => view.orthographicSize = Mathf.Max(HalfHeight, HalfWidth / Mathf.Max(0.1f, view.aspect));

        // ---------------------------------------------------------------- skip and leave

        private void TickSkip()
        {
            bool held = Holding();
            if (UiScreen.BlocksGameplay) armed = false; else if (!held) armed = true;
            bool pressing = armed && held;
            if (pressing) prompt = promptSeconds; else prompt -= Time.deltaTime;
            SkipShare = pressing ? SkipShare + Time.deltaTime / skipSeconds : 0f;
            Ui.Skip(prompt > 0f, Mathf.Clamp01(SkipShare));
            if (SkipShare < 1f) return;
            GameProgress.RememberEnding();
            Leave();
        }

        /// <summary>To the title. Whoever leaves by the menu has not seen it: the next victory leads here again.</summary>
        public void Leave()
        {
            if (State == EndingState.Leaving) return;
            Enter(EndingState.Leaving);
            UiServices.Navigation.GoToTitle();
        }

        /// <summary>Anything but the pause buttons, and Alt, which is on its way to another window.</summary>
        private static bool AnyKey()
        {
            Keyboard keys = Keyboard.current;
            if (keys != null && keys.anyKey.isPressed && !keys.escapeKey.isPressed && !keys.altKey.isPressed) return true;
            if (Mouse.current != null && Mouse.current.leftButton.isPressed) return true;
            Gamepad pad = Gamepad.current;
            if (pad == null || pad.startButton.isPressed) return false;
            foreach (InputControl control in pad.allControls) if (control is ButtonControl button && !button.synthetic && button.isPressed) return true;
            return false;
        }
    }
}
