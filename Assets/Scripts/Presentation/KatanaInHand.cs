using UnityEngine;
using UnityEngine.Rendering;

namespace FunkyMonkey
{
    /// <summary>
    /// Paints the katana Funky wears over the plain one in his pictures. Sits on his picture and follows it everywhere, so it also works while a
    /// Remix Attack moves only the picture. Looks only: reach and hits are the same for all katanas.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [DefaultExecutionOrder(70)]
    public sealed class KatanaInHand : MonoBehaviour
    {
        private const float WakeSeconds = 0.2f, CoolSeconds = 0.2f, Margin = 24f, Teleport = 1.6f;
        private static readonly int Sword = Shader.PropertyToID("_Sword"), Body = Shader.PropertyToID("_Body"), Frame = Shader.PropertyToID("_Frame"), Hand = Shader.PropertyToID("_Hand"),
            Blade = Shader.PropertyToID("_Blade"), Hum = Shader.PropertyToID("_Hum"), Nature = Shader.PropertyToID("_Nature"), Near = Shader.PropertyToID("_Near"), Far = Shader.PropertyToID("_Far"),
            Line = Shader.PropertyToID("_Line"), Wire = Shader.PropertyToID("_Wire"), Tint = Shader.PropertyToID("_Tint"), Flat = Shader.PropertyToID("_Flat"), Cut = Shader.PropertyToID("_Cut"), Rhythm = Shader.PropertyToID("_Rhythm");
        private const float SignSeconds = 0.1f, SignLength = 13f;
        /// <summary>In front of the arcs of his moves, behind hit sparks and far behind every warning.</summary>
        public const int SignOrder = FxOrder.Slash + 1;
        private static MaterialPropertyBlock fading;
        /// <summary>Lights that are awake while the sword comes out: a first spark, a stumble like something very old, then all of them at once.</summary>
        private static readonly int[] Waking = { 1, 2, 0, 1, 3, 5, 7, 9 };

        private PlayerController player;
        private SpriteAnimSet wardrobe;   // for a picture of Funky without a player, as in the ending
        private string lent;
        private SpriteRenderer body;
        private SpriteAnimator animator;
        private KatanaFrames frames;
        private KatanaLook look;
        private KatanaMotes motes;
        private KatanaTrail trail;
        private Mesh quad;
        private Material blade, trace;
        private MeshRenderer picture, point;
        private Transform plate;
        private MaterialPropertyBlock block, still;
        private string worn;
        private Sprite lastSprite;
        private Vector3 lastPlace;
        private string lastClip;
        private float heat, awake = 1f, time, sign;
        private bool signed;
        private bool lastFlip, lastSheathed = true, onStage;

        /// <summary>Key of the katana that is drawn now.</summary>
        public string Art => look != null ? look.Art : null;
        public bool Shown => picture != null && picture.enabled;
        public float Heat => heat;
        public KatanaTrail Trail => trail;
        public KatanaMotes Motes => motes;

        /// <summary>The one line that puts a katana into Funky's hand.</summary>
        public static KatanaInHand For(PlayerController player)
        {
            if (player == null || player.spriteRenderer == null) return null;
            GameObject picture = player.spriteRenderer.gameObject;
            KatanaInHand hand = picture.TryGetComponent(out KatanaInHand existing) ? existing : picture.AddComponent<KatanaInHand>();
            hand.player = player;
            return hand;
        }

        /// <summary>For a Funky who is only a picture, as on the stage of the ending.</summary>
        /// <param name="set">His pictures, all from the same outfit.</param>
        public static KatanaInHand For(SpriteRenderer funky, SpriteAnimSet set, string katanaId)
        {
            if (funky == null || set == null) return null;
            KatanaInHand hand = funky.TryGetComponent(out KatanaInHand existing) ? existing : funky.gameObject.AddComponent<KatanaInHand>();
            hand.wardrobe = set;
            hand.lent = katanaId;
            return hand;
        }

        /// <summary>The only place that asks which katana he has: his own, or one that the tutorial or a saved set lends him.</summary>
        private string Chosen => player != null ? player.KatanaId : lent;

