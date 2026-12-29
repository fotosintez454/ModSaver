using System;
using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    public static class Mod
    {
        public static void Main()
        {
            ModAPI.Register<NaturalMotionWorld>();
            Perception.EnsureSubscribed();
            TeamBallistics.Install();
        }
    }

    public class NaturalMotionWorld : MonoBehaviour
    {
        private float nextScan;
        private ContextMenuBehaviour openMenu;
        private void OnEnable() { Perception.RebindEvents(); TeamBallistics.Install(); }
        private void Update()
        {
            if (Time.unscaledTime < nextScan) return;
            nextScan = Time.unscaledTime + 0.5f;
            if (!openMenu) openMenu = UnityEngine.Object.FindObjectOfType<ContextMenuBehaviour>();
            foreach (PersonBehaviour person in UnityEngine.Object.FindObjectsOfType<PersonBehaviour>())
            {
                if (!person || person.Limbs == null || person.Limbs.Length == 0) continue;
                bool organic = false;
                foreach (var limb in person.Limbs)
                    if (limb && !limb.IsAndroid) { organic = true; break; }
                if (!organic) continue;
                var brain = person.GetComponent<AwarenessBrain>();
                if (!brain) brain = person.gameObject.AddComponent<AwarenessBrain>();
                if (!person.GetComponent<NaturalHuman>()) person.gameObject.AddComponent<NaturalHuman>();
                if (!person.GetComponent<DistressController>()) person.gameObject.AddComponent<DistressController>();
                if (!person.GetComponent<CombatController>()) person.gameObject.AddComponent<CombatController>();
                var oldSupport = person.GetComponent<UprightController>();
                if (oldSupport) oldSupport.enabled = false;
                if (!person.GetComponent<FootRecovery>()) person.gameObject.AddComponent<FootRecovery>();
                foreach (var limb in person.Limbs)
                    if (limb && !limb.GetComponent<AttackWitness>()) limb.gameObject.AddComponent<AttackWitness>();
                brain.EnsureCombatEnabled();
                brain.EnsureInteractionMenu();
            }
        }

    }

    public class NaturalHuman : MonoBehaviour
    {
        public float ArmSwayDegrees = 1.0f;
        public float PostureDegrees = 0.18f;
        public int IdleMotionVersion;
        public float ReactionDegrees = 7f;
        public float MotionAmount = 1f;

        private PersonBehaviour person;
        private AwarenessBrain brain;
        private RagdollPose originalRest;
        private RagdollPose motionRest;
        private readonly List<Channel> channels = new List<Channel>();
        private LimbBehaviour head;
        private LimbBehaviour lowerBody;
        private Rigidbody2D torso;
        private LimbBehaviour[] feet;
        private float phase;
        private float breathRate;
        private float breathingPhase;
        private float blend;
        private float reaction;
        private bool installed;

        private sealed class Channel
        {
            public LimbBehaviour Limb;
            public RagdollPose.LimbPose Original;
            public int Index;
            public int Kind;
            public float Phase;
            public float Offset;
            public GripBehaviour Grip;
        }

        private void Start()
        {
            person = GetComponent<PersonBehaviour>();
            if (IdleMotionVersion < 1)
            {
                if (Mathf.Approximately(ArmSwayDegrees, 1.35f)) ArmSwayDegrees = 1f;
                if (Mathf.Approximately(PostureDegrees, 0.35f)) PostureDegrees = 0.18f;
                IdleMotionVersion = 1;
            }
            brain = GetComponent<AwarenessBrain>();
            phase = UnityEngine.Random.Range(0f, 100f);
            breathingPhase = phase;
            breathRate = UnityEngine.Random.Range(0.19f, 0.26f);
        }

        private void Update()
        {
            if (!person) return;
            if (!installed) { Install(); return; }
            if (motionRest == null || torso == null) return;

            RagdollPose current;
            if (!person.LinkedPoses.TryGetValue(PoseState.Rest, out current) || current != motionRest)
            {
                enabled = false;
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            bool grounded = false;
            foreach (LimbBehaviour foot in feet)
                if (foot && foot.IsOnFloor && foot.IsCapable) grounded = true;

            float upright = 0f;
            if (head && lowerBody)
            {
                Vector2 axis = head.transform.position - lowerBody.transform.position;
                if (axis.sqrMagnitude > 0.001f) upright = Vector2.Dot(axis.normalized, Vector2.up);
            }
            bool conscious = person.IsAlive() && !person.Braindead && !person.BrainDamaged
                && person.SeizureTime <= 0f && person.Consciousness > 0.8f;
            bool idle = conscious && grounded && upright > 0.90f
                && person.OverridePoseIndex == -1 && person.ActivePose == motionRest
                && Mathf.Abs(person.DesiredWalkingDirection) < 0.1f
                && torso.velocity.sqrMagnitude < 2.25f
                && Mathf.Abs(torso.angularVelocity) < 65f;
            float comfort = (1f - Mathf.InverseLerp(0.05f, 0.45f, person.PainLevel))
                * (1f - Mathf.InverseLerp(0.05f, 0.4f, person.ShockLevel));
            float settled = (1f - Mathf.InverseLerp(0.08f, 0.45f, torso.velocity.magnitude))
                * (1f - Mathf.InverseLerp(4f, 18f, Mathf.Abs(torso.angularVelocity)));
            float target = idle ? comfort * Mathf.Clamp01(MotionAmount) * settled : 0f;
            blend = Mathf.Lerp(blend, target, 1f - Mathf.Exp(-dt * (target > blend ? 2f : 12f)));
            float facing = person.AngleOffset;
            float response = Mathf.Clamp(-torso.velocity.x * facing * 4f
                - torso.angularVelocity * facing * 0.035f, -ReactionDegrees, ReactionDegrees);
            reaction = Mathf.Lerp(reaction, response, 1f - Mathf.Exp(-dt * 5f));
            float t = Time.time;
            float characterTempo = brain && brain.Personality == Temperament.Skittish ? 1.2f : 1f;
            float characterSway = brain && brain.Personality == Temperament.Defiant ? 0.65f
                : brain && brain.Personality == Temperament.Skittish ? 1.2f : 1f;
            float recovery = brain ? 1f + 0.3f * brain.Stress + 0.2f * brain.Fatigue : 1f;
            breathingPhase = Mathf.Repeat(breathingPhase + dt * breathRate * characterTempo * recovery * Mathf.PI * 2f, Mathf.PI * 2f);
            float breathing = Mathf.Sin(breathingPhase);
            foreach (Channel ch in channels)
            {
                if (!ch.Limb) continue;
                bool usable = conscious && ch.Limb.IsCapable && !ch.Limb.IsDismembered;
                bool occupied = ch.Grip && ch.Grip.isHolding;
                float sway = Mathf.Sin(t * 1.1f + ch.Phase)
                    + 0.22f * Mathf.Sin(t * 0.43f + ch.Phase * 1.7f);
                float desired;
                if (ch.Kind == 0) desired = sway * ArmSwayDegrees * characterSway + reaction;
                else if (ch.Kind == 1) desired = sway * ArmSwayDegrees * characterSway * 0.45f - reaction * 0.3f;
                else if (ch.Kind == 2) desired = breathing * PostureDegrees + (brain ? brain.IdleLean * 0.3f : 0f);
                else if (ch.Kind == 4) desired = brain ? brain.IdleLean : 0f;
                else desired = -breathing * PostureDegrees * 0.5f;
                if (brain && ch.Kind < 2)
                    desired += brain.StartleOffset * (ch.Kind == 0 ? 1f : 0.5f)
                        + Mathf.Sin(t * 11f + ch.Phase) * brain.Stress * 0.25f;
                desired *= blend;
                if (ch.Kind == 3 && brain && usable) desired += brain.HeadOffset;
                if (occupied) desired = 0f;
                ch.Offset = usable ? Mathf.Lerp(ch.Offset, desired, 1f - Mathf.Exp(-dt * 6f)) : 0f;
                var pose = ch.Original;
                pose.Angle += ch.Offset;
                pose.StartAngle += ch.Offset;
                pose.EndAngle += ch.Offset;
                if (ch.Kind == 3)
                {
                    float limit = brain ? Mathf.Clamp(brain.MaxHeadTilt, 0f, 40f) : 30f;
                    pose.Animated = false;
                    float targetAngle = Mathf.Clamp(pose.Angle, -limit, limit);
                    if (ch.Limb.Joint && ch.Limb.Joint.useLimits)
                    {
                        var limits = ch.Limb.Joint.limits;
                        float sign = person.AngleOffset < 0f ? -1f : 1f;
                        float reference = ch.Limb.Joint.referenceAngle;
                        float margin = Mathf.Min(2f, (limits.max - limits.min) * 0.1f);
                        targetAngle = (Mathf.Clamp(reference + targetAngle * sign,
                            limits.min + margin, limits.max - margin) - reference) / sign;
                    }
                    pose.Angle = Mathf.Clamp(Mathf.MoveTowards(
                        Mathf.Clamp(motionRest.Angles[ch.Index].Angle, -limit, limit),
                        Mathf.Clamp(targetAngle, -limit, limit), (brain ? Mathf.Clamp(brain.HeadTurnSpeed, 1f, 60f) : 45f) * dt), -limit, limit);
                }
                motionRest.Angles[ch.Index] = pose;
                motionRest.AngleDictionary[ch.Limb] = pose;
            }
        }

        private void Install()
        {
            if (person.LinkedPoses == null || person.Limbs == null
                || !person.LinkedPoses.TryGetValue(PoseState.Rest, out originalRest)
                || originalRest.Angles == null) return;
            var foundFeet = new List<LimbBehaviour>();
            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (!limb) continue;
                string n = limb.name.ToLowerInvariant();
                if (n == "head") head = limb;
                if (n == "lowerbody") lowerBody = limb;
                if (n == "upperbody") torso = limb.GetComponent<Rigidbody2D>();
                if (n.Contains("foot")) foundFeet.Add(limb);
            }
            if (!head || !lowerBody || !torso || foundFeet.Count == 0)
            {
                ModAPI.Notify("Living People (AI): unsupported body layout; original motion retained.");
                enabled = false;
                return;
            }
            feet = foundFeet.ToArray();
            motionRest = new RagdollPose
            {
                Name = originalRest.Name,
                Rigidity = originalRest.Rigidity,
                ForceMultiplier = originalRest.ForceMultiplier,
                ShouldStandUpright = originalRest.ShouldStandUpright,
                DragInfluence = originalRest.DragInfluence,
                UprightForceMultiplier = originalRest.UprightForceMultiplier,
                ShouldStumble = originalRest.ShouldStumble,
                State = originalRest.State,
                AnimationSpeedMultiplier = originalRest.AnimationSpeedMultiplier,
                Angles = new List<RagdollPose.LimbPose>(originalRest.Angles)
            };
            motionRest.ConstructDictionary();
            for (int i = 0; i < motionRest.Angles.Count; i++)
            {
                var lp = motionRest.Angles[i];
                if (!lp.Limb) continue;
                string n = lp.Limb.name.ToLowerInvariant();
                int kind = n.Contains("upperarm") ? 0 : n.Contains("lowerarm") ? 1
                    : n == "middlebody" ? 2 : n == "head" ? 3 : n == "lowerbody" ? 4 : -1;
                if (kind < 0) continue;
                GripBehaviour grip = lp.Limb.GripBehaviour;
                if (kind == 0)
                {
                    string handName = n.Replace("upperarm", "lowerarm");
                    foreach (LimbBehaviour other in person.Limbs)
                        if (other && other.name.ToLowerInvariant() == handName)
                            grip = other.GripBehaviour;
                }
                channels.Add(new Channel { Limb = lp.Limb, Original = lp, Index = i,
                    Kind = kind, Phase = phase + (n.Contains("front") ? 0f : 1.7f), Grip = grip });
            }
            person.LinkedPoses[PoseState.Rest] = motionRest;
            installed = true;
        }

        private void OnDisable() { Restore(); }
        private void OnDestroy() { Restore(); }
        private void Restore()
        {
            if (!installed || !person) return;
            RagdollPose current;
            if (person.LinkedPoses != null && person.LinkedPoses.TryGetValue(PoseState.Rest, out current)
                && current == motionRest) person.LinkedPoses[PoseState.Rest] = originalRest;
            if (person.ActivePose == motionRest) person.ActivePose = originalRest;
            installed = false;
            channels.Clear();
            blend = reaction = 0f;
        }
    }
}
