using UnityEngine;

namespace NaturalMotion
{
    public partial class CombatController
    {
        private float punchStarted, punchDriveUntil, punchUpper, punchLower;
        private float punchBearing;
        private Arm drivenArm;
        private void Punch(Vector2 target, bool inReach)
        {
            if (strikePhase == 0 && Time.time >= phaseUntil && !inReach) { punchDriveUntil = 0f; return; }
            if (strikePhase == 0 && Time.time >= phaseUntil && inReach)
            {
                strikePhase = 1; punchStarted = Time.time;
                Vector2 shoulder = activeArm.Upper.transform.TransformPoint(activeArm.Upper.Joint.anchor);
                punchBearing = Angle(target - shoulder);
            }
            float elapsed = Time.time - punchStarted;
            if (strikePhase == 1 && elapsed >= 0.10f
                && (elapsed >= 0.14f || (Mathf.Abs(Mathf.DeltaAngle(activeArm.Upper.Joint.jointAngle, punchUpper)) < 22f
                    && Mathf.Abs(Mathf.DeltaAngle(activeArm.Lower.Joint.jointAngle, punchLower)) < 22f)))
            {
                strikePhase = 2; punchStarted = Time.time;
                Perception.ReportViolence(person, torso.transform.position, false);
            }
            else if (strikePhase == 2 && elapsed >= 0.12f)
            {
                strikePhase = 0; phaseUntil = Time.time + UnityEngine.Random.Range(0.02f, 0.04f);
                aimUntil = 0f;
            }
            float side = Facing();
            float upperBearing, lowerBearing;
            if (strikePhase == 1)
            {
                upperBearing = punchBearing - 155f * side;
                lowerBearing = punchBearing - 20f * side;
            }
            else if (strikePhase == 2)
            {
                upperBearing = lowerBearing = punchBearing;
            }
            else
            {
                upperBearing = punchBearing - 65f * side;
                lowerBearing = punchBearing + 35f * side;
            }
            Vector2 s = activeArm.Upper.transform.TransformPoint(activeArm.Upper.Joint.anchor);
            Vector2 e = activeArm.Lower.transform.TransformPoint(activeArm.Lower.Joint.anchor);
            Vector2 h = activeArm.Lower.transform.TransformPoint(activeArm.Grip.GripPosition);
            float du = Mathf.DeltaAngle(Angle(e - s), upperBearing);
            float dl = Mathf.DeltaAngle(Angle(h - e), lowerBearing);
            punchUpper = PunchLimit(activeArm.Upper, MotorSpace.JointTarget(activeArm.Upper, du));
            punchLower = PunchLimit(activeArm.Lower, MotorSpace.JointTarget(activeArm.Lower, dl - du));
            float speed = strikePhase == 2 ? 1800f : strikePhase == 1 ? 1000f : 500f;
            Drive(activeArm.Upper, punchUpper, speed, true);
            Drive(activeArm.Lower, punchLower, speed, true);
            drivenArm = activeArm;
            punchDriveUntil = Time.time + 0.06f;
        }
        private float PunchLimit(LimbBehaviour limb, float target)
        {
            float best = Limit(limb, target), cost = float.PositiveInfinity;
            for (int k = -1; k <= 1; k++)
            {
                float candidate = target + 360f * k;
                float limited = Limit(limb, candidate);
                float score = Mathf.Abs(candidate - limited) * 100f + Mathf.Abs(limited - limb.Joint.jointAngle);
                if (score < cost) { cost = score; best = limited; }
            }
            return best;
        }
        private void FixedUpdate()
        {
            TickScriptedHit();
            if (Time.time <= gunDriveUntil && OwnsPose() && gunDrivenArm == activeArm && Usable(activeArm)
                && CanOperateGun && !gaveUp && !PlayerManipulatingSelf()
                && !(distress && distress.IsBusy))
            {
                var gunItem = Held(activeArm);
                if (gunItem && gunItem.GetComponent<FirearmBehaviour>())
                {
                    MotorSpace.AssistJoint(activeArm.Upper, gunUpper, 600f, 0.4f, true);
                    MotorSpace.AssistJoint(activeArm.Lower, gunLower, 720f, 0.4f, true);
                }
            }
            if (Time.time > punchDriveUntil || !OwnsPose() || drivenArm != activeArm || !Usable(drivenArm)
                || PlayerManipulatingSelf() || !person.IsAlive() || person.PainLevel > 0.45f || person.Consciousness <= 0.8f
                || (distress && distress.IsBusy) || !LegsWork()
                || Mathf.Abs(Mathf.DeltaAngle(0f, torso.transform.eulerAngles.z)) > 22f) return;
            var item = Held(activeArm);
            if (item && MotionFor(item) == AttackMotion.Gun) return;
            AssistPunchJoint(activeArm.Upper, punchUpper);
            AssistPunchJoint(activeArm.Lower, punchLower);
        }
        private void AssistPunchJoint(LimbBehaviour limb, float target)
        {
            var body = limb.GetComponent<Rigidbody2D>();
            var parent = limb.Joint.connectedBody;
            if (!body || !parent || body.bodyType != RigidbodyType2D.Dynamic || parent.bodyType != RigidbodyType2D.Dynamic) return;
            float maxSpeed = strikePhase == 2 ? (Held(activeArm) ? 1400f : 2000f) : strikePhase == 1 ? 1400f : 900f;
            float error = Mathf.DeltaAngle(limb.Joint.jointAngle, target);
            float desired = -Mathf.Clamp(error * 24f, -maxSpeed, maxSpeed);
            float relativeSpeed = body.angularVelocity - parent.angularVelocity;
            float forceScale = strikePhase == 2 ? StrikeForceScale() : 1f;
            float acceleration = Mathf.Clamp((desired - relativeSpeed) * Mathf.Deg2Rad * 32f, -750f, 750f) * forceScale;
            float available = Mathf.Max(0f, limb.MotorStrength) * forceScale;
            float torque = Mathf.Clamp(body.inertia * acceleration, -available, available);
            body.AddTorque(torque);
            parent.AddTorque(-torque);
        }
    }
}