        private void Awake()
        {
            body = GetComponent<SpriteRenderer>();
            animator = GetComponent<SpriteAnimator>();
            frames = KatanaFrames.Load();
            var bladeShader = Resources.Load<Shader>(KatanaFrames.Folder + "KatanaBlade");
            var trailShader = Resources.Load<Shader>(KatanaFrames.Folder + "KatanaTrail");
            if (frames == null || bladeShader == null || trailShader == null) { enabled = false; return; }

            blade = new Material(bladeShader) { name = "Katana Blade" };
            trace = new Material(trailShader) { name = "Katana Trail" };
            block = new MaterialPropertyBlock();
            still = new MaterialPropertyBlock();
            quad = new Mesh { name = "Katana" };
            plate = new GameObject("Katana").transform;
            plate.SetParent(transform, false);
            plate.gameObject.layer = gameObject.layer;
            plate.gameObject.AddComponent<MeshFilter>().sharedMesh = quad;
            picture = plate.gameObject.AddComponent<MeshRenderer>();
            picture.sharedMaterial = blade;
            picture.shadowCastingMode = ShadowCastingMode.Off;
            picture.receiveShadows = false;
            picture.enabled = false;
            var front = new GameObject("Katana Point") { layer = gameObject.layer };
            front.transform.SetParent(plate, false);
            front.AddComponent<MeshFilter>().sharedMesh = quad;
            point = front.AddComponent<MeshRenderer>();
            point.sharedMaterial = blade;
            point.shadowCastingMode = ShadowCastingMode.Off;
            point.receiveShadows = false;
            point.enabled = false;
            VfxLibrary library = VfxLibrary.Load();
            motes = new KatanaMotes(gameObject.scene, library != null ? library.effectMaterial : null);
            trail = new KatanaTrail(gameObject.scene, trace);
        }

        private void OnEnable() => GameEvents.AttackActive += OnAttackActive;

        private void OnDisable()
        {
            GameEvents.AttackActive -= OnAttackActive;
            if (picture != null) picture.enabled = point.enabled = false;
            motes?.Clear();
            trail?.Clear();
        }

        private void OnDestroy()
        {
            motes?.Destroy();
            trail?.Destroy();
            if (quad != null) Destroy(quad);
            if (blade != null) Destroy(blade);
            if (trace != null) Destroy(trace);
        }

        private void OnAttackActive(GameObject attacker, string attackId, Vector2 center, float facing)
        {
            if (player == null || attacker != player.gameObject) return;
            heat = 1f;
            sign = SignSeconds;
            signed = false;
        }

        private void LateUpdate()
        {
            if (look == null || !ReferenceEquals(worn, Chosen)) Wear();

            float delta = RemixPerformance.OnStage ? PixelMath.ShowDelta : Time.deltaTime;   // stands still with him during hitstop
            time += RemixPerformance.OnStage ? delta : PixelMath.UnscaledDelta;
            if (time > 3600f) time -= 3600f;
            heat = Mathf.MoveTowards(heat, 0f, delta / CoolSeconds);
            sign = Mathf.Max(0f, sign - PixelMath.ShowDelta);   // also during hitstop, so it never stays

            Sprite sprite = body.sprite;
            KatanaPose pose = default;
            bool shown = body.enabled && frames.TryFind(animator != null ? animator.set : wardrobe, sprite, out pose);
            if (picture.enabled != shown) picture.enabled = shown;
            if (!shown) { point.enabled = false; lastSprite = null; trail.Clear(); motes.Tick(delta, default, default, 0f, false, body); return; }

            if (pose.Sheathed) awake = 0f;
            else awake = Mathf.Min(1f, awake + delta / WakeSeconds);

            Paint(sprite, pose);
            Sign(pose);
            Follow(sprite, pose, delta);
        }

