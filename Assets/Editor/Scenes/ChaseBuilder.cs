using System.Linq;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Lays out the Stampede course. Distances count from Funky's start; the direction mirrors everything.</summary>
    public static class ChaseBuilder
    {
        private const float Length = 168f, StartInset = 15f;
        private const int GroundLayer = 8, OneWayLayer = 11;
        private static readonly Vector2 Foot = new Vector2(0.5f, 0f);

        private static readonly float[] Amps = { 14f, 21f, 46f, 74f, 95f, 143f }, Stacks = { 37f, 81f, 123f, 130f, 156f },
            Spikes = { 29f, 88f, 149f }, Gates = { 67f, 101f, 137f, 162f };
        /// <summary>Catwalks over a bed of spikes: start and tiles.</summary>
        private static readonly (float from, int tiles)[] Catwalks = { (52f, 8), (107f, 10) };

        public static ChaseCourse Build(EnvironmentBuilder hall, int direction)
        {
            var root = new GameObject("Course");
            root.transform.SetParent(hall.Root.transform, false);
            var course = root.AddComponent<ChaseCourse>();
            course.direction = direction;
            course.startX = hall.Offset + (direction < 0 ? hall.Data.widthUnits - StartInset : StartInset);
            course.length = Length;
            course.skullDrops.AddRange(new[] { 42f, 78f, 111f, 146f });
            course.skullRolls.AddRange(new[] { 25f, 60f, 91f, 126f });

            Sprite amp = One(hall, "ob_amp.png", 48, 40), stack = One(hall, "ob_stack.png", 64, 72), spikes = One(hall, "ob_spikes.png", 64, 20),
                pillar = One(hall, "pillar.png", 64, 320), pillarBroken = One(hall, "pillar_broken.png", 64, 320), rubble = One(hall, "rubble.png", 64, 32);
            Sprite light = hall.Loose("ob_light.png", 1, 48, 40, new Vector2(0.5f, 0.5f))[0], vent = One(hall, "ob_firegate_off.png", 40, 320);
            Sprite[] fire = hall.Loose("ob_firegate.png", 6, 40, 320, Foot);

            for (float d = -8f; d < Length + 8f; d += 8f)
            {
                Piece(course, ChaseObstacleKind.Pillar, "Pillar", d, 0f, pillar, -20).broken = pillarBroken;
                Piece(course, ChaseObstacleKind.Pillar, "Light", d + 4f, 8.2f, light, -19);
            }
            foreach (float d in Amps) Solid(Piece(course, ChaseObstacleKind.Barrier, "Amp", d, 0f, amp, 2), 1.5f, 1.2f, rubble);
            foreach (float d in Stacks) Solid(Piece(course, ChaseObstacleKind.Barrier, "Stack", d, 0f, stack, 2), 2f, 2.2f, rubble);
            foreach (float d in Spikes) SpikeBed(course, d, spikes);
            for (int i = 0; i < Gates.Length; i++)
            {
                ChaseObstacle gate = Piece(course, ChaseObstacleKind.FireGate, "Fire gate", Gates[i], 0f, vent, 1);
                gate.dangerOffset = new Vector2(0f, 4f);
                gate.dangerSize = new Vector2(0.8f, 8f);
                gate.damage = 10f;
                gate.startAt = i * 0.6f;
                var flames = new GameObject("Fire");
                flames.transform.SetParent(gate.transform, false);
                var r = flames.AddComponent<SpriteRenderer>();
                r.sprite = fire[0];
                r.sortingOrder = 12;
                var strip = flames.AddComponent<LoopingStrip>();
                strip.frames = fire;
                strip.fps = 14f;
                flames.SetActive(false);
                gate.fire = flames;
            }
            foreach (var (from, tiles) in Catwalks)
            {
                for (int i = 0; i < tiles; i++)
                {
                    bool leftEnd = direction > 0 ? i == 0 : i == tiles - 1, rightEnd = direction > 0 ? i == tiles - 1 : i == 0;
                    string file = $"catwalk_{(leftEnd ? "left" : rightEnd ? "right" : "mid")}.png";
                    var texture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/Environments/metal_chase/{file}");
                    ChaseObstacle tile = Piece(course, ChaseObstacleKind.Platform, "Catwalk", from + i + 0.5f, 2.5f, hall.Loose(file, 1, texture.width, texture.height, new Vector2(0.5f, 1f))[0], -10);
                    tile.halfWidth = 0.5f;
                }
                // One collider for the walk, so feet never catch on a seam. It falls when the goat reaches the middle.
                ChaseObstacle walk = Piece(course, ChaseObstacleKind.Platform, "Catwalk floor", from + tiles * 0.5f, 2.5f, null, 0);
                walk.halfWidth = 0f;
                walk.gameObject.layer = OneWayLayer;
                var box = walk.gameObject.AddComponent<BoxCollider2D>();
                box.size = new Vector2(tiles, 0.25f);
                box.offset = new Vector2(0f, -0.125f);
                box.usedByEffector = true;
                var effector = walk.gameObject.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true;
                effector.surfaceArc = 160f;
                effector.useSideFriction = false;
                walk.solid = box;
                for (float d = from + 2f; d < from + tiles - 0.5f; d += 2f) SpikeBed(course, d, spikes);
            }

            var stop = new GameObject("Backstop") { layer = GroundLayer };
            stop.transform.SetParent(root.transform, false);
            stop.transform.position = new Vector3(course.WorldX(-7.9f), 0f, 0f);
            course.backstop = stop.AddComponent<Rigidbody2D>();
            course.backstop.bodyType = RigidbodyType2D.Kinematic;
            var wall = stop.AddComponent<BoxCollider2D>();
            wall.size = new Vector2(1f, 24f);
            wall.offset = new Vector2(-direction * 0.5f, 8f);

            course.obstacles = root.GetComponentsInChildren<ChaseObstacle>(true).OrderBy(o => o.distance).ToList();
            return course;
        }

        private static Sprite One(EnvironmentBuilder hall, string file, int width, int height) => hall.Loose(file, 1, width, height, Foot)[0];

        private static ChaseObstacle Piece(ChaseCourse course, ChaseObstacleKind kind, string name, float distance, float y, Sprite sprite, int order)
        {
            var go = new GameObject($"{name} {distance:0}");
            go.transform.SetParent(course.transform, false);
            go.transform.position = new Vector3(course.WorldX(distance), y, 0f);
            var piece = go.AddComponent<ChaseObstacle>();
            piece.kind = kind;
            piece.distance = distance;
            if (sprite == null) return piece;
            piece.picture = go.AddComponent<SpriteRenderer>();
            piece.picture.sprite = sprite;
            piece.picture.sortingOrder = order;
            return piece;
        }

        private static void Solid(ChaseObstacle piece, float width, float height, Sprite rubble)
        {
            piece.gameObject.layer = GroundLayer;
            piece.halfWidth = width * 0.5f;
            piece.broken = rubble;
            var box = piece.gameObject.AddComponent<BoxCollider2D>();
            box.size = new Vector2(width, height);
            box.offset = new Vector2(0f, height * 0.5f);
            piece.solid = box;
        }

        private static void SpikeBed(ChaseCourse course, float distance, Sprite sprite)
        {
            ChaseObstacle bed = Piece(course, ChaseObstacleKind.Spikes, "Spikes", distance, 0f, sprite, 1);
            bed.halfWidth = 1f;
            bed.dangerOffset = new Vector2(0f, 0.25f);
            bed.dangerSize = new Vector2(1.6f, 0.4f);
            bed.damage = 8f;
        }
    }
}
