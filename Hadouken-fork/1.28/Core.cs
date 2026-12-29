using UnityEngine;

namespace HadoukenMod
{
    public static class Tuning
    {
        public const string CategoryName = "Hadouken";
        public const string InputId = "accyzz.hadouken.v14";

        public const float TapTime = 0.25f;
        public const float FullChargeTime = 3f;
        public const float Cooldown = 0.2f;
        public const float MinConsciousness = 0.5f;

        public const float MaxMultiplier = 100f;
        public const float MaxBlastRadius = 9f;
        public const float MaxImpactWidth = 16f;
        public const int MaxEffects = 220;
        public const int MaxLights = 16;
        public const int MaxObjectsDestroyed = 40;
        public const int MaxCutsPerBlast = 60;

        public const float LightRadiusScale = 0.8f;
        public const float LightScale = 0.35f;
        public const float MaxLightBrightness = 1.1f;
        public const float CoreWhiteness = 0.5f;
        public const float Bloom = 0.3f;
        public const float SoundVolume = 1f;

        public const float TapSpeed = 22f;
        public const float MinChargedSpeed = 23f;
        public const float MaxChargedSpeed = 36f;

        public const float DestroyMassPerPower = 22f;

        public static readonly Color DefaultColor = new Color(0.18f, 0.47f, 1f, 1f);

        public static float SizeBoost(float multiplier)
        {
            return 1f + Mathf.Log10(Mathf.Clamp(multiplier, 1f, MaxMultiplier)) * 0.5f;
        }
    }

    public static class Arm
    {
        public static void Read(LimbBehaviour hand, out Vector2 tip, out Vector2 direction)
        {
            Transform t = hand.transform;
            Vector2 elbow = hand.Joint ? (Vector2)t.TransformPoint(hand.Joint.anchor) : (Vector2)t.position;
            tip = t.position;

            SpriteRenderer skin = hand.GetComponent<SpriteRenderer>();
            if (skin && skin.sprite)
            {
                Bounds b = skin.sprite.bounds;
                Vector2 a = t.TransformPoint(b.center + Vector3.up * b.extents.y);
                Vector2 c = t.TransformPoint(b.center - Vector3.up * b.extents.y);
                tip = (a - elbow).sqrMagnitude > (c - elbow).sqrMagnitude ? a : c;
            }
            direction = (tip - elbow).normalized;
        }
    }

    public static class Ownership
    {
        public static bool IsProtected(PersonBehaviour owner, Transform target)
        {
            if (!owner || !target) return false;
            if (target.IsChildOf(owner.transform)) return true;

            LimbBehaviour limb = target.GetComponentInParent<LimbBehaviour>();
            if (limb && limb.Person == owner) return true;

            foreach (LimbBehaviour own in owner.Limbs)
            {
                if (!own || !own.GripBehaviour) continue;
                PhysicalBehaviour held = own.GripBehaviour.CurrentlyHolding;
                if (held && target.IsChildOf(held.transform)) return true;
            }
            return false;
        }
    }
}
