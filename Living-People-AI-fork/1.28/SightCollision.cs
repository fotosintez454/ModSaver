using UnityEngine;

namespace NaturalMotion
{
    internal static class SightCollision
    {
        public static int Mask { get { return Physics2D.DefaultRaycastLayers & ~(1 << 10); } }
        public static bool Blocks(Collider2D obstacle, Collider2D observer, PhysicalBehaviour weapon)
        {
            if (!obstacle || !obstacle.enabled || !obstacle.gameObject.activeInHierarchy
                || obstacle.isTrigger || obstacle.gameObject.layer == 10) return false;
            var body = obstacle.attachedRigidbody;
            if (body && !body.simulated) return false;
            if (observer)
            {
                int observerLayer = observer.gameObject.layer == 10 ? 9 : observer.gameObject.layer;
                if (Physics2D.GetIgnoreLayerCollision(observerLayer, obstacle.gameObject.layer)
                    || Physics2D.GetIgnoreCollision(observer, obstacle)) return false;
            }
            if (weapon)
            {
                var weaponCollider = weapon.GetComponent<Collider2D>();
                if (weaponCollider && Physics2D.GetIgnoreCollision(weaponCollider, obstacle)) return false;
            }
            return true;
        }
    }
}
