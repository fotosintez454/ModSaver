using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    public static partial class Perception
    {
        public struct ViolenceEvent
        {
            public int Id;
            public PersonBehaviour Actor;
            public Vector2 Position;
            public float Time;
            public bool Audible;
        }
        public static readonly List<ViolenceEvent> ViolenceEvents = new List<ViolenceEvent>();
        public static int LatestViolenceId;
        public static void ReportViolence(PersonBehaviour actor, Vector2 point, bool audible)
        {
            ViolenceEvents.Add(new ViolenceEvent { Id = ++LatestViolenceId, Actor = actor,
                Position = point, Time = UnityEngine.Time.time, Audible = audible });
            if (ViolenceEvents.Count > 32) ViolenceEvents.RemoveAt(0);
        }
        public static PersonBehaviour HolderOf(PhysicalBehaviour item)
        {
            foreach (var p in People)
                if (p && p.Limbs != null)
                    foreach (var l in p.Limbs)
                        if (l && l.GripBehaviour && l.GripBehaviour.isHolding && l.GripBehaviour.CurrentlyHolding == item) return p;
            return null;
        }
    }

    public partial class AwarenessBrain
    {
        public bool AggressionChosen;
        public float DangerAwarenessRange = 24f;
        private float DangerRange() { return Mathf.Clamp(DangerAwarenessRange, 12f, 30f); }
        private void ObserveActiveAggressors()
        {
            foreach (var other in Perception.People)
            {
                if (!other || other == person || TeamRules.Allies(person, other) || !other.IsAlive()) continue;
                var otherBrain = other.GetComponent<AwarenessBrain>();
                var otherCombat = other.GetComponent<CombatController>();
                if (!otherBrain || !otherBrain.AggressionChosen || otherBrain.Personality != Temperament.Aggressive
                    || !otherCombat || !otherCombat.IsBusy) continue;
                Vector2 point = other.transform.position;
                bool gun = false;
                foreach (var limb in other.Limbs)
                {
                    if (!limb) continue;
                    if (limb.name.ToLowerInvariant() == "upperbody") point = limb.transform.position;
                    var grip = limb.GripBehaviour;
                    if (grip && grip.isHolding && grip.CurrentlyHolding && grip.CurrentlyHolding.GetComponent<FirearmBehaviour>()) gun = true;
                }
                float range = gun ? DangerRange() : Mathf.Min(DangerRange(), 16f);
                if (Vector2.Distance(head.transform.position, point) > range
                    || !Visible(head.transform.position, point, other.transform)) continue;
                RaiseAlarm(point, other);
                break;
            }
        }
        private readonly Dictionary<LimbBehaviour, float> raisedTargets = new Dictionary<LimbBehaviour, float>();
        private float handsDriveUntil;
        private void AssistRaisedHands()
        {
            if (Time.time > handsDriveUntil || CurrentResponse != Response.HandsUp || !OwnsThreatPose()
                || !Able() || !Grounded() || Mathf.Abs(Mathf.DeltaAngle(0f, torso.rotation)) > 25f) return;
            foreach (var pair in raisedTargets)
                if (pair.Key && pair.Key.IsCapable && !pair.Key.IsDismembered
                    && !(pair.Key.GripBehaviour && pair.Key.GripBehaviour.isHolding))
                    MotorSpace.AssistJoint(pair.Key, pair.Value, 700f, 0.35f);
        }
        private int seenViolence;
        private PersonBehaviour fearedActor, defenseActor;
        private float defenseUntil;
        private float rememberActorUntil, violentFearUntil, aimedAtUntil;
        private void RememberAimedThreat(FirearmBehaviour gun)
        {
            var actor = Perception.HolderOf(gun.Phys);
            if (!actor || actor == person || TeamRules.Allies(person, actor)) return;
            var attacker = actor.GetComponent<AwarenessBrain>();
            if (attacker && (attacker.AggressionChosen || TeamRules.Opponents(person, actor)))
            { defenseActor = actor; defenseUntil = Time.time + 2f; }
        }
        public PersonBehaviour DefensiveTarget()
        {
            if (!defenseActor || TeamRules.Allies(person, defenseActor) || !defenseActor.IsAlive() || Time.time >= defenseUntil) return null;
            return defenseActor;
        }
        private void RaiseAlarm(Vector2 point, PersonBehaviour actor)
        {
            if (Time.time >= threatUntil || threatStarted < 0f)
            {
                threatStarted = Time.time;
                threatReactAt = Time.time + UnityEngine.Random.Range(0.12f, 0.35f);
            }
            threat = point;
            threatUntil = Mathf.Max(threatUntil, Time.time + UnityEngine.Random.Range(4f, 6f));
            violentFearUntil = threatUntil;
            if (actor && !TeamRules.Allies(person, actor))
            {
                fearedActor = actor; rememberActorUntil = Time.time + 10f;
                var aggressor = actor.GetComponent<AwarenessBrain>();
                if (aggressor && (aggressor.AggressionChosen || TeamRules.Opponents(person, actor)))
                { defenseActor = actor; defenseUntil = Time.time + 10f; }
            }
            RecordDanger(point, 1f, true);
        }
        private void ObserveViolence()
        {
            for (int i = Perception.ViolenceEvents.Count - 1; i >= 0; i--)
            {
                var e = Perception.ViolenceEvents[i];
                if (TeamRules.Allies(person, e.Actor) || e.Id <= seenViolence || e.Actor == person || Time.time - e.Time > 0.75f) continue;
                if (Vector2.Distance(head.transform.position, e.Position) > DangerRange()) continue;
                Vector2 identityPoint = e.Position;
                if (e.Actor && e.Actor.Limbs != null)
                    foreach (var limb in e.Actor.Limbs)
                        if (limb && limb.name.ToLowerInvariant() == "upperbody") { identityPoint = limb.transform.position; break; }
                bool seen = Visible(head.transform.position, identityPoint, e.Actor ? e.Actor.transform : null);
                if (!seen && !e.Audible) continue;
                RaiseAlarm(e.Position, seen ? e.Actor : null);
                break;
            }
            seenViolence = Perception.LatestViolenceId;
            if (!fearedActor || TeamRules.Allies(person, fearedActor) || Time.time >= rememberActorUntil || !fearedActor.IsAlive()) return;
            Vector2 point = fearedActor.transform.position;
            foreach (var limb in fearedActor.Limbs)
                if (limb && limb.name.ToLowerInvariant() == "upperbody") { point = limb.transform.position; break; }
            if (Vector2.Distance(head.transform.position, point) <= DangerRange()
                && Visible(head.transform.position, point, fearedActor.transform))
            {
                threat = point;
                threatUntil = Mathf.Max(threatUntil, Time.time + 1.5f);
                violentFearUntil = threatUntil;
            }
        }
        private float RaisedArmAngle(LimbBehaviour limb, float fallback)
        {
            string name = limb.name.ToLowerInvariant();
            bool upper = name.Contains("upperarm");
            LimbBehaviour u = upper ? limb : null, l = upper ? null : limb;
            string mate = name.Replace(upper ? "upperarm" : "lowerarm", upper ? "lowerarm" : "upperarm");
            foreach (var candidate in person.Limbs)
                if (candidate && candidate.name.ToLowerInvariant() == mate)
                { if (upper) l = candidate; else u = candidate; break; }
            if (!u || !l || !u.Joint || !l.Joint || !l.GripBehaviour) return fallback;
            Vector2 shoulder = u.transform.TransformPoint(u.Joint.anchor);
            Vector2 elbow = l.transform.TransformPoint(l.Joint.anchor);
            Vector2 hand = l.transform.TransformPoint(l.GripBehaviour.GripPosition);
            float phase = name.Contains("front") ? 0f : 1.7f;
            float tremble = Mathf.Sin(Time.time * 19f + phase) * 1.8f + Mathf.Sin(Time.time * 31f + phase) * 0.6f;
            float du = Mathf.DeltaAngle(Mathf.Atan2(elbow.y - shoulder.y, elbow.x - shoulder.x) * Mathf.Rad2Deg, 90f + tremble);
            float dl = Mathf.DeltaAngle(Mathf.Atan2(hand.y - elbow.y, hand.x - elbow.x) * Mathf.Rad2Deg, 90f - tremble);
            float target = MotorSpace.JointTarget(limb, upper ? du : dl - du);
            if (limb.Joint.useLimits)
            {
                var limits = limb.Joint.limits;
                float best = target, error = float.PositiveInfinity;
                for (int k = -1; k <= 1; k++)
                {
                    float a = target + 360f * k;
                    float cost = Mathf.Abs(a - Mathf.Clamp(a, limits.min, limits.max));
                    if (cost < error) { error = cost; best = a; }
                }
                target = best;
            }
            return (target - limb.Joint.referenceAngle) / Facing();
        }
    }
}
