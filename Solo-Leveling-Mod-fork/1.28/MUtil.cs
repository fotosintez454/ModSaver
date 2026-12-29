using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.Events;
using UnityEngine.UI;
using static Mod.Mod;

namespace MUtil
{

    public static class MUtil
    {
        private static Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();

        public static void PreloadSkinSprites(string skinFolder)
        {
            var limbNames = new string[]
            {
                "Head", "UpperBody", "MiddleBody", "LowerBody",
                "UpperLegFront", "LowerLegFront", "FootFront",
                "UpperLeg", "LowerLeg", "Foot",
                "UpperArmFront", "LowerArmFront", "UpperArm", "LowerArm"
            };

            foreach (string name in limbNames)
            {
                string baseName = name.Replace("Front", "");

                string altSpriteFile = $"{skinFolder}/{baseName}2.png";
                string spriteFile = $"{skinFolder}/{baseName}.png";

                Sprite sprite = ModAPI.LoadSprite(altSpriteFile);
                if (sprite == null)
                    sprite = ModAPI.LoadSprite(spriteFile);

                if (sprite != null)
                {
                    spriteCache[$"{skinFolder}_{name}"] = sprite;
                    Debug.Log($"[SkinMenu] Preloaded sprite for {name} from {skinFolder}");
                }
                else
                {
                    Debug.LogWarning($"[SkinMenu] Failed to preload sprite for {name}: {altSpriteFile} or {spriteFile}");
                }
            }
        }

        public static void SetLimbSprite(LimbBehaviour limb, Sprite sprite)
        {
            if (limb == null || sprite == null)
            {
                Debug.LogWarning("Limb or sprite is null. Skipping sprite assignment.");
                return;
            }

            var renderer = limb.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                Debug.LogWarning("SpriteRenderer not found on the limb. Skipping.");
                return;
            }

            renderer.sprite = sprite;
            limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
        }

        public static void ApplySimpleSkinToPerson(PersonBehaviour person, string skinFolder)
        {
            if (person == null)
            {
                Debug.LogError("[SkinMenu] PersonBehaviour is null. Skin not applied.");
                return;
            }

            var limbs = person.Limbs;
            if (limbs == null)
            {
                Debug.LogError("[SkinMenu] person.Limbs is null.");
                return;
            }

            int limbCount = limbs.Length;
            var limbMap = new Dictionary<int, string>
            {
                { 0, "Head" },
                { 1, "UpperBody" },
                { 2, "MiddleBody" },
                { 3, "LowerBody" },
                { 4, "UpperLegFront" },
                { 5, "LowerLegFront" },
                { 6, "FootFront" },
                { 7, "UpperLeg" },
                { 8, "LowerLeg" },
                { 9, "Foot" },
                { 10, "UpperArmFront" },
                { 11, "LowerArmFront" },
                { 12, "UpperArm" },
                { 13, "LowerArm" }
            };

            foreach (var kvp in limbMap)
            {
                int index = kvp.Key;
                string name = kvp.Value;

                if (index < 0 || index >= limbCount || limbs[index] == null)
                {
                    Debug.LogWarning($"[SkinMenu] Limb index {index} ('{name}') is invalid/null. LimbCount={limbCount}.");
                    continue;
                }

                string cacheKey = $"{skinFolder}_{name}";
                if (spriteCache.TryGetValue(cacheKey, out Sprite sprite))
                {
                    SetLimbSprite(limbs[index], sprite);
                    Debug.Log($"[SkinMenu] Applied cached sprite to {name} ({index}).");
                }
                else
                {
                    Debug.LogWarning($"[SkinMenu] No cached sprite found for {name} in {skinFolder}");
                }
            }
        }

        public static void ClearSpriteCache()
        {
            spriteCache.Clear();
            Debug.Log("[SkinMenu] Sprite cache cleared.");
        }

        public static void SetLimbTextures(LimbBehaviour limb, string spritePath, string fleshPath, string bonePath, string damagePath, float spriteScale = 1)
        {
            if (limb == null)
            {
                Debug.LogWarning("A limb is null. Skipping texture assignment.");
                return;
            }
            var renderer = limb.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                Debug.LogWarning("SpriteRenderer not found on the limb. Skipping texture assignment.");
                return;
            }

