using System.Collections;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The billboard of himself comes loose and falls over everything like a page. When it is turned, there is only white paper left.</summary>
    public class MantisPage : StagePrelude
    {
        public SpriteRenderer billboard;
        [Tooltip("The back of the page: covers the whole view.")] public SpriteRenderer paper;
        public float looseSeconds = 0.5f, fallSeconds = 0.7f, turnSeconds = 0.55f;
        private Transform eye;

        public override IEnumerator Open(GameObject old, BossController boss, ArenaCamera view)
        {
            eye = view != null ? view.transform : Camera.main.transform;
            Transform board = billboard.transform;
            Vector3 home = board.position;
            if (view != null) view.Rumble(0.4f, looseSeconds);
            GameEvents.SceneryBroken?.Invoke(new Vector2(home.x, home.y + 0.4f));
            for (float t = 0f; t < looseSeconds; t += Time.deltaTime)
            {
                board.rotation = Quaternion.Euler(0f, 0f, 5f * Mathf.Sin(t * 26f) * t / looseSeconds);
                yield return null;
            }
            billboard.sortingOrder = 890;
            for (float t = 0f; t < fallSeconds; t += Time.deltaTime)
            {
                float share = t / fallSeconds, near = share * share;
                board.localScale = Vector3.one * Mathf.Lerp(1f, 4.2f, near);
                board.position = Vector3.Lerp(home, new Vector3(eye.position.x, eye.position.y - 8f, home.z), near);
                board.rotation = Quaternion.Euler(0f, 0f, 4f * (1f - share));
                Cover(Mathf.Lerp(11.5f, 0f, Mathf.Clamp01((share - 0.45f) / 0.55f)));
                yield return null;
            }
            Cover(0f);
        }

        public override void Arrived(GameObject now, BossController boss) => StartCoroutine(Turn());

        private IEnumerator Turn()
        {
            for (float t = 0f; t < turnSeconds; t += Time.deltaTime)
            {
                float share = t / turnSeconds;
                Cover(-12f * share * share);
                yield return null;
            }
            paper.gameObject.SetActive(false);
        }

        private void Cover(float above)
        {
            paper.gameObject.SetActive(true);
            paper.transform.localPosition = new Vector3(0f, above, 10f);   // it hangs on the camera, so a cut under it is not seen
        }

        private void OnDisable() { if (paper != null) paper.gameObject.SetActive(false); }
    }
}
