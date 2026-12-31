using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FunkyMonkey.EditorTools
{
    /// <summary>
    /// Rebuilds the playable scenes from generated art and data. Running it replaces the contents of the scenes
    /// listed here, so hand edits to them are lost; adjust layouts, data or this class instead.
    /// </summary>
    public static class SceneAssembler
    {
        private const float ArenaOffset = 60f, ChaseOffset = 120f, ConcertOffset = 360f;
        /// <summary>Which way Funky runs from the Stampede. -1: left, with the goat coming from the right. 1 mirrors the whole course.</summary>
        private const int ChaseDirection = -1;

        [MenuItem("Funky Monkey/Rebuild Content And Scenes")]
        public static void BuildAll()
        {
            AssetDatabase.Refresh();
            CharacterArtImporter.ImportAll();
            VfxContentBuilder.Build();
            MoveContentBuilder.Build();
            BossContentBuilder.Build();
            AudioContentBuilder.Build();
            BuildResources();
            BuildScenes();
        }

        public static void BuildScenes()
        {
            EnvironmentBuilder.ClearCache();
            BuildMenu("MainMenu", typeof(UI.TitleScreen));
            BuildMenu("LevelSelect", typeof(UI.BossSelectScreen));
            BuildShrine();
            BuildMetal();
            BuildSynth();
            BuildGrunge();
            BuildDub();
            BuildRap();
            BuildPunk();
            BuildOwl();
            BuildPop();
            BuildMain();
            BuildTutorial();
            EndingBuilder.Build();
            UpdateBuildList();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Everything Funky can wear, throw and play, without touching a scene.</summary>
        [MenuItem("Funky Monkey/Rebuild Rewards")]
        public static void BuildRewards()
        {
            AssetDatabase.Refresh();
            CharacterArtImporter.ImportAll();
            VfxContentBuilder.Build();
            MoveContentBuilder.Build();
            AudioContentBuilder.Build();
            BuildResources();
            AssetDatabase.SaveAssets();
        }

        private const string DummyPath = "Assets/Data/Practice/PracticeDummy.asset";

        /// <summary>Only the Shrine, for work on it. The other scenes stay as they are.</summary>
        [MenuItem("Funky Monkey/Rebuild Shrine")]
        public static void BuildHub()
        {
            AssetDatabase.Refresh();
            EnvironmentBuilder.ClearCache();
            BuildShrine();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Only the tutorial. The other scenes stay as they are.</summary>
        [MenuItem("Funky Monkey/Rebuild Tutorial")]
        public static void BuildTutorialOnly()
        {
            AssetDatabase.Refresh();
            EnvironmentBuilder.ClearCache();
            BuildTutorial();
            UpdateBuildList();
            AssetDatabase.SaveAssets();
        }

        /// <summary>The rehearsal room with everything the tape needs. The room itself moves its pieces (TutorialRoom).</summary>
        private static void BuildTutorial()
        {
            CharacterArtImporter.Import("dummy_tutor", "dummy_tutor");
            CharacterArtImporter.Import("dummy_samurai", "dummy_samurai");
            BossDefinition dummyData = PracticeData("Assets/Data/Practice/TutorialDummy.asset", TutorialDummy.Fill);
            BossDefinition samuraiData = PracticeData("Assets/Data/Practice/TutorialSamurai.asset", ShowtimeDummy.Fill);
            AddPortrait(ShowtimeDummy.Id, "dummy_samurai");

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var area = new EnvironmentBuilder("tutorial_room", 0f);
            PlayerController player = Player(area.At(area.Data.spawns.player));
            View(player.transform, area.CameraRect, area.CameraRect);
            Common(1f);

            EnvironmentBuilder.Prop gateProp = area.FindProp("arena");
            GameObject gateObject = area.FindObject(gateProp.id);
            var gate = gateObject.AddComponent<BossGate>();
            GateFrames(gateObject, gate, area, gateProp);
            var blocker = new GameObject("GateBlocker") { layer = 8 };
            blocker.transform.position = new Vector3(gateProp.x - 0.6f, 9f, 0f);
            var blockerBox = blocker.AddComponent<BoxCollider2D>();
            blockerBox.size = new Vector2(0.4f, 24f);

            var dummyObject = new GameObject("TutorialDummy", typeof(TutorialDummy));
            dummyObject.transform.position = area.At(area.Data.spawns.dummy);
            BossFactory.Configure(dummyObject, dummyData, Anims("dummy_tutor"));

            var samuraiObject = new GameObject("DummySamurai", typeof(ShowtimeDummy));
            samuraiObject.transform.position = area.At(area.Data.spawns.boss);
            BossController samurai = BossFactory.Configure(samuraiObject, samuraiData, Anims("dummy_samurai"));
            samurai.arena = Limits(area);
            samuraiObject.SetActive(false);

            Vector2 top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f), middle = new Vector2(0.5f, 0.5f);
            var room = new GameObject("Room").AddComponent<TutorialRoom>();
            room.gate = gate;
            room.platform = area.Loose("riser_platform.png", 1, 128, 22, top)[0];
            room.chain = area.Loose("riser_chain.png", 1, 8, 64, bottom)[0];
            room.wall = area.Loose("tall_wall.png", 1, 48, 224, bottom)[0];
            room.rail = area.Loose("rail.png", 1, 960, 12, top)[0];
            room.modelBase = area.Loose("model_base.png", 1, 352, 20, bottom)[0];
            room.devices = area.Loose("model_devices.png", TutorialRoom.Devices * 2, 64, 80, bottom);
            room.cassette = area.Loose("cassette.png", 8, 32, 28, middle);
            room.marker = area.Loose("marker.png", 6, 24, 24, middle);

            var director = new GameObject("Tutorial").AddComponent<TutorialDirector>();
            director.player = player;
            director.dummy = dummyObject.GetComponent<TutorialDummy>();
            director.samuraiTemplate = samuraiObject.GetComponent<ShowtimeDummy>();
            director.room = room;
            Save(TutorialDirector.SceneName);
        }

        private static BossDefinition PracticeData(string path, System.Action<BossDefinition> fill)
        {
            var definition = AssetDatabase.LoadAssetAtPath<BossDefinition>(path);
            if (definition == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                AssetDatabase.Refresh();
                definition = ScriptableObject.CreateInstance<BossDefinition>();
                AssetDatabase.CreateAsset(definition, path);
            }
            fill(definition);
            EditorUtility.SetDirty(definition);
            return definition;
        }

        /// <summary>One picture more in the library, without building the others again.</summary>
        private static void AddPortrait(string id, string file)
        {
            var portraits = AssetDatabase.LoadAssetAtPath<PortraitLibrary>("Assets/Resources/PortraitLibrary.asset");
            if (portraits == null) return;
            Sprite sprite = CharacterArtImporter.SliceStrip($"Assets/Art/Portraits/{file}.png", 1, 96, 96, new Vector2(0.5f, 0.5f))[0];
            portraits.entries.RemoveAll(e => e.id == id);
            portraits.entries.Add(new PortraitLibrary.Entry { id = id, size = 96, sprite = sprite });
            EditorUtility.SetDirty(portraits);
        }

        /// <summary>Only the flamingo's scene, for work on her places and the parade.</summary>
        [MenuItem("Funky Monkey/Rebuild Flamingo")]
        public static void BuildFlamingo()
        {
            AssetDatabase.Refresh();
            EnvironmentBuilder.ClearCache();
            BuildPop();
            AssetDatabase.SaveAssets();
        }

        // ---------------------------------------------------------------- scenes

        private static void BuildShrine()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var area = new EnvironmentBuilder("shrine", 0f);
            PlayerController player = Player(area.At(area.Data.spawns.player));
            ArenaCamera view = View(player.transform, area.CameraRect, area.CameraRect);
            view.transform.position = new Vector3(player.transform.position.x, 3.6f, -10f);
            Common(1f);

            var ui = new GameObject("ShrineUi").AddComponent<UI.ShrineUi>();
            ShrineSpot altar = Trigger("LoadoutSpot", area.At(area.Data.spawns.loadout), new Vector2(3f, 3f)).AddComponent<ShrineSpot>();
            altar.kind = ShrineSpotKind.Loadout;
            altar.prompt = "Change combo";
            altar.ui = ui;

            EnvironmentBuilder.Prop gateProp = area.FindProp("venture");
            GameObject gateObject = area.FindObject(gateProp.id);
            var gate = gateObject.AddComponent<BossGate>();
            GateFrames(gateObject, gate, area, gateProp);
            ShrineSpot venture = Trigger("VentureSpot", area.At(area.Data.spawns.venture), new Vector2(3f, 3f)).AddComponent<ShrineSpot>();
            venture.kind = ShrineSpotKind.Venture;
            venture.prompt = "Venture";
            venture.ui = ui;
            venture.gate = gate;
            Device(area, "music", ShrineSpotKind.Music, "Music", ui);
            Device(area, "relics", ShrineSpotKind.Relics, "Relics", ui);
            Device(area, "rematch", ShrineSpotKind.Rematch, "Rematch", ui);
            Device(area, "closet", ShrineSpotKind.Closet, "Closet", ui);
            Katanas(area, ui);
            Gathering(area, player, view, ui);
            Practice(area);
            Save("Hub");
        }

        /// <summary>The terrace past the Venture gate. It is closed until all eight are beaten (ShrineGathering).</summary>
        private static void Gathering(EnvironmentBuilder area, PlayerController player, ArenaCamera view, UI.ShrineUi ui)
        {
            BuildGuests(area);
            float edge = area.FindObject("home_wall").transform.position.x;
            var wall = new GameObject("HomeWall") { layer = 8 };
            wall.transform.position = new Vector3(edge, 0f, 0f);
            var box = wall.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1f, 24f);
            box.offset = new Vector2(0f, 8f);
            Transform look = area.FindObject("home_wall").transform;
            look.SetParent(wall.transform, true);
            look.localPosition += new Vector3(0.25f, 0f, 0f);   // only the picture: its lighter rim would show at the edge of the view

            var gathering = new GameObject("Gathering").AddComponent<ShrineGathering>();
            gathering.player = player;
            gathering.view = view;
            gathering.ui = ui;
            gathering.homeWall = wall;
            gathering.entryX = edge - 0.9f;
            gathering.sun = GameObject.Find("Global Light 2D").GetComponent<Light2D>();
            gathering.sky = area.Root.transform.Find("Background/sky").GetComponent<SpriteRenderer>();
            gathering.far = area.Root.transform.Find("Background/far").GetComponent<SpriteRenderer>();
            gathering.doorX = area.Data.spawns.mantisDoor.x;
            gathering.wideBounds = area.CameraRect;
            Rect home = area.CameraRect;
            home.xMax = edge - 0.5f;
            view.outerBounds = view.arenaBounds = home;
        }

        /// <summary>Two files in Resources: what stays, and what only the one scene needs. Only the clips named here are ever loaded.</summary>
        private static void BuildGuests(EnvironmentBuilder area)
        {
            var staying = ScriptableObject.CreateInstance<ShrineGuests>();
            var arrivals = ScriptableObject.CreateInstance<ShrineGuests>();
            foreach (var (boss, idle, arrive) in new[]
            {
                (BossIds.MetalGoat, "idle", "attack_stampede"), (BossIds.PunkRat, "idle", "walk"), (BossIds.KurtCrowbain, "sit", null), (BossIds.EmoOwl, "idle", "glide"),
                (BossIds.ElectroPopFlamingo, "idle", "rise"), (BossIds.SynthHawk, "idle", "hover"), (BossIds.McBamboo, "idle", "walk"), (BossIds.BassPeacock, "idle", "display")
            })
            {
                SpriteAnimSet set = Anims(AudioRoutes.BossVoice(boss));
                staying.guests.Add(new ShrineGuests.Guest { bossId = boss, clip = Copy(set, idle, true) });
                if (arrive == null) continue;
                SpriteClip clip = Copy(set, arrive, arrive != "rise" && arrive != "display");
                if (arrive == "rise") System.Array.Reverse(clip.frames);   // the beam that takes her away brings her too
                arrivals.guests.Add(new ShrineGuests.Guest { bossId = boss, clip = clip });
            }
            var foot = new Vector2(0.5f, 0f);
            staying.duskSky = Whole(area, "dusk_sky.png", "sky");
            staying.duskFar = Whole(area, "dusk_far.png", "far");
            staying.doorOpening = area.Loose("mantis_door.png", 12, 160, 224, foot);
            staying.doorOpen = area.Loose("mantis_door_idle.png", 8, 160, 224, foot);
            arrivals.doorRising = area.Loose("mantis_door_rise.png", 12, 160, 224, foot);
            AssetDatabase.CreateAsset(staying, "Assets/Resources/" + ShrineGuests.StayingPath + ".asset");
            AssetDatabase.CreateAsset(arrivals, "Assets/Resources/" + ShrineGuests.ArrivalsPath + ".asset");
        }

        private static Sprite Whole(EnvironmentBuilder area, string file, string layer)
        {
            EnvironmentBuilder.Layer l = System.Array.Find(area.Data.layers, x => x.id == layer);
            return area.Loose(file, 1, Mathf.RoundToInt(l.width * 32f), Mathf.RoundToInt(l.height * 32f), Vector2.zero)[0];
        }

        private static SpriteClip Copy(SpriteAnimSet set, string clip, bool loop)
        {
            SpriteClip from = set.Find(clip);
            if (from == null) throw new System.Exception(set.name + " has no clip " + clip);
            return new SpriteClip { name = clip, frames = (Sprite[])from.frames.Clone(), fps = from.fps, loop = loop };
        }

        /// <summary>The straw dummy on its mat. It is built like a boss, for it takes hits like one.</summary>
        private static void Practice(EnvironmentBuilder area)
        {
            CharacterArtImporter.Import("dummy", "dummy");
            var definition = AssetDatabase.LoadAssetAtPath<BossDefinition>(DummyPath);
            if (definition == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DummyPath));
                AssetDatabase.Refresh();
                definition = ScriptableObject.CreateInstance<BossDefinition>();
                AssetDatabase.CreateAsset(definition, DummyPath);
            }
            PracticeDummy.Fill(definition);
            EditorUtility.SetDirty(definition);
            var dummy = new GameObject("PracticeDummy", typeof(PracticeDummy));
            dummy.transform.position = area.At(area.Data.spawns.dummy);
            BossFactory.Configure(dummy, definition, Anims("dummy"));
        }

        /// <summary>The furniture is a prop of the room; the blades hang on it while the game runs.</summary>
        private static void Katanas(EnvironmentBuilder area, UI.ShrineUi ui)
        {
            const string folder = "Assets/Art/Katanas/";
            var middle = new Vector2(0.5f, 0.5f);
            var pictures = ScriptableObject.CreateInstance<KatanaPictures>();
            // Ten rests and the one that lies flat. The flat one has another name in the older, large pictures.
            Sprite[] Eleven(string rests, int size, Sprite flat) => area.Loose(rests, KatanaPictures.Rests, size, size, middle).Append(flat).ToArray();
            foreach (Katana katana in FunkyMonkey.Katanas.All)
            {
                string art = katana.Art;
                Sprite Small(string file) => area.Loose(file, 1, 56, 22, middle)[0];
                Sprite Large(string file) => area.Loose(file, 1, 96, 32, middle)[0];
                pictures.entries.Add(new KatanaPictures.Entry
                {
                    art = art,
                    big = CharacterArtImporter.SliceStrip($"{folder}big_{art}.png", 1, 192, 64, middle)[0],
                    bigGlow = area.Loose($"plate_{art}_glow.png", 1, 192, 64, middle)[0],
                    bigLights = area.Loose($"plate_{art}_lights.png", 9, 192, 64, middle),
                    lights = area.Loose($"wheel_{art}_lights.png", 9, 96, 32, middle),
                    small = new KatanaPictures.Hung
                    {
                        blade = Eleven($"small_{art}.png", 64, Small($"small_{art}_flat.png")), glow = Eleven($"small_{art}_glow.png", 64, Small($"small_{art}_glow_flat.png")),
                        empty = Eleven($"small_{art}_empty.png", 64, Small($"small_{art}_empty_flat.png")), worn = Eleven($"small_{art}_worn.png", 64, Small($"small_{art}_worn_flat.png"))
                    },
                    large = new KatanaPictures.Hung
                    {
                        blade = Eleven($"wheel_{art}.png", 104, CharacterArtImporter.SliceStrip($"{folder}rack_{art}.png", 1, 96, 32, middle)[0]), glow = Eleven($"wheel_{art}_glow.png", 104, Large($"wheel_{art}_glow_flat.png")),
                        empty = Eleven($"wheel_{art}_empty.png", 104, Large($"wheel_{art}_flat.png")), worn = Eleven($"wheel_{art}_worn.png", 104, Large($"wheel_{art}_worn_flat.png"))
                    }
                });
            }
            pictures.label = area.Loose("katana_label.png", 10, 62, 62, middle);
            pictures.labelSmall = area.Loose("katana_label_small.png", 10, 32, 32, middle);
            pictures.wheelLarge = area.Loose("katana_wheel_large.png", 1, 320, 294, new Vector2(0.5f, 0f))[0];
            pictures.glint = area.Loose("katana_glint.png", 1, 160, 147, new Vector2(0.5f, 0f))[0];
            pictures.halo = area.Loose("katana_halo.png", 1, 112, 32, middle)[0];
            pictures.haloSmall = area.Loose("katana_halo_small.png", 1, 56, 16, middle)[0];
            pictures.mote = area.Loose("katana_mote.png", 1, 3, 3, middle)[0];
            AssetDatabase.CreateAsset(pictures, "Assets/Resources/" + KatanaPictures.ResourcePath + ".asset");
            area.FindObject("katana_rack").AddComponent<KatanaRack>().pictures = pictures;
            Device(area, "katanas", ShrineSpotKind.Katanas, "Katanas", ui, 6f);
        }

        /// <summary>One device of the Shrine, one thing it does.</summary>
        private static void Device(EnvironmentBuilder area, string interact, ShrineSpotKind kind, string prompt, UI.ShrineUi ui, float width = 3f)
        {
            ShrineSpot spot = Trigger(kind + "Spot", new Vector3(area.FindProp(interact).x, 0f, 0f), new Vector2(width, 3f)).AddComponent<ShrineSpot>();
            spot.kind = kind;
            spot.prompt = prompt;
            spot.ui = ui;
        }

        private static void BuildMetal()
        {
            Duel duel = BuildDuel("metal_lounge", "metal_arena", BossContentBuilder.MetalGoatPath, "goat",
                Hazard(BossHazardKind.Skull, "goat_skull", 4, 24, 24, 0), Hazard(BossHazardKind.Shockwave, "goat_shockwave", 4, 32, 24, 0),
                Hazard(BossHazardKind.Spike, "goat_spike", 4, 32, 56, 1), Hazard(BossHazardKind.Pillar, "goat_pillar", 8, 48, 256, 4),
                Hazard(BossHazardKind.Wave, "goat_wave", 4, 32, 48, 0), Hazard(BossHazardKind.Meteor, "goat_meteor", 4, 32, 40, 0),
                Hazard(BossHazardKind.Flame, "goat_flame", 4, 40, 32, 0));
            BuildLaterActs((MetalGoatBoss)duel.Boss, duel.View, duel.Arena, duel.Curtain, duel.Encounter);
            Embers(duel.Arena.Root.transform, new Vector3(ArenaOffset + 12f, 3f, 0f), new Vector2(24f, 9f), AmbientKind.Embers, 26);
            Save("Metal");
        }

        private static void BuildSynth()
        {
            Duel duel = BuildDuel("hawk_lounge", "hawk_roof", BossContentBuilder.SynthHawkPath, "hawk",
                Hazard(BossHazardKind.Bolt, "hawk_bolt", 4, 24, 24, 0), Hazard(BossHazardKind.Cross, "hawk_cross", 4, 48, 48, 0),
                Hazard(BossHazardKind.Feather, "hawk_feather", 4, 24, 16, 0), Hazard(BossHazardKind.Ripple, "hawk_ripple", 4, 32, 24, 0),
                Hazard(BossHazardKind.Column, "hawk_vline", 8, 32, 360, 4), Hazard(BossHazardKind.Lane, "hawk_hline", 8, 960, 32, 4),
                Hazard(BossHazardKind.Thunder, "hawk_thunder", 8, 48, 360, 4), Hazard(BossHazardKind.Beam, "hawk_beam", 8, 960, 72, 4));
            var lift = new EnvironmentBuilder("hawk_lift", ChaseOffset);
            var spire = new EnvironmentBuilder("hawk_spire", ConcertOffset);
            var overload = new EnvironmentBuilder("hawk_overload", ConcertOffset);
            BossArena show = Limits(spire);
            var stages = duel.Encounter.AddComponent<BossStages>();
            stages.firstRoot = duel.Arena.Root;
            stages.view = duel.View;
            stages.stages.Add(Stage(SynthHawkBoss.LiftAct, "Express Elevator", lift, Limits(lift), Way("hawk_drop", PassageKind.Fall)));
            stages.stages.Add(Stage(SynthHawkBoss.SpireAct, "The Spire Show", spire, show, Way("hawk_rise", PassageKind.Launch)));
            stages.stages.Add(Stage(SynthHawkBoss.OverloadAct, "Signal Overload", overload, show, StageEntrance.Ignite));
            duel.Boss.stages = stages;
            Save("Synth");
        }

        private static void BuildGrunge()
        {
            Duel duel = BuildDuel("crow_lounge", "crow_haven", BossContentBuilder.KurtCrowbainPath, "crow",
                Hazard(BossHazardKind.EchoCut, "crow_echo_cut", 12, 192, 128, 4), Hazard(BossHazardKind.EchoSlam, "crow_echo_slam", 12, 192, 160, 4),
                Hazard(BossHazardKind.WaveLow, "crow_wave_low", 4, 48, 40, 0), Hazard(BossHazardKind.WaveHigh, "crow_wave_high", 4, 48, 40, 0),
                Hazard(BossHazardKind.Bird, "crow_bird", 8, 32, 24, 4), Hazard(BossHazardKind.Surge, "crow_surge", 4, 160, 88, 0),
                Hazard(BossHazardKind.Girder, "crow_girder", 2, 128, 24, 0), Hazard(BossHazardKind.Ring, "crow_ring", 8, 192, 192, 4));
            var drained = new EnvironmentBuilder("crow_drained", ArenaOffset);
            var hall = new EnvironmentBuilder("crow_undertow", ChaseOffset);
            var dock = new EnvironmentBuilder("crow_dock", ConcertOffset);
            var encore = new EnvironmentBuilder("crow_encore", ConcertOffset);
            foreach (EnvironmentBuilder.Platform beam in hall.Data.platforms)
                if (beam.collision == "oneway") hall.Root.transform.Find("Platforms/" + beam.id).gameObject.AddComponent<CollapsingPlatform>().width = beam.width;
            BossArena show = Limits(dock);
            var stages = duel.Encounter.AddComponent<BossStages>();
            stages.firstRoot = duel.Arena.Root;
            stages.view = duel.View;
            stages.stages.Add(Stage(KurtCrowbainBoss.ChorusAct, "", drained, Limits(drained), StageEntrance.Drain));
            stages.stages.Add(Stage(KurtCrowbainBoss.UndertowAct, "The Undertow", hall, Limits(hall), Way("crow_sink", PassageKind.Fall)));
            stages.stages.Add(Stage(KurtCrowbainBoss.DockAct, "The Quiet Crowd", dock, show, Way("crow_flood", PassageKind.Ride, 1)));
            stages.stages.Add(Stage(KurtCrowbainBoss.EncoreAct, "Last Encore", encore, show, StageEntrance.Ignite));
            duel.Boss.stages = stages;
            Save("Grunge");
        }

        private static void BuildRap()
        {
            Duel duel = BuildDuel("rap_alley", "rap_dojo", BossContentBuilder.McBambooPath, "rap",
                Hazard(BossHazardKind.Word, "rap_word", 8, 64, 40, 0), Hazard(BossHazardKind.WaveLow, "rap_pulse", 4, 48, 40, 0),
                Hazard(BossHazardKind.Vinyl, "rap_vinyl", 4, 48, 48, 0), Hazard(BossHazardKind.Tag, "rap_tag", 8, 128, 128, 4),
                Hazard(BossHazardKind.Fist, "rap_fist", 8, 96, 192, 4), Hazard(BossHazardKind.Train, "rap_train_ghost", 8, 960, 72, 4),
                Hazard(BossHazardKind.SignalLow, "rap_signal_low", 2, 40, 48, 0), Hazard(BossHazardKind.SignalHigh, "rap_signal_high", 2, 96, 64, 0));
            duel.Boss.hazards.returnedWord = Hazard(BossHazardKind.Word, "rap_word_back", 4, 64, 40, 0).frames;
            var cypher = new EnvironmentBuilder("rap_cypher", ArenaOffset);
            var train = new EnvironmentBuilder("rap_train", ChaseOffset);
            var ring = new EnvironmentBuilder("rap_ring", ConcertOffset);
            var verse = new EnvironmentBuilder("rap_final", ConcertOffset);
            foreach (EnvironmentBuilder place in new[] { duel.Arena, cypher, train, ring, verse })
                foreach (EnvironmentBuilder.Prop prop in place.Data.props)
                {
                    if (prop.id == "wall_glow") place.FindObject(prop.id).AddComponent<LivingWall>().rest = place == verse ? 0.35f : 0.06f;
                    if (prop.id != "pass_train") continue;
                    var passing = place.FindObject(prop.id).AddComponent<PassingTrain>();
                    passing.left = place.Offset - 4f;
                    passing.right = place.Offset + place.Data.widthUnits + 4f;
                    passing.view = duel.View;
                }
            BossArena show = Limits(ring);
            var stages = duel.Encounter.AddComponent<BossStages>();
            stages.firstRoot = duel.Arena.Root;
            stages.view = duel.View;
            stages.stages.Add(Stage(McBambooBoss.CypherAct, "", cypher, Limits(cypher), StageEntrance.Drain));
            stages.stages.Add(Stage(McBambooBoss.TrainAct, "The Night Express", train, Limits(train), Way("rap_board", PassageKind.Ride, 1)));
            stages.stages.Add(Stage(McBambooBoss.RingAct, "The Ring", ring, show, Way("rap_crash", PassageKind.Ride, 1)));
            stages.stages.Add(Stage(McBambooBoss.VerseAct, "Final Verse", verse, show, StageEntrance.Ignite));
            duel.Boss.stages = stages;
            Save("Rap");
        }

        private static void BuildPunk()
        {
            Duel duel = BuildDuel("punk_yard", "punk_ruins", BossContentBuilder.PunkRatPath, "punk",
                Hazard(BossHazardKind.Lid, "punk_lid", 4, 48, 48, 0), Hazard(BossHazardKind.Cracker, "punk_cracker", 8, 32, 32, 4),
                Hazard(BossHazardKind.Blast, "punk_blast", 8, 96, 96, 4), Hazard(BossHazardKind.Scrap, "punk_scrap", 4, 32, 32, 0),
                Hazard(BossHazardKind.BinRat, "punk_bin_rat", 8, 64, 80, 4), Hazard(BossHazardKind.BinBomb, "punk_bin_bomb", 8, 64, 192, 4),
                Hazard(BossHazardKind.Geyser, "punk_geyser", 8, 64, 192, 4), Hazard(BossHazardKind.Bottle, "punk_bottle", 4, 24, 32, 0),
                Hazard(BossHazardKind.Grenade, "punk_grenade", 4, 64, 64, 0), Hazard(BossHazardKind.Crash, "punk_crash", 8, 448, 192, 4),
                Hazard(BossHazardKind.Billboard, "punk_billboard", 8, 480, 224, 4));
            var bins = new EnvironmentBuilder("punk_bins", ArenaOffset);
            var sewer = new EnvironmentBuilder("punk_sewer", ChaseOffset);
            var pit = new EnvironmentBuilder("punk_pit", ConcertOffset);
            var riot = new EnvironmentBuilder("punk_riot", ConcertOffset);
            foreach (EnvironmentBuilder place in new[] { duel.Arena, pit, riot })
                foreach (EnvironmentBuilder.Prop prop in place.Data.props)
                    if (prop.id == "wall_glow") place.FindObject(prop.id).AddComponent<LivingWall>().rest = place == riot ? 0.35f : 0.06f;
            BossArena show = Limits(pit);
            var stages = duel.Encounter.AddComponent<BossStages>();
            stages.firstRoot = duel.Arena.Root;
            stages.view = duel.View;
            stages.stages.Add(Stage(PunkRatBoss.BinsAct, "", bins, Limits(bins), StageEntrance.Drain));
            stages.stages.Add(Stage(PunkRatBoss.SewerAct, "The Underground Pits", sewer, Limits(sewer), Plunge("punk_fall")));
            stages.stages.Add(Stage(PunkRatBoss.PitAct, "The Pit", pit, show, Way("punk_blast", PassageKind.Launch)));
            stages.stages.Add(Stage(PunkRatBoss.RiotAct, "Riot", riot, show, StageEntrance.Ignite));
            duel.Boss.stages = stages;
            Save("Punk");
        }

        private static void BuildOwl()
        {
            Duel duel = BuildDuel("owl_attic", "owl_roof", BossContentBuilder.EmoOwlPath, "owl",
                Hazard(BossHazardKind.Quill, "owl_quill", 4, 40, 16, 0), Hazard(BossHazardKind.Moth, "owl_moth", 4, 32, 32, 0),
                Hazard(BossHazardKind.ArcH, "owl_arc_h", 8, 960, 64, 4), Hazard(BossHazardKind.ArcV, "owl_arc_v", 8, 64, 384, 4),
                Hazard(BossHazardKind.Ghost, "owl_ghost", 8, 192, 160, 4), Hazard(BossHazardKind.Dark, "owl_dark", 8, 192, 384, 4),
                Hazard(BossHazardKind.Shade, "owl_shade", 4, 128, 24, 0));
            var belfry = new EnvironmentBuilder("owl_belfry", ArenaOffset);
            var nave = new EnvironmentBuilder("owl_nave", ChaseOffset);
            var spire = new EnvironmentBuilder("owl_spire", ConcertOffset);
            var eclipse = new EnvironmentBuilder("owl_eclipse", ConcertOffset);
            var owl = (EmoOwlBoss)duel.Boss;
            owl.bells = new[] { Bell(belfry, owl, 4f, 5.2f), Bell(belfry, owl, 13f, 7.4f), Bell(belfry, owl, 22f, 5.2f) };
            Sprite[] unlit = CharacterArtImporter.SliceStrip("Assets/Art/Environments/owl_nave/stand_out.png", 12, 80, 92, new Vector2(0.5f, 0f));
            foreach (EnvironmentBuilder.Prop prop in nave.Data.props)
                if (prop.id.StartsWith("stand_", System.StringComparison.Ordinal)) nave.FindObject(prop.id).AddComponent<NaveCandles>().unlit = unlit;
            BossArena top = Limits(spire);
            var stages = duel.Encounter.AddComponent<BossStages>();
            stages.firstRoot = duel.Arena.Root;
            stages.view = duel.View;
            stages.stages.Add(Stage(EmoOwlBoss.BelfryAct, "The Belfry", belfry, Limits(belfry), Way("owl_updraft", PassageKind.Launch)));
            stages.stages.Add(Stage(EmoOwlBoss.NaveAct, "The Silent Nave", nave, Limits(nave), Plunge("owl_toll")));
            Passage bridge = Way("owl_bridge", PassageKind.Run, 1);
            BridgeBuilder.Build(bridge);
            stages.stages.Add(Stage(EmoOwlBoss.SpireAct, "The Moonlit Spire", spire, top, bridge));
            stages.stages.Add(Stage(EmoOwlBoss.EclipseAct, "Eclipse", eclipse, top, StageEntrance.Ignite));
            duel.Boss.stages = stages;
            Save("Emo");
        }

        /// <summary>A bell hangs with its middle here, seen from the lower left corner of the belfry.</summary>
        private static BelfryBell Bell(EnvironmentBuilder place, EmoOwlBoss owl, float x, float y)
        {
            var go = new GameObject("Bell") { layer = BossHits.BossLayer };
            go.transform.SetParent(place.Root.transform, true);
            go.transform.position = new Vector3(place.Offset + x, y, 0f);
            var bell = go.AddComponent<BelfryBell>();
            bell.Owl = owl;
            bell.frames = CharacterArtImporter.SliceStrip("Assets/Art/Characters/owl/fx/owl_bell.png", 8, 128, 128, new Vector2(0.5f, 0.5f));
            bell.view = go.AddComponent<SpriteRenderer>();
            bell.view.sprite = bell.frames[0];
            bell.view.sortingOrder = 4;
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(2.6f, 2.8f);
            return bell;
        }

        private static void BuildPop()
        {
            const string fx = "Assets/Art/Characters/pop/fx/";
            Duel duel = BuildDuel("pop_lounge", "pop_studio", BossContentBuilder.FlamingoPath, "pop",
                Hazard(BossHazardKind.Star, "pop_star", 4, 32, 32, 0), Hazard(BossHazardKind.StarBurst, "pop_star_burst", 8, 96, 96, 4),
                Hazard(BossHazardKind.Ray, "pop_ray", 8, 384, 32, 4, 0f), Hazard(BossHazardKind.Petals, "pop_petals", 6, 64, 64, 0, 0.5f, 0f),
                Hazard(BossHazardKind.Searchlight, "pop_beam", 8, 128, 384, 4, 0.5f, 0f), Hazard(BossHazardKind.NovaRay, "pop_column", 8, 64, 384, 4, 0.5f, 0f),
                Hazard(BossHazardKind.NovaMark, "pop_nova_mark", 14, 240, 400, 10, 0.5f, 0.11f), Hazard(BossHazardKind.FloorStar, "pop_floorstar", 4, 32, 32, 0));
            var club = new EnvironmentBuilder("pop_floor", ArenaOffset);
            var prisms = new EnvironmentBuilder("pop_prism", ChaseOffset);
            var sky = new EnvironmentBuilder("pop_sky", ConcertOffset);
            var encore = new EnvironmentBuilder("pop_encore", ConcertOffset);
            var diva = (ElectroPopFlamingoBoss)duel.Boss;
            diva.floor = DanceLights(club, fx);
            diva.holoAnims = AssetDatabase.FindAssets("t:SpriteAnimSet", new[] { "Assets/Art/Characters/pop/holo" })
                .Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<SpriteAnimSet>).FirstOrDefault();
            diva.hazards.art.Find(a => a.kind == BossHazardKind.NovaMark).fps = 8.8f;   // ten pictures from her leap to the lock
            Sprite[] count = CharacterArtImporter.SliceStrip(fx + "pop_count.png", 2, 28, 28, new Vector2(0.5f, 0.5f));
            diva.countStar = count[0];
            diva.countWaits = count[1];
            Holograms(prisms, diva, null);
            Holograms(encore, diva, Holograms(sky, diva, null));
            BossArena top = Limits(sky);
            BossArena dance = Limits(club);
            dance.raisedStage.y = Mathf.Max(dance.raisedStage.y, dance.floorY + 5f);   // out of reach, wherever the layout puts her
            var stages = duel.Encounter.AddComponent<BossStages>();
            stages.firstRoot = duel.Arena.Root;
            stages.view = duel.View;
            stages.stages.Add(Stage(ElectroPopFlamingoBoss.FloorAct, "The Dance Floor", club, dance, Plunge("pop_drop")));
            Passage parade = Way("pop_float", PassageKind.Run, 1);
            ParadeBuilder.Build(parade);
            stages.stages.Add(Stage(ElectroPopFlamingoBoss.PrismAct, "Hall of Holograms", prisms, Limits(prisms), parade));
            stages.stages.Add(Stage(ElectroPopFlamingoBoss.SkyAct, "Sky Stage", sky, top, Way("pop_lift", PassageKind.Launch)));
            stages.stages.Add(Stage(ElectroPopFlamingoBoss.EncoreAct, "Encore", encore, top, StageEntrance.Ignite));
            duel.Boss.stages = stages;
            Save("Pop");
        }

        /// <summary>Seven panels, the cone of light over one of them, and the star she conducts from.</summary>
        private static DanceFloor DanceLights(EnvironmentBuilder place, string fx)
        {
            const float PanelDrop = 15f / 32f;   // the panel lies in the floor, only its flash stands above it
            const float panelWidth = 3.4f;
            var root = new GameObject("Dance Lights");
            root.transform.SetParent(place.Root.transform, false);
            var lights = root.AddComponent<DanceFloor>();
            lights.panelFrames = CharacterArtImporter.SliceStrip(fx + "pop_panel.png", 8, 112, 24, new Vector2(0.5f, 0f));
            lights.lightFrames = CharacterArtImporter.SliceStrip(fx + "pop_light.png", 4, 112, 384, new Vector2(0.5f, 0f));
            lights.perchFrames = CharacterArtImporter.SliceStrip(fx + "pop_perch.png", 4, 192, 96, new Vector2(0.5f, 1f));
            float middle = place.Data.widthUnits * 0.5f;
            lights.panels = new SpriteRenderer[ElectroPopFlamingoBoss.Panels];
            for (int i = 0; i < lights.panels.Length; i++)
                lights.panels[i] = Picture("Panel " + (i + 1), root.transform, lights.panelFrames[0], place.At(new Vector2(middle + (i - 3) * panelWidth, -PanelDrop)), -4);
            lights.light = Picture("Light", root.transform, lights.lightFrames[0], place.At(new Vector2(middle, -PanelDrop)), 3);
            lights.perch = Picture("Perch", root.transform, lights.perchFrames[0], place.At(place.Data.spawns.bossStage), -1);
            return lights;
        }

        /// <summary>Two platforms of light that take turns. The third one, of glass, belongs to the layout and always stays.</summary>
        private static HoloPlatforms Holograms(EnvironmentBuilder place, ElectroPopFlamingoBoss boss, HoloPlatforms before)
        {
            const float width = 5f, depth = 0.25f;
            var root = new GameObject("Hologram Platforms");
            root.transform.SetParent(place.Root.transform, false);
            var pair = root.AddComponent<HoloPlatforms>();
            pair.boss = boss;
            pair.before = before;
            pair.frames = CharacterArtImporter.SliceStrip("Assets/Art/Environments/pop_shared/holo_platform.png", 8, 160, 32, new Vector2(0.5f, 1f));
            var spots = new[] { new Vector2(4.5f, 2.6f), new Vector2(25.5f, 2.6f) };
            pair.pictures = new SpriteRenderer[spots.Length];
            pair.surfaces = new Collider2D[spots.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                pair.pictures[i] = Picture("Hologram " + (i + 1), root.transform, pair.frames[0], place.At(spots[i]), 2);
                GameObject go = pair.pictures[i].gameObject;
                go.layer = 11;
                var box = go.AddComponent<BoxCollider2D>();
                box.size = new Vector2(width, depth);
                box.offset = new Vector2(0f, -depth * 0.5f);
                box.usedByEffector = true;
                var effector = go.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true;
                effector.surfaceArc = 160f;
                effector.useSideFriction = false;
                pair.surfaces[i] = box;
            }
            return pair;
        }

        private static SpriteRenderer Picture(string name, Transform parent, Sprite sprite, Vector3 at, int order)
        {
            var r = new GameObject(name).AddComponent<SpriteRenderer>();
            r.transform.SetParent(parent, false);
            r.transform.position = at;
            r.sprite = sprite;
            r.sortingOrder = order;
            return r;
        }

        private static void BuildDub()
        {
            Duel duel = BuildDuel("dub_lounge", "dub_pavilion", BossContentBuilder.BassPeacockPath, "dub",
                Hazard(BossHazardKind.Feather, "dub_feather", 4, 40, 16, 0), Hazard(BossHazardKind.WaveLow, "dub_wave", 4, 48, 40, 0),
                Hazard(BossHazardKind.EchoCut, "dub_reflection", 12, 192, 128, 4), Hazard(BossHazardKind.Girder, "dub_pane", 2, 96, 48, 0),
                Hazard(BossHazardKind.Ring, "dub_ring", 8, 192, 192, 4), Hazard(BossHazardKind.BarTall, "dub_bar_tall", 8, 64, 128, 4),
                Hazard(BossHazardKind.BarLow, "dub_bar_low", 8, 64, 40, 4));
            var dark = new EnvironmentBuilder("dub_blackout", ArenaOffset);
            var mirrors = new EnvironmentBuilder("dub_mirrors", ChaseOffset);
            var festival = new EnvironmentBuilder("dub_festival", ConcertOffset);
            var headline = new EnvironmentBuilder("dub_headline", ConcertOffset);
            foreach (EnvironmentBuilder place in new[] { duel.Lounge, mirrors, festival, headline })
                foreach (EnvironmentBuilder.Prop prop in place.Data.props)
                    if (prop.id.StartsWith("pad_", System.StringComparison.Ordinal)) Pad(place, prop);
            BossArena show = Limits(festival);
            var stages = duel.Encounter.AddComponent<BossStages>();
            stages.firstRoot = duel.Arena.Root;
            stages.view = duel.View;
            stages.stages.Add(Stage(BassPeacockBoss.DisplayAct, "", dark, Limits(dark), StageEntrance.Drain));
            stages.stages.Add(Stage(BassPeacockBoss.MirrorAct, "Hall of Mirrors", mirrors, Limits(mirrors), Way("dub_drop", PassageKind.Fall)));
            stages.stages.Add(Stage(BassPeacockBoss.FestivalAct, "The Festival", festival, show, Way("dub_rise", PassageKind.Launch)));
            stages.stages.Add(Stage(BassPeacockBoss.HeadlineAct, "The Headliner", headline, show, StageEntrance.Ignite));
            duel.Boss.stages = stages;
            Save("Dub");
        }

        // ---------------------------------------------------------------- the final boss

        /// <summary>Only the scene of the final boss, and its place in the build list.</summary>
        [MenuItem("Funky Monkey/Rebuild Mantis")]
        public static void BuildMantis()
        {
            AssetDatabase.Refresh();
            EnvironmentBuilder.ClearCache();
            CharacterArtImporter.Import("mantis", "mantis");
            BossContentBuilder.BuildMantis();
            BuildMain();
            UpdateBuildList();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Places that change without a journey lie on the same middle, so nobody has to be moved.</summary>
        private const float AwardsOffset = ArenaOffset - 1f, StudioOffset = ConcertOffset + 3f, ChartOffset = ConcertOffset + 2f, FinaleOffset = ConcertOffset - 1f;

        private static void BuildMain()
        {
            const string fx = "Assets/Art/Characters/mantis/fx/";
            var middle = new Vector2(0.5f, 0.5f);
            Duel duel = BuildDuel("main_lounge", "main_office", BossContentBuilder.MainstreamMantisPath, "mantis",
                File.Exists(fx + "mantis_cover_skull.png") ? Strips(BossHazardKind.Skull, fx + "mantis_cover_skull.png", 8, 32, 32, middle)
                    : Sized(Strips(BossHazardKind.Skull, "Assets/Art/Passages/main_plant/record_roll.png", 8, 56, 56, middle), 0.6f),
                Cover(BossHazardKind.Grenade, "punk_grenade", 4, 64, 64, 0),
                Cover(BossHazardKind.Column, "hawk_vline", 8, 32, 360, 4), Cover(BossHazardKind.Ripple, "hawk_ripple", 4, 32, 24, 0),
                Cover(BossHazardKind.WaveLow, "crow_wave_low", 4, 48, 40, 0), Cover(BossHazardKind.WaveHigh, "crow_wave_high", 4, 48, 40, 0),
                Cover(BossHazardKind.BarTall, "dub_bar_tall", 8, 64, 128, 4), Cover(BossHazardKind.Word, "rap_word", 8, 64, 40, 0),
                Sized(Cover(BossHazardKind.Crash, "punk_crash", 8, 448, 192, 4), CrashScale),
                Cover(BossHazardKind.ArcH, "owl_arc_h", 8, 960, 64, 4), Cover(BossHazardKind.ArcV, "owl_arc_v", 8, 64, 384, 4),
                Cover(BossHazardKind.Petals, "pop_petals", 6, 64, 64, 0, 0.5f, 0f),
                new HazardArt
                {
                    kind = BossHazardKind.Print, fps = 20f,
                    warning = CharacterArtImporter.SliceStrip(fx + "mantis_line_steep_warn.png", 6, 176, 208, middle), frames = CharacterArtImporter.SliceStrip(fx + "mantis_line_steep_close.png", 6, 176, 208, middle)
                },
                new HazardArt
                {
                    kind = BossHazardKind.Contract, fps = 8f,
                    warning = CharacterArtImporter.SliceStrip(fx + "mantis_contract_fall.png", 8, 32, 40, new Vector2(0.5f, 0.05f)), frames = CharacterArtImporter.SliceStrip(fx + "mantis_contract_stuck.png", 4, 32, 40, new Vector2(0.5f, 0.05f))
                });
            duel.Boss.hazards.returnedWord = Cover(BossHazardKind.Word, "rap_word_back", 4, 64, 40, 0).frames;
            var mantis = (MainstreamMantisBoss)duel.Boss;
            mantis.pulseArt = Cover(BossHazardKind.WaveLow, "rap_pulse", 4, 48, 40, 0);
            // Hits refill flasks, and he has more than twice the health of the others: at the usual price the longest duel would also be the one with the most to drink.
            Object.FindFirstObjectByType<PlayerVitals>().flaskEarnDamage = MainstreamMantisContent.FlaskPrice;
            foreach (string clip in new[] { "idle", "telegraph_cover", "attack_cover", "hook", "vest_idle", "throne", "true_idle", "attack_swarm", "final_cut_close" })
                if (mantis.animator == null || mantis.animator.set == null || mantis.animator.set.Find(clip) == null) Debug.LogError("Mantis has no clip " + clip);

            var awards = new EnvironmentBuilder("main_awards", AwardsOffset);
            var roof = new EnvironmentBuilder("main_roof", ConcertOffset);
            var studio = new EnvironmentBuilder("main_studio", StudioOffset);
            var chart = new EnvironmentBuilder("main_chart", ChartOffset);
            var finale = new EnvironmentBuilder("main_finale", FinaleOffset);
            mantis.chart = MantisChartBuilder.Build(chart);

            var stages = duel.Encounter.AddComponent<BossStages>();
            stages.firstRoot = duel.Arena.Root;
            stages.view = duel.View;
            BossStage show = Stage(MainstreamMantisBoss.SideAAct, "The Hitmaker Awards", awards, Limits(awards), StageEntrance.Drain);
            show.prelude = SetSwing(duel);
            stages.stages.Add(show);
            stages.stages.Add(PlantBuilder.Stage(Way("main_plant", PassageKind.Run, 1), awards.CameraRect));
            const string lift = "main_lift", standIn = "hawk_rise";
            bool drawn = File.Exists("Assets/Art/Passages/" + lift + "/shaft.png");
            if (!drawn) Debug.LogWarning("No art for the freight lift (Assets/Art/Passages/" + lift + "): the tower lift of the Synth Hawk stands in.");
            Passage climb = Way(drawn ? lift : standIn, PassageKind.Launch);
            if (drawn)
            {   // one picture for the whole way instead of a tile shown twice: from the dirt of the plant to gold and marble
                climb.tile = CharacterArtImporter.SliceStrip("Assets/Art/Passages/" + lift + "/climb.png", 1, 960, 1440, middle)[0];
                climb.tiles = 1;
                climb.tileLength = 45f;
            }
            stages.stages.Add(Stage(MainstreamMantisBoss.SideBAct, "The Tower Roof", roof, Limits(roof), climb));
            BossStage page = Stage(MainstreamMantisBoss.CoverAct, "Cover Version", studio, Limits(studio), StageEntrance.Travel);
            page.prelude = Page(duel, roof);
            stages.stages.Add(page);
            stages.stages.Add(Stage(MainstreamMantisBoss.ChartAct, "Number One", chart, Limits(chart), StageEntrance.Drain));
            stages.stages.Add(Stage(MainstreamMantisBoss.FinaleAct, "Off the Record", finale, Limits(finale), StageEntrance.Ignite));
            duel.Boss.stages = stages;

            var pictures = new GameObject("Mantis Pictures").AddComponent<MantisPictures>();
            pictures.boss = mantis;
            pictures.view = duel.View;
            pictures.glint = CharacterArtImporter.SliceStrip(fx + "mantis_glint_loop.png", 6, 64, 64, middle);
            pictures.torn = CharacterArtImporter.SliceStrip(fx + "mantis_contract_torn.png", 6, 32, 40, new Vector2(0.5f, 0.05f));
            foreach (var (boss, file) in new[]
            {
                (BossIds.MetalGoat, "metal_goat"), (BossIds.SynthHawk, "synth_hawk"), (BossIds.KurtCrowbain, "kurt_crowbain"), (BossIds.BassPeacock, "bass_peacock"),
                (BossIds.McBamboo, "mc_bamboo"), (BossIds.PunkRat, "punk_rat"), (BossIds.EmoOwl, "emo_owl"), (BossIds.ElectroPopFlamingo, "electro_pop_flamingo")
            })
                pictures.records.Add(new MantisPictures.Record
                {
                    bossId = boss, flip = CharacterArtImporter.SliceStrip(fx + "mantis_record_" + file + "_flip.png", 10, 96, 96, middle),
                    loop = CharacterArtImporter.SliceStrip(fx + "mantis_record_" + file + "_loop.png", 12, 96, 96, middle), away = CharacterArtImporter.SliceStrip(fx + "mantis_record_" + file + "_away.png", 6, 96, 96, middle)
                });
            Save("Main");
        }

        /// <summary>His blast is smaller than the rat's, and so is the picture of it: 14 units drawn for 13.5, he needs 7.5.</summary>
        private const float CrashScale = 7.8f / 14f;

        /// <summary>What he plays is somebody else's, in his white and gold. Without that picture it is the original's own.</summary>
        private static HazardArt Cover(BossHazardKind kind, string original, int count, int width, int height, int warningFrames, float pivotX = 0.5f, float pivotY = 0.5f)
        {
            string his = "mantis_cover_" + original;
            bool drawn = File.Exists("Assets/Art/Characters/mantis/fx/" + his + ".png");
            if (!drawn) Debug.LogWarning("No picture " + his + ": the original's stands in.");
            return Hazard(kind, drawn ? his : original, count, width, height, warningFrames, pivotX, pivotY);
        }

        private static HazardArt Strips(BossHazardKind kind, string path, int count, int width, int height, Vector2 pivot) =>
            new HazardArt { kind = kind, frames = CharacterArtImporter.SliceStrip(path, count, width, height, pivot) };
        private static HazardArt Sized(HazardArt art, float scale) { art.scale = scale; return art; }

        private static MantisSetSwing SetSwing(Duel duel)
        {
            EnvironmentBuilder office = duel.Arena;
            var swing = duel.Encounter.AddComponent<MantisSetSwing>();
            SpriteRenderer Layer(string id) => office.Root.GetComponentsInChildren<SpriteRenderer>(true).First(r => r.name == id);
            swing.left = Layer("set_left");
            swing.right = Layer("set_right");
            swing.near = Layer("near");
            swing.backLeft = office.Loose("set_back_left.png", 1, 480, 416, Vector2.zero)[0];
            swing.backRight = office.Loose("set_back_right.png", 1, 480, 416, Vector2.zero)[0];
            swing.onRight = new[] { office.FindObject("desk").GetComponent<SpriteRenderer>(), office.FindObject("record_player").GetComponent<SpriteRenderer>() };
            swing.windows = office.Root.GetComponentsInChildren<SpriteRenderer>(true).Where(r => r.sortingOrder <= -85 && r.sortingOrder >= -100).ToArray();
            swing.stage = Picture("Stage Behind", office.Root.transform, office.Loose("stage.png", 1, 960, 416, Vector2.zero)[0], office.At(new Vector2(-1f, -2.5f)), -84);
            swing.stage.gameObject.SetActive(false);
            swing.hingeLeft = office.Offset;
            swing.hingeRight = office.Offset + office.Data.widthUnits;
            return swing;
        }

        private static MantisPage Page(Duel duel, EnvironmentBuilder roof)
        {
            var page = duel.Encounter.AddComponent<MantisPage>();
            page.billboard = roof.FindObject("billboard").GetComponent<SpriteRenderer>();
            page.paper = Picture("Page", duel.View.transform, duel.Curtain.sprite, Vector3.zero, 900);
            page.paper.transform.localPosition = new Vector3(0f, 0f, 10f);
            page.paper.transform.localScale = new Vector3(320f, 96f, 1f);   // the picture is 4 pixels wide
            ColorUtility.TryParseHtmlString("#E8E2D0", out Color pearl);
            page.paper.color = pearl;
            page.paper.gameObject.SetActive(false);
            return page;
        }

        private static void Pad(EnvironmentBuilder place, EnvironmentBuilder.Prop prop)
        {
            GameObject go = place.FindObject(prop.id);
            var pad = go.AddComponent<BassPad>();
            pad.picture = go.GetComponentInChildren<SpriteRenderer>();
            pad.frames = place.MainFrames(prop);
        }

        private static BossStage Stage(int act, string title, EnvironmentBuilder place, BossArena limits, StageEntrance entrance) => new BossStage
        {
            act = act, displayName = title, root = place.Root, arena = limits, cameraBounds = place.CameraRect, entrance = entrance,
            playerSpawn = place.At(place.Data.spawns.player), bossSpawn = place.At(place.Data.spawns.boss)
        };

        private static BossStage Stage(int act, string title, EnvironmentBuilder place, BossArena limits, Passage way)
        {
            BossStage stage = Stage(act, title, place, limits, StageEntrance.Travel);
            stage.passage = way;
            return stage;
        }

        /// <summary>Down in free fall, right away.</summary>
        private static Passage Plunge(string id)
        {
            Passage way = Way(id, PassageKind.Fall);
            way.plunge = true;
            way.vehicle = null;
            way.seconds = 2.1f;
            way.gain = 0.12f;
            string companion = "Assets/Art/Passages/" + id + "/companion.png";
            if (System.IO.File.Exists(companion)) way.companion = CharacterArtImporter.SliceStrip(companion, 1, 192, 192, new Vector2(0.5f, 0.5f))[0];
            return way;
        }

        /// <summary>The painted way from one place to the next. Sizes are the contract in 16-travel-and-intros.md.</summary>
        private static Passage Way(string id, PassageKind kind, int direction = -1)
        {
            var passage = new GameObject("Passage_" + id).AddComponent<Passage>();
            passage.gameObject.SetActive(false);
            passage.kind = kind;
            passage.direction = direction;
            string folder = "Assets/Art/Passages/" + id + "/";
            var middle = new Vector2(0.5f, 0.5f);
            Sprite One(string file, int width, int height) => CharacterArtImporter.SliceStrip(folder + file, 1, width, height, middle)[0];
            if (passage.Upright)
            {
                Sprite top = One("top.png", 960, 192), bottom = One("bottom.png", 960, 160);
                passage.tile = One("shaft.png", 960, 720);
                passage.startEnd = kind == PassageKind.Fall ? top : bottom;
                passage.finishEnd = kind == PassageKind.Fall ? bottom : top;
                if (File.Exists(folder + "vehicle.png")) passage.vehicle = CharacterArtImporter.SliceStrip(folder + "vehicle.png", 4, 384, 160, middle);
                passage.tiles = 2;
                passage.tileLength = 22.5f;
                passage.seconds = 3.6f;
                passage.gain = kind == PassageKind.Fall ? 0.35f : 0.15f;
                passage.brake = kind == PassageKind.Fall ? 0.02f : 0.3f;
            }
            else
            {
                Sprite left = One("left.png", 160, 384), right = One("right.png", 160, 384);
                passage.tile = One("tunnel.png", 1440, 384);
                passage.startEnd = direction < 0 ? right : left;
                passage.finishEnd = direction < 0 ? left : right;
                passage.tiles = 1;
                passage.tileLength = 45f;
                if (kind == PassageKind.Ride)
                {
                    passage.vehicle = CharacterArtImporter.SliceStrip(folder + "vehicle.png", 4, 768, 192, middle);
                    passage.halfRide = 8.5f;
                    passage.seconds = 4.6f;
                    passage.gain = 0.3f;
                    passage.brake = 0.3f;
                }
            }
            passage.debris = CharacterArtImporter.SliceStrip(folder + "debris.png", 6, 48, 48, middle);
            return passage;
        }

        /// <summary>What every boss scene shares: lounge, gate, first arena, boss and encounter.</summary>
        private sealed class Duel
        {
            public BossController Boss;
            public ArenaCamera View;
            public EnvironmentBuilder Lounge, Arena;
            public SpriteRenderer Curtain;
            public GameObject Encounter;
        }

        private static Duel BuildDuel(string loungeId, string arenaId, string definitionPath, string character, params HazardArt[] hazards)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var lounge = new EnvironmentBuilder(loungeId, 0f);
            var arena = new EnvironmentBuilder(arenaId, ArenaOffset);
            PlayerController player = Player(lounge.At(lounge.Data.spawns.player));
            ArenaCamera view = View(player.transform, lounge.CameraRect, arena.CameraRect);
            Common(1f);

            var definition = AssetDatabase.LoadAssetAtPath<BossDefinition>(definitionPath);
            var bossObject = new GameObject(definition.name);
            bossObject.transform.position = arena.At(arena.Data.spawns.boss);
            BossController boss = BossFactory.Configure(bossObject, definition, Anims(character));
            boss.spriteRenderer.flipX = true;
            boss.hazards.art = hazards.ToList();
            boss.arena = Limits(arena);

            // Gate: art comes from the lounge layout, behaviour from BossGate.
            EnvironmentBuilder.Prop gateProp = lounge.FindProp("arena");
            GameObject gateObject = lounge.FindObject(gateProp.id);
            var gate = gateObject.AddComponent<BossGate>();
            GateFrames(gateObject, gate, lounge, gateProp);
            var blocker = new GameObject("GateBlocker") { layer = 8 };
            blocker.transform.SetParent(gateObject.transform, false);
            blocker.transform.position = new Vector3(gateProp.x - 0.6f, 9f, 0f);
            var blockerBox = blocker.AddComponent<BoxCollider2D>();
            blockerBox.size = new Vector2(0.4f, 24f);
            gate.blocker = blockerBox;

            var entry = new GameObject("ArenaEntry").transform;
            entry.position = arena.At(arena.Data.spawns.player);

            var encounter = new GameObject("Encounter");
            var director = encounter.AddComponent<EncounterDirector>();
            var session = encounter.AddComponent<EncounterSession>();
            director.boss = boss;
            director.gate = gate;
            director.arenaEntry = entry;
            director.rewardsSource = session;
            director.exitSource = session;

            Trigger("GateTrigger", lounge.At(lounge.Data.spawns.gateTrigger), new Vector2(1f, 24f)).AddComponent<EncounterTrigger>().director = director;

            GameObject portalObject = Trigger("GatePortal", new Vector3(gateProp.x + 0.6f, 0f, 0f), new Vector2(1.2f, 6f));
            var portal = portalObject.AddComponent<AreaPortal>();
            portal.director = director;
            portal.gate = gate;
            portal.leisureArea = lounge.Root;
            portal.arenaArea = arena.Root;
            portal.arenaEntry = entry;
            portal.view = view;
            portal.arenaBounds = arena.CameraRect;
            portal.curtain = Curtain(view.transform);

            // Disabling the leisure area must not switch off the gate or a running cut.
            gateObject.transform.SetParent(encounter.transform, true);
            portalObject.transform.SetParent(encounter.transform, true);

            new GameObject("EncounterUi").AddComponent<UI.EncounterUi>();
            return new Duel { Boss = boss, View = view, Lounge = lounge, Arena = arena, Curtain = portal.curtain, Encounter = encounter };
        }

        private static BossArena Limits(EnvironmentBuilder place)
        {
            var limits = new GameObject("BossArena " + place.Data.id).AddComponent<BossArena>();
            const float inset = 1.2f;   // keeps wide bosses fully on screen at the edges
            limits.minX = place.Offset + inset;
            limits.maxX = place.Offset + place.Data.widthUnits - inset;
            limits.floorY = 0f;
            limits.raisedStage = place.At(place.Data.spawns.bossStage);
            return limits;
        }

        /// <summary>Acts 3 to 5: the hallway chase, the concert, and the same concert in flames.</summary>
        private static void BuildLaterActs(MetalGoatBoss boss, ArenaCamera view, EnvironmentBuilder arena, SpriteRenderer curtain, GameObject encounter)
        {
            var hall = new EnvironmentBuilder("metal_chase", ChaseOffset);
            var concert = new EnvironmentBuilder("metal_concert", ConcertOffset);
            var inferno = new EnvironmentBuilder("metal_inferno", ConcertOffset);
            ChaseCourse course = ChaseBuilder.Build(hall, ChaseDirection);
            boss.chase = course;
            Embers(hall.Root.transform, new Vector3(ChaseOffset + 100f, 3f, 0f), new Vector2(200f, 9f), AmbientKind.Embers, 90);
            Embers(inferno.Root.transform, new Vector3(ConcertOffset + 15f, 4f, 0f), new Vector2(30f, 10f), AmbientKind.Embers, 60);

            var stages = encounter.AddComponent<BossStages>();
            stages.firstRoot = arena.Root;
            stages.view = view;
            BossArena show = Limits(concert);
            stages.stages.Add(new BossStage
            {
                act = MetalGoatBoss.ChaseAct, displayName = "Backstage Hallway", root = hall.Root, arena = Limits(hall), cameraBounds = hall.CameraRect, passage = Way("goat_break", PassageKind.Run, ChaseDirection), runIn = 15f,
                playerSpawn = new Vector2(course.WorldX(0f), 0f), bossSpawn = new Vector2(course.WorldX(-6.5f), 0f), cameraLead = ChaseDirection * 3.2f
            });
            stages.stages.Add(new BossStage
            {
                act = MetalGoatBoss.ConcertAct, displayName = "Hell Stage Arena", root = concert.Root, arena = show, cameraBounds = concert.CameraRect, passage = Way("goat_stage", PassageKind.Run, ChaseDirection),
                playerSpawn = concert.At(concert.Data.spawns.player), bossSpawn = concert.At(concert.Data.spawns.boss)
            });
            stages.stages.Add(new BossStage { act = MetalGoatBoss.InfernoAct, displayName = "Arena in Flames", root = inferno.Root, arena = show, cameraBounds = inferno.CameraRect, entrance = StageEntrance.Ignite });
            boss.stages = stages;
        }

        private static HazardArt Hazard(BossHazardKind kind, string file, int count, int width, int height, int warningFrames, float pivotX = 0.5f, float pivotY = 0.5f)
        {
            Sprite[] all = CharacterArtImporter.SliceStrip($"Assets/Art/Characters/{file.Substring(0, file.IndexOf((char)95))}/fx/{file}.png", count, width, height, new Vector2(pivotX, pivotY));
            return new HazardArt { kind = kind, warning = all.Take(warningFrames).ToArray(), frames = all.Skip(warningFrames).ToArray() };
        }

        private static void BuildMenu(string sceneName, System.Type screen)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.position = new Vector3(0f, 0f, -10f);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.625f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Ink;
            go.AddComponent<AudioListener>();
            go.AddComponent<UniversalAdditionalCameraData>();
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SceneTransitionManager.prefab"));
            new GameObject(screen.Name).AddComponent(screen);
            Save(sceneName);
        }

        /// <summary>The player build holds only finished scenes. Prototype scenes stay in the project.</summary>
        internal static void UpdateBuildList() => EditorBuildSettings.scenes =
            new[] { "MainMenu", "Hub", "LevelSelect", "Metal", "Synth", "Grunge", "Dub", "Rap", "Punk", "Emo", "Pop", "Main", EndingDirector.SceneName, TutorialDirector.SceneName }.Select(n => new EditorBuildSettingsScene($"Assets/Scenes/{n}.unity", true)).ToArray();

        /// <summary>Data the menus look up at runtime.</summary>
        private static void BuildResources()
        {
            var portraits = ScriptableObject.CreateInstance<PortraitLibrary>();
            var files = new (string id, string file)[]
            {
                (UI.BossCatalog.FunkyId, "funky"), (UI.BossCatalog.FunkyId + "." + OutfitIds.SaturdayNight, "funky_saturday"), (UI.BossCatalog.FunkyId + "." + OutfitIds.TourShirt, "funky_tour"), (UI.BossCatalog.FunkyId + "." + OutfitIds.NeonRider, "funky_neon"), (UI.BossCatalog.FunkyId + "." + OutfitIds.FlannelDrifter, "funky_flannel"), (UI.BossCatalog.FunkyId + "." + OutfitIds.MainStage, "funky_stage"), (UI.BossCatalog.FunkyId + "." + OutfitIds.GoldenEra, "funky_golden"), (UI.BossCatalog.FunkyId + "." + OutfitIds.RiotGear, "funky_riot"), (UI.BossCatalog.FunkyId + "." + OutfitIds.Nocturne, "funky_nocturne"), (BossIds.MetalGoat, "metal_goat"), (BossIds.ElectroPopFlamingo, "electro_flamingo"),
                (BossIds.BassPeacock, "bass_peacock"), (BossIds.McBamboo, "mc_bamboo"), (BossIds.KurtCrowbain, "kurt_crowbain"),
                (BossIds.SynthHawk, "synth_hawk"), (BossIds.EmoOwl, "emo_owl"), (BossIds.PunkRat, "punk_rat"), (BossIds.ElectroPopFlamingo, "electro_pop_flamingo"),
                (BossIds.MainstreamMantis, "mainstream_mantis"), (BossIds.MainstreamMantis + ".true", "mainstream_mantis_true"),
                (UI.BossCatalog.FunkyId + "." + OutfitIds.Headliner, "funky_headliner"), (UI.BossCatalog.FunkyId + "." + OutfitIds.Hitmaker, "funky_hitmaker"), (ShowtimeDummy.Id, "dummy_samurai")
            };
            foreach (var (id, file) in files)
            {
                Sprite sprite = CharacterArtImporter.SliceStrip($"Assets/Art/Portraits/{file}.png", 1, 96, 96, new Vector2(0.5f, 0.5f))[0];
                portraits.entries.Add(new PortraitLibrary.Entry { id = id, size = 96, sprite = sprite });
            }
            AssetDatabase.CreateAsset(portraits, "Assets/Resources/PortraitLibrary.asset");

            BuildOutfits();

            BuildRemixArt();
            BuildIntros();
        }

        /// <summary>One file per outfit, so that the game loads only the one he wears, and a small one for the mirror.</summary>
        [MenuItem("Funky Monkey/Rebuild Outfit List")]
        public static void BuildOutfits()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources/Outfits")) AssetDatabase.CreateFolder("Assets/Resources", "Outfits");
            var outfits = ScriptableObject.CreateInstance<OutfitLibrary>();
            foreach (var (id, folder) in new[]
            {
                (OutfitIds.Classic, "funky"), (OutfitIds.SaturdayNight, "funky_saturday"), (OutfitIds.TourShirt, "funky_tour"), (OutfitIds.NeonRider, "funky_neon"),
                (OutfitIds.FlannelDrifter, "funky_flannel"), (OutfitIds.MainStage, "funky_stage"), (OutfitIds.GoldenEra, "funky_golden"), (OutfitIds.RiotGear, "funky_riot"),
                (OutfitIds.Nocturne, "funky_nocturne"), (OutfitIds.Headliner, "funky_headliner"), (OutfitIds.Hitmaker, "funky_hitmaker")
            })
            {
                var art = ScriptableObject.CreateInstance<OutfitArt>();
                art.animations = Anims(folder);
                AssetDatabase.CreateAsset(art, $"Assets/Resources/{OutfitLibrary.Folder}{id}.asset");
                var mirror = ScriptableObject.CreateInstance<SpriteAnimSet>();
                mirror.clips.Add(art.animations.Find("idle"));
                AssetDatabase.CreateAsset(mirror, $"Assets/Resources/{OutfitLibrary.Folder}{id}{OutfitLibrary.MirrorEnding}.asset");
                outfits.entries.Add(new OutfitLibrary.Entry { id = id });
            }
            AssetDatabase.CreateAsset(outfits, "Assets/Resources/OutfitLibrary.asset");
            AssetDatabase.SaveAssets();
        }

        /// <summary>The pictures of the Remix Attacks (Tools/RemixForge) and all effects with their props (Tools/VfxForge). No scene is touched.</summary>
        [MenuItem("Funky Monkey/Rebuild Remix Pictures")]
        public static void BuildRemixShow()
        {
            VfxContentBuilder.Build();
            BuildRemixArt();
        }

        private static void BuildRemixArt()
        {
            var scenes = ScriptableObject.CreateInstance<UI.RemixArtLibrary>();
            var middle = new Vector2(0.5f, 0.5f);
            foreach (RemixAttack attack in RemixAttacks.All)
            {
                string folder = "Assets/Art/Remix/" + attack.Art;
                if (!System.IO.File.Exists(folder + "/back.png")) { Debug.LogWarning("No pictures yet for " + attack.Name); continue; }   // the game shows a plain card
                scenes.entries.Add(new UI.RemixArtLibrary.Entry
                {
                    art = attack.Art,
                    back = CharacterArtImporter.SliceStrip(folder + "/back.png", 1, 640, 272, middle)[0],
                    front = CharacterArtImporter.SliceStrip(folder + "/front.png", 1, 640, 272, middle)[0],
                    funky = CharacterArtImporter.SliceStrip(folder + "/funky.png", 6, 240, 240, middle),
                    burst = CharacterArtImporter.SliceStrip(folder + "/burst.png", 6, 640, 272, middle)
                });
            }
            AssetDatabase.CreateAsset(scenes, "Assets/Resources/RemixArtLibrary.asset");
            AssetDatabase.SaveAssets();
        }

        /// <summary>The showcase pictures. A boss without them simply is not introduced.</summary>
        private static void BuildIntros()
        {
            var intros = ScriptableObject.CreateInstance<UI.IntroArtLibrary>();
            var middle = new Vector2(0.5f, 0.5f);
            foreach (string boss in new[] { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo, BossIds.PunkRat, BossIds.EmoOwl, BossIds.ElectroPopFlamingo, BossIds.MainstreamMantis })
            {
                string folder = "Assets/Art/Intros/" + AudioRoutes.BossVoice(boss) + "/";
                if (!new[] { "back", "front", "boss", "flash" }.All(f => File.Exists(folder + f + ".png"))) { Debug.LogWarning("No showcase for " + boss); continue; }
                intros.entries.Add(new UI.IntroArtLibrary.Entry
                {
                    bossId = boss,
                    back = CharacterArtImporter.SliceStrip(folder + "back.png", 1, 640, 360, middle)[0],
                    front = CharacterArtImporter.SliceStrip(folder + "front.png", 1, 640, 360, middle)[0],
                    boss = CharacterArtImporter.SliceStrip(folder + "boss.png", 8, 320, 320, middle),
                    flash = CharacterArtImporter.SliceStrip(folder + "flash.png", 4, 640, 360, middle)
                });
            }
            AssetDatabase.CreateAsset(intros, "Assets/Resources/IntroArtLibrary.asset");
        }

        // ---------------------------------------------------------------- pieces

        private static PlayerController Player(Vector3 position)
        {
            var go = new GameObject("Player") { tag = "Player" };
            go.transform.position = position;
            SpriteAnimSet anims = Anims("funky");
            PlayerController player = PlayerFactory.Configure(go, AssetDatabase.LoadAssetAtPath<MoveLibrary>("Assets/Data/Moves/MoveLibrary.asset"), anims);
            player.spriteRenderer.sortingOrder = 10;
            SpriteClip idle = anims != null ? anims.Find("idle") : null;
            if (idle != null) player.spriteRenderer.sprite = idle.frames[0];
            go.AddComponent<PlayerSession>();
            return player;
        }

        private static ArenaCamera View(Transform target, Rect outer, Rect arena)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.position = new Vector3(Mathf.Max(target.position.x, outer.xMin + 10f), 3.6f, -10f);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.625f;   // 360 px tall at 32 px per unit
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Ink;
            go.AddComponent<AudioListener>();
            go.AddComponent<UniversalAdditionalCameraData>();
            var view = go.AddComponent<ArenaCamera>();
            view.target = target;
            view.outerBounds = outer;
            view.arenaBounds = arena;
            return view;
        }

        private static void Common(float ambient)
        {
            var sun = new GameObject("Global Light 2D").AddComponent<Light2D>();
            sun.lightType = Light2D.LightType.Global;
            sun.intensity = ambient;
            new GameObject("Presentation").AddComponent<PresentationRoot>();
            var transitions = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SceneTransitionManager.prefab");
            PrefabUtility.InstantiatePrefab(transitions);
        }

        private static void GateFrames(GameObject go, BossGate gate, EnvironmentBuilder area, EnvironmentBuilder.Prop prop)
        {
            var art = go.AddComponent<GateArt>();
            art.gate = gate;
            art.opening = area.MainFrames(prop);
            art.openLoop = area.IdleFrames(prop);
            art.loopFps = prop.idleFps;
        }

        private static GameObject Trigger(string name, Vector3 floorPoint, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.position = floorPoint;
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = size;
            box.offset = new Vector2(0f, size.y * 0.5f);
            return go;
        }

        private static SpriteRenderer Curtain(Transform view)
        {
            const string path = "Assets/Art/UI/curtain.png";
            if (!File.Exists(path))
            {
                var texture = new Texture2D(4, 4);
                texture.SetPixels(Enumerable.Repeat(Color.white, 16).ToArray());
                File.WriteAllBytes(path, texture.EncodeToPNG());
                AssetDatabase.ImportAsset(path);
            }
            var go = new GameObject("Curtain");
            go.transform.SetParent(view, false);
            go.transform.localPosition = new Vector3(0f, 0f, 5f);
            go.transform.localScale = new Vector3(320f, 160f, 1f);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = CharacterArtImporter.SliceStrip(path, 1, 4, 4, new Vector2(0.5f, 0.5f))[0];
            r.sortingOrder = 1000;
            r.color = Palette.Ink;
            r.enabled = false;
            return r;
        }

        private static void Embers(Transform parent, Vector3 center, Vector2 size, AmbientKind kind, int count)
        {
            var emitter = new GameObject("Embers").AddComponent<AmbientEmitter>();
            emitter.transform.SetParent(parent, false);
            emitter.transform.position = center;
            emitter.kind = kind;
            emitter.area = size;
            emitter.count = count;
            emitter.sortingOrder = -30;
        }

        private static SpriteAnimSet Anims(string id) => AssetDatabase.FindAssets("t:SpriteAnimSet", new[] { "Assets/Art/Characters/" + id })
            .Select(AssetDatabase.GUIDToAssetPath).Where(p => Path.GetFileNameWithoutExtension(p) == id)
            .Select(AssetDatabase.LoadAssetAtPath<SpriteAnimSet>).FirstOrDefault();

        private static void Save(string sceneName) =>
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), $"Assets/Scenes/{sceneName}.unity");
    }
}
