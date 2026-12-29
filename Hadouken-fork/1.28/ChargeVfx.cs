using System.Collections.Generic;
using UnityEngine;

namespace HadoukenMod
{
    public class ChargeVfx
    {
        private readonly PersonBehaviour person;
        private readonly List<LimbBehaviour> hands;
        private readonly Color color;
        private readonly float boost;
        private readonly int layer;
        private readonly int order;

        private readonly Fx orb;
        private readonly Fx halo;
        private readonly Fx swirl;
        private readonly Fx ring;
        private readonly Fx aura;
        private readonly List<Fx> handBolts = new List<Fx>();
        private readonly List<LimbBehaviour> veinLimbs = new List<LimbBehaviour>();
        private readonly List<Fx> veins = new List<Fx>();

        private readonly AudioSource sound;
        private float soundTime;
        private bool looping;

        private float nextBolt;
        private float nextSpark;
        private float nextShake;

        public ChargeVfx(PersonBehaviour person, List<LimbBehaviour> hands, Color color, float multiplier, bool primary)
        {
            this.person = person;
            this.hands = hands;
            this.color = color;
            boost = Tuning.SizeBoost(multiplier);

            SpriteRenderer reference = hands[0].GetComponent<SpriteRenderer>();
            layer = reference.sortingLayerID;
            order = reference.sortingOrder + 500;

            if (primary) sound = Sounds.NewSource("HadoukenChargeSound", 0.7f);
            Vector2 start = hands[0].transform.position;
            if (primary) aura = Fx.Create(Assets.Aura[0], color, start, 1f, 0f, layer, reference.sortingOrder - 100, true);
            halo = Fx.Create(Assets.Halo, color, start, 0.5f, 0f, layer, order - 2, true);
            orb = Fx.Create(Assets.Orb[0], color, start, 0.3f, 0f, layer, order + 4, true);
            swirl = Fx.Create(Assets.Swirl, color, start, 0.5f, 0f, layer, order + 2, true);
            ring = Fx.Create(Assets.Bolt[4], color, start, 0.5f, 0f, layer, order + 6, true);
            halo.Opacity = 0.35f;
            if (aura) aura.Opacity = 0.55f;
            swirl.Opacity = 0.75f;
            foreach (LimbBehaviour hand in hands)
                handBolts.Add(Fx.Create(Assets.Bolt[1], color, start, 0.4f, 0f, layer, order + 8, true));

            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (!primary) break;
                if (!limb || limb.name.Contains("Leg") || limb.name.Contains("Foot")) continue;
                SpriteRenderer skin = limb.GetComponent<SpriteRenderer>();
                if (!skin) continue;
                Fx vein = Fx.Create(Assets.Vein[veins.Count % 3], color, limb.transform.position, 0.1f, 0f,
                    skin.sortingLayerID, skin.sortingOrder + 1, true);
                veinLimbs.Add(limb);
                veins.Add(vein);
            }
        }

        public static float Offset(float charge, float multiplier)
        {
            return Mathf.Lerp(0.05f, 0.4f, charge) * Tuning.SizeBoost(multiplier);
        }

        private void TickSound(float charge)
        {
            if (!sound) return;
            if (Time.timeScale <= 0f)
            {
                sound.Pause();
                return;
            }
            sound.UnPause();
            if (charge <= 0f) return;

            if (!looping && !sound.isPlaying && soundTime <= 0f)
            {
                sound.clip = Sounds.Charge;
                sound.Play();
            }
            soundTime += Time.unscaledDeltaTime;
            if (!looping && charge >= 1f)
            {
                looping = true;
                sound.clip = Sounds.ChargeLoop;
                sound.loop = true;
                sound.Play();
            }
        }

