using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The lights of the dance floor and the star she conducts from. Only pictures: she decides where the light goes and
    /// when it flashes. Gold with stars in it is the place to be.
    /// </summary>
    public class DanceFloor : MonoBehaviour
    {
        [Tooltip("One per panel, from left to right.")] public SpriteRenderer[] panels = new SpriteRenderer[0];
        [Tooltip("0 to 3 an outline that fills, 4 and 5 full, 6 and 7 the flash.")] public Sprite[] panelFrames = new Sprite[0];
        public SpriteRenderer light;
        public Sprite[] lightFrames = new Sprite[0];
        public SpriteRenderer perch;
        public Sprite[] perchFrames = new Sprite[0];
        [Tooltip("From her feet to the point the star hangs by.")] public Vector2 seat = new Vector2(0f, 3f);
        public float fps = 10f, flashSeconds = 0.3f;

        private int lit = -1;
        private float share, flashLeft, time;

        public int Lit => lit;

        private void Awake() => Off();

        public void Point(int panel)
        {
            Off();
            lit = panel;
            share = 0f;
            Draw();
        }

        public void Fill(float amount)
        {
            share = Mathf.Clamp01(amount);
            Draw();
        }

        public void Flash()
        {
            flashLeft = flashSeconds;
            Draw();
        }

        public void Off()
        {
            lit = -1;
            flashLeft = 0f;
            foreach (SpriteRenderer p in panels) if (p != null) p.enabled = false;
            if (light != null) light.enabled = false;
        }

        public void Perch(Vector2 at)
        {
            if (perch == null) return;
            perch.enabled = true;
            perch.transform.position = at + seat;
        }

        public void Lower(Vector2 at) => Perch(at);

        private void Update()
        {
            time += Time.deltaTime;
            if (perch != null && perchFrames.Length > 0) perch.sprite = perchFrames[Mathf.FloorToInt(time * 6f) % perchFrames.Length];
            if (lit < 0) return;
            if (flashLeft > 0f && (flashLeft -= Time.deltaTime) <= 0f) { Off(); return; }
            Draw();
        }

        private void Draw()
        {
            if (lit < 0 || lit >= panels.Length || panels[lit] == null) return;
            SpriteRenderer panel = panels[lit];
            panel.enabled = true;
            int step = Mathf.FloorToInt(time * fps);
            if (panelFrames.Length >= 8) panel.sprite = panelFrames[flashLeft > 0f ? 6 + step % 2 : share < 0.85f ? Mathf.Min(3, (int)(share / 0.85f * 4f)) : 4 + step % 2];
            if (light == null) return;
            light.enabled = true;
            light.transform.position = panel.transform.position;
            if (lightFrames.Length > 0) light.sprite = lightFrames[step % lightFrames.Length];
            light.color = new Color(1f, 1f, 1f, flashLeft > 0f ? 1f : Mathf.Lerp(0.35f, 0.8f, share));
        }
    }
}
