using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Loads the UiForge atlases from Resources and hands out sprites and fonts by name.</summary>
    public static class UiTheme
    {
        private const string Folder = "UI/";
        private struct Entry { public Rect Rect; public Vector4 Border; }

        private static Dictionary<string, Entry> entries;
        private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        private static Texture2D atlas;

        public static PixelFont Body { get; private set; }
        public static PixelFont Display { get; private set; }
        public static Texture2D BodyTexture { get; private set; }
        public static Texture2D DisplayTexture { get; private set; }
        public static Texture2D Backdrop { get; private set; }

        public static readonly Color Dim = new Color32(0x8F, 0xA0, 0x9A, 255);
        public static readonly Color LockedIcon = new Color32(0x4A, 0x5A, 0x62, 255);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { entries = null; sprites.Clear(); }

        public static void EnsureLoaded()
        {
            if (entries != null && atlas != null) return;
            sprites.Clear();
            atlas = LoadTexture("ui_atlas");
            BodyTexture = LoadTexture("font_body");
            DisplayTexture = LoadTexture("font_display");
            Backdrop = LoadTexture("bg_sunburst");
            Body = PixelFont.Parse(LoadText("font_body_map"));
            Display = PixelFont.Parse(LoadText("font_display_map"));
            entries = ParseMap(LoadText("ui_atlas_map"), atlas.height);
        }

        private static Dictionary<string, Entry> ParseMap(string map, int textureHeight)
        {
            var result = new Dictionary<string, Entry>();
            foreach (string raw in map.Split('\n'))
            {
                string[] p = raw.Trim().Split(' ');
                if (p.Length != 9) continue;
                var n = new float[8];
                for (int i = 0; i < 8; i++) n[i] = int.Parse(p[i + 1], CultureInfo.InvariantCulture);
                result[p[0]] = new Entry { Rect = new Rect(n[0], textureHeight - n[1] - n[3], n[2], n[3]), Border = new Vector4(n[4], n[5], n[6], n[7]) };
            }
            return result;
        }

        private static Texture2D LoadTexture(string name)
        {
            var texture = Resources.Load<Texture2D>(Folder + name);
            if (texture == null) throw new MissingReferenceException("UI art is missing: Resources/" + Folder + name + ". Run Tools/UiForge.");
            texture.filterMode = FilterMode.Point;
            return texture;
        }

        private static string LoadText(string name)
        {
            var asset = Resources.Load<TextAsset>(Folder + name);
            if (asset == null) throw new MissingReferenceException("UI map is missing: Resources/" + Folder + name + ". Run Tools/UiForge.");
            return asset.text;
        }

        /// <summary>A full-screen picture beside the atlas, such as the jukebox.</summary>
        public static Texture2D Picture(string name) => LoadTexture(name);

        /// <summary>The 15 px emblem of whoever a move belongs to.</summary>
        public static Sprite Emblem(MoveBrand brand) => Get(brand.Emblem);

        /// <summary>The 16 px sign of a Move Tech.</summary>
        public static Sprite Tech(string id) => Get(id == MoveTechIds.Dodge ? "tech_dodge" : id == MoveTechIds.IronGuard ? "tech_guard" : id == MoveTechIds.PhaseShift ? "tech_shift" : id == MoveTechIds.ShoulderRush ? "tech_rush" : id == MoveTechIds.BassLeap ? "tech_leap" : id == MoveTechIds.Parry ? "tech_parry" : id == MoveTechIds.Scurry ? "tech_scurry" : id == MoveTechIds.ShadowGlide ? "tech_glide" : id == MoveTechIds.SpotlightStep ? "tech_spotlight" : id == MoveTechIds.StandStill ? "tech_still" : "tech_other");

        public static bool Has(string name) { EnsureLoaded(); return entries.ContainsKey(name); }

        public static Sprite Get(string name)
        {
            EnsureLoaded();
            if (sprites.TryGetValue(name, out Sprite sprite) && sprite != null) return sprite;
            if (!entries.TryGetValue(name, out Entry e)) { Debug.LogWarning("UI sprite not in atlas: " + name); return null; }
            sprite = Sprite.Create(atlas, e.Rect, new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, e.Border);
            sprite.name = name;
            sprite.hideFlags = HideFlags.DontSave;
            sprites[name] = sprite;
            return sprite;
        }

        public static Color Rgb(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

        /// <summary>Funky's 32 px face for the HUD, in the clothes he wears.</summary>
        public static Sprite Badge()
        {
            Sprite supplied = UiServices.Progress.Portrait(BossCatalog.FunkyId, 32);
            return supplied != null ? supplied : Get(UiServices.Wardrobe.Worn == OutfitIds.SaturdayNight ? "icon_funky_saturday_32" : "icon_funky_32");
        }

        /// <summary>Boss or Funky picture at a native size (32, 48 or 96). Supplied portraits win over the emblem icon.</summary>
        public static Sprite Portrait(string id, int size)
        {
            Sprite supplied = UiServices.Progress.Portrait(id, size);
            if (supplied != null) return supplied;
            BossCard card = BossCatalog.Find(id);
            return Get((card != null ? card.Icon : "icon_funky") + "_" + size);
        }
    }
}
