using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FunkyMonkey.EditorTools
{
    /// <summary>
    /// Puts the last concert together. Every rival gets only the two clips he plays (`play_loop` where he has one), copied out of his sprite set, so the scene
    /// loads those pictures and not nine whole sets.
    /// </summary>
    public static class EndingBuilder
    {
        /// <summary>Two beats long, with an accent on each. The four who had no clip with an instrument got one for the concert.</summary>
        private const string PlayLoop = "play_loop";
        private const float Front = -0.4f, Back = 1.16f;   // on the marks of the boards, and on the riser behind them
        private const int BackBeam = 2, BackOrder = 6, FrontBeam = 9, FrontOrder = 13, FunkyOrder = 17;

        /// <summary>Only the ending. The other scenes stay as they are.</summary>
        [MenuItem("Funky Monkey/Rebuild Ending")]
        public static void Rebuild()
        {
            AssetDatabase.Refresh();
            foreach (string art in new[] { "owl", "punk", "pop", "dub" }) if (!Has(art, PlayLoop) && File.ReadAllText($"Assets/Art/Characters/{art}/{art}.anims.json").Contains(PlayLoop)) CharacterArtImporter.Import(art, art);
            AssetDatabase.SaveAssets();
            EnvironmentBuilder.ClearCache();
            Build();
            SceneAssembler.UpdateBuildList();
            AssetDatabase.SaveAssets();
        }

        public static void Build()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var stage = new EnvironmentBuilder("main_stage", 0f);

            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(12f, 3.625f, -10f);
            var view = cameraObject.AddComponent<Camera>();
            view.orthographic = true;
            view.orthographicSize = 5.625f;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Palette.Ink;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<UniversalAdditionalCameraData>();
            var sun = new GameObject("Global Light 2D").AddComponent<Light2D>();
            sun.lightType = Light2D.LightType.Global;
            sun.intensity = 1f;
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SceneTransitionManager.prefab"));

            var show = new GameObject("Ending").AddComponent<EndingDirector>();
            show.view = view;
            foreach (SpriteRenderer r in stage.Root.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (r.transform.parent.name == "confetti") continue;
                string id = r.name;
                (id.StartsWith("ray_") ? show.beams : id.StartsWith("bulbs_") || id == "ball" ? show.lamps : show.scenery).Add(r);
                if (id.StartsWith("crowd_")) show.crowd.Add(r.GetComponent<LoopingStrip>());
            }
            foreach (Light2D light in stage.Root.GetComponentsInChildren<Light2D>())
            {
                Object.DestroyImmediate(light.GetComponent<LightPulse>());   // the song moves the light here
                show.lights.Add(light);
            }

            foreach (Transform t in stage.Root.GetComponentsInChildren<Transform>(true).Where(t => t.name == "confetti").ToArray()) Object.DestroyImmediate(t.gameObject);
            show.confetti = new GameObject("Confetti").AddComponent<EndingConfetti>();
            show.confetti.paper = CharacterArtImporter.SliceStrip("Assets/Art/Passages/pop_float/confetti.png", 6, 8, 8, new Vector2(0.5f, 0.5f));
            show.confetti.shapes = VfxLibrary.Load().Find(Vfx.CriticalConfetti).frames.ToArray();

            Sprite beam = stage.Loose("spot.png", 1, 176, 312, new Vector2(0.5f, 0f))[0], pool = stage.Loose("pool.png", 1, 112, 18, new Vector2(0.5f, 0.5f))[0];
            var band = new GameObject("Band").transform;
            show.funky = Player(band, UI.BossCatalog.FunkyId, 12f, Front, false, 0, Palette.Gold, beam, pool, FunkyOrder);
            // From the back left to the front right, in the order in which they come on.
            int turn = 0;
            EndingPlayer Rival(string id, string art, float x, bool back, string groove, int grooveBeats, string solo, int soloBeats)
            {
                EndingPlayer p = Player(band, id, x, back ? Back : Front, x > 12f, EndingSong.FirstJoin + turn++ * EndingSong.JoinEvery, UI.UiTheme.Rgb(UI.BossCatalog.Find(id).Color), beam, pool, back ? BackOrder : FrontOrder);
                p.groove = Has(art, PlayLoop) ? Part(art, PlayLoop, 2) : Part(art, groove, grooveBeats);
                p.solo = Part(art, solo, soloBeats);
                p.picture.sprite = p.groove.frames[0];
                show.rivals.Add(p);
                return p;
            }
            Rival(BossIds.MetalGoat, "goat", 6.3f, true, "solo", 2, "attack_infernal_solo", 1);
            Rival(BossIds.SynthHawk, "hawk", 17.2f, true, "attack_arpeggio", 2, "attack_thunder_chord", 4);
            Rival(BossIds.PunkRat, "punk", 8.6f, false, "idle", 2, "telegraph_anarchy", 4);
            Rival(BossIds.McBamboo, "rap", 15.7f, false, "cypher", 2, "attack_spit_bars", 4);
            Rival(BossIds.KurtCrowbain, "crow", 4.1f, false, "sit", 2, "attack_bleeding_chorus", 2);
            Rival(BossIds.ElectroPopFlamingo, "pop", 20.1f, true, "conduct", 2, "attack_flash_dance", 4);
            Rival(BossIds.EmoOwl, "owl", 19.7f, false, "idle", 4, "attack_midnight_waltz", 4);
            Rival(BossIds.BassPeacock, "dub", 12f, true, "idle", 2, "display", 4);

            const string fx = "Assets/Art/Characters/mantis/fx/mantis_record_funky_";
            var middle = new Vector2(0.5f, 0.5f);
            show.recordArrives = CharacterArtImporter.SliceStrip(fx + "flip.png", 10, 96, 96, middle);
            show.recordTurns = CharacterArtImporter.SliceStrip(fx + "loop.png", 12, 96, 96, middle);
            var at = new Vector3(14.1f, 1.1f, 0f);
            show.record = Picture("Record", null, show.recordTurns[0], at, FrontOrder);
            show.recordTop = Picture("Record, upper half", null, null, at, FrontOrder);
            show.recordBottom = Picture("Record, lower half", null, null, at, FrontOrder);
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), $"Assets/Scenes/{EndingDirector.SceneName}.unity");
        }

        private static EndingPlayer Player(Transform parent, string id, float x, float y, bool left, int joinsAt, Color color, Sprite beam, Sprite pool, int order)
        {
            bool back = order == BackOrder;
            var p = new GameObject(UI.BossCatalog.Find(id)?.Name ?? "Funky").AddComponent<EndingPlayer>();
            p.transform.SetParent(parent, false);
            p.bossId = id;
            p.joinsAt = joinsAt;
            p.color = color;
            p.beam = Picture("Beam", p.transform, beam, new Vector3(x, y - 0.1f, 0f), back ? BackBeam : FrontBeam);
            p.pool = Picture("Pool", p.transform, pool, new Vector3(x, y, 0f), (back ? BackBeam : FrontBeam) + 1);
            p.picture = Picture("Picture", p.transform, null, new Vector3(x, y, 0f), order);
            p.picture.flipX = left;
            return p;
        }

        private static SpriteClip Clip(string art, string clip) => AssetDatabase.LoadAssetAtPath<SpriteAnimSet>($"Assets/Art/Characters/{art}/{art}.asset").Find(clip);
        private static bool Has(string art, string clip) => Clip(art, clip)?.frames is { Length: > 0 };

        private static EndingPart Part(string art, string clip, int beats)
        {
            SpriteClip found = Clip(art, clip);
            if (found == null) throw new System.InvalidOperationException($"{art} has no clip {clip}");
            return new EndingPart { frames = found.frames.ToArray(), beats = beats };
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
    }
}
