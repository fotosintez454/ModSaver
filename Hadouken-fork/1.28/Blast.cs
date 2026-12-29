using System.Collections.Generic;
using UnityEngine;

namespace HadoukenMod
{
    public static class Blast
    {
        public static void Detonate(Vector2 center, Vector2 direction, PersonBehaviour owner, float charge, bool tap,
                                    float multiplier, Color color, int layer, int order)
        {
            float radius = Mathf.Min(Tuning.MaxBlastRadius, (0.6f + 2.2f * charge) * Mathf.Sqrt(multiplier));
            float power = (tap ? 0.22f : 0.35f + 0.65f * charge) * multiplier;

            Sounds.Play(tap ? Sounds.Impact : Sounds.Explosion, tap ? 0.8f : 0.7f + 0.3f * charge);
            Visuals(center, radius, charge, tap, color, layer, order);
            Damage(center, direction, radius, power, charge, multiplier, owner, layer, order);

            float shake = (tap ? 0.8f : 2f + 6f * charge) * (1f + Mathf.Log10(multiplier) * 0.6f);
            Shake.At(center, Mathf.Min(shake, 16f));
        }

        private static void Visuals(Vector2 center, float radius, float charge, bool tap, Color color, int layer, int order)
        {
            int kind = tap ? 0 : charge < 0.45f ? 1 : charge < 0.95f ? 2 : 3;
            float width = Mathf.Min(radius * 2.5f, Tuning.MaxImpactWidth);

            Fx impact = Fx.Create(Assets.Impact[kind][0], color, center, width, 0f, layer, order + 10, true);
            float scale = width / Mathf.Max(0.01f, Assets.Impact[kind][2].Glow.bounds.size.x);
            impact.SetScale(scale, scale);
            impact.Frames = Assets.Impact[kind];
            impact.Opacity = 0.85f;
            impact.SetAlpha(1f);
            impact.Life = tap ? 0.3f : 0.4f + 0.3f * charge;

            Fx flash = Fx.Create(Assets.Halo, color, center, width * 1.3f, 0f, layer, order + 8, true);
            flash.Opacity = 0.35f;
            flash.SetAlpha(1f);
            flash.Life = 0.22f;
            flash.Fade = true;
            flash.SetLight(radius * 2.5f + 1f, 2f + 2f * charge);

            if (kind == 3)
            {
                Fx wave = Fx.Create(Assets.Bolt[4], color, center, width * 0.4f, 0f, layer, order + 11, true);
                wave.Life = 0.3f;
                wave.Expand = 9f;
                wave.Spin = 160f;
                wave.Fade = true;
            }

            int bolts = tap ? 3 : 5 + (int)(charge * 9f);
            for (int i = 0; i < bolts; i++)
            {
                Vector2 away = Random.insideUnitCircle.normalized;
                Fx bolt = Fx.Create(Assets.Bolt[Random.Range(0, 4)], color, center + away * radius * Random.Range(0.2f, 0.8f),
                    Mathf.Min(radius * 0.7f, 3f), Random.Range(0f, 360f), layer, order + 12);
                if (!bolt) break;
                bolt.Life = Random.Range(0.12f, 0.4f);
                bolt.Velocity = away * radius;
                bolt.Fade = true;
            }

            int sparks = tap ? 8 : 12 + (int)(charge * 24f);
            for (int i = 0; i < sparks; i++)
            {
                Fx spark = Fx.Create(Assets.Spark, color, center, Random.Range(0.1f, 0.28f), 0f, layer, order + 13);
                if (!spark) break;
                spark.Life = Random.Range(0.25f, 0.7f);
                spark.Velocity = Random.insideUnitCircle * (4f + radius * 2f);
                spark.Gravity = 6f;
                spark.Fade = true;
            }

            if (kind >= 2) Debris(center, 6 + (int)(charge * 12f), radius, layer, order);
        }

        private static void Debris(Vector2 center, int count, float spread, int layer, int order)
        {
            Frame blank = new Frame(Assets.Rocks[0], null);
            for (int i = 0; i < count; i++)
            {
                Fx rock = Fx.Create(blank, Color.white, center + Random.insideUnitCircle * spread * 0.3f,
                    Random.Range(0.12f, 0.3f), Random.Range(0f, 360f), layer, order + 14);
                if (!rock) break;
                rock.SetRaw(Assets.Rocks[Random.Range(0, Assets.Rocks.Length)]);
                rock.Life = Random.Range(0.7f, 1.4f);
                rock.Velocity = new Vector2(Random.Range(-1f, 1f) * (3f + spread), Random.Range(2f, 6f + spread));
                rock.Gravity = 14f;
                rock.Spin = Random.Range(-500f, 500f);
                rock.Fade = true;
            }
        }

