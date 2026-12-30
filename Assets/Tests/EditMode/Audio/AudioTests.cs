using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    public class AudioTests
    {
        private static HashSet<string> RenderedIds() => new HashSet<string>(
            Directory.GetFiles(Path.Combine(Application.dataPath, "Audio"), "*.wav", SearchOption.AllDirectories)
                .Select(Path.GetFileNameWithoutExtension)
                .SelectMany(f => new[] { f, Regex.Replace(f, @"_\d+$", "") }));   // variations share an id, routines have their own

        [Test]
        public void EveryNamedRouteHasARenderedSound()
        {
            HashSet<string> ids = RenderedIds();
            IEnumerable<string> routes = typeof(AudioRoutes).GetFields().Where(f => f.IsLiteral && f.FieldType == typeof(string) && f.Name != nameof(AudioRoutes.FunkyMovePrefix))
                .Select(f => (string)f.GetRawConstantValue());
            Assert.That(routes.Where(r => !ids.Contains(r)), Is.Empty);
        }

        [Test]
        public void EveryGoatAttackHasATelegraphAndAnImpact()
        {
            HashSet<string> ids = RenderedIds();
            string voice = AudioRoutes.BossVoice(BossIds.MetalGoat);
            foreach (string attack in new[] { MetalGoatBoss.HornRush, MetalGoatBoss.IronCleave, MetalGoatBoss.ForgeHammer, MetalGoatBoss.SteelTempest, MetalGoatBoss.Apocalypse, MetalGoatBoss.InfernalSolo })
            {
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, attack, true)));
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, attack, false)));
            }
            foreach (string name in new[] { "skull", "shockwave", "act_change", "defeat" }) Assert.That(ids, Does.Contain(AudioRoutes.BossSound(voice, name)));
            Assert.That(ids, Does.Contain(AudioRoutes.Dialogue(voice)));
        }

        [Test]
        public void EveryHawkAttackHasATelegraphAndAnImpact()
        {
            HashSet<string> ids = RenderedIds();
            string voice = AudioRoutes.BossVoice(BossIds.SynthHawk);
            var hawk = UnityEngine.ScriptableObject.CreateInstance<BossDefinition>();
            SynthHawkContent.Fill(hawk);
            foreach (BossAttackDefinition a in hawk.attacks)
            {
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, a.id, true)));
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, a.id, false)));
            }
            foreach (string name in new[] { "act_change", "defeat" }) Assert.That(ids, Does.Contain(AudioRoutes.BossSound(voice, name)));
            Assert.That(ids, Does.Contain(AudioRoutes.Dialogue(voice)));
            foreach (string id in MoveIds.SynthHawk.Append(MoveTechIds.PhaseShift)) Assert.That(ids, Does.Contain(AudioRoutes.Remix(id)), id);
            UnityEngine.Object.DestroyImmediate(hawk);
        }

        [Test]
        public void EveryKurtAttackActAndEchoHasASound()
        {
            HashSet<string> ids = RenderedIds();
            string voice = AudioRoutes.BossVoice(BossIds.KurtCrowbain);
            var kurt = UnityEngine.ScriptableObject.CreateInstance<BossDefinition>();
            KurtCrowbainContent.Fill(kurt);
            foreach (BossAttackDefinition a in kurt.attacks)
            {
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, a.id, true)));
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, a.id, false)));
            }
            foreach (BossHazardKind kind in new[] { BossHazardKind.EchoCut, BossHazardKind.EchoSlam, BossHazardKind.WaveLow, BossHazardKind.WaveHigh, BossHazardKind.Bird, BossHazardKind.Surge, BossHazardKind.Girder })
                Assert.That(ids, Does.Contain(AudioRoutes.Hazard(voice, kind)));
            for (int act = 2; act <= 5; act++) Assert.That(ids, Does.Contain(AudioRoutes.ActMusic(BossIds.KurtCrowbain, act)));
            foreach (string name in new[] { "act_change", "defeat", "absorb" }) Assert.That(ids, Does.Contain(AudioRoutes.BossSound(voice, name)));
            foreach (string id in new[] { AudioRoutes.Dialogue(voice), AudioRoutes.SeaAmbience, AudioRoutes.GarageOpen, kurt.outerMusicId, kurt.duelMusicId }) Assert.That(ids, Does.Contain(id));
            foreach (string id in MoveIds.KurtCrowbain.Append(MoveTechIds.ShoulderRush)) Assert.That(ids, Does.Contain(AudioRoutes.Remix(id)), id);
            UnityEngine.Object.DestroyImmediate(kurt);
        }

        [Test]
        public void EveryPeacockAttackActAndHazardHasASound()
        {
            HashSet<string> ids = RenderedIds();
            string voice = AudioRoutes.BossVoice(BossIds.BassPeacock);
            var bird = UnityEngine.ScriptableObject.CreateInstance<BossDefinition>();
            BassPeacockContent.Fill(bird);
            foreach (BossAttackDefinition a in bird.attacks)
            {
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, a.id, true)));
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, a.id, false)));
            }
            foreach (BossHazardKind kind in new[] { BossHazardKind.Feather, BossHazardKind.WaveLow, BossHazardKind.EchoCut, BossHazardKind.Girder, BossHazardKind.Ring, BossHazardKind.BarTall, BossHazardKind.BarLow })
                Assert.That(ids, Does.Contain(AudioRoutes.Hazard(voice, kind)));
            for (int act = 2; act <= 5; act++) Assert.That(ids, Does.Contain(AudioRoutes.ActMusic(BossIds.BassPeacock, act)));
            foreach (string name in new[] { "act_change", "defeat", "gleam", "crash" }) Assert.That(ids, Does.Contain(AudioRoutes.BossSound(voice, name)));
            foreach (string id in new[] { AudioRoutes.Dialogue(voice), bird.outerMusicId, bird.duelMusicId, AudioRoutes.Remix(MoveTechIds.BassLeap) + "_land" }) Assert.That(ids, Does.Contain(id));
            foreach (string id in MoveIds.BassPeacock.Append(MoveTechIds.BassLeap)) Assert.That(ids, Does.Contain(AudioRoutes.Remix(id)), id);
            UnityEngine.Object.DestroyImmediate(bird);
        }

        [Test]
        public void EveryBambooAttackActAndHazardHasASound()
        {
            HashSet<string> ids = RenderedIds();
            string voice = AudioRoutes.BossVoice(BossIds.McBamboo);
            var panda = UnityEngine.ScriptableObject.CreateInstance<BossDefinition>();
            McBambooContent.Fill(panda);
            foreach (BossAttackDefinition a in panda.attacks)
            {
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, a.id, true)));
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, a.id, false)));
            }
            foreach (BossHazardKind kind in new[] { BossHazardKind.Word, BossHazardKind.WaveLow, BossHazardKind.Vinyl, BossHazardKind.Tag, BossHazardKind.Fist, BossHazardKind.Train, BossHazardKind.SignalLow, BossHazardKind.SignalHigh })
                Assert.That(ids, Does.Contain(AudioRoutes.Hazard(voice, kind)));
            foreach (string name in new[] { "act_change", "defeat", "guard", "scratchback", "signal_warn", "crash" }) Assert.That(ids, Does.Contain(AudioRoutes.BossSound(voice, name)));
            foreach (string id in new[] { AudioRoutes.Dialogue(voice), panda.outerMusicId, panda.duelMusicId, AudioRoutes.WordReturn, AudioRoutes.TrainAmbience, AudioRoutes.SubwayAmbience, AudioRoutes.Remix(MoveTechIds.Parry) + "_hit" }) Assert.That(ids, Does.Contain(id));
            foreach (string id in MoveIds.McBamboo.Concat(MoveIds.Routines).Append(MoveTechIds.Parry)) Assert.That(ids, Does.Contain(AudioRoutes.Remix(id)), id);
            UnityEngine.Object.DestroyImmediate(panda);
        }

        [Test]
        public void EveryRatAttackActAndHazardHasASound()
        {
            HashSet<string> ids = RenderedIds();
            string voice = AudioRoutes.BossVoice(BossIds.PunkRat);
            var rat = UnityEngine.ScriptableObject.CreateInstance<BossDefinition>();
            PunkRatContent.Fill(rat);
            foreach (BossAttackDefinition a in rat.attacks)
            {
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, a.id, true)));
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, a.id, false)));
            }
            for (int act = 1; act <= 5; act++) Assert.That(ids, Does.Contain(AudioRoutes.ActMusic(BossIds.PunkRat, act)));
            for (BossHazardKind kind = BossHazardKind.Lid; kind <= BossHazardKind.Billboard; kind++)
                foreach (string id in new[] { AudioRoutes.Hazard(voice, kind), AudioRoutes.HazardWarning(voice, kind) })
                    if (id != null) Assert.That(ids, Does.Contain(id));
            foreach (string name in new[] { "act_change", "defeat", "clang", "caught", "pipe_warn_low", "pipe_warn_high", "pant", "drink", "steal", "laugh", "crash" }) Assert.That(ids, Does.Contain(AudioRoutes.BossSound(voice, name)));
            foreach (string id in new[] { AudioRoutes.Dialogue(voice), rat.outerMusicId, rat.duelMusicId, AudioRoutes.SewerAmbience, AudioRoutes.FlaskBack }) Assert.That(ids, Does.Contain(id));
            foreach (string id in MoveIds.PunkRat.Append(MoveTechIds.Scurry)) Assert.That(ids, Does.Contain(AudioRoutes.Remix(id)), id);
            UnityEngine.Object.DestroyImmediate(rat);
        }

        [Test]
        public void EveryOwlAttackActAndHazardHasASound()
        {
            HashSet<string> ids = RenderedIds();
            string voice = AudioRoutes.BossVoice(BossIds.EmoOwl);
            Assert.AreEqual("owl", voice);
            var owl = UnityEngine.ScriptableObject.CreateInstance<BossDefinition>();
            EmoOwlContent.Fill(owl);
            foreach (string id in owl.attacks.Select(a => a.id).Append(EmoOwlBoss.NightTerror))
            {
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, id, true)));
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, id, false)));
            }
            for (int act = 1; act <= 5; act++) Assert.That(ids, Does.Contain(AudioRoutes.ActMusic(BossIds.EmoOwl, act)));
            for (BossHazardKind kind = BossHazardKind.Quill; kind <= BossHazardKind.Shade; kind++) Assert.That(ids, Does.Contain(AudioRoutes.Hazard(voice, kind)), kind.ToString());
            foreach (string name in new[] { "act_change", "defeat", "hold", "glint", "silence_broken", "glide", "eyes", "bell_dull", "bell_break", "deaf", "moth_die", "candle", "page", "crash" }) Assert.That(ids, Does.Contain(AudioRoutes.BossSound(voice, name)));
            for (int ring = 1; ring <= 3; ring++) Assert.That(ids, Does.Contain(AudioRoutes.Bell(ring)));
            foreach (string id in new[] { AudioRoutes.Dialogue(voice), owl.outerMusicId, owl.duelMusicId, AudioRoutes.SceneAmbience(BossIds.EmoOwl), AudioRoutes.ActAmbience(BossIds.EmoOwl, 2), AudioRoutes.Showcase(BossIds.EmoOwl), "sfx.remix.owl.special", "sfx.remix.owl.special_hit" }) Assert.That(ids, Does.Contain(id));
            foreach (string id in MoveIds.EmoOwl.Append(MoveTechIds.ShadowGlide)) Assert.That(ids, Does.Contain(AudioRoutes.Remix(id)), id);
            Assert.AreEqual(owl.outerMusicId, AudioRoutes.SceneMusic(BossIds.EmoOwl));
            Assert.AreEqual(owl.duelMusicId, AudioRoutes.ActMusic(BossIds.EmoOwl, 1));
            UnityEngine.Object.DestroyImmediate(owl);
        }

        [Test]
        public void EveryFlamingoAttackActAndHazardHasASound()
        {
            HashSet<string> ids = RenderedIds();
            string voice = AudioRoutes.BossVoice(BossIds.ElectroPopFlamingo);
            Assert.AreEqual("pop", voice);
            var her = UnityEngine.ScriptableObject.CreateInstance<BossDefinition>();
            ElectroPopFlamingoContent.Fill(her);
            foreach (string id in her.attacks.Select(a => a.id).Append(ElectroPopFlamingoBoss.Paparazzi).Where(id => id != ElectroPopFlamingoBoss.NovaLanding))
            {
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, id, true)));
                Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, id, false)));
                for (int swing = 0; swing < 5; swing++) { string blow = AudioRoutes.BossSwing(voice, id, swing); if (blow != null) Assert.That(ids, Does.Contain(blow)); }
            }
            Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(voice, ElectroPopFlamingoBoss.NovaLanding, true)));
            for (int act = 1; act <= 5; act++) Assert.That(ids, Does.Contain(AudioRoutes.ActMusic(BossIds.ElectroPopFlamingo, act)));
            Assert.That(Enumerable.Range(1, 5).Select(act => AudioRoutes.ActMusic(BossIds.ElectroPopFlamingo, act)), Is.Unique, "every act has a song of its own");
            for (BossHazardKind kind = BossHazardKind.Star; kind <= BossHazardKind.FloorStar; kind++)
            {
                string born = AudioRoutes.HazardWarning(voice, kind, null), goes = AudioRoutes.Hazard(voice, kind);
                Assert.IsTrue(born != null || goes != null, kind + " is silent");
                foreach (string id in new[] { born, goes }) if (id != null) Assert.That(ids, Does.Contain(id), kind.ToString());
            }
            for (int light = 1; light <= AudioRoutes.Cheers; light++) Assert.That(ids, Does.Contain(AudioRoutes.Cheer(light)));
            foreach (string name in new[] { "act_change", "defeat", "step", "copy_out", "copy_break", "panel", "miss", "perch_down", "slow", "camera_warn", "camera", "pose_ok", "spotlight_on", "platform_on", "platform_off", "spin_high", "spin_low", "crash", "floor_out" })
                Assert.That(ids, Does.Contain(AudioRoutes.BossSound(voice, name)));
            foreach (string id in new[] { AudioRoutes.Dialogue(voice), her.outerMusicId, her.duelMusicId, AudioRoutes.StudioAmbience, AudioRoutes.ClubAmbience, AudioRoutes.Travel(PassageKind.Ride, voice), AudioRoutes.TravelStart(PassageKind.Fall, voice), AudioRoutes.Showcase(BossIds.ElectroPopFlamingo), "sfx.remix.pop.special", "sfx.remix.pop.special_hit" }) Assert.That(ids, Does.Contain(id));
            foreach (string id in MoveIds.Flamingo.Append(MoveTechIds.SpotlightStep)) Assert.That(ids, Does.Contain(AudioRoutes.Remix(id)), id);
            Assert.AreEqual(her.outerMusicId, AudioRoutes.SceneMusic(BossIds.ElectroPopFlamingo));
            Assert.AreEqual(her.duelMusicId, AudioRoutes.ActMusic(BossIds.ElectroPopFlamingo, 1));
            UnityEngine.Object.DestroyImmediate(her);
        }

        [Test]
        public void HerKicksAreCountedAndTheLastOneIsTheBigOne()
        {
            string[] Heard(string attack, int blows) => Enumerable.Range(0, blows).Select(i => AudioRoutes.BossSwing("pop", attack, i)).ToArray();
            Assert.AreEqual(new[] { "sfx.pop.kick_1", "sfx.pop.kick_2", "sfx.pop.flash_dance.impact" }, Heard(ElectroPopFlamingoBoss.FlashDance, 3));
            Assert.AreEqual(new[] { "sfx.pop.kick_1", "sfx.pop.kick_2", "sfx.pop.kick_3", "sfx.pop.supernova_finale.impact" }, Heard(ElectroPopFlamingoBoss.SupernovaFinale, 4));
            Assert.AreEqual(new[] { "sfx.pop.copycat.impact", "sfx.pop.kick_1", "sfx.pop.kick_2", "sfx.pop.kick_3" }, Heard(ElectroPopFlamingoBoss.Copycat, 4));
            Assert.AreEqual(new[] { "sfx.owl.last_song.impact", null }, new[] { AudioRoutes.BossSwing("owl", EmoOwlBoss.LastSong, 0), AudioRoutes.BossSwing("owl", EmoOwlBoss.LastSong, 1) });
        }

        /// <summary>Move and Move Tech have the same name. They must not share a sound.</summary>
        [Test]
        public void HerStepSoundsDifferentAsMoveAndAsMoveTech() =>
            Assert.AreNotEqual(AudioRoutes.Remix(MoveIds.SpotlightStepRemix), AudioRoutes.Remix(MoveTechIds.SpotlightStep));

        [Test]
        public void SoundsTimedFromTheStartOfTheMoveStartWithIt()
        {
            foreach (string id in MoveIds.EmoOwl.Concat(MoveIds.Flamingo)) Assert.IsTrue(AudioRoutes.StartsWithTheMove(id), id);
            Assert.IsFalse(AudioRoutes.StartsWithTheMove(MoveIds.HornRushRemix));
            Assert.IsFalse(AudioRoutes.StartsWithTheMove(null));
        }

        [Test]
        public void OnlyTheOwlsBridgeFallsApartOnTheRun()
        {
            HashSet<string> ids = RenderedIds();
            Assert.IsTrue(AudioRoutes.IsBridge(PassageKind.Run, "owl"));
            Assert.IsFalse(AudioRoutes.IsBridge(PassageKind.Fall, "owl"));
            Assert.IsNull(AudioRoutes.Travel(PassageKind.Run, "goat"));
            Assert.AreEqual(AudioRoutes.BridgeCollapse, AudioRoutes.Travel(PassageKind.Run, "owl"));
            foreach (string id in new[] { AudioRoutes.BridgeMusic, AudioRoutes.BridgeCollapse, AudioRoutes.BridgeCrumble }) Assert.That(ids, Does.Contain(id));
        }

        [Test]
        public void NothingSoundsOverTheGlint()
        {
            Assert.IsNull(AudioRoutes.Telegraph("owl", EmoOwlBoss.FeatherLanding, EmoOwlBoss.FallingFeather));
            Assert.IsNull(AudioRoutes.Telegraph("owl", EmoOwlBoss.SongLanding, EmoOwlBoss.LastSong));
            Assert.IsNotNull(AudioRoutes.Telegraph("owl", EmoOwlBoss.FallingFeather, null));
            string glint = Path.Combine(Application.dataPath, "Audio/Sfx/sfx.owl.glint.wav");
            Assert.AreEqual(EmoOwlBoss.Glint, (new FileInfo(glint).Length - 44) / 2 / 32000f, 0.002f, "it ends when the blow lands");
        }

        [Test]
        public void OneFileHoldsAllSwingsOfTheLastSong()
        {
            Assert.IsTrue(AudioRoutes.IsSwingHeard(EmoOwlBoss.LastSong, true));
            Assert.IsFalse(AudioRoutes.IsSwingHeard(EmoOwlBoss.LastSong, false));
            Assert.IsFalse(AudioRoutes.IsSwingHeard(EmoOwlBoss.MoonlitLament, false));
            Assert.IsTrue(AudioRoutes.IsSwingHeard(EmoOwlBoss.MidnightWaltz, false));
            Assert.IsTrue(AudioRoutes.IsSwingHeard(PunkRatBoss.Gnaw, false));
        }

        [Test]
        public void NobodyCheersForTheOwlAndHisBellFallsWithHim()
        {
            Assert.IsFalse(AudioRoutes.IsCheered(AudioRoutes.ActAmbience(BossIds.EmoOwl, 5)));
            Assert.IsFalse(AudioRoutes.IsCheered(null));
            Assert.IsTrue(AudioRoutes.IsCheered(AudioRoutes.ActAmbience(BossIds.PunkRat, 4)));
            Assert.AreEqual("sfx.owl.bell_break", AudioRoutes.TravelStart(PassageKind.Fall, "owl"));
            Assert.AreEqual(AudioRoutes.TravelBreak, AudioRoutes.TravelStart(PassageKind.Fall, "punk"));
            Assert.AreEqual(AudioRoutes.TravelBreak, AudioRoutes.TravelStart(PassageKind.Run, "owl"));
        }

        [Test]
        public void TheHeldBreathIsHeardOnceAndOnlyIfThePauseLasts()
        {
            var breath = new HeldBreath();
            Assert.IsFalse(breath.Tick(1f), "nobody holds anything");
            breath.Begin();
            Assert.IsTrue(breath.IsHeld);
            Assert.IsFalse(breath.Tick(0.02f), "it may be no Pause at all");
            Assert.IsTrue(breath.Tick(0.05f));
            Assert.IsFalse(breath.Tick(0.05f), "once");
            breath.End();
            Assert.IsFalse(breath.IsHeld);
            breath.Begin();
            breath.End();
            Assert.IsFalse(breath.Tick(0.2f), "a Pause of no length");
        }

        [Test]
        public void AForgottenPauseGivesTheMusicBack()
        {
            var breath = new HeldBreath();
            breath.Begin();
            for (int i = 0; i < 70; i++) breath.Tick(0.1f);
            Assert.IsFalse(breath.IsHeld);
        }

        /// <summary>The jukebox lists every song a fight plays, and nothing that does not exist.</summary>
        [Test]
        public void EveryBossRecordIsComplete()
        {
            HashSet<string> ids = RenderedIds();
            foreach (string boss in new[] { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo, BossIds.PunkRat, BossIds.EmoOwl, BossIds.ElectroPopFlamingo })
            {
                string[] songs = UI.TrackCatalog.Of(boss).Select(t => t.Id).ToArray();
                foreach (string song in songs) Assert.That(ids, Does.Contain(song));
                Assert.That(songs, Does.Contain(AudioRoutes.LoungeMusic(boss)));
                for (int act = 1; act <= 5; act++) Assert.That(songs, Does.Contain(AudioRoutes.ActMusic(boss, act)));
                Assert.That(songs, Is.Unique);
            }
        }

        [Test]
        public void EveryGoatRemixHasASound()
        {
            HashSet<string> ids = RenderedIds();
            foreach (string id in new[] { MoveIds.HornRushRemix, MoveIds.IronCleaveRemix, MoveIds.ForgeHammerRemix, MoveIds.SteelTempestRemix, MoveIds.ApocalypseRemix, MoveTechIds.IronGuard })
                Assert.That(ids, Does.Contain(AudioRoutes.Remix(id)), id);
            Assert.That(ids, Does.Contain(AudioRoutes.Remix(MoveTechIds.IronGuard) + "_hit"));
        }

        [Test]
        public void ScenesMapToMusic()
        {
            Assert.AreEqual("music.title", AudioRoutes.SceneMusic("MainMenu"));
            Assert.AreEqual("music.shrine", AudioRoutes.SceneMusic("Hub"));
            Assert.AreEqual("music.select", AudioRoutes.SceneMusic("LevelSelect"));
            Assert.AreEqual("music.metal.lounge", AudioRoutes.SceneMusic("Metal"));
            Assert.AreEqual("music.metal.duel", AudioRoutes.DuelMusic(BossIds.MetalGoat));
            Assert.IsNull(AudioRoutes.SceneMusic("SampleScene"));
        }

        [Test]
        public void TheParadeHasItsOwnSounds()
        {
            var library = Resources.Load<AudioLibrary>(AudioLibrary.ResourcePath);
            string roll = AudioRoutes.Travel(PassageKind.Run, "pop");
            Assert.AreEqual(AudioRoutes.Parade("roll"), roll);
            Assert.IsNull(AudioRoutes.RunMusic(PassageKind.Run, "pop"), "her song goes on");
            Assert.IsTrue(library.TryGet(roll, out AudioEntry ball) && ball.loop);
            foreach (string name in new[] { "land", "dark", "crumble", "cannon", "drum", "lift" })
                Assert.IsTrue(library.TryGet(AudioRoutes.Parade(name), out AudioEntry e) && !e.loop, name);
            for (int i = 1; i <= AudioRoutes.ParadeNotes; i++) Assert.IsTrue(library.Contains(AudioRoutes.Parade("tile_" + i)), "tile " + i);
        }

        [Test]
        public void TheTilesAreAScaleUpAndDown() =>
            Assert.AreEqual("1 2 3 4 5 6 5 4 3 2 1 2", string.Join(" ", Enumerable.Range(0, 12).Select(i => AudioRoutes.ParadeTile(i).Substring(AudioRoutes.Parade("tile_").Length))));

        [Test]
        public void TheBallIsLouderTheNearerItIs()
        {
            Assert.AreEqual(1f, ParadeCourse.RollLevel(0.6f), 0.001f);
            Assert.Greater(ParadeCourse.RollLevel(3f), ParadeCourse.RollLevel(5f));
            Assert.That(ParadeCourse.RollLevel(20f), Is.InRange(0.1f, 0.5f), "one always hears that it is there");
        }

        [Test]
        public void ARunThatIsAnActHasItsSong()
        {
            HashSet<string> ids = new HashSet<string>(Directory.GetFiles(Path.Combine(Application.dataPath, "Audio/Music"), "*.wav").Select(Path.GetFileNameWithoutExtension));
            Assert.AreEqual(AudioRoutes.BridgeMusic, AudioRoutes.RunMusic(PassageKind.Run, "owl"));
            Assert.AreEqual(AudioRoutes.ActMusic(BossIds.MainstreamMantis, 3), AudioRoutes.RunMusic(PassageKind.Run, "mantis"));
            Assert.That(ids, Does.Contain(AudioRoutes.RunMusic(PassageKind.Run, "mantis")));
            Assert.AreEqual("sfx.mantis.belt", AudioRoutes.Travel(PassageKind.Run, "mantis"));
            Assert.IsNull(AudioRoutes.RunMusic(PassageKind.Run, "goat"));
            Assert.IsNull(AudioRoutes.RunMusic(PassageKind.Fall, "mantis"));
        }

        [Test]
        public void TheLettersFollowTheSpeaker()
        {
            var library = Resources.Load<AudioLibrary>(AudioLibrary.ResourcePath);
            foreach (string boss in BossIds.Standard.Append(BossIds.MainstreamMantis))
            {
                string id = AudioRoutes.SpeakerVoice(BossCatalog.Find(boss).Name, "goat");
                Assert.AreEqual(AudioRoutes.Dialogue(AudioRoutes.BossVoice(boss)), id);
                Assert.IsTrue(library.Contains(id), id);
            }
            Assert.AreEqual(AudioRoutes.FunkyVoice, AudioRoutes.SpeakerVoice("Funky", "owl"));
            Assert.AreEqual("sfx.dialogue.owl", AudioRoutes.SpeakerVoice("Somebody", "owl"));
            Assert.AreEqual("sfx.dialogue.owl", AudioRoutes.SpeakerVoice(null, "owl"));
        }

        [TestCase("sfx.dummy.thud", 3)]
        [TestCase("sfx.dummy.creak", 2)]
        [TestCase("sfx.dummy.mat", 2)]
        [TestCase("sfx.shrine.dusk", 1)]
        [TestCase("sfx.shrine.door", 1)]
        public void TheShrineAndItsDummyHaveSounds(string id, int variations)
        {
            var library = Resources.Load<AudioLibrary>(AudioLibrary.ResourcePath);
            Assert.IsTrue(library.TryGet(id, out AudioEntry e), id);
            Assert.AreEqual(variations, e.clips.Length, id);
            Assert.IsFalse(e.loop, id);
        }

        [TestCase(HitOutcome.Hit, false, "sfx.hit.light")]
        [TestCase(HitOutcome.Killed, true, "sfx.hit.heavy")]
        [TestCase(HitOutcome.Guarded, true, "sfx.hit.guard")]
        [TestCase(HitOutcome.Evaded, false, "sfx.player.evade")]
        [TestCase(HitOutcome.Ignored, true, null)]
        public void ContactSoundFollowsOutcome(HitOutcome outcome, bool heavy, string expected) => Assert.AreEqual(expected, AudioRoutes.Contact(outcome, heavy));

        [TestCase("MainMenu")]
        [TestCase("Hub")]
        [TestCase("LevelSelect")]
        public void TheMusicOutsideTheFightsLoads(string scene)
        {
            var library = Resources.Load<AudioLibrary>(AudioLibrary.ResourcePath);
            string id = AudioRoutes.SceneMusic(scene);
            Assert.IsTrue(library.TryGet(id, out AudioEntry e), id);
            Assert.IsNotNull(e.clips.Single(), id);
            Assert.Greater(e.clips[0].length, 30f, id);
            Assert.IsTrue(e.loop, id);
        }

        [Test]
        public void LibraryFindsEntriesAndIgnoresUnknownIds()
        {
            var library = ScriptableObject.CreateInstance<AudioLibrary>();
            library.entries.Add(new AudioEntry { id = "sfx.a" });
            library.Rebuild();
            Assert.IsTrue(library.TryGet("sfx.a", out AudioEntry e));
            Assert.AreEqual("sfx.a", e.id);
            Assert.IsFalse(library.TryGet("sfx.b", out _));
            Assert.IsFalse(library.TryGet(null, out _));
            Object.DestroyImmediate(library);
        }

        [Test]
        public void VolumesAreSavedSeparatelyAndMasterKeepsTheOriginalKey()
        {
            var buses = new[] { AudioBus.Master, AudioBus.Music, AudioBus.Sfx };
            var had = buses.Select(b => PlayerPrefs.HasKey(AudioSettingsStore.Key(b))).ToArray();
            var old = buses.Select(AudioSettingsStore.Get).ToArray();
            try
            {
                AudioSettingsStore.Set(AudioBus.Master, 0.5f);
                AudioSettingsStore.Set(AudioBus.Music, 0.25f);
                AudioSettingsStore.Set(AudioBus.Sfx, 3f);
                Assert.AreEqual(0.5f, PlayerPrefs.GetFloat("MasterVolume"), 1e-4f);
                Assert.AreEqual(0.25f, AudioSettingsStore.Get(AudioBus.Music), 1e-4f);
                Assert.AreEqual(1f, AudioSettingsStore.Get(AudioBus.Sfx), 1e-4f);
            }
            finally
            {
                for (int i = 0; i < buses.Length; i++)
                    if (had[i]) AudioSettingsStore.Set(buses[i], old[i]); else PlayerPrefs.DeleteKey(AudioSettingsStore.Key(buses[i]));
            }
        }
    }
}
