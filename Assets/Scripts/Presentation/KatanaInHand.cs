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
        private const float WakeSeconds = 0.2f, CoolSeconds = 0.2f, Margin = 40f, GrowSeconds = 0.05f, Floor = 138f, Teleport = 1.6f, Lift = 4f;
        private static readonly int Sword = Shader.PropertyToID("_Sword"), Body = Shader.PropertyToID("_Body"), Frame = Shader.PropertyToID("_Frame"), Hand = Shader.PropertyToID("_Hand"),
            Blade = Shader.PropertyToID("_Blade"), Hum = Shader.PropertyToID("_Hum"), Nature = Shader.PropertyToID("_Nature"), Near = Shader.PropertyToID("_Near"), Far = Shader.PropertyToID("_Far"),
            Line = Shader.PropertyToID("_Line"), Wire = Shader.PropertyToID("_Wire"), Tint = Shader.PropertyToID("_Tint"), Flat = Shader.PropertyToID("_Flat"), Cut = Shader.PropertyToID("_Cut"), Rhythm = Shader.PropertyToID("_Rhythm"),
            Swing = Shader.PropertyToID("_Swing"), Gleaming = Shader.PropertyToID("_Gleam"), KatanaLine = Shader.PropertyToID("_KatanaLine");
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
        private bool lastFlip, lastAhead, onStage;
        private float ahead, behind, grown, gleam;   // how far the blow reaches to both sides; 0 to 1 while he strikes; seconds left
        private const float FollowThrough = 0.05f;
        private MoveDefinition striking;
        private float since;   // seconds of the move that have passed, at its own pace
        private int blow;
        private BladeView view;

        /// <summary>Where the point of the blade is now, in the world. Looks only.</summary>
        public Vector2 Point { get; private set; }
        /// <summary>The blade is out and drawn.</summary>
        public bool Bare { get; private set; }

        /// <summary>The blade as long as it is drawn, in pixels.</summary>
        private float Tip(in KatanaPose pose)
        {
            if (view == null || grown <= 0f) return pose.Tip;
            float longer = pose.Tip * Mathf.Lerp(1f, view.Length, grown), least = pose.Tip, down = pose.Direction.y;
            // the longer blade does not go into the floor
            if (down > 0.05f) longer = Mathf.Min(longer, (Floor - pose.Hand.y) / down);
            // nor does it promise much more than the blow reaches
            float across = pose.Direction.x, to = Mathf.Sign(across), limit = to > 0f ? ahead : behind, lift = Lift * grown * -pose.Direction.y * (pose.Mirrored ? -1f : 1f);
            if (limit > 0f && !shouldered && Mathf.Abs(across) > 0.2f)
            {
                longer = Mathf.Min(longer, (limit + view.Beyond - (pose.Hand.x - origin.x - lift) * to) / Mathf.Abs(across));
                least -= Mathf.Max(0f, -lift * to) / Mathf.Abs(across);   // the plain blade does not lift, so its point lies no further out than before
            }
            return Mathf.Max(least, longer);
        }

        /// <summary>From the hand to the point in the frame. The longer blade lifts towards it, see Slim in the shader.</summary>
        private Vector2 ToPoint(in KatanaPose pose, float back = 0f)
        {
            float tip = Tip(pose);
            Vector2 along = pose.Direction, edge = new Vector2(-along.y, along.x) * (pose.Mirrored ? -1f : 1f);
            float lift = view != null ? Lift * grown * Mathf.Min(1f, tip / 45f) : 0f;
            return along * Mathf.Max(1f, tip - back) - edge * lift;
        }

        /// <param name="longer">0 to 1: how much of the length of a swing this picture asks for.</param>
        /// <param name="shoulder">The sword lies on his shoulder, behind head and hat.</param>
        private bool Find(Sprite sprite, out KatanaPose pose, out float longer, out bool shoulder)
        {
            longer = 0f;
            shoulder = false;
            if (!frames.TryFind(animator != null ? animator.set : wardrobe, sprite, out pose)) return false;
            shoulder = pose.Shouldered;
            pose = pose.Plain(out longer);
            return true;
        }

        /// <summary>The blade is out, but he only runs, jumps, dodges or stands with it.</summary>
        private bool Carried => player != null && player.CurrentMoveId == null && animator != null && animator.Current.EndsWith(PlayerController.DrawnClip, System.StringComparison.Ordinal)
            && !PlayerController.IsClipOrTwin(animator.Current, "victory");

        /// <summary>Is this picture part of a swing? Only then the blade leaves light behind, not while he carries, spins or taps it.</summary>
        private bool Swings(in KatanaPose pose, float longer)
        {
            if (pose.Sheathed || shouldered) return false;
            if (player == null || RemixPerformance.OnStage) return !Carried;
            // after the blow he only brings the blade back: no new light, or it would look like another cut
            if (player.CurrentMoveId != null) return striking == null || since <= striking.startup + striking.active + FollowThrough;
            return longer > 0f || animator != null && PlayerController.IsClipOrTwin(animator.Current, "victory");
        }

        /// <summary>A light runs along the blade to a small star at the point.</summary>
        public void Gleam() { if (BladeView.Now != null) gleam = BladeView.Now.GleamSeconds; }

        /// <summary>Is the sword out in this picture and nearly still until the next one?</summary>
        public bool Rests(Sprite[] pictures, int at)
        {
            SpriteAnimSet set = animator != null ? animator.set : wardrobe;
            if (frames == null || !frames.TryFind(set, pictures[at], out KatanaPose pose) || pose.Shouldered || pose.Blade < 0.8f) return false;
            return at + 1 < pictures.Length && frames.TryFind(set, pictures[at + 1], out KatanaPose next) && !next.Sheathed && Mathf.Abs(Mathf.DeltaAngle(pose.Angle, next.Angle)) < 30f;
        }

        // Mic Check: the sword flies on its cord. How far it is out in each picture of the two effects (Tools/VfxForge, Mic).
        private static readonly float[] Out = { 128f, 192f, 192f, 188f, 184f }, Back = { 184f, 150f, 104f, 66f, 48f };
        private const float CordEnd = 42f;   // so its point ends where that of the plain one does
        /// <summary>Where the slashes are played, to find a sword that is on its way.</summary>
        public SpriteFx Effects { get; set; }
        private bool flying, wasFlying, shouldered, wasSwinging;

        /// <summary>The sword at the end of the cord, in pixels of his frame. It lies over the plain one that the effect shows.</summary>
        private bool Flies(out KatanaPose pose)
        {
            pose = default;
            if (view == null || Effects == null || player.CurrentMoveId != MoveIds.MicCheckRemix || quad.vertexCount == 0) return false;
            bool back = Effects.Playing(Vfx.MicBack, out int at, out Vector3 place, out bool mirrored);
            if (!back && !Effects.Playing(Vfx.MicOut, out at, out place, out mirrored)) return false;
            if (mirrored != body.flipX) return false;
            Vector2 from = (place - transform.position) * PixelMath.PixelsPerUnit;
            float tilt = at == 0 ? 0f : (back ? -4f : 5f) * Mathf.Sin(at * 2.2f);
            pose = new KatanaPose(new Vector2(origin.x + (mirrored ? -from.x : from.x) + (back ? Back : Out)[at] - CordEnd, height - origin.y - from.y), tilt, 1f, false);
            return true;
        }

        /// <summary>Key of the katana that is drawn now.</summary>
        public string Art => look != null ? look.Art : null;
        public bool Shown => picture != null && picture.enabled;
        /// <summary>The renderer of the sword, for pictures of tests.</summary>
        public MeshRenderer Picture => picture;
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
            SwingHold.For(player, hand);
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

        private void OnEnable() { GameEvents.AttackActive += OnAttackActive; GameEvents.PlayerAttackStarted += OnAttackStarted; }

        private void OnAttackStarted(GameObject attacker, string moveId, ComboSlot slot)
        {
            if (player == null || attacker != player.gameObject) return;
            striking = player.library != null ? player.library.Find(moveId) : null;
            blow = 0;
            since = 0f;
            Reach();
        }

        /// <summary>How far this blow strikes, in pixels from his middle. A blade drawn back behind him may be as long as the longer side of the widest one.</summary>
        private void Reach()
        {
            ahead = behind = 0f;
            if (striking == null || striking.hits.Count == 0) return;
            HitWindow now = striking.hits[Mathf.Min(blow, striking.hits.Count - 1)];
            ahead = (now.offset.x + now.size.x / 2f) * PixelMath.PixelsPerUnit;
            foreach (HitWindow hit in striking.hits) behind = Mathf.Max(behind, (Mathf.Abs(hit.offset.x) + hit.size.x / 2f) * PixelMath.PixelsPerUnit);
        }

        private void OnDisable()
        {
            GameEvents.AttackActive -= OnAttackActive;
            GameEvents.PlayerAttackStarted -= OnAttackStarted;
            if (picture != null) picture.enabled = point.enabled = false;
            if (player != null) Shader.SetGlobalVector(KatanaLine, Vector4.zero);
            Bare = false;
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
            if (striking != null && attackId == striking.id && player.CurrentMoveId == attackId) { Reach(); blow++; }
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

            if (player != null) since += delta * player.AttackSpeed;

            Sprite sprite = body.sprite;
            KatanaPose pose = default;
            float longer = 0f;
            bool shown = body.enabled && Find(sprite, out pose, out longer, out shouldered);
            if (!shown) shouldered = false;
            view = player != null && !RemixPerformance.OnStage ? BladeView.Now : null;
            flying = false;
            if (body.enabled && (!shown || pose.Sheathed) && Flies(out KatanaPose away)) { pose = away; flying = shown = true; shouldered = false; }
            if (picture.enabled != shown) picture.enabled = shown;
            bool strikes = view != null && player.CurrentMoveId != null;
            float before = grown;
            grown = view == null ? 0f : Mathf.MoveTowards(grown, strikes ? 1f : 0f, delta / GrowSeconds);
            if (view != null && !strikes && longer > 0f)
            {
                ahead = behind = 0f;   // a cut in a flourish has no reach to keep to
                // onto the shoulder it grows as quickly as in a swing, so that no change of pictures makes it jump
                grown = shouldered ? Mathf.MoveTowards(before, longer, delta / GrowSeconds) : longer;
            }
            gleam = Mathf.Max(0f, gleam - delta);
            Bare = shown && !pose.Sheathed;
            Point = Bare ? (Vector2)World(pose.Hand + ToPoint(pose)) : Vector2.zero;
            if (player != null)
            {
                // only a blade at work leads the arcs; one that he merely carries leaves the end of a slash alone
                bool leads = Bare && view != null && !Carried && !shouldered;
                Vector2 grip = leads ? (Vector2)World(pose.Hand) : Vector2.zero;
                Shader.SetGlobalVector(KatanaLine, leads ? new Vector4(grip.x, grip.y, Point.x, Point.y) : Vector4.zero);
            }
            if (!shown) { point.enabled = false; lastSprite = null; trail.Clear(); motes.Tick(delta, default, default, 0f, false, body); return; }

            if (pose.Sheathed) awake = 0f;
            else awake = Mathf.Min(1f, awake + delta / WakeSeconds);

            Paint(sprite, pose);
            Sign(pose);
            Follow(sprite, pose, delta, Swings(pose, longer));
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
            bool shown = enabled && frames != null && body.enabled && Find(sprite, out pose, out _, out _);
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

        /// <summary>A flying sword takes the whole plate with it, in whole pixels.</summary>
        private Vector2 Shift(in KatanaPose pose) => flying ? new Vector2(Mathf.Round(pose.Hand.x - origin.x), Mathf.Round(pose.Hand.y - height / 2f)) : Vector2.zero;

        private void Place(MaterialPropertyBlock to, Sprite sprite, in KatanaPose pose)
        {
            Rect rect = sprite.rect;
            Vector2 along = pose.Direction, hand = pose.Hand - Shift(pose);
            to.SetTexture(Body, sprite.texture);
            to.SetVector(Frame, flying ? Vector4.zero : new Vector4(rect.x, rect.y, rect.width, rect.height));   // away from him there is nothing of him to look at
            to.SetVector(Hand, new Vector4(hand.x, hand.y, along.y, along.x));
            to.SetVector(Blade, new Vector4(pose.Blade, pose.Mirrored ? -1f : 1f, Tip(pose), -1f));
        }

        internal static float RhythmOf(string art) => art == "funky" ? 1f : art == "crow" ? 2f : art == "rap" ? 3f : art == "dub" ? 4f : 0f;

        /// <summary>
        /// For a moment the point of the blade and a few sparks lie in front of the arc, so that a hit also shows whose katana it is.
        /// The arc keeps its own colours: they tell which move it is.
        /// </summary>
        private void Sign(in KatanaPose pose)
        {
            bool show = sign > 0f && !pose.Sheathed && !shouldered && pose.Tip > SignLength + 8f, whole = grown > 0f;   // whole: all of the blade lies in front already
            if (point.enabled != (show && !whole)) point.enabled = show && !whole;
            if (!show) return;
            point.sortingLayerID = body.sortingLayerID;
            point.sortingOrder = Mathf.Max(whole ? view.Order : SignOrder, body.sortingOrder + 1);
            if (!whole)
            {
                block.SetFloat(Cut, pose.Tip - SignLength);
                point.SetPropertyBlock(block);
                block.SetFloat(Cut, 0f);
            }
            if (signed) return;
            signed = true;
            Vector3 end = World(pose.Hand + ToPoint(pose, 2f)), before = World(pose.Hand + ToPoint(pose, 12f));
            motes.Burst(end, ((Vector2)(end - before)).normalized, PresentationSettings.ReducedFlashing ? 2 : 5, body, point.sortingOrder);
        }

        private void Paint(Sprite sprite, in KatanaPose pose)
        {
            bool calm = PresentationSettings.ReducedFlashing;
            Rect rect = sprite.rect;
            if (quad.vertexCount == 0) Build(rect, sprite.pivot);
            plate.localScale = new Vector3(body.flipX ? -1f : 1f, 1f, 1f);
            // the same place in the order as his picture, a hair closer to the camera
            Vector2 shift = Shift(pose) / PixelMath.PixelsPerUnit;
            plate.localPosition = new Vector3(body.flipX ? -shift.x : shift.x, -shift.y, -0.001f);
            picture.sortingLayerID = body.sortingLayerID;
            bool strikes = grown > 0f && !pose.Sheathed;
            picture.sortingOrder = strikes && !shouldered ? Mathf.Max(view.Order, body.sortingOrder) : body.sortingOrder;
            block.SetVector(Swing, strikes ? new Vector4(view.Body * grown, shouldered ? 0f : view.Fist, grown, shouldered ? 2f : 1f) : Vector4.zero);
            float shine = strikes && gleam > 0f && !calm ? 1f - gleam / view.GleamSeconds : 0f;
            block.SetVector(Gleaming, shine <= 0f ? Vector4.zero : new Vector4(Mathf.Lerp(8f, Tip(pose), shine * 1.6f), shine > 0.85f ? 3f : shine > 0.55f ? 5f : shine > 0.4f ? 3f : 0f, 0f, 0f));

            float lights = pose.Sheathed || awake >= 1f ? KatanaTrail.Lights : Waking[Mathf.Min(Waking.Length - 1, (int)(awake * Waking.Length))];
            if (calm && !pose.Sheathed) lights = KatanaTrail.Lights;
            Place(block, sprite, pose);
            block.SetVector(Flat, Vector4.zero);
            block.SetVector(Blade, new Vector4(pose.Blade, pose.Mirrored ? -1f : 1f, Tip(pose), calm ? -1f : look.Flicker));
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
        private float ground = float.MinValue;
        private float height;

        private Vector3 World(Vector2 pixel)
        {
            float x = (pixel.x - origin.x) / PixelMath.PixelsPerUnit, y = (height - pixel.y - origin.y) / PixelMath.PixelsPerUnit;
            return transform.TransformPoint(new Vector3(body.flipX ? -x : x, y, 0f));
        }

        private void Follow(Sprite sprite, in KatanaPose pose, float delta, bool swings)
        {
            Vector3 place = transform.position;
            string clip = animator != null ? animator.Current : null;
            bool stage = RemixPerformance.OnStage;
            if (stage != onStage || lastSprite == null) trail.Clear();
            // the light that is there goes on fading, but nothing joins it to the next place
            if (swings != wasSwinging || flying != wasFlying || body.flipX != lastFlip || !ReferenceEquals(clip, lastClip) || (place - lastPlace).sqrMagnitude > Teleport * Teleport) trail.Break();

            Vector2 hand = World(pose.Hand), tip = World(pose.Hand + ToPoint(pose));
            Vector2 blade = tip - hand;
            if (delta > 0f && swings)
            {
                // Quick Draw: between two pictures the blade comes out of the sheath, or from behind him, down past his feet and up in front, as its slash does
                bool before = lastAhead;
                lastAhead = pose.Direction.x > 0f;
                if (lastAhead && !before && clip != null && PlayerController.IsClipOrTwin(clip, "quick_draw"))
                {
                    var down = (Vector2)World(pose.Hand + new Vector2(-0.34f, 0.94f)) - hand;
                    trail.Break();
                    trail.Move(hand, down.normalized, blade.magnitude, true);
                    trail.Older(0.08f);
                }
                float side = body.flipX ? -1f : 1f;
                // his feet are the floor; in a leap the floor he left still counts, until he falls below it
                float feet = player != null ? player.transform.position.y : World(new Vector2(0f, Floor)).y;
                if (player == null || player.IsGrounded) ground = feet;
                float low = feet < ground - 0.1f ? float.MinValue : ground;
                if (view != null && ahead > 0f && !flying)
                {
                    float front = (ahead + view.Beyond) / PixelMath.PixelsPerUnit, back = (behind + view.Beyond) / PixelMath.PixelsPerUnit;
                    trail.Move(hand, blade.normalized, blade.magnitude, sprite != lastSprite, place.x - (body.flipX ? front : back), place.x + (body.flipX ? back : front), low, side);
                }
                else trail.Move(hand, blade.normalized, blade.magnitude, sprite != lastSprite, floor: low, front: side);
            }
            else if (!swings) lastAhead = false;
            trail.Tick(swings ? delta : delta * 2f, body);   // once the swing is over it goes out quickly
            motes.Tick(delta, pose.Sheathed ? (Vector3)hand : World(pose.Hand + pose.Direction * 8f), pose.Sheathed ? (Vector3)hand : (Vector3)tip, PresentationSettings.ReducedFlashing ? heat * 0.4f : heat, true, body);

            lastSprite = sprite; lastPlace = place; lastFlip = body.flipX; lastClip = clip; wasSwinging = swings; onStage = stage; wasFlying = flying;
        }
    }
}
