#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.Video;
using UnityEngine.Experimental.Video;

namespace FunkyMonkey.Tests.Trailer
{
    /// <summary>Proves the way from the game to the MP4 on three seconds: steady time, sound, and picture and sound together.</summary>
    [Explicit, Category("Trailer")]
    public class FilmProof
    {
        private string save;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "film_proof.json");
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = 0f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator ThreeSecondsFromTheGameToAFile()
        {
            SceneFlow.Load("Metal", true);
            EncounterDirector duel = null;
            for (float t = 0f; t < 15f && (duel == null || duel.State != EncounterState.Fighting); t += Time.deltaTime) { duel = Object.FindFirstObjectByType<EncounterDirector>(); yield return null; }
            var player = Object.FindFirstObjectByType<PlayerController>();
            var input = new ScriptedPlayerInput();
            player.Input = input;
            FilmRecorder film = FilmRecorder.Begin("proof");
            float started = Time.realtimeSinceStartup, game = Time.time, unscaled = Time.unscaledTime;
            float least = 1f, most = 0f;
            for (int i = 0; i < 180; i++)
            {
                float gap = duel.boss.transform.position.x - player.transform.position.x;
                input.Move = Mathf.Abs(gap) > 1.7f ? new Vector2(Mathf.Sign(gap), 0f) : Vector2.zero;
                if (Mathf.Abs(gap) < 2.4f && i % 8 == 0) input.PressAttack();
                yield return null;
                if (i > 1) { least = Mathf.Min(least, Time.unscaledDeltaTime); most = Mathf.Max(most, Time.unscaledDeltaTime); }
            }
            Debug.Log($"FILM {film.Frame} frames, real {Time.realtimeSinceStartup - started:0.00} s, game {Time.time - game:0.000}, unscaled {Time.unscaledTime - unscaled:0.000}, unscaled step {least:0.0000}..{most:0.0000}, sound {AudioSettings.outputSampleRate} Hz {AudioSettings.speakerMode}, pixel camera {Camera.main.GetComponent("PixelPerfectCamera") != null}");
            film.End();
            yield return null;

            // A click on the frames that turn white: 60 and 120.
            Mark(FilmRecorder.Folder + "proof", FilmRecorder.Folder + "marked");
            float from = Time.realtimeSinceStartup;
            int frames = FilmEncoder.Encode(FilmRecorder.Folder + "marked.film", FilmRecorder.Folder + "marked.wav", "Logs/trailer/proof.mp4");
            Debug.Log($"FILM encoded {frames} frames in {Time.realtimeSinceStartup - from:0.0} s, {new FileInfo("Logs/trailer/proof.mp4").Length / 1048576f:0.0} MB");
            yield return Check(Path.GetFullPath("Logs/trailer/proof.mp4"));
        }

        private static void Mark(string source, string copy)
        {
            using (var r = new BinaryReader(File.OpenRead(source + ".film")))
            using (var w = new BinaryWriter(File.Create(copy + ".film")))
            {
                int width = r.ReadInt32(), height = r.ReadInt32();
                w.Write(width); w.Write(height);
                var white = new MemoryStream();
                using (var d = new System.IO.Compression.DeflateStream(white, System.IO.Compression.CompressionLevel.Fastest, true)) d.Write(Enumerable.Repeat((byte)255, width * height * 3).ToArray(), 0, width * height * 3);
                for (int i = 0; r.BaseStream.Position < r.BaseStream.Length; i++)
                {
                    byte[] frame = r.ReadBytes(r.ReadInt32());
                    if (i == 60 || i == 120) frame = white.ToArray();
                    w.Write(frame.Length); w.Write(frame);
                }
            }
            byte[] wav = File.ReadAllBytes(source + ".wav");
            int rate = System.BitConverter.ToInt32(wav, 24);
            for (int i = 44; i + 1 < wav.Length; i += 2) { short v = (short)(System.BitConverter.ToInt16(wav, i) / 4); wav[i] = (byte)v; wav[i + 1] = (byte)(v >> 8); }
            foreach (int s in new[] { 1, 2 })
                for (int k = 0; k < 96; k++) { int at = 44 + (s * rate + k) * 4; if (at + 3 < wav.Length) { wav[at] = wav[at + 2] = 0; wav[at + 1] = wav[at + 3] = 0x78; } }
            File.WriteAllBytes(copy + ".wav", wav);
        }

        /// <summary>Reads the finished file back: which frames are white, and at which sample the clicks are.</summary>
        private static IEnumerator Check(string file)
        {
            var player = new GameObject("Check").AddComponent<VideoPlayer>();
            player.playOnAwake = false;
            player.url = file;
            player.renderMode = VideoRenderMode.APIOnly;
            player.skipOnDrop = false;
            player.sendFrameReadyEvents = true;
            player.audioOutputMode = VideoAudioOutputMode.APIOnly;
            var white = new List<long>();
            var heard = new List<float>();
            string failed = null;
            var small = new RenderTexture(16, 9, 0);
            var pixel = new Texture2D(16, 9, TextureFormat.RGB24, false);
            player.errorReceived += (p, e) => failed = e;
            player.frameReady += (p, f) =>
            {
                Graphics.Blit(p.texture, small);
                RenderTexture.active = small;
                pixel.ReadPixels(new Rect(0, 0, 16, 9), 0, 0);
                RenderTexture.active = null;
                if (pixel.GetPixels().Average(c => c.grayscale) > 0.95f) white.Add(f);
            };
            player.Prepare();
            for (float end = Time.realtimeSinceStartup + 20f; !player.isPrepared && failed == null && Time.realtimeSinceStartup < end;) yield return null;
            Debug.Log($"FILM decoded: {player.width}x{player.height} {player.frameRate} fps {player.frameCount} frames {player.length:0.000} s, {player.audioTrackCount} sound tracks {player.GetAudioSampleRate(0)} Hz, error {failed}");
            var provider = player.GetAudioSampleProvider(0);
            provider.sampleFramesAvailable += (p, count) =>
            {
                var b = new NativeArray<float>((int)count * p.channelCount, Allocator.Temp);
                uint got = p.ConsumeSampleFrames(b);
                lock (heard) for (int i = 0; i < got; i++) heard.Add(b[i * p.channelCount]);
                b.Dispose();
            };
            provider.enableSampleFramesAvailableEvents = true;
            provider.freeSampleFrameCountLowThreshold = provider.maxSampleFrameCount - 1024;
            player.Play();
            for (float end = Time.realtimeSinceStartup + 12f; Time.realtimeSinceStartup < end && player.frame < (long)player.frameCount - 2;) yield return null;
            yield return new WaitForSecondsRealtime(0.5f);
            var clicks = new List<int>();
            lock (heard) for (int i = 0; i < heard.Count; i++) if (heard[i] > 0.6f && (clicks.Count == 0 || i - clicks[clicks.Count - 1] > 4000)) clicks.Add(i);
            Debug.Log($"FILM white frames {string.Join(" ", white)}; clicks at samples {string.Join(" ", clicks)} of {heard.Count}");
            Object.Destroy(player.gameObject);
        }
    }
}
#endif
