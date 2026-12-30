using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Adds and wires everything a boss object needs. Works in the editor and at runtime.</summary>
    public static class BossFactory
    {
        /// <param name="anims">May be null: the boss then shows a plain block.</param>
        public static BossController Configure(GameObject go, BossDefinition definition, SpriteAnimSet anims)
        {
            var boss = go.GetComponent<BossController>();
            if (boss == null)
            {
                if (definition.id == BossIds.MetalGoat) boss = go.AddComponent<MetalGoatBoss>();
                else if (definition.id == BossIds.SynthHawk) boss = go.AddComponent<SynthHawkBoss>();
                else if (definition.id == BossIds.KurtCrowbain) boss = go.AddComponent<KurtCrowbainBoss>();
                else if (definition.id == BossIds.BassPeacock) boss = go.AddComponent<BassPeacockBoss>();
                else if (definition.id == BossIds.McBamboo) boss = go.AddComponent<McBambooBoss>();
                else if (definition.id == BossIds.PunkRat) boss = go.AddComponent<PunkRatBoss>();
                else if (definition.id == BossIds.EmoOwl) boss = go.AddComponent<EmoOwlBoss>();
                else if (definition.id == BossIds.ElectroPopFlamingo) boss = go.AddComponent<ElectroPopFlamingoBoss>();
                else if (definition.id == BossIds.MainstreamMantis) boss = go.AddComponent<MainstreamMantisBoss>();
                else if (definition.id == PracticeDummy.Id) boss = go.AddComponent<PracticeDummy>();
                else if (definition.id == ShowtimeDummy.Id) boss = go.AddComponent<ShowtimeDummy>();
                else
                {
                    Debug.LogWarning($"BossFactory: no boss class for '{definition.id}'.", go);
                    return null;
                }
            }

            go.layer = BossHits.BossLayer;
            var body = GetOrAdd<Rigidbody2D>(go);
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.freezeRotation = true;

            var box = GetOrAdd<BoxCollider2D>(go);
            box.size = definition.bodySize;
            box.offset = new Vector2(0f, definition.bodySize.y * 0.5f);

            Transform visual = go.transform.Find("Visual");
            if (visual == null)
            {
                visual = new GameObject("Visual").transform;
                visual.SetParent(go.transform, false);
            }
            visual.gameObject.layer = go.layer;
            boss.spriteRenderer = GetOrAdd<SpriteRenderer>(visual.gameObject);
            boss.spriteRenderer.sortingOrder = 10;
            boss.animator = GetOrAdd<SpriteAnimator>(visual.gameObject);
            boss.animator.set = anims;
            SpriteClip idle = anims != null ? anims.Find("idle") : null;
            if (idle != null && idle.frames != null && idle.frames.Length > 0) boss.spriteRenderer.sprite = idle.frames[0];

            boss.hazards = GetOrAdd<BossHazardPool>(go);
            boss.definition = definition;
            if (Application.isPlaying) boss.Initialize();
            return boss;
        }

        private static T GetOrAdd<T>(GameObject go) where T : Component
        {
            var found = go.GetComponent<T>();
            return found != null ? found : go.AddComponent<T>();
        }
    }
}
