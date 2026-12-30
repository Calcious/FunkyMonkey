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
            UpdateBuildList();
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
            Save("Hub");
        }

        /// <summary>One device of the Shrine, one thing it does.</summary>
        private static void Device(EnvironmentBuilder area, string interact, ShrineSpotKind kind, string prompt, UI.ShrineUi ui)
        {
            ShrineSpot spot = Trigger(kind + "Spot", new Vector3(area.FindProp(interact).x, 0f, 0f), new Vector2(3f, 3f)).AddComponent<ShrineSpot>();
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
            stages.stages.Add(Stage(ElectroPopFlamingoBoss.PrismAct, "Hall of Holograms", prisms, Limits(prisms), Way("pop_float", PassageKind.Ride, 1)));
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
        private static void UpdateBuildList() => EditorBuildSettings.scenes =
            new[] { "MainMenu", "Hub", "LevelSelect", "Metal", "Synth", "Grunge", "Dub", "Rap", "Punk", "Emo", "Pop" }.Select(n => new EditorBuildSettingsScene($"Assets/Scenes/{n}.unity", true)).ToArray();

        /// <summary>Data the menus look up at runtime.</summary>
        private static void BuildResources()
        {
            var portraits = ScriptableObject.CreateInstance<PortraitLibrary>();
            var files = new (string id, string file)[]
            {
                (UI.BossCatalog.FunkyId, "funky"), (UI.BossCatalog.FunkyId + "." + OutfitIds.SaturdayNight, "funky_saturday"), (UI.BossCatalog.FunkyId + "." + OutfitIds.TourShirt, "funky_tour"), (UI.BossCatalog.FunkyId + "." + OutfitIds.NeonRider, "funky_neon"), (UI.BossCatalog.FunkyId + "." + OutfitIds.FlannelDrifter, "funky_flannel"), (UI.BossCatalog.FunkyId + "." + OutfitIds.MainStage, "funky_stage"), (UI.BossCatalog.FunkyId + "." + OutfitIds.GoldenEra, "funky_golden"), (UI.BossCatalog.FunkyId + "." + OutfitIds.RiotGear, "funky_riot"), (UI.BossCatalog.FunkyId + "." + OutfitIds.Nocturne, "funky_nocturne"), (BossIds.MetalGoat, "metal_goat"), (BossIds.ElectroPopFlamingo, "electro_flamingo"),
                (BossIds.BassPeacock, "bass_peacock"), (BossIds.McBamboo, "mc_bamboo"), (BossIds.KurtCrowbain, "kurt_crowbain"),
                (BossIds.SynthHawk, "synth_hawk"), (BossIds.EmoOwl, "emo_owl"), (BossIds.PunkRat, "punk_rat"), (BossIds.ElectroPopFlamingo, "electro_pop_flamingo"),
                (UI.BossCatalog.FunkyId + "." + OutfitIds.Headliner, "funky_headliner")
            };
            foreach (var (id, file) in files)
            {
                Sprite sprite = CharacterArtImporter.SliceStrip($"Assets/Art/Portraits/{file}.png", 1, 96, 96, new Vector2(0.5f, 0.5f))[0];
                portraits.entries.Add(new PortraitLibrary.Entry { id = id, size = 96, sprite = sprite });
            }
            AssetDatabase.CreateAsset(portraits, "Assets/Resources/PortraitLibrary.asset");

            var outfits = ScriptableObject.CreateInstance<OutfitLibrary>();
            outfits.entries.Add(new OutfitLibrary.Entry { id = OutfitIds.Classic, animations = Anims("funky") });
            outfits.entries.Add(new OutfitLibrary.Entry { id = OutfitIds.SaturdayNight, animations = Anims("funky_saturday") });
            outfits.entries.Add(new OutfitLibrary.Entry { id = OutfitIds.TourShirt, animations = Anims("funky_tour") });
            outfits.entries.Add(new OutfitLibrary.Entry { id = OutfitIds.NeonRider, animations = Anims("funky_neon") });
            outfits.entries.Add(new OutfitLibrary.Entry { id = OutfitIds.FlannelDrifter, animations = Anims("funky_flannel") });
            outfits.entries.Add(new OutfitLibrary.Entry { id = OutfitIds.MainStage, animations = Anims("funky_stage") });
            outfits.entries.Add(new OutfitLibrary.Entry { id = OutfitIds.GoldenEra, animations = Anims("funky_golden") });
            outfits.entries.Add(new OutfitLibrary.Entry { id = OutfitIds.RiotGear, animations = Anims("funky_riot") });
            outfits.entries.Add(new OutfitLibrary.Entry { id = OutfitIds.Nocturne, animations = Anims("funky_nocturne") });
            outfits.entries.Add(new OutfitLibrary.Entry { id = OutfitIds.Headliner, animations = Anims("funky_headliner") });
            AssetDatabase.CreateAsset(outfits, "Assets/Resources/OutfitLibrary.asset");

            var scenes = ScriptableObject.CreateInstance<UI.RemixArtLibrary>();
            var middle = new Vector2(0.5f, 0.5f);
            foreach (RemixAttack attack in RemixAttacks.All)
            {
                string folder = "Assets/Art/Remix/" + attack.Art;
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
            BuildIntros();
        }

        /// <summary>The showcase pictures. A boss without them simply is not introduced.</summary>
        private static void BuildIntros()
        {
            var intros = ScriptableObject.CreateInstance<UI.IntroArtLibrary>();
            var middle = new Vector2(0.5f, 0.5f);
            foreach (string boss in new[] { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo, BossIds.PunkRat, BossIds.EmoOwl, BossIds.ElectroPopFlamingo })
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
