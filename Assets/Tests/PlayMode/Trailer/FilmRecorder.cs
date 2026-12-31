using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace FunkyMonkey.Tests.Trailer
{
    /// <summary>
    /// Films the running game for the trailer: every rendered frame at 1920x1080 (three screen pixels for one of the game), exactly
    /// 1/60 s apart with the sounds of the game but not its music. Only used by tests.
    /// Real time is held to the same pace, because hitstop, menus and the Remix scenes run on unscaled time.
    /// A take is Logs/trailer/takes/name.film (deflated RGB frames, bottom row first), name.wav and name.txt (what happened on which frame).
    /// </summary>
    [DefaultExecutionOrder(32000)]
    public class FilmRecorder : MonoBehaviour
    {
        public const int Width = 1920, Height = 1080, Rate = 60;
        public const string Folder = "Logs/trailer/takes/";

        /// <summary>Show the HUD and the other overlays of the game.</summary>
        public bool overlays = true;
        /// <summary>Show health, combo and boss bar. Off, the pictures of a Remix Attack and its numbers stay.</summary>
        public bool bars = true;
        /// <summary>Screen pixels per game pixel: 3 is what a player sees at 1080p. 0 leaves the camera alone.</summary>
        public int zoom;
        /// <summary>Where a closer picture looks. Follows the camera of the game when empty.</summary>
        public Func<Vector2> aim;
        public int Frame { get; private set; }

        private readonly Queue<Task<byte[]>> packing = new Queue<Task<byte[]>>();
        private readonly Dictionary<Canvas, int> borrowed = new Dictionary<Canvas, int>();
        private readonly List<float> sound = new List<float>();
        private RenderTexture target;
        private readonly Queue<AsyncGPUReadbackRequest> reading = new Queue<AsyncGPUReadbackRequest>();
        private readonly System.Collections.Concurrent.ConcurrentBag<byte[]> spare = new System.Collections.Concurrent.ConcurrentBag<byte[]>();
        private readonly System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch();
        private double due;
        /// <summary>Frames that took the computer longer than they last. On those unscaled time ran a little ahead.</summary>
        public int Late { get; private set; }
        private BinaryWriter film;
        private StreamWriter notes;
        private string path;
        private bool hearing;
        private readonly List<Action> release = new List<Action>();

        public static FilmRecorder Begin(string name, bool overlays = true, int zoom = 0, Func<Vector2> aim = null)
        {
            var recorder = new GameObject("Film " + name).AddComponent<FilmRecorder>();
            DontDestroyOnLoad(recorder.gameObject);
            recorder.overlays = overlays;
            recorder.zoom = zoom;
            recorder.aim = aim;
            recorder.Open(name);
            return recorder;
        }

        private void Open(string name)
        {
            Directory.CreateDirectory(Folder);
            path = Folder + name;
            target = new RenderTexture(Width, Height, 24) { filterMode = FilterMode.Point };
            film = new BinaryWriter(File.Create(path + ".film"));
            film.Write(Width);
            film.Write(Height);
            notes = new StreamWriter(path + ".txt");
            Time.captureDeltaTime = 1f / Rate;
            hearing = AudioRenderer.Start();
            Listen();
        }

        public void Note(string what) => notes?.WriteLine(Frame + " " + what);

        private void Listen()
        {
            void OnStarted(GameObject who, string id, ComboSlot slot) => Note("start " + id + " " + slot);
            void OnActive(GameObject who, string id, Vector2 at, float facing) => Note("swing " + (who != null && who.CompareTag("Player") ? "funky " : "boss ") + id);
            void OnHit(DamageInfo hit, HitOutcome outcome, GameObject who) => Note("hit " + hit.Team + " " + hit.AttackId + " " + outcome);
            void OnTell(GameObject who, string id, float seconds) => Note("tell " + id + " " + seconds.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
            void OnAct(string boss, int act) => Note("act " + act);
            void OnTech(GameObject who, string id) => Note("tech " + id);
            void OnThrow(GameObject who, string id, Vector2 at, float facing) => Note("throw " + id);
            void OnRemix(GameObject who, string id, float seconds, bool scene) => Note("remix " + id);
            void OnImpact(GameObject who, string id) => Note("impact " + id);
            void OnEnd(GameObject who, string id) => Note("remixend " + id);
            void OnShow(GameObject who, RemixShow show, ShowStage stage, float seconds) => Note("show " + show.Id);
            void OnShowSound(GameObject who, string id, string cue) => Note("cue " + cue);
            void OnStruck(GameObject who, string id) => Note("struck " + id);
            GameEvents.RemixShowStarted += OnShow; release.Add(() => GameEvents.RemixShowStarted -= OnShow);
            GameEvents.RemixShowSound += OnShowSound; release.Add(() => GameEvents.RemixShowSound -= OnShowSound);
            GameEvents.RemixShowStruck += OnStruck; release.Add(() => GameEvents.RemixShowStruck -= OnStruck);
            GameEvents.PlayerAttackStarted += OnStarted; release.Add(() => GameEvents.PlayerAttackStarted -= OnStarted);
            GameEvents.AttackActive += OnActive; release.Add(() => GameEvents.AttackActive -= OnActive);
            GameEvents.HitResolved += OnHit; release.Add(() => GameEvents.HitResolved -= OnHit);
            GameEvents.BossTelegraph += OnTell; release.Add(() => GameEvents.BossTelegraph -= OnTell);
            GameEvents.BossPhaseChanged += OnAct; release.Add(() => GameEvents.BossPhaseChanged -= OnAct);
            GameEvents.MoveTechUsed += OnTech; release.Add(() => GameEvents.MoveTechUsed -= OnTech);
            GameEvents.OffHandThrown += OnThrow; release.Add(() => GameEvents.OffHandThrown -= OnThrow);
            GameEvents.RemixAttackStarted += OnRemix; release.Add(() => GameEvents.RemixAttackStarted -= OnRemix);
            GameEvents.RemixAttackImpact += OnImpact; release.Add(() => GameEvents.RemixAttackImpact -= OnImpact);
            GameEvents.RemixAttackEnded += OnEnd; release.Add(() => GameEvents.RemixAttackEnded -= OnEnd);
        }

        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (film == null || cam == null) return;
            MuteMusic();
            BorrowOverlays(cam);

            Vector3 place = cam.transform.position;
            float size = cam.orthographicSize;
            var pixels = cam.GetComponent("PixelPerfectCamera") as Behaviour;   // by name: the tests do not reference the render pipeline
            bool sharp = pixels != null && pixels.enabled;
            if (zoom > 0)
            {
                if (sharp) pixels.enabled = false;
                cam.orthographicSize = Height / (float)zoom / 2f / PixelMath.PixelsPerUnit;
                if (aim != null) cam.transform.position = PixelMath.Snap(new Vector3(aim().x, aim().y, place.z));
            }
            RenderTexture before = cam.targetTexture;
            cam.targetTexture = target;
            cam.aspect = Width / (float)Height;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            reading.Enqueue(AsyncGPUReadback.Request(target, 0, TextureFormat.RGBA32));
            cam.targetTexture = before;
            if (zoom > 0)
            {
                cam.orthographicSize = size;
                cam.transform.position = place;
                if (sharp) pixels.enabled = true;
            }

            Collect(false);
            Hear();
            Frame++;
            KeepPace();
        }

        /// <summary>Takes finished pictures off the graphics card, in order, and packs them on other threads.</summary>
        private void Collect(bool all)
        {
            while (reading.Count > 0)
            {
                AsyncGPUReadbackRequest r = reading.Peek();
                if (!r.done) { if (!all && reading.Count < 6) break; r.WaitForCompletion(); }
                reading.Dequeue();
                if (r.hasError) throw new InvalidOperationException("A picture could not be read back");
                if (!spare.TryTake(out byte[] raw)) raw = new byte[Width * Height * 4];
                r.GetData<byte>().CopyTo(raw);
                packing.Enqueue(Task.Run(() => { byte[] packed = Pack(raw); spare.Add(raw); return packed; }));
            }
            while (packing.Count > 0 && (all || packing.Count > 40 || packing.Peek().IsCompleted)) Store(packing.Dequeue().Result);
        }

        private void KeepPace()
        {
            if (!clock.IsRunning) { clock.Start(); return; }
            due += 1.0 / Rate;
            double now = clock.Elapsed.TotalSeconds;
            if (now > due) { Late++; if (now > due + 0.05) due = now; return; }
            while ((now = clock.Elapsed.TotalSeconds) < due) if (due - now > 0.003) Thread.Sleep(1);
        }

        [ThreadStatic] private static byte[] strip;
        private static byte[] Pack(byte[] raw)
        {
            byte[] rgb = strip ??= new byte[Width * Height * 3];
            // The first row is the bottom one, as the encoder wants it.
            for (int i = 0, o = 0; o < rgb.Length; i += 4) { rgb[o++] = raw[i]; rgb[o++] = raw[i + 1]; rgb[o++] = raw[i + 2]; }
            using (var memory = new MemoryStream(1 << 19))
            {
                using (var deflate = new DeflateStream(memory, System.IO.Compression.CompressionLevel.Fastest, true)) deflate.Write(rgb, 0, rgb.Length);
                return memory.ToArray();
            }
        }

        private void Store(byte[] packed) { film.Write(packed.Length); film.Write(packed); }

        /// <summary>The song of the trailer leads, so the music of the game stays out. Its settings are not touched.</summary>
        private static void MuteMusic()
        {
            if (AudioDirector.Instance == null) return;
            foreach (AudioSource s in AudioDirector.Instance.GetComponentsInChildren<AudioSource>()) if (s.name.StartsWith("Music") || s.name == "Ambience") s.mute = true;
        }

        /// <summary>Overlays are not part of a camera's picture. They become one for the time of the take.</summary>
        private void BorrowOverlays(Camera cam)
        {
            foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!c.isRootCanvas) continue;
                if (c.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    borrowed[c] = c.sortingOrder;
                    c.renderMode = RenderMode.ScreenSpaceCamera;
                    c.planeDistance = 1f;
                    c.sortingOrder += 2000;
                }
                if (!borrowed.ContainsKey(c)) continue;
                c.worldCamera = cam;
                if (c.TryGetComponent(out CanvasScaler s)) s.scaleFactor = Width / 640f;
                if ((!overlays || !bars && c.GetComponentInParent<FunkyMonkey.UI.BattleHud>(true) != null) && c.enabled) { c.enabled = false; hidden.Add(c); }
            }
        }
        private readonly List<Canvas> hidden = new List<Canvas>();

        private void Hear()
        {
            if (!hearing) return;
            int channels = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
            var buffer = new NativeArray<float>(AudioRenderer.GetSampleCountForCaptureFrame() * channels, Allocator.Temp);
            if (AudioRenderer.Render(buffer)) foreach (float f in buffer) { sound.Add(f); if (channels == 1) sound.Add(f); }
            buffer.Dispose();
        }

        /// <summary>Closes the files and gives everything back.</summary>
        public void End()
        {
            if (film == null) return;
            Collect(true);
            film.Dispose();
            film = null;
            foreach (Action a in release) a();
            notes.WriteLine(Frame + " end");
            Debug.Log($"FILM {path}: {Frame} frames, {Late} late");
            notes.Dispose();
            notes = null;
            if (hearing) AudioRenderer.Stop();
            Time.captureDeltaTime = 0f;
            WriteWav(path + ".wav", sound, AudioSettings.outputSampleRate);
            foreach (var pair in borrowed) if (pair.Key != null) { pair.Key.renderMode = RenderMode.ScreenSpaceOverlay; pair.Key.sortingOrder = pair.Value; }
            foreach (Canvas c in hidden) if (c != null) c.enabled = true;
            Destroy(target);
            Destroy(gameObject);
        }

        private void OnDestroy() => End();

        public static void WriteWav(string file, IReadOnlyList<float> samples, int rate)
        {
            using (var w = new BinaryWriter(File.Create(file)))
            {
                int bytes = samples.Count * 2;
                w.Write(new[] { 'R', 'I', 'F', 'F' }); w.Write(36 + bytes); w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                w.Write(16); w.Write((short)1); w.Write((short)2); w.Write(rate); w.Write(rate * 4); w.Write((short)4); w.Write((short)16);
                w.Write(new[] { 'd', 'a', 't', 'a' }); w.Write(bytes);
                foreach (float f in samples) w.Write((short)Mathf.Clamp(Mathf.RoundToInt(f * 32767f), -32768, 32767));
            }
        }
    }
}
