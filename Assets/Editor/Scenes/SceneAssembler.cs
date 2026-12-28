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
        private const float ArenaOffset = 60f;

        [MenuItem("Funky Monkey/Rebuild Content And Scenes")]
        public static void BuildAll()
        {
            AssetDatabase.Refresh();
            CharacterArtImporter.ImportAll();
            VfxContentBuilder.Build();
            MoveContentBuilder.Build();
            BossContentBuilder.Build();
            BuildScenes();
        }

        public static void BuildScenes()
        {
            EnvironmentBuilder.ClearCache();
            BuildShrine();
            BuildMetal();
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
            Save("Hub");
        }

        private static void BuildMetal()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var lounge = new EnvironmentBuilder("metal_lounge", 0f);
            var arena = new EnvironmentBuilder("metal_arena", ArenaOffset);
            PlayerController player = Player(lounge.At(lounge.Data.spawns.player));
            ArenaCamera view = View(player.transform, lounge.CameraRect, arena.CameraRect);
            Common(1f);

            var definition = AssetDatabase.LoadAssetAtPath<BossDefinition>("Assets/Data/Bosses/MetalGoat.asset");
            var bossObject = new GameObject("MetalGoat");
            bossObject.transform.position = arena.At(arena.Data.spawns.boss);
            BossController boss = BossFactory.Configure(bossObject, definition, Anims("goat"));
            boss.spriteRenderer.flipX = true;
            boss.hazards.skullSprite = FirstFrame("Assets/Art/Characters/goat/fx", "skull");
            boss.hazards.shockwaveSprite = FirstFrame("Assets/Art/Characters/goat/fx", "shockwave");

            var limits = new GameObject("BossArena").AddComponent<BossArena>();
            limits.minX = ArenaOffset;
            limits.maxX = ArenaOffset + arena.Data.widthUnits;
            limits.floorY = 0f;
            limits.raisedStage = arena.At(arena.Data.spawns.bossStage);
            boss.arena = limits;

            // Gate: art comes from the lounge layout, behaviour from BossGate.
            EnvironmentBuilder.Prop gateProp = lounge.FindProp("arena");
            GameObject gateObject = lounge.FindObject(gateProp.id);
            var gate = gateObject.AddComponent<BossGate>();
            var gateArt = gateObject.AddComponent<GateArt>();
            gateArt.gate = gate;
            gateArt.opening = lounge.MainFrames(gateProp);
            gateArt.openLoop = lounge.IdleFrames(gateProp);
            gateArt.loopFps = gateProp.idleFps;
            var blocker = new GameObject("GateBlocker") { layer = 8 };
            blocker.transform.SetParent(gateObject.transform, false);
            blocker.transform.position = new Vector3(gateProp.x - 0.6f, 3f, 0f);
            var blockerBox = blocker.AddComponent<BoxCollider2D>();
            blockerBox.size = new Vector2(0.4f, 12f);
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

            Trigger("GateTrigger", lounge.At(lounge.Data.spawns.gateTrigger), new Vector2(1f, 6f)).AddComponent<EncounterTrigger>().director = director;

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

            Embers(arena.Root.transform, new Vector3(ArenaOffset + 12f, 3f, 0f), new Vector2(24f, 9f), AmbientKind.Embers, 26);
            Save("Metal");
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

        private static SpriteAnimSet Anims(string id) => AssetDatabase.FindAssets("t:SpriteAnimSet", new[] { "Assets/Art/Characters" })
            .Select(AssetDatabase.GUIDToAssetPath).Where(p => Path.GetFileNameWithoutExtension(p).Contains(id))
            .Select(AssetDatabase.LoadAssetAtPath<SpriteAnimSet>).FirstOrDefault();

        private static Sprite FirstFrame(string folder, string part)
        {
            if (!Directory.Exists(folder)) return null;
            string file = Directory.GetFiles(folder, "*.png").FirstOrDefault(f => Path.GetFileName(f).Contains(part));
            if (file == null) return null;
            var size = part == "skull" ? new Vector2Int(24, 24) : new Vector2Int(32, 24);
            return CharacterArtImporter.SliceStrip(file.Replace('\\', '/'), 4, size.x, size.y, new Vector2(0.5f, 0.5f))[0];
        }

        private static void Save(string sceneName) =>
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), $"Assets/Scenes/{sceneName}.unity");
    }
}
