using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>How Funky holds his sword in one picture, in pixels of the frame (from the left and from the top).</summary>
    public readonly struct KatanaPose
    {
        public readonly Vector2 Hand;
        /// <summary>Degrees, clockwise from pointing forward.</summary>
        public readonly float Angle;
        /// <summary>
        /// Share of the blade one sees. 0: it is in the sheath. Above 1.05 the picture asks for a blade on its way to the length of a swing, 1.5 is all of it.
        /// On his shoulder, behind head and hat, 1 more is written: 2 to 2.5. See Plain.
        /// </summary>
        public readonly float Blade;
        public readonly bool Mirrored;

        public KatanaPose(Vector2 hand, float angle, float blade, bool mirrored) { Hand = hand; Angle = angle; Blade = blade; Mirrored = mirrored; }

        private const float FullShare = 1.05f, LongestShare = 1.5f, ShoulderShare = 1.55f;

        public bool Sheathed => Blade <= 0f;
        /// <summary>He carries it on his shoulder: the sword lies behind his head and hat, however long it is.</summary>
        public bool Shouldered => Blade > ShoulderShare;

        /// <summary>The same sword with a blade of at most its own length, which is what the pictures of the katanas know.</summary>
        /// <param name="longer">0 to 1: how much of the length of a swing the picture asks for on top.</param>
        public KatanaPose Plain(out float longer)
        {
            float share = Shouldered ? Blade - 1f : Blade;
            longer = share > FullShare ? Mathf.Clamp01((share - 1f) / (LongestShare - 1f)) : 0f;
            return share > FullShare || Shouldered ? new KatanaPose(Hand, Angle, Mathf.Min(share, 1f), Mirrored) : this;
        }

        /// <summary>Distance from the hand to the point.</summary>
        public float Tip => Sheathed ? 0f : 33f * Blade + 9f * Mathf.Min(1f, Blade * 1.2f);
        /// <summary>Along the blade, in the frame (y down).</summary>
        public Vector2 Direction => new Vector2(Mathf.Cos(Angle * Mathf.Deg2Rad), Mathf.Sin(Angle * Mathf.Deg2Rad));
    }

    /// <summary>Colours and temper of one katana, as drawn by the forge.</summary>
    public sealed class KatanaLook
    {
        public string Art;
        public Color Near, Far, Line, Wire;
        public float Wild, Speed;
        /// <summary>A light with a loose contact, or -1.</summary>
        public int Flicker;
        public Texture2D Sword;
        /// <summary>Two kinds of motes, four pictures each.</summary>
        public Sprite[] Motes;
    }

    /// <summary>
    /// Where the sword is in every picture of Funky, the same for all outfits. Written by Tools/CharacterForge (katana_export).
    /// Null from Find means: this picture has no sword.
    /// </summary>
    public sealed class KatanaFrames
    {
        public const string Folder = "Katanas/";
        public const string DefaultArt = "funky";
        private const int Version = 1, MoteCell = 11;

        private readonly Dictionary<string, KatanaPose?[]> clips = new Dictionary<string, KatanaPose?[]>();
        private readonly Dictionary<string, KatanaLook> looks = new Dictionary<string, KatanaLook>();
        // by instance id: a table that held the pictures themselves would keep every outfit he ever wore in memory
        private readonly Dictionary<int, Dictionary<int, KatanaPose>> sets = new Dictionary<int, Dictionary<int, KatanaPose>>();
        private static KatanaFrames loaded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => loaded = null;

        /// <summary>Null when the files are missing; Funky then keeps the sword of his sheets.</summary>
        public static KatanaFrames Load()
        {
            if (loaded != null) return loaded;
            var file = Resources.Load<TextAsset>(Folder + "frames");
            return file == null ? null : loaded = new KatanaFrames(file.bytes);
        }

        private KatanaFrames(byte[] bytes)
        {
            using (var reader = new BinaryReader(new MemoryStream(bytes)))
            {
                if (reader.ReadInt32() != Version) throw new InvalidDataException("Katana table of another version. Run the forge: katana_export");
                for (int i = reader.ReadInt32(); i > 0; i--)
                {
                    var look = new KatanaLook { Art = reader.ReadString(), Near = Rgb(reader), Far = Rgb(reader), Line = Rgb(reader), Wire = Rgb(reader), Wild = reader.ReadSingle(), Speed = reader.ReadSingle(), Flicker = reader.ReadInt32() };
                    looks[look.Art] = look;
                }
                for (int i = reader.ReadInt32(); i > 0; i--)
                {
                    string name = reader.ReadString();
                    var poses = new KatanaPose?[reader.ReadInt32()];
                    for (int k = 0; k < poses.Length; k++)
                    {
                        if (reader.ReadByte() == 0) continue;
                        var hand = new Vector2(reader.ReadInt16() / 4f, reader.ReadInt16() / 4f);
                        poses[k] = new KatanaPose(hand, reader.ReadUInt16() / 100f, reader.ReadUInt16() / 1000f, reader.ReadBoolean());
                    }
                    clips[name] = poses;
                }
            }
        }

        private static Color Rgb(BinaryReader reader) => new Color32(reader.ReadByte(), reader.ReadByte(), reader.ReadByte(), 255);

        public IEnumerable<string> Clips => clips.Keys;

        /// <summary>One entry for every picture of the clip, null for an unknown clip.</summary>
        public KatanaPose?[] Poses(string clip) => clips.TryGetValue(clip, out KatanaPose?[] poses) ? poses : null;

        /// <summary>Unknown katanas look like Funky's own.</summary>
        public KatanaLook Look(string art)
        {
            if (art == null || !looks.TryGetValue(art, out KatanaLook look)) look = looks[DefaultArt];
            if (look.Sword == null) look.Sword = Resources.Load<Texture2D>(Folder + "sword_" + look.Art);
            if (look.Motes == null || look.Motes[0] == null)
            {
                var strip = Resources.Load<Texture2D>(Folder + "motes_" + look.Art);
                look.Motes = new Sprite[8];
                for (int i = 0; i < 8; i++)
                    look.Motes[i] = Sprite.Create(strip, new Rect(i * MoteCell, 0, MoteCell, MoteCell), new Vector2(0.5f, 0.5f), PixelMath.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
            return look;
        }

        /// <summary>False when the picture is not Funky's or shows no sword. Costs one look into a table.</summary>
        public bool TryFind(SpriteAnimSet set, Sprite picture, out KatanaPose pose)
        {
            pose = default;
            if (set == null || picture == null) return false;
            int id = set.GetInstanceID();
            if (!sets.TryGetValue(id, out Dictionary<int, KatanaPose> known)) sets[id] = known = Read(set);
            return known.TryGetValue(picture.GetInstanceID(), out pose);
        }

        private Dictionary<int, KatanaPose> Read(SpriteAnimSet set)
        {
            var known = new Dictionary<int, KatanaPose>(1800);
            foreach (SpriteClip clip in set.clips)
            {
                if (clip.frames == null || !clips.TryGetValue(clip.name, out KatanaPose?[] poses)) continue;
                for (int i = 0; i < clip.frames.Length && i < poses.Length; i++)
                    if (clip.frames[i] != null && poses[i].HasValue) known[clip.frames[i].GetInstanceID()] = poses[i].Value;
            }
            return known;
        }
    }
}
