using System;
using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    public enum DistressMode { None, WoundCare, FireRun, FireDrop, ReactiveGuard }

    public partial class DistressController : MonoBehaviour
    {
        public DistressMode Mode { get; private set; }
        public bool IsBusy { get { return Mode != DistressMode.None; } }
        private PersonBehaviour person;
        private AwarenessBrain brain;
        private CombatController combat;
        private LimbBehaviour head;
        private LimbBehaviour torso;
        private RagdollPose pose;
        private int poseIndex = -1;
        private float until;
        private float pauseUntil;
        private float nextScan;
        private float direction;
        private float phase;
        public float GroundRiseChance = 0.35f;
        private bool groundEpisode, tryingRise, injuryWalking;
        private float groundChoiceAt, riseStarted, rubAt, rubUntil;
        private Vector2 woundLocal;
        private LimbBehaviour wound;
        private Arm arm;
        private readonly List<Arm> arms = new List<Arm>();
        private readonly Dictionary<LimbBehaviour, float> health = new Dictionary<LimbBehaviour, float>();
        private readonly Dictionary<LimbBehaviour, float> restedUntil = new Dictionary<LimbBehaviour, float>();
        private sealed class Arm
        {
            public LimbBehaviour Upper;
            public LimbBehaviour Lower;
            public GripBehaviour Grip;
        }
        private void Start()
        {
            person = GetComponent<PersonBehaviour>();
            brain = GetComponent<AwarenessBrain>();
            if (!person || person.Limbs == null) { enabled = false; return; }
            phase = UnityEngine.Random.Range(0f, 20f);
            if (person.Poses != null)
            {
                poseIndex = person.Poses.FindIndex(p => p != null && p.Name == "Natural Motion distress");
                if (poseIndex >= 0 && person.OverridePoseIndex == poseIndex)
                { person.OverridePoseIndex = -1; person.DesiredWalkingDirection = 0f; }
            }
            foreach (var limb in person.Limbs)
            {
                if (!limb) continue;
                string n = limb.name.ToLowerInvariant();
                health[limb] = limb.Health;
                if (n == "head") head = limb;
                if (n == "upperbody") torso = limb;
                if (!n.Contains("upperarm")) continue;
                string lowerName = n.Replace("upperarm", "lowerarm");
                foreach (var lower in person.Limbs)
                    if (lower && lower.name.ToLowerInvariant() == lowerName && lower.GripBehaviour)
                        arms.Add(new Arm { Upper = limb, Lower = lower, Grip = lower.GripBehaviour });
            }
        }
        private bool Conscious()
        {
            return person && head && person.IsAlive() && !person.Braindead && !person.BrainDamaged
                && person.Consciousness > 0.35f && person.ShockLevel < 0.95f && person.SeizureTime <= 0f;
        }
        private bool Usable(LimbBehaviour limb)
        {
            return limb && !limb.IsDismembered && !limb.Broken && !limb.Frozen
                && !limb.IsParalysed && limb.Health > 1f && limb.Numbness < 0.85f
                && limb.CirculationBehaviour && limb.CirculationBehaviour.HasCirculation
                && limb.CirculationBehaviour.BloodFlow > 0.25f;
        }
        private bool Usable(Arm a)
        {
            return a != null && Usable(a.Upper) && Usable(a.Lower)
                && a.Upper.Joint && a.Lower.Joint && a.Grip && !a.Grip.isHolding;
        }
        private bool Burning()
        {
            foreach (var l in person.Limbs)
                if (l && !l.IsDismembered && l.PhysicalBehaviour && l.PhysicalBehaviour.OnFire) return true;
            return false;
        }
        public void YieldToArmedCombat() { Stop(); }
        public void ResetForCombatActivation()
        {
            Stop();
            pauseUntil = 0f; nextScan = 0f;
            restedUntil.Clear();
        }
        private bool SignificantInjury()
        {
            if (person.PainLevel > 0.45f || person.ShockLevel > 0.5f) return true;
            foreach (var l in person.Limbs)
                if (l && (l.Broken || l.IsDismembered
                    || l.Health < l.InitialHealth * 0.8f
                    || (l.CirculationBehaviour && l.CirculationBehaviour.BleedingRate > 0.05f))) return true;
            return false;
        }
        private void Update()
        {
            if (!person || !brain || !torso || !head || Time.deltaTime <= 0f) return;
            if (!combat) combat = GetComponent<CombatController>();
            if (combat && combat.ActivationPending) return;
            if (combat && combat.WantsArmedCombat) { Stop(); return; }
            bool manual = person.OverridePoseIndex != -1 && person.OverridePoseIndex != poseIndex
                && !brain.OwnsThreatPose() && !(combat && combat.OwnsPose());
            if (!Conscious() || manual) { Stop(); return; }
            bool burning = Burning();
            ObserveImpacts();
            bool combatRequested = brain.AggressionChosen && brain.Personality == Temperament.Aggressive;
            if (combatRequested && !burning && !SignificantInjury()) { Stop(); return; }
            if (burning)
            {
                if (Mode != DistressMode.FireRun && Mode != DistressMode.FireDrop)
                    BeginFire();
                else if (Time.time >= until) BeginFire();
            }
            else if (Mode == DistressMode.FireRun || Mode == DistressMode.FireDrop)
            {
                Stop();
                pauseUntil = Time.time + UnityEngine.Random.Range(0.3f, 1f);
            }
            if (!burning && Mode == DistressMode.None && Time.time >= nextScan)
            {
                nextScan = Time.time + 0.25f;
                FindWound();
            }
            if (!burning && Mode == DistressMode.None && Time.time < guardUntil)
            {
                brain.SuspendForDistress();
                if (PrepareProtectiveRest()) { Mode = DistressMode.ReactiveGuard; until = guardUntil; }
            }
            if (Mode == DistressMode.ReactiveGuard)
            {
                until = Mathf.Max(until, guardUntil);
                if (Time.time >= until) { Stop(); return; }
                DynamicProtection();
            }
            else if (Mode == DistressMode.WoundCare)
            {
                bool recovered = wound && !wound.Broken && wound.Health >= wound.InitialHealth * 0.99f
                    && (!wound.CirculationBehaviour || wound.CirculationBehaviour.BleedingRate < 0.05f)
                    && person.PainLevel < 0.1f;
                if (!wound || wound.IsDismembered || !Usable(arm) || recovered || Time.time >= until)
                {
                    if (wound) restedUntil[wound] = Time.time + UnityEngine.Random.Range(0.8f, 4f);
                    Stop();
                    pauseUntil = Time.time + UnityEngine.Random.Range(0.35f, 1.25f);
                    return;
                }
                UpdateGroundCare();
                ReachWound();
                if (Mode == DistressMode.WoundCare) DynamicProtection();
            }
            else if (Mode == DistressMode.FireRun)
            {
                if (!CanRun(direction)) { BeginDrop(); }
                else
                {
                    pose.AnimationSpeedMultiplier = Mathf.Abs(pose.AnimationSpeedMultiplier)
                        * MotorSpace.WalkDirection(person, direction);
                    person.DesiredWalkingDirection = 1f;
                }
            }
            else if (Mode == DistressMode.FireDrop) Struggle();
            if (IsBusy && poseIndex >= 0) person.OverridePoseIndex = poseIndex;
        }
        private void FindWound()
        {
            LimbBehaviour best = null;
            Arm bestArm = null;
            float bestScore = 0.12f;
            foreach (var limb in person.Limbs)
            {
                if (!limb || limb.IsDismembered || !limb.Collider) continue;
                float previous;
                if (!health.TryGetValue(limb, out previous)) previous = limb.Health;
                float newDamage = Mathf.Max(0f, previous - limb.Health) / Mathf.Max(1f, limb.InitialHealth);
                health[limb] = limb.Health;
                bool fresh = newDamage > 0.025f;
                float wait;
                if (!fresh && (Time.time < pauseUntil || (restedUntil.TryGetValue(limb, out wait) && Time.time < wait))) continue;
                float bleeding = limb.CirculationBehaviour ? Mathf.Max(0f, limb.CirculationBehaviour.BleedingRate) : 0f;
                float deficit = Mathf.Clamp01(1f - limb.Health / Mathf.Max(1f, limb.InitialHealth));
                float score = Mathf.Min(3f, bleeding) * 1.5f + deficit * 0.8f + newDamage * 5f
                    + (limb.Broken ? 0.35f : 0f);
                if (limb == torso && person.PainLevel > 0.45f) score += person.PainLevel * 0.35f;
                foreach (var a in arms)
                {
                    if (!Usable(a) || limb == a.Upper || limb == a.Lower) continue;
                    Vector2 shoulder = a.Upper.transform.TransformPoint(a.Upper.Joint.anchor);
                    Vector2 elbow = a.Lower.transform.TransformPoint(a.Lower.Joint.anchor);
                    Vector2 hand = a.Lower.transform.TransformPoint(a.Grip.GripPosition);
                    Vector2 target = WoundPosition(limb, hand);
                    float reach = Vector2.Distance(shoulder, elbow) + Vector2.Distance(elbow, hand);
                    if (reach < 0.05f || (Vector2.Distance(shoulder, target) > reach * 1.1f && !DownOnGround())) continue;
                    float priority = score / (1f + Vector2.Distance(hand, target));
                    if (priority > bestScore) { bestScore = priority; best = limb; bestArm = a; }
                }
            }
            if (!best) return;
            brain.SuspendForDistress();
            wound = best;
            arm = bestArm;
            Vector2 careHand = arm.Lower.transform.TransformPoint(arm.Grip.GripPosition);
            woundLocal = wound.transform.InverseTransformPoint(WoundPosition(wound, careHand));
            rubAt = Time.time + UnityEngine.Random.Range(0.8f, 2.5f);
            rubUntil = 0f;
            groundEpisode = false; groundChoiceAt = 0f; injuryWalking = false;
            if (!PrepareProtectiveRest()) return;
            Mode = DistressMode.WoundCare;
            float temperament = brain.Personality == Temperament.Defiant ? 0.75f
                : brain.Personality == Temperament.Submissive ? 1.2f : 1f;
            until = Time.time + Mathf.Clamp(UnityEngine.Random.Range(1.6f, 5.8f)
                * temperament + Mathf.Min(2f, bestScore * 0.4f), 1.2f, 9f);
            SeedArmAngle(arm.Upper);
            SeedArmAngle(arm.Lower);
        }
        private Vector2 WoundPosition(LimbBehaviour limb, Vector2 hand)
        {
            var blood = limb.CirculationBehaviour;
            if (blood && blood.BleedingParticles != null)
                foreach (var particle in blood.BleedingParticles)
                    if (particle && particle.activeInHierarchy
                        && Vector2.Distance(particle.transform.position, limb.transform.position) < 0.6f)
                        return particle.transform.position;
            return limb.Collider ? limb.Collider.ClosestPoint(hand) : (Vector2)limb.transform.position;
        }
        private void ReachWound()
        {
            Vector2 shoulder = arm.Upper.transform.TransformPoint(arm.Upper.Joint.anchor);
            Vector2 elbow = arm.Lower.transform.TransformPoint(arm.Lower.Joint.anchor);
            Vector2 hand = arm.Lower.transform.TransformPoint(arm.Grip.GripPosition);
            Vector2 target = wound.transform.TransformPoint(woundLocal);
            float a = Vector2.Distance(shoulder, elbow), b = Vector2.Distance(elbow, hand);
            if (a < 0.01f || b < 0.01f) { Stop(); return; }
            if (Time.time >= rubAt)
            {
                rubUntil = Time.time + UnityEngine.Random.Range(0.4f, 1.1f);
                rubAt = rubUntil + UnityEngine.Random.Range(1.2f, 3.8f);
            }
            if (Time.time < rubUntil)
            {
                Vector2 tangent = wound.transform.up;
                target += tangent * Mathf.Sin((rubUntil-Time.time)*12f) * (a+b)*0.035f;
                if (wound.Collider) target = wound.Collider.ClosestPoint(target);
            }
            float bestCost = float.PositiveInfinity;
            float upperTarget = arm.Upper.Joint.jointAngle, lowerTarget = arm.Lower.Joint.jointAngle;
            Vector2 ur = CareRange(arm.Upper), lr = CareRange(arm.Lower);
            float currentU = DirectionAngle(elbow-shoulder), currentL = DirectionAngle(hand-elbow);
            for (int i=0; i<=24; i++)
                for (int j=0; j<=24; j++)
                {
                    float u = Mathf.Lerp(ur.x, ur.y, i/24f), l = Mathf.Lerp(lr.x, lr.y, j/24f);
                    float du = arm.Upper.Joint.jointAngle-u;
                    float dl = arm.Lower.Joint.jointAngle-l;
                    float ua = currentU+du, la = currentL+du+dl;
                    Vector2 e = shoulder + CareDirection(ua)*a;
                    Vector2 h = e + CareDirection(la)*b;
                    float bend = Mathf.Abs(Mathf.DeltaAngle(ua,la))/180f;
                    float cost = (h-target).sqrMagnitude*12f + (e-target).sqrMagnitude*0.65f
                        + (1f-bend)*(a+b)*(a+b)*0.12f
                        + (Mathf.Abs(du)+Mathf.Abs(dl))*(a+b)*(a+b)*0.0001f;
                    if (cost < bestCost) { bestCost=cost; upperTarget=u; lowerTarget=l; }
                }
            SetJointTarget(arm.Upper, upperTarget, 260f);
            SetJointTarget(arm.Lower, lowerTarget, 340f);
            float gaze = brain.HeadPoseToward(target);
            if (head.Joint) SetJointTarget(head, head.Joint.referenceAngle + gaze * Facing(), Mathf.Clamp(brain.HeadTurnSpeed, 1f, 60f));
        }
        private static Vector2 CareDirection(float degrees)
        { float r=degrees*Mathf.Deg2Rad; return new Vector2(Mathf.Cos(r),Mathf.Sin(r)); }
        private static Vector2 CareRange(LimbBehaviour limb)
        {
            if (!limb.Joint.useLimits)
                return new Vector2(limb.Joint.jointAngle-150f,limb.Joint.jointAngle+150f);
            return new Vector2(Limit(limb,limb.Joint.limits.min),Limit(limb,limb.Joint.limits.max));
        }
        private bool DownOnGround()
        {
            bool contact=false;
            foreach (var l in person.Limbs) if (l && !l.IsDismembered && l.IsOnFloor) contact=true;
            return contact && (torso.IsOnFloor || Mathf.Abs(Mathf.DeltaAngle(0f,torso.transform.eulerAngles.z)) > 45f);
        }
        private void GroundPose(PoseState state)
        {
            if (!PreparePose(state)) return;
            person.DesiredWalkingDirection=0f;
            if (!tryingRise)
            { foreach (var l in person.Limbs) if (l && l.Joint) SeedArmAngle(l);
              pose.ShouldStandUpright=false; pose.UprightForceMultiplier=0f; pose.ShouldStumble=false; }
            else pose.UprightForceMultiplier *= 0.45f;
            foreach (var l in person.Limbs)
                if (l && l.Joint && !Usable(l)) SeedArmAngle(l);
            if (Usable(arm)) { SeedArmAngle(arm.Upper); SeedArmAngle(arm.Lower); }
        }
        private void UpdateGroundCare()
        {
            bool down=DownOnGround();
            if (!groundEpisode && !down) return;
            if (groundEpisode && !down && Time.time >= groundChoiceAt)
            {
                groundEpisode=false; tryingRise=false; injuryWalking=false;
                person.DesiredWalkingDirection=0f;
                PreparePose(PoseState.Rest);
                return;
            }
            groundEpisode=true;
            if (Time.time >= groundChoiceAt)
            {
                tryingRise=UnityEngine.Random.value < Mathf.Clamp01(GroundRiseChance);
                injuryWalking=false; riseStarted=Time.time;
                groundChoiceAt=Time.time+UnityEngine.Random.Range(2.5f,5.5f);
                until=Mathf.Max(until,groundChoiceAt+0.1f);
                direction=UnityEngine.Random.value < 0.5f ? -1f : 1f;
                GroundPose(tryingRise ? PoseState.Sitting : PoseState.Rest);
            }
            if (!tryingRise) { person.DesiredWalkingDirection=0f; return; }
            if (Time.time-riseStarted < 0.75f) return;
            if (pose.State == PoseState.Sitting) GroundPose(PoseState.Rest);
            if (!down && CanRun(direction))
            {
                if (!injuryWalking) { GroundPose(PoseState.Walking); injuryWalking=true; }
                pose.AnimationSpeedMultiplier=Mathf.Abs(pose.AnimationSpeedMultiplier)*MotorSpace.WalkDirection(person,direction);
                person.DesiredWalkingDirection=1f;
            }
            else if (injuryWalking) { injuryWalking=false; GroundPose(PoseState.Rest); }
        }
        private static float DirectionAngle(Vector2 v) { return Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg; }
        private float Facing() { return person.AngleOffset < 0f ? -1f : 1f; }
        private static float Limit(LimbBehaviour limb, float target)
        {
            if (!limb.Joint.useLimits) return target;
            var limits = limb.Joint.limits;
            float margin = Mathf.Min(1f, (limits.max - limits.min) * 0.1f);
            return Mathf.Clamp(target, limits.min + margin, limits.max - margin);
        }
        private void SeedArmAngle(LimbBehaviour limb)
        {
            for (int i = 0; i < pose.Angles.Count; i++)
            {
                var lp = pose.Angles[i];
                if (lp.Limb != limb) continue;
                lp.Animated = false;
                lp.Angle = (limb.Joint.jointAngle - limb.Joint.referenceAngle) / Facing();
                pose.Angles[i] = lp; pose.AngleDictionary[limb] = lp;
            }
        }
        private void SetJointTarget(LimbBehaviour limb, float jointAngle, float speed)
        {
            if (!limb || !limb.Joint || !Usable(limb)) return;
            float desired = (Limit(limb, jointAngle) - limb.Joint.referenceAngle) / Facing();
            for (int i = 0; i < pose.Angles.Count; i++)
            {
                var lp = pose.Angles[i];
                if (lp.Limb != limb) continue;
                lp.Animated = false;
                lp.Angle = Mathf.MoveTowards(lp.Angle, desired, speed * Time.deltaTime);
                pose.Angles[i] = lp; pose.AngleDictionary[limb] = lp;
            }
        }
        private bool CanRun(float dir)
        {
            if (person.Consciousness < 0.8f || !brain.HasSafeDistressRoute(dir) || Mathf.Abs(Mathf.DeltaAngle(0f, torso.transform.eulerAngles.z)) > 35f) return false;
            bool grounded = false;
            foreach (var limb in person.Limbs)
            {
                if (!limb) continue;
                string n = limb.name.ToLowerInvariant();
                if ((n.Contains("leg") || n.Contains("foot")) && !Usable(limb)) return false;
                if (n.Contains("foot") && limb.IsOnFloor) grounded = true;
            }
            return grounded;
        }
        private void BeginFire()
        {
            brain.SuspendForDistress();
            float runChance = brain.Personality == Temperament.Skittish ? 0.7f : 0.5f;
            direction = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            if (!CanRun(direction)) direction = -direction;
            if (UnityEngine.Random.value < runChance && CanRun(direction) && PreparePose(PoseState.Walking))
            {
                Mode = DistressMode.FireRun;
                pose.AnimationSpeedMultiplier *= 1.35f;
                until = Time.time + UnityEngine.Random.Range(1.2f, 3.8f);
            }
            else BeginDrop();
        }
        private void BeginDrop()
        {
            if (!PrepareProtectiveRest()) { Stop(); return; }
            Mode = DistressMode.FireDrop;
            pose.ShouldStandUpright = false;
            pose.ShouldStumble = false;
            pose.UprightForceMultiplier = 0f;
            until = Time.time + UnityEngine.Random.Range(1.3f, 3.6f);
        }
        private void Struggle()
        {
            float wave = Mathf.Sin(Time.time * 3.5f + phase);
            foreach (var limb in person.Limbs)
            {
                if (!limb || !limb.Joint) continue;
                string n = limb.name.ToLowerInvariant();
                float target;
                if (n.Contains("upperleg")) target = 25f + wave * 12f;
                else if (n.Contains("lowerleg")) target = -65f - wave * 15f;
                else if (n.Contains("upperarm")) target = 55f + wave * (n.Contains("front") ? 20f : -20f);
                else if (n.Contains("lowerarm")) target = 40f - wave * 15f;
                else continue;
                bool occupied = false;
                foreach (var a in arms)
                    if ((limb == a.Upper || limb == a.Lower) && a.Grip && a.Grip.isHolding) occupied = true;
                if (occupied) continue;
                SetJointTarget(limb, limb.Joint.referenceAngle + target * Facing(), 85f);
            }
        }
        private bool PreparePose(PoseState state)
        {
            if (person.LinkedPoses == null || person.Poses == null) return false;
            RagdollPose src;
            if (!person.LinkedPoses.TryGetValue(state, out src)) return false;
            pose = new RagdollPose { Name = "Natural Motion distress", State = src.State,
                Rigidity = src.Rigidity, ForceMultiplier = src.ForceMultiplier,
                ShouldStandUpright = src.ShouldStandUpright, ShouldStumble = src.ShouldStumble,
                DragInfluence = src.DragInfluence, UprightForceMultiplier = src.UprightForceMultiplier,
                AnimationSpeedMultiplier = src.AnimationSpeedMultiplier,
                Angles = new List<RagdollPose.LimbPose>(src.Angles) };
            pose.ConstructDictionary();
            if (poseIndex < 0)
                poseIndex = person.Poses.FindIndex(p => p != null && p.Name == "Natural Motion distress");
            if (poseIndex < 0) { poseIndex = person.Poses.Count; person.Poses.Add(pose); }
            else person.Poses[poseIndex] = pose;
            return true;
        }
        private void Stop()
        {
            if (person && person.OverridePoseIndex == poseIndex && poseIndex >= 0)
            { person.OverridePoseIndex = -1; person.DesiredWalkingDirection = 0f; }
            Mode = DistressMode.None;
            wound = null; arm = null; groundEpisode=false; tryingRise=false; injuryWalking=false;
        }
        private void OnDisable() { Stop(); }
        private void OnDestroy() { Stop(); }
    }
}
