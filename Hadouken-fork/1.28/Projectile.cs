using UnityEngine;

namespace HadoukenMod
{
    public class HadoukenProjectile : MonoBehaviour
    {
        private PersonBehaviour owner;
        private Vector2 position;
        private Vector2 direction;
        private Color color;
        private float charge, multiplier, speed, width, radius, age, travelled, nextTrail;
        private bool tap;
        private bool exploded;
        private int level, layer, order;
        private Fx body;
        private Fx halo;

        public static void Launch(PersonBehaviour owner, Vector2 origin, Vector2 direction, float charge, bool tap,
                                  float multiplier, Color color, int layer, int order)
        {
            GameObject go = new GameObject("HadoukenProjectile");
            HadoukenProjectile p = go.AddComponent<HadoukenProjectile>();
            p.owner = owner;
            p.position = origin;
            p.direction = direction.normalized;
            p.charge = charge;
            p.tap = tap;
            p.multiplier = multiplier;
            p.color = color;
            p.layer = layer;
            p.order = order;
            p.speed = tap ? Tuning.TapSpeed : Mathf.Lerp(Tuning.MinChargedSpeed, Tuning.MaxChargedSpeed, charge);
            p.width = (tap ? 1f : Mathf.Lerp(1.3f, 3.6f, charge)) * Tuning.SizeBoost(multiplier);
            p.radius = Mathf.Min(p.width * 0.16f, 0.9f);
            p.level = tap ? 0 : charge < 0.35f ? 1 : charge < 0.75f ? 2 : 3;

            p.body = Fx.Create(Assets.Flight[p.level][0], color, origin, p.width, p.Angle(), layer, order, true);
            p.halo = Fx.Create(Assets.Halo, color, origin, p.width * 1.2f, 0f, layer, order - 2, true);
            p.halo.Opacity = 0.3f;
            p.halo.SetAlpha(1f);
            p.halo.SetLight(2f + p.width, 1.6f + charge);
            p.Draw();
            Shake.At(origin, tap ? 0.4f : 1f + 2f * charge);
        }

        private float Angle()
        {
            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }

        private void FixedUpdate()
        {
            if (exploded) return;
            float step = speed * Time.fixedDeltaTime;
            RaycastHit2D[] hits = Physics2D.CircleCastAll(position, radius, direction, step);
            float nearest = float.MaxValue;
            foreach (RaycastHit2D hit in hits)
            {
                if (!hit.collider || hit.collider.isTrigger) continue;
                if (Ownership.IsProtected(owner, hit.collider.transform)) continue;
                nearest = Mathf.Min(nearest, hit.distance);
            }

            if (nearest < float.MaxValue)
            {
                Vector2 point = position + direction * nearest;
                exploded = true;
                Blast.Detonate(point, direction, owner, charge, tap, multiplier, color, layer, order);
                Destroy(gameObject);
                return;
            }

            position += direction * step;
            travelled += step;
            if (travelled > 90f) Destroy(gameObject);
        }

        private void Update()
        {
            age += Time.deltaTime;
            if (age > 4f)
            {
                Destroy(gameObject);
                return;
            }
            Draw();

            if (Time.deltaTime > 0f && age >= nextTrail)
            {
                nextTrail = age + 0.035f;
                SpawnTrail();
            }
        }

        private void Draw()
        {
            float growth = Mathf.Lerp(0.7f, 1.2f, age / 0.6f);
            float scale = width * growth / Mathf.Max(0.01f, Assets.Flight[level][0].Glow.bounds.size.x);

            if (body)
            {
                body.SetFrame(age < 0.12f
                    ? Assets.Grow[Mathf.Min((int)(age / 0.03f), 3)]
                    : Assets.Flight[level][(int)(age * 16f) % 4]);
                body.SetScale(scale, scale);
                body.Place(position - direction * (width * growth * 0.2f), Angle());
            }
            if (halo)
            {
                halo.SetWidth(width * growth * 1.2f);
                halo.Place(position, 0f);
            }
        }

        private void SpawnTrail()
        {
            Vector2 side = new Vector2(-direction.y, direction.x);
            Fx trail = Fx.Create(Assets.Trail[Random.Range(0, 4)], color,
                position - direction * (width * 0.6f) + side * Random.Range(-0.1f, 0.1f) * width,
                width * 0.9f, Angle(), layer, order - 4);
            if (trail)
            {
                trail.Life = 0.18f;
                trail.Opacity = 0.55f;
                trail.Fade = true;
            }

            if (tap || Random.value > 0.35f + charge * 0.6f) return;
            Fx bolt = Fx.Create(Assets.Bolt[Random.Range(0, 4)], color,
                position - direction * (width * 0.25f) + side * Random.Range(-0.4f, 0.4f) * width,
                width * 0.45f, Random.Range(0f, 360f), layer, order + 4);
            if (bolt)
            {
                bolt.Life = 0.12f;
                bolt.Fade = true;
            }
        }

        private void OnDestroy()
        {
            if (body) body.Kill();
            if (halo) halo.Kill();
        }
    }
}
