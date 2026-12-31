using System;
using System.Collections.Generic;
using System.Linq;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>A Move Tech, Remix Attack or off-hand Funky owns, with every text the player can read about it.</summary>
    public readonly struct GearFacts
    {
        public readonly string Id, Name, Boss, Text;
        public GearFacts(string id, string name, string boss, string text) { Id = id; Name = name; Boss = boss; Text = text; }
    }

    /// <summary>What a build is about: a glossary term that several of its parts share, and who does what with it.</summary>
    public sealed class BuildIdea
    {
        public Term Term;
        public float Strength;
        /// <summary>Steps that build it up. With no Payoff they simply add up.</summary>
        public readonly List<int> Givers = new List<int>();
        /// <summary>The step that profits most from the givers before it, or -1.</summary>
        public int Payoff = -1;
        /// <summary>A build bonus that belongs to it.</summary>
        public BonusStat? Stat;
        /// <summary>Id of an equipped relic that belongs to it.</summary>
        public string Relic;
    }

    public sealed class Suggestion
    {
        public string[] Moves;
        /// <summary>Null when Funky owns none.</summary>
        public string Tech, Remix, OffHand;
        public float Score;
        /// <summary>Null when the parts share nothing but the set they make.</summary>
        public BuildIdea Idea;
        /// <summary>What the build is about in one short line, who does it, and which gear came with it for that. The last two may be empty.</summary>
        public string Line, How, Fits;
    }

    /// <summary>
    /// The dice's second face: a build whose parts work together. What works together is measured with ComboForecast, never listed here.
    /// One press rolls what the build is about and a move that speaks of it, then looks for the best company that move can have.
    /// Dice values come from outside. Engine-free.
    /// </summary>
    public sealed class SuggestedBuild
    {
        private const int Steps = ComboForecast.Steps, Shortlist = 16, Choices = 6, Tries = 6;
        private const float GoodEnough = 0.8f;        // share of the best score that is still a fine build
        private const float ClearIdea = 0.25f;         // share of the strongest idea that still counts as what a build is about
        private const float ConfigWorth = 0.1f, ThemeWorth = 0.15f, MostThemed = 0.8f, PowerShare = 0.3f, WasteCost = 0.12f, Uses = 0.35f, Tiny = 0.004f, AboveTypical = 1.05f;

        private readonly List<MoveFacts>[] fits = new List<MoveFacts>[Steps];
        private readonly ComboForecast forecast;
        private readonly string[] worn;
        // How much a move gives on its own and next to another, by step and place in "fits". A share of a plain combo's worth.
        private readonly float[][] alone = new float[Steps][];
        private readonly float[,][,] together = new float[Steps, Steps][,];
        private readonly Dictionary<(string, int), float> best = new Dictionary<(string, int), float>();
        private readonly float typical;               // what five moves picked blindly score

        public SuggestedBuild(IEnumerable<MoveFacts> owned, IReadOnlyList<string> relics, string katana = null, string outfit = null)
        {
            worn = relics.ToArray();
            forecast = new ComboForecast(worn, katana, outfit);
            List<MoveFacts> all = owned.ToList();
            for (int i = 0; i < Steps; i++) fits[i] = all.FindAll(m => m.Slots[i]);
            Compare();
            typical = CanSuggest ? Typical() : 0f;
        }

        /// <summary>False when a step has no move at all.</summary>
        public bool CanSuggest => fits.All(f => f.Count > 0);

        // ---------------------------------------------------------------- who gets along with whom

        private void Compare()
        {
            var filler = new MoveFacts("filler.none", new ComboSlot[0], 0.45f, new[] { new MoveFacts.Blow(6f, 5f, false), new MoveFacts.Blow(7f, 6f, false) });
            for (int i = 0; i < Steps; i++)
            {
                alone[i] = new float[fits[i].Count];
                for (int a = 0; a < fits[i].Count; a++)
                {
                    forecast.LoadPair(filler, fits[i][a], i, null, 0);
                    float none = forecast.Rate(0);
                    alone[i][a] = (forecast.Rate(ComboForecast.All) - none) / none;
                    best[(fits[i][a].Id, i)] = Math.Max(0f, alone[i][a]);
                }
            }
            for (int i = 0; i < Steps; i++)
                for (int k = i + 1; k < Steps; k++)
                {
                    var table = together[i, k] = new float[fits[i].Count, fits[k].Count];
                    for (int a = 0; a < fits[i].Count; a++)
                        for (int b = 0; b < fits[k].Count; b++)
                        {
                            forecast.LoadPair(filler, fits[i][a], i, fits[k][b], k);
                            float none = forecast.Rate(0), gain = (forecast.Rate(ComboForecast.All) - none) / none;
                            table[a, b] = gain - alone[i][a] - alone[k][b];
                            Best(fits[i][a].Id, i, gain - alone[k][b]);
                            Best(fits[k][b].Id, k, gain - alone[i][a]);
                        }
                }
        }

        private void Best(string id, int step, float gain) { if (gain > best[(id, step)]) best[(id, step)] = gain; }

        // ---------------------------------------------------------------- how good a build is

        private MoveFacts[] Facts(IReadOnlyList<string> ids)
        {
            var build = new MoveFacts[Steps];
            for (int i = 0; i < Steps; i++) build[i] = fits[i].Find(m => m.Id == ids[i]) ?? throw new ArgumentException(ids[i] + " does not fit step " + i);
            return build;
        }

        /// <summary>How well five moves work together with each other and the relics: above all what they give each other, then what they are worth.</summary>
        public float Score(IReadOnlyList<string> ids) => Score(Facts(ids));

        private float Score(MoveFacts[] build)
        {
            forecast.Load(build);
            float none = forecast.Rate(0), full = forecast.Rate(ComboForecast.All), single = 0f, waste = 0f;
            for (int i = 0; i < Steps; i++) single += Math.Max(0f, forecast.Rate(ComboForecast.Bit(i)) - none);
            for (int i = 0; i < Steps; i++)
            {
                // An attribute that could do a lot in other company but does little here is wasted. One that never shows in damage is not.
                float could = best[(build[i].Id, i)] * Uses;
                if (could > 0.01f) waste += Math.Max(0f, 1f - (full - Without(ComboForecast.Bit(i))) / none / could);
            }
            float power = (full - none) / none;
            return Math.Max(0f, power - single / none) + power * PowerShare - waste * WasteCost + (BuildConfigs.Of(Array.ConvertAll(build, m => m.Id)) != BuildConfig.None ? ConfigWorth : 0f);
        }

        /// <summary>The average over combos spread evenly through everything he owns.</summary>
        private float Typical()
        {
            const int samples = 25;
            float sum = 0f;
            for (int n = 0; n < samples; n++) sum += Score(Moves(Array.ConvertAll(fits, f => (n * (Array.IndexOf(fits, f) * 2 + 1) + n / 5 * Array.IndexOf(fits, f)) % f.Count)));
            return sum / samples;
        }

        private float Without(int bits) => forecast.Rate(ComboForecast.All & ~bits);

        // ---------------------------------------------------------------- choosing one

        /// <param name="dice">0 up to 1.</param>
        /// <param name="except">The combo he has now, which is not a suggestion. Null allows everything.</param>
        /// <param name="keyword">What the player wants it to be about, or null.</param>
        /// <param name="uses">With a keyword: whether a move uses it.</param>
        public Suggestion Pick(Func<float> dice, IReadOnlyList<string> except = null, Term keyword = null, Func<string, bool> uses = null)
        {
            if (!CanSuggest) return null;
            if (keyword != null && fits.Any(f => f.Exists(m => uses(m.Id)))) return Around(keyword, uses, dice, except, false);
            // Without a wish the dice decide what it is about. Not every idea works with what he owns, so a few are tried.
            List<Term> themes = Themes();
            for (int i = 0; i < Tries && themes.Count > 0; i++)
            {
                Term theme = themes[Roll(dice, themes.Count)];
                themes.Remove(theme);
                Suggestion found = Around(theme, id => Spoken(id).Contains(theme), dice, except, true);
                if (found != null) return found;
            }
            return Around(null, id => false, dice, except, false);
        }

        private static int Roll(Func<float> dice, int count) => Math.Max(0, Math.Min(count - 1, (int)(dice() * count)));
        private MoveFacts[] Moves(int[] build) => build.Select((index, step) => fits[step][index]).ToArray();

        /// <summary>Ideas that moves of at least two steps speak of.</summary>
        private List<Term> Themes()
        {
            var steps = new Dictionary<Term, HashSet<int>>();
            for (int i = 0; i < Steps; i++)
                foreach (MoveFacts m in fits[i])
                    foreach (Term t in Spoken(m.Id).Where(SuggestedWords.IsIdea))
                    {
                        if (!steps.TryGetValue(t, out HashSet<int> at)) steps[t] = at = new HashSet<int>();
                        at.Add(i);
                    }
            return MoveKeywords.Sorted(steps.Where(s => s.Value.Count > 1).Select(s => s.Key));
        }

        /// <summary>What a move's attribute and its style's bonus are about.</summary>
        private static IEnumerable<Term> Spoken(string id)
        {
            IEnumerable<Term> terms = Meaning(MoveTraits.Of(id)?.Text);
            BuildBonusRule rule = BuildBonuses.RuleFor(MoveIds.BossOf(id));
            if (rule != null) foreach (var (stat, _) in rule.PerMove) terms = terms.Concat(Meaning(SuggestedWords.WordOf(stat)));
            return terms;
        }

        /// <param name="strict">Only a build that is really about the theme will do; otherwise null.</param>
        private Suggestion Around(Term theme, Func<string, bool> uses, Func<float> dice, IReadOnlyList<string> except, bool strict)
        {
            float[][] extra = Array.ConvertAll(fits, f => f.Select(m => uses(m.Id) ? ThemeWorth : 0f).ToArray());
            var starts = new List<(int step, int index)>();
            for (int i = 0; i < Steps; i++) for (int a = 0; a < fits[i].Count; a++) if (theme == null || extra[i][a] > 0f) starts.Add((i, a));
            (int step, int index) start = starts[Roll(dice, starts.Count)];
            List<(float score, int[] build)> found = Search(start.step, start.index, extra, except);
            if (found.Count == 0) found = Search(-1, 0, extra, except);
            if (found.Count == 0) found = Search(-1, 0, extra, null);   // the only combo there is
            var weighed = new List<(float score, MoveFacts[] moves, BuildIdea idea)>();
            foreach (var f in found)
            {
                MoveFacts[] moves = Moves(f.build);
                float score = Score(moves);
                if (strict && score < typical * AboveTypical) continue;   // an idea is no use if the build is worse for it
                List<BuildIdea> ideas = Ideas(moves);
                BuildIdea about = ideas.Find(d => d.Term == theme);
                if (strict && (about == null || about.Strength < ideas[0].Strength * ClearIdea)) continue;
                float wanted = about != null ? Math.Min(MostThemed, about.Strength) : 0f;
                for (int s = 0; s < Steps; s++) wanted += extra[s][f.build[s]];
                weighed.Add((score + wanted, moves, about ?? ideas.FirstOrDefault()));
            }
            if (weighed.Count == 0) return null;
            weighed.Sort((x, y) => y.score.CompareTo(x.score));
            int good = weighed.Count(w => w.score >= weighed[0].score * GoodEnough);
            var chosen = weighed[Roll(dice, Math.Max(1, Math.Min(Choices, good)))];
            return new Suggestion { Moves = Array.ConvertAll(chosen.moves, m => m.Id), Score = Score(chosen.moves), Idea = chosen.idea };
        }

        /// <summary>The most promising builds by the pair table, best first. With a fixed step only those around that move.</summary>
        private List<(float score, int[] build)> Search(int fixedStep, int fixedIndex, float[][] extra, IReadOnlyList<string> except)
        {
            var top = new List<(float score, int[] build)>();
            var b = new int[Steps];
            void Next(int step, float sum)
            {
                if (step == Steps)
                {
                    if (top.Count == Shortlist && sum <= top[top.Count - 1].score) return;
                    if (except != null && Enumerable.Range(0, Steps).All(i => fits[i][b[i]].Id == except[i])) return;
                    int at = top.FindIndex(t => t.score < sum);
                    top.Insert(at < 0 ? top.Count : at, (sum, (int[])b.Clone()));
                    if (top.Count > Shortlist) top.RemoveAt(Shortlist);
                    return;
                }
                for (int i = 0; i < fits[step].Count; i++)
                {
                    if (step == fixedStep && i != fixedIndex) continue;
                    b[step] = i;
                    float gain = alone[step][i] * PowerShare + extra[step][i];
                    for (int k = 0; k < step; k++) gain += together[k, step][b[k], i];
                    Next(step + 1, sum + gain);
                }
            }
            Next(0, 0f);
            return top;
        }

        // ---------------------------------------------------------------- what it is about

        /// <summary>One thing that can be left out of a forecast.</summary>
        private sealed class Part
        {
            public int Bit, Step = -1, Moves;
            public BonusStat? Stat;
            public string Relic;
            /// <summary>Terms its text names, and with them those that follow from these.</summary>
            public List<Term> Names, Terms;
            /// <summary>What the build loses without it.</summary>
            public float Gives;
            public Part(string text) { Names = Named(text); Terms = Meaning(text); }
        }

        /// <summary>Every idea in a build, strongest first. A term counts when parts that speak of it really do something, best of all for each other.</summary>
        public List<BuildIdea> Ideas(IReadOnlyList<string> ids) => Ideas(Facts(ids));

        private List<BuildIdea> Ideas(MoveFacts[] build)
        {
            forecast.Load(build);
            float none = forecast.Rate(0), full = forecast.Rate(ComboForecast.All);
            List<Part> parts = Parts(build);
            foreach (Part p in parts) p.Gives = (full - Without(p.Bit)) / none;
            parts.RemoveAll(p => p.Gives < Tiny);
            var ideas = new List<BuildIdea>();
            foreach (Term term in MoveKeywords.Sorted(parts.SelectMany(p => p.Terms)).Where(SuggestedWords.IsIdea))
            {
                List<Part> with = parts.FindAll(p => p.Terms.Contains(term));
                var idea = new BuildIdea { Term = term };
                float pay = 0f, most = 0f;
                // A step of the combo is a place, not something a move spends: there parts only add up.
                foreach (Part taker in with.Where(p => p.Step >= 0 && term.Group != TermGroup.Combo && p.Names.Contains(term)))
                {
                    var givers = new List<Part>();
                    float sum = 0f;
                    foreach (Part giver in with)
                    {
                        if (giver == taker || giver.Step > taker.Step) continue;
                        // More together than one by one: that is what makes it a payoff.
                        float each = giver.Gives + taker.Gives - (full - Without(giver.Bit | taker.Bit)) / none;
                        if (each < Tiny || !Fills(term, giver, taker)) continue;
                        givers.Add(giver);
                        sum += each;
                    }
                    pay += sum;
                    if (sum <= most) continue;
                    most = sum;
                    idea.Payoff = taker.Step;
                    Give(idea, givers);
                }
                if (idea.Payoff < 0)
                {
                    // Nobody pays off, but several add up; three moves of one style are enough for its bonus.
                    if (with.Count < 2 && !with.Exists(p => p.Moves >= 3)) continue;
                    Give(idea, with);
                }
                idea.Strength = pay * 3f + with.Sum(p => p.Gives) * (idea.Payoff < 0 ? 0.35f : 0.5f);
                ideas.Add(idea);
            }
            ideas.Sort((x, y) => y.Strength.CompareTo(x.Strength));
            return ideas;
        }

        private static void Give(BuildIdea idea, List<Part> givers)
        {
            idea.Givers.Clear();
            idea.Givers.AddRange(givers.Where(p => p.Step >= 0).Select(p => p.Step));
            idea.Stat = givers.Find(p => p.Stat != null)?.Stat;
            idea.Relic = givers.Find(p => p.Relic != null)?.Relic;
        }

        /// <summary>For what a combo keeps count of: the giver really leaves more of it for the taker.</summary>
        private bool Fills(Term term, Part giver, Part taker)
        {
            if (!SuggestedWords.Meters.TryGetValue(term.Name, out ComboMeter meter)) return true;
            Without(giver.Bit);
            float without = forecast.Meter(meter, taker.Step);
            Without(0);
            return forecast.Meter(meter, taker.Step) > without + 0.0001f;
        }

        private List<Part> Parts(MoveFacts[] build)
        {
            var parts = new List<Part>();
            for (int i = 0; i < Steps; i++) parts.Add(new Part(MoveTraits.Of(build[i].Id)?.Text) { Bit = ComboForecast.Bit(i), Step = i });
            foreach (BuildBonusRule rule in BuildBonuses.Rules)
            {
                int moves = build.Count(m => m.Boss == rule.Boss);
                if (moves > 0) foreach (var (stat, _) in rule.PerMove) parts.Add(new Part(SuggestedWords.WordOf(stat)) { Bit = ComboForecast.StatBit(stat), Stat = stat, Moves = moves });
            }
            for (int i = 0; i < worn.Length && i < Relics.Slots; i++)
            {
                RelicDefinition relic = Relics.Find(worn[i]);
                if (relic != null) parts.Add(new Part(relic.Gain) { Bit = ComboForecast.Bit(ComboForecast.RelicPart + i), Relic = relic.Id });
            }
            return parts;
        }

        private static readonly List<Term> Nothing = new List<Term>();
        private static readonly Dictionary<string, (List<Term> names, List<Term> all)> Read = new Dictionary<string, (List<Term> names, List<Term> all)>();   // reading takes longer than forecasting

        private static List<Term> Named(string text) { Meaning(text); return string.IsNullOrEmpty(text) ? Nothing : Read[text].names; }

        /// <summary>The terms of a text, and those the glossary explains them with: Tempo is attack speed too.</summary>
        private static List<Term> Meaning(string text)
        {
            if (string.IsNullOrEmpty(text)) return Nothing;
            if (Read.TryGetValue(text, out var known)) return known.all;
            var names = new List<Term>();
            MoveKeywords.Add(names, text);
            var all = new List<Term>(names);
            foreach (Term t in names) if (t.Group != TermGroup.Combo) MoveKeywords.Add(all, t.Text);
            Read[text] = (names, all);
            return all;
        }

        // ---------------------------------------------------------------- what goes with it

        /// <summary>Of what he owns, something that fits the build: it speaks of the same things, or comes from whoever most moves come from.</summary>
        public string Company(Suggestion build, IReadOnlyList<GearFacts> owned, Func<float> dice)
        {
            if (owned.Count == 0) return null;
            List<BuildIdea> ideas = Ideas(build.Moves);
            float strongest = ideas.Count > 0 ? ideas[0].Strength : 1f;
            float[] fit = owned.Select(g => 0.4f + (Shares(build.Idea, g) ? 1f : 0f)   // what the build is about counts most
                + ideas.Where(d => Shares(d, g)).Sum(d => d.Strength / strongest) * 0.5f + build.Moves.Count(m => MoveIds.BossOf(m) == g.Boss) * 0.08f).ToArray();
            float most = fit.Max();
            List<int> good = Enumerable.Range(0, fit.Length).Where(i => fit[i] >= most * 0.7f).ToList();
            return owned[good[Roll(dice, good.Count)]].Id;
        }

        /// <summary>Whether a piece of gear speaks of the same thing.</summary>
        public static bool Shares(BuildIdea idea, GearFacts gear) => idea != null && Meaning(gear.Text).Contains(idea.Term);
    }
}