        public void Tick(Vector2 origin, float charge)
        {
            TickSound(charge);
            float time = Time.time;
            float pulse = 1f + Mathf.Sin(time * 28f) * 0.06f;
            float size = Mathf.Lerp(0.35f, 1.3f, charge) * boost * pulse;

            if (orb)
            {
                orb.SetFrame(Assets.Orb[(int)(time * 18f) % Assets.Orb.Length]);
                orb.Place(origin, 0f);
                orb.SetWidth(size);
                orb.SetLight(Mathf.Lerp(1.5f, 4.5f, charge) * boost, Mathf.Lerp(0.7f, 2.2f, charge));
            }
            if (halo)
            {
                halo.Place(origin, 0f);
                halo.SetWidth(size * 1.6f);
                halo.SetAlpha(0.45f + 0.45f * charge);
            }
            if (swirl)
            {
                swirl.Place(origin, time * 430f);
                swirl.SetWidth(size * 1.8f);
                swirl.SetAlpha(0.25f + 0.75f * charge);
            }
            if (ring)
            {
                ring.Place(origin, -time * 260f);
                ring.SetWidth(size * 2f);
                ring.SetAlpha(charge > 0.55f && (int)(time * 14f) % 2 == 0 ? charge : 0f);
            }

            if (time >= nextBolt)
            {
                nextBolt = time + 0.06f;
                for (int i = 0; i < handBolts.Count; i++)
                {
                    Fx bolt = handBolts[i];
                    LimbBehaviour hand = hands[i];
                    if (!bolt || !hand) continue;
                    Vector2 tip, armDirection;
                    Arm.Read(hand, out tip, out armDirection);
                    bolt.SetFrame(Assets.Bolt[Random.Range(0, 4)]);
                    bolt.Place(tip + Random.insideUnitCircle * 0.15f, Random.Range(0f, 360f));
                    bolt.SetWidth(Mathf.Lerp(0.3f, 1.1f, charge) * boost);
                    bolt.SetAlpha(0.5f + charge);
                }
            }

            if (time >= nextSpark)
            {
                nextSpark = time + Mathf.Lerp(0.09f, 0.025f, charge);
                Vector2 offset = Random.insideUnitCircle.normalized * Random.Range(0.6f, 1.4f) * boost;
                Fx spark = Fx.Create(Assets.Spark, color, origin + offset, Random.Range(0.1f, 0.22f), 0f, layer, order + 9);
                if (spark)
                {
                    spark.Life = 0.22f;
                    spark.Velocity = -offset / 0.22f;
                    spark.Fade = true;
                }
            }

            TickAura(charge, time);
            TickVeins(charge, time);

            if (charge > 0.3f && time >= nextShake)
            {
                nextShake = time + 0.1f;
                Shake.At(origin, 0.25f * charge);
            }
        }

        private void TickAura(float charge, float time)
        {
            if (!aura) return;
            float minY = float.MaxValue, maxY = float.MinValue, sumX = 0f;
            int count = 0;
            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (!limb || limb.IsDismembered) continue;
                Vector2 p = limb.transform.position;
                minY = Mathf.Min(minY, p.y);
                maxY = Mathf.Max(maxY, p.y);
                sumX += p.x;
                count++;
            }
            if (count == 0) return;

            float height = Mathf.Clamp(maxY - minY + 0.7f, 1.2f, 4f) * Mathf.Lerp(1.05f, 1.45f, charge);
            aura.SetFrame(Assets.Aura[(int)(time * 12f) % Assets.Aura.Length]);
            float scale = height / Mathf.Max(0.01f, Assets.Aura[0].Glow.bounds.size.y);
            aura.SetScale(scale, scale);
            aura.Place(new Vector2(sumX / count, minY - 0.25f + height * 0.5f), 0f);
            aura.SetAlpha(0.2f + 0.65f * charge);
        }

        private void TickVeins(float charge, float time)
        {
            for (int i = 0; i < veins.Count; i++)
            {
                Fx vein = veins[i];
                LimbBehaviour limb = veinLimbs[i];
                if (!vein || !limb) continue;
                SpriteRenderer skin = limb.GetComponent<SpriteRenderer>();
                Vector3 limbSize = skin.sprite.bounds.size;
                Vector3 veinSize = Assets.Vein[0].Glow.bounds.size;
                Vector3 world = limb.transform.lossyScale;

                vein.SetScale(limbSize.x * world.x * 0.95f / veinSize.x, limbSize.y * world.y * 0.95f / veinSize.y);
                vein.Place(limb.transform.position, limb.transform.eulerAngles.z);
                float flicker = 0.75f + 0.25f * Mathf.Sin(time * 17f + i);
                vein.SetAlpha(Mathf.Clamp01(charge * 1.5f) * flicker);
            }
        }

        public void Dispose()
        {
            if (sound) Object.Destroy(sound.gameObject);
            Kill(orb);
            Kill(halo);
            Kill(swirl);
            Kill(ring);
            Kill(aura);
            foreach (Fx bolt in handBolts) Kill(bolt);
            foreach (Fx vein in veins) Kill(vein);
            handBolts.Clear();
            veins.Clear();
            veinLimbs.Clear();
        }

        private static void Kill(Fx fx)
        {
            if (fx) fx.Kill();
        }
    }
}
