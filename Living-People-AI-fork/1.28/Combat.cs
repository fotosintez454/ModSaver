using System;
using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    public partial class CombatController : MonoBehaviour
    {
        public float HeadAimPercent = 15f;
        public float UpperTorsoAimPercent = 35f;
        public float MiddleTorsoAimPercent = 30f;
        public float LowerTorsoAimPercent = 20f;
        public float EngagementRange = 10f;
        public int RangeTuningVersion;
        public float GunRaiseSpeed = 420f;
        public bool IsBusy { get; private set; }
        private PersonBehaviour person;
        private AwarenessBrain brain;
        private DistressController distress;
        private LimbBehaviour torso, head;
        private PersonBehaviour enemy;
        private readonly List<Arm> arms = new List<Arm>();
        private readonly RaycastHit2D[] rays = new RaycastHit2D[32];
        private Arm activeArm;
        private RagdollPose pose;
        private int poseIndex = -1;
        private PoseState baseState;
        private float scanAt, lockUntil, shotAt, phaseUntil, aimUntil, nextArmChoice;
        private int strikePhase;
        private bool overhead;
        private Vector2 aimOffset;
        private LimbBehaviour aimLimb;
        private readonly List<LimbBehaviour> aimCandidates = new List<LimbBehaviour>();
        private readonly List<Vector2> aimOffsets = new List<Vector2>();
        private readonly List<float> aimWeights = new List<float>();
        private float aimTolerance;
        private float gunDriveUntil, gunUpper, gunLower, aimProgressAt, bestAimError = 180f, lastFooting = -10f;
        private Arm gunDrivenArm;
        private sealed class Arm
        {
            public LimbBehaviour Upper, Lower;
            public GripBehaviour Grip;
        }
        private bool initialized;
        private bool activationPending;
        public bool ActivationPending { get { return activationPending; } }
        private bool meleePlanted;
        private float initializeAt;
        public string ActivationStatus = "Waiting for initialization";
        private void Start() { if (!initialized) InitializeCombat(); }
        public void ActivateAggressive()
        {
            enabled = true;
            activationPending = true;
            ActivationStatus = "Activation queued: waiting for mouse release";
        }
        private void LateUpdate()
        {
            if (!activationPending) return;
            if (!brain) brain = GetComponent<AwarenessBrain>();
            if (!brain || !brain.AggressionChosen || brain.Personality != Temperament.Aggressive)
            { activationPending = false; return; }
            if (!person) person = GetComponent<PersonBehaviour>();
            if (Time.deltaTime <= 0f || Input.GetMouseButton(0)) return;
            initialized = false;
            Cancel();
            InitializeCombat();
            if (!initialized) { ActivationStatus = "Waiting for human initialization"; return; }
            brain.SuspendForCombat();
            if (distress) distress.ResetForCombatActivation();
            person.OverridePoseIndex = -1;
            person.DesiredWalkingDirection = 0f;
            enemy = null; activeArm = null; aimLimb = null;
            scanAt = lockUntil = shotAt = phaseUntil = aimUntil = nextArmChoice = 0f;
            bestAimError = 180f; aimProgressAt = Time.time;
            lastFooting = LegsWork() ? Time.time : -10f;
            motionWeapon = null; motionStyle = AttackMotion.Punch;
            activationPending = false;
            ActivationStatus = "Enabled: searching for a visible target";
        }
        private void InitializeCombat()
        {
            person = GetComponent<PersonBehaviour>();
            if (RangeTuningVersion < 1)
            { if (Mathf.Approximately(EngagementRange, 8f)) EngagementRange = 10f; RangeTuningVersion = 1; }
            if (PunchCadenceVersion < 1)
            {
                if (Mathf.Approximately(PunchStrikeSeconds, 0.12f)) PunchStrikeSeconds = 0.10f;
                PunchCadenceVersion = 1;
            }
            brain = GetComponent<AwarenessBrain>();
            distress = GetComponent<DistressController>();
            aimTolerance = UnityEngine.Random.Range(5f, 10f);
            if (!person || person.Limbs == null || person.Limbs.Length == 0) return;
            arms.Clear(); torso = null; head = null; poseIndex = -1;
            foreach (var limb in person.Limbs)
            {
                if (!limb) continue;
                string n = limb.name.ToLowerInvariant();
                if (n == "upperbody") torso = limb;
                if (limb.HasBrain) head = limb;
                if (!n.Contains("upperarm")) continue;
                foreach (var lower in person.Limbs)
                    if (lower && lower.name.ToLowerInvariant() == n.Replace("upperarm", "lowerarm") && lower.GripBehaviour)
                        arms.Add(new Arm { Upper = limb, Lower = lower, Grip = lower.GripBehaviour });
            }
            if (person.Poses != null)
            {
                poseIndex = person.Poses.FindIndex(p => p != null && p.Name == "Living People combat");
                if (poseIndex >= 0 && person.OverridePoseIndex == poseIndex) person.OverridePoseIndex = -1;
            }
            initialized = brain && torso && arms.Count > 0;
        }
        public bool OwnsPose() { return person && IsBusy && poseIndex >= 0 && person.OverridePoseIndex == poseIndex; }
        private bool Usable(LimbBehaviour l)
        {
            return l && l.Joint && !l.Broken && !l.Frozen && !l.IsDismembered && !l.IsParalysed
                && l.Health > 1f && l.Numbness < 0.85f && l.CirculationBehaviour
                && l.CirculationBehaviour.HasCirculation && l.CirculationBehaviour.BloodFlow > 0.25f;
        }
        private bool Usable(Arm a) { return a != null && (Held(a) && Held(a).GetComponent<FirearmBehaviour>()
            ? GunLimbWorks(a.Upper) && GunLimbWorks(a.Lower) : Usable(a.Upper) && Usable(a.Lower)); }
        private PhysicalBehaviour Held(Arm a) { return a != null && a.Grip && a.Grip.isHolding ? a.Grip.CurrentlyHolding : null; }
        private void Update()
        {
            if (activationPending) return;
            if (!initialized || !person || !brain || !torso)
            {
                if (Time.unscaledTime >= initializeAt)
                { initializeAt = Time.unscaledTime + 0.5f; InitializeCombat(); }
                return;
            }
            if (Time.deltaTime <= 0f) { ActivationStatus = "Paused"; return; }
            if (!distress) distress = GetComponent<DistressController>();
            TickInjuryDecision();
            var footingRecovery = GetComponent<FootRecovery>();
            if (footingRecovery && WantsArmedCombat) footingRecovery.YieldToArmedCombat();
            if (footingRecovery && footingRecovery.IsRecovering && !WantsArmedCombat)
            { Cancel(); ActivationStatus = "Recovering: placing a foot under body weight"; return; }
            if (LegsWork()) lastFooting = Time.time;
            bool briefRecoilLift = Time.time - lastFooting < 0.14f && Mathf.Abs(Mathf.DeltaAngle(0f, torso.transform.eulerAngles.z)) < 25f;
            if (PlayerManipulatingSelf()) { Cancel(); ActivationStatus = "Waiting for mouse release"; phaseUntil = Time.time + 0.2f; return; }
            bool manual = person.OverridePoseIndex != -1 && person.OverridePoseIndex != poseIndex && !brain.OwnsThreatPose();
            bool initiating = brain.AggressionChosen || brain.HasTeam;
            bool armed = WantsArmedCombat;
            if (armed && distress) distress.YieldToArmedCombat();
            PersonBehaviour defensiveTarget = initiating ? null : brain.DefensiveTarget();
            if (armed) manual = person.OverridePoseIndex != -1 && person.OverridePoseIndex != poseIndex && !brain.OwnsThreatPose();
            string blocked = !initiating && (!HasUsableWeapon() || !defensiveTarget) ? "Not attacking"
                : gaveUp ? "Tending wounds: gave up this injury episode"
                : !person.IsAlive() || person.Braindead || person.SeizureTime > 0f || person.Consciousness <= (armed ? 0.1f : 0.8f) || (!armed && person.BrainDamaged) ? "Unable: consciousness or injury"
                : !armed && (person.ShockLevel > 0.5f || person.PainLevel > 0.45f) ? "Waiting: pain " + person.PainLevel.ToString("0.00") + ", shock " + person.ShockLevel.ToString("0.00")
                : distress && distress.IsBusy ? "Responding to injury or fire: " + distress.Mode
                : manual ? "Paused: manual pose " + person.OverridePoseIndex
                : !armed && !LegsWork() && !briefRecoilLift ? FootingStatus() : null;
            if (blocked != null) { Cancel(); ActivationStatus = blocked; return; }
            Perception.Tick();
            if (!enemy || !enemy.IsAlive() || !CanTarget(enemy) || (!initiating && enemy != defensiveTarget) || Time.time >= scanAt)
            {
                scanAt = Time.time + 0.2f;
                FindEnemy();
            }
            if (!enemy) { Cancel(); ActivationStatus = "Searching: no visible target in range"; return; }
            if (!Usable(activeArm) || (!scriptedPunch && strikePhase == 0 && Time.time >= nextArmChoice)) PickArm();
            if (!Usable(activeArm)) { Cancel(); ActivationStatus = "No usable arm"; return; }
            if (!IsBusy) { brain.SuspendForCombat(); IsBusy = true; }
            float targetSide = Mathf.Sign(EnemyCenter(enemy).x - torso.transform.position.x);
            if (LegsWork() && targetSide != Facing() && Mathf.Abs(EnemyCenter(enemy).x - torso.transform.position.x) > 0.15f)
            {
                ActivationStatus = "Waiting to turn toward target";
                if (!Prepare(PoseState.Rest)) { Cancel(); return; }
                person.DesiredWalkingDirection = 0f;
                person.OverridePoseIndex = poseIndex;
                brain.RequestCombatFacing(targetSide);
                strikePhase = 0; phaseUntil = Time.time + 0.15f; punchDriveUntil = 0f; gunDriveUntil = 0f;
                return;
            }
            ActivationStatus = "Active: attacking";
            var weapon = Held(activeArm);
            var gun = weapon ? weapon.GetComponent<FirearmBehaviour>() : null;
            AttackMotion style = MotionFor(weapon);
            bool blade = style == AttackMotion.Thrust;
            Vector2 target = TargetPoint(gun != null);
            Vector2 shoulder = activeArm.Upper.transform.TransformPoint(activeArm.Upper.Joint.anchor);
            Vector2 elbow = activeArm.Lower.transform.TransformPoint(activeArm.Lower.Joint.anchor);
            Vector2 hand = activeArm.Lower.transform.TransformPoint(activeArm.Grip.GripPosition);
            Vector2 end = EndPoint(activeArm, weapon, blade, target);
            float reach = Vector2.Distance(shoulder, elbow) + Vector2.Distance(elbow, end);
            if (!gun) target = ReachableMeleePoint(target, shoulder, reach);
            float distance = Vector2.Distance(shoulder, target);
            float move = Mathf.Sign(target.x - torso.transform.position.x);
            float desiredRange = gun ? MaxRange() * 0.8f : Mathf.Max(0.35f, reach * 0.9f);
            float separation = gun ? distance : Mathf.Abs(EnemyCenter(enemy).x - torso.transform.position.x);
            if (!gun)
            {
                if (separation <= desiredRange) meleePlanted = true;
                else if (separation > desiredRange + reach * 0.25f && !scriptedPunch) meleePlanted = false;
            }
            else meleePlanted = false;
            bool approach = gun ? distance > desiredRange : !meleePlanted && !scriptedPunch && separation > desiredRange;
            if (approach && (initiating || !gun) && (gun || strikePhase == 0) && brain.HasSafeDistressRoute(move) && LegsWork())
            {
                if (!Prepare(PoseState.Walking)) { Cancel(); return; }
                pose.AnimationSpeedMultiplier = Mathf.Abs(pose.AnimationSpeedMultiplier) * MotorSpace.WalkDirection(person, move);
                person.DesiredWalkingDirection = 1f;
                brain.RequestCombatFacing(move);
            }
            else
            {
                if (!Prepare(PoseState.Rest)) { Cancel(); return; }
                person.DesiredWalkingDirection = 0f;
            }
            if (gun) GunAttack(gun, target);
            else if (style == AttackMotion.Swing) SwingAttack(target, shoulder, end, distance <= reach * 1.15f);
            else MeleeAttack(target, shoulder, end, blade, distance <= reach * 1.15f);
            foreach (var a in arms)
                if (a != activeArm && Usable(a) && !Held(a))
                {
                    Drive(a.Upper, a.Upper.Joint.referenceAngle - 20f * Facing(), 90f);
                    Drive(a.Lower, a.Lower.Joint.referenceAngle - 65f * Facing(), 110f);
                }
            foreach (var limb in person.Limbs)
                if (limb && limb.HasBrain && Usable(limb))
                    Drive(limb, limb.Joint.referenceAngle + brain.HeadPoseToward(target) * Facing(), Mathf.Clamp(brain.HeadTurnSpeed,1f,60f));
            person.OverridePoseIndex = poseIndex;
        }
        private Vector2 ReachableMeleePoint(Vector2 preferred, Vector2 shoulder, float reach)
        {
            if (Vector2.Distance(shoulder, preferred) <= reach * 0.98f) return preferred;
            Vector2 best = preferred; float distance = float.PositiveInfinity;
            foreach (var limb in enemy.Limbs)
            {
                if (!limb || limb.IsDismembered || !limb.Collider) continue;
                string name = limb.name.ToLowerInvariant();
                if (name != "head" && name != "upperbody" && name != "middlebody" && name != "lowerbody") continue;
                Vector2 point = limb.Collider.ClosestPoint(shoulder);
                float d = Vector2.Distance(shoulder, point);
                if (d < distance && ClearLine(shoulder, point, Held(activeArm), enemy))
                { distance = d; best = point; }
            }
            return best;
        }
        private float Facing() { return person.AngleOffset < 0f ? -1f : 1f; }
        private string FootingStatus()
        {
            foreach (var l in person.Limbs)
                if (l && (l.name.ToLowerInvariant().Contains("leg") || l.name.ToLowerInvariant().Contains("foot")) && !Usable(l))
                    return "Waiting: unusable " + l.name;
            if (Mathf.Abs(Mathf.DeltaAngle(0f, torso.transform.eulerAngles.z)) >= 35f)
                return "Waiting: torso not upright";
            return "Waiting: no foot contact";
        }
        private bool LegsWork()
        {
            bool ground = false;
            foreach (var l in person.Limbs)
            {
                if (!l) continue;
                string n = l.name.ToLowerInvariant();
                if ((n.Contains("leg") || n.Contains("foot")) && !Usable(l)) return false;
                if (n.Contains("foot") && l.IsOnFloor) ground = true;
            }
            return ground && Mathf.Abs(Mathf.DeltaAngle(0f, torso.transform.eulerAngles.z)) < 35f;
        }
        private float MaxRange()
        {
            float range = Mathf.Clamp(EngagementRange, 2f, 20f);
            foreach (var a in arms)
            {
                var item = Usable(a) ? Held(a) : null;
                if (item && item.GetComponent<FirearmBehaviour>()) return range * 2f;
            }
            return range;
        }
        private Vector2 Eyes() { return head ? (Vector2)head.transform.position : (Vector2)torso.transform.position; }
        private bool VisibleEnemy(PersonBehaviour other)
        {
            if (!CanTarget(other) || !other.IsAlive() || other.Limbs == null
                || Vector2.Distance(torso.transform.position, EnemyCenter(other)) > MaxRange()) return false;
            foreach (var limb in other.Limbs)
            {
                if (!limb || limb.IsDismembered) continue;
                string n = limb.name.ToLowerInvariant();
                if (n != "head" && n != "upperbody" && n != "middlebody" && n != "lowerbody") continue;
                if (ClearLine(Eyes(), limb.transform.position, null, other)) return true;
            }
            return false;
        }
        private bool HasUsableWeapon()
        {
            foreach (var a in arms) if (Usable(a) && Held(a)) return true;
            return false;
        }
        private void FindEnemy()
        {
            if (!brain.AggressionChosen && !brain.HasTeam)
            {
                var defenderTarget = brain.DefensiveTarget();
                var previous = enemy;
                enemy = HasUsableWeapon() && VisibleEnemy(defenderTarget) ? defenderTarget : null;
                if (previous != enemy) { aimUntil = 0f; aimLimb = null; }
                return;
            }
            if (Time.time < lockUntil && VisibleEnemy(enemy)) return;
            enemy = null;
            float best = MaxRange();
            foreach (var other in Perception.People)
            {
                if (!other || other == person || !other.IsAlive()) continue;
                Vector2 position = EnemyCenter(other);
                float distance = Vector2.Distance(torso.transform.position, position);
                if (distance < best && VisibleEnemy(other)) { best = distance; enemy = other; }
            }
            if (enemy) { lockUntil = Time.time + UnityEngine.Random.Range(2f, 5f); aimUntil = 0f; aimLimb = null; }
        }
        private static Vector2 EnemyCenter(PersonBehaviour p)
        {
            if (p.Limbs != null) foreach (var l in p.Limbs) if (l && l.name.ToLowerInvariant() == "upperbody") return l.transform.position;
            return p.transform.position;
        }
        private void PickArm()
        {
            Arm best = null;
            float score = -1f;
            foreach (var a in arms)
            {
                if (!Usable(a)) continue;
                var held = Held(a);
                if (WantsArmedCombat && (!held || !held.GetComponent<FirearmBehaviour>())) continue;
                float value = UnityEngine.Random.value + (held ? 2f : 0f) + (held && held.GetComponent<FirearmBehaviour>() ? 4f : 0f);
                if (value > score) { best = a; score = value; }
            }
            activeArm = best;
            nextArmChoice = Time.time + UnityEngine.Random.Range(1.2f, 2.5f);
        }
        private Vector2 PointOnLimb(LimbBehaviour limb, Vector2 offset)
        {
            if (!limb.Collider) return limb.transform.position;
            var bounds = limb.Collider.bounds;
            return limb.Collider.ClosestPoint((Vector2)bounds.center + Vector2.Scale((Vector2)bounds.extents, offset));
        }
        private bool AimVisible(Vector2 point, FirearmBehaviour gun)
        {
            return ClearLine(Eyes(), point, gun ? gun.Phys : null, enemy)
                && (!gun || Vector2.Distance(torso.transform.position, point) <= MaxRange());
        }
        private Vector2 TargetPoint(bool gun)
        {
            var weapon = Held(activeArm);
            var firearm = gun && weapon ? weapon.GetComponent<FirearmBehaviour>() : null;
            if (!aimLimb || aimLimb.IsDismembered || Time.time >= aimUntil
                || !AimVisible(PointOnLimb(aimLimb, aimOffset), firearm))
            {
                aimCandidates.Clear(); aimOffsets.Clear(); aimWeights.Clear();
                float total = 0f;
                bool defaultWeights = Mathf.Max(0f, HeadAimPercent) + Mathf.Max(0f, UpperTorsoAimPercent)
                    + Mathf.Max(0f, MiddleTorsoAimPercent) + Mathf.Max(0f, LowerTorsoAimPercent) <= 0f;
                foreach (var limb in enemy.Limbs)
                {
                    if (!limb || limb.IsDismembered) continue;
                    string n = limb.name.ToLowerInvariant();
                    float weight;
                    if (n == "head") weight = gun ? HeadAimPercent : 30f;
                    else if (n == "upperbody") weight = gun ? UpperTorsoAimPercent : 35f;
                    else if (n == "middlebody") weight = gun ? MiddleTorsoAimPercent : 25f;
                    else if (n == "lowerbody") weight = gun ? LowerTorsoAimPercent : 10f;
                    else continue;
                    weight = gun && defaultWeights ? 1f : Mathf.Max(0f, weight);
                    if (weight <= 0f) continue;
                    var offset = new Vector2(UnityEngine.Random.Range(-0.45f, 0.45f), UnityEngine.Random.Range(-0.65f, 0.65f));
                    if (!AimVisible(PointOnLimb(limb, offset), firearm)) continue;
                    aimCandidates.Add(limb); aimOffsets.Add(offset); aimWeights.Add(weight); total += weight;
                }
                aimLimb = null;
                if (aimCandidates.Count > 0)
                {
                    float roll = UnityEngine.Random.value * total;
                    int chosen = aimCandidates.Count - 1;
                    for (int i = 0; i < aimCandidates.Count; i++)
                    { roll -= aimWeights[i]; if (roll <= 0f) { chosen = i; break; } }
                    aimLimb = aimCandidates[chosen]; aimOffset = aimOffsets[chosen];
                }
                aimUntil = Time.time + (gun ? 2f : UnityEngine.Random.Range(0.6f, 1f));
            }
            return aimLimb ? PointOnLimb(aimLimb, aimOffset) : EnemyCenter(enemy);
        }
        private Vector2 EndPoint(Arm a, PhysicalBehaviour weapon, bool blade, Vector2 target)
        {
            if (weapon)
            {
                var gun = weapon.GetComponent<FirearmBehaviour>();
                if (gun) return gun.BarrelPosition;
                if (MotionFor(weapon) == AttackMotion.Swing)
                    return SwingTip(a.Lower.transform.TransformPoint(a.Grip.GripPosition));
                if (blade && weapon.Properties && weapon.Properties.SharpAxes != null)
                    foreach (var axis in weapon.Properties.SharpAxes)
                        if (axis.LooseLowerLimit || axis.LooseUpperLimit)
                        {
                            Vector2 direction = weapon.transform.TransformVector(axis.Axis);
                            return (Vector2)weapon.transform.position + direction *
                                (axis.LooseLowerLimit ? axis.LowerLimit : axis.UpperLimit);
                        }
                var collider = weapon.GetComponent<Collider2D>();
                if (collider) return collider.ClosestPoint(target);
                return weapon.transform.position;
            }
            return a.Lower.transform.TransformPoint(a.Grip.GripPosition);
        }
        private void MeleeAttack(Vector2 target, Vector2 shoulder, Vector2 end, bool blade, bool inReach)
        {
            if (!blade)
            {
                if (brain.AggressionChosen && brain.Personality == Temperament.Aggressive && !Held(activeArm))
                { ScriptedPunchMotion(target, inReach); return; }
                if (strikePhase == 0 && Time.time >= phaseUntil && inReach) overhead = UnityEngine.Random.value < 0.35f;
                if (overhead) SwingAttack(target, shoulder, end, inReach);
                else Punch(target, inReach);
                return;
            }
            if (!inReach && strikePhase == 0) { strikePhase = 0; phaseUntil = Time.time + 0.1f; return; }
            if (Time.time >= phaseUntil)
            {
                strikePhase = (strikePhase + 1) % 3;
                if (strikePhase == 2) Perception.ReportViolence(person, torso.transform.position, false);
                if (strikePhase == 1) { overhead = UnityEngine.Random.value < (blade ? 0.45f : 0.3f); aimUntil = 0f; }
                phaseUntil = Time.time + (strikePhase == 1 ? UnityEngine.Random.Range(0.18f, 0.33f)
                    : strikePhase == 2 ? UnityEngine.Random.Range(0.26f, 0.34f) : UnityEngine.Random.Range(0.28f, 0.55f));
            }
            Vector2 elbow = activeArm.Lower.transform.TransformPoint(activeArm.Lower.Joint.anchor);
            float span = Mathf.Max(0.2f, Vector2.Distance(shoulder, elbow) + Vector2.Distance(elbow, end));
            Vector2 toward = (target - shoulder).normalized;
            Vector2 goal;
            float speed;
            if (strikePhase == 1)
            {
                goal = overhead ? shoulder + Vector2.up * span * 0.65f : shoulder - toward * span * 0.12f + Vector2.down * span * 0.2f;
                speed = 160f;
            }
            else if (strikePhase == 2)
            {
                goal = target + toward * span * (blade ? 0.1f : 0.04f);
                speed = blade ? 720f : 960f;
            }
            else { goal = shoulder + toward * span * 0.25f + Vector2.down * span * 0.2f; speed = 140f; }
            AimArm(goal, end, speed, blade);
        }
        private Vector2 JointRange(LimbBehaviour limb)
        {
            if (!limb.Joint.useLimits) return new Vector2(limb.Joint.jointAngle - 180f, limb.Joint.jointAngle + 180f);
            var limits = limb.Joint.limits;
            float margin = Mathf.Min(1f, (limits.max - limits.min) * 0.1f);
            return new Vector2(limits.min + margin, limits.max - margin);
        }
        private void GunAttack(FirearmBehaviour gun, Vector2 target)
        {
            if (!gun.isActiveAndEnabled || !aimLimb || !CanTarget(enemy)) return;
            Vector2 shoulder = activeArm.Upper.transform.TransformPoint(activeArm.Upper.Joint.anchor);
            Vector2 elbow = activeArm.Lower.transform.TransformPoint(activeArm.Lower.Joint.anchor);
            float upper, lower;
            GunAimSolver.Solve(shoulder, elbow, gun.BarrelPosition, gun.BarrelDirection, target,
                activeArm.Upper.Joint.jointAngle, activeArm.Lower.Joint.jointAngle,
                JointRange(activeArm.Upper), JointRange(activeArm.Lower), out upper, out lower);
            float speed = Mathf.Clamp(GunRaiseSpeed, 180f, 600f);
            Drive(activeArm.Upper, upper, speed, true);
            Drive(activeArm.Lower, lower, speed * 1.15f, true);
            gunUpper = upper; gunLower = lower; gunDrivenArm = activeArm; gunDriveUntil = Time.time + 0.06f;
            Vector2 desired = (target - gun.BarrelPosition).normalized;
            float error = Vector2.SignedAngle(gun.BarrelDirection, desired);
            if (Mathf.Abs(error) < bestAimError - 1f)
            { bestAimError = Mathf.Abs(error); aimProgressAt = Time.time; }
            if (Time.time - aimProgressAt > 1.2f)
            { aimUntil = 0f; scanAt = 0f; bestAimError = 180f; aimProgressAt = Time.time; }
            if (Time.time >= shotAt && Mathf.Abs(error) < aimTolerance
                && Vector2.Distance(gun.BarrelPosition, target) <= MaxRange()
                && ClearLine(Eyes(), target, gun.Phys, enemy)
                && ClearLine(gun.BarrelPosition, target, gun.Phys, enemy))
            {
                gun.Shoot();
                bestAimError = 180f; aimProgressAt = Time.time;
                shotAt = Time.time + Mathf.Max(gun.FireDelay, UnityEngine.Random.Range(0.22f, 0.65f));
                aimUntil = 0f;
            }
        }
        private bool OwnHeldCollider(Collider2D collider)
        {
            foreach (var arm in arms)
            {
                var item = Held(arm);
                if (item && collider.transform.IsChildOf(item.transform)) return true;
            }
            return false;
        }
        private bool ClearLine(Vector2 from, Vector2 to, PhysicalBehaviour weapon, PersonBehaviour victim)
        {
            Vector2 delta = to - from;
            int count = Physics2D.RaycastNonAlloc(from, delta.normalized, rays, delta.magnitude, SightCollision.Mask);
            if (count == rays.Length) return false;
            for (int i = 0; i < count; i++)
            {
                var c = rays[i].collider;
                if (TeamRules.Allies(person, c ? c.GetComponentInParent<PersonBehaviour>() : null)) continue;
                if (!SightCollision.Blocks(c, head ? head.Collider : torso.Collider, weapon) || OwnHeldCollider(c) || c.transform.IsChildOf(transform) || (victim && c.transform.IsChildOf(victim.transform))
                    || (weapon && c.transform.IsChildOf(weapon.transform))) continue;
                return false;
            }
            return true;
        }
        private static float Angle(Vector2 v) { return Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg; }
        private static float Limit(LimbBehaviour l, float target)
        {
            var limits = l.Joint.limits;
            float margin = Mathf.Min(1f, (limits.max - limits.min) * 0.1f);
            return l.Joint.useLimits ? Mathf.Clamp(target, limits.min + margin, limits.max - margin) : target;
        }
        private void AimArm(Vector2 target, Vector2 end, float speed, bool physicalAssist = false)
        {
            Vector2 shoulder = activeArm.Upper.transform.TransformPoint(activeArm.Upper.Joint.anchor);
            Vector2 elbow = activeArm.Lower.transform.TransformPoint(activeArm.Lower.Joint.anchor);
            float a = Vector2.Distance(shoulder, elbow), b = Vector2.Distance(elbow, end);
            if (a < 0.02f || b < 0.02f) return;
            Vector2 delta = target - shoulder;
            if (delta.sqrMagnitude < 0.00001f) delta = Vector2.right * Facing() * 0.01f;
            float distance = Mathf.Clamp(delta.magnitude, Mathf.Abs(a - b) + 0.002f, a + b - 0.002f);
            float bearing = Mathf.Atan2(delta.y, delta.x);
            float bend = Mathf.Acos(Mathf.Clamp((a*a + distance*distance - b*b)/(2f*a*distance), -1f, 1f));
            float best = float.PositiveInfinity, upper = 0f, lower = 0f;
            for (int sign = -1; sign <= 1; sign += 2)
            {
                float angle = bearing + sign * bend;
                Vector2 e = shoulder + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * a;
                Vector2 reachable = shoulder + delta.normalized * distance;
                float du = Mathf.DeltaAngle(Angle(elbow-shoulder), angle*Mathf.Rad2Deg);
                float dl = Mathf.DeltaAngle(Angle(end-elbow), Angle(reachable-e));
                float u = MotorSpace.JointTarget(activeArm.Upper, du);
                float l = MotorSpace.JointTarget(activeArm.Lower, dl - du);
                float cu = Limit(activeArm.Upper,u), cl = Limit(activeArm.Lower,l);
                float cost = Mathf.Abs(u-cu)*4f + Mathf.Abs(l-cl)*4f + Mathf.Abs(du) + Mathf.Abs(dl)*0.5f;
                if (cost < best) { best = cost; upper=cu; lower=cl; }
            }
            Drive(activeArm.Upper, upper, speed, strikePhase == 2);
            Drive(activeArm.Lower, lower, speed * 1.15f, strikePhase == 2);
            if (physicalAssist)
            {
                punchUpper = upper; punchLower = lower; drivenArm = activeArm;
                punchDriveUntil = Time.time + 0.06f;
            }
        }
        private float StrikeForceScale()
        {
            var item = Held(activeArm);
            return !item || MotionFor(item) == AttackMotion.Thrust ? 3f : 1f;
        }
        private void Drive(LimbBehaviour limb, float target, float speed, bool aiming = false)
        {
            float lean = Mathf.Abs(Mathf.DeltaAngle(0f, torso.transform.eulerAngles.z));
            speed *= Mathf.Lerp(1f, 0.35f, Mathf.InverseLerp(10f, 30f, lean));
            float angle = (Limit(limb,target)-limb.Joint.referenceAngle)/Facing();
            for (int i=0;i<pose.Angles.Count;i++)
            {
                var lp=pose.Angles[i]; if(lp.Limb!=limb) continue;
                lp.Animated=false;
                if (aiming) lp.PoseRigidityModifier = Mathf.Max(lp.PoseRigidityModifier, strikePhase == 2 ? 1.5f * StrikeForceScale() : 0.8f);
                lp.Angle=Mathf.MoveTowards(lp.Angle,angle,speed*Time.deltaTime);
                pose.Angles[i]=lp;pose.AngleDictionary[limb]=lp;
            }
        }
        private bool Prepare(PoseState state)
        {
            if(pose!=null && baseState==state) { pose.ShouldStandUpright = LegsWork(); return true; }
            RagdollPose src;
            if(person.LinkedPoses==null || person.Poses==null || !person.LinkedPoses.TryGetValue(state,out src)) return false;
            pose=new RagdollPose { Name="Living People combat",State=src.State,Rigidity=src.Rigidity,ForceMultiplier=src.ForceMultiplier,
                ShouldStandUpright=LegsWork(),ShouldStumble=state == PoseState.Walking && src.ShouldStumble,DragInfluence=src.DragInfluence,
                UprightForceMultiplier=src.UprightForceMultiplier,AnimationSpeedMultiplier=src.AnimationSpeedMultiplier,
                Angles=new List<RagdollPose.LimbPose>(src.Angles) };
            pose.ConstructDictionary();baseState=state;
            if(poseIndex<0) {poseIndex=person.Poses.Count;person.Poses.Add(pose);} else person.Poses[poseIndex]=pose;
            foreach(var a in arms) foreach(var limb in new[]{a.Upper,a.Lower})
                if(Usable(limb))
                    for(int i=0;i<pose.Angles.Count;i++)
                    {var lp=pose.Angles[i];if(lp.Limb!=limb)continue;lp.Animated=false;lp.Angle=(limb.Joint.jointAngle-limb.Joint.referenceAngle)/Facing();pose.Angles[i]=lp;pose.AngleDictionary[limb]=lp;}
            return true;
        }
        public void OnBodyTurned() { EndScriptedPunch(); pose = null; aimUntil = 0f; strikePhase = 0; punchDriveUntil = 0f; gunDriveUntil = 0f; }
        public void Cancel()
        {
            EndScriptedPunch();
            if(person && poseIndex>=0 && person.OverridePoseIndex==poseIndex)
            {person.OverridePoseIndex=-1;person.DesiredWalkingDirection=0f;}
            IsBusy=false;pose=null;strikePhase=0;meleePlanted=false; punchDriveUntil=0f; gunDriveUntil=0f;
        }
        private void OnDisable(){Cancel();}
        private void OnDestroy(){Cancel();}
    }
}
