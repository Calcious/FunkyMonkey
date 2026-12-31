using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The few specks that leave a katana: embers, rust, leaves, ink. A fixed number of pictures in the world, reused.</summary>
    public sealed class KatanaMotes
    {
        private const int Count = 14;

        private struct Way
        {
            public Vector2 Speed;      // units in a second
            public float Pull, Spread, Life, Rest, Slash;   // fall per second, scatter, seconds, motes per second at rest and in a slash
        }

        private class Mote { public SpriteRenderer Picture; public Vector3 At; public Vector2 Speed; public float Age, Life, Pull; public int Kind; }

        private readonly Mote[] motes = new Mote[Count];
        private readonly GameObject home;
        private KatanaLook look;
        private Way way;
        private float due;
        private int next;

        public KatanaMotes(UnityEngine.SceneManagement.Scene scene, Material material)
        {
            home = new GameObject("Katana Motes");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(home, scene);
            for (int i = 0; i < Count; i++)
            {
                var picture = new GameObject("Mote").AddComponent<SpriteRenderer>();
                picture.transform.SetParent(home.transform, false);
                if (material != null) picture.sharedMaterial = material;
                picture.enabled = false;
                motes[i] = new Mote { Picture = picture };
            }
        }

        public int Alive { get { int n = 0; foreach (Mote m in motes) if (m.Picture != null && m.Picture.enabled) n++; return n; } }

        public void Wear(KatanaLook next) { look = next; way = Of(next.Art); Clear(); }

        private static Way Of(string art)
        {
            switch (art)
            {
                case "goat": return new Way { Speed = new Vector2(0f, 1.1f), Pull = -0.6f, Spread = 0.5f, Life = 0.7f, Rest = 2.4f, Slash = 34f };
                case "hawk": return new Way { Speed = new Vector2(-1.4f, 0f), Pull = 0f, Spread = 0.05f, Life = 0.28f, Rest = 1.8f, Slash = 32f };
                case "crow": return new Way { Speed = new Vector2(0f, -0.3f), Pull = 3.2f, Spread = 0.5f, Life = 0.75f, Rest = 1.5f, Slash = 24f };
                case "dub": return new Way { Speed = Vector2.zero, Pull = 0f, Spread = 0.1f, Life = 0.42f, Rest = 2.33f, Slash = 20f };
                case "rap": return new Way { Speed = new Vector2(-0.4f, -0.35f), Pull = 0.4f, Spread = 0.5f, Life = 1.1f, Rest = 1.1f, Slash = 18f };
                case "punk": return new Way { Speed = new Vector2(0f, -0.2f), Pull = 5f, Spread = 0.7f, Life = 0.55f, Rest = 2.2f, Slash = 30f };
                case "owl": return new Way { Speed = new Vector2(-0.2f, -0.45f), Pull = 0.3f, Spread = 0.35f, Life = 1.1f, Rest = 1.4f, Slash = 22f };
                case "pop": return new Way { Speed = new Vector2(0f, 0.2f), Pull = 0.9f, Spread = 0.8f, Life = 0.6f, Rest = 2f, Slash = 30f };
                case "mantis": return new Way { Speed = new Vector2(0f, 0.25f), Pull = 0f, Spread = 0.1f, Life = 0.6f, Rest = 1f, Slash = 16f };
                default: return new Way { Speed = new Vector2(0f, 0.35f), Pull = 0.4f, Spread = 0.6f, Life = 0.6f, Rest = 1.6f, Slash = 28f };
            }
        }

        /// <param name="from">Guard and point of the blade in the world. When sheathed both are the mouth of the sheath.</param>
        public void Tick(float delta, Vector3 from, Vector3 to, float heat, bool shown, SpriteRenderer body)
        {
            if (look == null) return;
            bool calm = PresentationSettings.ReducedFlashing;
            if (shown)
            {
                due += delta * Mathf.Lerp(way.Rest, way.Slash, heat) * (calm ? 0.4f : 1f);
                for (int n = 0; due >= 1f && n < 3; n++) { due -= 1f; Send(from, to, heat, body); }
                if (due > 1f) due = 0f;
            }
            for (int i = 0; i < Count; i++)
            {
                Mote mote = motes[i];
                if (!mote.Picture.enabled) continue;
                mote.Age += delta;
                if (mote.Age >= mote.Life) { mote.Picture.enabled = false; continue; }
                mote.Speed.y -= mote.Pull * delta;
                mote.At += (Vector3)(mote.Speed * delta);
                mote.Picture.sprite = look.Motes[mote.Kind * 4 + Mathf.Min(3, (int)(mote.Age / mote.Life * 4f))];
                mote.Picture.transform.position = PixelMath.Snap(mote.At);
            }
        }

        /// <summary>A few sparks that fly on from the point, in front of the arc of the move.</summary>
        public void Burst(Vector3 point, Vector2 along, int count, SpriteRenderer body, int order)
        {
            for (int i = 0; i < count; i++)
            {
                Mote mote = Send(point, point, 1f, body);
                mote.At = point;
                mote.Speed = Quaternion.Euler(0f, 0f, Random.Range(-38f, 38f)) * along * Random.Range(1.2f, 3.4f);
                mote.Pull = 0f;
                mote.Life = Random.Range(0.12f, 0.2f);
                mote.Kind = i % 2;   // both colours of the katana
                mote.Picture.sortingOrder = order;
            }
        }

        private Mote Send(Vector3 from, Vector3 to, float heat, SpriteRenderer body)
        {
            Mote mote = motes[next];
            next = (next + 1) % Count;
            mote.At = Vector3.Lerp(from, to, Random.value) + (Vector3)(Random.insideUnitCircle * 0.12f);
            float side = body.flipX ? -1f : 1f;
            mote.Speed = new Vector2(way.Speed.x * side, way.Speed.y) + Random.insideUnitCircle * (way.Spread * (1f + heat));
            mote.Pull = way.Pull;
            mote.Age = 0f;
            mote.Life = way.Life * Random.Range(0.75f, 1.2f);
            mote.Kind = Random.value < 0.6f ? 0 : 1;
            mote.Picture.sprite = look.Motes[mote.Kind * 4];
            mote.Picture.sortingLayerID = body.sortingLayerID;
            mote.Picture.sortingOrder = body.sortingOrder + 1;
            mote.Picture.transform.position = PixelMath.Snap(mote.At);
            mote.Picture.enabled = true;
            return mote;
        }

        public void Clear()
        {
            due = 0f;
            foreach (Mote mote in motes) if (mote.Picture != null) mote.Picture.enabled = false;
        }

        public void Destroy() { if (home != null) Object.Destroy(home); }
    }
}
