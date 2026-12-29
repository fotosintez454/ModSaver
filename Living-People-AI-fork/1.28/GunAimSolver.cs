using UnityEngine;

namespace NaturalMotion
{
    public static class GunAimSolver
    {
        private static Vector2 Rotate(Vector2 v, float degrees)
        {
            float r = degrees * Mathf.Deg2Rad;
            return new Vector2(v.x * Mathf.Cos(r) - v.y * Mathf.Sin(r),
                v.x * Mathf.Sin(r) + v.y * Mathf.Cos(r));
        }
        private static float Angle(Vector2 v) { return Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg; }
        private static float Fit(float value, Vector2 limits, float current)
        {
            float best = Mathf.Clamp(value, limits.x, limits.y), score = float.PositiveInfinity;
            for (int k = -2; k <= 2; k++)
            {
                float candidate = Mathf.Clamp(value + 360f * k, limits.x, limits.y);
                float s = Mathf.Abs(Mathf.DeltaAngle(candidate, value)) * 100f + Mathf.Abs(candidate - current);
                if (s < score) { score = s; best = candidate; }
            }
            return best;
        }
        public static void Solve(Vector2 shoulder, Vector2 elbow, Vector2 muzzle, Vector2 barrel,
            Vector2 target, float upperNow, float lowerNow, Vector2 upperLimits, Vector2 lowerLimits,
            out float upper, out float lower)
        {
            float preferred = Angle(target - shoulder) - 35f * (target.x >= shoulder.x ? 1f : -1f);
            float ideal = Fit(upperNow - Mathf.DeltaAngle(Angle(elbow - shoulder), preferred), upperLimits, upperNow);
            upper = upperNow; lower = lowerNow;
            float best = float.PositiveInfinity;
            for (int pass = 0; pass < 3; pass++)
            {
                float center = upper;
                int count = pass == 0 ? 26 : 8;
                for (int i = 0; i <= count; i++)
                {
                    float u = pass == 0 ? (i == 25 ? ideal : i == 26 ? Mathf.Clamp(upperNow, upperLimits.x, upperLimits.y)
                        : Mathf.Lerp(upperLimits.x, upperLimits.y, i / 24f))
                        : Mathf.Clamp(center + (i - 4) * (pass == 1 ? 2f : 0.4f), upperLimits.x, upperLimits.y);
                    float du = upperNow - u;
                    Vector2 e = shoulder + Rotate(elbow - shoulder, du);
                    float l = lowerNow;
                    for (int iteration = 0; iteration < 5; iteration++)
                    {
                        float total = du + lowerNow - l;
                        Vector2 m = e + Rotate(muzzle - elbow, total);
                        float turn = Mathf.DeltaAngle(Angle(barrel), Angle(target - m));
                        l = Fit(lowerNow + du - turn, lowerLimits, lowerNow);
                    }
                    float rotation = du + lowerNow - l;
                    Vector2 predictedMuzzle = e + Rotate(muzzle - elbow, rotation);
                    Vector2 predictedBarrel = Rotate(barrel, rotation);
                    float error = Mathf.Abs(Vector2.SignedAngle(predictedBarrel, target - predictedMuzzle));
                    float posture = Mathf.Abs(Mathf.DeltaAngle(Angle(elbow - shoulder) + du, preferred));
                    float cost = error * error * 30f + posture * posture * 0.02f
                        + (Mathf.Abs(u - upperNow) + Mathf.Abs(l - lowerNow)) * 0.002f;
                    if (cost < best) { best = cost; upper = u; lower = l; }
                }
            }
        }
    }
}
