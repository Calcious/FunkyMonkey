using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Puts the flamingo's parade together from ParadeLayout: tiles of light, roads of glass, cannons, drums, lifts, screens and the mirror ball.</summary>
    public static class ParadeBuilder
    {
        private const string Folder = "Assets/Art/Passages/pop_float/";
        private const int Lift = 8, States = 3, Colors = 3;
        private const float Depth = 2.5f, Thin = 0.4f;
        private const int SkyOrder = 0, TileOrder = 6, BallOrder = 8;

        public static void Build(Passage passage)
        {
            var root = passage.gameObject;
            int way = passage.direction;
            passage.tile = null;
            passage.vehicle = null;
            passage.tiles = ParadeLayout.Tiles;
            Sprite rimLeft = One("rim_left", 160, 384, 0.5f), rimRight = One("rim_right", 160, 384, 0.5f);
            passage.startEnd = way < 0 ? rimRight : rimLeft;
            passage.finishEnd = way < 0 ? rimLeft : rimRight;
            if (Mathf.Abs(passage.Length - ParadeLayout.Length) > 0.01f) Debug.LogError($"The parade is {passage.Length} long, its course {ParadeLayout.Length}.");

            var course = root.AddComponent<ParadeCourse>();
            passage.course = course;
            course.direction = way;
            course.length = ParadeLayout.Length;
            course.spins.AddRange(ParadeLayout.Spins);
            course.rubble = Strip("rubble", 4, 32, 32, 0.5f);
            course.dust = Strip("glitter", 6, 64, 64, 0.5f);
            course.confetti = Strip("confetti", 6, 8, 8, 0.5f);
            course.ballFrames = Strip("ball", 24, 160, 160, 0.5f);
            course.ball = BridgeBuilder.View(root.transform, "Mirror ball", new Vector2(-30f * way, 0f), course.ballFrames[0], BallOrder);
            course.ball.enabled = false;

            Sprite[] tiles = Strip("tile", Colors * States * 3, 64, 80, 1f - Lift / 80f), glass = Strip("glass", States * 3, 64, 40, 1f - Lift / 40f);
            for (int s = 0; s < ParadeLayout.Spans.Count; s++) Road(course, s, ParadeLayout.Spans[s], tiles, glass);

            Sprite[] cannon = Strip("cannon", 2, 96, 64, 0f), drum = Strip("drum", 2, 64, 40, 0f), star = Strip("lift", 2, 128, 64, 1f - Lift / 64f);
            Sprite screen = One("screen", 64, 96, 0f);
            foreach (ParadeLayout.Piece p in ParadeLayout.Pieces)
            {
                BridgePiece piece;
                switch (p.Kind)
                {
                    case BridgePieceKind.Wall:
                        piece = BridgeBuilder.Piece(course, p.Kind, "Screens", p.At, 0f, screen, TileOrder + 1);
                        BridgeBuilder.Box(piece, new Vector2(p.Half * 2f, p.Top), new Vector2(0f, p.Top * 0.5f), false);
                        break;
                    case BridgePieceKind.Lift:
                        piece = BridgeBuilder.Piece(course, p.Kind, "Star lift", p.At, p.Top, star[0], TileOrder);
                        BridgeBuilder.Box(piece, new Vector2(p.Half * 2f, Thin), new Vector2(0f, -Thin * 0.5f), true);
                        piece.frames = star;
                        break;
                    case BridgePieceKind.Cannon:
                        piece = BridgeBuilder.Piece(course, p.Kind, "Confetti cannon", p.At, 0f, cannon[0], TileOrder + 1);
                        piece.frames = cannon;
                        break;
                    default:
                        piece = BridgeBuilder.Piece(course, p.Kind, "Drum", p.At, 0f, drum[0], TileOrder + 1);
                        piece.frames = drum;
                        break;
                }
                piece.halfWidth = p.Half;
                piece.top = p.Top;
                piece.power = p.Power;
                if (way < 0) piece.body.GetComponent<SpriteRenderer>().flipX = true;
            }
            Backdrop(root, way, ParadeLayout.Length, Folder, "Screens and crowd", ("screens", 0.65f, 3), ("crowd", 0.45f, 4), ("pillars", 0.25f, 5));
        }

        private static void Road(ParadeCourse course, int index, ParadeLayout.Span span, Sprite[] tiles, Sprite[] glass)
        {
            int way = course.direction, count = Mathf.RoundToInt(span.Width / BridgeLayout.SlabTile);
            for (int i = 0; i < count; i++)
            {
                // Colors go round, the ends of a road are rounded.
                int cap = i == 0 ? 1 : i == count - 1 ? 2 : 0, color = (index + i) % Colors;
                var frames = new Sprite[States];
                for (int k = 0; k < States; k++) frames[k] = span.High ? glass[k * 3 + cap] : tiles[(color * States + k) * 3 + cap];
                BridgePiece tile = BridgeBuilder.Piece(course, BridgePieceKind.Slab, span.High ? "Glass" : "Tile", span.From + (i + 0.5f) * BridgeLayout.SlabTile, span.Top, frames[0], TileOrder);
                tile.halfWidth = BridgeLayout.SlabTile * 0.5f;
                tile.top = span.Top;
                tile.frames = frames;
                tile.body.GetComponent<SpriteRenderer>().flipX = way < 0;
            }
            // The first and the last lie a little over the floors of the places they join.
            float from = index == 0 ? span.From - 1f : span.From, to = index == ParadeLayout.Spans.Count - 1 ? span.To + 1f : span.To, deep = span.High ? Thin : Depth;
            var ground = new GameObject("Ground " + index) { layer = span.High ? BridgeBuilder.OneWayLayer : BridgeBuilder.GroundLayer };
            ground.transform.SetParent(course.transform, false);
            var box = ground.AddComponent<BoxCollider2D>();
            box.size = new Vector2(to - from, deep);
            box.offset = new Vector2(way * (from + to) * 0.5f, span.Top - deep * 0.5f);
            course.spans.Add(new BridgeSpan { from = span.From, to = span.To, top = span.Top, box = box });
            if (!span.High) return;
            box.usedByEffector = true;
            var effector = ground.AddComponent<PlatformEffector2D>();
            effector.useOneWay = true;
            effector.surfaceArc = 160f;
            effector.useSideFriction = false;
        }

        // ---------------------------------------------------------------- behind it

        /// <summary>Layers of 45 units that move slower than the way, seen only through the hole between the two torn walls.</summary>
        internal static void Backdrop(GameObject root, int way, float length, string folder, string name, params (string file, float factor, int times)[] pictures)
        {
            Sprite Of(string file, int width, int height) => CharacterArtImporter.SliceStrip(folder + file + ".png", 1, width, height, new Vector2(0.5f, 0.5f))[0];
            float middle = way * length * 0.5f;
            var night = new GameObject(name);
            night.transform.SetParent(root.transform, false);
            var backdrop = night.AddComponent<BridgeBackdrop>();
            backdrop.anchor = middle;
            var layers = new List<BridgeBackdrop.Layer>();
            foreach (var (file, factor, times) in pictures)
            {
                var layer = new GameObject(file).transform;
                layer.SetParent(night.transform, false);
                Sprite sprite = Of(file, 1440, 384);
                for (int i = 0; i < times; i++)
                    BridgeBuilder.View(layer, file, new Vector2(middle + (i - (times - 1) * 0.5f) * 45f, 4f), sprite, SkyOrder + layers.Count).maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                layers.Add(new BridgeBackdrop.Layer { root = layer, factor = factor });
            }
            backdrop.layers = layers.ToArray();

            SpriteMask Mask(string file, float x)
            {
                var mask = new GameObject(file).AddComponent<SpriteMask>();
                mask.transform.SetParent(night.transform, false);
                mask.transform.localPosition = new Vector3(x, 4f, 0f);
                mask.sprite = file == "mask_open" ? Of(file, 32, 32) : Of(file, 160, 384);
                mask.alphaCutoff = 0.5f;
                return mask;
            }
            Mask("mask_left", way > 0 ? -0.5f : -length - 0.5f);
            Mask("mask_right", way > 0 ? length + 0.5f : 0.5f);
            Mask("mask_open", middle).transform.localScale = new Vector3(length, 12f, 1f);
        }

        private static Sprite One(string file, int width, int height, float pivotY) => Strip(file, 1, width, height, pivotY)[0];
        private static Sprite[] Strip(string file, int frames, int width, int height, float pivotY) =>
            CharacterArtImporter.SliceStrip(Folder + file + ".png", frames, width, height, new Vector2(0.5f, pivotY));
    }
}
