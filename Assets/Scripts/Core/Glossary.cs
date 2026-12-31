using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    public enum TermGroup { Combo, Hits, BuildUp, Gear, Bonuses, Sets }

    /// <summary>One word of the game and what it means.</summary>
    public sealed class Term
    {
        public readonly string Name, Text;
        public readonly TermGroup Group;
        /// <summary>How it is written in texts. With a capital letter only that spelling counts, so "Solo" is not every solo.</summary>
        public readonly string[] Words;
        public Term(TermGroup group, string name, string text, params string[] words) { Group = group; Name = name; Text = text; Words = words; }
    }

    /// <summary>A piece of a text: plain words, or one term.</summary>
    public readonly struct TextPart
    {
        public readonly string Text;
        /// <summary>Null for plain words.</summary>
        public readonly Term Term;
        public readonly int Start;
        public int End => Start + Text.Length;
        public TextPart(string text, int start, Term term) { Text = text; Start = start; Term = term; }
    }

    /// <summary>
    /// Every word the player may not know, explained once. The Glossary screen lists them, and descriptions light them up.
    /// Numbers come from the rules, so they cannot drift apart. Engine-free, so the interface tools can read it.
    /// </summary>
    public static class Glossary
    {
        private const TermGroup C = TermGroup.Combo, H = TermGroup.Hits, U = TermGroup.BuildUp, G = TermGroup.Gear, B = TermGroup.Bonuses, S = TermGroup.Sets;

        public static readonly Term[] All =
        {
            new Term(C, "Combo", "Five moves in a row, one for each step, all on the attack button. It starts over if you wait too long between moves or an attack hurts you.", "combo", "combos"),
            new Term(C, "Opener", "The first move of every combo.", "Opener", "Openers"),
            new Term(C, "Groove", "The second move of a combo, right after the Opener.", "Groove", "Grooves"),
            new Term(C, "Chorus", "The third move of a combo, right in the middle.", "Chorus", "Choruses"),
            new Term(C, "Solo", "The fourth move of a combo, right before the Closer.", "Solo", "Solos"),
            new Term(C, "Closer", "The fifth and last move of a combo. After it, the next press starts a new combo.", "Closer", "Closers"),
            new Term(C, "Attribute", "What a move does besides its damage. Every combo move has one, and its name flashes over Funky when it works.", "attribute", "attributes"),
            new Term(C, "Style", "Whose moves they are. Funky's own moves are one style, and the moves learned from each boss are another.", "style", "styles"),
            new Term(C, "Remix", "A boss's move, learned by beating that boss and played Funky's way.", "Remix", "Remixes"),

            new Term(H, "Hit", "One single strike. Many moves strike more than once, and each of those strikes is a hit of its own.", "hit", "hits"),
            new Term(H, "Lands", "A hit lands when it hurts the boss. A move lands as soon as one of its hits does.", "lands", "landed", "hit that lands", "hits that land", "moves that land", "move that lands"),
            new Term(H, "Critical", "Deals double damage. Decided once for each move, and then it counts for every hit of that move.", "critical", "criticals"),
            new Term(H, "Attack speed", "How fast your moves play. With 10% attack speed they run 10% faster.", "attack speed"),
            new Term(H, "Stagger", "Your hits fill the stagger bar under the boss's health. When it is full, the boss is staggered. It drains if you let up.", "stagger", "staggers", "stagger bar"),
            new Term(H, "Staggered", "Off balance and wide open: no moving and no attacking for a moment. It happens to bosses, and to Funky too.", "staggered"),
            new Term(H, "Balance", "Funky's own stagger bar: the marks beside his health. Attacks light them up, and when all are lit, Funky is staggered.", "balance"),
            new Term(H, "Perfect dodge", "An attack reaches you during your Move Tech and passes right through you.", "perfect dodge", "perfect dodges"),
            new Term(H, "In the air", "Your feet are off the ground, whether you jumped, are falling, or a move lifted you.", "in the air"),

            new Term(U, "Volume", "Your combo getting louder. Each point adds " + Percent(ComboRules.PerVolume) + " damage, up to " + ComboRules.MaxVolume + " points. It is gone when the combo ends.", "Volume"),
            new Term(U, "Tempo", "Your combo getting faster. Each point adds " + Percent(ComboRules.PerTempo) + " attack speed, up to " + ComboRules.MaxTempo + " points. It is gone when the combo ends.", "Tempo"),
            new Term(U, "Discord", "A mark on the boss that lasts " + (int)ComboRules.DiscordSeconds + " seconds. It does nothing alone, but some moves are stronger while it is there.", "Discord"),
            new Term(U, "Echo", "Your attack strikes again a moment later without you: a grey copy of Funky repeats it.", "echo", "echoes"),
            new Term(U, "Poison", "Damage that keeps ticking for a while after a hit, even if you do nothing.", "poison", "poisons"),
            new Term(U, "Burn", "Fire that keeps hurting the boss for a few seconds.", "burn", "burns", "burning"),

            new Term(G, "Move Tech", "Your dodge, or a special step learned from a boss. It has a button of its own, and you carry one at a time.", "Move Tech", "Move Techs"),
            new Term(G, "Recharge", "The time until your Move Tech is ready again. The small ring behind Funky's shoulder shows it.", "recharge", "recharges"),
            new Term(G, "Off-hand", "What Funky throws with his other hand. You can throw in the middle of a combo without breaking it.", "off-hand"),
            new Term(G, "Charge", "One throw of your off-hand. Every fight starts with all of them, and sword moves that land bring them back.", "Charge", "Charges"),
            new Term(G, "Remix Attack", "A huge attack with a button of its own. It uses up a full Remix Meter and reaches the boss from anywhere. Funky knows one from the start, and every boss teaches him another.", "Remix Attack", "Remix Attacks"),
            new Term(G, "Remix Meter", "Fills with the damage you deal. Being hurt lowers it, until it is full. Full means your Remix Attack is ready.", "Remix Meter"),
            new Term(G, "Katana", "The sword Funky fights with. Every boss you beat adds one to the big record wheel in the Shrine. A katana never changes your moves, it only adds a bonus of its own.", "katana", "katanas"),
            new Term(G, "Relic", "Gives you something and takes something away. Relics are earned with challenges, and you can wear " + Relics.Slots + ".", "relic", "relics"),
            new Term(G, "Flask", "A drink that heals you. You start every fight with 3.", "flask", "flasks"),
            new Term(G, "Refill", "With no flask left, the damage you deal slowly fills one again. It works as often as you need it.", "refill", "refills"),

            new Term(B, "Build bonus", "Every combo move you equip adds to the bonus of its style. The bonus counts all the time, whatever move you use. Move Techs do not add to it.", "build bonus", "build bonuses", "Build bonuses", "style bonus"),
            new Term(B, "Outfit bonus", "Every outfit helps a little, and it counts as long as you wear it. Change clothes at the closet in the Shrine.", "outfit bonus", "outfit bonuses"),
            new Term(B, "Showtime", "From Bass Peacock moves and the katana Thousand Eyes: more damage for every second without being hit, up to " + BuildBonuses.ShowtimeSteps + " seconds. A hit starts it over.", "Showtime"),
            new Term(B, "Underdog", "From Punk Rat moves and the katana Safety Pin: more damage the lower your health is, strongest at 25% health and below.", "Underdog"),
            new Term(B, "Famous Last Words", "From Emo Owl moves and the katana Last Quill: your Closer deals more damage.", "Famous Last Words"),
            new Term(B, "Spotlight", "From Electro Pop Flamingo moves and the katana Prism Diva: more damage for " + (int)BuildBonuses.SpotlightSeconds + " seconds after you use your Move Tech.", "Spotlight"),
            new Term(B, "Stillness", "From Mainstream Mantis moves and the katana Platinum Edition: stop attacking for " + (int)BuildBonuses.StillnessSeconds + " second, and your next combo deals more damage.", "Stillness"),

            Set(BuildConfig.SoloAct), Set(BuildConfig.Featuring), Set(BuildConfig.Duet), Set(BuildConfig.PowerTrio), Set(BuildConfig.Supergroup)
        };

        /// <summary>Names of moves that happen to contain a term. They mean the move, so nothing in them lights up.</summary>
        private static readonly string[] MoveNames = { "Spotlight Step", "Hell of a Solo" };

        private static string Percent(float share) => (int)Math.Round(share * 100f) + "%";

        private static Term Set(BuildConfig config) => new Term(S, BuildConfigs.Name(config), BuildConfigs.Needs(config) + ". " + BuildConfigs.Reward(config) + ".", BuildConfigs.Name(config));

        public static string Title(TermGroup group)
        {
            switch (group)
            {
                case TermGroup.Combo: return "The combo";
                case TermGroup.Hits: return "Hits and stagger";
                case TermGroup.BuildUp: return "What builds up";
                case TermGroup.Gear: return "What Funky carries";
                case TermGroup.Bonuses: return "Build bonuses";
                default: return "Sets of five";
            }
        }

        public static Term Find(string name) => Array.Find(All, t => t.Name == name);

        /// <summary>Splits a text into plain words and terms. Each term counts once, where it stands first; the longest one wins.</summary>
        /// <param name="without">A term that is not looked for, such as the one the text explains.</param>
        public static List<TextPart> Parse(string text, Term without = null)
        {
            var parts = new List<TextPart>();
            if (string.IsNullOrEmpty(text)) return parts;
            var seen = new HashSet<Term>();
            if (without != null) seen.Add(without);
            int plain = 0;
            for (int at = 0; at < text.Length;)
            {
                Term term = null;
                int length = StartsWord(text, at) ? Match(text, at, out term) : 0;
                if (length == 0) { at++; continue; }
                if (term != null && seen.Add(term))
                {
                    if (at > plain) parts.Add(new TextPart(text.Substring(plain, at - plain), plain, null));
                    parts.Add(new TextPart(text.Substring(at, length), at, term));
                    plain = at + length;
                }
                at += length; // a repeated "Remix Attack" must not turn into a "Remix"
            }
            if (plain < text.Length) parts.Add(new TextPart(text.Substring(plain), plain, null));
            return parts;
        }

        private static int Match(string text, int at, out Term term)
        {
            term = null;
            foreach (string name in MoveNames) if (Reads(text, at, name)) return name.Length;
            int best = 0;
            foreach (Term t in All)
                foreach (string word in t.Words)
                    if (word.Length > best && Reads(text, at, word)) { best = word.Length; term = t; }
            return best;
        }

        private static bool Reads(string text, int at, string word)
        {
            int end = at + word.Length;
            if (end > text.Length || end < text.Length && IsLetter(text[end])) return false;
            // "hit" may start a sentence; "Solo" may not be written small.
            if (text[at] != word[0] && (char.IsUpper(word[0]) || char.ToLowerInvariant(text[at]) != word[0])) return false;
            return string.CompareOrdinal(text, at + 1, word, 1, word.Length - 1) == 0;
        }

        private static bool StartsWord(string text, int at) => IsLetter(text[at]) && (at == 0 || !IsLetter(text[at - 1]));
        private static bool IsLetter(char c) => char.IsLetterOrDigit(c) || c == '-';
    }
}
