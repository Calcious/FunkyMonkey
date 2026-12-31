using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>
    /// Sets import options and fills Resources/AudioLibrary from the rendered files. The file name is the id;
    /// a trailing _1, _2, _3 marks variations. Mixing values live in <see cref="Tune"/>, so rebuilding is safe.
    /// </summary>
    public static class AudioContentBuilder
    {
        public const string MusicFolder = "Assets/Audio/Music", SfxFolder = "Assets/Audio/Sfx";
        public const string LibraryPath = "Assets/Resources/AudioLibrary.asset";
        private static readonly Regex Variation = new Regex(@"_\d+$");

        [MenuItem("Funky Monkey/Content/Build Audio")]
        public static void Build()
        {
            AssetDatabase.Refresh();
            var byId = new SortedDictionary<string, List<AudioClip>>(StringComparer.Ordinal);
            foreach (string folder in new[] { MusicFolder, SfxFolder })
            {
                if (!Directory.Exists(folder)) { Debug.LogError("Missing " + folder + ". Render it with Tools/SoundForge."); continue; }
                foreach (string file in Directory.GetFiles(folder, "*.wav").OrderBy(f => f, StringComparer.Ordinal))
                {
                    string path = file.Replace('\\', '/'), name = Path.GetFileNameWithoutExtension(path);
                    ConfigureImport(path, name);
                    string id = name.StartsWith("sfx.remix.rap.freestyle", StringComparison.Ordinal) || Regex.IsMatch(name, @"^sfx\.(owl\.bell|pop\.(kick|cheer|parade_tile))_\d$") ? name : Variation.Replace(name, ""); // freestyle_2 and _3 are routines of their own
                    if (!byId.TryGetValue(id, out List<AudioClip> clips)) byId[id] = clips = new List<AudioClip>();
                    clips.Add(AssetDatabase.LoadAssetAtPath<AudioClip>(path));
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(LibraryPath));
            var library = AssetDatabase.LoadAssetAtPath<AudioLibrary>(LibraryPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<AudioLibrary>();
                AssetDatabase.CreateAsset(library, LibraryPath);
            }
            library.entries = byId.Select(p => Tune(p.Key, p.Value.ToArray())).ToList();
            library.Rebuild();
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
        }

        private static AudioEntry Tune(string id, AudioClip[] clips)
        {
            var e = new AudioEntry { id = id, clips = clips, volume = 0.9f, pitchVariation = 0.04f, maxSimultaneous = 3 };
            bool Is(string prefix) => id.StartsWith(prefix, StringComparison.Ordinal);
            void Set(float volume, float interval, int max, float pitch) { e.volume = volume; e.minInterval = interval; e.maxSimultaneous = max; e.pitchVariation = pitch; }

            // Music sits under combat; files are already matched in loudness.
            if (Is("music.")) { e.bus = AudioBus.Music; e.loop = id != "music.main.credits"; e.volume = id == "music.grunge.chorus" ? 0.5f : 0.6f; }   // that one is a single held note
            else if (Is("sting.")) { e.bus = AudioBus.Music; e.volume = 0.75f; }
            if (Is("music.") || Is("sting.")) { e.pitchVariation = 0f; e.maxSimultaneous = 1; e.minInterval = 0.5f; return e; }

            if (Is("sfx.ambience.")) { e.loop = true; e.pitchVariation = 0f; e.maxSimultaneous = 1; }
            else if (Is("sfx.intro.")) { e.pitchVariation = 0f; e.maxSimultaneous = 1; e.volume = id == "sfx.intro.crow" ? 0.8f : 0.9f; }
            else if (Is("sfx.travel."))
            {
                e.pitchVariation = 0f; e.maxSimultaneous = 1;
                e.loop = id.EndsWith(".fall") || id.EndsWith(".launch") || id.EndsWith(".train") || id.EndsWith(".water") || id.EndsWith(".float");
                if (e.loop) e.volume = id.EndsWith(".fall") || id.EndsWith(".water") ? 0.7f : 0.6f;
                else if (id.EndsWith(".arrow")) { e.volume = 0.7f; e.minInterval = 0.5f; }
            }
            else if (Is("sfx.ui.")) { e.pitchVariation = 0f; e.maxSimultaneous = 2; e.volume = 0.8f; }
            else if (Is("sfx.dialogue.")) { e.pitchVariation = 0.06f; e.maxSimultaneous = 2; e.volume = 0.8f; e.minInterval = 0.055f; }
            else if (Is("sfx.goat.") || Is("sfx.hawk.") || Is("sfx.crow.") || Is("sfx.dub.") || Is("sfx.rap.") || Is("sfx.punk.") || Is("sfx.owl.") || Is("sfx.pop.") || Is("sfx.mantis.")) { e.maxSimultaneous = 2; e.minInterval = 0.06f; e.pitchVariation = id.EndsWith(".telegraph") ? 0f : 0.03f; }
            else if (Is("sfx.player.footstep")) { e.pitchVariation = 0.08f; e.volume = 0.7f; }
            else if (Is("sfx.hand."))
            { // what flies stays soft; what lands is as loud as the sword
                if (id.EndsWith(".throw")) Set(0.75f, 0.1f, 2, 0.04f);
                else if (id.EndsWith(".hit") || id.EndsWith(".burst")) Set(0.9f, 0.04f, 3, 0.04f);
                else if (id == "sfx.hand.blocked" || id == "sfx.hand.dazed") Set(0.9f, 0.08f, 2, 0.03f);
                else Set(0.75f, 0.1f, 2, 0.03f);
            }
            else if (Is("sfx.gate.")) e.pitchVariation = 0f;
            else if (Is("sfx.tutorial.")) Set(0.8f, 0.1f, 2, 0f);
            else if (Is("sfx.dummy.thud")) Set(0.8f, 0.05f, 2, 0.05f);   // under every hit
            else if (Is("sfx.dummy.")) Set(0.8f, 0.3f, 1, 0.03f);
            else if (Is("sfx.shrine.")) Set(0.85f, 1f, 1, 0f);
            else if (Is("sfx.katana."))
            { // in tune with the song of the Shrine; the pitch follows the hand, so nothing is left to chance
                if (Is("sfx.katana.turn")) Set(0.8f, 0.07f, 2, 0f);
                else if (id == "sfx.katana.settle") Set(0.8f, 0.1f, 1, 0f);
                else if (id == "sfx.katana.refused") Set(0.8f, 0.2f, 1, 0f);
                else Set(0.8f, 0.1f, 1, 0f);
            }
            else if (Is("sfx.show.")) Set(id.EndsWith(".struck") ? 1f : 0.9f, 0f, 1, 0f);   // pieces of music, and nothing in the game is bigger than how they end
            else if (Is("sfx.finish."))
            {
                Set(0.9f, 0f, 2, 0f);   // in tune with each other
                if (id == "sfx.finish.rain") { e.loop = true; e.maxSimultaneous = 1; }
            }

            if (Is("sfx.mantis.cover_") && id.EndsWith(".impact")) Set(0.85f, 0.2f, 2, 0f);   // a volley is one blow, always at the same pitch
            else if (Is("sfx.mantis.stolen_") || Is("sfx.mantis.hook")) Set(0.9f, 0.06f, 2, 0f);   // they are a tune
            else if (Is("sfx.remix.mantis.") && !Is("sfx.remix.mantis.special")) Set(0.75f, 0.3f, 1, 0f);
            else if (Is("sfx.funky.true.")) Set(0.75f, 0.1f, 2, 0f);   // a tune: one note for every move
            else if (Is("sfx.pop.parade_tile_")) Set(0.7f, 0.08f, 2, 0f);   // a tune
            else if (Is("sfx.pop.parade_"))
            {
                if (id.EndsWith("_roll")) { Set(0.8f, 0f, 1, 0f); e.loop = true; }   // the course says how near it is
                else if (id.EndsWith("_dark")) Set(0.6f, 0.1f, 2, 0.03f);
                else if (id.EndsWith("_crumble")) Set(0.7f, 0.12f, 2, 0.04f);
                else Set(0.9f, 0.2f, 1, id.EndsWith("_land") ? 0.03f : 0f);
            }

            switch (id)
            {
                case "sfx.mantis.glint": Set(1f, 0.1f, 1, 0f); break;   // the one sound that must never be missed, and never changes
                case "sfx.mantis.applause": Set(0.7f, 1f, 1, 0f); break;   // the same clap every evening
                case "sfx.mantis.belt": Set(0.6f, 0f, 1, 0f); e.loop = true; break;
                case "sfx.mantis.act_change":
                case "sfx.mantis.defeat":
                case "sfx.mantis.record_break": Set(0.9f, 1f, 1, 0f); break;
                case "sfx.mantis.suit_tear":
                case "sfx.mantis.wings":
                case "sfx.mantis.final_cut.impact": Set(0.9f, 0.5f, 1, 0f); break;
                case "sfx.mantis.fine_print.impact":
                case "sfx.mantis.exclusive_deal.impact":
                case "sfx.mantis.claw": Set(0.9f, 0.1f, 2, 0.02f); break;   // three lines, three claws: one blow
                case "sfx.mantis.print_line":
                case "sfx.mantis.mark": Set(0.7f, 0.1f, 2, 0f); break;
                case "sfx.mantis.contract": Set(0.7f, 0.3f, 1, 0.03f); break;   // four sheets fall together
                case "sfx.mantis.record_flip": Set(0.8f, 0.3f, 1, 0f); break;
                case "sfx.mantis.bow": Set(0.7f, 0.5f, 1, 0f); break;
                case "sfx.mantis.press_warn": Set(0.85f, 0.1f, 2, 0f); break;
                case "sfx.mantis.press_slam": Set(0.85f, 0.05f, 3, 0f); break;   // three presses can be near, on different beats
                case "sfx.mantis.chart_up":
                case "sfx.mantis.chart_down": Set(0.7f, 0.15f, 2, 0f); break;
                case "sfx.mantis.crash": Set(0.75f, 0.15f, 2, 0.06f); break;
                case "sfx.tutorial.mallet_hit": Set(0.85f, 0.1f, 2, 0.04f); break;
                case "sfx.goat.skull": e.maxSimultaneous = 3; e.minInterval = 0.1f; e.volume = 0.7f; break;
                case "sfx.goat.infernal_solo.impact": e.maxSimultaneous = 1; e.minInterval = 1.2f; e.volume = 0.75f; break;
                case "sfx.goat.infernal_solo.telegraph": e.maxSimultaneous = 1; e.volume = 0.75f; break;
                case "sfx.goat.spike": e.maxSimultaneous = 3; e.minInterval = 0.07f; e.volume = 0.6f; e.pitchVariation = 0.05f; break;
                case "sfx.goat.wave": e.maxSimultaneous = 2; e.minInterval = 0.12f; e.volume = 0.65f; break;
                case "sfx.goat.meteor": e.maxSimultaneous = 3; e.minInterval = 0.1f; e.volume = 0.6f; e.pitchVariation = 0.05f; break;
                case "sfx.goat.pillar": e.maxSimultaneous = 2; e.minInterval = 0.12f; e.volume = 0.65f; break;
                case "sfx.goat.crash": e.maxSimultaneous = 2; e.minInterval = 0.15f; e.volume = 0.75f; e.pitchVariation = 0.06f; break;
                case "sfx.goat.stampede.impact":
                case "sfx.goat.stage_dive.impact": e.maxSimultaneous = 1; e.minInterval = 1f; break;
                case "sfx.goat.skull_riff.impact": e.maxSimultaneous = 1; e.minInterval = 0.8f; e.volume = 0.75f; break; // also sent by every skull
                case "sfx.crowd.cheer": e.maxSimultaneous = 1; e.minInterval = 1.5f; e.volume = 0.7f; break;
                case "sfx.ambience.crowd": e.volume = 0.5f; break;
                case "sfx.player.evade": e.maxSimultaneous = 1; e.minInterval = 0.25f; e.pitchVariation = 0f; break;
                case "sfx.player.swing_light":
                case "sfx.player.swing_heavy": e.minInterval = 0.05f; e.volume = 0.75f; break;
                // The riff must stay in tune, so no pitch variation. The interval is longer than a move's hits: one play covers all of them.
                case "sfx.remix.goat.horn_rush":
                case "sfx.remix.goat.iron_cleave":
                case "sfx.remix.goat.forge_hammer": e.maxSimultaneous = 1; e.minInterval = 0.3f; e.volume = 0.75f; e.pitchVariation = 0f; break;
                case "sfx.remix.goat.steel_tempest": e.maxSimultaneous = 1; e.minInterval = 0.7f; e.volume = 0.75f; e.pitchVariation = 0f; break;
                case "sfx.remix.goat.apocalypse": e.maxSimultaneous = 1; e.minInterval = 0.7f; e.volume = 0.8f; e.pitchVariation = 0f; break;
                case "sfx.remix.goat.iron_guard": e.maxSimultaneous = 1; e.volume = 0.8f; e.pitchVariation = 0f; break;
                case "sfx.remix.goat.iron_guard_hit": e.maxSimultaneous = 2; e.minInterval = 0.1f; e.pitchVariation = 0.03f; break;
                case "sfx.hawk.bolt": Set(0.55f, 0.05f, 4, 0f); break;   // in tune
                case "sfx.hawk.beam": Set(0.6f, 1.5f, 1, 0f); break;
                case "sfx.hawk.thunder": Set(0.65f, 0.12f, 2, 0.05f); break;
                case "sfx.hawk.ripple": Set(0.6f, 0.12f, 2, 0.03f); break;
                case "sfx.hawk.strafe": Set(0.7f, 0.3f, 1, 0.03f); break;
                case "sfx.hawk.crash": Set(0.75f, 0.15f, 2, 0.06f); break;
                case "sfx.hawk.neon_grid.impact": Set(0.6f, 0.25f, 2, 0f); break;
                case "sfx.hawk.afterimage_array.impact": Set(0.8f, 0.1f, 3, 0.03f); break;
                case "sfx.hawk.arpeggio.impact": Set(0.8f, 0.5f, 1, 0f); break;
                case "sfx.hawk.final_transmission.impact":
                case "sfx.hawk.thunder_chord.impact": Set(0.8f, 1f, 1, 0f); break;
                case "sfx.hawk.act_change":
                case "sfx.hawk.defeat": Set(0.9f, 1f, 1, 0f); break;
                case "sfx.crow.bleeding_chorus.telegraph": Set(0.8f, 12f, 1, 0f); break;   // the color drains once
                case "sfx.crow.bleeding_chorus.impact": Set(0.55f, 2f, 1, 0f); break;
                case "sfx.crow.feedback.impact":
                case "sfx.crow.broken_chord.impact": Set(0.85f, 0.5f, 1, 0f); break;
                case "sfx.crow.last_encore.impact": Set(0.85f, 1f, 1, 0f); break;
                case "sfx.crow.act_change":
                case "sfx.crow.defeat": Set(0.9f, 1f, 1, 0f); break;
                case "sfx.crow.echo": Set(0.75f, 0.12f, 3, 0f); break;
                case "sfx.crow.absorb": Set(0.8f, 0.08f, 2, 0f); break;
                case "sfx.crow.wave": Set(0.8f, 0.12f, 2, 0f); break;
                case "sfx.crow.bird": Set(0.55f, 0.1f, 3, 0.06f); break;
                case "sfx.crow.surge": Set(0.7f, 0.5f, 1, 0.03f); break;
                case "sfx.crow.girder": Set(0.7f, 0.15f, 3, 0.05f); break;
                case "sfx.crow.crash": Set(0.75f, 0.15f, 2, 0.06f); break;
                case "sfx.dub.wub_display.telegraph": Set(0.8f, 12f, 1, 0f); break;   // the lights go out once
                case "sfx.dub.wub_display.impact": Set(0.6f, 2f, 1, 0f); break;
                case "sfx.dub.the_drop.impact": Set(0.85f, 2f, 1, 0f); break;
                case "sfx.dub.act_change":
                case "sfx.dub.defeat": Set(0.9f, 1f, 1, 0f); break;
                case "sfx.dub.bolt": Set(0.7f, 0.1f, 2, 0.03f); break;   // five feathers leave as one
                case "sfx.dub.bartall": Set(0.6f, 0.09f, 3, 0f); break;
                case "sfx.dub.barlow": Set(0.6f, 0.12f, 2, 0f); break;
                case "sfx.dub.echo": Set(0.75f, 0.12f, 3, 0f); break;
                case "sfx.dub.wave": Set(0.75f, 0.12f, 2, 0f); break;
                case "sfx.dub.girder": Set(0.65f, 0.15f, 3, 0.04f); break;
                case "sfx.dub.ring": Set(0.8f, 0.2f, 2, 0f); break;
                case "sfx.dub.gleam": Set(1f, 0.3f, 1, 0f); break;
                case "sfx.dub.pad": Set(0.8f, 0.2f, 2, 0f); break;
                case "sfx.dub.crash": Set(0.75f, 0.15f, 2, 0.06f); break;
                case "sfx.remix.dub.earthshaker":
                case "sfx.remix.dub.bass_leap":
                case "sfx.remix.dub.bass_leap_land": Set(0.8f, 0.3f, 1, 0f); break;
                case "sfx.remix.dub.subwoofer_swing":
                case "sfx.remix.dub.wub_wub_waltz":
                case "sfx.remix.dub.resonance_spin": Set(0.75f, 0.6f, 1, 0f); break;
                case "sfx.remix.dub.bass_drop": Set(0.75f, 0.9f, 1, 0f); break;
                case "sfx.player.showtime": Set(0.45f, 0.3f, 1, 0f); break;
                case "sfx.player.showtime_full":
                case "sfx.player.showtime_lost": Set(0.7f, 0.5f, 1, 0f); break;
                case "sfx.player.echo": Set(0.7f, 0.3f, 1, 0f); break;
                case "sfx.boss.stagger_break": Set(1f, 0.5f, 1, 0f); break;
                case "sfx.boss.stagger_ready": Set(0.6f, 1f, 1, 0f); break;
                case "sfx.rap.mic_drop.telegraph": Set(0.85f, 1.5f, 1, 0f); break;
                case "sfx.rap.mic_drop.impact": Set(0.8f, 1f, 1, 0f); break;
                case "sfx.rap.flow_state.impact":
                case "sfx.rap.headspin.impact":
                case "sfx.rap.last_train.impact":
                case "sfx.rap.spit_bars.impact":
                case "sfx.rap.tag_wall.impact": Set(0.8f, 1f, 1, 0f); break;   // one file for the whole attack
                case "sfx.rap.final_verse.telegraph": Set(0.85f, 1f, 1, 0f); break;
                case "sfx.rap.final_verse.impact": Set(0.85f, 0.25f, 2, 0f); break;
                case "sfx.rap.act_change":
                case "sfx.rap.defeat": Set(0.9f, 1f, 1, 0f); break;
                case "sfx.rap.word": Set(0.75f, 0.1f, 2, 0.03f); break;
                case "sfx.rap.wave": Set(0.75f, 0.12f, 2, 0f); break;
                case "sfx.rap.vinyl": Set(0.65f, 0.12f, 2, 0f); break;
                case "sfx.rap.scratchback": Set(0.85f, 0.12f, 2, 0f); break;
                case "sfx.rap.ring": Set(0.75f, 0.09f, 3, 0f); break;
                case "sfx.rap.pillar": Set(0.85f, 0.15f, 2, 0.03f); break;
                case "sfx.rap.lane": Set(0.85f, 1f, 1, 0f); break;
                case "sfx.rap.signal": Set(0.75f, 0.2f, 2, 0.03f); break;
                case "sfx.rap.signal_warn": Set(0.95f, 0.3f, 1, 0f); break;
                case "sfx.rap.guard": Set(0.75f, 0.12f, 2, 0f); break;
                case "sfx.rap.crash": Set(0.75f, 0.15f, 2, 0.06f); break;
                case "sfx.remix.rap.mic_check":
                case "sfx.remix.rap.flow_state": Set(0.75f, 0.3f, 1, 0f); break;
                case "sfx.remix.rap.bar_breaker":
                case "sfx.remix.rap.freestyle":
                case "sfx.remix.rap.freestyle_2":
                case "sfx.remix.rap.freestyle_3": Set(0.75f, 0.6f, 1, 0f); break;
                case "sfx.remix.rap.final_verse": Set(0.8f, 0.7f, 1, 0f); break;
                case "sfx.remix.rap.parry": Set(0.7f, 0.15f, 1, 0f); break;
                case "sfx.remix.rap.parry_hit": Set(1f, 0.1f, 2, 0f); break;   // the proudest sound he owns
                case "sfx.player.word_return": Set(1f, 0.08f, 2, 0f); break;
                case "sfx.ambience.train":
                case "sfx.ambience.sewer": e.volume = 0.6f; break;
                case "sfx.punk.anarchy.impact": Set(0.85f, 3f, 1, 0f); break;   // one file for all five blows
                case "sfx.punk.lid_toss.impact":
                case "sfx.punk.cherry_bomb.impact":
                case "sfx.punk.anarchy_crash.impact":
                case "sfx.punk.billboard.impact":
                case "sfx.punk.bottle_storm.impact":
                case "sfx.punk.hide_and_seek.impact": Set(0.8f, 1f, 1, 0f); break;
                case "sfx.owl.last_song.impact":
                case "sfx.owl.silent_hunt.impact":
                case "sfx.owl.candles_out.impact":
                case "sfx.owl.bleeding_moon.impact":
                case "sfx.owl.quill_rain.impact":
                case "sfx.owl.moonlit_lament.impact":
                case "sfx.owl.moths.impact": Set(0.8f, 1f, 1, 0f); break;
                case "sfx.owl.glint": Set(1f, 0.1f, 1, 0f); break;   // the one sound that must never be missed
                case "sfx.owl.hold": Set(0.8f, 0.2f, 1, 0f); break;
                case "sfx.owl.bell_1":
                case "sfx.owl.bell_2":
                case "sfx.owl.bell_3":
                case "sfx.owl.bell_break": Set(1f, 0.3f, 2, 0f); break;
                case "sfx.owl.quill":
                case "sfx.owl.moth":
                case "sfx.owl.moth_die":
                case "sfx.owl.candle": Set(0.55f, 0.06f, 3, 0.05f); break;
                case "sfx.owl.eyes": Set(0.9f, 0.3f, 1, 0f); break;
                case "sfx.owl.glide": Set(0.8f, 0.3f, 1, 0f); break;
                case "sfx.remix.owl.shadow_glide": Set(0.75f, 0.3f, 1, 0f); break;
                case "sfx.ambience.roof_rain":
                case "sfx.ambience.belfry": e.volume = 0.6f; break;
                case "sfx.owl.ghost":
                case "sfx.owl.dark":
                case "sfx.owl.cut_h":
                case "sfx.owl.cut_v": Set(0.85f, 0.08f, 2, 0f); break;
                case "sfx.owl.bridge_collapse": Set(0.75f, 0f, 1, 0f); e.loop = true; break;
                case "sfx.owl.bridge_crumble": Set(0.75f, 0.12f, 2, 0.05f); break;
                case "sfx.pop.star_spin.impact":
                case "sfx.pop.starlight_cascade.impact":
                case "sfx.pop.searchlights.impact":
                case "sfx.pop.paparazzi.impact":
                case "sfx.pop.copycat.impact": Set(0.8f, 0.4f, 1, 0f); break;
                case "sfx.pop.supernova_finale.impact":
                case "sfx.pop.perch_down":
                case "sfx.pop.floor_out": Set(0.95f, 1f, 1, 0f); break;
                case "sfx.pop.kick_1":
                case "sfx.pop.kick_2":
                case "sfx.pop.kick_3": Set(0.9f, 0.05f, 2, 0f); break;
                case "sfx.pop.cheer_1":
                case "sfx.pop.cheer_2":
                case "sfx.pop.cheer_3":
                case "sfx.pop.cheer_4":
                case "sfx.pop.cheer_5":
                case "sfx.pop.cheer_6": Set(0.9f, 0.5f, 1, 0f); break;
                case "sfx.pop.star":        // eight at once are one handful
                case "sfx.pop.cascade": Set(0.85f, 0.1f, 2, 0f); break;
                case "sfx.pop.star_burst": Set(0.8f, 0.08f, 2, 0.03f); break;
                case "sfx.pop.ray": Set(0.8f, 0.06f, 3, 0f); break;
                case "sfx.pop.nova_ray": Set(0.85f, 0.1f, 2, 0f); break;
                case "sfx.pop.beam": Set(0.75f, 1f, 1, 0f); break;
                case "sfx.pop.nova_mark":
                case "sfx.pop.slow":
                case "sfx.pop.spotlight_on": Set(0.85f, 0.5f, 1, 0f); break;
                case "sfx.pop.floorstar": Set(0.7f, 0.12f, 2, 0f); break;
                case "sfx.pop.panel":
                case "sfx.pop.step":
                case "sfx.pop.spin_high":
                case "sfx.pop.spin_low":
                case "sfx.pop.camera_warn": Set(0.95f, 0.1f, 2, 0f); break;   // these tell the player where to go, or not to
                case "sfx.pop.platform_on":
                case "sfx.pop.platform_off": Set(0.6f, 0.2f, 1, 0f); break;
                case "sfx.pop.crash": Set(0.75f, 0.15f, 2, 0.06f); break;
                case "sfx.remix.pop.spotlight_step":
                case "sfx.remix.pop.tech_spotlight_step": Set(0.75f, 0.3f, 1, 0f); break;
                case "sfx.remix.pop.flash_dance":
                case "sfx.remix.pop.glitter_burst":
                case "sfx.remix.pop.star_spin":
                case "sfx.remix.pop.supernova_finale": Set(0.8f, 0.5f, 1, 0f); break;
                case "sfx.ambience.studio":
                case "sfx.ambience.club": e.volume = 0.6f; break;
                case "sfx.pop.act_change":
                case "sfx.pop.defeat":
                case "sfx.owl.act_change":
                case "sfx.owl.defeat":
                case "sfx.punk.blowout":
                case "sfx.punk.act_change":
                case "sfx.punk.defeat": Set(0.9f, 1f, 1, 0f); break;
                case "sfx.punk.grenade":
                case "sfx.punk.billboard": Set(0.9f, 0.5f, 1, 0f); break;
                case "sfx.punk.blast": Set(0.8f, 0.08f, 3, 0.05f); break;
                case "sfx.punk.fuse": Set(0.55f, 0.3f, 1, 0.03f); break;
                case "sfx.punk.scrap":
                case "sfx.punk.bottle": Set(0.55f, 0.06f, 3, 0.06f); break;
                case "sfx.punk.lid": Set(0.7f, 0.5f, 1, 0f); break;
                case "sfx.punk.clang": Set(0.85f, 0.1f, 2, 0.03f); break;
                case "sfx.punk.pipe_warn_low":
                case "sfx.punk.pipe_warn_high": Set(1f, 0.3f, 1, 0f); break;
                case "sfx.punk.geyser_warn":
                case "sfx.punk.geyser": Set(0.7f, 0.2f, 1, 0.03f); break;
                case "sfx.punk.steal":
                case "sfx.player.flask_back": Set(0.95f, 0.3f, 1, 0f); break;
                case "sfx.punk.crash": Set(0.75f, 0.15f, 2, 0.06f); break;
                case "sfx.remix.punk.cheap_shot":
                case "sfx.remix.punk.gnaw": Set(0.75f, 0.3f, 1, 0f); break;
                case "sfx.remix.punk.dumpster_dive":
                case "sfx.remix.punk.street_riot":
                case "sfx.remix.owl.silent_wing":
                case "sfx.remix.owl.falling_feather":
                case "sfx.remix.owl.moonlit_lament":
                case "sfx.remix.owl.midnight_waltz":
                case "sfx.remix.owl.final_goodbye":
                case "sfx.remix.punk.anarchy": Set(0.8f, 0.6f, 1, 0f); break;
                case "sfx.remix.funky.special":
                case "sfx.remix.funky.special_hit":
                case "sfx.remix.goat.special":
                case "sfx.remix.hawk.special":
                case "sfx.remix.crow.special":
                case "sfx.remix.dub.special":
                case "sfx.remix.rap.special":
                case "sfx.remix.punk.special":
                case "sfx.remix.goat.special_hit":
                case "sfx.remix.hawk.special_hit":
                case "sfx.remix.crow.special_hit":
                case "sfx.remix.dub.special_hit":
                case "sfx.remix.rap.special_hit":
                case "sfx.remix.pop.special":
                case "sfx.remix.pop.special_hit":
                case "sfx.remix.mantis.special":
                case "sfx.remix.mantis.special_hit":
                case "sfx.remix.owl.special":
                case "sfx.remix.owl.special_hit":
                case "sfx.remix.punk.special_hit": Set(1f, 0.5f, 1, 0f); break;   // the pitch must not move the impact
                case "sfx.player.remix_ready":
                case "sfx.player.staggered":
                case "sfx.player.refrain": Set(0.85f, 0.4f, 1, 0f); break;
                case "sfx.player.remix_denied":
                case "sfx.player.tech_ready": Set(0.7f, 0.2f, 1, 0f); break;
                case "sfx.player.volume": Set(0.6f, 0.06f, 2, 0.05f); break;
                case "sfx.player.discord": Set(0.7f, 0.5f, 1, 0f); break;
                case "sfx.remix.punk.scurry": Set(0.7f, 0.08f, 3, 0.05f); break;
                case "sfx.remix.crow.rust_cut":
                case "sfx.remix.crow.shoulder_rush": Set(0.75f, 0.3f, 1, 0f); break;
                case "sfx.remix.crow.feedback":
                case "sfx.remix.crow.broken_chord": Set(0.75f, 0.6f, 1, 0f); break;
                case "sfx.remix.crow.meltdown":
                case "sfx.remix.crow.last_encore": Set(0.75f, 0.8f, 1, 0f); break;
                case "sfx.remix.hawk.laser_draw":
                case "sfx.remix.hawk.phase_shift": Set(0.75f, 0.3f, 1, 0f); break;
                case "sfx.remix.hawk.neon_cross":
                case "sfx.remix.hawk.afterimage_array": Set(0.75f, 0.5f, 1, 0f); break;
                case "sfx.remix.hawk.prism_spiral":
                case "sfx.remix.hawk.final_transmission": Set(0.75f, 0.8f, 1, 0f); break;
                case "sfx.player.critical": Set(0.8f, 0.12f, 2, 0f); break;
                case "sfx.player.relic": Set(0.85f, 0.5f, 1, 0f); break;
                case "sfx.player.iron_guard_release": Set(0.9f, 0.5f, 1, 0f); break;
                case "sfx.hawk.hologram.impact":
                case "sfx.crow.static.impact":
                case "sfx.dub.plume_halo.impact":
                case "sfx.rap.double_time.impact":
                case "sfx.goat.wall_of_death.impact": Set(0.85f, 1f, 1, 0f); break;   // one file for the whole attack
                case "sfx.goat.absorb": Set(0.8f, 0.2f, 2, 0.04f); break;
                case "sfx.goat.hammer_answer": Set(0.75f, 0.3f, 1, 0.03f); break;
                case "sfx.punk.smoke": Set(0.85f, 1f, 1, 0f); break;   // the cloud and both trails appear together
                case "sfx.hand.cowbell.bounce": Set(0.75f, 0.1f, 2, 0.015f); break;
                case "sfx.hand.cowbell.hit": Set(0.9f, 0.05f, 3, 0.015f); break;   // it is always the same bell
                case "sfx.hand.guitar_pick.hit":
                case "sfx.hand.guitar_pick.burst": Set(0.9f, 0.05f, 3, 0f); break;   // in tune; three can stick at once
                case "sfx.hand.mirror_ball.burst": Set(0.8f, 0.2f, 1, 0f); break;
                case "sfx.hand.cherry_bomb.burst": Set(0.9f, 0.08f, 2, 0.05f); break;
                case "sfx.hand.raven_quill.burst": Set(0.75f, 0.1f, 2, 0.03f); break;   // it has made up its mind, but nothing has landed
                case "sfx.hand.charge": Set(0.6f, 0.1f, 1, 0.04f); break;
                case "sfx.hand.denied": Set(0.7f, 0.15f, 1, 0.03f); break;
                case "sfx.player.wall_grab": Set(0.8f, 0.12f, 1, 0.05f); break;
                case "sfx.player.wall_slide": Set(0.6f, 0.15f, 3, 0.06f); break;   // the interval makes the swells overlap by half
                case "sfx.player.wall_jump": Set(0.8f, 0.1f, 1, 0.04f); break;
                case "sfx.boss.grown": Set(0.8f, 2f, 1, 0f); break;
                case "sfx.boss.echoed": Set(0.9f, 0.3f, 1, 0f); break;
                case "sfx.ambience.sea":
                case "sfx.ambience.rain": e.volume = 0.6f; break;
                case "sfx.player.flask_regained": e.maxSimultaneous = 1; e.minInterval = 0.5f; e.pitchVariation = 0f; break;
            }
            return e;
        }

        private static void ConfigureImport(string path, string id)
        {
            var importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer == null) return;
            bool music = id.StartsWith("music."), longSound = music || id.StartsWith("sting.") || id.StartsWith("sfx.ambience.") || id.StartsWith("sfx.travel.") && !id.EndsWith(".arrow") || id.StartsWith("sfx.intro.");
            AudioImporterSampleSettings s = importer.defaultSampleSettings;
            s.loadType = music ? AudioClipLoadType.Streaming : longSound ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = longSound ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
            s.quality = 0.7f;
            s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
            s.preloadAudioData = !music;

            AudioImporterSampleSettings old = importer.defaultSampleSettings;
            bool same = old.loadType == s.loadType && old.compressionFormat == s.compressionFormat && Mathf.Approximately(old.quality, s.quality)
                && old.sampleRateSetting == s.sampleRateSetting && old.preloadAudioData == s.preloadAudioData;
            if (same && !importer.forceToMono && importer.loadInBackground == music) return;
            importer.defaultSampleSettings = s;
            importer.forceToMono = false;
            importer.loadInBackground = music;
            importer.SaveAndReimport();
        }
    }
}
