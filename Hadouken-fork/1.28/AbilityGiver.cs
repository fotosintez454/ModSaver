using UnityEngine;

namespace HadoukenMod
{
    public class AbilityGiver : MonoBehaviour
    {
        private bool used;
        private float nextNotice;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (used || !collision.gameObject) return;

            LimbBehaviour limb = collision.gameObject.GetComponent<LimbBehaviour>();
            if (!limb || !limb.Person) return;
            PersonBehaviour person = limb.Person;
            if (!person.IsAlive()) return;

            if (person.GetComponent<HadoukenUser>())
            {
                if (Time.unscaledTime >= nextNotice)
                {
                    nextNotice = Time.unscaledTime + 2f;
                    ModAPI.Notify("This character already has the Hadouken");
                }
                return;
            }

            used = true;
            person.gameObject.AddComponent<HadoukenUser>();
            ModAPI.Notify("Hadouken granted! Tap F, or hold F to charge.");

            SpriteRenderer reference = limb.GetComponent<SpriteRenderer>();
            Fx burst = Fx.Create(Assets.Impact[0][0], Tuning.DefaultColor, transform.position, 2f, 0f,
                reference.sortingLayerID, reference.sortingOrder + 500, true);
            float scale = 2f / Mathf.Max(0.01f, Assets.Impact[0][2].Glow.bounds.size.x);
            burst.SetScale(scale, scale);
            burst.Frames = Assets.Impact[0];
            burst.Life = 0.35f;

            Destroy(gameObject);
        }
    }
}
