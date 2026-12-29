using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NaturalMotion
{
    public sealed class BrainNetworkGraphic : MaskableGraphic
    {
        public BrainTelemetry Telemetry;
        public float Clock;
        private Vector2[] outline;
        private readonly List<Vector2[]> folds = new List<Vector2[]>();
        private readonly List<Vector2[]> tracts = new List<Vector2[]>();
        private static readonly Color Blue = new Color(0.13f, 0.66f, 1f);
        private static readonly Color Gold = new Color(1f, 0.78f, 0.15f);
        private static readonly Color Red = new Color(1f, 0.22f, 0.16f);
        private static Color Alpha(Color c, float a) { c.a = a; return c; }
        private void Prepare()
        {
            if (outline != null) return;
            outline = Smooth(BrainAnatomy.Outline, true);
            foreach (var p in BrainAnatomy.Folds) folds.Add(Smooth(p, false));
            foreach (var p in BrainAnatomy.Tracts) tracts.Add(Smooth(p, false));
        }
        private static Vector2[] Smooth(Vector2[] input, bool closed)
        {
            var result = new List<Vector2>();
            int segments = closed ? input.Length : input.Length - 1;
            for (int i = 0; i < segments; i++)
            {
                Vector2 a = input[closed ? (i - 1 + input.Length) % input.Length : Mathf.Max(0, i - 1)];
                Vector2 b = input[i], c = input[(i + 1) % input.Length];
                Vector2 d = input[closed ? (i + 2) % input.Length : Mathf.Min(input.Length - 1, i + 2)];
                for (int j = 0; j < 6; j++)
                {
                    float t = j / 6f;
                    result.Add(0.5f * ((2f * b) + (-a + c) * t + (2f * a - 5f * b + 4f * c - d) * t * t
                        + (-a + 3f * b - 3f * c + d) * t * t * t));
                }
            }
            result.Add(closed ? input[0] : input[input.Length - 1]);
            return result.ToArray();
        }
        private Vector2 Point(Vector2 p)
        {
            var r = rectTransform.rect;
            return new Vector2(r.xMin + p.x * r.width / 500f, r.yMax - p.y * r.height / 240f);
        }
        private bool Route(int a, int b)
        {
            if (a > b) { int swap = a; a = b; b = swap; }
            if (Telemetry == null) return false;
            switch (Telemetry.Mode)
            {
                case BrainActivityMode.Flight: return (a == 3 && b == 5) || (a == 1 && b == 5) || (a == 5 && b == 7) || (a == 6 && b == 7);
                case BrainActivityMode.Defense: return (a == 2 && b == 5) || (a == 0 && b == 1) || (a == 1 && b == 6);
                case BrainActivityMode.Aggression: return (a == 0 && b == 1) || (a == 1 && b == 6) || (a == 0 && b == 5);
                case BrainActivityMode.Distress: return (a == 2 && b == 5) || (a == 5 && b == 7);
                default: return false;
            }
        }
        private Color SignalColor(int group)
        {
            if (Telemetry == null) return Gold;
            if ((group == 2 && Telemetry.Model.Pain > 0.3f) || (group == 5 && Telemetry.Model.Fear > 0.35f)
                || (group == 1 && Telemetry.Mode == BrainActivityMode.Aggression)) return Red;
            return Gold;
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); Prepare();
            bool live = Telemetry != null && Telemetry.Neural;
            Color grid = new Color(0.15f, 0.39f, 0.53f, 0.10f);
            for (int x = 12; x < 490; x += 20) Line(vh, new Vector2(x, 8), new Vector2(x, 230), grid, 0.45f);
            for (int y = 10; y < 235; y += 20) Line(vh, new Vector2(8, y), new Vector2(492, y), grid, 0.45f);
            for (int x = 112; x < 371; x += 12) Line(vh, new Vector2(x, 20), new Vector2(x, x % 24 == 16 ? 23 : 21.5f), Alpha(Blue, 0.35f), 0.7f);
            Fill(vh, outline, new Vector2(225, 99), new Color(0.018f, 0.08f, 0.12f, 0.94f));
            Stroke(vh, outline, Alpha(Blue, 0.055f), 6f);
            Stroke(vh, outline, Alpha(Blue, 0.35f), 1.1f);
            for (int region = 0; region < 8; region++)
            {
                float activity = live ? Telemetry.Model.Regions[region] : 0f;
                Vector2 center = BrainAnatomy.Centers[region];
                Color c = SignalColor(region);
                Fill(vh, BrainAnatomy.Regions[region], center, Alpha(Color.Lerp(Blue, c, activity * 0.6f), 0.035f + activity * 0.09f));
                if (region >= 6) StrokeClosed(vh, BrainAnatomy.Regions[region], Alpha(Blue, 0.4f), 1f);
                Disc(vh, center, region == 7 ? 17f : 26f, Alpha(c, activity * 0.045f));
                Disc(vh, center, region == 7 ? 10f : 17f, Alpha(c, activity * 0.04f));
            }
            foreach (var path in folds)
            {
                Stroke(vh, path, new Color(0.02f, 0.05f, 0.07f, 0.8f), 3f);
                Stroke(vh, path, new Color(0.21f, 0.59f, 0.75f, 0.34f), 0.85f);
            }
            foreach (var path in tracts)
            {
                Stroke(vh, path, Alpha(Blue, 0.06f), 5f);
                Stroke(vh, path, new Color(0.44f, 0.81f, 0.96f, 0.45f), 1.15f);
            }
            for (int i = 0; i < BrainAnatomy.Links.Length; i++)
            {
                var link = BrainAnatomy.Links[i];
                Vector2 a = BrainAnatomy.Nodes[link.x], b = BrainAnatomy.Nodes[link.y];
                int ga = BrainAnatomy.Groups[link.x], gb = BrainAnatomy.Groups[link.y];
                Vector2 delta = b - a;
                Vector2 bend = (a + b) * 0.5f + new Vector2(-delta.y, delta.x) * ((i % 2 == 0 ? 1f : -1f) * 0.16f);
                bool route = Route(ga, gb);
                float value = live ? Mathf.Max(Telemetry.Model.Regions[ga], Telemetry.Model.Regions[gb]) : 0f;
                Color c = SignalColor(value > 0.3f && ga != gb ? (ga == 5 || gb == 5 ? 5 : ga) : ga);
                float duty = value * (route ? 0.85f : 0.55f);
                Quadratic(vh, a, bend, b, Alpha(Blue, live ? 0.13f : 0.045f), 0.55f);
                float cycle = Mathf.Repeat(Clock * (route ? 1.1f : 0.65f) + i * 0.618034f, 1f);
                if (live && cycle < duty && duty > 0.005f)
                {
                    float u = cycle / duty;
                    Quadratic(vh, a, bend, b, Alpha(c, route ? 0.32f : 0.12f), route ? 1.3f : 0.8f);
                    Vector2 pulse = (1f - u) * (1f - u) * a + 2f * (1f - u) * u * bend + u * u * b;
                    Disc(vh, pulse, 4f, Alpha(c, 0.12f));
                    Disc(vh, pulse, route ? 1.65f : 1.1f, Alpha(c, 0.95f));
                }
            }
            for (int i = 0; i < BrainAnatomy.Nodes.Length; i++)
            {
                Vector2 p = BrainAnatomy.Nodes[i];
                int group = BrainAnatomy.Groups[i];
                float value = live ? Telemetry.Model.Regions[group] : 0f;
                float firing = value * Mathf.Pow(0.5f + Mathf.Sin(Clock * 4f + i * 1.7f) * 0.5f, 5f);
                for (int branch = 0; branch < 3; branch++)
                {
                    float angle = i * 2.39f + branch * 2.1f;
                    Vector2 twig = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (3f + (i % 3));
                    Line(vh, p, p + twig, Alpha(Blue, live ? 0.3f : 0.08f), 0.6f);
                    Line(vh, p + twig * 0.6f, p + twig * 0.7f + new Vector2(-twig.y, twig.x) * 0.3f, Alpha(Blue, 0.18f), 0.45f);
                }
                Disc(vh, p, 5.5f + firing * 2f, Alpha(Blue, live ? 0.045f + firing * 0.06f : 0.012f));
                Disc(vh, p, 3f, Alpha(Blue, live ? 0.12f + firing * 0.2f : 0.02f));
                Disc(vh, p, 1.1f + firing * 0.6f, Alpha(Color.Lerp(Blue, Color.white, firing * 0.8f), live ? 0.65f + value * 0.35f : 0.14f));
            }
            Leader(vh, new Vector2(67, 49), new Vector2(92, 49), new Vector2(137, 69));
            Leader(vh, new Vector2(76, 155), new Vector2(111, 155), new Vector2(180, 132));
            Leader(vh, new Vector2(393, 63), new Vector2(367, 63), new Vector2(329, 98));
            Leader(vh, new Vector2(393, 174), new Vector2(369, 174), new Vector2(328, 175));
        }
        private void Leader(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c)
        { Line(vh, a, b, Alpha(Blue, 0.45f), 0.65f); Line(vh, b, c, Alpha(Blue, 0.3f), 0.65f); Disc(vh, c, 1.5f, Alpha(Blue, 0.9f)); }
        private void Stroke(VertexHelper vh, Vector2[] points, Color color, float width)
        { for (int i = 1; i < points.Length; i++) Line(vh, points[i - 1], points[i], color, width); }
        private void StrokeClosed(VertexHelper vh, Vector2[] points, Color color, float width)
        { Stroke(vh, points, color, width); Line(vh, points[points.Length - 1], points[0], color, width); }
        private void Fill(VertexHelper vh, Vector2[] points, Vector2 center, Color color)
        {
            int start = vh.currentVertCount;
            vh.AddVert(Point(center), color, Vector2.zero);
            foreach (var p in points) vh.AddVert(Point(p), color, Vector2.zero);
            for (int i = 0; i < points.Length; i++) vh.AddTriangle(start, start + i + 1, start + (i + 1) % points.Length + 1);
        }
        private void Quadratic(VertexHelper vh, Vector2 a, Vector2 control, Vector2 b, Color color, float width)
        {
            Vector2 last = a;
            for (int k = 1; k <= 6; k++)
            {
                float t = k / 6f;
                Vector2 p = (1f - t) * (1f - t) * a + 2f * (1f - t) * t * control + t * t * b;
                Line(vh, last, p, color, width); last = p;
            }
        }
        private void Line(VertexHelper vh, Vector2 a, Vector2 b, Color color, float width)
        {
            a = Point(a); b = Point(b);
            Vector2 d = (b - a).normalized, n = new Vector2(-d.y, d.x) * width * 0.5f;
            int start = vh.currentVertCount;
            vh.AddVert(a - n, color, Vector2.zero); vh.AddVert(a + n, color, Vector2.zero);
            vh.AddVert(b + n, color, Vector2.zero); vh.AddVert(b - n, color, Vector2.zero);
            vh.AddTriangle(start, start + 1, start + 2); vh.AddTriangle(start, start + 2, start + 3);
        }
        private void Disc(VertexHelper vh, Vector2 point, float radius, Color color)
        {
            Vector2 center = Point(point);
            int start = vh.currentVertCount;
            vh.AddVert(center, color, Vector2.zero);
            for (int k = 0; k < 10; k++)
            {
                float a = k * Mathf.PI * 2f / 10f;
                vh.AddVert(center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius, color, Vector2.zero);
            }
            for (int k = 0; k < 10; k++) vh.AddTriangle(start, start + k + 1, start + (k + 1) % 10 + 1);
        }
    }
}