        private static void Damage(Vector2 center, Vector2 direction, float radius, float power, float charge,
                                   float multiplier, PersonBehaviour owner, int layer, int order)
        {
            var limbs = new Dictionary<LimbBehaviour, Collider2D>();
            var objects = new Dictionary<PhysicalBehaviour, Collider2D>();
            var pushed = new HashSet<Rigidbody2D>();
            var victims = new HashSet<PersonBehaviour>();
            var doomed = new HashSet<GameObject>();
            float push = Mathf.Min(0.8f + 1.4f * charge + Mathf.Log10(multiplier) * 0.5f, 3f);

            foreach (Collider2D collider in Physics2D.OverlapCircleAll(center, radius))
            {
                if (!collider || collider.isTrigger || Ownership.IsProtected(owner, collider.transform)) continue;

                LimbBehaviour limb = collider.GetComponentInParent<LimbBehaviour>();
                if (limb)
                {
                    if (!limbs.ContainsKey(limb)) limbs.Add(limb, collider);
                }
                else
                {
                    PhysicalBehaviour physical = collider.GetComponentInParent<PhysicalBehaviour>();
                    if (physical && !objects.ContainsKey(physical)) objects.Add(physical, collider);
                }

                Rigidbody2D body = collider.attachedRigidbody;
                if (body && body.bodyType == RigidbodyType2D.Dynamic && pushed.Add(body))
                {
                    Vector2 away = (body.worldCenterOfMass - center).normalized;
                    Vector2 way = (direction + away * 0.4f).normalized;
                    way.y = Mathf.Clamp(way.y, -0.6f, 0.2f);
                    body.AddForce(way * body.mass * push, ForceMode2D.Impulse);
                }
            }

            int cutBudget = Tuning.MaxCutsPerBlast;
            foreach (KeyValuePair<LimbBehaviour, Collider2D> pair in limbs)
            {
                float distance = Vector2.Distance(center, pair.Value.ClosestPoint(center));
                float severity = power * (1f - 0.55f * Mathf.Clamp01(distance / radius));
                HurtLimb(pair.Key, pair.Value, center, severity, distance < 0.35f, ref cutBudget);
                if (pair.Key.Person) victims.Add(pair.Key.Person);
            }

            foreach (PersonBehaviour victim in victims)
            {
                victim.Consciousness = Mathf.Min(victim.Consciousness, power > 0.6f ? 0.05f : 0.3f);
            }

            foreach (KeyValuePair<PhysicalBehaviour, Collider2D> pair in objects)
            {
                PhysicalBehaviour physical = pair.Key;
                float distance = Vector2.Distance(center, pair.Value.ClosestPoint(center));
                float severity = power * (1f - 0.55f * Mathf.Clamp01(distance / radius));

                DestroyableBehaviour destroyable = physical.GetComponent<DestroyableBehaviour>();
                if (destroyable) destroyable.OverallChance = 1f;
                Vector2 impact = direction * Mathf.Min(3f + severity * 4f, 12f);
                physical.gameObject.BroadcastMessage("Break", impact, SendMessageOptions.DontRequireReceiver);

                SerialiseInstructions spawned = physical.GetComponentInParent<SerialiseInstructions>();
                if (!spawned || !physical.Deletable) continue;
                GameObject root = spawned.gameObject;
                if (root.isStatic || root.GetComponentInChildren<LimbBehaviour>()) continue;

                float mass = 0f;
                foreach (PhysicalBehaviour part in root.GetComponentsInChildren<PhysicalBehaviour>())
                    mass += part.TrueInitialMass;
                if (severity * Tuning.DestroyMassPerPower >= mass) doomed.Add(root);
            }

            int destroyed = 0;
            foreach (GameObject target in doomed)
            {
                if (destroyed++ >= Tuning.MaxObjectsDestroyed) break;
                if (!target) continue;
                Debris(target.transform.position, 4, 0.8f, layer, order);
                Object.Destroy(target);
            }
        }

        private static void HurtLimb(LimbBehaviour limb, Collider2D collider, Vector2 center, float severity, bool direct, ref int cutBudget)
        {
            SkinMaterialHandler skin = limb.SkinMaterialHandler;
            CirculationBehaviour blood = limb.CirculationBehaviour;
            int wounds = Mathf.Clamp(2 + Mathf.RoundToInt(2.5f * Mathf.Sqrt(severity)), 2, 7);
            int cuts = Mathf.Clamp(1 + (int)(severity * 2f), 1, 4);

            for (int i = 0; i < wounds; i++)
            {
                Vector2 point = i == 0 ? collider.ClosestPoint(center) : RandomPoint(limb, collider);
                if (skin)
                {
                    skin.AddDamagePoint(i % 2 == 0 ? DamageType.Stab : DamageType.Bullet, point, Random.Range(70f, 100f));
                    if (i < 3) skin.AddDamagePoint(DamageType.Blunt, point, Random.Range(45f, 90f));
                }
                if (blood && !limb.IsAndroid && i < cuts && cutBudget > 0)
                {
                    cutBudget--;
                    blood.Cut(point, Random.insideUnitCircle.normalized);
                }
            }
            if (skin) skin.Sync();

            if (blood && !limb.IsAndroid)
                blood.InternalBleedingIntensity += Mathf.Clamp(severity * 2.5f, 0.4f, 8f);

            limb.Damage(limb.InitialHealth * Mathf.Clamp(severity * 0.45f, 0.07f, 2f));

            if (severity >= 0.4f || (direct && !limb.HasBrain))
                limb.BreakBone();
        }

        private static Vector2 RandomPoint(LimbBehaviour limb, Collider2D collider)
        {
            SpriteRenderer renderer = limb.GetComponent<SpriteRenderer>();
            if (!renderer || !renderer.sprite) return limb.transform.position;
            Vector3 half = renderer.sprite.bounds.extents;
            Vector3 local = new Vector3(Random.Range(-half.x, half.x) * 0.7f, Random.Range(-half.y, half.y) * 0.85f, 0f);
            return collider.ClosestPoint(limb.transform.TransformPoint(local));
        }
    }
}
