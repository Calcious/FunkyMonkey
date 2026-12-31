using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The quiet light around a katana at rest, on the rack and on its screen: one colour, one way to move for each boss.</summary>
    public sealed class KatanaGlow
    {
        public enum Drift { Twinkle, Rise, Fall }

        public const int Motes = 4, Lights = 9;

        /// <summary>A burst of its light, and the two colours of the motes.</summary>
        public readonly Color Halo, First, Second;
        public readonly Drift Way;
        /// <summary>Breaths in a second. The peacock's is his beat.</summary>
        public readonly float Pulse;
        private readonly bool flickers;

        private KatanaGlow(int halo, int first, int second, Drift way, float pulse, bool flickers = false)
        {
            Halo = Rgb(halo); First = Rgb(first); Second = Rgb(second); Way = way; Pulse = pulse; this.flickers = flickers;
        }

        private static Color Rgb(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

        private static readonly KatanaGlow
            Funky = new KatanaGlow(0xFFC83D, 0xFFE08A, 0xFF4FA3, Drift.Twinkle, 0.35f), Goat = new KatanaGlow(0xFF6A1A, 0xFFB03A, 0xFF5A1A, Drift.Rise, 0.5f),
            Hawk = new KatanaGlow(0x3FE6F2, 0xBFFBFF, 0xFF6FC0, Drift.Twinkle, 0.8f), Crow = new KatanaGlow(0xC9803A, 0xB5622E, 0xE0A050, Drift.Fall, 0.4f, true),
            Dub = new KatanaGlow(0x3F8CFF, 0x4FE8E0, 0x8FB4FF, Drift.Twinkle, 2.33f), Rap = new KatanaGlow(0xE8B030, 0x8CCB3F, 0x5E9A3A, Drift.Fall, 0.3f),
            Punk = new KatanaGlow(0x7BE02E, 0x9BFF4A, 0xB45CFF, Drift.Fall, 0.6f), Owl = new KatanaGlow(0x8A5CFF, 0x3A2F55, 0xB8A0FF, Drift.Fall, 0.25f),
            Pop = new KatanaGlow(0xFF7AC0, 0xFFFFFF, 0x8FF0FF, Drift.Twinkle, 0.7f), Mantis = new KatanaGlow(0xFFF0C8, 0xFFE08A, 0x8FE070, Drift.Twinkle, 0.25f);

        /// <param name="art">Katana.Art. Unknown ones shine like Funky's.</param>
        public static KatanaGlow Of(string art) => art switch
        {
            "goat" => Goat, "hawk" => Hawk, "crow" => Crow, "dub" => Dub, "rap" => Rap, "punk" => Punk, "owl" => Owl, "pop" => Pop, "mantis" => Mantis, _ => Funky
        };

        /// <summary>0 to 1, how strong the light beside the steel is now. Steady when flashes are reduced.</summary>
        public float Strength(float time, bool calm)
        {
            if (calm) return 0.85f;
            float wave = 0.5f + 0.5f * Mathf.Sin(time * Pulse * Mathf.PI * 2f);
            if (flickers) wave *= Mathf.PerlinNoise(time * 5f, 0.3f);
            return 0.7f + 0.3f * wave;
        }

        /// <summary>One of the nine lights in the steel. At rest a single one walks to the tip with two steps of tail, then it is quiet for a while. The same steps as in his hand.</summary>
        public static float Light(int light, float time, bool calm)
        {
            if (calm) return 0.55f;
            int run = Mathf.FloorToInt(time * 7f) % 20 - light;
            return run == 0 ? 1f : run == 1 ? 0.7f : run == 2 ? 0.45f : 0.3f;
        }

        /// <summary>Where one mote is, from -1 to 1 along and across the blade, and how visible.</summary>
        public Vector3 Mote(int index, float time, bool calm)
        {
            float life = (Way == Drift.Twinkle ? 1.7f : 2.6f) + index * 0.37f, t = time / life + index * 0.29f, turn = Mathf.Floor(t), at = t - turn;
            float along = Mathf.Repeat(turn * 0.618f + index * 0.41f, 1f) * 1.7f - 0.75f;
            float seen = Mathf.Sin(at * Mathf.PI) * (calm ? 0.5f : 1f);
            if (Way == Drift.Twinkle) return new Vector3(along, Mathf.Repeat(turn * 0.37f + index * 0.23f, 1f) * 0.8f - 0.4f, seen);
            float sway = Way == Drift.Fall ? Mathf.Sin(at * 6f + index) * 0.05f : 0f;
            return new Vector3(along + sway, Way == Drift.Rise ? at * 1.2f - 0.1f : 0.1f - at * 1.2f, seen);
        }
    }
}
