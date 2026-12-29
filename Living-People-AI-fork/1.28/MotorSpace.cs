using UnityEngine;

namespace NaturalMotion
{
    public static class MotorSpace
    {
        public static float JointTarget(LimbBehaviour limb, float worldRelativeDelta)
        {
            return limb.Joint.jointAngle - worldRelativeDelta;
        }
        public static float WalkDirection(PersonBehaviour person, float worldDirection)
        {
            return -Mathf.Sign(worldDirection) * (person.AngleOffset < 0f ? -1f : 1f);
        }
        public static void AssistJoint(LimbBehaviour limb, float target, float maxSpeed, float strengthFraction, bool injuredGunArm = false)
        {
            if (!limb || !limb.Joint || (!injuredGunArm && !limb.IsCapable)) return;
            var body = limb.GetComponent<Rigidbody2D>();
            var parent = limb.Joint.connectedBody;
            if (!body || !parent || body.bodyType != RigidbodyType2D.Dynamic || parent.bodyType != RigidbodyType2D.Dynamic) return;
            float error = Mathf.DeltaAngle(limb.Joint.jointAngle, target);
            float desired = -Mathf.Clamp(error * 18f, -maxSpeed, maxSpeed);
            float acceleration = Mathf.Clamp((desired - body.angularVelocity + parent.angularVelocity) * Mathf.Deg2Rad * 25f, -350f, 350f);
            float available = Mathf.Max(0f, limb.MotorStrength) * strengthFraction;
            float torque = Mathf.Clamp(body.inertia * acceleration, -available, available);
            body.AddTorque(torque);
            parent.AddTorque(-torque);
        }
    }

    public class UprightController : MonoBehaviour
    {
        private void OnEnable() { enabled = false; }
    }
}
