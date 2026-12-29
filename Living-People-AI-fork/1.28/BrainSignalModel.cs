using System;

namespace NaturalMotion
{
    public sealed class BrainSignalInput
    {
        public bool Neural, Flee, Defend, Aggressive, Attacking;
        public float RawPain, NativeAdrenaline, Injury, Bleeding, Fracture, Numbness,
            FreshDamage, Burning, Consciousness, Stress, Fatigue, Sound, Aimed,
            Witnessed, Corpse, InjuredOther, Remembered, Startle, Speed, Attention,
            Light, BalanceError, Shock, FallDanger, Sensitivity = 1f;
    }
    public sealed class BrainSignalModel
    {
        public float Pain, Fear, Adrenaline;
        public readonly float[] Regions = new float[8];
        private float surge;
        private bool initialized;
        public static float Unit(float v) { return float.IsNaN(v) || float.IsInfinity(v) ? 0f : Math.Max(0f, Math.Min(1f, v)); }
        private static float Approach(float current, float target, float dt, float up, float down)
        {
            float amount = dt * (target > current ? up : down);
            return current < target ? Math.Min(target, current + amount) : Math.Max(target, current - amount);
        }
        public void Step(BrainSignalInput s, float dt)
        {
            dt = Math.Max(0f, Math.Min(0.5f, dt));
            if (!s.Neural)
            {
                Pain = Fear = Adrenaline = surge = 0f;
                Array.Clear(Regions, 0, Regions.Length);
                initialized = false;
                return;
            }
            float conscious = Unit((s.Consciousness - 0.05f) / 0.55f);
            conscious = conscious * conscious * (3f - 2f * conscious);
            float fearTarget = Unit((s.Stress * 0.42f + s.Aimed * 0.58f + s.Witnessed * 0.32f
                + s.Corpse * 0.3f + s.InjuredOther * 0.16f + s.Injury * 0.35f + s.Sound * 0.22f
                + s.FreshDamage * 0.25f + s.Burning * 0.6f + s.Remembered * 0.08f)
                * s.Sensitivity * (s.Aggressive ? 0.72f : 1f));
            if (s.Flee) fearTarget = Math.Max(fearTarget, 0.62f + s.Aimed * 0.2f);
            fearTarget = Math.Max(fearTarget, s.FallDanger);
            fearTarget *= conscious;
            Fear = initialized ? Approach(Fear, fearTarget, dt, 2.5f, 0.1f) : fearTarget;
            float target = Unit(Fear * 0.55f + s.Sound * 0.15f + s.FreshDamage * 0.55f
                + s.Injury * 0.25f + s.Burning * 0.35f + s.Speed * 0.2f
                + (s.Attacking ? 0.4f : s.Defend ? 0.22f : 0f) + s.Aimed * 0.18f + s.Startle * 0.25f);
            target = Math.Max(target, s.FallDanger);
            surge = initialized ? Approach(surge, target, dt, 1.8f, 0.085f) : target;
            Adrenaline = Math.Max(Unit(s.NativeAdrenaline), surge);
            float physical = s.Injury * 1.1f + s.Bleeding * 0.25f + s.Fracture * 0.25f
                + s.Burning * 0.5f + s.FreshDamage * 0.8f;
            float amplified = Unit(s.RawPain) * 2.2f + physical * (1f + Fear * 0.25f);
            float analgesia = Math.Min(amplified * 0.55f, Adrenaline * 0.65f * (Unit(s.RawPain) + s.Injury));
            float painTarget = Unit((amplified - analgesia) * (1f - Unit(s.Numbness) * 0.9f)) * conscious;
            Pain = initialized ? Approach(Pain, painTarget, dt, 3.5f, 0.55f) : painTarget;
            if (conscious <= 0f) Pain = Fear = 0f;
            float wake = 0.12f + conscious * 0.88f;
            Regions[0] = Unit(0.06f + s.Attention * 0.35f + (s.Aggressive ? 0.45f : 0f) + (s.Defend ? 0.4f : 0f)) * conscious;
            Regions[1] = Unit(0.025f + s.Speed * 0.5f + (s.Flee ? 0.5f : 0f) + (s.Defend ? 0.3f : 0f) + (s.Attacking ? 0.7f : 0f)) * conscious;
            Regions[2] = Unit(0.035f + Pain * 0.9f + s.FreshDamage * 0.25f) * wake;
            Regions[3] = Unit(0.03f + s.Light * 0.25f + s.Attention * 0.4f + s.Corpse * 0.25f + s.Aimed * 0.3f) * conscious;
            Regions[4] = Unit(0.02f + s.Sound * 0.98f) * wake;
            Regions[5] = Unit(0.025f + Fear * 0.85f + s.Witnessed * 0.15f) * wake;
            Regions[6] = Unit(0.03f + s.Speed * 0.65f + (s.Flee ? 0.35f : 0f) + s.BalanceError * 0.15f) * conscious;
            Regions[7] = Unit(0.08f + Adrenaline * 0.75f + s.Shock * 0.2f);
            initialized = true;
        }
    }
}
