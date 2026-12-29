using UnityEngine;

namespace NaturalMotion
{
    public enum AttackMotion { Punch, Swing, Thrust, Gun }
    public partial class CombatController
    {
        private PhysicalBehaviour motionWeapon;
        private AttackMotion motionStyle;
        private Collider2D[] motionColliders = new Collider2D[0];
        private float swingStarted, swingBearing;
        public float FistLeanDegrees
        {
            get { return OwnsPose() && baseState == PoseState.Rest && Usable(activeArm)
                && !Held(activeArm) && Time.time < punchDriveUntil ? -4f * Facing() : 0f; }
        }
        private AttackMotion MotionFor(PhysicalBehaviour item)
        {
            if (!item)
            {
                if (motionStyle != AttackMotion.Punch) { strikePhase = 0; phaseUntil = 0f; punchDriveUntil = 0f; }
                motionWeapon = null; motionStyle = AttackMotion.Punch; return motionStyle;
            }
            if (item == motionWeapon) return motionStyle;
            motionWeapon = item;
            motionColliders = item.GetComponentsInChildren<Collider2D>();
            string label = item.name.ToLowerInvariant();
            foreach (var script in item.GetComponents<MonoBehaviour>())
                if (script) label += " " + script.GetType().Name.ToLowerInvariant();
            if (item.GetComponent<FirearmBehaviour>()) motionStyle = AttackMotion.Gun;
            else if (label.Contains("axe") || label.Contains("hammer") || (label.StartsWith("bat ") || label.Contains("baseball") || label.Contains("batbehaviour"))
                || label.Contains("club") || label.Contains("saber") || label.Contains("sabre")
                || label.Contains("energysword") || label.Contains("energy sword") || label.Contains("light sword"))
                motionStyle = AttackMotion.Swing;
            else if (label.Contains("sword") || label.Contains("knife") || label.Contains("dagger")
                || label.Contains("spear") || label.Contains("rapier") || label.Contains("katana")) motionStyle = AttackMotion.Thrust;
            else motionStyle = AttackMotion.Swing;
            strikePhase = 0; phaseUntil = 0f; punchDriveUntil = 0f;
            return motionStyle;
        }
        private Vector2 SwingTip(Vector2 hand)
        {
            Vector2 best = motionWeapon.transform.position;
            float farthest = (best - hand).sqrMagnitude;
            foreach (var collider in motionColliders)
            {
                if (!collider || !collider.enabled || !collider.gameObject.activeInHierarchy) continue;
                var bounds = collider.bounds;
                for (int x = -1; x <= 1; x += 2)
                    for (int y = -1; y <= 1; y += 2)
                    {
                        Vector2 point = collider.ClosestPoint((Vector2)bounds.center + new Vector2(bounds.extents.x * x, bounds.extents.y * y));
                        float distance = (point - hand).sqrMagnitude;
                        if (distance > farthest) { farthest = distance; best = point; }
                    }
            }
            return best;
        }
        private void SwingAttack(Vector2 target, Vector2 shoulder, Vector2 end, bool inReach)
        {
            if (strikePhase == 0 && Time.time >= phaseUntil && !inReach) { punchDriveUntil = 0f; return; }
            if (strikePhase == 0 && Time.time >= phaseUntil && inReach)
            {
                strikePhase = 1; swingStarted = Time.time;
                Vector2 delta = target - shoulder;
                swingBearing = Mathf.Atan2(delta.y, Mathf.Max(0.1f, Mathf.Abs(delta.x))) * Mathf.Rad2Deg;
            }
            float elapsed = Time.time - swingStarted;
            if (strikePhase == 1 && elapsed >= 0.16f)
            {
                strikePhase = 2; swingStarted = Time.time; elapsed = 0f;
                Perception.ReportViolence(person, torso.transform.position, false);
            }
            else if (strikePhase == 2 && elapsed >= 0.14f)
            { strikePhase = 0; phaseUntil = Time.time + UnityEngine.Random.Range(0.02f, 0.04f); aimUntil = 0f; }
            Vector2 elbow = activeArm.Lower.transform.TransformPoint(activeArm.Lower.Joint.anchor);
            float reach = Vector2.Distance(shoulder, elbow) + Vector2.Distance(elbow, end);
            float angle = strikePhase == 1 ? 110f : strikePhase == 2
                ? Mathf.Lerp(105f, Mathf.Clamp(swingBearing - 35f, -70f, 20f), Mathf.Clamp01(elapsed / 0.12f)) : 35f;
            float radians = angle * Mathf.Deg2Rad;
            Vector2 arc = new Vector2(Mathf.Cos(radians) * Facing(), Mathf.Sin(radians));
            Vector2 goal = shoulder + arc * reach * (strikePhase == 0 ? 0.65f : 0.96f);
            AimArm(goal, end, strikePhase == 2 ? 2000f : 1400f, true);
        }
    }
}
