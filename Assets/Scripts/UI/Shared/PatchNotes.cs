using System.Collections.Generic;

namespace FunkyMonkey.UI
{
    public sealed class PatchSection
    {
        public string Title = "";
        public readonly List<string> Bullets = new List<string>();
    }

    public sealed class PatchVersion
    {
        public string Number = "", Title = "", Date = "", Summary = "";
        public readonly List<PatchSection> Sections = new List<PatchSection>();
    }

    /// <summary>
    /// Reads the player-facing change list. "# number | title | date" starts a version, "&gt;" is its summary,
    /// "##" a section and "-" a bullet. Anything it does not recognise is skipped: a typo must never break the menu.
    /// </summary>
    public static class PatchNotesParser
    {
        public static List<PatchVersion> Parse(string text)
        {
            var versions = new List<PatchVersion>();
            if (string.IsNullOrEmpty(text)) return versions;
            PatchVersion version = null;
            PatchSection section = null;
            foreach (string raw in text.Split('\n'))
            {
                string line = raw.Trim().TrimStart('\uFEFF');
                if (line.StartsWith("##"))
                {
                    string title = line.TrimStart('#').Trim();
                    if (version == null || title.Length == 0) continue;
                    version.Sections.Add(section = new PatchSection { Title = title });
                }
                else if (line.StartsWith("#"))
                {
                    string[] parts = line.Substring(1).Split('|');
                    section = null;
                    version = null; // lines under an unreadable header belong to no version
                    if (parts[0].Trim().Length == 0) continue;
                    version = new PatchVersion { Number = parts[0].Trim(), Title = parts.Length > 1 ? parts[1].Trim() : "", Date = parts.Length > 2 ? parts[2].Trim() : "" };
                    versions.Add(version);
                }
                else if (version == null || line.Length < 2) continue;
                else if (line[0] == '>') version.Summary = line.Substring(1).Trim();
                else if (line[0] == '-')
                {
                    if (section == null) version.Sections.Add(section = new PatchSection());
                    section.Bullets.Add(line.Substring(1).Trim());
                }
            }
            return versions;
        }
    }
}