        private void Wear()
        {
            worn = Chosen;
            Katana katana = Katanas.Find(worn);
            KatanaLook next = frames.Look(katana != null ? katana.Art : KatanaFrames.DefaultArt);
            if (next == look) return;
            look = next;
            awake = 0f;   // the new one wakes up in his hand
            motes.Wear(look);
            trail.Wear(look);
            block.SetTexture(Sword, look.Sword);
            block.SetVector(Near, look.Near.linear);
            block.SetVector(Far, look.Far.linear);
            block.SetVector(Line, look.Line.linear);
            block.SetVector(Wire, look.Wire.linear);
            lastSprite = null;
        }

        /// <summary>
        /// Gives another renderer the shape of the sword as it is now, in one flat color, for an after-image of Funky. It stays like that, whatever he does next.
        /// The renderer has to lie on the after-image without a shift, in its size and turned like it; the side he looks to is set here. False: no sword to show, the renderer is off.
        /// </summary>
        public bool Stamp(MeshRenderer copy, MeshFilter mesh, Color flat)
        {
            if (copy == null || mesh == null) return false;
            KatanaPose pose = default;
            Sprite sprite = body != null ? body.sprite : null;
            bool shown = enabled && frames != null && body.enabled && frames.TryFind(animator != null ? animator.set : wardrobe, sprite, out pose);
            copy.enabled = shown;
            if (!shown) return false;
            if (look == null || !ReferenceEquals(worn, Chosen)) Wear();
            if (quad.vertexCount == 0) Build(sprite.rect, sprite.pivot);
            mesh.sharedMesh = quad;
            copy.sharedMaterial = blade;
            copy.transform.localScale = new Vector3(body.flipX ? -1f : 1f, 1f, 1f);
            still.SetTexture(Sword, look.Sword);
            Place(still, sprite, pose);
            still.SetVector(Flat, Linear(flat));
            copy.SetPropertyBlock(still);
            return true;
        }

        /// <summary>Changes only the color of a shape from Stamp. Clear switches it off.</summary>
        public static void Fade(MeshRenderer copy, Color flat)
        {
            if (copy == null) return;
            if (flat.a <= 0f) { copy.enabled = false; return; }
            fading ??= new MaterialPropertyBlock();
            copy.GetPropertyBlock(fading);
            fading.SetVector(Flat, Linear(flat));
            copy.SetPropertyBlock(fading);
        }

        private static Vector4 Linear(Color color) { Color c = color.linear; return new Vector4(c.r, c.g, c.b, color.a); }

        private static void Place(MaterialPropertyBlock to, Sprite sprite, in KatanaPose pose)
        {
            Rect rect = sprite.rect;
            Vector2 along = pose.Direction;
            to.SetTexture(Body, sprite.texture);
            to.SetVector(Frame, new Vector4(rect.x, rect.y, rect.width, rect.height));
            to.SetVector(Hand, new Vector4(pose.Hand.x, pose.Hand.y, along.y, along.x));
            to.SetVector(Blade, new Vector4(pose.Blade, pose.Mirrored ? -1f : 1f, pose.Tip, -1f));
        }

        internal static float RhythmOf(string art) => art == "funky" ? 1f : art == "crow" ? 2f : art == "rap" ? 3f : art == "dub" ? 4f : 0f;

        /// <summary>
        /// For a moment the point of the blade and a few sparks lie in front of the arc, so that a hit also shows whose katana it is.
        /// The arc keeps its own colours: they tell which move it is.
        /// </summary>
        private void Sign(in KatanaPose pose)
        {
            bool show = sign > 0f && !pose.Sheathed && pose.Tip > SignLength + 8f;
            if (point.enabled != show) point.enabled = show;
            if (!show) return;
            point.sortingLayerID = body.sortingLayerID;
            point.sortingOrder = Mathf.Max(SignOrder, body.sortingOrder + 1);
            block.SetFloat(Cut, pose.Tip - SignLength);
            point.SetPropertyBlock(block);
            block.SetFloat(Cut, 0f);
            if (signed) return;
            signed = true;
            Vector3 end = World(pose.Hand + pose.Direction * (pose.Tip - 2f)), before = World(pose.Hand + pose.Direction * (pose.Tip - 12f));
            motes.Burst(end, ((Vector2)(end - before)).normalized, PresentationSettings.ReducedFlashing ? 2 : 5, body, point.sortingOrder);
        }

