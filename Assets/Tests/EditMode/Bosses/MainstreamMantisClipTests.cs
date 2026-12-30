using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>In act 5 the jacket is off and in act 7 the suit is gone. A clip without that form would put the jacket back on for a moment.</summary>
    public class MainstreamMantisClipTests
    {
        private static HashSet<string> Drawn()
        {
            string text = File.ReadAllText("Assets/Art/Characters/mantis/mantis.anims.json");
            return new HashSet<string>(System.Text.RegularExpressions.Regex.Matches(text, "\"name\"\\s*:\\s*\"([^\"]+)\"").Cast<System.Text.RegularExpressions.Match>().Select(m => m.Groups[1].Value));
        }

        private static IEnumerable<string> Asked(BossDefinition d, int act)
        {
            foreach (string always in new[] { "idle", "walk", "turn", "recover", "stagger", "phase" }) yield return always;
            if (act == MainstreamMantisBoss.MeetingAct) yield return "intro";
            if (act == MainstreamMantisBoss.FinaleAct) { yield return "defeat"; yield return "final_cut_leap"; yield return "final_cut_close"; }
            foreach (BossAttackDefinition a in d.attacks.Where(a => a.acts.Contains(act)))
            {
                if (a.id == MainstreamMantisBoss.NumberOne) { yield return "throne"; yield return "throne_hit"; yield return "throne_fall"; continue; }
                bool cover = MainstreamMantisBoss.IsCover(a.id) || a.id == MainstreamMantisBoss.Medley;
                if (a.id == MainstreamMantisBoss.Hook || a.id == MainstreamMantisBoss.LeafStrike) { yield return a.id; continue; }
                yield return "telegraph_" + (cover ? "cover" : a.id);
                yield return "attack_" + (cover ? "cover" : a.id);
            }
        }

        [Test]
        public void EveryClipAnActAsksForIsDrawnInTheFormOfThatAct([NUnit.Framework.Range(1, 7)] int act)
        {
            var d = ScriptableObject.CreateInstance<BossDefinition>();
            MainstreamMantisContent.Fill(d);
            HashSet<string> drawn = Drawn();
            string form = act == MainstreamMantisBoss.CoverAct ? "vest_" : act == MainstreamMantisBoss.FinaleAct ? "true_" : "";
            // Drawn once, because only this form uses them.
            bool Only(string clip) => drawn.Contains(clip) && !drawn.Contains("vest_" + clip) && !drawn.Contains("true_" + clip)
                && (clip.Contains("stolen_") || clip.Contains("swarm") || clip.Contains("final_cut"));
            foreach (string clip in Asked(d, act))
                Assert.IsTrue(drawn.Contains(form + clip) || form != "" && Only(clip), $"act {act}: {form}{clip}");
            Object.DestroyImmediate(d);
        }
    }
}
