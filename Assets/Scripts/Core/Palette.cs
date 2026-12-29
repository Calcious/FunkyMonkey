using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Single source for in-game colors. See Docs/Production/03-art-bible.md.</summary>
    public static class Palette
    {
        public static readonly Color Ink = Hex(0x0B1418), Midnight = Hex(0x12302F), DeepTeal = Hex(0x1F5A57), BrightTeal = Hex(0x35B5A2),
            Magenta = Hex(0xF0227A), Plum = Hex(0x4A2348), Gold = Hex(0xF2B134), Orange = Hex(0xE2622B), Cream = Hex(0xF3E3C3), Danger = Hex(0xFF3B30);

        public static readonly Color Iron = Hex(0x2B2A33), Steel = Hex(0x6D7285), Ember = Hex(0xFF7A1A), Lava = Hex(0xFFC24A), Blood = Hex(0x8E1B1B);

        // Synth Hawk
        public static readonly Color NeonCyan = Hex(0x35E6FF), NeonPink = Hex(0xFF3DA5), NeonViolet = Hex(0x5B2BC4);

        // Kurt Crowbain
        public static readonly Color Straw = Hex(0xC98A4B), Rust = Hex(0xB4602D), Bone = Hex(0xE4DCC4), Moss = Hex(0x5E6B3A);

        // Bass Peacock
        public static readonly Color Aqua = Hex(0x4FE8E0), Ultraviolet = Hex(0xA45CFF), Emerald = Hex(0x1FC98B), Pearl = Hex(0xF3ECFF);

        // Punk Rat
        public static readonly Color Toxic = Hex(0x00FF7A), RiotPurple = Hex(0xA020F0), Ash = Hex(0xC7C7D1);

        // Emo Owl. Blood Moon belongs to the moon and his signature only.
        public static readonly Color Violet = Hex(0xA78BFF), Moon = Hex(0xD8D4E6), Raven = Hex(0x2B2240), BloodMoon = Hex(0xC2183A);

        // MC Bamboo
        public static readonly Color Lime = Hex(0xB6E34A), Bamboo = Hex(0x7FB03A), SpraySky = Hex(0x4FB8F0), Brass = Hex(0xB07A24);

        public static Color Alpha(Color c, float a) { c.a = a; return c; }

        private static Color Hex(int v) => new Color32((byte)(v >> 16), (byte)(v >> 8), (byte)v, 255);
    }
}
