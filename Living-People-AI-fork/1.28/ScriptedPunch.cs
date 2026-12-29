using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    public partial class CombatController
    {
        public float PunchDamage = 12f;
        public float PunchKnockback = 1.4f;
        public float PunchStrikeSeconds = 0.10f;
        public int PunchCadenceVersion;
        private const float PunchWindupSeconds = 0.12f;
        private const float PunchRecoverySeconds = 0.06f;
        private const float PunchGapSeconds = 0.01f;
        private bool scriptedPunch, scriptedHit;
        private float scriptedStart;
        private Vector2 scriptedDirection, lastScriptedPoint;
        private PersonBehaviour scriptedVictim;
        private Arm scriptedArm;
        private readonly RaycastHit2D[] punchHits = new RaycastHit2D[64];
        private readonly List<PunchPair> punchPairs = new List<PunchPair>();
        private struct PunchPair { public Collider2D A, B; }
        private bool PlayerManipulatingSelf()
        {
            if (!Input.GetMouseButton(0)) return false;
            var held = DragTool.GetHeldObject();
            if (!held) return false;
            if (held.GetComponentInParent<PersonBehaviour>() == person) return true;
            if (person && person.Limbs != null)
                foreach (var limb in person.Limbs)
                    if (limb && limb.PhysicalBehaviour && DragTool.IsAnyParentSelected(limb.PhysicalBehaviour)) return true;
            return false;
        }
        private void BeginScriptedPunch(Vector2 target)
        {
            scriptedPunch = true; scriptedHit = false; scriptedStart = Time.time;
            scriptedVictim = enemy; scriptedArm = activeArm; strikePhase = 1;
            Vector2 shoulder = activeArm.Upper.transform.TransformPoint(activeArm.Upper.Joint.anchor);
            scriptedDirection = (target - shoulder).normalized;
            if (scriptedDirection.sqrMagnitude < 0.5f) scriptedDirection = Vector2.right * Facing();
            lastScriptedPoint = shoulder - scriptedDirection * ArmReach() * 0.12f;
            foreach (var armPart in new[] { activeArm.Upper, activeArm.Lower })
                foreach (var a in armPart.GetComponents<Collider2D>())
                    foreach (var b in enemy.GetComponentsInChildren<Collider2D>())
                        if (a && b && !Physics2D.GetIgnoreCollision(a,b))
                        { Physics2D.IgnoreCollision(a,b,true); punchPairs.Add(new PunchPair { A=a, B=b }); }
        }
        private void EndScriptedPunch()
        {
            foreach (var pair in punchPairs)
                if (pair.A && pair.B) Physics2D.IgnoreCollision(pair.A,pair.B,false);
            punchPairs.Clear(); scriptedPunch = false; scriptedVictim = null; scriptedArm = null;
            scriptedHit = false; punchDriveUntil = 0f;
        }
        private void ScriptedPunchMotion(Vector2 target, bool inReach)
        {
            if (!scriptedPunch)
            {
                if (!inReach || Time.time < phaseUntil || PlayerManipulatingSelf()) return;
                BeginScriptedPunch(target);
            }
            if (!brain.AggressionChosen || brain.Personality != Temperament.Aggressive
                || scriptedArm != activeArm || Held(activeArm) || scriptedVictim != enemy
                || !enemy || !enemy.IsAlive() || PlayerManipulatingSelf())
            { EndScriptedPunch(); strikePhase = 0; phaseUntil = Time.time + 0.2f; return; }
            float elapsed = Time.time - scriptedStart;
            float strikeTime = Mathf.Clamp(PunchStrikeSeconds, 0.08f, 0.3f);
            int phase = elapsed < PunchWindupSeconds ? 1 : elapsed < PunchWindupSeconds + strikeTime ? 2 : 0;
            if (phase == 2 && strikePhase != 2)
            {
                Perception.ReportViolence(person, torso.transform.position, false);
            }
            strikePhase = phase;
            if (elapsed >= PunchWindupSeconds + strikeTime + PunchRecoverySeconds)
            { EndScriptedPunch(); aimUntil = 0f; phaseUntil = Time.time + PunchGapSeconds; return; }
            float bearing = Angle(scriptedDirection), side = Facing();
            float u = phase == 1 ? bearing - 155f*side : phase == 2 ? bearing : bearing - 65f*side;
            float l = phase == 1 ? bearing - 20f*side : phase == 2 ? bearing : bearing + 35f*side;
            Vector2 s = activeArm.Upper.transform.TransformPoint(activeArm.Upper.Joint.anchor);
            Vector2 e = activeArm.Lower.transform.TransformPoint(activeArm.Lower.Joint.anchor);
            Vector2 h = activeArm.Lower.transform.TransformPoint(activeArm.Grip.GripPosition);
            float du = Mathf.DeltaAngle(Angle(e-s),u), dl = Mathf.DeltaAngle(Angle(h-e),l);
            punchUpper = PunchLimit(activeArm.Upper,MotorSpace.JointTarget(activeArm.Upper,du));
            punchLower = PunchLimit(activeArm.Lower,MotorSpace.JointTarget(activeArm.Lower,dl-du));
            Drive(activeArm.Upper,punchUpper,1800f,true); Drive(activeArm.Lower,punchLower,1800f,true);
            drivenArm = activeArm; punchDriveUntil = Time.time + 0.06f;
        }
        private float ArmReach()
        {
            Vector2 s = activeArm.Upper.transform.TransformPoint(activeArm.Upper.Joint.anchor);
            Vector2 e = activeArm.Lower.transform.TransformPoint(activeArm.Lower.Joint.anchor);
            Vector2 h = activeArm.Lower.transform.TransformPoint(activeArm.Grip.GripPosition);
            return Vector2.Distance(s,e)+Vector2.Distance(e,h);
        }
        private void TickScriptedHit()
        {
            if (!scriptedPunch) return;
            if (!OwnsPose() || !brain.AggressionChosen || brain.Personality != Temperament.Aggressive
                || !Usable(scriptedArm) || activeArm != scriptedArm || Held(activeArm)
                || !scriptedVictim || !scriptedVictim.IsAlive() || !person.IsAlive()
                || person.PainLevel > 0.45f || (!LegsWork() && Time.time - lastFooting > 0.14f) || PlayerManipulatingSelf())
            { EndScriptedPunch(); strikePhase = 0; phaseUntil = Time.time + 0.2f; return; }
            if (Time.time < scriptedStart + PunchWindupSeconds || scriptedHit) return;
            Vector2 shoulder = activeArm.Upper.transform.TransformPoint(activeArm.Upper.Joint.anchor);
            float t = Mathf.Clamp01((Time.time-scriptedStart-PunchWindupSeconds)/Mathf.Clamp(PunchStrikeSeconds,0.08f,0.3f));
            Vector2 point = shoulder + scriptedDirection * ArmReach() * Mathf.Lerp(-0.12f,1f,t);
            Vector2 delta = point-lastScriptedPoint;
            float radius = Mathf.Clamp(ArmReach()*0.08f,0.025f,0.12f);
            int count = Physics2D.CircleCastNonAlloc(lastScriptedPoint,radius,delta.normalized,punchHits,delta.magnitude);
            lastScriptedPoint = point;
            if (count == punchHits.Length) { scriptedHit = true; return; }
            Collider2D first = null; float nearest = float.PositiveInfinity;
            for (int i=0;i<count;i++)
            {
                var c=punchHits[i].collider;
                if (!c || c.isTrigger || c.transform.IsChildOf(transform)) continue;
                if (punchHits[i].distance < nearest) { nearest=punchHits[i].distance;first=c; }
            }
            if (!first) { if (t >= 1f) scriptedHit = true; return; }
            scriptedHit = true;
            var limb = first.GetComponentInParent<LimbBehaviour>();
            if (!limb || limb.IsAndroid || limb.ImmuneToDamage || limb.IsDismembered
                || limb.GetComponentInParent<PersonBehaviour>() != scriptedVictim) return;
            float multiplier = limb.HasBrain ? 1.15f : limb.name.ToLowerInvariant().Contains("body") ? 1f : 0.65f;
            limb.Damage(Mathf.Clamp(PunchDamage,0f,50f)*0.5f*multiplier);
            foreach (var part in scriptedVictim.Limbs)
            {
                if (!part || part.IsDismembered) continue;
                var body=part.GetComponent<Rigidbody2D>();
                if (body && body.bodyType == RigidbodyType2D.Dynamic)
                    body.AddForce((scriptedDirection*Mathf.Clamp(PunchKnockback,0f,5f)*0.25f)*body.mass,ForceMode2D.Impulse);
            }
        }
    }
}
