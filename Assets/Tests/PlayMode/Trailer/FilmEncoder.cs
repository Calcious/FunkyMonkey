#if UNITY_EDITOR
using System;
using System.IO;
using System.IO.Compression;
using Unity.Collections;
using UnityEditor.Media;
using UnityEngine;

namespace FunkyMonkey.Tests.Trailer
{
    /// <summary>Turns a .film and a .wav of the same length into an H.264 MP4 with sound.</summary>
    public static class FilmEncoder
    {
        /// <summary>For -executeMethod: encodes Logs/trailer/NAME.film and .wav, with -film NAME on the command line.</summary>
        public static void FromCommandLine()
        {
            string[] all = Environment.GetCommandLineArgs();
            string name = "Logs/trailer/" + all[Array.IndexOf(all, "-film") + 1];
            int frames = Encode(name + ".film", name + ".wav", name + ".mp4");
            Debug.Log($"FILM encoded {name}.mp4: {frames} frames, {new FileInfo(name + ".mp4").Length / 1048576f:0.0} MB");
        }

        public static int Encode(string film, string wav, string mp4, uint bitRate = 28000000)
        {
            byte[] audio = File.ReadAllBytes(wav);
            int rate = BitConverter.ToInt32(audio, 24), at = 44, frames = 0;   // written by us: 16 bit stereo, header of 44 bytes
            var video = new VideoTrackEncoderAttributes(new H264EncoderAttributes { /* no B-frames: they show every picture one frame late */ gopSize = 30, numConsecutiveBFrames = 0, profile = UnityEditor.VideoEncodingProfile.H264High })
            {
                frameRate = new MediaRational(FilmRecorder.Rate), width = FilmRecorder.Width, height = FilmRecorder.Height, targetBitRate = bitRate
            };
            var sound = new AudioTrackAttributes { sampleRate = new MediaRational(rate), channelCount = 2, language = "en" };
            if (File.Exists(mp4)) File.Delete(mp4);
            using (var reader = new BinaryReader(File.OpenRead(film)))
            using (var encoder = new MediaEncoder(mp4, video, sound))
            {
                int w = reader.ReadInt32(), h = reader.ReadInt32();
                var rgb = new byte[w * h * 3];
                var picture = new Texture2D(w, h, TextureFormat.RGBA32, false);
                var rgba = new byte[w * h * 4];
                for (; reader.BaseStream.Position < reader.BaseStream.Length; frames++)
                {
                    byte[] packed = reader.ReadBytes(reader.ReadInt32());
                    using (var inflate = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress))
                        for (int n = 0, got; n < rgb.Length && (got = inflate.Read(rgb, n, rgb.Length - n)) > 0;) n += got;
                    for (int i = 0, j = 0; i < rgb.Length; i += 3, j += 4) { rgba[j] = rgb[i]; rgba[j + 1] = rgb[i + 1]; rgba[j + 2] = rgb[i + 2]; rgba[j + 3] = 255; }
                    picture.LoadRawTextureData(rgba);
                    if (!encoder.AddFrame(picture)) throw new InvalidOperationException("The encoder refused frame " + frames);
                    // As much sound as the picture lasts, so both tracks end together.
                    long until = 44 + (long)(frames + 1) * rate / FilmRecorder.Rate * 4;
                    var samples = new NativeArray<float>((int)((until - at) / 2), Allocator.Temp);
                    for (int i = 0; i < samples.Length; i++, at += 2) samples[i] = at + 1 < audio.Length ? BitConverter.ToInt16(audio, at) / 32768f : 0f;
                    encoder.AddSamples(samples);
                    samples.Dispose();
                }
                UnityEngine.Object.DestroyImmediate(picture);
            }
            return frames;
        }
    }
}
#endif
