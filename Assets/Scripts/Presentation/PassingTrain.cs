using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>A train on the far track. It waits out of sight, comes through now and then, and shakes the station.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PassingTrain : MonoBehaviour
    {
        [Tooltip("World x between which it is seen.")] public float left, right;
        public float speed = 30f;
        [Tooltip("Seconds before the first one, and between two.")] public float first = 5f, every = 13f;
        public ArenaCamera view;
        [Range(0f, 1f)] public float rumble = 0.16f;

        private SpriteRenderer picture;
        private float wait, length;

        public bool IsPassing { get; private set; }

        private void Awake()
        {
            picture = GetComponent<SpriteRenderer>();
            length = picture.sprite != null ? picture.sprite.bounds.size.x : 26f;
        }

        private void OnEnable()
        {
            IsPassing = picture.enabled = false;
            wait = first;
        }

        private void Update()
        {
            if (!IsPassing)
            {
                wait -= Time.deltaTime;
                if (wait > 0f) return;
                IsPassing = picture.enabled = true;
                Place(right);      // always the same way: mirrored, its graffiti would read backwards
                if (view != null) view.Rumble(rumble, (right - left + length) / speed);
                return;
            }
            float x = transform.position.x - speed * Time.deltaTime;
            Place(x);
            if (x > left - length) return;
            IsPassing = picture.enabled = false;
            wait = every;
        }

        private void Place(float x) => transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
