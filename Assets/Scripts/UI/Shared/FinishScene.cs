using System;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The picture of a finishing screen at any moment: frames, lamps, confetti and where the texts have to be.
    /// It depends on nothing but the time, so the game and the UiForge mocks show the same thing.
    /// </summary>
    public sealed class FinishScene
    {
        private const uint GoldInk = 0xFFF2B134, Cream = 0xFFF3E3C3, Magenta = 0xFFF0227A, Teal = 0xFF35B5A2;
        private const float Settled = 1000f, Slide = .3f, SlamFrame = 1f / 30f, FlashTime = .14f, WaveTime = .55f;
        private static readonly int[] LampX = { 40, 160, -30, 230 };

        public readonly FinishPlan Plan;
        public readonly FinishPen Back, Front;
        /// <summary>The grade whose medal hangs on the panel. Without one the crest of his house hangs there.</summary>
        public FinishLevel Medal;
        /// <summary>Dotted lines beside the statistics.</summary>
        public bool Ruled = true;
        private readonly uint tint;
        private readonly bool calm;
        private readonly uint[] confetti;
        private float now;
        private bool settled;

        /// <param name="color">0xRRGGBB of the boss.</param>
        /// <param name="reducedFlashing">No flashes, steady lights and still rays.</param>
        public FinishScene(FinishAtlas atlas, FinishPlan plan, int color, bool reducedFlashing)
        {
            Plan = plan; Medal = plan.Level; Back = new FinishPen(atlas); Front = new FinishPen(atlas); calm = reducedFlashing;
            tint = 0xFF000000 | (uint)color;
            confetti = new[] { tint, GoldInk, Magenta, Cream, Teal, tint, GoldInk };
        }

        private FinishLevel Level => Plan.Level;
        /// <summary>Seconds since a moment of the show; negative before it, minus infinity if it never comes.</summary>
        private float Age(FinishCue cue, int index = 0)
        {
            float at = Plan.At(cue, index);
            return at == FinishPlan.Never ? float.NegativeInfinity : settled ? Settled + now : now - at;
        }
        private bool Has(FinishCue cue) => Plan.At(cue) != FinishPlan.Never;
        private static float Clamp(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
        private static float Ease(float t) { t = 1f - Clamp(t); return 1f - t * t * t; }
        private static int Round(double v) => (int)Math.Floor(v + .5);
        private static float Hash(int i, int salt) { uint h = (uint)(i * 374761393 + salt * 668265263); h = (h ^ h >> 13) * 1274126177; return ((h ^ h >> 16) & 0xFFFF) / 65536f; }
        private static uint Fade(uint color, float alpha) => (uint)(255 * Clamp(alpha)) << 24 | color & 0xFFFFFF;
        private static uint Shade(uint color, double dark) => 0xFF000000 | FinishLights.Mix(color & 0xFFFFFF, 0x0B0A10, dark);

        // ---------------------------------------------------------------- what the texts and Funky follow

        public int TitleY => !Has(FinishCue.Title) || Level == FinishLevel.S ? 0 : Drop(Age(FinishCue.Title), UiLayout.Result.Banner.Bottom + 12);
        public bool TitleShown => !Has(FinishCue.Title) || Age(FinishCue.Title) >= 0f;
        /// <summary>The title is written twice as large as other headlines; at the top grade it slams down from further away.</summary>
        public int TitleScale => Level < FinishLevel.C ? 1 : Level == FinishLevel.S ? Slam(Age(FinishCue.Title), 2, 6) : 2;
        public int PanelX => Has(FinishCue.Panel) ? Round((1f - Ease(Age(FinishCue.Panel) / Slide)) * 450) : 0;
        public int StripY => Has(FinishCue.Panel) ? Round((1f - Ease((Age(FinishCue.Panel) - .12f) / Slide)) * 150) : 0;
        public float SlashShare => Clamp(Age(FinishCue.Slash) / .1f);
        public bool GradeShown => Age(FinishCue.Grade) >= 0f;
        public int GradeScale => calm ? 3 : Slam(Age(FinishCue.Grade), 3, Level == FinishLevel.S ? 12 : Level == FinishLevel.A ? 8 : Level == FinishLevel.B ? 6 : 4);
        public bool VerdictShown => Age(FinishCue.Grade) >= .12f;

        /// <summary>How far a row of the statistics has counted, 0 to 1. The low grades simply have their numbers.</summary>
        public float Counted(int row, int rows)
        {
            if (!Has(FinishCue.Count)) return 1f;
            float age = Age(FinishCue.Count);
            return Level == FinishLevel.B ? Clamp(age / .45f) : Clamp((age - row * .09f) / .22f);
        }

        /// <summary>Pixels Funky still hangs above the stage.</summary>
        public int FunkyUp => Has(FinishCue.Funky) ? Round((1f - Clamp((Age(FinishCue.Funky) + .3f) / .3f)) * 330) : 0;
        /// <summary>Seconds into his flourish; negative while he is falling.</summary>
        public float FunkyClock => Has(FinishCue.Funky) ? Age(FinishCue.Funky) : Settled + now;
        /// <summary>Tells the show of a skipped or long finished screen from one that still runs.</summary>
        public bool IsSettled => settled;

        private static int Slam(float age, int end, int start) => age < 0f ? start : Math.Max(end, start - (int)(age / SlamFrame));

        /// <summary>Falls in from above; the better grades bounce once.</summary>
        private int Drop(float age, int height)
        {
            if (age < 0f) return -height;
            float t = age / .25f;
            if (t < 1f) return Round(-height * (1f - t * t));
            float after = (age - .25f) / .16f;
            return Level >= FinishLevel.A && after < 1f ? -Round(Math.Sin(after * Math.PI) * 7) : 0;
        }

        /// <summary>The blow of the grade shakes everything, from B on. Whole pixels.</summary>
        public void Shake(float strength, out int x, out int y)
        {
            float size = Level == FinishLevel.S ? 6 : Level == FinishLevel.A ? 3 : Level == FinishLevel.B ? 1 : 0, hit = Age(FinishCue.Grade), gong = Age(FinishCue.Gong);
            float left = Math.Max(hit >= 0f ? size * (1f - Clamp(hit / .4f)) : 0f, gong >= 0f ? 3f * (1f - Clamp(gong / .35f)) : 0f) * strength;
            int step = (int)(now * 30f);
            x = Round(left * (Hash(step, 1) * 2 - 1)); y = Round(left * (Hash(step, 2) * 2 - 1));
        }

        /// <summary>Strength of the white flash over everything, 0 to 1. Two in the whole show at most, none with reduced flashing.</summary>
        public float Flash
        {
            get
            {
                if (calm) return 0f;
                float One(float age, float strength) => age >= 0f && age < FlashTime ? strength * (1f - age / FlashTime) : 0f;
                float grade = One(Age(FinishCue.Grade), Level == FinishLevel.S ? .6f : Level == FinishLevel.A ? .3f : 0f);
                return Math.Max(grade, One(Age(FinishCue.Gong), .35f));
            }
        }

        // ---------------------------------------------------------------- light

        public FinishLight Light()
        {
            var l = new FinishLight { Power = 1f, RecordX = UiLayout.Result.RecordX, RecordY = UiLayout.Result.RecordY };
            float turn = calm ? 0f : now;
            switch (Level)
            {
                case FinishLevel.Defeat: l.Rays = 1; l.Power = .7f; l.Record = FinishRecord.Vinyl; l.RecordTurn = now * .04f; return l;
                case FinishLevel.Plain: l.Rays = 2; l.Turn = turn * .006f; l.Record = FinishRecord.Vinyl; l.RecordTurn = now * .3f; return l;
                case FinishLevel.C: l.Rays = 1; l.Record = FinishRecord.Brush; return l;
                case FinishLevel.B: l.Rays = 2; l.Turn = turn * .008f; break;
                case FinishLevel.A: l.Rays = Age(FinishCue.Grade) >= 0f ? 3 : 2; l.Turn = turn * .014f; break;
                case FinishLevel.S:
                    bool blaze = Age(FinishCue.Grade) >= 0f;
                    l.Rays = blaze ? 3 : Age(FinishCue.Lamp) >= 0f ? 2 : 0;
                    l.Turn = turn * .022f;
                    l.Power = blaze ? 1.9f : Age(FinishCue.Hush) >= 0f ? 1f - .75f * Clamp(Age(FinishCue.Hush) / .25f) : 1f;
                    l.Spots = Age(FinishCue.Lamp, 2) >= .5f ? 26 : 0; l.SpotTurn = turn * .03f;
                    break;
            }
            int lamps = 0;
            for (int i = 0; i < Plan.Count(FinishCue.Lamp); i++) if (Age(FinishCue.Lamp, i) >= 0f) lamps++;
            if (Age(FinishCue.Hush) >= 0f && Age(FinishCue.Grade) < 0f) lamps = 1;   // one lamp holds its breath
            l.Beams = new FinishBeam[lamps];
            for (int i = 0; i < lamps; i++)
            {
                float sway = calm || lamps == 1 ? 0f : (float)Math.Sin(now * (1.1 + i * .23) + i * 2) * (i < 2 ? 16 : 60);
                l.Beams[i] = new FinishBeam { FromX = LampX[i], FromY = -6, ToX = (i < 2 ? UiLayout.Result.RecordX : 330 + i * 60) + sway, ToY = i < 2 ? UiLayout.Result.FootY + 6 : 330, Half = i < 2 ? 46 : 60 };
            }
            float roll = Age(FinishCue.Record);
            if (roll >= 0f)
            {
                l.Record = Level == FinishLevel.S ? FinishRecord.Gold : FinishRecord.Vinyl;
                float way = Ease(roll / .5f);
                l.RecordX = Round(UiLayout.Result.RecordX - (1f - way) * 230f);
                l.RecordTurn = (way - 1f) * .45f + (roll < Settled ? Math.Max(0f, roll - .5f) : now) * (Level == FinishLevel.S ? .55f : .3f);
                if (l.RecordTurn < 0f) l.RecordTurn += 1f;
            }
            return l;
        }

        // ---------------------------------------------------------------- pieces

        /// <summary>Sets the clock and lays out everything for this moment.</summary>
        /// <param name="over">The show has ended, or was ended by a press: whatever has a place is in it.</param>
        public void Step(float time, bool over, bool shortStrip)
        {
            now = time; settled = over;
            Back.Clear(); Front.Clear();
            DrawGong(); DrawFountains(); DrawBall(); DrawLamps(); DrawRain(); DrawBursts(Back, 0);
            DrawStage(); DrawTitle(); DrawPanel(); DrawStrip(shortStrip);
            DrawBursts(Front, 1); DrawTouches(); DrawWaves();
            if (Level == FinishLevel.Defeat) DrawPetals();
        }

        private void DrawGong()
        {
            float hit = Age(FinishCue.Gong);
            if (Level != FinishLevel.S || settled || hit > 1f) return;
            float leave = Clamp((hit - .35f) / .4f);
            int lift = Round(leave * leave * 330) + Round((1f - Ease((hit + .4f) / .3f)) * 300), swing = hit > 0f ? Round(Math.Sin(hit * 30) * 7 * (1f - Clamp(hit / .5f))) : 0;
            UiRect size = Back.Size("fin_gong");
            int x = UiLayout.Width / 2 + swing, y = UiLayout.Height / 2 - lift, top = y - size.H / 2;
            Back.Fill(x - 34, top - 400, 2, 414, Shade(tint, .2)); Back.Fill(x + 33, top - 400, 2, 414, Shade(tint, .2));
            Back.Middle("fin_gong", x, y);
        }

        private void DrawBall()
        {
            float age = Age(FinishCue.Lamp, 2);
            if (Level != FinishLevel.S || age < 0f) return;
            int y = Round((Ease(age / .6f) - 1f) * 70), frame = calm ? 0 : (int)(now * 6) % 3;
            Back.Fill(99, y - 80, 2, 90, 0xFF6D7285); Back.Put("fin_ball" + frame, 80, y + 8);
        }

        private void DrawLamps()
        {
            for (int i = 0; i < Plan.Count(FinishCue.Lamp); i++)
                if (Age(FinishCue.Lamp, i) >= 0f && LampX[i] > 0) Back.Middle("fin_lamp", LampX[i], 5);
        }

        private void DrawStage()
        {
            UiRect half = Back.Size("fin_stage");
            int x = UiLayout.Result.RecordX - half.W, y = UiLayout.Result.FootY - 3;
            Back.Halves("fin_stage", x, y); Back.Halves("fin_stage_tint", x, y, Level == FinishLevel.Defeat ? Shade(tint, .35) : tint);
            if (Level == FinishLevel.Defeat) Back.Put("fin_lantern", 12, y - Back.Size("fin_lantern").H + 4);
        }

        private void DrawTitle()
        {
            if (!TitleShown) return;
            UiRect r = UiLayout.Result.Banner;
            int y = r.Y + TitleY;
            Back.Halves("fin_plaque", r.X, y); Back.Halves("fin_plaque_tint", r.X, y, Shade(tint, Level == FinishLevel.Defeat ? .55 : .3));
            if (Level >= FinishLevel.A || Level == FinishLevel.Plain)
            {
                int swing = calm ? 0 : Round(Math.Sin(now * 3) * 1.4);
                Back.Put("fin_tassel", r.X + 14 + swing, y + r.H - 4, tint); Back.Put("fin_tassel", r.Right - 14 - 9 + swing, y + r.H - 4, tint, true);
            }
            if (Level >= FinishLevel.A && GradeShown) { Back.Put("fin_fan", r.X - 22, y + 2); Back.Put("fin_fan", r.Right - 18, y + 2, FinishPen.White, true); }
        }

        private void DrawPanel()
        {
            if (PanelX >= 450) return;
            UiRect p = UiLayout.Result.Panel, q = UiLayout.Result.Portrait;
            int dx = PanelX;
            var r = new UiRect(p.X + dx, p.Y, p.W, p.H);
            bool down = Level == FinishLevel.Defeat;
            Back.Frame("fin_frame", r);
            Back.Tile("fin_wave", new UiRect(r.X + 9, r.Y + 9, r.W - 18, r.H - 18), Fade(tint, down ? .05f : .07f));
            Back.Frame("fin_frame_tint", r, down ? Shade(tint, .3) : tint);
            Back.Corners("fin_corner", new UiRect(r.X - 5, r.Y - 5, r.W + 10, r.H + 10), down ? 0xFFB4B9C6 : FinishPen.White);
            DrawBulbs(r);
            var frame = new UiRect(q.X - 8 + dx, q.Y - 8, q.W + 16, q.H + 16);
            Back.Frame("fin_portrait", frame); Back.Frame("fin_portrait_tint", frame, Shade(tint, down ? .75 : .6));
            int rule = UiLayout.Result.Stat.X - 12 + dx;
            if (Ruled) for (int y = 0; y < 104; y += 4) { Back.Fill(rule, r.Y + 24 + y, 1, 2, 0xFF8A5A1E); Back.Fill(UiLayout.Result.StatValue.Right + 1 + dx, r.Y + 24 + y, 1, 2, 0xFF8A5A1E); }
            if (Medal >= FinishLevel.C) DrawSeal(UiLayout.Result.SealX + dx, UiLayout.Result.SealY);
            else if (Ruled) { Back.Middle("fin_seal_c", UiLayout.Result.SealX + dx, UiLayout.Result.SealY, 0xFF8A91A3); Back.Middle("fin_crest", UiLayout.Result.SealX + dx, UiLayout.Result.SealY); }
        }

        private void DrawSeal(int x, int y)
        {
            bool still = Level == FinishLevel.Plain;   // the medal of a rehearsal simply hangs there
            if (!still && (!GradeShown || GradeScale > 3)) { Back.Middle("fin_seal_c", x, y, 0xFF3A3F4C); return; }
            float age = Age(FinishCue.Grade);
            if (Level == FinishLevel.S)
            {
                int turn = calm ? 0 : (int)(now * 4) % 2;
                Back.Middle("fin_sun" + turn, x, y);
            }
            if (Level >= FinishLevel.A)
            {
                int grow = Round((1f - Ease((age - .1f) / .3f)) * 30);
                if (grow < 30) { Back.Put("fin_laurel", x - 67 + grow, y - 46); Back.Put("fin_laurel", x + 19 - grow, y - 46, FinishPen.White, true); }
            }
            Back.Middle(Medal == FinishLevel.S ? "fin_seal_s" : Medal == FinishLevel.A ? "fin_seal_a" : Medal == FinishLevel.B ? "fin_seal_b" : "fin_seal_c", x, y);
            if (Level == FinishLevel.S)
            {
                int lift = Round((1f - Ease((age - .3f) / .25f)) * 60);
                if (lift < 60) Front.Middle("fin_crown", x, y - 50 - lift);
            }
        }

        /// <summary>Show bulbs run around the panel from A on.</summary>
        private void DrawBulbs(UiRect r)
        {
            if (Level < FinishLevel.A) return;
            const int gap = 14;
            int n = 0, across = (r.W - 56) / gap, down = (r.H - 56) / gap;
            void Bulb(int x, int y)
            {
                int step = calm ? 0 : (int)(now * 5);
                bool on = calm || (n + 300000 - step) % 3 != 0;
                if (Level == FinishLevel.S && !GradeShown && Age(FinishCue.Hush) >= 0f) on = false;
                n++;
                Back.Put(on ? "fin_bulb_on" : "fin_bulb_off", x - 2, y - 2);
            }
            for (int i = 0; i <= across; i++) Bulb(r.X + 28 + i * gap, r.Y + 1);
            for (int i = 0; i <= down; i++) Bulb(r.Right - 2, r.Y + 28 + i * gap);
            for (int i = across; i >= 0; i--) Bulb(r.X + 28 + i * gap, r.Bottom - 2);
            for (int i = down; i >= 0; i--) Bulb(r.X + 1, r.Y + 28 + i * gap);
        }

        private void DrawStrip(bool small)
        {
            if (StripY >= 150) return;
            UiRect s = small ? UiLayout.Result.ShortStrip : UiLayout.Result.Strip;
            var r = new UiRect(s.X, s.Y + StripY, s.W, s.H);
            Back.Frame("fin_scroll", r); Back.Frame("fin_scroll_tint", r, Level == FinishLevel.Defeat ? Shade(tint, .4) : tint);
        }

        /// <summary>A new best run gets a ribbon with sparks, a first win a stamp on the portrait.</summary>
        private void DrawTouches()
        {
            float best = Age(FinishCue.BestRun), first = Age(FinishCue.FirstWin);
            UiRect note = UiLayout.Result.GradeNote, face = UiLayout.Result.Portrait;
            if (best >= 0f)
            {
                int grow = Round(Ease(best / .2f) * note.W / 2);
                if (grow > 16) Back.Frame("fin_ribbon", new UiRect(note.X + note.W / 2 - grow, note.Y - 2, grow * 2, note.H + 4));
                for (int i = 0; i < 4; i++)
                {
                    int phase = calm ? 1 : (int)(now * 6 + i * 3) % 12;   // each spark lights up once in two seconds
                    if (phase < 3) Front.Middle("fin_spark" + phase, note.X + 6 + i * 36, note.Y + (i % 2 == 0 ? -3 : note.H + 2));
                }
            }
            if (first >= 0f)
            {
                int press = first < .07f ? -4 : 0;
                Front.Middle("fin_first", face.Right - 6, face.Bottom - 6 + press);
                if (first < .5f) for (int i = 0; i < 8; i++)
                {
                    double a = i * Math.PI / 4, far = 14 + Ease(first / .5f) * 26;
                    Front.Middle("fin_spark" + Math.Min(2, (int)(first * 6)), face.Right - 6 + Round(Math.Cos(a) * far), face.Bottom - 6 + Round(Math.Sin(a) * far));
                }
            }
        }

        private void DrawWaves()
        {
            void Wave(int x, int y, float age, int size, int thick, uint color)
            {
                if (age < 0f || age >= WaveTime) return;
                float t = age / WaveTime;
                Front.Ring(x, y, 20 + Round(Ease(t) * size), Math.Max(1, Round(thick * (1f - t))), color);
            }
            int sx = UiLayout.Result.SealX, sy = UiLayout.Result.SealY;
            float hit = Age(FinishCue.Grade);
            if (Level == FinishLevel.B) Wave(sx, sy, hit, 44, 4, Teal);
            if (Level == FinishLevel.A) { Wave(sx, sy, hit, 120, 8, Magenta); Wave(sx, sy, hit - .1f, 80, 5, GoldInk); }
            if (Level == FinishLevel.S)
            {
                float gong = Age(FinishCue.Gong);
                for (int i = 0; i < 3; i++) Wave(UiLayout.Width / 2, UiLayout.Height / 2, gong - i * .12f, 230, 6 - i, i == 1 ? tint : GoldInk);
                Wave(sx, sy, hit, 520, 16, GoldInk); Wave(sx, sy, hit - .09f, 400, 10, Cream); Wave(sx, sy, hit - .18f, 300, 8, tint);
            }
            if (Level >= FinishLevel.A && hit >= 0f && hit < .6f)
            {
                int count = Level == FinishLevel.S ? 28 : 12;
                for (int i = 0; i < count; i++)
                {
                    double a = (i + Hash(i, 5) * .7) * 2 * Math.PI / count, far = 36 + Ease(hit / .6f) * (Level == FinishLevel.S ? 90 + Hash(i, 6) * 170 : 40 + Hash(i, 6) * 60);
                    Front.Middle("fin_spark" + Math.Min(2, (int)(hit * 5)), sx + Round(Math.Cos(a) * far), sy + Round(Math.Sin(a) * far));
                }
            }
        }

        /// <summary>Paper from two cannons at the lower corners. One piece in four flies in front of everything.</summary>
        private void DrawBursts(FinishPen pen, int layer)
        {
            if (settled) return;
            int pieces = Level == FinishLevel.S ? 150 : Level == FinishLevel.A ? 90 : 26;
            for (int b = 0; b < Plan.Count(FinishCue.Burst); b++)
            {
                float age = Age(FinishCue.Burst, b);
                if (age < 0f) continue;
                for (int i = 0; i < pieces; i++)
                {
                    if ((i % 4 == 0 ? 1 : 0) != layer) continue;
                    int k = i + b * 500;
                    float t = age - Hash(k, 1) * .12f;
                    if (t < 0f) continue;
                    bool left = i % 2 == 0;
                    double push = Level == FinishLevel.B ? .72 : 1, vx = (120 + Hash(k, 2) * 760) * push * (left ? 1 : -1), vy = -(420 + Hash(k, 3) * 620) * push, fall = 46 + Hash(k, 4) * 40;
                    const double drag = 2.4;
                    double e = 1 - Math.Exp(-drag * t);
                    int x = Round((left ? -8 : UiLayout.Width + 8) + vx / drag * e + Math.Sin(t * 3 + i) * 5), y = Round(UiLayout.Height + 6 + (vy - fall) / drag * e + fall * t);
                    if (y > UiLayout.Height + 20 || y < -30) continue;
                    Piece(pen, "fin_paper", i, t, x, y, confetti[i % confetti.Length]);
                }
            }
        }

        /// <summary>Sparks that shoot up beside the stage: once at A, without end at S.</summary>
        private void DrawFountains()
        {
            float age = Age(FinishCue.Grade);
            if (Level < FinishLevel.A || age < 0f || Level == FinishLevel.A && age > 2.6f) return;
            const float life = 1.1f;
            int[] from = Level == FinishLevel.S ? new[] { 8, 192, 632 } : new[] { 8, 192 };
            for (int f = 0; f < from.Length; f++)
                for (int i = 0; i < 44; i++)
                {
                    float start = i * life / 44, t = age - start;
                    if (t < 0f) continue;
                    int round = (int)(t / life);
                    if (Level == FinishLevel.A && start + round * life > 1.4f) continue;
                    t %= life;
                    int k = i + round % 50 * 44 + f * 3000;
                    int x = from[f] + Round((Hash(k, 31) - .5) * 90 * t), y = Round(UiLayout.Height - 26 - (300 + Hash(k, 32) * 130) * t + 330 * t * t);
                    if (t < life * .3f) Back.Fill(x, y, 2, 4, 0xFFFFF0B0); else if (t < life * .7f) Back.Fill(x, y, 2, 2, GoldInk); else Back.Fill(x, y, 1, 1, 0xFFE2622B);
                }
        }

        /// <summary>Gold leaf that keeps falling at S, and a few last pieces of paper at A.</summary>
        private void DrawRain()
        {
            float age = Level == FinishLevel.S ? Age(FinishCue.Rain) : Level == FinishLevel.A ? Age(FinishCue.Grade) : -1f;
            if (age < 0f) return;
            int pieces = Level == FinishLevel.S ? 150 : 16;
            const int span = UiLayout.Height + 40;
            for (int i = 0; i < pieces; i++)
            {
                float speed = 42 + Hash(i, 11) * 58, y = age * speed - Hash(i, 12) * span;
                if (y < 0f) continue;
                y = y % span - 20;
                int x = Round(-60 + Hash(i, 13) * 760 + Math.Sin(age * (1 + Hash(i, 14)) + i) * 9);
                if (Level == FinishLevel.S) { if (i % 9 == 0) Back.Put("fin_note" + i / 9 % 2, x, Round(y), GoldInk); else Piece(Back, "fin_leaf", i, age, x, Round(y), FinishPen.White); }
                else Piece(Back, "fin_paper", i, age, x, Round(y), confetti[i % confetti.Length]);
            }
        }

        private void DrawPetals()
        {
            for (int i = 0; i < 12; i++)
            {
                float speed = 13 + Hash(i, 21) * 10, y = (now * speed + Hash(i, 22) * 400) % 400 - 20;
                int x = Round(Hash(i, 23) * 700 - 30 + Math.Sin(now * .8 + i) * 12);
                if (x < 190 || x > 628 || y < 4 || y > 330) Back.Put("fin_petal" + (int)(now * 1.5 + i) % 2, x, Round(y), Shade(tint, .1));
            }
        }

        private void Piece(FinishPen pen, string name, int i, float t, int x, int y, uint color) => pen.Put(name + (int)(t * (calm ? 3 : 7) + i) % 4, x, y, color);
    }
}
