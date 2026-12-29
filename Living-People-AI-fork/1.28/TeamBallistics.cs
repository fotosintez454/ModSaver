using System;
using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    public static class TeamBallistics
    {
        public static PersonBehaviour ActiveShooter { get; private set; }
        private static TeamBulletWorld world;
        public static void Install()
        {
            ModAPI.OnGunShot -= BeforeShot;
            ModAPI.OnGunShot += BeforeShot;
        }
        private static void BeforeShot(object sender, FirearmBehaviour gun)
        {
            if (!gun || gun.BallisticsEmitter == null || !gun.Cartridge) return;
            Perception.Tick();
            var shooter = Perception.HolderOf(gun.Phys);
            if (!shooter || !shooter.GetComponent<AwarenessBrain>()) return;
            if (!world) world = new GameObject("Living People team projectiles").AddComponent<TeamBulletWorld>();
            var relay = gun.GetComponent<TeamGunRelay>();
            if (!relay) relay = gun.gameObject.AddComponent<TeamGunRelay>();
            relay.Begin(gun, shooter, world);
        }
        public static void ApplyNativeImpact(BallisticsEmitter emitter, PersonBehaviour shooter, Vector2 start, Vector2 direction)
        {
            var restore = new List<Collider2D>();
            var previous = ActiveShooter;
            try
            {
                ActiveShooter = shooter;
                foreach (var other in Perception.People)
                {
                    if (!other || !TeamRules.Allies(shooter, other) || other.Limbs == null) continue;
                    foreach (var limb in other.Limbs)
                        if (limb) foreach (var c in limb.GetComponents<Collider2D>())
                            if (c && c.enabled) { restore.Add(c); c.enabled = false; }
                }
                emitter.Emit(start, direction);
            }
            finally
            {
                foreach (var c in restore) if (c) c.enabled = true;
                ActiveShooter = previous;
            }
        }
    }

    public sealed class TeamGunRelay : MonoBehaviour
    {
        private FirearmBehaviour gun;
        private PersonBehaviour shooter;
        private TeamBulletWorld world;
        private BallisticsEmitter suppressed;
        private uint iterations;
        private bool pending;
        public void Begin(FirearmBehaviour source, PersonBehaviour owner, TeamBulletWorld runner)
        {
            Restore();
            if (gun != source)
            {
                if (gun) gun.OnFire.RemoveListener(Finished);
                gun = source;
                gun.OnFire.AddListener(Finished);
            }
            shooter = owner; world = runner;
            suppressed = gun.BallisticsEmitter;
            iterations = suppressed.MaxBallisticsIterations;
            pending = true;
            suppressed.MaxBallisticsIterations = 0;
        }
        private void Finished()
        {
            if (!pending) return;
            Restore();
            if (gun && world && gun.Cartridge) world.Fire(gun, shooter);
        }
        private void Restore()
        {
            if (pending && suppressed != null) suppressed.MaxBallisticsIterations = iterations;
            pending = false; suppressed = null;
        }
        private void LateUpdate() { Restore(); }
        private void OnDisable() { Restore(); }
        private void OnDestroy() { Restore(); if (gun) gun.OnFire.RemoveListener(Finished); }
    }

    public sealed class TeamBulletWorld : MonoBehaviour
    {
        private sealed class Bullet
        {
            public PersonBehaviour Shooter;
            public PhysicalBehaviour Gun;
            public Vector2 Position, Direction;
            public float Speed, Energy = 1f, Distance, Range, Age, BaseDamage, Drop, Ricochet;
            public int Impacts;
            public bool Instant;
            public LayerMask Mask;
            public Collider2D Inside;
            public Cartridge Cartridge;
            public BallisticsEmitter Impact;
        }
        private readonly List<Bullet> bullets = new List<Bullet>();
        private readonly RaycastHit2D[] hits = new RaycastHit2D[128];
        private readonly List<Retired> retired = new List<Retired>();
        private sealed class Retired { public Bullet Bullet; public float Until; }
        public void Fire(FirearmBehaviour gun, PersonBehaviour shooter)
        {
            var source = gun.BallisticsEmitter;
            if (source == null || !gun.Cartridge) return;
            for (int i=0; i<gun.BulletsPerShot; i++)
            {
                float spread = gun.InitialInaccuracy;
                foreach (float multiplier in gun.InaccuracyMultipliers) spread *= multiplier;
                var direction = (gun.BarrelDirection + UnityEngine.Random.insideUnitCircle * Mathf.Max(0.0025f, spread)).normalized;
                var cartridge = UnityEngine.Object.Instantiate(gun.Cartridge);
                var emitter = new BallisticsEmitter(this, cartridge);
                emitter.MaxBallisticsIterations = 1;
                emitter.MaxRange = 0.12f;
                emitter.MaxTotalDistance = source.MaxTotalDistance;
                emitter.LayersToHit = source.LayersToHit;
                emitter.WaterLayer = source.WaterLayer;
                emitter.DoTraversal = false;
                emitter.RicochetChanceMultiplier = 0f;
                emitter.MaterialHardnessMultiplier = source.MaterialHardnessMultiplier;
                emitter.ImpactForceMultiplier = source.ImpactForceMultiplier;
                emitter.ThicknessStepSize = source.ThicknessStepSize;
                emitter.TracerWidth = source.TracerWidth;
                emitter.Charge = source.Charge;
                emitter.ExplosiveRound = source.ExplosiveRound;
                emitter.ExplosiveRoundParams = source.ExplosiveRoundParams;
                emitter.ExplodeAtHitPoint = source.ExplodeAtHitPoint;
                emitter.BulletEntryCallback = source.BulletEntryCallback;
                emitter.BulletExitCallback = source.BulletExitCallback;
                emitter.BulletEntryEvent = source.BulletEntryEvent;
                bullets.Add(new Bullet {
                    Shooter=shooter, Gun=gun.Phys, Position=gun.BarrelPosition, Direction=direction,
                    Speed=Mathf.Max(30f, source.MaxRange * 60f * Mathf.Sqrt(Mathf.Clamp(cartridge.StartSpeed / 1000f, 0.05f, 1f))),
                    Range=Mathf.Max(1f, source.MaxTotalDistance), BaseDamage=cartridge.Damage,
                    Drop=source.BulletDropMultiplier, Ricochet=source.RicochetChanceMultiplier,
                    Instant=!source.DoTraversal, Mask=source.LayersToHit, Cartridge=cartridge, Impact=emitter
                });
            }
        }
        private void Update()
        {
            if (Time.deltaTime <= 0f) return;
            for (int i=bullets.Count-1; i>=0; i--)
            {
                var b = bullets[i];
                bool keep = false;
                try { keep = Step(b); }
                catch (Exception e) { Debug.LogError("Living People projectile: " + e.Message); }
                if (!keep) { retired.Add(new Retired { Bullet=b, Until=Time.time+1f }); bullets.RemoveAt(i); }
            }
            for (int i=retired.Count-1; i>=0; i--)
                if (Time.time >= retired[i].Until) { Release(retired[i].Bullet); retired.RemoveAt(i); }
        }
        private bool Step(Bullet b)
        {
            b.Age += Time.deltaTime;
            if (b.Age > 15f || b.Distance >= b.Range || b.Energy < 0.03f || b.Impacts >= 32) return false;
            float budget = Mathf.Min(b.Range-b.Distance, b.Instant ? b.Range : b.Speed * Time.deltaTime);
            if (!b.Instant) b.Direction = (b.Direction + Physics2D.gravity * b.Drop * Time.deltaTime / Mathf.Max(1f,b.Speed)).normalized;
            for (int step=0; step<64 && budget>0.0001f; step++)
            {
                if (b.Inside)
                {
                    if (TeamRules.Allies(b.Shooter, b.Inside.GetComponentInParent<PersonBehaviour>())) b.Inside = null;
                    else if (!b.Inside.OverlapPoint(b.Position)) b.Inside = null;
                    else
                    {
                        float move = Mathf.Min(budget,0.08f);
                        var material = b.Inside.GetComponent<PhysicalBehaviour>();
                        float absorption = material && material.Properties ? material.Properties.BulletSpeedAbsorptionPower : 5f;
                        b.Energy -= move * Mathf.Max(0.15f,absorption) * 0.12f;
                        b.Position += b.Direction*move; b.Distance += move; budget -= move;
                        if (b.Energy < 0.03f) return false;
                        continue;
                    }
                }
                RaycastHit2D hit;
                if (!FindHit(b,budget,out hit)) { b.Position += b.Direction*budget; b.Distance += budget; return b.Distance < b.Range; }
                b.Position = hit.point; b.Distance += hit.distance; budget -= hit.distance;
                var physical = hit.collider.GetComponent<PhysicalBehaviour>();
                if (!physical) return false;
                float distance = Mathf.Max(0.001f,b.Distance);
                float falloff = Mathf.Clamp(1.5f/distance + 0.7f/Mathf.Lerp(distance,0.8f,0.992f),0.5f,10f);
                b.Cartridge.Damage = b.BaseDamage * falloff * Mathf.Clamp01(b.Energy) / 10f;
                TeamBallistics.ApplyNativeImpact(b.Impact,b.Shooter,hit.point-b.Direction*0.025f,b.Direction);
                b.Impacts++;
                if (b.Impact.ExplosiveRound) return false;
                float softness = physical.Properties ? Mathf.Clamp01(physical.Properties.Softness+physical.Properties.Brittleness) : 0f;
                float glance = 1f-(softness*150f+Mathf.Abs(Vector2.Dot(hit.normal,b.Direction)));
                if (glance > 0.05f && UnityEngine.Random.value < glance*b.Ricochet)
                {
                    b.Direction = Vector2.Reflect(b.Direction,hit.normal).normalized;
                    b.Energy *= 0.65f; b.Position += b.Direction*0.025f; budget -= 0.025f;
                    continue;
                }
                if (!physical.BulletPenetration) return false;
                b.Inside = hit.collider;
                b.Position += b.Direction*0.005f; b.Distance += 0.005f; budget -= 0.005f;
            }
            return b.Distance < b.Range && b.Energy >= 0.03f;
        }
        private bool FindHit(Bullet b,float range,out RaycastHit2D best)
        {
            int count = Physics2D.RaycastNonAlloc(b.Position,b.Direction,hits,range,b.Mask,-0.1f,0.1f);
            RaycastHit2D[] candidates = hits;
            if (count == hits.Length) { candidates=Physics2D.RaycastAll(b.Position,b.Direction,range,b.Mask,-0.1f,0.1f);count=candidates.Length; }
            best = new RaycastHit2D(); float nearest = float.PositiveInfinity;
            for (int i=0;i<count;i++)
            {
                var h=candidates[i];var c=h.collider;
                if (!c || c.isTrigger || (b.Gun && c.transform.IsChildOf(b.Gun.transform))) continue;
                var person=c.GetComponentInParent<PersonBehaviour>();
                if (person && (person==b.Shooter || TeamRules.Allies(b.Shooter,person))) continue;
                if (h.distance<nearest) {nearest=h.distance;best=h;}
            }
            return best.collider;
        }
        private void Release(Bullet b) { if(b.Impact!=null)b.Impact.Dispose();if(b.Cartridge)UnityEngine.Object.Destroy(b.Cartridge); }
        private void OnDestroy()
        {
            foreach(var b in bullets)Release(b);
            foreach(var r in retired)Release(r.Bullet);
            bullets.Clear();retired.Clear();
        }
    }
}
