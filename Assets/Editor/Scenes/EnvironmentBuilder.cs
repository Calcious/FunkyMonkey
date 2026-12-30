using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Turns a layout.json from the environment generator into ordinary, editable scene objects.</summary>
    public class EnvironmentBuilder
    {
        [Serializable] public class Layout { public string id; public float widthUnits, parallaxOriginX; public Bounds2 cameraBounds; public Spawns spawns; public Layer[] layers; public Platform[] platforms; public Prop[] props; public LightHint[] lights; }
        [Serializable] public class Bounds2 { public float minX, minY, maxX, maxY; }
        [Serializable] public class Spawns { public Vector2 player, boss, bossStage, gate, gateTrigger, exit, loadout, venture, returnFromBoss, dummy, mantisDoor; }
        [Serializable] public class Layer { public string id, file; public float parallax, x, y, width, height, scrollY, tileHeight, scrollX, tileWidth; public int order; }
        [Serializable] public class Platform { public string id, collision, sprite; public float x, y, width; public int order; }
        [Serializable] public class Prop { public string id, file, pivot, interact, idleFile; public float x, y, fps, parallax, width, height, idleFps; public int order, frames, idleFrames; public bool loop, autoplay, flipX; }
        [Serializable] public class LightHint { public float x, y, radius, intensity; public string color; }

        private const int GroundLayer = 8, OneWayLayer = 11;
        private const float LightScale = 0.45f;   // the art is already painted lit; lights only add warmth

        private static readonly Dictionary<string, Sprite[]> Sliced = new Dictionary<string, Sprite[]>();

        public readonly Layout Data;
        public readonly GameObject Root;
        public readonly float Offset;
        private readonly string folder;

        public EnvironmentBuilder(string id, float offset)
        {
            folder = "Assets/Art/Environments/" + id;
            Data = JsonUtility.FromJson<Layout>(File.ReadAllText(folder + "/layout.json"));
            Offset = offset;
            Root = new GameObject("Area_" + id);
            Transform back = Group("Background"), solid = Group("Platforms"), props = Group("Props"), lights = Group("Lights");

            foreach (Layer layer in Data.layers)
            {
                if (layer.scrollX > 0f && layer.tileWidth > 0f || layer.scrollY > 0f && layer.tileHeight > 0f) { BuildScrolling(layer, back); continue; }
                SpriteRenderer r = Sprite(layer.id, back, layer.file, 1, layer.width, layer.height, Vector2.zero, layer.x, layer.y, layer.order);
                AddParallax(r.gameObject, layer.parallax);
            }
            foreach (Platform p in Data.platforms) BuildPlatform(p, solid);
            foreach (Prop p in Data.props) BuildProp(p, props);
            foreach (LightHint l in Data.lights) BuildLight(l, lights);
            Wall("WallLeft", solid, -0.5f);
            Wall("WallRight", solid, Data.widthUnits + 0.5f);
        }

        public Sprite[] Loose(string file, int frames, int width, int height, Vector2 pivot) => Frames(file, frames, width / 32f, height / 32f, pivot);
        public static void ClearCache() => Sliced.Clear();
        public Vector3 At(Vector2 local) => new Vector3(local.x + Offset, local.y, 0f);
        public Rect CameraRect => Rect.MinMaxRect(Data.cameraBounds.minX + Offset, Data.cameraBounds.minY, Data.cameraBounds.maxX + Offset, Data.cameraBounds.maxY);
        public Prop FindProp(string interact) => Array.Find(Data.props, p => p.interact == interact);
        public GameObject FindObject(string id) => Root.transform.Find("Props/" + id).gameObject;
        public Sprite[] IdleFrames(Prop p) => Frames(p.idleFile, p.idleFrames, p.width, p.height, Pivot(p.pivot));
        public Sprite[] MainFrames(Prop p) => Frames(p.file, p.frames, p.width, p.height, Pivot(p.pivot));

        private Transform Group(string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(Root.transform, false);
            return go.transform;
        }

        private Sprite[] Frames(string file, int frames, float width, float height, Vector2 pivot)
        {
            string path = folder + "/" + file;
            if (!Sliced.TryGetValue(path, out Sprite[] sprites))
                Sliced[path] = sprites = CharacterArtImporter.SliceStrip(path, Mathf.Max(1, frames), Mathf.RoundToInt(width * 32), Mathf.RoundToInt(height * 32), pivot);
            return sprites;
        }

        private SpriteRenderer Sprite(string name, Transform parent, string file, int frames, float width, float height, Vector2 pivot, float x, float y, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = At(new Vector2(x, y));
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = Frames(file, frames, width, height, pivot)[0];
            r.sortingOrder = order;
            return r;
        }

        private void BuildScrolling(Layer layer, Transform parent)
        {
            var holder = new GameObject(layer.id);
            holder.transform.SetParent(parent, false);
            holder.transform.position = At(Vector2.zero);
            var scroll = holder.AddComponent<ScrollingLayer>();
            bool sideways = layer.scrollX > 0f;
            scroll.speed = sideways ? layer.scrollX : layer.scrollY;
            scroll.tileHeight = sideways ? layer.tileWidth : layer.tileHeight;
            scroll.sideways = sideways;
            for (int i = 0; i < 2; i++)
                Sprite("Tile" + i, holder.transform, layer.file, 1, layer.width, layer.height, Vector2.zero, layer.x + (sideways ? i * layer.tileWidth : 0f), layer.y + (sideways ? 0f : i * layer.tileHeight), layer.order);
        }

        private void AddParallax(GameObject go, float factor)
        {
            if (Mathf.Approximately(factor, 0f)) return;
            var parallax = go.AddComponent<ParallaxLayer>();
            parallax.factorX = factor;
            parallax.factorY = 0f;
            parallax.anchor = new Vector2(Data.parallaxOriginX + Offset, 0f);
        }

        private void BuildPlatform(Platform p, Transform parent)
        {
            bool oneWay = p.collision == "oneway";
            var go = new GameObject(p.id) { layer = oneWay ? OneWayLayer : GroundLayer };
            go.transform.SetParent(parent, false);
            go.transform.position = At(new Vector2(p.x, p.y));
            float depth = oneWay ? 0.25f : 2.5f, extra = oneWay ? 0f : 1f;
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(p.width + extra * 2f, depth);
            box.offset = new Vector2(p.width * 0.5f, -depth * 0.5f);
            if (oneWay)
            {
                box.usedByEffector = true;
                var effector = go.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true;
                effector.surfaceArc = 160f;
                effector.useSideFriction = false;
            }
            if (string.IsNullOrEmpty(p.sprite)) return;
            int tiles = Mathf.RoundToInt(p.width);
            for (int i = 0; i < tiles; i++)
            {
                string file = $"{p.sprite}_{(i == 0 ? "left" : i == tiles - 1 ? "right" : "mid")}.png";
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/" + file);
                Sprite("Tile" + i, go.transform, file, 1, texture.width / 32f, texture.height / 32f, new Vector2(0f, 1f), p.x + i, p.y, p.order);
            }
        }

        private static Vector2 Pivot(string name) => new Vector2(name.EndsWith("left") ? 0f : 0.5f, name.StartsWith("top") ? 1f : name.StartsWith("center") ? 0.5f : 0f);

        private void BuildProp(Prop p, Transform parent)
        {
            SpriteRenderer r = Sprite(p.id, parent, p.file, p.frames, p.width, p.height, Pivot(p.pivot), p.x, p.y, p.order);
            r.flipX = p.flipX;
            AddParallax(r.gameObject, p.parallax);
            if (p.interact == "pyro")
            {
                var pyro = r.gameObject.AddComponent<StagePyro>();
                pyro.frames = MainFrames(p);
                pyro.fps = p.fps;
            }
            else if (p.frames > 1 && p.loop && p.autoplay)
            {
                var strip = r.gameObject.AddComponent<LoopingStrip>();
                strip.frames = MainFrames(p);
                strip.fps = p.fps;
                strip.flashes = p.id.StartsWith("bolt_") || p.id == "lightning";
                strip.randomStart = !p.id.StartsWith("lava");   // tiled surfaces must stay in step
            }
        }

        private void BuildLight(LightHint l, Transform parent)
        {
            var go = new GameObject("Light");
            go.transform.SetParent(parent, false);
            go.transform.position = At(new Vector2(l.x, l.y));
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            ColorUtility.TryParseHtmlString(l.color, out Color color);
            light.color = color;
            light.intensity = l.intensity * LightScale;
            light.pointLightOuterRadius = l.radius;
            light.pointLightInnerRadius = l.radius * 0.2f;
            go.AddComponent<LightPulse>();
        }

        private void Wall(string name, Transform parent, float x)
        {
            var go = new GameObject(name) { layer = GroundLayer };
            go.transform.SetParent(parent, false);
            go.transform.position = At(new Vector2(x, 0f));
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1f, 24f);
            box.offset = new Vector2(0f, 8f);
        }
    }
}
