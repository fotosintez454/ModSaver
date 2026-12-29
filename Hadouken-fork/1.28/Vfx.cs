using UnityEngine;

namespace HadoukenMod
{
    public struct Frame
    {
        public Sprite Glow;
        public Sprite Core;

        public Frame(Sprite glow, Sprite core)
        {
            Glow = glow;
            Core = core;
        }
    }

    public static class Assets
    {
        public static Frame[] Orb, Grow, Bolt, Trail, Aura, Vein;
        public static Frame[][] Flight, Impact;
        public static Frame Swirl, Spark, Halo;
        public static Sprite[] Rocks;
        public static Sprite Giver, GiverThumb, CategoryIcon;
        public static Material GlowMaterial, CoreMaterial, BloomMaterial;

        public static void Load()
        {
            Orb = Sequence("orb_", 6);
            Grow = Sequence("grow_", 4);
            Bolt = Sequence("bolt_", 5);
            Trail = Sequence("trail_", 4);
            Aura = Sequence("aura_", 4);
            Vein = Sequence("vein_", 3);

            Flight = new Frame[4][];
            Impact = new Frame[4][];
            for (int i = 0; i < 4; i++)
            {
                Flight[i] = Sequence("proj" + i + "_", 4);
                Impact[i] = Sequence("impact" + i + "_", 5);
            }

            Swirl = Pair("swirl");
            Spark = Pair("spark");
            Halo = new Frame(One("halo.png"), null);
            Rocks = new Sprite[] { One("rock_0.png"), One("rock_1.png"), One("rock_2.png") };
            Giver = One("giver.png");
            GiverThumb = One("giver_thumb.png");
            CategoryIcon = One("category.png");

            GlowMaterial = ModAPI.FindMaterial("Sprites-Default");
            CoreMaterial = ModAPI.FindMaterial("Sprites-Default");
            BloomMaterial = ModAPI.FindMaterial("VeryBright");
        }

        private static Sprite One(string name)
        {
            return ModAPI.LoadSprite("Sprites/" + name);
        }

        private static Frame Pair(string name)
        {
            return new Frame(One(name + "_g.png"), One(name + "_c.png"));
        }

        private static Frame[] Sequence(string prefix, int count)
        {
            Frame[] frames = new Frame[count];
            for (int i = 0; i < count; i++) frames[i] = Pair(prefix + i);
            return frames;
        }
    }

    public class Fx : MonoBehaviour
    {
        private static int alive;
        private static int lights;

        public Frame[] Frames;
        public float Fps;
        public float Life;
        public Vector2 Velocity;
        public float Gravity;
        public float Spin;
        public float Expand;
        public bool Fade;
        public float Opacity = 1f;

        private SpriteRenderer glow;
        private SpriteRenderer core;
        private SpriteRenderer bloom;
        private Color color;
        private float age;
        private LightSprite light2D;
        private GameObject lightHolder;
        private float lightBrightness;

        public static Fx Create(Frame frame, Color color, Vector2 position, float width, float angle,
                                int layer, int order, bool important = false)
        {
            if (!important && alive >= Tuning.MaxEffects) return null;

            GameObject go = new GameObject("HadoukenFx");
            Fx fx = go.AddComponent<Fx>();
            fx.color = color;
            fx.glow = go.AddComponent<SpriteRenderer>();
            fx.glow.sharedMaterial = Assets.GlowMaterial;

            GameObject coreObject = new GameObject("Core");
            coreObject.transform.SetParent(go.transform, false);
            fx.core = coreObject.AddComponent<SpriteRenderer>();
            fx.core.sharedMaterial = Assets.CoreMaterial;

            GameObject bloomObject = new GameObject("Bloom");
            bloomObject.transform.SetParent(go.transform, false);
            fx.bloom = bloomObject.AddComponent<SpriteRenderer>();
            fx.bloom.sharedMaterial = Assets.BloomMaterial;
            fx.bloom.sortingLayerID = layer;
            fx.bloom.sortingOrder = order + 2;

            fx.glow.sortingLayerID = layer;
            fx.core.sortingLayerID = layer;
            fx.glow.sortingOrder = order;
            fx.core.sortingOrder = order + 1;

            fx.SetFrame(frame);
            fx.SetAlpha(1f);
            fx.Place(position, angle);
            fx.SetWidth(width);
            return fx;
        }

