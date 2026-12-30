using System.Linq;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Puts act 3 of Mainstream Mantis together from PlantLayout: belts, presses, trays, the machines that close, and the dock where it ends.</summary>
    public static class PlantBuilder
    {
        private const string Folder = "Assets/Art/Passages/main_plant/";
        private const int Lift = 8, Rods = 8, Links = 26;
        private const float Depth = 2.5f, Thin = 0.4f, DockAt = 700f, DockWidth = 30f;
        private const int FrameOrder = 4, RodOrder = 5, TileOrder = 6, HeadOrder = 8, CloserOrder = 9, DockOrder = -30;

        /// <summary>The whole act: the way as a course, and the loading dock where the freight lift waits.</summary>
        public static BossStage Stage(Passage way, Rect framing)
        {
            Build(way);
            GameObject dock = Dock();
            var limits = new GameObject("BossArena main_plant").AddComponent<BossArena>();
            limits.minX = DockAt + 1.2f;
            limits.maxX = DockAt + DockWidth - 1.2f;
            limits.floorY = 0f;
            limits.raisedStage = new Vector2(DockAt + DockWidth * 0.5f, 5f);
            return new BossStage
            {
                act = MainstreamMantisBoss.PlantAct, displayName = "The Pressing Plant", root = dock, arena = limits, passage = way, entrance = StageEntrance.Travel,
                cameraBounds = Rect.MinMaxRect(DockAt, framing.yMin, DockAt + DockWidth, framing.yMax),
                playerSpawn = new Vector2(DockAt + 7f, 0f), bossSpawn = new Vector2(DockAt + 16f, 0f)
            };
        }

        private static void Build(Passage passage)
        {
            GameObject root = passage.gameObject;
            passage.tile = null;
            passage.tiles = PlantLayout.Tiles;
            passage.tileLength = PlantLayout.TileLength;
            passage.startEnd = One("rim_left", 160, 384, 0.5f);
            passage.finishEnd = One("rim_right", 160, 384, 0.5f);
            if (Mathf.Abs(passage.Length - PlantLayout.Length) > 0.01f) Debug.LogError($"The plant is {passage.Length} long, its course {PlantLayout.Length}.");

            var course = root.AddComponent<PlantCourse>();
            passage.course = course;
            course.direction = passage.direction;
            course.length = PlantLayout.Length;
            course.rests.AddRange(PlantLayout.Rests);
            course.strikes.AddRange(PlantLayout.Strikes);
            course.drops.AddRange(PlantLayout.Drops);
            course.rollAt.AddRange(PlantLayout.Rolls.Select(r => r.At));
            course.rollFrom.AddRange(PlantLayout.Rolls.Select(r => r.From));
            course.rubble = Strip("rubble", 4, 32, 32, 0.5f);
            course.dust = Strip("dust", 6, 64, 64, 0.5f);
            course.rollFrames = Strip("record_roll", 8, 56, 56, 0.5f);
            course.fallFrames = Strip("record_fall", 8, 56, 56, 0.5f);
            course.dropMark = Strip("drop_mark", 2, 48, 10, 1f);
            course.headFrames = Strip("press_head", 3, 112, 80, 0f);
            course.markFrames = Strip("press_mark", 3, 112, 10, 1f);
            course.burstFrames = Strip("press_burst", 6, 192, 64, 0f);
            course.closerFrames = Strip("closer", 8, 288, 384, 0.5f);
            course.closer = BridgeBuilder.View(root.transform, "Machines", new Vector2(-30f, 4f), course.closerFrames[0], CloserOrder);
            Sprite tray = One("tray", 96, 40, 1f - Lift / 40f);
            course.perch = BridgeBuilder.View(root.transform, "Perch", new Vector2(-30f, 0f), tray, CloserOrder);
            course.closer.enabled = course.perch.enabled = false;

            Ground(course);
            foreach (PlantLayout.Press p in PlantLayout.Presses) course.presses.Add(Press(course, p));
            foreach (PlantLayout.Line l in PlantLayout.Lines) course.lines.Add(Line(course, l, tray));
            foreach (BridgeLayout.Piece p in PlantLayout.Obstacles)
            {
                bool duct = p.Kind == BridgePieceKind.Arch;
                BridgePiece piece = BridgeBuilder.Piece(course, p.Kind, duct ? "Duct" : "Stack", p.At, 0f, duct ? One("duct", 192, 108, 0f) : One("wall_low", 64, 50, 0f), TileOrder + 1);
                piece.halfWidth = p.Half;
                piece.top = p.Top;
                float bottom = duct ? PlantLayout.DuctBottom : 0f;
                BridgeBuilder.Box(piece, new Vector2(p.Half * 2f, p.Top - bottom), new Vector2(0f, (p.Top + bottom) * 0.5f), false);
            }
            ParadeBuilder.Backdrop(root, course.direction, PlantLayout.Length, Folder, "Hall", ("hall", 0.85f, 3), ("machines", 0.6f, 4), ("pipes", 0.3f, 5));
            Alive(root.transform.Find("Hall/hall"), root.transform.Find("Hall/machines"), root.transform.Find("Hall/pipes"), 0);
        }

        private static void Ground(PlantCourse course)
        {
            Sprite[] floor = Strip("floor", 4, 64, 80, 1f - Lift / 80f);
            Sprite[][] belt = { Strip("belt_left", 8, 64, 80, 1f - Lift / 80f), Strip("belt_mid", 8, 64, 80, 1f - Lift / 80f), Strip("belt_right", 8, 64, 80, 1f - Lift / 80f) };
            for (int s = 0; s < PlantLayout.Spans.Count; s++)
            {
                PlantLayout.Span span = PlantLayout.Spans[s];
                bool first = s == 0, last = s == PlantLayout.Spans.Count - 1;
                bool joinsLeft = first || PlantLayout.Spans[s - 1].To > span.From - 0.01f, joinsRight = last || PlantLayout.Spans[s + 1].From < span.To + 0.01f;
                int count = Mathf.RoundToInt(span.Width / BridgeLayout.SlabTile);
                for (int i = 0; i < count; i++)
                {
                    bool left = i == 0, right = i == count - 1;
                    Sprite[] frames = span.Belt ? belt[left ? 0 : right ? 2 : 1] : null;
                    Sprite picture = span.Belt ? frames[0] : floor[left && !joinsLeft ? 0 : right && !joinsRight ? 3 : 1 + i % 2];
                    BridgePiece tile = BridgeBuilder.Piece(course, BridgePieceKind.Slab, span.Belt ? "Belt" : "Floor", span.From + (i + 0.5f) * BridgeLayout.SlabTile, 0f, picture, TileOrder);
                    tile.halfWidth = BridgeLayout.SlabTile * 0.5f;
                    tile.frames = frames;
                }
                // The first and the last lie a little over the floors of the places they join.
                float from = first ? span.From - 1f : span.From, to = last ? span.To + 1f : span.To;
                BoxCollider2D box = Solid(course.transform, "Ground " + s, (from + to) * 0.5f * course.direction, -Depth * 0.5f, to - from, Depth);
                course.spans.Add(new BridgeSpan { from = span.From, to = span.To, push = span.Belt ? PlantLayout.Push : 0f, box = box });
            }
        }

        private static PlantPress Press(PlantCourse course, PlantLayout.Press p)
        {
            var root = course.transform;
            float x = p.At * course.direction;
            BridgeBuilder.View(root, "Press frame", new Vector2(x, 4f), One("press_frame", 160, 384, 0.5f), FrameOrder);
            var press = new PlantPress
            {
                distance = p.At, beat = p.Beat, mark = BridgeBuilder.View(root, "Press mark", new Vector2(x, 0f), course.markFrames[0], TileOrder + 1),
                head = BridgeBuilder.View(root, "Press head", new Vector2(x, course.raised), course.headFrames[0], HeadOrder), rod = new SpriteRenderer[Rods]
            };
            Sprite rod = One("press_rod", 24, 32, 0f);
            for (int i = 0; i < Rods; i++) press.rod[i] = BridgeBuilder.View(root, "Rod", new Vector2(x, course.raised + 2.4f + i), rod, RodOrder);
            // High enough that nobody gets over it.
            press.head.gameObject.layer = BridgeBuilder.GroundLayer;
            press.solid = press.head.gameObject.AddComponent<BoxCollider2D>();
            press.solid.size = new Vector2(PlantLayout.PressHalf * 2f, 12f);
            press.solid.offset = new Vector2(0f, 6f);
            press.solid.enabled = false;
            return press;
        }

        private static PlantLine Line(PlantCourse course, PlantLayout.Line l, Sprite tray)
        {
            var line = new PlantLine { from = l.From, to = l.To, low = l.Low, high = l.High, trays = new PlantTray[course.TraysFor(l.To - l.From)] };
            Sprite link = One("link", 12, 16, 0.5f);
            for (int i = 0; i < line.trays.Length; i++)
            {
                SpriteRenderer view = BridgeBuilder.View(course.transform, "Tray", new Vector2(l.To * course.direction, 9f), tray, TileOrder);
                for (int k = 0; k < Links * 2; k++) BridgeBuilder.View(view.transform, "Link", new Vector2(k % 2 == 0 ? -1.1f : 1.1f, 0.3f + k / 2 * 0.42f), link, TileOrder - 1);
                view.gameObject.layer = BridgeBuilder.OneWayLayer;
                var box = view.gameObject.AddComponent<BoxCollider2D>();
                box.size = new Vector2(course.trayHalf * 2f, Thin);
                box.offset = new Vector2(0f, -Thin * 0.5f);
                box.usedByEffector = true;
                var effector = view.gameObject.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true;
                effector.surfaceArc = 160f;
                effector.useSideFriction = false;
                line.trays[i] = new PlantTray { body = view.transform, solid = box };
            }
            return line;
        }

        /// <summary>What moves behind the way: hot vinyl under the furnaces, blanks on their belt, steam behind the machines. Every picture gets its own. Uses the orders from first to first + 3.</summary>
        private static void Alive(Transform hall, Transform machines, Transform pipes, int first)
        {
            Sprite[] vinyl = Strip("vinyl", 8, 48, 42, 0.5f), racks = Strip("racks", 12, 144, 50, 0.5f), steam = Strip("steam", 12, 64, 112, 0f);
            foreach (SpriteRenderer picture in Pictures(hall, first))
            {
                foreach (int x in new[] { 216, 648, 1224 }) Moving(picture, "Vinyl", x, 197, vinyl, 10f, first + 1);
                for (int x = 72; x < 1440; x += 144) Moving(picture, "Racks", x, 245, racks, 8f, first + 1);
            }
            foreach (SpriteRenderer picture in Pictures(machines, first + 2))
                foreach (var (x, y) in new[] { (406, 140), (742, 150), (1270, 140) }) Moving(picture, "Steam", x, y, steam, 8f, first + 1);
            Pictures(pipes, first + 3);
        }

        private static SpriteRenderer[] Pictures(Transform layer, int order)
        {
            SpriteRenderer[] pictures = layer.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer p in pictures) p.sortingOrder = order;
            return pictures;
        }

        /// <param name="x">Pixels from the left edge of the picture.</param>
        /// <param name="y">Pixels from its upper edge, to the pivot.</param>
        private static void Moving(SpriteRenderer picture, string name, int x, int y, Sprite[] frames, float fps, int order)
        {
            SpriteRenderer view = BridgeBuilder.View(picture.transform, name, new Vector2((x - 720) / 32f, (192 - y) / 32f), frames[0], order);
            view.maskInteraction = picture.maskInteraction;
            var strip = view.gameObject.AddComponent<LoopingStrip>();
            strip.frames = frames;
            strip.fps = fps;
            strip.randomStart = name == "Steam";   // the belt has to stay in one piece
        }

        /// <summary>The last hall: flat floor, finished records in piles, room for both. The lift starts here.</summary>
        private static GameObject Dock()
        {
            var root = new GameObject("Area_main_plant");
            root.transform.position = new Vector3(DockAt, 0f, 0f);
            Transform Layer(string file)
            {
                Transform layer = new GameObject(file).transform;
                layer.SetParent(root.transform, false);
                BridgeBuilder.View(layer, file, new Vector2(DockWidth * 0.5f, 4f), One(file, 1440, 384, 0.5f), DockOrder);
                return layer;
            }
            Alive(Layer("hall"), Layer("machines"), Layer("pipes"), DockOrder - 1);
            Sprite[] floor = Strip("floor", 4, 64, 80, 1f - Lift / 80f);
            for (int i = -1; i <= DockWidth / 2f; i++) BridgeBuilder.View(root.transform, "Floor", new Vector2(i * 2f + 1f, 0f), floor[1 + (i + 2) % 2], DockOrder + 4);
            foreach (float x in new[] { 19.5f, 21.2f, 26f }) BridgeBuilder.View(root.transform, "Pile", new Vector2(x, 0f), One(x < 20f ? "wall_high" : "wall_low", 64, x < 20f ? 78 : 50, 0f), DockOrder + 3);
            Solid(root.transform, "floor", DockWidth * 0.5f, -Depth * 0.5f, DockWidth + 2f, Depth);
            Solid(root.transform, "WallLeft", -0.5f, 8f, 1f, 24f);
            Solid(root.transform, "WallRight", DockWidth + 0.5f, 8f, 1f, 24f);
            return root;
        }

        private static BoxCollider2D Solid(Transform parent, string name, float x, float y, float width, float height)
        {
            var go = new GameObject(name) { layer = BridgeBuilder.GroundLayer };
            go.transform.SetParent(parent, false);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(width, height);
            box.offset = new Vector2(x, y);
            return box;
        }

        private static Sprite One(string file, int width, int height, float pivotY) => Strip(file, 1, width, height, pivotY)[0];

        /// <summary>Stops the build with the name of the picture, before a scene with holes in it can be saved.</summary>
        private static Sprite[] Strip(string file, int frames, int width, int height, float pivotY)
        {
            string path = Folder + file + ".png";
            if (!System.IO.File.Exists(path)) throw new System.IO.FileNotFoundException("The pressing plant has no picture " + path + ". Main.unity was not saved.", path);
            Sprite[] sprites = CharacterArtImporter.SliceStrip(path, frames, width, height, new Vector2(0.5f, pivotY));
            if (sprites.Length != frames)
                throw new System.InvalidOperationException($"{path} gave {sprites.Length} of {frames} pictures of {width}x{height}. If it is being painted right now, wait and build again. Main.unity was not saved.");
            return sprites;
        }
    }
}
