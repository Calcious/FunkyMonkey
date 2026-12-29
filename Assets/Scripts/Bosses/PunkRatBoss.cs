using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Punk Rat, in five acts. He never stops and he cheats: chains of quick attacks that leave him out of breath, and a knife
    /// that steals a flask. 1: duel in the alley. 2: he hides in five trash bins; four catches drag him out. 3: the sewer, where
    /// he shoots out of pipes and geysers keep their own clock. 4: his concert. 5: riot. See Docs/Production/12-punk-rat.md.
    /// </summary>
    public class PunkRatBoss : StagedBoss
    {
        public const string CheapShot = "cheap_shot", Gnaw = "gnaw", LidToss = "lid_toss", CherryBomb = "cherry_bomb", DumpsterDive = "dumpster_dive", StreetRiot = "street_riot",
            HideAndSeek = "hide_and_seek", PipeRun = "pipe_run", BottleStorm = "bottle_storm", AnarchyCrash = "anarchy_crash", Billboard = "billboard", Anarchy = "anarchy", SmokeOut = "smoke_out";
        /// <summary>Warning ids for the spots where he comes down.</summary>
        public const string DiveLanding = "dumpster_dive_land", AnarchyLanding = "anarchy_land";
        public const int DuelAct = 1, BinsAct = 2, SewerAct = 3, PitAct = 4, RiotAct = 5;

        [Header("One, two, three, four")]
        [Tooltip("Longest chain, by act.")] public int[] chain = { 3, 1, 3, 4, 4 };
        [Tooltip("The first attack of a chain is announced in full, the others faster.")] public float chainTelegraph = 0.72f;
        public float shortestTelegraph = 0.36f;
        [Tooltip("Out of breath: seconds for every attack after the first.")] public float breathPerAttack = 0.4f;

        [Header("Thief")]
        public float drinkAfter = 8f, drinkSeconds = 0.9f, drinkHeals = 70f;
        [Tooltip("Damage that makes him drop the flask.")] public float dropDamage = 90f;

        [Header("Lid")]
        public float lidSpeed = 11.5f, lidDamage = 12f;
        public Vector2 lidSize = new Vector2(1.1f, 0.8f);

        [Header("Cherry bombs")]
        public float bombSpread = 3.4f, bombFlight = 0.5f, bombFuse = 0.75f, bombDamage = 12f;
        public Vector2 bombSize = new Vector2(2.7f, 2.3f);

        [Header("Scrap")]
        public float scrapDamage = 8f, scrapGravity = 26f;

        [Header("Bins")]
        public int catchesNeeded = 4;
        public float binSpacing = 5f, binDamage = 14f, binBombDamage = 12f;
        [Tooltip("How far a bin bomb reaches. Between two bins there has to be room to stand.")] public Vector2 binBombSize = new Vector2(3.4f, 5.4f);
        [Tooltip("The shortest and the longest fuse. Every bin gets its own.")] public Vector2 binFuse = new Vector2(0.85f, 2.1f);
        [Tooltip("What he throws out of his bin: the first after this long, the next ones after that, and how long they fly.")]
        public float tossFirst = 0.25f, tossEvery = 0.28f, tossFlight = 0.85f, tossSpread = 2.2f;
        [Tooltip("Seconds the bins rattle, by catches so far.")] public float[] rattle = { 1.25f, 1.1f, 0.95f, 0.85f };
        public float popSeconds = 0.45f, gloatSeconds = 1.15f, caughtSeconds = 0.6f, duckSeconds = 0.4f, draggedSeconds = 3.4f;

        [Header("Sewer")]
        public float pipeEnter = 0.4f, pipeWarning = 0.68f, pipeCross = 0.46f, pipeHigh = 2.75f;
        public float geyserEvery = 3.5f, geyserWarning = 1.1f, geyserLife = 0.5f, geyserDamage = 10f;
        public Vector2 geyserSize = new Vector2(1.7f, 5.4f);

        [Header("Concert")]
        public float bottleSpacing = 1.35f, bottleGap = 4f, bottleShift = 3.6f, bottleSpeed = 12f, bottleDamage = 8f, bottleHeight = 10.5f;
        public float[] volleysAt = { 0.1f, 0.95f, 1.8f };
        public float crashFlight = 0.55f, crashFuse = 1.25f, crashDamage = 22f;
        public Vector2 crashSize = new Vector2(13.5f, 4.6f);
        public float billboardWarning = 1.3f, billboardDamage = 22f;
        [Tooltip("It reaches past where he can stand, so the corner is no shelter.")] public float billboardOverhang = 1.7f;
        public Vector2 billboardSize = new Vector2(15.1f, 5.5f);

        /// <summary>Smoke Out: when he leaps out of his trail and when he lands.</summary>
        public const float SmokeSeconds = 1.1f, SmokeSlam = 1.62f;
        [Header("Growth")]
        [Tooltip("How fast the crackers roll while they fizz.")] public float crackerRoll = 2.2f;
        [Tooltip("The two trails end this far left and right of Funky.")] public float trailReach = 5f;
        [Tooltip("The furthest he leaps out of the smoke, and how high.")] public float smokeLeap = 9f, smokeHeight = 2.8f;
        [Tooltip("Damage gained when he is almost beaten.")] public float underdogMost = 0.25f;

        /// <summary>How far his health has fallen, 0 to 1.</summary>
        public float Underdog => definition != null && definition.maxHealth > 0f ? Mathf.Clamp01(1f - Health / definition.maxHealth) : 0f;

        /// <summary>Times he was caught in a bin.</summary>
        public int Catches { get; private set; }
        /// <summary>He carries one of Funky's flasks.</summary>
        public bool HasFlask { get; private set; }
        /// <summary>Nothing of him can be seen or struck.</summary>
        public bool IsHidden { get; private set; }
        public bool HasLid
        {
            get
            {
                if (hazards == null) return true;
                for (int i = 0; i < hazards.All.Count; i++)
                {
                    BossHazard h = hazards.All[i];
                    if (h.InUse && (h.Spec.Kind == BossHazardKind.Lid || h.Spec.Kind == BossHazardKind.Grenade)) return false;
                }
                return true;
            }
        }

        protected override int ShowAct => BinsAct;
        protected override string ShowAttack => HideAndSeek;
        protected override bool IsExposed => hunt == Hunt.Pop || hunt == Hunt.Gloat;
        protected override bool CanStagger => Act != BinsAct;
        public override bool ShowsBarrier => !IsHidden && Act != BinsAct;
        /// <summary>Among the bins he is caught, not hurt; a Remix Attack would be wasted on him there.</summary>
        protected override float HealthFloor => Act == BinsAct ? Health : 0f;
        public override bool CanBeReached => base.CanBeReached && !IsHidden;
        public override bool CanBeRemixed => base.CanBeRemixed && Act != BinsAct && !IsHidden;
        public override float StaggerShare => Act == BinsAct && catchesNeeded > 0 ? Mathf.Clamp01(Catches / (float)catchesNeeded) : base.StaggerShare;
        public override bool ShowsStagger => Act == BinsAct && IsFighting && State != BossState.PhaseTransition || base.ShowsStagger;
        protected override float Overreach => State == BossState.Attacking && CurrentAttackId == PipeRun ? 2.6f : 0f;

        private enum Hunt { None, Rest, Rattle, Pop, Gloat, Caught }
        private static readonly bool[] PipePattern = { false, true, false, true, true, false, false, true };
        private static readonly int[][] GeyserPattern = { new[] { 0, 2 }, new[] { 1, 3 }, new[] { 1, 2 }, new[] { 0, 3 } };
        private static readonly float[] Grates = { -8f, -2.5f, 2.5f, 8f };

        private Hunt hunt;
        private float huntLeft, nextGeyserAt, drinkLeft, owed, gapAt;
        private int tosses;
        private float tossIn;
        private int fired, bin = -1, pipes, pipeSide, geysers;
        private Vector2 dashFrom, dashTo;
        private bool dragged, lidSeen = true, pipeOut, winded;
        private PlayerVitals victim;
        private Collider2D body;

        private float Middle => (MinX + MaxX) * 0.5f;

        // ---------------------------------------------------------------- hiding and the lid

        protected override void Play(string clip, float duration = 0f)
        {
            // Until the smoke has pictures of its own he fumbles for it as for a cracker, and then there is nothing of him to see.
            bool drawn = animator != null && animator.set != null && animator.set.Find(clip) != null;
            if (!drawn && clip == "telegraph_" + SmokeOut) clip = "telegraph_" + CherryBomb;
            else if (clip == "attack_" + SmokeOut) clip = "hidden";
            IsHidden = clip == "hidden" || clip == "attack_" + HideAndSeek;
            if (body == null) body = GetComponent<Collider2D>();
            if (body != null) body.enabled = !IsHidden;
            if ((clip == "idle" || clip == "walk" || clip == "recover") && !HasLid) clip += "_bare";
            base.Play(clip, duration);
        }

        protected override bool MayUse(string attackId) => attackId != LidToss && attackId != AnarchyCrash || HasLid;
        /// <summary>No perch is safe from a dive.</summary>
        protected override float LandingHeight() => GroundUnderTarget();

        // ---------------------------------------------------------------- one, two, three, four

        protected override int MaxChain => chain.Length > 0 ? chain[Mathf.Clamp(Act - 1, 0, chain.Length - 1)] : 1;
        protected override float ChainRecovery => Mathf.Max(0, ChainLength - 1) * breathPerAttack;
        protected override float TelegraphSeconds(BossAttackDefinition attack, float usual) => ChainLength > 1 ? Mathf.Max(shortestTelegraph, usual * chainTelegraph) : usual;

        // ---------------------------------------------------------------- thief

        protected override void OnSwingAnswered(BossAttackDefinition attack, HitOutcome outcome)
        {
            if (attack.id != CheapShot || outcome != HitOutcome.Hit || HasFlask || target == null) return;
            victim = target.GetComponentInChildren<PlayerVitals>();
            if (victim == null || !victim.LoseFlask(Position)) return;
            HasFlask = true;
            drinkLeft = drinkAfter;
            owed = dropDamage;
        }

        protected override void OnStruck(in DamageInfo hit)
        {
            if (HasFlask)
            {
                owed -= hit.Amount;
                if (owed <= 0f) GiveBack();
            }
            if (Act != BinsAct || !IsExposed) return;
            Catches++;
            hunt = Hunt.Caught;
            huntLeft = caughtSeconds;
            Play("caught", caughtSeconds);
            GameEvents.BossCaught?.Invoke(gameObject, Position, Mathf.Clamp01(Catches / (float)Mathf.Max(1, catchesNeeded)));
            if (Catches < catchesNeeded) return;
            dragged = true;
            BeginNextAct();
        }

        private void GiveBack()
        {
            if (!HasFlask) return;
            HasFlask = false;
            if (victim != null) victim.ReturnFlask(Position);
        }

        private void Drink()
        {
            HasFlask = false;
            EnterIdle(drinkSeconds);
            Play("drink", drinkSeconds);
            Mend(drinkHeals);
            GameEvents.FlaskDrunk?.Invoke(gameObject);
        }

        /// <summary>Among the bins only the sword catches him. Something thrown bounces off the lid.</summary>
        protected override float DamageShare(in DamageInfo hit) => Act == BinsAct && hit.Thrown ? 0f : 1f;

        // ---------------------------------------------------------------- growth

        private struct Fizz { public float x, left, fuse; }
        private readonly List<Fizz> landingCrackers = new List<Fizz>();
        private Sprite tail;
        private AuraFx aura;

        protected override void OnGrown(int level) => PunkRatContent.Learn(definition, level);

        protected override float PassiveDamage => 1f + underdogMost * Underdog;

        /// <summary>A cracker that has landed picks its way once: to where Funky is now, never past him. It goes off where the ring shows.</summary>
        private void TickCrackers(float dt)
        {
            if (GrowthLevel < BossGrowth.Twist) return;
            if (IsStaggered || !CanAct)
            {
                landingCrackers.Clear();
                if (IsStaggered) DropFizzing();
                return;
            }
            for (int i = landingCrackers.Count - 1; i >= 0; i--)
            {
                Fizz fizz = landingCrackers[i];
                fizz.left -= dt;
                landingCrackers[i] = fizz;
                if (fizz.left > 0f) continue;
                landingCrackers.RemoveAt(i);
                Roll(definition.FindAttack(CherryBomb), fizz);
            }
        }

        private void Roll(BossAttackDefinition attack, Fizz fizz)
        {
            float most = crackerRoll * fizz.fuse, to = Mathf.Clamp(fizz.x + Mathf.Clamp(TargetPosition.x - fizz.x, -most, most), MinX, MaxX);
            BossHazard cracker = Hazard(BossHazardKind.Cracker, attack, 0f, new Vector2(to, FloorY + 0.4f), Vector2.zero, Vector2.one * 0.5f, fizz.fuse, 0.02f, harmless: true);
            if (cracker != null) cracker.Lob(new Vector2(fizz.x, FloorY + 0.4f), fizz.fuse, 0f);
            Explosion(attack, to, fizz.fuse);
        }

        private void DropFizzing()
        {
            for (int i = 0; i < hazards.All.Count; i++)
            {
                BossHazard h = hazards.All[i];
                if (h.InUse && !h.Launched && (h.Spec.Kind == BossHazardKind.Cracker || h.Spec.Kind == BossHazardKind.Blast)) hazards.Release(h);
            }
        }

        /// <summary>He is gone. Two trails scuffle off to both sides of Funky; the tail sticks out of only one.</summary>
        private void Vanish(BossAttackDefinition attack)
        {
            float funky = TargetPosition.x, left = Mathf.Max(MinX, funky - trailReach), right = Mathf.Min(MaxX, funky + trailReach);
            // With a wall behind Funky both come from the open side, one closer than the other.
            if (funky - left < trailReach * 0.5f) left = Mathf.Min(MaxX, funky + trailReach * 0.5f);
            else if (right - funky < trailReach * 0.5f) right = Mathf.Max(MinX, funky - trailReach * 0.5f);
            bool goesLeft = Rng.Next(2) == 0;
            dashFrom = Position;
            dashTo = new Vector2(goesLeft ? left : right, FloorY);
            Puff(attack);
            Trail(attack, dashTo.x, true);
            Trail(attack, goesLeft ? right : left, false);
        }

        private void TickSmoke(float time)
        {
            if (time < SmokeSeconds)
            {
                Position = Vector2.Lerp(dashFrom, dashTo, time / SmokeSeconds);
                return;
            }
            if (fired == 0)
            {
                fired++;
                Position = dashFrom = dashTo;
                FaceTarget();
                landing = Clamped(Mathf.Clamp(TargetPosition.x, Position.x - smokeLeap, Position.x + smokeLeap), LandingHeight());
                Play("attack_" + PipeRun);
                GameEvents.BossTelegraph?.Invoke(gameObject, DiveLanding, SmokeSlam - time);
            }
            Position = time >= SmokeSlam ? landing : Arc(dashFrom, landing, smokeHeight, (time - SmokeSeconds) / (SmokeSlam - SmokeSeconds));
        }

        private void Puff(BossAttackDefinition attack)
        {
            VfxClip cloud = Drawn(Vfx.DustSlam);
            if (cloud != null) Dress(Hazard(BossHazardKind.Cracker, attack, 0f, new Vector2(Position.x, FloorY), Vector2.zero, Vector2.one, 0f, cloud.frames.Length / cloud.fps - 0.03f, lead: 0.01f, harmless: true), cloud.frames, cloud.fps);
        }

        /// <summary>Only a picture, but a hazard, so it goes when everything else does.</summary>
        private void Trail(BossAttackDefinition attack, float to, bool his)
        {
            var speed = new Vector2((to - Position.x) / SmokeSeconds, 0f);
            VfxClip dust = Drawn(Vfx.DustDodge);
            Sprite[] loop = null;
            if (dust != null && dust.frames.Length > 3) loop = new[] { dust.frames[0], dust.frames[1], dust.frames[2], dust.frames[3] };   // after these it settles
            Dress(Hazard(BossHazardKind.Cracker, attack, 0f, new Vector2(Position.x, FloorY), speed, Vector2.one, 0f, SmokeSeconds, lead: 0.01f, harmless: true), loop, 14f);
            if (!his || Tail() == null) return;
            BossHazard end = Hazard(BossHazardKind.Cracker, attack, 0f, new Vector2(Mathf.Clamp(Position.x - Mathf.Sign(speed.x) * 1.2f, MinX - EdgeReach, MaxX + EdgeReach), FloorY + 0.75f), speed, Vector2.one, 0f, SmokeSeconds, lead: 0.01f, harmless: true);
            Dress(end, new[] { Tail() }, 1f);
            if (end != null) end.spriteRenderer.sortingOrder++;
        }

        private static VfxClip Drawn(string effect)
        {
            VfxLibrary library = VfxLibrary.Load();
            return library != null ? library.Find(effect) : null;
        }

        /// <summary>Gives a harmless hazard another picture. The pool puts its own back the next time it is used.</summary>
        private static void Dress(BossHazard hazard, Sprite[] frames, float fps)
        {
            if (hazard == null || frames == null) return;
            hazard.transform.localScale = Vector3.one;
            hazard.spriteRenderer.color = Color.white;
            hazard.spriteRenderer.sprite = frames[0];
            var strip = hazard.GetComponent<LoopingStrip>();
            strip.fps = fps;
            strip.Play(frames);
        }

        /// <summary>His own tail, cut out of the picture in which he gets up from a dive. It is held at its root.</summary>
        private Sprite Tail()
        {
            if (tail != null) return tail;
            SpriteClip dive = animator != null && animator.set != null ? animator.set.Find("attack_" + DumpsterDive) : null;
            if (dive == null || dive.frames == null || dive.frames.Length < 21) return null;
            Sprite whole = dive.frames[20];
            if (whole == null || whole.rect.width < 192f || whole.rect.height < 144f) return null;
            tail = Sprite.Create(whole.texture, new Rect(whole.rect.x + 30f, whole.rect.y + 20f, 47f, 10f), new Vector2(1f, 0.5f), whole.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            return tail;
        }

        private void OnDestroy()
        {
            if (tail != null && Application.isPlaying) Destroy(tail);
        }

        /// <summary>The purple blaze of the Underdog, stronger the closer he is to losing.</summary>
        private void Update()
        {
            if (GrowthLevel < BossGrowth.Passive) return;
            if (aura == null) aura = AuraFx.Create(transform, "Underdog");
            if (IsFighting && !IsHidden && Act != BinsAct && Underdog >= 0.2f) aura.Show(Vfx.UnderdogAura, transform, Vector2.zero, FxOrder.UnderFunky, 0.15f + 0.7f * Underdog);
            else aura.Hide();
        }

        // ---------------------------------------------------------------- every step

        protected override void OnTick(float dt)
        {
            TickCrackers(dt);
            bool lid = HasLid;
            if (lid != lidSeen)
            {
                lidSeen = lid;
                if (State == BossState.Idle) Play("idle");
                else if (State == BossState.Moving) Play("walk");
            }
            bool breathless = State == BossState.Recovering && ChainLength > 1;
            if (breathless && !winded) GameEvents.BossWinded?.Invoke(gameObject);
            winded = breathless;
            if (!CanAct) return;
            if (HasFlask && (drinkLeft -= dt) <= 0f && (State == BossState.Idle || State == BossState.Moving)) Drink();
            if (Act != SewerAct) return;
            nextGeyserAt -= dt;
            if (nextGeyserAt > 0f) return;
            nextGeyserAt = geyserEvery;
            BossAttackDefinition source = definition.FindAttack(PipeRun) ?? definition.attacks[0];
            foreach (int grate in GeyserPattern[geysers++ % GeyserPattern.Length])
                Hazard(BossHazardKind.Geyser, source, geyserDamage, new Vector2(Middle + Grates[grate], FloorY + 3f), Vector2.zero, geyserSize, geyserWarning, geyserLife, 0.15f, new Vector2(0f, geyserSize.y * 0.5f - 3f));
        }

        // ---------------------------------------------------------------- attacks

        protected override void OnTelegraphStarted(BossAttackDefinition attack, float seconds)
        {
            base.OnTelegraphStarted(attack, seconds);
            if (attack.id == HideAndSeek) Play("hidden");
            if (attack.id != Billboard) return;
            // Announced from the very start, because there is a long way to run.
            float side = TargetPosition.x < Middle ? -1f : 1f, x = side < 0f ? MinX + billboardSize.x * 0.5f - billboardOverhang : MaxX - billboardSize.x * 0.5f + billboardOverhang;
            Hazard(BossHazardKind.Billboard, attack, billboardDamage, new Vector2(x, FloorY + 3.5f), Vector2.zero, billboardSize, seconds + billboardWarning, 0.25f, 0.45f,
                new Vector2(0f, billboardSize.y * 0.5f - 3.5f));   // never mirrored: it has words on it
        }

        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            fired = 0;
            base.OnAttackStarted(attack);
            if (attack.id == HideAndSeek) Rest(0.3f);
            if (attack.id == SmokeOut) Vanish(attack);
            if (attack.id != PipeRun) return;
            pipeSide = Position.x > Middle ? 1 : -1;
            pipeOut = false;
            Face(pipeSide);
        }

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            switch (attack.id)
            {
                case CheapShot:
                    if (time < attack.windows[0].end) Advance(attack.moveSpeed * dt);
                    return false;
                case Gnaw:
                    if (fired == 0)
                    {
                        fired++;
                        dashFrom = Position;
                        dashTo = Clamped(Mathf.Clamp(TargetPosition.x + Facing * 1.8f, Position.x - 8f, Position.x + 8f), FloorY);
                    }
                    Position = Vector2.Lerp(dashFrom, dashTo, Mathf.InverseLerp(0.08f, 0.76f, time));
                    return false;
                case LidToss:
                    if (fired > 0 || time < 0.1f) return false;
                    fired++;
                    Lid(attack);
                    return false;
                case CherryBomb:
                    if (fired > 0 || time < 0.1f) return false;
                    fired++;
                    for (int i = -1; i <= 1; i++) Bomb(attack, TargetPosition.x + i * bombSpread, i);
                    return false;
                case DumpsterDive:
                    Drop(attack, time, DiveLanding);
                    return false;
                case SmokeOut:
                    TickSmoke(time);
                    return false;
                case StreetRiot:
                    Riot(attack, time);
                    return false;
                case HideAndSeek:
                    TickHunt(attack, dt);
                    return false;
                case PipeRun:
                    TickPipes(attack, time);
                    return false;
                case BottleStorm:
                    if (fired < volleysAt.Length && time >= volleysAt[fired]) Volley(attack);
                    return false;
                case AnarchyCrash:
                    if (fired > 0 || time < 0.18f) return false;
                    fired++;
                    var spot = new Vector2(Mathf.Clamp(TargetPosition.x, MinX + 2f, MaxX - 2f), FloorY + 0.4f);
                    BossHazard grenade = Hazard(BossHazardKind.Grenade, attack, 0f, spot, Vector2.zero, Vector2.one, crashFlight + crashFuse, 0.02f, harmless: true);
                    if (grenade != null) grenade.Lob(Position + new Vector2(Facing * 0.8f, 1.5f), crashFlight, 3f);
                    Hazard(BossHazardKind.Crash, attack, crashDamage, new Vector2(spot.x, FloorY + 3f), Vector2.zero, crashSize, crashFlight + crashFuse, 0.22f, 0.4f, new Vector2(0f, crashSize.y * 0.5f - 3f));
                    return false;
                case Anarchy:
                    TickAnarchy(attack, time, dt);
                    return false;
                default: return false;
            }
        }

        protected override void OnHitWindowOpened(BossAttackDefinition attack, int index)
        {
            if (attack.id == DumpsterDive) Scraps(attack, 2);
            if (attack.id == SmokeOut) Play("recover");
            if (attack.id == Anarchy && index == 4) Scraps(attack, 3);
        }

        /// <summary>Three dashes through Funky, each aimed again just before it goes, and a headbutt.</summary>
        private void Riot(BossAttackDefinition attack, float time)
        {
            const float aim = 0.19f, length = 0.19f, every = 0.435f;
            if (fired < 3 && time >= fired * every)
            {
                FaceTarget();
                dashFrom = Position;
                float reach = Mathf.Clamp(Mathf.Abs(TargetPosition.x - Position.x) + 2.4f, 4.5f, 11f);
                dashTo = Clamped(Position.x + Facing * reach, FloorY);
                GameEvents.BossDashMarked?.Invoke(gameObject, dashFrom, dashTo, aim);
                fired++;
            }
            if (time < 3f * every)
            {
                float t = (time - (fired - 1) * every - aim) / length;
                if (t > 0f) Position = Vector2.Lerp(dashFrom, dashTo, t);
                return;
            }
            if (fired == 3) { fired++; FaceTarget(); }
            if (time > attack.windows[3].start - 0.12f && time < attack.windows[3].start) Advance(16f * Time.fixedDeltaTime);
        }

        private void TickAnarchy(BossAttackDefinition attack, float time, float dt)
        {
            float leap = 1.55f, slam = attack.windows[4].start;
            if (time < leap)
            {
                int beat = Mathf.FloorToInt(time / 0.34f);
                if (beat > fired - 1 && beat < 4) { fired++; FaceTarget(); }
                if (beat < 4 && time - beat * 0.34f < 0.2f) Advance(attack.moveSpeed * dt);
                return;
            }
            if (fired < 9)
            {
                fired = 9;
                FaceTarget();
                dashFrom = Position;
                landing = Clamped(TargetPosition.x, FloorY);
                GameEvents.BossTelegraph?.Invoke(gameObject, AnarchyLanding, slam - time);
            }
            Position = time >= slam ? landing : Arc(dashFrom, landing, 5f, (time - leap) / (slam - leap));
        }

        // ---------------------------------------------------------------- what he throws

        private void Lid(BossAttackDefinition attack)
        {
            BossHazard lid = Hazard(BossHazardKind.Lid, attack, lidDamage, new Vector2(Mathf.Clamp(Position.x + Facing, MinX - EdgeReach, MaxX + EdgeReach), FloorY + 0.75f), new Vector2(Facing * lidSpeed, 0f), lidSize, 0f, 12f,
                hitOffset: new Vector2(0f, -0.2f));
            if (lid != null) lid.Bounce(Act >= PitAct ? 3 : 2, MinX - 0.2f, MaxX + 0.2f);
        }

        private void Bomb(BossAttackDefinition attack, float x, int index)
        {
            float at = Mathf.Clamp(x, MinX, MaxX), delay = bombFlight + bombFuse + (index + 1) * 0.12f;
            bool rolls = GrowthLevel >= BossGrowth.Twist;
            BossHazard cracker = Hazard(BossHazardKind.Cracker, attack, 0f, new Vector2(at, FloorY + 0.4f), Vector2.zero, Vector2.one * 0.5f, rolls ? bombFlight : delay, 0.02f, harmless: true);
            if (cracker != null) cracker.Lob(Position + new Vector2(Facing * 0.7f, 1.4f), bombFlight, 2.4f);
            if (rolls) landingCrackers.Add(new Fizz { x = at, left = bombFlight, fuse = delay - bombFlight });
            else Explosion(attack, at, delay);
        }

        private void Explosion(BossAttackDefinition attack, float x, float delay) =>
            Hazard(BossHazardKind.Blast, attack, bombDamage, new Vector2(x, FloorY + 1.5f), Vector2.zero, bombSize, delay, 0.16f, 0.2f, new Vector2(0f, bombSize.y * 0.5f - 1.5f));

        private void Scraps(BossAttackDefinition attack, int each)
        {
            for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i < each; i++)
                {
                    BossHazard scrap = Hazard(BossHazardKind.Scrap, attack, scrapDamage, Clamped(Position.x + side * 0.8f, FloorY + 0.9f), new Vector2(side * (4f + i * 3f), 10f - i * 1.6f), Vector2.one * 0.6f, 0f, 3f);
                    if (scrap != null) scrap.Fall(scrapGravity);
                }
        }

        /// <summary>A row of bottles across the whole place with one gap in it. The gap moves on with every row.</summary>
        private void Volley(BossAttackDefinition attack)
        {
            float half = bottleGap * 0.5f;
            if (fired == 0) gapAt = Mathf.Clamp(TargetPosition.x, MinX + half, MaxX - half);
            else
            {
                float way = Rng.NextDouble() < 0.5 ? -1f : 1f;
                if (gapAt + way * bottleShift < MinX + half || gapAt + way * bottleShift > MaxX - half) way = -way;
                gapAt += way * bottleShift;
            }
            fired++;
            for (float x = MinX - 0.4f; x <= MaxX + 0.4f; x += bottleSpacing)
                if (Mathf.Abs(x - gapAt) > half) Hazard(BossHazardKind.Bottle, attack, bottleDamage, new Vector2(x, FloorY + bottleHeight), Vector2.down * bottleSpeed, new Vector2(0.6f, 0.7f), 0.05f, 3f);
        }

        // ---------------------------------------------------------------- the bins

        private void Rest(float seconds)
        {
            hunt = Hunt.Rest;
            huntLeft = seconds;
            Play("hidden");
        }

        private void TickHunt(BossAttackDefinition attack, float dt)
        {
            huntLeft -= dt;
            if (hunt == Hunt.Rattle && tosses > 0 && CanAct && (tossIn -= dt) <= 0f) Toss(attack);
            if (huntLeft > 0f || !CanAct) return;
            switch (hunt)
            {
                case Hunt.Rest: Rattle(attack); break;
                case Hunt.Rattle:
                    hunt = Hunt.Pop;
                    huntLeft = popSeconds;
                    FaceTarget();
                    Play("pop", popSeconds);
                    break;
                case Hunt.Pop:
                    hunt = Hunt.Gloat;
                    huntLeft = gloatSeconds;
                    Play("gloat");
                    break;
                default: Rest(duckSeconds); break;
            }
        }

        /// <summary>His bin shows a tail, the others a burning fuse. He never uses the same one twice in a row.</summary>
        private void Rattle(BossAttackDefinition attack)
        {
            hunt = Hunt.Rattle;
            huntLeft = rattle[Mathf.Clamp(Catches, 0, rattle.Length - 1)];
            float first = RaisedStage.x - 2f * binSpacing;
            var free = new List<int>();
            for (int i = 0; i < 5; i++) if (!Burning(first + i * binSpacing)) free.Add(i);
            if (free.Count > 1) free.Remove(bin);
            bin = free[Rng.Next(free.Count)];
            free.Remove(bin);
            Position = new Vector2(first + bin * binSpacing, FloorY);
            Hazard(BossHazardKind.BinRat, attack, binDamage, new Vector2(Position.x, FloorY + 1.25f), Vector2.zero, new Vector2(3.4f, 1.9f), huntLeft, 0.16f, 0.3f, new Vector2(0f, 0.2f));
            tosses = Mathf.Min(3, 1 + Catches);
            tossIn = tossFirst;
            int bombs = Mathf.Min(free.Count, Mathf.Min(3, 1 + Catches));
            for (int i = 0; i < bombs; i++)
            {
                int pick = Rng.Next(free.Count);
                // Each has its own part of the range, so no two go off together.
                float fuse = Mathf.Lerp(binFuse.x, binFuse.y, (i + (float)Rng.NextDouble()) / bombs);
                Hazard(BossHazardKind.BinBomb, attack, binBombDamage, new Vector2(first + free[pick] * binSpacing, FloorY + 3f), Vector2.zero, binBombSize, fuse, 0.3f, 0.25f, new Vector2(0f, -0.3f));
                free.RemoveAt(pick);
            }
        }

        private bool Burning(float x)
        {
            for (int i = 0; i < hazards.All.Count; i++)
            {
                BossHazard h = hazards.All[i];
                if (h.InUse && h.Spec.Kind == BossHazardKind.BinBomb && Mathf.Abs(h.Position.x - x) < 0.1f) return true;
            }
            return false;
        }

        /// <summary>Garbage out of the bin he sits in, in an arc: the first right at Funky, the others around him.</summary>
        private void Toss(BossAttackDefinition attack)
        {
            tosses--;
            tossIn = tossEvery;
            bool straight = tosses == Mathf.Min(3, 1 + Catches) - 1;
            var from = new Vector2(Position.x, FloorY + 2f);
            float to = Mathf.Clamp(TargetPosition.x + (straight ? 0f : ((float)Rng.NextDouble() * 2f - 1f) * tossSpread), MinX, MaxX);
            var speed = new Vector2((to - from.x) / tossFlight, (0.7f - 2f + 0.5f * scrapGravity * tossFlight * tossFlight) / tossFlight);
            BossHazard trash = Hazard(tosses % 2 == 0 ? BossHazardKind.Scrap : BossHazardKind.Bottle, attack, scrapDamage, from, speed, Vector2.one * 0.6f, 0f, 3f);
            if (trash != null) trash.Fall(scrapGravity);
        }

        // ---------------------------------------------------------------- the pipes

        private void TickPipes(BossAttackDefinition attack, float time)
        {
            float edge = pipeSide > 0 ? MaxX + 2.5f : MinX - 2.5f;
            if (time < pipeEnter)
            {
                Position = Arc(moveFrom, new Vector2(edge, FloorY), 0.8f, time / pipeEnter);
                return;
            }
            float every = pipeWarning + pipeCross, inside = time - pipeEnter;
            int pass = Mathf.FloorToInt(inside / every);
            if (pass >= attack.windows.Count)
            {
                // Out of the last mouth with a roll, back into the fight.
                if (fired <= attack.windows.Count * 2) { fired = 99; dashFrom = Clamped(edge, Position.y); Face(-pipeSide); Play("attack_" + PipeRun); }
                Position = Vector2.Lerp(dashFrom, Clamped(edge - pipeSide * 3f, FloorY), (inside - attack.windows.Count * every) / 0.3f);
                return;
            }
            float t = inside - pass * every;
            if (fired == pass * 2)
            {
                fired++;
                pipeOut = PipePattern[pipes++ % PipePattern.Length];
                Position = new Vector2(edge, FloorY + (pipeOut ? pipeHigh : 0f));
                Play("hidden");
                GameEvents.PipeWarned?.Invoke(gameObject, pipeOut, pipeWarning);
            }
            if (t < pipeWarning) return;
            if (fired == pass * 2 + 1)
            {
                fired++;
                pipeSide = -pipeSide;
                Face(pipeSide);
                Play("attack_" + PipeRun);
                dashFrom = Position;
                dashTo = new Vector2(pipeSide > 0 ? MaxX + 2.5f : MinX - 2.5f, Position.y);
            }
            Position = Vector2.Lerp(dashFrom, dashTo, (t - pipeWarning) / pipeCross);
        }

        protected override bool LoopsWhileActive(BossAttackDefinition attack) => attack.id == PipeRun || base.LoopsWhileActive(attack);

        // ---------------------------------------------------------------- acts

        protected override void OnTransitionStarted()
        {
            base.OnTransitionStarted();
            GiveBack();
            landingCrackers.Clear();
            hunt = Hunt.None;
            if (Act == BinsAct) Catches = 0;
            nextGeyserAt = 2.6f;
            geysers = 0;
            if (dragged) Play("caught", caughtSeconds);
            // The last bin takes the street with it.
            if (Act == SewerAct) GameEvents.BinBlownOut?.Invoke(new Vector2(Position.x, FloorY));
        }

        protected override float TransitionLead => Act == SewerAct ? 0.02f : base.TransitionLead;

        protected override void OnActStarted()
        {
            if (Act == SewerAct && dragged)
            {
                dragged = false;
                EnterStagger(draggedSeconds);
                return;
            }
            base.OnActStarted();
        }
    }
}
