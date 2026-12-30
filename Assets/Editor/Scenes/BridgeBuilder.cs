using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Puts the course over the owl's bridge together from BridgeLayout: slabs, obstacles, colliders, and the night behind it all.</summary>
    public static class BridgeBuilder
    {
        private const string Folder = "Assets/Art/Passages/owl_bridge/";
        internal const int GroundLayer = 8, OneWayLayer = 11;
        private const int Links = 22, Lift = 8;
        private const float Depth = 2.5f;
        // Behind the torn walls (5), the fighters (10) and falling stones (7 and 13); in front of every layer of the places.
        private const int SkyOrder = 0, SlabOrder = 6, ChainOrder = 8, CenserOrder = 9;

        /// <summary>Turns a plain Run passage into the course.</summary>
        public static void Build(Passage passage)
        {
            var root = passage.gameObject;
            int way = passage.direction;
            passage.tile = null;
            passage.tiles = BridgeLayout.Tiles;
            passage.tileLength = BridgeLayout.TileLength;
            Sprite rimLeft = One("rim_left", 160, 384, 0.5f), rimRight = One("rim_right", 160, 384, 0.5f);
            passage.startEnd = way < 0 ? rimRight : rimLeft;
            passage.finishEnd = way < 0 ? rimLeft : rimRight;
            if (Mathf.Abs(passage.Length - BridgeLayout.Length) > 0.01f) Debug.LogError($"The owl's bridge is {passage.Length} long, its course {BridgeLayout.Length}.");

            var course = root.AddComponent<BridgeCourse>();
            passage.course = course;
            course.direction = way;
            course.dives.AddRange(BridgeLayout.Dives);
            course.rubble = Strip("rubble", 4, 32, 32, 0.5f);
            course.dust = Strip("dust", 6, 64, 64, 0.5f);

            Sprite[] slabs = Strip("slab", 7, 64, 80, 1f - Lift / 80f);
            for (int s = 0; s < BridgeLayout.Spans.Count; s++)
            {
                BridgeLayout.Span span = BridgeLayout.Spans[s];
                int tiles = Mathf.RoundToInt(span.Width / BridgeLayout.SlabTile);
                for (int i = 0; i < tiles; i++)
                {
                    BridgePiece slab = Piece(course, BridgePieceKind.Slab, "Slab", span.From + (i + 0.5f) * BridgeLayout.SlabTile, 0f, slabs[SlabFrame(i, tiles)], SlabOrder);
                    slab.halfWidth = BridgeLayout.SlabTile * 0.5f;
                    slab.body.GetComponent<SpriteRenderer>().flipX = way < 0;
                }
                // The last one lies a little over the floor of the next place, so that nobody trips where they meet.
                float to = s == BridgeLayout.Spans.Count - 1 ? span.To + 1f : span.To, from = s == 0 ? span.From - 1f : span.From;
                var ground = new GameObject("Ground " + s) { layer = GroundLayer };
                ground.transform.SetParent(root.transform, false);
                var box = ground.AddComponent<BoxCollider2D>();
                box.size = new Vector2(to - from, Depth);
                box.offset = new Vector2(way * (from + to) * 0.5f, -Depth * 0.5f);
                course.spans.Add(new BridgeSpan { from = span.From, to = span.To, box = box });
            }

            Sprite stone = One("stone", 96, 136, 1f - Lift / 136f), low = One("wall_low", 64, 50, 0f), high = One("wall_high", 64, 78, 0f), arch = One("arch", 192, 108, 0f), link = One("link", 12, 16, 0.5f);
            Sprite[] censer = Strip("censer", 4, 64, 64, 0.5f);
            foreach (BridgeLayout.Piece p in BridgeLayout.Pieces)
            {
                BridgePiece piece;
                switch (p.Kind)
                {
                    case BridgePieceKind.Crumble:
                        piece = Piece(course, p.Kind, "Loose stone", p.At, p.Top, stone, SlabOrder);
                        // One can come up through it from below, so that nobody hangs under it.
                        Box(piece, new Vector2(p.Half * 2f, 0.4f), new Vector2(0f, -0.2f), true);
                        break;
                    case BridgePieceKind.Wall:
                        piece = Piece(course, p.Kind, "Broken pier", p.At, 0f, p.Top > 2f ? high : low, SlabOrder + 1);
                        Box(piece, new Vector2(p.Half * 2f, p.Top), new Vector2(0f, p.Top * 0.5f), false);
                        break;
                    case BridgePieceKind.Arch:
                        piece = Piece(course, p.Kind, "Fallen arch", p.At, 0f, arch, SlabOrder + 1);
                        Box(piece, new Vector2(p.Half * 2f, p.Top - BridgeLayout.ArchBottom), new Vector2(0f, (p.Top + BridgeLayout.ArchBottom) * 0.5f), false);
                        break;
                    default:
                        piece = Piece(course, p.Kind, "Censer", p.At, course.chainTop - course.chainLength, censer[0], CenserOrder);
                        piece.phase = p.Top;
                        var glow = piece.body.gameObject.AddComponent<LoopingStrip>();
                        glow.frames = censer;
                        glow.fps = 8f;
                        piece.chain = new Transform[Links];
                        for (int i = 0; i < Links; i++) piece.chain[i] = View(root.transform, "Link", new Vector2(p.At * way, course.chainTop - course.chainLength * (i + 0.5f) / Links), link, ChainOrder).transform;
                        break;
                }
                piece.halfWidth = p.Half;
                piece.top = p.Top;
            }
            Night(root, way);
        }

        /// <summary>A strip of arches: torn at both ends, left and right halves in turn. The same choice as in the review pictures of OwlBridgeCourse.</summary>
        public static int SlabFrame(int i, int count) =>
            i == 0 ? 4 : i == count - 1 ? (i % 2 == 0 ? 5 : 6) : (i % 2 == 0 ? 0 : 2) + i / 2 % 2;

        internal static BridgePiece Piece(BridgeCourse course, BridgePieceKind kind, string name, float distance, float y, Sprite sprite, int order)
        {
            var piece = new BridgePiece { kind = kind, distance = distance, body = View(course.transform, $"{name} {distance:0}", new Vector2(distance * course.direction, y), sprite, order).transform, chain = new Transform[0] };
            course.pieces.Add(piece);
            return piece;
        }

        internal static SpriteRenderer View(Transform parent, string name, Vector2 at, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.sortingOrder = order;
            return r;
        }

        internal static void Box(BridgePiece piece, Vector2 size, Vector2 offset, bool oneWay)
        {
            GameObject go = piece.body.gameObject;
            if (oneWay)
            {
                // Its picture shakes; the ground under his feet must not.
                go = new GameObject("Step");
                go.transform.SetParent(piece.body.parent, false);
                go.transform.localPosition = piece.body.localPosition;
            }
            go.layer = oneWay ? OneWayLayer : GroundLayer;
            var box = go.AddComponent<BoxCollider2D>();
            box.size = size;
            box.offset = offset;
            piece.solid = box;
            if (!oneWay) return;
            box.usedByEffector = true;
            var effector = go.AddComponent<PlatformEffector2D>();
            effector.useOneWay = true;
            effector.surfaceArc = 160f;
            effector.useSideFriction = false;
        }

        // ---------------------------------------------------------------- the night

        private static void Night(GameObject root, int way)
        {
            float middle = way * BridgeLayout.Length * 0.5f;
            var night = new GameObject("Night");
            night.transform.SetParent(root.transform, false);
            var backdrop = night.AddComponent<BridgeBackdrop>();
            backdrop.anchor = middle;
            var layers = new List<BridgeBackdrop.Layer>();
            void Add(string file, int width, float factor, int times)
            {
                var layer = new GameObject(file).transform;
                layer.SetParent(night.transform, false);
                Sprite sprite = One(file, width, 384, 0.5f);
                for (int i = 0; i < times; i++)
                {
                    // Pictures reach from 2 below the floor to 10 above it.
                    SpriteRenderer r = View(layer, file, new Vector2(middle + (i - (times - 1) * 0.5f) * width / 32f, 4f), sprite, SkyOrder + layers.Count);
                    r.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                }
                layers.Add(new BridgeBackdrop.Layer { root = layer, factor = factor });
            }
            Add("sky", 960, 0.97f, 1);
            Add("towers", 1440, 0.85f, 2);
            Add("arches", 1440, 0.6f, 3);
            Add("piers", 1440, 0.3f, 4);
            backdrop.layers = layers.ToArray();

            // The view is open along the whole bridge, and through the torn walls at its ends.
            Mask(night.transform, "mask_left", way > 0 ? -0.5f : -BridgeLayout.Length - 0.5f);
            Mask(night.transform, "mask_right", way > 0 ? BridgeLayout.Length + 0.5f : 0.5f);
            SpriteMask open = Mask(night.transform, "mask_open", middle);
            open.transform.localScale = new Vector3(BridgeLayout.Length, 12f, 1f);
        }

        private static SpriteMask Mask(Transform parent, string file, float x)
        {
            var mask = new GameObject(file).AddComponent<SpriteMask>();
            mask.transform.SetParent(parent, false);
            mask.transform.localPosition = new Vector3(x, 4f, 0f);
            mask.sprite = file == "mask_open" ? One(file, 32, 32, 0.5f) : One(file, 160, 384, 0.5f);
            mask.alphaCutoff = 0.5f;
            return mask;
        }

        private static Sprite One(string file, int width, int height, float pivotY) => Strip(file, 1, width, height, pivotY)[0];
        private static Sprite[] Strip(string file, int frames, int width, int height, float pivotY) =>
            CharacterArtImporter.SliceStrip(Folder + file + ".png", frames, width, height, new Vector2(0.5f, pivotY));
    }
}
