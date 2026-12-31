using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Plays everything. Creates itself before the first scene, survives scene loads, and runs on
    /// unscaled time so it keeps working through hitstop and pause. Unknown ids are silent.
    /// </summary>
    [DefaultExecutionOrder(-500)]
    public class AudioDirector : MonoBehaviour
    {
        private const int VoiceCount = 24;
        private const float SettingsPollSeconds = 0.5f;

        private class Voice
        {
            public AudioSource Source;
            public AudioEntry Entry;
            public float StartedAt, Gain = 1f, FadeSpeed;   // share of the gain lost per second, for one that is on its way out
            public double BusyUntil; // covers delayed starts, which report isPlaying straight away or not per platform
            public bool Busy => Entry != null && (Source.isPlaying || Time.unscaledTimeAsDouble < BusyUntil);
        }

        /// <summary>A looping source that fades toward a level. Two of these make a crossfade.</summary>
        private class Deck
        {
            public AudioSource Source;
            public AudioEntry Entry;
            public float Level, Target, Speed;

            public void Tick(float dt, float gain)
            {
                if (Entry == null) return;
                Level = Mathf.MoveTowards(Level, Target, Speed * dt);
                Source.volume = Entry.volume * Level * gain;
                if (Level <= 0f && Target <= 0f) Clear();
            }

            public void FadeTo(float target, float seconds)
            {
                Target = target;
                Speed = seconds <= 0f ? 1000f : 1f / seconds;
            }

            public void Clear()
            {
                Source.Stop();
                Source.clip = null;
                Entry = null;
                Level = Target = 0f;
            }
        }

        public static AudioDirector Instance { get; private set; }

        public AudioLibrary Library => library;
        public string CurrentMusic => decks != null && decks[active].Entry != null && decks[active].Target > 0f ? decks[active].Entry.id : null;

        private AudioLibrary library;
        private readonly List<Voice> voices = new List<Voice>();
        private readonly Dictionary<string, float> lastPlayed = new Dictionary<string, float>();
        private readonly Dictionary<string, int> lastClip = new Dictionary<string, int>();
        private Deck[] decks;
        private Deck ambience;
        private string queuedAmbience;
        private string leveled;                      // the ambience that comes nearer and goes away, and how near it is
        private float nearWanted = 1f, near = 1f;
        private int active;
        private float master, music, sfx, nextPoll;
        private bool prefsDirty;
        private float duckDepth, duckHold, duckRelease, duck = 1f;
        private float back = 1f, backWanted = 1f, backSpeed = 1f;   // the band behind a performance, for as long as that takes
        private MasterCeiling ceiling;

        /// <summary>Every one-shot that really starts, with its id. For tests and tools.</summary>
        public static event System.Action<string> Played;

        // ---------------------------------------------------------------- lifetime

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { Instance = null; Played = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null) return;
            var found = Resources.Load<AudioLibrary>(AudioLibrary.ResourcePath);
            if (found == null)
            {
                Debug.LogWarning("AudioDirector: Resources/AudioLibrary is missing, the game will be silent. Run Funky Monkey > Content > Build Audio.");
                return;
            }
            var go = new GameObject("AudioDirector");
            DontDestroyOnLoad(go);
            go.AddComponent<AudioDirector>().Init(found);
            go.AddComponent<AudioEventRouter>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            decks = new[] { NewDeck("Music A", 0), NewDeck("Music B", 0) };
            ambience = NewDeck("Ambience", 32);
            ambience.Source.ignoreListenerPause = false;
            for (int i = 0; i < VoiceCount; i++) voices.Add(new Voice { Source = NewSource("Voice " + i, 128) });
            ReadSettings();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>Uses a specific library. The bootstrap calls this with the one in Resources.</summary>
        public void Init(AudioLibrary value) => library = value;

        private AudioSource NewSource(string sourceName, int priority)
        {
            var child = new GameObject(sourceName);
            child.transform.SetParent(transform, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.priority = priority;
            return source;
        }

        private Deck NewDeck(string sourceName, int priority)
        {
            var deck = new Deck { Source = NewSource(sourceName, priority) };
            deck.Source.loop = true;
            deck.Source.ignoreListenerPause = true;
            return deck;
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (Time.unscaledTime >= nextPoll)
            {
                nextPoll = Time.unscaledTime + SettingsPollSeconds;
                ReadSettings(); // the original options menu writes PlayerPrefs directly
                if (prefsDirty) PlayerPrefs.Save();
                prefsDirty = false;
                GuardOutput();
            }

            if (duckHold > 0f) { duckHold -= dt; duck = Mathf.MoveTowards(duck, duckDepth, dt / 0.03f); }
            else duck = Mathf.MoveTowards(duck, 1f, dt * (1f - duckDepth) / Mathf.Max(0.05f, duckRelease));

            back = Mathf.MoveTowards(back, backWanted, dt * backSpeed);
            foreach (Deck d in decks) d.Tick(dt, master * music * duck * back);
            near = Mathf.MoveTowards(near, nearWanted, dt * 2.5f);
            ambience.Tick(dt, master * sfx * (ambience.Entry != null && ambience.Entry.id == leveled ? near : 1f));
            if (ambience.Entry == null && queuedAmbience != null) StartAmbience(queuedAmbience, 1f);

            float bus = master * sfx;
            foreach (Voice v in voices)
            {
                if (v.Entry == null) continue;
                if (v.FadeSpeed > 0f && (v.Gain -= v.FadeSpeed * dt) <= 0f) { v.Source.Stop(); v.Entry = null; continue; }
                if (v.Busy) v.Source.volume = v.Entry.volume * v.Gain * (v.Entry.bus == AudioBus.Music ? master * music : bus);
                else v.Entry = null;
            }
        }

        // ---------------------------------------------------------------- one-shots

        /// <summary>Plays a sound effect or stinger from anywhere. Safe when audio is not running.</summary>
        public static void Play(string id, float delay = 0f)
        {
            if (Instance != null) Instance.PlayOneShot(id, delay);
        }

        /// <param name="gain">Share of its usual loudness, for something far away.</param>
        /// <param name="pitch">1 is as recorded.</param>
        public bool PlayOneShot(string id, float delay = 0f, float gain = 1f, float pitch = 1f)
        {
            if (library == null || !library.TryGet(id, out AudioEntry e) || e.clips == null || e.clips.Length == 0) return false;
            float now = Time.unscaledTime;
            if (lastPlayed.TryGetValue(id, out float last) && now - last < e.minInterval) return false;

            Voice voice = Allocate(e);
            AudioClip clip = NextClip(e);
            if (clip == null) return false;
            lastPlayed[id] = now;

            AudioSource s = voice.Source;
            s.Stop();
            s.clip = clip;
            s.pitch = pitch + Random.Range(-e.pitchVariation, e.pitchVariation);
            voice.Gain = Mathf.Clamp01(gain);
            voice.FadeSpeed = 0f;
            s.volume = e.volume * voice.Gain * master * (e.bus == AudioBus.Music ? music : sfx);
            s.ignoreListenerPause = e.bus == AudioBus.Music || id.StartsWith("sfx.ui.", System.StringComparison.Ordinal);
            voice.Entry = e;
            voice.StartedAt = now;
            voice.BusyUntil = Time.unscaledTimeAsDouble + delay + 0.05;
            if (delay > 0f) s.PlayDelayed(delay);
            else s.Play();
            Played?.Invoke(id);
            return true;
        }

        /// <summary>Oldest voice of the same sound when at its limit, else a free voice, else the oldest effect.</summary>
        private Voice Allocate(AudioEntry e)
        {
            Voice free = null, oldestSame = null, oldest = null;
            int same = 0;
            foreach (Voice v in voices)
            {
                if (!v.Busy) { v.Entry = null; if (free == null) free = v; continue; }
                if (v.Entry == e)
                {
                    same++;
                    if (oldestSame == null || v.StartedAt < oldestSame.StartedAt) oldestSame = v;
                }
                if (v.Entry.bus != AudioBus.Music && (oldest == null || v.StartedAt < oldest.StartedAt)) oldest = v;
            }
            if (same >= e.maxSimultaneous) return oldestSame;
            return free ?? oldest ?? voices[0];
        }

        private AudioClip NextClip(AudioEntry e)
        {
            int count = e.clips.Length, pick = Random.Range(0, count);
            if (count > 1 && lastClip.TryGetValue(e.id, out int previous) && pick == previous) pick = (pick + 1 + Random.Range(0, count - 1)) % count;
            lastClip[e.id] = pick;
            return e.clips[pick];
        }

        /// <summary>Lets every one-shot whose id begins like this die away, stingers included.</summary>
        public void FadeOut(string prefix, float seconds)
        {
            foreach (Voice v in voices)
                if (v.Entry != null && v.Entry.id.StartsWith(prefix, System.StringComparison.Ordinal)) v.FadeSpeed = Mathf.Max(v.FadeSpeed, v.Gain / Mathf.Max(0.01f, seconds));
        }

        public void StopAllEffects()
        {
            foreach (Voice v in voices)
            {
                if (v.Entry == null || v.Entry.bus == AudioBus.Music) continue;
                v.Source.Stop();
                v.Entry = null;
            }
        }

        // ---------------------------------------------------------------- music and ambience

        /// <summary>Crossfades to a track, which loops unless the library says otherwise. Asking for the track already playing does nothing.</summary>
        public bool PlayMusic(string id, float fadeSeconds = 1f)
        {
            if (library == null || !library.TryGet(id, out AudioEntry e) || e.clips == null || e.clips.Length == 0 || e.clips[0] == null) return false;
            SilenceLegacyMusic();
            if (CurrentMusic == id && (e.loop || decks[active].Source.isPlaying)) return true;

            Deck current = decks[active], other = decks[1 - active];
            if (other.Entry == e && e.loop)
            { // still fading out: bring it back where it was
                active = 1 - active;
                current.FadeTo(0f, fadeSeconds);
                other.FadeTo(1f, fadeSeconds);
                return true;
            }
            current.FadeTo(0f, fadeSeconds);
            active = 1 - active;
            other.Clear();
            other.Entry = e;
            other.Source.clip = e.clips[0];
            other.Source.loop = e.loop;   // the credits end
            other.Source.volume = 0f;
            other.FadeTo(1f, fadeSeconds);
            other.Source.Play();
            return true;
        }

        /// <summary>Position in the current track. Negative when nothing plays.</summary>
        public float MusicSeconds => decks != null && decks[active].Entry != null && decks[active].Source.isPlaying ? decks[active].Source.time : -1f;

        /// <summary>Stops the current track where it is and lets it go on from there. An ordinary pause leaves the music running.</summary>
        public void HoldMusic(bool on)
        {
            if (decks[active].Entry == null) return;
            if (on) decks[active].Source.Pause(); else decks[active].Source.UnPause();
        }

        public void StopMusic(float fadeSeconds = 1f)
        {
            foreach (Deck d in decks) d.FadeTo(0f, fadeSeconds);
        }

        /// <summary>Loudness of one background loop, 0 to 1, for something that comes nearer. It follows softly and counts for this loop only.</summary>
        public void SetAmbienceLevel(string id, float level)
        {
            nearWanted = Mathf.Clamp01(level);
            if (leveled == id) return;
            leveled = id;
            near = nearWanted;
        }

        public float AmbienceLevel(string id) => leveled == id ? nearWanted : 1f;

        /// <summary>Changes the background loop (lava, night garden). Null fades to silence.</summary>
        public void PlayAmbience(string id, float fadeSeconds = 1f)
        {
            string playing = ambience.Entry != null && ambience.Target > 0f ? ambience.Entry.id : null;
            if (playing == id && queuedAmbience == null) return;
            queuedAmbience = null;
            if (ambience.Entry == null) StartAmbience(id, fadeSeconds);
            else if (ambience.Entry.id == id) ambience.FadeTo(1f, fadeSeconds);
            else
            {
                ambience.FadeTo(0f, fadeSeconds);
                queuedAmbience = id;
            }
        }

        private void StartAmbience(string id, float fadeSeconds)
        {
            queuedAmbience = null;
            if (id == null || library == null || !library.TryGet(id, out AudioEntry e) || e.clips.Length == 0 || e.clips[0] == null) return;
            ambience.Entry = e;
            ambience.Source.clip = e.clips[0];
            ambience.Source.volume = 0f;
            ambience.FadeTo(1f, fadeSeconds);
            ambience.Source.Play();
        }

        /// <summary>Lowers the music briefly so an impact reads. Depth is the level it drops to, 0 to 1.</summary>
        public void Duck(float depth = 0.6f, float holdSeconds = 0.12f, float releaseSeconds = 0.35f)
        {
            duckDepth = duckHold > 0f ? Mathf.Min(duckDepth, depth) : Mathf.Clamp01(depth);
            duckHold = Mathf.Max(duckHold, holdSeconds);
            duckRelease = releaseSeconds;
        }

        /// <summary>Sends the band to the back and leaves it there until the next call; 1 brings it to the front again. Also ends a Duck that is still held.</summary>
        public void StepBack(float level, float seconds)
        {
            backWanted = Mathf.Clamp01(level);
            backSpeed = Mathf.Abs(back - backWanted) / Mathf.Max(0.01f, seconds);
            duckHold = 0f;
        }

        /// <summary>How much of the music is left right now, 0 to 1, without the volume sliders.</summary>
        public float MusicShare => duck * back;

        /// <summary>Whether a one-shot whose id begins like this can be heard.</summary>
        public bool IsSounding(string prefix)
        {
            foreach (Voice v in voices) if (v.Busy && v.Entry.id.StartsWith(prefix, System.StringComparison.Ordinal)) return true;
            return false;
        }

        /// <summary>Every scene brings its own listener, so the ceiling behind the mix has to move in again.</summary>
        internal void GuardOutput()
        {
            if (ceiling != null && ceiling.isActiveAndEnabled) return;
            var ear = FindFirstObjectByType<AudioListener>();
            if (ear != null && !ear.TryGetComponent(out ceiling)) ceiling = ear.gameObject.AddComponent<MasterCeiling>();
        }

        /// <summary>The prototype's music objects still exist in some scenes; never let two songs play at once.</summary>
        private static void SilenceLegacyMusic()
        {
            var legacy = FindFirstObjectByType<MusicManager>();
            if (legacy != null && legacy.TryGetComponent(out AudioSource source)) source.Stop();
            if (AudioManager.Instance != null && AudioManager.Instance.musicSource != null) AudioManager.Instance.musicSource.Stop();
        }

        // ---------------------------------------------------------------- volume

        public float GetVolume(AudioBus bus) => AudioSettingsStore.Get(bus);

        /// <summary>Sets and saves a slider value from 0 to 1. Applies on the next frame.</summary>
        public void SetVolume(AudioBus bus, float value)
        {
            AudioSettingsStore.Set(bus, value);
            prefsDirty = true;
            ReadSettings();
        }

        private void ReadSettings()
        {
            master = AudioSettingsStore.Get(AudioBus.Master);
            music = AudioSettingsStore.Get(AudioBus.Music);
            sfx = AudioSettingsStore.Get(AudioBus.Sfx);
        }

        private void OnApplicationQuit()
        {
            if (prefsDirty) PlayerPrefs.Save();
        }
    }
}