        private void Awake()
        {
            alive++;
        }

        private void OnDestroy()
        {
            alive--;
            if (lightHolder)
            {
                lights--;
                Destroy(lightHolder);
            }
        }

        public void Kill()
        {
            if (this) Destroy(gameObject);
        }

        public void SetFrame(Frame frame)
        {
            glow.sprite = frame.Glow;
            core.sprite = frame.Core;
            bloom.sprite = frame.Core;
        }

        public void SetAlpha(float alpha)
        {
            alpha = Mathf.Clamp01(alpha) * Opacity;
            glow.color = new Color(color.r, color.g, color.b, alpha);
            Color bright = Color.Lerp(color, Color.white, Tuning.CoreWhiteness);
            core.color = new Color(bright.r, bright.g, bright.b, alpha);
            bloom.color = new Color(color.r, color.g, color.b, alpha * Tuning.Bloom);
        }

        public void SetRaw(Sprite sprite)
        {
            glow.sprite = sprite;
            glow.color = Color.white;
            core.sprite = null;
            bloom.sprite = null;
        }

        public void Place(Vector2 position, float angle)
        {
            transform.position = new Vector3(position.x, position.y, 0f);
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            if (lightHolder) lightHolder.transform.position = transform.position;
        }

        public void SetWidth(float width)
        {
            if (!glow.sprite) return;
            float scale = width / Mathf.Max(0.01f, glow.sprite.bounds.size.x);
            transform.localScale = new Vector3(scale, scale, 1f);
        }

        public void SetScale(float x, float y)
        {
            transform.localScale = new Vector3(x, y, 1f);
        }

        public void SetLight(float radius, float brightness)
        {
            radius *= Tuning.LightRadiusScale;
            brightness = Mathf.Min(brightness * Tuning.LightScale, Tuning.MaxLightBrightness);
            if (!lightHolder)
            {
                if (lights >= Tuning.MaxLights) return;
                lights++;
                lightHolder = new GameObject("HadoukenLight");
                lightHolder.transform.position = transform.position;
                light2D = ModAPI.CreateLight(lightHolder.transform, color, radius, brightness);
            }
            lightBrightness = brightness;
            light2D.Radius = radius;
            light2D.Brightness = brightness;
        }

        private void Update()
        {
            if (Life <= 0f) return;

            float dt = Time.deltaTime;
            age += dt;
            if (age >= Life)
            {
                Destroy(gameObject);
                return;
            }

            float t = age / Life;
            if (Frames != null && Frames.Length > 0)
            {
                int index = Fps > 0f
                    ? (int)(age * Fps) % Frames.Length
                    : Mathf.Min((int)(t * Frames.Length), Frames.Length - 1);
                SetFrame(Frames[index]);
            }

            Velocity.y -= Gravity * dt;
            transform.position += (Vector3)(Velocity * dt);
            if (Spin != 0f) transform.Rotate(0f, 0f, Spin * dt);
            if (Expand != 0f) transform.localScale *= 1f + Expand * dt;
            if (Fade)
            {
                float alpha = Mathf.Clamp01((1f - t) * 1.6f);
                if (core.sprite) SetAlpha(alpha);
                else glow.color = new Color(glow.color.r, glow.color.g, glow.color.b, alpha);
            }
            if (lightHolder)
            {
                lightHolder.transform.position = transform.position;
                light2D.Brightness = lightBrightness * (1f - t);
            }
        }
    }

    public static class Shake
    {
        public static void At(Vector2 position, float intensity)
        {
            if (CameraShakeBehaviour.main)
                CameraShakeBehaviour.main.Shake(intensity, position, 0.15f);
        }
    }
}