            Sprite loadedSprite = ModAPI.LoadSprite(spritePath, spriteScale);
            renderer.sprite = loadedSprite;

            Texture2D spriteTexture = loadedSprite.texture;
            int spriteWidth = spriteTexture.width;
            int spriteHeight = spriteTexture.height;

            Debug.Log($"Sprite dimensions: {spriteWidth}x{spriteHeight}");

            Texture2D fleshTex = ModAPI.LoadTexture(fleshPath);
            Texture2D boneTex = ModAPI.LoadTexture(bonePath);
            Texture2D damageTex = ModAPI.LoadTexture(damagePath);

            fleshTex = ResizeTextureByCropping(fleshTex, spriteWidth, spriteHeight);
            boneTex = ResizeTextureByCropping(boneTex, spriteWidth, spriteHeight);
            damageTex = ResizeTextureByCropping(damageTex, spriteWidth, spriteHeight);

            renderer.material.SetTexture("_FleshTex", fleshTex);
            renderer.material.SetTexture("_BoneTex", boneTex);
            renderer.material.SetTexture("_DamageTex", damageTex);
        }

        private static Texture2D ResizeTextureByCropping(Texture2D source, int targetWidth, int targetHeight)
        {
            if (source == null) return null;

            Texture2D result = new Texture2D(targetWidth, targetHeight, TextureFormat.RGBA32, false);
            result.filterMode = FilterMode.Point;
            result.wrapMode = TextureWrapMode.Clamp;

            int offsetX = (source.width - targetWidth) / 2;
            int offsetY = (source.height - targetHeight) / 2;

            for (int y = 0; y < targetHeight; y++)
            {
                for (int x = 0; x < targetWidth; x++)
                {
                    int sourceX = x + offsetX;
                    int sourceY = y + offsetY;

                    Color pixel;

                    if (sourceX < 0 || sourceX >= source.width || sourceY < 0 || sourceY >= source.height)
                    {
                        pixel = Color.clear;
                    }
                    else
                    {
                        pixel = source.GetPixel(sourceX, sourceY);
                    }

                    result.SetPixel(x, y, pixel);
                }
            }

            result.Apply();

            Debug.Log($"Resized texture from {source.width}x{source.height} to {targetWidth}x{targetHeight} (crop/expand)");

            return result;
        }

        public static void ApplyTexturesToPerson(PersonBehaviour person, string skinFolder)
        {
            var limbMap = new Dictionary<int, string>
            {
                { 0, "Head" },
                { 1, "UpperBody" },
                { 2, "MiddleBody" },
                { 3, "LowerBody" },
                { 4, "UpperLegFront" },
                { 5, "LowerLegFront" },
                { 6, "FootFront" },
                { 7, "UpperLeg" },
                { 8, "LowerLeg" },
                { 9, "Foot" },
                { 10, "UpperArmFront" },
                { 11, "LowerArmFront" },
                { 12, "UpperArm" },
                { 13, "LowerArm" }
            };

            foreach (var kvp in limbMap)
            {
                int index = kvp.Key;
                string name = kvp.Value;

                string spriteName = name;
                if (name.EndsWith("Front"))
                {
                    spriteName = name.Replace("Front", "");
                }

                string spriteFile = $"{skinFolder}/{spriteName}.png";
                string backSpriteFile = $"{skinFolder}/{spriteName}2.png";

                string finalSprite = File.Exists(backSpriteFile) ? backSpriteFile : spriteFile;

                string flesh = $"flesh/flesh {spriteName.ToLower()}.png";
                string bone = $"bone/bone {spriteName.ToLower()}.png";
                string damage = $"damage.png";

                SetLimbTextures(person.Limbs[index], finalSprite, flesh, bone, damage);
            }
        }

        public static void StaticHeight(GameObject instance, float height)
        {
            float fscale = height / 1.7f;
            Vector3 scale = new Vector3(fscale, fscale, fscale);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(instance.transform.localScale.x);
            instance.transform.localScale = scale;
        }

        public static GameObject SpawnCustomAttachment(
            Transform parentLimb,
            string name,
            object spriteInput,
            Color color,
            Vector3 localPosition,
            Vector3 localScale,
            int orderOffset = 1,
            string sortingLayerName = null
        )
        {
            if (parentLimb == null)
            {
                Debug.LogWarning("Parent limb is null. Cannot spawn custom attachment.");
                return null;
            }

            Sprite sprite = null;

            if (spriteInput is Sprite s)
            {
                sprite = s;
            }
            else if (spriteInput is string path)
            {
                sprite = ModAPI.LoadSprite(path);
            }
            else
            {
                Debug.LogWarning("Invalid spriteInput type. Must be Sprite or string.");
                return null;
            }

            var attachment = new GameObject(name);
            attachment.transform.SetParent(parentLimb);
            attachment.transform.localPosition = localPosition;
            attachment.transform.localScale = localScale;
            attachment.transform.rotation = parentLimb.rotation;

            var spriteRenderer = attachment.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = color;

            var parentRenderer = parentLimb.GetComponent<SpriteRenderer>();
            if (parentRenderer != null)
            {
                spriteRenderer.sortingLayerName = sortingLayerName ?? parentRenderer.sortingLayerName;
                spriteRenderer.sortingOrder = parentRenderer.sortingOrder + orderOffset;
            }

            return attachment;
        }

        public static void SetMass(PersonBehaviour person, float level)
        {
            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.Vitality *= level + 1f;
                limb.BaseStrength *= level + 1f;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= level;
                    phys.TrueInitialMass *= level;
                    phys.rigidbody.mass *= level;
                }
            }
        }

        public static void SetSprite(GameObject gameObject, string spritePath)
        {
            SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            spriteRenderer.sprite = ModAPI.LoadSprite(spritePath);
        }

        public static void SetAudio(GameObject gameObject, string audioPath, float distortionLevel = 0.75f, float volume = 1f, float maxDistance = 1000f)
        {
            AudioSource audioSource = gameObject.GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            AudioClip audioClip = ModAPI.LoadSound(audioPath);
            audioSource.clip = audioClip;

            audioSource.volume = volume;
            audioSource.spatialBlend = 1;
            audioSource.maxDistance = maxDistance;

            var distortionFilter = gameObject.GetComponent<AudioDistortionFilter>();
            if (distortionFilter == null)
            {
                distortionFilter = gameObject.AddComponent<AudioDistortionFilter>();
            }
            distortionFilter.distortionLevel = distortionLevel;

            audioSource.Play();
        }
    }

    public static class ColorHelper
    {
        public static void ChangeBruiseColor(PersonBehaviour person, Color32 color)
        {
            person.SetBruiseColor(color.r, color.g, color.b);
            person.SetSecondBruiseColor(color.r, color.g, color.b);
            person.SetThirdBruiseColor(color.r, color.g, color.b);
        }

        public static void ChangeBloodColor(PersonBehaviour person, Color32 color)
        {
            person.SetBloodColour(color.r, color.g, color.b);
        }
    }

    public class ExampleUsageAudio : MonoBehaviour
    {
        private void Start()
        {
            GameObject audioObject = new GameObject("AudioObject");

            MUtil.SetAudio(audioObject, "sounds/blast.wav");

            audioObject.transform.SetParent(transform, false);
        }
    }

    public class SpriteUtility : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;


        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void SetSprite(string spritePath)
        {
            spriteRenderer.sprite = ModAPI.LoadSprite(spritePath, 3);
        }

        public void FadeInSprite(float speed)
        {
            StartCoroutine(FadeIn(spriteRenderer, speed));
        }

        public void FadeOutSprite(float speed)
        {
            StartCoroutine(FadeOut(spriteRenderer, speed));
        }

        private IEnumerator FadeIn(SpriteRenderer spriteRenderer, float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                spriteRenderer.color = new Color(1f, 1f, 1f, Mathf.Lerp(0f, 1f, t));
                elapsed += Time.deltaTime;
                yield return null;
            }

            spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
        }

        private IEnumerator FadeOut(SpriteRenderer spriteRenderer, float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                spriteRenderer.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0.05f, t));
                elapsed += Time.deltaTime;
                yield return null;
            }

            spriteRenderer.color = new Color(1f, 1f, 1f, 0.05f);
            spriteRenderer.enabled = false;
        }
    }

    public class ExampleUsageFade : MonoBehaviour
    {
        private void Start()
        {
            Transform head = transform.Find("Head");
            SpriteUtility spriteUtility = head.gameObject.AddComponent<SpriteUtility>();
            spriteUtility.SetSprite("бывп.png");

            float fadeInSpeed = 1f;
            spriteUtility.FadeInSprite(fadeInSpeed);



            SpriteUtility spriteUtilityout = head.gameObject.AddComponent<SpriteUtility>();
            spriteUtilityout.SetSprite("бывп.png");

            float fadeOutSpeed = 1f;
            spriteUtilityout.FadeOutSprite(fadeOutSpeed);

        }
    }

    public class Consc : MonoBehaviour
    {
        public bool isActive = true;

        private PersonBehaviour personBehaviour;

        void Start()
        {







            personBehaviour = GetComponent<PersonBehaviour>();
        }

        void Update()
        {
            if (isActive && personBehaviour != null)
            {
                personBehaviour.Consciousness = 1f;


                personBehaviour.PainLevel = 0f;


                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.HealBone();
                    limb.Person.OxygenLevel = 1f;
                    limb.Person.ShockLevel = 0f;
                    limb.Person.Consciousness = 1f;
                    limb.Person.PainLevel = 0f;
                }
            }
        }

        public void ToggleActivity(bool newState)
        {
            isActive = newState;
        }
    }

    public class BloodParticleController : MonoBehaviour
    {
        public ParticleSystem bloodParticles;

        void Start()
        {
            var emission = bloodParticles.emission;
            emission.rateOverTime = 10;

            var main = bloodParticles.main;
            main.maxParticles = 50;
            main.startLifetime = 1.0f;
            main.startSize = 0.3f;
            main.startColor = new Color(1f, 0f, 0f, 0.5f);
        }
    }

    public class HealthRegenerator : MonoBehaviour
    {
        [Header("Second Life Settings")]
        public bool Immortal = false;
        public bool IsRegenerating = true;
        [Tooltip("Сколько процентов здоровья восстанавливать в секунду (0.01 = 1%)")]
        [Range(0f, 1f)] public float healPercentPerSecond = 0.01f;
        public float bleedReduceFactor = 0.9f;
        public float regenerationDelay = 0f;
        public float regenerationProgress = 0.16f;
        public float regenerationSkin = 0.5f;

        [Header("Advanced Settings")]
        public bool healBones = true;
        public bool healBurns = true;
        public bool healAcid = true;
        public bool healRot = true;
        public bool healSkinDamage = true;
        public bool stopBleeding = true;
        public bool restoreBlood = true;
        public float bloodRestoreAmount = 0.5f;

        [Header("Damage Reduction")]
        public bool reduceDamage = false;
        public float damageMultiplier = 0.5f;
        public float painMultiplier = 0.5f;

        private PersonBehaviour person;
        private float timeSinceDamage = 0f;
        private float lastHealth = 0f;

        void Start()
        {
            person = GetComponent<PersonBehaviour>();

            if (reduceDamage && person != null)
            {
                foreach (var limb in person.Limbs)
                {
                    limb.ImpactDamageMultiplier *= damageMultiplier;
                    limb.ImpactPainMultiplier *= painMultiplier;
                }
            }

            if (person != null)
            {
                lastHealth = GetTotalHealth();
            }
        }

        void FixedUpdate()
        {
            if (!IsRegenerating || person == null) return;

            if (person.IsAlive() || Immortal)
            {
                float currentHealth = GetTotalHealth();
                if (currentHealth < lastHealth)
                {
                    timeSinceDamage = 0f;
                }
                lastHealth = currentHealth;

                timeSinceDamage += Time.fixedDeltaTime;
                if (timeSinceDamage >= regenerationDelay)
                {
                    Healing();
                }
            }
        }

        private float GetTotalHealth()
        {
            float total = 0f;
            foreach (var limb in person.Limbs)
                total += limb.Health;
            return total;
        }

        private void Healing()
        {
            person.Consciousness = 100f;
            person.PainLevel = 0f;
            person.AdrenalineLevel = 100f;
            person.Braindead = false;
            person.BrainDamaged = false;
            person.BrainDamagedTime = 0f;
            person.Heartbeat = 120f;
            person.OxygenLevel = 1f;

            foreach (var limb in person.Limbs)
            {
                if (restoreBlood)
                    limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("BLOOD"), bloodRestoreAmount);

                limb.Numbness = 0f;

                if (stopBleeding)
                {
                    limb.CirculationBehaviour.BleedingRate *= bleedReduceFactor;
                    limb.CirculationBehaviour.InternalBleedingIntensity = 0f;
                    if (limb.CirculationBehaviour.BleedingRate < 0.01f)
                        limb.CirculationBehaviour.BleedingRate = 0f;
                }

                float healAmount = limb.InitialHealth * healPercentPerSecond * Time.fixedDeltaTime;
                limb.Health = Mathf.Min(limb.Health + healAmount, limb.InitialHealth);

                if (healBones)
                    limb.HealBone();

                limb.LungsPunctured = false;
                limb.CirculationBehaviour.BloodFlow = 1f;
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;

                if (healBurns)
                {
                    limb.PhysicalBehaviour.BurnProgress -= Time.deltaTime * regenerationProgress;
                    limb.PhysicalBehaviour.BurnProgress = Mathf.Max(0, limb.PhysicalBehaviour.BurnProgress);
                }

                if (healAcid)
                {
                    limb.SkinMaterialHandler.AcidProgress -= Time.deltaTime * regenerationProgress / 2f;
                    limb.SkinMaterialHandler.AcidProgress = Mathf.Max(0, limb.SkinMaterialHandler.AcidProgress);
                }

                if (healRot)
                {
                    limb.SkinMaterialHandler.RottenProgress -= Time.deltaTime * regenerationProgress / 2f;
                    limb.SkinMaterialHandler.RottenProgress = Mathf.Max(0, limb.SkinMaterialHandler.RottenProgress);
                }

                if (healSkinDamage)
                {
                    float factor = Mathf.Pow(regenerationSkin, Time.deltaTime);
                    for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                    {
                        limb.SkinMaterialHandler.damagePoints[i].z *= factor;
                    }
                }

                limb.SkinMaterialHandler.Sync();
            }
        }

        public void SetRegeneration(bool enabled)
        {
            IsRegenerating = enabled;
        }

        public void InstantHeal()
        {
            if (person == null) return;

            foreach (var limb in person.Limbs)
            {
                limb.Health = limb.InitialHealth;
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("BLOOD"), 2f);
                limb.CirculationBehaviour.BleedingRate = 0f;
                limb.CirculationBehaviour.InternalBleedingIntensity = 0f;
                limb.PhysicalBehaviour.BurnProgress = 0f;
                limb.SkinMaterialHandler.AcidProgress = 0f;
                limb.SkinMaterialHandler.RottenProgress = 0f;
                limb.HealBone();
            }

            person.Consciousness = 1f;
            person.PainLevel = 0f;
            person.OxygenLevel = 1f;
        }
    }

    public class NoFear : MonoBehaviour
    {
        public PersonBehaviour person;

        protected void Start()
        {
            person = GetComponent<PersonBehaviour>();

            person.ShockLevel = 0f;
            person.PainLevel = 0f;
            person.AdrenalineLevel = 0f;
        }

        void Update()
        {
            person.Consciousness = 1f;
        }
    }

    public class tier : MonoBehaviour
    {
        void Start()
        {
            foreach (LimbBehaviour Limbs in GetComponent<PersonBehaviour>().Limbs)
            {
                Limbs.Health *= 10000f;
                Limbs.InitialHealth *= 10000f;
                Limbs.Vitality *= 7f;
                Limbs.BaseStrength *= 7f;
                Limbs.BreakingThreshold *= 10000f;
                Limbs.RegenerationSpeed *= 90f;
                PhysicalBehaviour phys = Limbs.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    float r_mass = phys.InitialMass * 5;
                    phys.InitialMass = r_mass;
                    phys.TrueInitialMass = r_mass;
                    phys.rigidbody.mass = r_mass;
                }
                phys.Disintegratable = true;
                phys.ChargeBurns = true;
                phys.ConductOverride = true;
                phys.ForceNoCharge = true;

            }
        }
    }

    public class particletoobj : MonoBehaviour
    {
        public GameObject objectforsetting;

        public void Update()
        {

            transform.position = objectforsetting.transform.position;

        }

    }

    public class ifdeltodel : MonoBehaviour
    {
        public GameObject deleteobject;
        public bool despawnparticlesiftheyareeventherelol = false;

        public void OnDestroy()
        {
            deleteobject.AddComponent<destroyparticle>().despawnparticles = despawnparticlesiftheyareeventherelol;
        }

    }

    public class destroyparticle : MonoBehaviour
    {
        public bool despawnparticles = false;

        public void Start()
        {
            StartCoroutine(delete());
        }

        private IEnumerator delete()
        {

            if (despawnparticles == true)
            {
                gameObject.GetComponent<ParticleSystem>().Stop();

                yield return new WaitForSeconds(1f);
            }

            Destroy(gameObject);
            yield return new WaitForSeconds(0f);
        }

    }

    public class BulletProof : MonoBehaviour
    {
        private LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb == null) return;

            limb.PhysicalBehaviour.BulletPenetration = false;
            limb.PhysicalBehaviour.Properties.ShotImpact = null;
            limb.PhysicalBehaviour.Properties.BulletSpeedAbsorptionPower = 0f;

            limb.ShotDamageMultiplier = 0f;
        }

        protected void Update()
        {
            if (limb == null) return;

            limb.ShotDamageMultiplier = 0f;

            if (limb.Person != null)
            {
                limb.Person.Braindead = false;
                limb.Person.BrainDamaged = false;
                limb.Person.ShockLevel = 0f;
                limb.Person.PainLevel = 0f;
            }

            if (limb.CirculationBehaviour != null)
            {
                limb.CirculationBehaviour.IsPump = true;
                limb.CirculationBehaviour.GunshotWoundCount = 0;
                limb.CirculationBehaviour.BleedingRate = 0f;
            }
        }
    }

    public class AddForBloodThing : MonoBehaviour
    {
        private LimbBehaviour limb;
        private bool conscious = true;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
        }

        protected void Update()
        {
            limb.CirculationBehaviour.IsPump = true;
            limb.CirculationBehaviour.GunshotWoundCount = 0;
            limb.CirculationBehaviour.HealBleeding();

            limb.Person.ShockLevel = 0f;
            limb.Person.PainLevel = 0f;
        }
    }

    public class dead : MonoBehaviour
    {
        private PersonBehaviour person;
        private float timer = 0f;
        private const float interval = 0.1f;
        private bool wasAlive = true;

        void Start()
        {
            person = GetComponent<PersonBehaviour>();
        }

        void Update()
        {
            bool headAlive = person.Limbs[0] != null && person.Limbs[0].IsConsideredAlive;
            bool upperBodyAlive = person.Limbs[1] != null && person.Limbs[1].IsConsideredAlive;

            if (!headAlive || !upperBodyAlive)
            {
                if (wasAlive)
                {
                    DisableLimbAwakening();
                    wasAlive = false;
                }

                timer += Time.deltaTime;
                if (timer >= interval)
                {
                    float damage = person.Limbs[0].InitialHealth * 0.01f;
                    foreach (LimbBehaviour limb in person.Limbs)
                    {
                        if (limb != null)
                        {
                            limb.Health -= damage;
                        }
                    }
                    timer = 0f;
                }
            }
            else
            {
                if (!wasAlive)
                {
                    EnableLimbAwakening();
                    wasAlive = true;
                }
                timer = 0f;
            }
        }

        private void DisableLimbAwakening()
        {
            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb != null)
                {
                    LimbAwakening awakening = limb.GetComponent<LimbAwakening>();
                    if (awakening != null)
                    {
                        awakening.enabled = false;
                    }
                }
            }
        }

        private void EnableLimbAwakening()
        {
            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb != null)
                {
                    LimbAwakening awakening = limb.GetComponent<LimbAwakening>();
                    if (awakening != null)
                    {
                        awakening.enabled = true;
                    }
                }
            }
        }
    }

    public class LimbAwakening : MonoBehaviour
    {
        private LimbBehaviour limb;
        private bool conscious = true;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
        }

        protected void Update()
        {
            if (limb.IsConsideredAlive)
            {
                limb.Numbness = float.NegativeInfinity;
                limb.Person.Heartbeat = 60f;
                limb.Person.BrainDamaged = false;
                limb.Person.Consciousness = 1f;
                limb.Person.OxygenLevel = 1f;

                limb.Person.ShockLevel = 0f;
                limb.Person.PainLevel = 0f;
            }
        }
    }
}