        private void Paint(Sprite sprite, in KatanaPose pose)
        {
            bool calm = PresentationSettings.ReducedFlashing;
            Rect rect = sprite.rect;
            if (quad.vertexCount == 0) Build(rect, sprite.pivot);
            plate.localScale = new Vector3(body.flipX ? -1f : 1f, 1f, 1f);
            // the same place in the order as his picture, a hair closer to the camera
            plate.localPosition = new Vector3(0f, 0f, -0.001f);
            picture.sortingLayerID = body.sortingLayerID;
            picture.sortingOrder = body.sortingOrder;

            float lights = pose.Sheathed || awake >= 1f ? KatanaTrail.Lights : Waking[Mathf.Min(Waking.Length - 1, (int)(awake * Waking.Length))];
            if (calm && !pose.Sheathed) lights = KatanaTrail.Lights;
            Place(block, sprite, pose);
            block.SetVector(Flat, Vector4.zero);
            block.SetVector(Blade, new Vector4(pose.Blade, pose.Mirrored ? -1f : 1f, pose.Tip, calm ? -1f : look.Flicker));
            block.SetVector(Hum, new Vector4(calm ? heat * 0.3f : heat, calm ? time * 0.5f : time, lights, calm ? 0f : 0.45f));
            block.SetVector(Nature, new Vector4(calm ? 0f : look.Wild, look.Speed, 1.15f));
            block.SetVector(Tint, Linear(body.color));
            block.SetFloat(Rhythm, calm ? 0f : RhythmOf(look.Art));
            picture.SetPropertyBlock(block);
        }

        private void Build(Rect rect, Vector2 pivot)
        {
            float left = -Margin, right = rect.width + Margin, top = -Margin, bottom = rect.height + Margin, unit = 1f / PixelMath.PixelsPerUnit;
            Vector3 Corner(float x, float y) => new Vector3((x - pivot.x) * unit, (rect.height - y - pivot.y) * unit);
            quad.vertices = new[] { Corner(left, bottom), Corner(left, top), Corner(right, top), Corner(right, bottom) };
            quad.uv = new[] { new Vector2(left, bottom), new Vector2(left, top), new Vector2(right, top), new Vector2(right, bottom) };
            quad.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            quad.RecalculateBounds();
            origin = pivot;
            height = rect.height;
        }

        private Vector2 origin;
        private float height;

        private Vector3 World(Vector2 pixel)
        {
            float x = (pixel.x - origin.x) / PixelMath.PixelsPerUnit, y = (height - pixel.y - origin.y) / PixelMath.PixelsPerUnit;
            return transform.TransformPoint(new Vector3(body.flipX ? -x : x, y, 0f));
        }

        private void Follow(Sprite sprite, in KatanaPose pose, float delta)
        {
            Vector3 place = transform.position;
            string clip = animator != null ? animator.Current : null;
            bool stage = RemixPerformance.OnStage;
            if (stage != onStage || body.flipX != lastFlip || lastSprite == null || !ReferenceEquals(clip, lastClip) || pose.Sheathed != lastSheathed || (place - lastPlace).sqrMagnitude > Teleport * Teleport) trail.Clear();

            Vector2 hand = World(pose.Hand), tip = World(pose.Hand + pose.Direction * Mathf.Max(1f, pose.Tip));
            Vector2 blade = tip - hand;
            if (delta > 0f) trail.Move(hand, blade.normalized, pose.Sheathed ? 0f : blade.magnitude, sprite != lastSprite);
            trail.Tick(delta, body);
            motes.Tick(delta, pose.Sheathed ? (Vector3)hand : World(pose.Hand + pose.Direction * 8f), pose.Sheathed ? (Vector3)hand : (Vector3)tip, PresentationSettings.ReducedFlashing ? heat * 0.4f : heat, true, body);

            lastSprite = sprite; lastPlace = place; lastFlip = body.flipX; lastClip = clip; lastSheathed = pose.Sheathed; onStage = stage;
        }
    }
}
