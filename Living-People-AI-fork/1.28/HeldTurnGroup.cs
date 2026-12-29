using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    public sealed class HeldTurnGroup
    {
        public readonly List<Rigidbody2D> Items = new List<Rigidbody2D>();
        public readonly List<FixedJoint2D> Grips = new List<FixedJoint2D>();
        private readonly HashSet<Rigidbody2D> members = new HashSet<Rigidbody2D>();
        public bool Contains(Rigidbody2D body) { return body && members.Contains(body); }
        public bool Build(PersonBehaviour person, Rigidbody2D[] limbs)
        {
            foreach (var body in limbs) members.Add(body);
            foreach (var limb in person.Limbs)
            {
                var grip = limb.GripBehaviour;
                if (!grip || !grip.isHolding) continue;
                var item = grip.CurrentlyHolding;
                if (!item || item.IsBeingStabbed || item.transform.IsChildOf(person.transform)) return false;
                var bodies = item.GetComponentsInChildren<Rigidbody2D>();
                var body = item.GetComponent<Rigidbody2D>();
                if (!body || bodies.Length != 1 || body.bodyType != RigidbodyType2D.Dynamic
                    || body.constraints != RigidbodyConstraints2D.None || !body.simulated) return false;
                if (item.transform.parent && (Mathf.Abs(Mathf.DeltaAngle(0f, item.transform.parent.eulerAngles.z)) > 0.1f
                    || item.transform.parent.lossyScale.x <= 0f || item.transform.parent.lossyScale.y <= 0f)) return false;
                if (members.Add(body)) Items.Add(body);
                FixedJoint2D found = null;
                foreach (var j in grip.GetComponents<FixedJoint2D>())
                    if (j && j.enabled && j.connectedBody == body) { found = j; break; }
                if (!found) return false;
                Grips.Add(found);
            }
            foreach (var j in UnityEngine.Object.FindObjectsOfType<Joint2D>())
            {
                if (!j || !j.enabled) continue;
                bool a = Contains(j.GetComponent<Rigidbody2D>()), b = Contains(j.connectedBody);
                if (a != b) return false;
                if (a && !(j is HingeJoint2D) && !Grips.Contains(j as FixedJoint2D)) return false;
            }
            return true;
        }
        public void MirrorScales()
        {
            foreach (var item in Items)
            { var scale = item.transform.localScale; scale.x = -scale.x; item.transform.localScale = scale; }
        }
        public void RebindGrips()
        {
            foreach (var joint in Grips)
            {
                var body = joint.connectedBody;
                var anchor = joint.anchor;
                var connectedAnchor = joint.connectedAnchor;
                bool automatic = joint.autoConfigureConnectedAnchor;
                joint.enabled = false;
                joint.autoConfigureConnectedAnchor = false;
                joint.connectedBody = null;
                joint.connectedBody = body;
                joint.anchor = anchor;
                joint.connectedAnchor = connectedAnchor;
                joint.autoConfigureConnectedAnchor = automatic;
                joint.enabled = true;
            }
        }
    }
}
