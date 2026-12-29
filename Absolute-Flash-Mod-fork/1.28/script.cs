using Activations;
using MUtil;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Diagnostics;
using UnityEngine.Events;
using UnityEngine.U2D;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using static DoAtTimeOnce;
using static Mod.Mod;
using static MUtil.MUtil;
using static System.Random;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.Random;
using static UnityEngine.TouchScreenKeyboard;
using static Utils;

namespace Mod
{
    public static class AssetBundleLoader
    {
        public static T LoadAssetFromAssetBundle<T>(string assemblyPath, string bundlePath, string assetName) where T : UnityEngine.Object
        {
            Assembly assembly = Assembly.LoadFrom(Path.Combine(ModAPI.Metadata.MetaLocation, assemblyPath));
            Type assetBundleType = assembly.GetType("UnityEngine.AssetBundle");

            MethodInfo loadFromFileMethod = assetBundleType.GetMethod("LoadFromFile", new Type[] { typeof(string) });
            MethodInfo loadAssetMethod = assetBundleType.GetMethod("LoadAsset", new Type[] { typeof(string), typeof(Type) });
            MethodInfo unloadMethod = assetBundleType.GetMethod("Unload");

            object assetBundle = loadFromFileMethod.Invoke(null, new object[] { Path.Combine(ModAPI.Metadata.MetaLocation, bundlePath) });
            if (assetBundle == null)
            {
                Debug.Log("Failed to load AssetBundle!");
                return null;
            }

            T asset = (T)loadAssetMethod.Invoke(assetBundle, new object[] { assetName, typeof(T) });
            if (asset == null)
            {
                Debug.Log($"Failed to load {typeof(T).Name} '{assetName}' from AssetBundle!");
                return null;
            }

            unloadMethod.Invoke(assetBundle, new object[] { false });

            return asset;
        }

        public static Material LoadMaterialFromAssetBundle(string assemblyPath, string bundlePath, string materialName)
        {
            return LoadAssetFromAssetBundle<Material>(assemblyPath, bundlePath, materialName);
        }

        public static GameObject LoadPrefabFromAssetBundle(string assemblyPath, string bundlePath, string prefabName)
        {
            return LoadAssetFromAssetBundle<GameObject>(assemblyPath, bundlePath, prefabName);
        }
    }

    public class Mod
    {
        public static string ModName;
        public static string ModPath;
        public static Texture2D BarrageTexture = ModAPI.LoadTexture("air.png");
        public static GameObject HitEffect;
        public static GameObject Storm;
        public static string AbsoluteFlash = $"Absolute Flash";
        public static Sprite ReverseFlashEyeSprite = ModAPI.LoadSprite("skins/Reverse Flash/Head1.png");

        public static void OnLoad()
        {
            ModName = ModAPI.Metadata.Name;
            ModPath = ModAPI.Metadata.MetaLocation;
            HitEffect = AssetBundleLoader.LoadPrefabFromAssetBundle("UnityEngine.AssetBundleModule.dll", "impact", "ImpactVFX");
            Storm = AssetBundleLoader.LoadPrefabFromAssetBundle("UnityEngine.AssetBundleModule.dll", "storm", "DustStorm");
            HandStormAbility.StormPrefab = Storm;
        }

        public static class BasicColor
        {
            public static readonly Color32 Red = new Color32(255, 0, 0, 255);
            public static readonly Color32 Orange = new Color32(255, 165, 0, 255);
            public static readonly Color32 Yellow = new Color32(255, 255, 0, 255);
            public static readonly Color32 Green = new Color32(0, 255, 0, 255);
            public static readonly Color32 Cyan = new Color32(0, 255, 255, 255);
            public static readonly Color32 Blue = new Color32(0, 0, 255, 255);
            public static readonly Color32 Purple = new Color32(128, 0, 128, 255);
            public static readonly Color32 Custom = new Color32(255, 255, 255, 255);

            public static Color32 GetDarker(Color32 color, float factor)
            {
                factor = Mathf.Clamp01(factor);
                return new Color32(
                    (byte)(color.r * factor),
                    (byte)(color.g * factor),
                    (byte)(color.b * factor),
                    color.a
                );
            }

            public static Color32 DarkRed => GetDarker(Red, 0.5f);
            public static Color32 DarkOrange => GetDarker(Orange, 0.5f);
            public static Color32 DarkYellow => GetDarker(Yellow, 0.5f);
            public static Color32 DarkGreen => GetDarker(Green, 0.5f);
            public static Color32 DarkCyan => GetDarker(Cyan, 0.5f);
            public static Color32 DarkBlue => GetDarker(Blue, 0.5f);
            public static Color32 DarkPurple => GetDarker(Purple, 0.5f);
            public static Color32 DarkCustom => GetDarker(Custom, 0.5f);
        }

        public static void Main()
        {
            ModAPI.RegisterCategory(
            Mod.AbsoluteFlash,
            $"<color=white>Absolute Flash Playground</color>",
            ModAPI.LoadSprite("logo.png")
            );

            #region Character

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "<color=red>[AFP]<color=red> Absolute Flash",
                    DescriptionOverride = "Absolute Flash",
                    CategoryOverride = ModAPI.FindCategory(Mod.AbsoluteFlash),
                    ThumbnailOverride = ModAPI.LoadSprite("Icon/Absolute Flash.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();

                        MUtil.ColorHelper.ChangeBruiseColor(person, BasicColor.DarkRed);

                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/Absolute Flash");

                        person.gameObject.AddComponent<NoFear>();
                        person.gameObject.AddComponent<HealthRegenerator>();
                        person.Limbs[0].gameObject.AddComponent<SlowTime>();
                        person.Limbs[0].gameObject.AddComponent<FullBodyPhase>();
                        person.Limbs[13].gameObject.AddComponent<LimbPhase>();
                        person.Limbs[11].gameObject.AddComponent<LimbPhase>();
                        person.Limbs[13].gameObject.AddComponent<HandStormAbility>();
                        person.Limbs[11].gameObject.AddComponent<HandStormAbility>();
                        var mirage = person.Limbs[1].gameObject.AddComponent<MirageCloneAbility>();
                        mirage.maxClones = 10;
                        var lightningStrike = person.Limbs[11].gameObject.AddComponent<LightningStrike>();
                        lightningStrike.lightColor = Color.red;
                        lightningStrike.fillBarColor = Color.red;
                        var lightningStrike1 = person.Limbs[13].gameObject.AddComponent<LightningStrike>();
                        lightningStrike1.lightColor = Color.red;
                        lightningStrike1.fillBarColor = Color.red;
                        person.Limbs[1].gameObject.AddComponent<BarragePower>();
                        PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
                        punch.maxDamage = 55f;

                        SlowIgnore Ignore = Instance.AddComponent<SlowIgnore>();
                        Ignore.UpdateChildrenResistance(1f);

                        foreach (LimbBehaviour limb in person.Limbs)
                        {
                            limb.gameObject.AddComponent<FlashTrail>();
                            limb.SkinMaterialHandler.intensityMultiplier = 0.7f;
                            limb.Health = 10000f;
                            limb.InitialHealth = 10000f;
                            limb.BreakingThreshold = 5000f;
                        }
                        MUtil.MUtil.StaticHeight(Instance, 1.85f);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "<color=red>[AFP]<color=red> Flash",
                    DescriptionOverride = "Flash",
                    CategoryOverride = ModAPI.FindCategory(Mod.AbsoluteFlash),
                    ThumbnailOverride = ModAPI.LoadSprite("Icon/Flash.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();

                        MUtil.ColorHelper.ChangeBruiseColor(person, BasicColor.DarkRed);

                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/Flash");

                        person.gameObject.AddComponent<NoFear>();
                        person.gameObject.AddComponent<HealthRegenerator>();
                        person.Limbs[0].gameObject.AddComponent<SlowTime>();
                        person.Limbs[0].gameObject.AddComponent<FullBodyPhase>();
                        person.Limbs[13].gameObject.AddComponent<LimbPhase>();
                        person.Limbs[11].gameObject.AddComponent<LimbPhase>();
                        person.Limbs[13].gameObject.AddComponent<HandStormAbility>();
                        person.Limbs[11].gameObject.AddComponent<HandStormAbility>();
                        var lightningStrike = person.Limbs[11].gameObject.AddComponent<LightningStrike>();
                        lightningStrike.lightColor = Color.yellow;
                        lightningStrike.fillBarColor = Color.yellow;
                        var lightningStrike1 = person.Limbs[13].gameObject.AddComponent<LightningStrike>();
                        lightningStrike1.lightColor = Color.yellow;
                        lightningStrike1.fillBarColor = Color.yellow;
                        var mirage = person.Limbs[1].gameObject.AddComponent<MirageCloneAbility>();
                        mirage.maxClones = 2;
                        mirage.spawnableName = "<color=red>[AFP]<color=red> Flash";
                        person.Limbs[1].gameObject.AddComponent<BarragePower>();
                        PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
                        punch.maxDamage = 35f;

                        SlowIgnore Ignore = Instance.AddComponent<SlowIgnore>();
                        Ignore.UpdateChildrenResistance(1f);

                        foreach (LimbBehaviour limb in person.Limbs)
                        {
                            limb.gameObject.AddComponent<FlashTrail>();
                            limb.SkinMaterialHandler.intensityMultiplier = 0.7f;
                            limb.Health = 5000f;
                            limb.InitialHealth = 5000f;
                            limb.BreakingThreshold = 500f;
                        }
                        MUtil.MUtil.StaticHeight(Instance, 1.80f);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "<color=red>[AFP]<color=red> Reverse Flash",
                    DescriptionOverride = "Reverse Flash",
                    CategoryOverride = ModAPI.FindCategory(Mod.AbsoluteFlash),
                    ThumbnailOverride = ModAPI.LoadSprite("Icon/Reverse Flash.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();

                        MUtil.ColorHelper.ChangeBruiseColor(person, BasicColor.DarkRed);

                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/Reverse Flash");

                        person.gameObject.AddComponent<NoFear>();
                        person.gameObject.AddComponent<HealthRegenerator>();
                        person.Limbs[0].gameObject.AddComponent<SlowTime>();
                        person.Limbs[0].gameObject.AddComponent<FullBodyPhase>();
                        person.Limbs[13].gameObject.AddComponent<LimbPhase>();
                        person.Limbs[11].gameObject.AddComponent<LimbPhase>();
                        person.Limbs[13].gameObject.AddComponent<HandStormAbility>();
                        person.Limbs[11].gameObject.AddComponent<HandStormAbility>();
                        var lightningStrike = person.Limbs[11].gameObject.AddComponent<LightningStrike>();
                        lightningStrike.lightColor = Color.red;
                        lightningStrike.fillBarColor = Color.red;
                        var lightningStrike1 = person.Limbs[13].gameObject.AddComponent<LightningStrike>();
                        lightningStrike1.lightColor = Color.red;
                        lightningStrike1.fillBarColor = Color.red;
                        var mirage = person.Limbs[1].gameObject.AddComponent<MirageCloneAbility>();
                        mirage.maxClones = 2;
                        mirage.spawnableName = "<color=red>[AFP]<color=red> Reverse Flash";
                        person.Limbs[1].gameObject.AddComponent<BarragePower>();
                        PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
                        punch.maxDamage = 40f;

                        SlowIgnore Ignore = Instance.AddComponent<SlowIgnore>();
                        Ignore.UpdateChildrenResistance(1f);

                        foreach (LimbBehaviour limb in person.Limbs)
                        {
                            limb.gameObject.AddComponent<FlashTrail>();
                            limb.SkinMaterialHandler.intensityMultiplier = 0.7f;
                            limb.Health = 5000f;
                            limb.InitialHealth = 5000f;
                            limb.BreakingThreshold = 500f;
                        }
                        MUtil.MUtil.StaticHeight(Instance, 1.80f);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "<color=red>[AFP]<color=red> Zoom",
                    DescriptionOverride = "Absolute Flash",
                    CategoryOverride = ModAPI.FindCategory(Mod.AbsoluteFlash),
                    ThumbnailOverride = ModAPI.LoadSprite("Icon/Zoom.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();

                        MUtil.ColorHelper.ChangeBruiseColor(person, BasicColor.DarkRed);

                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/Zoom");

                        person.gameObject.AddComponent<NoFear>();
                        person.gameObject.AddComponent<HealthRegenerator>();
                        person.Limbs[0].gameObject.AddComponent<SlowTime>();
                        person.Limbs[0].gameObject.AddComponent<FullBodyPhase>();
                        person.Limbs[13].gameObject.AddComponent<LimbPhase>();
                        person.Limbs[11].gameObject.AddComponent<LimbPhase>();
                        person.Limbs[13].gameObject.AddComponent<HandStormAbility>();
                        person.Limbs[11].gameObject.AddComponent<HandStormAbility>();
                        var mirage = person.Limbs[1].gameObject.AddComponent<MirageCloneAbility>();
                        mirage.maxClones = 5;
                        mirage.spawnableName = "<color=red>[AFP]<color=red> Zoom";
                        var lightningStrike = person.Limbs[11].gameObject.AddComponent<LightningStrike>();
                        lightningStrike.lightColor = new Color(0f, 1f, 1f, 1f);
                        lightningStrike.fillBarColor = new Color(0f, 1f, 1f, 1f);
                        var lightningStrike1 = person.Limbs[13].gameObject.AddComponent<LightningStrike>();
                        lightningStrike1.lightColor = new Color(0f, 1f, 1f, 1f);
                        lightningStrike1.fillBarColor = new Color(0f, 1f, 1f, 1f);
                        person.Limbs[1].gameObject.AddComponent<BarragePower>();
                        PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
                        punch.maxDamage = 42f;

                        SlowIgnore Ignore = Instance.AddComponent<SlowIgnore>();
                        Ignore.UpdateChildrenResistance(1f);

                        foreach (LimbBehaviour limb in person.Limbs)
                        {
                            limb.gameObject.AddComponent<FlashTrail>();
                            limb.SkinMaterialHandler.intensityMultiplier = 0.7f;
                            limb.Health = 6500f;
                            limb.InitialHealth = 6500f;
                            limb.BreakingThreshold = 650f;
                        }
                        MUtil.MUtil.StaticHeight(Instance, 1.80f);
                    }
                }
            );
            #endregion       
        }

        #region Classes

        #region powers

        public static class PhaseManager
        {
            public static bool IsFullBodyActive { get; private set; } = false;
            public static bool IsLimbActive { get; private set; } = false;

            public static void SetFullBody(bool active) => IsFullBodyActive = active;
            public static void SetLimbActive(bool active) => IsLimbActive = active;
        }

        public class VibrationSettings : MonoBehaviour
        {
            [Header("Global Vibration Settings")]
            [Range(0f, 0.5f)] public float amplitude = 0.05f;
            [Range(0f, 100f)] public float speed = 45f;
            [Range(1, 10)] public int ghostCount = 3;
            [Range(0f, 1f)] public float baseTransparency = 0.25f;
            [Range(0f, 1f)] public float transparencyVariation = 0.08f;
            [Range(0f, 2f)] public float ghostSpacing = 2f;

            public static VibrationSettings Instance { get; private set; }

            void Awake()
            {
                if (Instance == null)
                {
                    Instance = this;
                    DontDestroyOnLoad(gameObject);
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }

        public class GlobalVibration : MonoBehaviour
        {
            [Header("Individual Settings (Optional)")]
            public bool useGlobalSettings = true;
            public float amplitude = 0.05f;
            public float speed = 45f;
            public int ghostCount = 3;
            public float baseTransparency = 0.25f;
            public float transparencyVariation = 0.08f;
            public float ghostSpacing = 2f;

            public GameObject[] ghosts;
            private PersonBehaviour person;
            private VibrationSettings globalSettings;
            private bool isDestroying = false;

            public float CurrentAmplitude => useGlobalSettings && globalSettings ? globalSettings.amplitude : amplitude;
            public float CurrentSpeed => useGlobalSettings && globalSettings ? globalSettings.speed : speed;
            public int CurrentGhostCount => useGlobalSettings && globalSettings ? globalSettings.ghostCount : ghostCount;
            public float CurrentBaseTransparency => useGlobalSettings && globalSettings ? globalSettings.baseTransparency : baseTransparency;
            public float CurrentTransparencyVariation => useGlobalSettings && globalSettings ? globalSettings.transparencyVariation : transparencyVariation;
            public float CurrentGhostSpacing => useGlobalSettings && globalSettings ? globalSettings.ghostSpacing : ghostSpacing;

            void Awake()
            {
                person = GetComponent<PersonBehaviour>();
                globalSettings = VibrationSettings.Instance;

                CreateGhosts();
                StartCoroutine(VibrateBySeconds());
            }

            private void CreateGhosts()
            {
                if (isDestroying) return;

                int actualGhostCount = CurrentGhostCount;
                ghosts = new GameObject[person.Limbs.Length * actualGhostCount];
                int index = 0;

                foreach (var limb in person.Limbs)
                {
                    for (int i = 0; i < actualGhostCount; i++)
                    {
                        var ghost = new GameObject($"Ghost_{limb.name}_{i}");
                        ghost.transform.SetParent(limb.transform, false);
                        ghost.transform.localScale = Vector3.one;

                        var sr = ghost.AddComponent<SpriteRenderer>();
                        sr.sprite = limb.GetComponent<SpriteRenderer>().sprite;

                        float alpha = CurrentBaseTransparency;
                        sr.color = new Color(1f, 1f, 1f, alpha);
                        sr.sortingLayerName = limb.GetComponent<SpriteRenderer>().sortingLayerName;
                        sr.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder - (i + 1);

                        ghosts[index++] = ghost;
                    }
                }
            }

            private IEnumerator VibrateBySeconds()
            {
                float updateInterval = 0.033f;

                while (!isDestroying)
                {
                    float currentOffset = Time.time * CurrentSpeed;
                    UpdateGhosts(currentOffset);
                    yield return new WaitForSeconds(updateInterval);
                }
            }

            private void UpdateGhosts(float offset)
            {
                if (isDestroying || ghosts == null) return;

                int index = 0;
                float actualAmplitude = CurrentAmplitude;
                float actualBaseTransparency = CurrentBaseTransparency;
                float actualTransparencyVariation = CurrentTransparencyVariation;
                float actualGhostSpacing = CurrentGhostSpacing;

                foreach (var limb in person.Limbs)
                {
                    for (int i = 0; i < CurrentGhostCount; i++)
                    {
                        if (index >= ghosts.Length) break;

                        var ghost = ghosts[index++];
                        if (!ghost) continue;

                        float sin = Mathf.Sin(offset + i * actualGhostSpacing) * actualAmplitude;
                        Vector2 rand = UnityEngine.Random.insideUnitCircle * sin;
                        ghost.transform.localPosition = (Vector3)rand;
                        ghost.transform.localRotation = Quaternion.identity;

                        var sr = ghost.GetComponent<SpriteRenderer>();
                        float alpha = actualBaseTransparency + actualTransparencyVariation * Mathf.Sin(offset * 4f + i);
                        alpha = Mathf.Clamp01(alpha);
                        sr.color = new Color(1f, 1f, 1f, alpha);
                    }
                }
            }

            public void UpdateSettings(float newAmplitude, float newSpeed, int newGhostCount,
                                      float newTransparency, float newTransparencyVariation, float newGhostSpacing)
            {
                if (!useGlobalSettings)
                {
                    amplitude = newAmplitude;
                    speed = newSpeed;
                    ghostCount = newGhostCount;
                    baseTransparency = newTransparency;
                    transparencyVariation = newTransparencyVariation;
                    ghostSpacing = newGhostSpacing;

                    if (ghostCount != CurrentGhostCount)
                    {
                        DestroyGhosts();
                        CreateGhosts();
                    }
                }
            }

            public void SetUseGlobalSettings(bool useGlobal)
            {
                useGlobalSettings = useGlobal;
                DestroyGhosts();
                CreateGhosts();
            }

            private void DestroyGhosts()
            {
                if (ghosts == null) return;

                foreach (var g in ghosts)
                    if (g) Destroy(g);

                ghosts = new GameObject[0];
            }

            void OnDestroy()
            {
                isDestroying = true;
                DestroyGhosts();
            }
        }

        public class FullBodyPhase : MonoBehaviour
        {
            private PersonBehaviour person;
            private bool isActive = false;
            private GlobalVibration vibration;
            private GameObject eyeEffect = null;

            void Awake()
            {
                person = transform.root.GetComponent<PersonBehaviour>();
            }

            void Update()
            {
                if (!person) return;
                var phys = GetComponent<PhysicalBehaviour>();
                if (phys == null) return;

                if (Input.GetKeyDown(KeyCode.H) && SelectionController.Main.SelectedObjects.Contains(phys))
                {
                    isActive = !isActive;
                    if (isActive) Activate();
                    else Deactivate();
                }
            }

            private void Activate()
            {
                foreach (var limb in person.Limbs)
                {
                    limb.gameObject.layer = 10;
                    var sr = limb.GetComponent<SpriteRenderer>();
                    if (sr) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0.3f);
                }

                vibration = person.gameObject.AddComponent<GlobalVibration>();
                vibration.useGlobalSettings = false;
                vibration.amplitude = 0.05f;
                vibration.baseTransparency = 0.25f;
                vibration.transparencyVariation = 0.1f;
                vibration.speed = 45f;
                vibration.ghostCount = 4;

                if (person.transform.root.name.Contains("Reverse Flash"))
                {
                    foreach (LimbBehaviour limb in person.Limbs)
                    {
                        if (limb.name == "Head")
                        {
                            eyeEffect = new GameObject("EyeLayer");
                            eyeEffect.transform.SetParent(limb.transform);

                            eyeEffect.transform.localPosition = Vector3.zero;
                            eyeEffect.transform.localRotation = Quaternion.identity;

                            SpriteRenderer spriteRenderer = eyeEffect.AddComponent<SpriteRenderer>();
                            spriteRenderer.sprite = Mod.ReverseFlashEyeSprite;
                            spriteRenderer.sortingLayerName = "Foreground";
                            spriteRenderer.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

                            if (limb.transform.lossyScale.x < 0)
                            {
                                spriteRenderer.flipX = true;
                            }

                            Material veryBright = ModAPI.FindMaterial("VeryBright");
                            if (veryBright != null) spriteRenderer.material = veryBright;

                            break;
                        }
                    }
                }
                PhaseManager.SetFullBody(true);
            }

            private void Deactivate()
            {
                foreach (var limb in person.Limbs)
                {
                    limb.gameObject.layer = 9;
                    var sr = limb.GetComponent<SpriteRenderer>();
                    if (sr) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
                }

                if (eyeEffect != null) Destroy(eyeEffect);
                if (vibration != null) Destroy(vibration);

                PhaseManager.SetFullBody(false);
            }

            void OnDestroy()
            {
                if (eyeEffect != null) Destroy(eyeEffect);
            }
        }

        public class LimbVibration : MonoBehaviour
        {
            [Header("Vibration Settings")]
            public float amplitude = 0.05f;
            public float speed = 45f;
            public int ghostCount = 3;
            public float baseTransparency = 0.25f;
            public float transparencyVariation = 0.08f;
            public float ghostSpacing = 2f;

            [Header("Damage Settings")]
            public float damagePerSecond = 100f;
            public float skinDamageMultiplier = 5f;

            public GameObject[] ghosts;
            private LimbBehaviour limb;
            private SpriteRenderer limbRenderer;
            private Coroutine damageCoroutine;

            void Awake()
            {
                limb = GetComponent<LimbBehaviour>();
                limbRenderer = GetComponent<SpriteRenderer>();

                if (!limb || !limbRenderer)
                {
                    Destroy(this);
                    return;
                }

                CreateGhosts();
                StartCoroutine(VibrateBySeconds());
                damageCoroutine = StartCoroutine(ApplyDamage());
            }

            private void CreateGhosts()
            {
                ghosts = new GameObject[ghostCount];

                for (int i = 0; i < ghostCount; i++)
                {
                    var ghost = new GameObject($"LimbGhost_{i}");
                    ghost.transform.SetParent(limb.transform, false);
                    ghost.transform.localScale = Vector3.one;

                    var sr = ghost.AddComponent<SpriteRenderer>();
                    sr.sprite = limbRenderer.sprite;
                    sr.color = new Color(1f, 1f, 1f, baseTransparency);
                    sr.sortingLayerName = limbRenderer.sortingLayerName;
                    sr.sortingOrder = limbRenderer.sortingOrder - (i + 1);

                    ghosts[i] = ghost;
                }
            }

            private IEnumerator VibrateBySeconds()
            {
                float updateInterval = 0.033f;

                while (true)
                {
                    float currentOffset = Time.time * speed;
                    UpdateGhosts(currentOffset);
                    yield return new WaitForSeconds(updateInterval);
                }
            }

            private void UpdateGhosts(float offset)
            {
                for (int i = 0; i < ghostCount; i++)
                {
                    var ghost = ghosts[i];
                    if (!ghost) continue;

                    float sin = Mathf.Sin(offset + i * ghostSpacing) * amplitude;
                    Vector2 rand = UnityEngine.Random.insideUnitCircle * sin;
                    ghost.transform.localPosition = (Vector3)rand;
                    ghost.transform.localRotation = Quaternion.identity;

                    var sr = ghost.GetComponent<SpriteRenderer>();
                    float alpha = baseTransparency + transparencyVariation * Mathf.Sin(offset * 4f + i);
                    alpha = Mathf.Clamp01(alpha);
                    sr.color = new Color(1f, 1f, 1f, alpha);
                }
            }

            private IEnumerator ApplyDamage()
            {
                float updateInterval = 0.033f;

                while (true)
                {
                    ApplyDamageToOverlappingPersons();
                    yield return new WaitForSeconds(updateInterval);
                }
            }

            private void ApplyDamageToOverlappingPersons()
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.1f);
                foreach (var hit in hits)
                {
                    var otherLimb = hit.GetComponent<LimbBehaviour>();
                    if (otherLimb != null && otherLimb.Person != limb.Person && otherLimb.IsConsideredAlive)
                    {
                        float damage = damagePerSecond * Time.deltaTime;

                        otherLimb.Health -= damage;

                        if (otherLimb.SkinMaterialHandler != null)
                        {
                            float skinDamage = damage * skinDamageMultiplier;
                            otherLimb.SkinMaterialHandler.AddDamagePoint(DamageType.Blunt, transform.position, skinDamage);
                        }
                    }
                }
            }

            private void DestroyGhosts()
            {
                if (ghosts == null) return;

                foreach (var g in ghosts)
                    if (g) Destroy(g);

                ghosts = new GameObject[0];
            }

            void OnDestroy()
            {
                DestroyGhosts();
                if (damageCoroutine != null)
                {
                    StopCoroutine(damageCoroutine);
                    damageCoroutine = null;
                }
            }
        }

        public class LimbPhase : MonoBehaviour
        {
            private LimbBehaviour limb;
            private PhysicalBehaviour phys;
            private SpriteRenderer sr;
            private Color originalColor;
            private int originalLayer;
            private bool isActive = false;
            private LimbVibration vibration;
            private Coroutine damageCoroutine;
            public float damagePerSecond = 100f;

            void Awake()
            {
                limb = GetComponent<LimbBehaviour>();
                phys = GetComponent<PhysicalBehaviour>();
                sr = GetComponent<SpriteRenderer>();
                if (!limb || !phys || !sr) { Destroy(this); return; }

                originalColor = sr.color;
                originalLayer = gameObject.layer;
            }

            void Update()
            {
                if (PhaseManager.IsFullBodyActive) return;

                bool selected = SelectionController.Main?.SelectedObjects.Contains(phys) == true;
                if (Input.GetKeyDown(KeyCode.H) && selected && limb.Health > 0)
                {
                    isActive = !isActive;
                    if (isActive) Activate();
                    else Deactivate();
                }
            }

            private void Activate()
            {
                gameObject.layer = 10;
                sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.3f);
                phys.RefreshOutline();

                vibration = gameObject.AddComponent<LimbVibration>();

                damageCoroutine = StartCoroutine(ApplyDamage());

                PhaseManager.SetLimbActive(true);
            }

            private void Deactivate()
            {
                gameObject.layer = originalLayer;
                sr.color = originalColor;
                phys.RefreshOutline();

                if (vibration != null)
                {
                    Destroy(vibration);
                    vibration = null;
                }

                if (damageCoroutine != null)
                {
                    StopCoroutine(damageCoroutine);
                    damageCoroutine = null;
                }

                PhaseManager.SetLimbActive(false);
            }

            private IEnumerator ApplyDamage()
            {
                float updateInterval = 0.033f;

                while (true)
                {
                    ApplyDamageToOverlappingPersons();
                    yield return new WaitForSeconds(updateInterval);
                }
            }

            private void ApplyDamageToOverlappingPersons()
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.1f);
                foreach (var hit in hits)
                {
                    var otherLimb = hit.GetComponent<LimbBehaviour>();
                    if (otherLimb != null && otherLimb.Person != limb.Person && otherLimb.IsConsideredAlive)
                    {
                        otherLimb.Health -= damagePerSecond * Time.deltaTime;
                    }
                }
            }

            void OnDestroy()
            {
                if (vibration != null) Destroy(vibration);
                if (damageCoroutine != null) StopCoroutine(damageCoroutine);
            }
        }

        public class MirageCloneAbility : MonoBehaviour
        {
            [Header("Clone Settings")]
            public int maxClones = 3;
            public string spawnableName = "<color=red>[AFP]<color=red> Absolute Flash";

            private PersonBehaviour person;
            private List<GameObject> clones = new List<GameObject>();
            private bool isSpawning = false;

            void Awake()
            {
                person = transform.root.GetComponent<PersonBehaviour>();
            }

            void Update()
            {
                bool selected = SelectionController.Main?.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()) == true;
                if (Input.GetKeyDown(KeyCode.F) && selected && clones.Count < maxClones && !isSpawning)
                {
                    SpawnClone();
                }

                for (int i = clones.Count - 1; i >= 0; i--)
                {
                    if (clones[i] == null)
                    {
                        clones.RemoveAt(i);
                        continue;
                    }
                    var clonePerson = clones[i].GetComponent<PersonBehaviour>();
                    if (clonePerson != null && !clonePerson.IsAlive())
                    {
                        DestroyClone(clones[i]);
                    }
                }
            }

            private void SpawnClone()
            {
                var spawnable = ModAPI.FindSpawnable(spawnableName);
                if (!spawnable?.Prefab) return;

                Vector3 offset = new Vector3(1f, 0f);
                Vector3 originalScale = person.transform.root.localScale;

                Vector3 spawnPos = person.Limbs[11].transform.position + offset * originalScale.x;

                GameObject stand = Instantiate(spawnable.Prefab, spawnPos, Quaternion.identity);

                if (originalScale.x < 0)
                {
                    stand.transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
                }
                else
                {
                    stand.transform.localScale = originalScale;
                }

                CatalogBehaviour.PerformMod(spawnable, stand);
                clones.Add(stand);

                RemoveCloneAbilities(stand);
                SetupCollisions(stand);

                var vibration = stand.AddComponent<GlobalVibration>();
                vibration.useGlobalSettings = false;
                UpdateAllClonesVibration();

                StartCoroutine(SpawnEffect());
                StartCoroutine(AutoDestroyClone(stand, 20f));
            }

            private void UpdateAllClonesVibration()
            {
                int cloneCount = Mathf.Max(1, clones.Count);
                float t = (float)cloneCount / maxClones;

                float amplitude = Mathf.Lerp(0.02f, 0.07f, t);
                float transparency = Mathf.Lerp(0.25f, 0.08f, t);
                int ghostCount = Mathf.RoundToInt(Mathf.Lerp(2, 5, t));
                float speed = Mathf.Lerp(30f, 65f, t);

                foreach (var clone in clones)
                {
                    if (clone == null) continue;
                    ApplyCloneVibrationSettings(clone, amplitude, speed, ghostCount, transparency);
                }
            }

            private void ApplyCloneVibrationSettings(GameObject clone, float amplitude, float speed, int ghostCount, float limbAlpha)
            {
                var vibration = clone.GetComponent<GlobalVibration>();
                if (vibration == null) return;

                vibration.UpdateSettings(amplitude, speed, ghostCount, 0.22f, 0.12f, 1.8f);

                var clonePerson = clone.GetComponent<PersonBehaviour>();
                if (clonePerson == null) return;

                foreach (var limb in clonePerson.Limbs)
                {
                    if (limb && limb.TryGetComponent(out SpriteRenderer sr))
                    {
                        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, limbAlpha);
                    }
                }
            }

            private void SetupCollisions(GameObject newClone)
            {
                var newClonePerson = newClone.GetComponent<PersonBehaviour>();
                if (newClonePerson == null) return;

                DisableCollisions(person, newClonePerson);

                foreach (var existing in clones)
                {
                    if (existing == null || existing == newClone) continue;
                    var existingPerson = existing.GetComponent<PersonBehaviour>();
                    if (existingPerson != null) DisableCollisions(newClonePerson, existingPerson);
                }
            }

            private void DisableCollisions(PersonBehaviour p1, PersonBehaviour p2)
            {
                var colls1 = p1.transform.root.GetComponentsInChildren<Collider2D>();
                var colls2 = p2.transform.root.GetComponentsInChildren<Collider2D>();

                foreach (var limb in p1.Limbs)
                {
                    var nc = limb.gameObject.AddComponent<NoCollide>();
                    nc.NoCollideSetA = colls1;
                    nc.NoCollideSetB = colls2;
                }
            }

            private IEnumerator SpawnEffect()
            {
                isSpawning = true;
                List<float> oldAlphas = new List<float>();
                foreach (var limb in person.Limbs)
                {
                    if (limb.TryGetComponent(out SpriteRenderer sr))
                    {
                        oldAlphas.Add(sr.color.a);
                        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0.15f);
                    }
                }

                var tempVib = person.gameObject.AddComponent<GlobalVibration>();
                tempVib.useGlobalSettings = false;
                tempVib.UpdateSettings(0.05f, 80f, 2, 0.5f, 0.1f, 2f);

                yield return new WaitForSeconds(0.3f);

                for (int i = 0; i < person.Limbs.Length; i++)
                {
                    if (person.Limbs[i].TryGetComponent(out SpriteRenderer sr) && i < oldAlphas.Count)
                        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, oldAlphas[i]);
                }

                if (tempVib) Destroy(tempVib);
                isSpawning = false;
            }

            private void RemoveCloneAbilities(GameObject clone)
            {
                var types = new Type[] {
            typeof(MirageCloneAbility), typeof(SlowTime), typeof(FullBodyPhase),
            typeof(LimbPhase), typeof(BarragePower), typeof(PowerfulHandSmashCont),
            typeof(PowerfulHandSmash), typeof(PickUpItems), typeof(LightningStrike)
        };
                foreach (var t in types)
                {
                    var cmps = clone.GetComponentsInChildren(t);
                    foreach (var c in cmps) Destroy(c);
                }
            }

            private IEnumerator AutoDestroyClone(GameObject clone, float delay)
            {
                yield return new WaitForSeconds(delay);
                if (clone) DestroyClone(clone);
            }

            private void DestroyClone(GameObject clone)
            {
                if (clone)
                {
                    clones.Remove(clone);
                    Destroy(clone);
                    UpdateAllClonesVibration();
                }
            }

            void OnDestroy()
            {
                foreach (var c in clones) if (c) Destroy(c);
            }
        }

        public class LightningStrike : MonoBehaviour
        {
            [Header("Lightning Settings")]
            public float maxChargeTime = 3f;
            public int maxLines = 20;
            public float maxLength = 1.6f;
            public float randomMaxLength = 0.2f;
            public float chargeSpeed = 2f;
            public Color lightColor = new Color(1f, 0.9f, 0f, 1f);
            public Color fillBarColor = new Color(1f, 0.9f, 0f, 1f);
            [Header("Projectile")]
            public float projectileSpeed = 27f;
            public float explosionRadius = 2f;

            private GameObject fillBarContainer;
            private GameObject fillBar;
            private GameObject fillBar2;
            private bool isCharging = false;
            private float charge = 0f;
            private LimbBehaviour limb;
            private PhysicalBehaviour phys;
            private List<LineRenderer> chargeLines = new List<LineRenderer>();
            private GameObject chargeContainer;
            private Coroutine chargeCoroutine;
            private const int segmentsPerLine = 12;
            private float animationTime = 0f;
            private float lightningUpdateTimer = 0f;
            private float lightningUpdateInterval = 0.07f;

            void Awake()
            {
                limb = GetComponent<LimbBehaviour>();
                phys = GetComponent<PhysicalBehaviour>();
                if (!limb || !phys)
                {
                    Destroy(this);
                    return;
                }
                CreateChargeContainer();
                InitializeFillBar();
            }

            void Update()
            {
                lightningUpdateTimer += Time.deltaTime;
                if (SelectionController.Main == null || !SelectionController.Main.SelectedObjects.Contains(phys))
                    return;
                if (Input.GetKeyDown(KeyCode.R))
                    StartCharging();
                if (Input.GetKeyUp(KeyCode.R) && isCharging)
                    ReleaseLightning();
                UpdateFillBar();
                if (isCharging && lightningUpdateTimer >= lightningUpdateInterval)
                {
                    UpdateChargeVisuals();
                    lightningUpdateTimer = 0f;
                }
            }

            private void InitializeFillBar()
            {
                fillBarContainer = new GameObject("LightningFillBarContainer");
                fillBarContainer.transform.SetParent(transform, false);
                fillBarContainer.transform.localPosition = new Vector3(0.5f, 0f, 0f);
                fillBarContainer.transform.localScale = new Vector3(0.02f, 0.03f, 0.06f);
                fillBarContainer.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                fillBarContainer.AddComponent<ExistInDetailView>();

                fillBar = CreateBarSegment("LightningFillBar", new Vector3(3f, 30f, 0.2f), fillBarColor);
                if (fillBar != null && TryGetComponent<SpriteRenderer>(out var sr))
                    fillBar.GetComponent<Renderer>().sortingOrder = sr.sortingOrder + 1;
                fillBar2 = CreateBarSegment("LightningBarBackground", new Vector3(3f, 30f, 0.55f), new Color(0.2f, 0.2f, 0.2f, 0.8f));
                HideFillBar();
            }

            private GameObject CreateBarSegment(string name, Vector3 scale, Color color)
            {
                var segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
                segment.name = name;
                segment.AddComponent<ExistInDetailView>();
                segment.transform.SetParent(fillBarContainer.transform, false);
                segment.transform.localPosition = Vector3.zero;
                segment.transform.localScale = scale;
                var mat = new Material(Shader.Find("Sprites/Default"));
                mat.color = color;
                segment.GetComponent<Renderer>().material = mat;
                return segment;
            }

            private void UpdateFillBar()
            {
                if (fillBar == null || !isCharging) return;
                float fillRatio = Mathf.Clamp01(charge / maxChargeTime);
                fillBar.transform.localScale = new Vector3(3f, 30f * fillRatio, 0.4f);
                fillBar.transform.localPosition = new Vector3((fillRatio - 1f) * 15f, 0f, 0f);
            }

            private void ShowFillBar()
            {
                if (fillBar?.GetComponent<Renderer>() != null)
                    fillBar.GetComponent<Renderer>().material.color = new Color(fillBarColor.r, fillBarColor.g, fillBarColor.b, 1f);
                if (fillBar2?.GetComponent<Renderer>() != null)
                    fillBar2.GetComponent<Renderer>().material.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            }

            private void HideFillBar()
            {
                if (fillBar?.GetComponent<Renderer>() != null)
                    fillBar.GetComponent<Renderer>().material.color = new Color(fillBarColor.r, fillBarColor.g, fillBarColor.b, 0f);
                if (fillBar2?.GetComponent<Renderer>() != null)
                    fillBar2.GetComponent<Renderer>().material.color = new Color(0.2f, 0.2f, 0.2f, 0f);
            }

            private void CreateChargeContainer()
            {
                chargeContainer = new GameObject("LightningChargeContainer");
                chargeContainer.transform.SetParent(transform, false);
            }

            private void StartCharging()
            {
                if (isCharging) return;
                isCharging = true;
                charge = 0f;
                animationTime = 0f;
                lightningUpdateTimer = 0f;
                ClearChargeLines();
                ShowFillBar();
                chargeCoroutine = StartCoroutine(ChargeLightning());
            }

            private IEnumerator ChargeLightning()
            {
                while (isCharging)
                {
                    charge += Time.deltaTime * chargeSpeed;
                    animationTime += Time.deltaTime * 0.045f;
                    yield return null;
                }
            }

            private void UpdateChargeVisuals()
            {
                float chargeRatio = Mathf.Clamp01(charge / maxChargeTime);
                int targetLineCount = Mathf.FloorToInt(Mathf.Lerp(1, maxLines, chargeRatio));
                float currentMaxLength = Mathf.Lerp(0.3f, maxLength, chargeRatio);
                bool isMaxCharge = chargeRatio >= 1f;
                if (isMaxCharge)
                {
                    targetLineCount = maxLines;
                    currentMaxLength = maxLength;
                }

                while (chargeLines.Count > targetLineCount)
                {
                    if (chargeLines[chargeLines.Count - 1] != null)
                        Destroy(chargeLines[chargeLines.Count - 1].gameObject);
                    chargeLines.RemoveAt(chargeLines.Count - 1);
                }

                while (chargeLines.Count < targetLineCount)
                {
                    GameObject lineObj = new GameObject("ChargeLine");
                    lineObj.transform.SetParent(chargeContainer.transform, false);
                    LineRenderer lr = lineObj.AddComponent<LineRenderer>();
                    SetupLineRendererVeryBright(lr);
                    chargeLines.Add(lr);
                }

                Dictionary<Collider2D, List<Vector3>> usedPoints = new Dictionary<Collider2D, List<Vector3>>();
                for (int i = 0; i < chargeLines.Count; i++)
                {
                    LineRenderer lr = chargeLines[i];
                    if (lr == null) continue;
                    Vector3 start = Vector3.zero;
                    Vector3 end = GetRandomEndPoint(start, currentMaxLength, i, usedPoints);
                    UpdateLightningLine(lr, start, end, i);
                }
            }

            private void SetupLineRendererVeryBright(LineRenderer lr)
            {
                lr.positionCount = segmentsPerLine + 1;
                lr.useWorldSpace = false;
                lr.sortingOrder = 11;
                lr.startWidth = UnityEngine.Random.Range(0.07f, 0.011f);
                lr.endWidth = 0.011f;

                lr.material = ModAPI.FindMaterial("VeryBright") ?? new Material(Shader.Find("Sprites/Default"));

                const float intensity = 0.2f;
                lr.startColor = lightColor * intensity;
                lr.endColor = lightColor * intensity * 0.9f;

                lr.numCapVertices = 5;
                lr.numCornerVertices = 5;
            }

            private Vector3 GetRandomEndPoint(Vector3 origin, float maxDist, int lineIndex, Dictionary<Collider2D, List<Vector3>> usedPoints)
            {
                Vector3 worldOrigin = chargeContainer.transform.TransformPoint(origin);
                if (UnityEngine.Random.value < 0.7f)
                {
                    Collider2D[] hits = Physics2D.OverlapCircleAll(worldOrigin, maxDist);
                    List<Collider2D> valid = new List<Collider2D>();
                    foreach (var hit in hits)
                    {
                        if (hit.gameObject == gameObject) continue;
                        if (hit.attachedRigidbody && hit.attachedRigidbody == phys.rigidbody) continue;
                        if (hit.transform.IsChildOf(transform.root)) continue;
                        valid.Add(hit);
                    }
                    if (valid.Count > 0)
                    {
                        Collider2D target = valid[UnityEngine.Random.Range(0, valid.Count)];
                        Vector2 worldPoint = GetUniquePointOnCollider(target, worldOrigin, maxDist, usedPoints);
                        Vector3 localPoint = chargeContainer.transform.InverseTransformPoint(worldPoint);
                        return Vector3.Lerp(origin, localPoint, UnityEngine.Random.Range(0.6f, 0.95f));
                    }
                }
                Vector2 dir = UnityEngine.Random.insideUnitCircle * randomMaxLength;
                return origin + new Vector3(dir.x, dir.y, 0f);
            }

            private Vector2 GetUniquePointOnCollider(Collider2D collider, Vector3 origin, float maxDist, Dictionary<Collider2D, List<Vector3>> usedPoints)
            {
                if (!usedPoints.ContainsKey(collider))
                {
                    usedPoints[collider] = new List<Vector3>();
                }
                List<Vector3> points = usedPoints[collider];
                Vector2 candidatePoint;
                int attempts = 0;
                const int maxAttempts = 10;
                do
                {
                    Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * maxDist * 0.8f;
                    candidatePoint = origin + (Vector3)randomOffset;
                    candidatePoint = collider.ClosestPoint(candidatePoint);
                    bool tooClose = false;
                    foreach (var usedPoint in points)
                    {
                        if (Vector2.Distance(candidatePoint, usedPoint) < 0.3f)
                        {
                            tooClose = true;
                            break;
                        }
                    }
                    if (!tooClose || attempts >= maxAttempts)
                        break;
                    attempts++;
                } while (attempts < maxAttempts);
                points.Add(candidatePoint);
                return candidatePoint;
            }

            private void UpdateLightningLine(LineRenderer lr, Vector3 start, Vector3 end, int index)
            {
                float time = animationTime + index * 0.3f;
                for (int i = 0; i <= segmentsPerLine; i++)
                {
                    float t = i / (float)segmentsPerLine;
                    Vector3 basePoint = Vector3.Lerp(start, end, t);
                    float freq = 18f;
                    float amp = 0.05f;
                    float phase = time * freq;
                    float waveX = Mathf.Sin(phase + t * 15f) * amp;
                    float waveY = Mathf.Cos(phase * 0.8f + t * 12f) * amp * 0.7f;
                    float noise = Mathf.PerlinNoise(time * 1.2f + index, t * 9f) * 0.06f;
                    Vector3 offset = new Vector3(waveX + noise, waveY, 0f);
                    lr.SetPosition(i, basePoint + offset);
                }

                const float intensity = 0.2f;
                lr.startColor = lightColor * intensity;
                lr.endColor = lightColor * intensity * 0.9f;
            }

            private void ReleaseLightning()
            {
                isCharging = false;
                if (chargeCoroutine != null) StopCoroutine(chargeCoroutine);
                float power = Mathf.Clamp01(charge / maxChargeTime);
                if (power > 0.1f)
                    FireLightningProjectile(power);
                ClearChargeLines();
                HideFillBar();
            }

            private void FireLightningProjectile(float power)
            {
                Vector2 direction = (transform.rotation * -Vector2.up).normalized;
                Vector3 spawnPos = transform.position + (Vector3)(direction * 0.3f);
                GameObject bolt = SpawnRodProjectile();
                if (bolt == null) return;

                bolt.transform.position = spawnPos;
                bolt.transform.rotation = Quaternion.LookRotation(Vector3.forward, direction) * Quaternion.Euler(0f, 0f, 90f);

                Rigidbody2D rb = bolt.GetComponent<Rigidbody2D>() ?? bolt.AddComponent<Rigidbody2D>();
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.gravityScale = 0f;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb.drag = 0.1f;
                rb.velocity = direction * projectileSpeed;

                foreach (var col in bolt.GetComponentsInChildren<Collider2D>())
                    col.isTrigger = false;

                SetupNoCollideWithPerson(bolt);

                LightningProjectile proj = bolt.AddComponent<LightningProjectile>();
                proj.Initialize(lightColor, power, explosionRadius);
                Destroy(bolt, 6f);
            }

            private GameObject SpawnRodProjectile()
            {
                try
                {
                    var spawnable = ModAPI.FindSpawnable("Rod");
                    if (spawnable?.Prefab == null) return null;
                    GameObject rod = Instantiate(spawnable.Prefab);
                    CatalogBehaviour.PerformMod(spawnable, rod);

                    foreach (var sr in rod.GetComponentsInChildren<SpriteRenderer>()) sr.enabled = false;
                    foreach (var mr in rod.GetComponentsInChildren<MeshRenderer>()) mr.enabled = false;

                    DisableOutlineSimple(rod);
                    if (rod.GetComponent<PhysicalBehaviour>() is PhysicalBehaviour pb)
                    {
                        pb.SpawnSpawnParticles = false;
                        pb.DisplayBloodDecals = false;
                    }
                    rod.FixColliders();
                    return rod;
                }
                catch { return null; }
            }

            private void DisableOutlineSimple(GameObject obj)
            {
                try { obj.AddComponent<OutlineDisabler>(); }
                catch { }
            }

            private void SetupNoCollideWithPerson(GameObject projectile)
            {
                try
                {
                    var noCollide = projectile.AddComponent<NoCollide>();
                    noCollide.NoCollideSetA = transform.root.GetComponentsInChildren<Collider2D>();
                    noCollide.NoCollideSetB = projectile.GetComponentsInChildren<Collider2D>();
                }
                catch { }
            }

            private void ClearChargeLines()
            {
                foreach (var lr in chargeLines)
                    if (lr) Destroy(lr.gameObject);
                chargeLines.Clear();
            }

            void OnDestroy()
            {
                ClearChargeLines();
                if (chargeContainer) Destroy(chargeContainer);
                if (fillBarContainer) Destroy(fillBarContainer);
            }
        }

        public class LightningProjectile : MonoBehaviour
        {
            private float power;
            private float explosionRadius;
            private Color color;
            private List<LineRenderer> strikeLines = new List<LineRenderer>();
            private bool hasHit = false;
            private float visualsUpdateTimer = 0f;
            private float visualsUpdateInterval = 0.05f;
            private GameObject linesContainer;

            public void Initialize(Color col, float pow, float radius)
            {
                color = col;
                power = Mathf.Clamp01(pow);
                explosionRadius = radius;
                linesContainer = new GameObject("LightningLinesContainer");
                linesContainer.transform.SetParent(transform, false);
                StartCoroutine(FlyingVisuals());
            }

            private IEnumerator FlyingVisuals()
            {
                while (!hasHit)
                {
                    visualsUpdateTimer += Time.deltaTime;
                    if (visualsUpdateTimer >= visualsUpdateInterval)
                    {
                        UpdateTrailLines();
                        visualsUpdateTimer = 0f;
                    }
                    yield return null;
                }
            }

            private void UpdateTrailLines()
            {
                foreach (var lr in strikeLines)
                    if (lr) Destroy(lr.gameObject);
                strikeLines.Clear();

                int count = Mathf.FloorToInt(Mathf.Lerp(2, 8, power));
                for (int i = 0; i < count; i++)
                {
                    GameObject lineObj = new GameObject("Trail");
                    lineObj.transform.SetParent(linesContainer.transform, false);
                    LineRenderer lr = lineObj.AddComponent<LineRenderer>();
                    SetupTrailVeryBright(lr);
                    strikeLines.Add(lr);
                }
            }

            private void SetupTrailVeryBright(LineRenderer lr)
            {
                lr.positionCount = 6;
                lr.useWorldSpace = false;
                lr.sortingOrder = 25;
                lr.startWidth = UnityEngine.Random.Range(0.07f, 0.011f);
                lr.endWidth = 0.011f;

                lr.material = ModAPI.FindMaterial("VeryBright") ?? new Material(Shader.Find("Sprites/Default"));

                const float intensity = 0.2f;
                lr.startColor = color * intensity;
                lr.endColor = color * intensity * 0.9f;

                lr.numCapVertices = 5;
                lr.numCornerVertices = 5;

                Vector3 forward = Vector3.right;
                Vector3 start = Vector3.zero;
                Vector3 end = start - forward * UnityEngine.Random.Range(0.8f, 2.2f * power);
                for (int j = 0; j < 6; j++)
                {
                    float t = j / 5f;
                    Vector3 basePoint = Vector3.Lerp(start, end, t);
                    float time = Time.time * 1.5f;
                    float freq = 15f;
                    float amp = 0.03f * power;
                    float waveX = Mathf.Sin(time * freq + t * 12f) * amp;
                    float waveY = Mathf.Cos(time * freq * 0.7f + t * 10f) * amp * 0.6f;
                    Vector3 p = basePoint + new Vector3(waveX, waveY, 0f) + UnityEngine.Random.insideUnitSphere * 0.08f;
                    lr.SetPosition(j, p);
                }
            }

            void OnCollisionEnter2D(Collision2D collision)
            {
                if (hasHit || collision.collider.isTrigger || collision.gameObject == gameObject || collision.transform.IsChildOf(transform.root))
                    return;

                hasHit = true;

                collision.gameObject.GetComponent<DestroyableBehaviour>()?.Break();

                Explode();
            }

            private void Explode()
            {
                float radius = explosionRadius * power;
                float force = 15f * power;
                float dismember = 0.2f * power;
                ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters
                {
                    Position = transform.position,
                    CreateParticlesAndSound = true,
                    LargeExplosionParticles = power > 0.6f,
                    DismemberChance = Mathf.Clamp(dismember, 0f, 1f),
                    FragmentForce = force,
                    FragmentationRayCount = (uint)Mathf.FloorToInt(Mathf.Lerp(25, 70, power)),
                    Range = radius
                });

                foreach (var lr in strikeLines)
                    if (lr) Destroy(lr.gameObject);
                strikeLines.Clear();
                if (linesContainer) Destroy(linesContainer);
                Destroy(gameObject);
            }

            void OnDestroy()
            {
                foreach (var lr in strikeLines)
                    if (lr) Destroy(lr.gameObject);
                if (linesContainer) Destroy(linesContainer);
            }
        }

        public class FlashTrail : MonoBehaviour
        {
            [Header("Main Settings")]
            [SerializeField] private float yRadius = 0.25f;
            [SerializeField] private int trailLength = 50;
            [SerializeField] private float minDistance = 0.1f;
            [SerializeField] private float speedMultiplier = 0.5f;
            [SerializeField] private float updateDelay = 0.2f;
            [SerializeField] private float trailLifetime = 3f;

            [Header("Visual Settings")]
            public Color color = Color.yellow;
            public bool Absolute = false;

            private readonly List<LineRenderer> lineRenderers = new List<LineRenderer>();
            private readonly List<List<TrailPoint>> trailPositions = new List<List<TrailPoint>>();
            private readonly List<LimbBehaviour> limbsList = new List<LimbBehaviour>();
            private readonly List<Vector3> lastPositions = new List<Vector3>();
            private readonly List<float> updateTimers = new List<float>();
            private readonly List<Vector3> currentOffsets = new List<Vector3>();

            private bool isActive = false;
            private PersonBehaviour person;

            private const float intensity = 0.2f;

            private struct TrailPoint
            {
                public Vector3 position;
                public float creationTime;

                public TrailPoint(Vector3 pos, float time)
                {
                    position = pos;
                    creationTime = time;
                }
            }

            void Awake()
            {
                person = transform.root.GetComponent<PersonBehaviour>();

                if (person == null)
                {
                    Debug.LogError("FlashTrail: PersonBehaviour not found on root!");
                    Destroy(this);
                    return;
                }

                var lightningStrike = person.GetComponentInChildren<LightningStrike>();
                if (lightningStrike != null)
                {
                    color = lightningStrike.lightColor;
                }

                CreateTrailObjects();
            }

            private void CreateTrailObjects()
            {
                foreach (var limb in person.Limbs)
                {
                    if (limb == null) continue;

                    var lr = limb.gameObject.AddComponent<LineRenderer>();
                    lr.positionCount = 0;
                    lr.startWidth = 0f;
                    lr.endWidth = 0.025f;

                    lr.material = ModAPI.FindMaterial("VeryBright") ?? new Material(Shader.Find("Sprites/Default"));

                    lr.startColor = Color.clear;
                    lr.endColor = color * intensity;

                    lr.numCapVertices = 5;
                    lr.useWorldSpace = true;
                    lr.enabled = false;

                    lineRenderers.Add(lr);
                    limbsList.Add(limb);
                    trailPositions.Add(new List<TrailPoint>());
                    lastPositions.Add(limb.transform.position);
                    updateTimers.Add(0f);
                    currentOffsets.Add(Vector3.zero);
                }
            }

            public void StartEff()
            {
                if (lineRenderers.Count == 0) return;

                isActive = true;

                foreach (var lr in lineRenderers)
                    lr.enabled = true;
            }

            public void EndEff()
            {
                isActive = false;

                foreach (var lr in lineRenderers)
                    lr.enabled = false;

                foreach (var list in trailPositions)
                    list.Clear();

                for (int i = 0; i < updateTimers.Count; i++)
                    updateTimers[i] = 0f;
            }

            void FixedUpdate()
            {
                if (!isActive) return;

                float currentTime = Time.time;

                for (int i = 0; i < limbsList.Count; i++)
                {
                    var limb = limbsList[i];
                    if (limb == null) continue;

                    updateTimers[i] += Time.fixedDeltaTime;
                    Vector3 limbPos = limb.transform.position;

                    if (updateTimers[i] >= updateDelay)
                    {
                        currentOffsets[i] = new Vector3(
                            UnityEngine.Random.Range(-yRadius, yRadius),
                            UnityEngine.Random.Range(-yRadius, yRadius),
                            0f
                        );

                        updateTimers[i] = 0f;
                    }

                    Vector3 currentPos = limbPos + currentOffsets[i];
                    var positions = trailPositions[i];

                    Vector3 velocity = (limbPos - lastPositions[i]) / Time.fixedDeltaTime;
                    float speed = velocity.magnitude;
                    lastPositions[i] = limbPos;

                    float adaptiveMinDistance = minDistance / (1f + speed * speedMultiplier);

                    if (positions.Count == 0 ||
                        Vector3.Distance(currentPos, positions[positions.Count - 1].position) > adaptiveMinDistance)
                    {
                        positions.Add(new TrailPoint(currentPos, currentTime));
                        if (positions.Count > trailLength)
                            positions.RemoveAt(0);
                    }

                    positions.RemoveAll(p => currentTime - p.creationTime > trailLifetime);

                    var lr = lineRenderers[i];
                    lr.positionCount = positions.Count;

                    for (int j = 0; j < positions.Count; j++)
                        lr.SetPosition(j, positions[j].position);
                }
            }
        }

        public class HandStormAbility : MonoBehaviour
        {
            public static GameObject StormPrefab;
            private PhysicalBehaviour phys;
            private GameObject activeStorm;
            private bool isActive = false;

            void Start()
            {
                phys = GetComponent<PhysicalBehaviour>();
            }

            void Update()
            {
                bool isSelected = SelectionController.Main != null && SelectionController.Main.SelectedObjects.Contains(phys);
                if (isSelected && Input.GetKeyDown(KeyCode.J))
                {
                    ToggleStorm();
                }
            }

            private void ToggleStorm()
            {
                isActive = !isActive;
                if (isActive)
                {
                    SpawnStorm();
                    if (gameObject.GetComponent<LimbVibrationOnly>() == null)
                        gameObject.AddComponent<LimbVibrationOnly>();
                }
                else
                {
                    if (activeStorm != null) Destroy(activeStorm);
                    var vibro = gameObject.GetComponent<LimbVibrationOnly>();
                    if (vibro) Destroy(vibro);
                }
            }

            private void SpawnStorm()
            {
                if (StormPrefab == null) return;

                Vector3 spawnPos = transform.position + (-transform.up * 1.8f);
                Quaternion rotation = transform.rotation * Quaternion.Euler(-180, 90, 90f);

                activeStorm = Instantiate(StormPrefab, spawnPos, rotation);
                activeStorm.transform.SetParent(this.transform);
                activeStorm.transform.localScale = new Vector3(0.33f, 0.33f, 0.33f);

                var controller = activeStorm.AddComponent<StormController>();
                controller.sourceLimb = transform;
                controller.minWidth = 1.5f;
                controller.maxWidth = 2.5f;
                controller.length = 6.0f;
                controller.expansionSpeed = 1.0f;
                controller.pushForce = 13f;
            }
        }

        public class StormController : MonoBehaviour
        {
            public Transform sourceLimb;
            public float minWidth = 1.5f;
            public float maxWidth = 2.5f;
            public float length = 6.0f;
            public float expansionSpeed = 1.0f;
            public float pushForce = 13f;

            private float currentWidth;
            private float currentVisualScaleY = 0.33f;

            void Start()
            {
                currentWidth = minWidth;
            }

            void Update()
            {
                if (currentVisualScaleY < 0.60f)
                {
                    currentVisualScaleY += (expansionSpeed * 0.1f) * Time.deltaTime;
                    transform.localScale = new Vector3(0.33f, currentVisualScaleY, 0.33f);
                }

                if (currentWidth < maxWidth)
                {
                    currentWidth += expansionSpeed * Time.deltaTime;
                }
            }

            void FixedUpdate()
            {
                if (sourceLimb == null) return;

                Vector2 boxCenter = (Vector2)sourceLimb.position + ((Vector2)(-sourceLimb.up) * (length / 2f));
                Vector2 boxSize = new Vector2(currentWidth, length);
                float angle = sourceLimb.eulerAngles.z;

                Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, angle);

                foreach (var hit in hits)
                {
                    if (hit.transform.IsChildOf(sourceLimb.root)) continue;

                    if (UnityEngine.Random.value <= 0.1f)
                    {
                        hit.gameObject.GetComponent<DestroyableBehaviour>()?.Break();
                    }

                    Rigidbody2D rb = hit.attachedRigidbody;
                    if (rb != null)
                    {
                        rb.WakeUp();
                        rb.AddForce(-sourceLimb.up * pushForce, ForceMode2D.Force);
                    }
                }
            }
        }

        public class LimbVibrationOnly : MonoBehaviour
        {
            public float amplitude = 0.05f;
            public float speed = 45f;
            public int ghostCount = 3;
            public float baseTransparency = 0.25f;
            public float transparencyVariation = 0.08f;
            public float ghostSpacing = 2f;

            private GameObject[] ghosts;
            private SpriteRenderer limbRenderer;
            private Color originalColor;

            void Awake()
            {
                limbRenderer = GetComponent<SpriteRenderer>();
                if (!limbRenderer) return;
                originalColor = limbRenderer.color;
                limbRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.4f);
                CreateGhosts();
                StartCoroutine(VibrateBySeconds());
            }

            private void CreateGhosts()
            {
                ghosts = new GameObject[ghostCount];
                for (int i = 0; i < ghostCount; i++)
                {
                    var ghost = new GameObject($"LimbGhost_{i}");
                    ghost.transform.SetParent(transform);
                    ghost.transform.localPosition = Vector3.zero;
                    ghost.transform.localRotation = Quaternion.identity;
                    ghost.transform.localScale = Vector3.one;
                    var sr = ghost.AddComponent<SpriteRenderer>();
                    sr.sprite = limbRenderer.sprite;
                    sr.color = new Color(1f, 1f, 1f, baseTransparency);
                    sr.sortingOrder = limbRenderer.sortingOrder - 1;
                    ghosts[i] = ghost;
                }
            }

            IEnumerator VibrateBySeconds()
            {
                while (true)
                {
                    for (int i = 0; i < ghosts.Length; i++)
                    {
                        if (ghosts[i] == null) continue;
                        float timeOffset = Time.time * speed + (i * ghostSpacing);
                        ghosts[i].transform.localPosition = new Vector3(Mathf.Sin(timeOffset) * amplitude, Mathf.Cos(timeOffset * 0.7f) * amplitude, 0);
                        var sr = ghosts[i].GetComponent<SpriteRenderer>();
                        float alpha = baseTransparency + Mathf.Sin(Time.time * 10f + i) * transparencyVariation;
                        sr.color = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
                    }
                    yield return null;
                }
            }

            void OnDestroy()
            {
                if (limbRenderer) limbRenderer.color = originalColor;
                if (ghosts != null) foreach (var g in ghosts) if (g) Destroy(g);
            }
        }

        #endregion

        #region barrage

        public class BarragePower : MonoBehaviour
        {
            private PhysicalBehaviour physical;
            private float punchTimer;
            private float currentAngle = -120f;
            public GameObject Fist;
            public float Force;
            public float Speed = 1f;
            public float Damage = 1f;
            public bool doingitrn = false;
            public bool timestopmove = false;
            public PersonBehaviour person;
            public PersonBehaviour personUser;
            private List<GameObject> activeFists = new List<GameObject>();

            private Dictionary<LimbBehaviour, Color> originalArmColors = new Dictionary<LimbBehaviour, Color>();
            private bool armsHidden = false;

            private void Start()
            {
                person = transform.root.GetComponent<PersonBehaviour>();
                physical = GetComponent<PhysicalBehaviour>();
                timestopmove = GetComponent<SlowIgnore>() != null;
            }

            private void Update()
            {
                var limb = GetComponent<LimbBehaviour>();
                Force = Mathf.Clamp(Damage / 10f * 2f * transform.lossyScale.magnitude, 20f, 100f);

                bool isPhaseActive = PhaseManager.IsFullBodyActive || PhaseManager.IsLimbActive;

                if (isPhaseActive)
                {
                    if (doingitrn)
                    {
                        doingitrn = false;
                        if (armsHidden)
                        {
                            RestoreArms();
                            armsHidden = false;
                        }
                    }
                }

                if (doingitrn)
                {
                    foreach (var l in person.Limbs)
                        l.GetComponent<Rigidbody2D>().velocity = Vector2.zero;

                    if ((punchTimer -= Time.deltaTime) <= 0f)
                    {
                        ShootInArc(currentAngle);
                        currentAngle = (currentAngle + 15f > 90f) ? -90f : currentAngle + 15f;
                        punchTimer = 0.01f;
                    }

                    if (!armsHidden)
                    {
                        HideArmsImmediately();
                        armsHidden = true;
                    }
                }

                if (limb.IsConsideredAlive &&
                    Input.GetKey(KeyCode.H) &&
                    SelectionController.Main?.SelectedObjects.Contains(physical) == true &&
                    !isPhaseActive)
                {
                    if (!doingitrn)
                    {
                        doingitrn = true;
                        currentAngle = -120f;
                        punchTimer = 0f;
                    }
                }
                else
                {
                    if (doingitrn)
                    {
                        doingitrn = false;
                        if (armsHidden)
                        {
                            RestoreArms();
                            armsHidden = false;
                        }
                    }
                }
            }

            private void HideArmsImmediately()
            {
                originalArmColors.Clear();
                foreach (var l in person.Limbs)
                {
                    if (l.name.Contains("Arm"))
                    {
                        var sr = l.GetComponent<SpriteRenderer>();
                        if (sr)
                        {
                            originalArmColors[l] = sr.color;
                            sr.color = Color.clear;
                        }
                    }
                }
            }

            private void RestoreArms()
            {
                foreach (var kvp in originalArmColors)
                {
                    if (kvp.Key != null)
                    {
                        var sr = kvp.Key.GetComponent<SpriteRenderer>();
                        if (sr)
                        {
                            sr.color = kvp.Value;
                        }
                    }
                }
                originalArmColors.Clear();
            }

            private void ShootInArc(float angle)
            {
                var src = UnityEngine.Random.value < 0.5f ? person.Limbs[11] : person.Limbs[13];
                var fist = Instantiate(ModAPI.FindSpawnable("Brick").Prefab, transform.root);
                var scale = src.transform.localScale;
                bool flipped = transform.localScale.x < 0 || transform.root.localScale.x < 0;
                scale.x *= flipped ? -1 : 1;
                fist.transform.localScale = scale;
                var srcR = src.GetComponent<SpriteRenderer>();
                var fistR = fist.GetComponent<SpriteRenderer>();
                fistR.sprite = srcR.sprite;
                fistR.flipX = srcR.flipX ^ flipped;
                fistR.color = Color.white;
                Utils.FixColliders(fist);
                var rb = fist.GetComponent<Rigidbody2D>();
                rb.gravityScale = 0.3f;
                Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * 0.5f;
                Vector2 spawnPosition = (Vector2)transform.position + randomOffset;
                Vector2 targetPoint = (Vector2)(transform.position + (flipped ? -transform.right : transform.right) * 1.6f);
                Vector2 baseDirection = (targetPoint - spawnPosition).normalized;
                Vector2 startDirection = Quaternion.Euler(0, 0, UnityEngine.Random.Range(-20f, 20f)) * baseDirection;
                rb.velocity = startDirection * Force * scale.magnitude * 0.6f;
                fist.transform.position = spawnPosition;
                fist.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(startDirection.y, startDirection.x) * Mathf.Rad2Deg + 90f);
                rb.mass = 0.01f / (rb.mass * Force);
                fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;

                if (timestopmove)
                {
                    var slowIgnore = fist.AddComponent<SlowIgnore>();
                    slowIgnore.slowResistance = 1f;
                }

                foreach (var limb in person.Limbs)
                {
                    var noCollide = fist.AddComponent<NoCollide>();
                    noCollide.NoCollideSetA = limb.GetComponentsInChildren<Collider2D>();
                    noCollide.NoCollideSetB = fist.GetComponentsInChildren<Collider2D>();
                }

                if (personUser != null)
                {
                    foreach (var limb in personUser.Limbs)
                    {
                        var noCollide = fist.AddComponent<NoCollide>();
                        noCollide.NoCollideSetA = limb.GetComponentsInChildren<Collider2D>();
                        noCollide.NoCollideSetB = fist.GetComponentsInChildren<Collider2D>();
                    }
                }

                foreach (var otherFist in activeFists)
                {
                    if (otherFist == null) continue;
                    var noCollide = fist.AddComponent<NoCollide>();
                    noCollide.NoCollideSetA = otherFist.GetComponentsInChildren<Collider2D>();
                    noCollide.NoCollideSetB = fist.GetComponentsInChildren<Collider2D>();
                }

                activeFists.Add(fist);

                var punch = fist.AddComponent<PunchForBarrage>();
                punch.Damage = Damage * 20f;
                punch.user = gameObject;
                punch.TargetPoint = targetPoint;
                punch.trailColor = (src == person.Limbs[11])
                    ? new Color(1f, 0f, 0f, 1f)
                    : new Color(1f, 1f, 0f, 1f);

                Destroy(fist, 0.1f);
            }
        }

        public class PunchForBarrage : MonoBehaviour
        {
            public float Damage;
            public GameObject user;
            public Vector2 TargetPoint;
            public Texture2D Texture = Mod.BarrageTexture;
            public Color trailColor = Color.white;

            private Rigidbody2D rb;
            private SpriteRenderer spriteRenderer;
            private float lifeTime = 0.1f;
            private float currentTime = 0f;
            private TrailRenderer trail;

            private void Start()
            {
                rb = GetComponent<Rigidbody2D>();
                rb.gravityScale = 0f;
                spriteRenderer = GetComponent<SpriteRenderer>();

                trail = gameObject.AddComponent<TrailRenderer>();
                trail.startWidth = 0.1f;
                trail.endWidth = 0f;
                trail.time = 0.2f;

                Material material = new Material(Shader.Find("Sprites/Default"));
                material.mainTexture = Texture;
                material.color = trailColor;
                trail.material = material;

                trail.startColor = trailColor;
                trail.endColor = new Color(trailColor.r, trailColor.g, trailColor.b, 0f);

                spriteRenderer.color = Color.white;
            }

            private void FixedUpdate()
            {
                if (rb == null || TargetPoint == Vector2.zero) return;

                currentTime += Time.fixedDeltaTime;

                float normalizedTime = currentTime / lifeTime;
                float alpha;

                if (normalizedTime < 0.5f)
                {
                    alpha = Mathf.Lerp(1f, 0f, normalizedTime / 0.5f);
                }
                else
                {
                    alpha = Mathf.Lerp(0f, 1f, (normalizedTime - 0.5f) / 0.5f);
                }

                trail.startColor = new Color(trailColor.r, trailColor.g, trailColor.b, alpha);

                Vector2 toTarget = (TargetPoint - (Vector2)transform.position).normalized;
                rb.velocity = Vector2.Lerp(rb.velocity, toTarget * rb.velocity.magnitude, 0.04f);

                if (rb.velocity.magnitude > 0.1f)
                {
                    float angle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg;
                    bool flipped = user && (user.transform.localScale.x < 0 || user.transform.root.localScale.x < 0);
                    transform.rotation = Quaternion.Euler(0f, 0f, angle + (flipped ? 270f : 90f));
                }
            }

            private void OnCollisionEnter2D(Collision2D collision)
            {
                GameObject other = collision.gameObject;
                if (other.layer != 9) return;

                if (other.TryGetComponent(out Rigidbody2D otherRb)) otherRb.velocity *= 0.25f;

                if (other.TryGetComponent(out LimbBehaviour limb))
                {
                    limb.Health -= Damage;
                    if (limb.InitialHealth <= Damage && !limb.IsConsideredAlive) limb.BreakBone();

                    if (limb.transform.root.TryGetComponent(out PersonBehaviour p))
                        foreach (var l in p.Limbs)
                            if (l.TryGetComponent(out Rigidbody2D lrb)) lrb.velocity *= 0.25f;
                }

                GameObject effect = Instantiate(Mod.HitEffect, collision.GetContact(0).point, Quaternion.identity);
                effect.transform.localScale = Vector3.one;

                var main = effect.GetComponent<ParticleSystem>().main;
                main.simulationSpeed *= 4;

                if (other.TryGetComponent(out DestroyableBehaviour d)) d.Break();
                if (CameraShakeBehaviour.main) CameraShakeBehaviour.main.Shake(rb.velocity.magnitude * 0.4f, transform.position);

                Destroy(gameObject);
            }
        }

        #endregion

        #region etc
        public class PowerfulHandSmashCont : MonoBehaviour
        {
            private PowerfulHandSmash[] handSmashes = new PowerfulHandSmash[2];
            public float maxDamage = 10f;
            public float defaultDamage = 1f;

            void Start()
            {
                var arms = new Transform[] {
                transform.root.Find("FrontArm/LowerArmFront"),
                transform.root.Find("BackArm/LowerArm")
            };

                defaultDamage = maxDamage;

                for (int i = 0; i < 2; i++)
                {
                    if (arms[i] != null)
                    {
                        handSmashes[i] = arms[i].GetComponent<PowerfulHandSmash>() ??
                                       arms[i].gameObject.AddComponent<PowerfulHandSmash>();
                        arms[i].gameObject.AddComponent<PickUpItems>();
                        handSmashes[i].damageMultiplier = defaultDamage;
                    }
                }

                AddContextMenuButtons();
            }

            private void AddContextMenuButtons()
            {
                var head = transform.root.Find("Head");
                if (head != null && head.TryGetComponent(out PhysicalBehaviour pb))
                {
                    pb.ContextMenuOptions.Buttons.Add(new ContextMenuButton("TogglePower", "Toggle Super Punch", "",
                        () => { foreach (var h in handSmashes) h?.TogglePower(); }));
                    pb.ContextMenuOptions.Buttons.Add(new ContextMenuButton("ToggleCrush", "Toggle Crush", "",
                        () => { foreach (var h in handSmashes) h?.ToggleCrush(); }));
                    pb.ContextMenuOptions.Buttons.Add(new ContextMenuButton("ToggleSlice", "Toggle Slice", "",
                        () => { foreach (var h in handSmashes) h?.ToggleSlice(); }));
                    pb.ContextMenuOptions.Buttons.Add(new ContextMenuButton("SetDamage", "Set Damage", "", SetDamage));
                }
            }

            private void SetDamage()
            {
                Utils.OpenTextInputDialog<PhysicalBehaviour>(
                    handSmashes[0]?.damageMultiplier.ToString() ?? "1",
                    GetComponent<PhysicalBehaviour>(),
                    (_, input) =>
                    {
                        if (float.TryParse(input, out float value))
                        {
                            value = Mathf.Clamp(value, 0f, maxDamage);
                            foreach (var h in handSmashes)
                                if (h != null) h.damageMultiplier = value;
                            ModAPI.Notify($"Damage set to: {value}");
                        }
                    },
                    "Set Damage", "Damage"
                );
            }
        }

        public class PowerfulHandSmash : MonoBehaviour
        {
            internal bool isPowerEnabled = true;
            internal bool Crush = true;
            internal bool Slice = false;
            public float minVelocity = 3.5f;
            public float damageMultiplier = 1f;
            public float maxForce = 1000000f;

            [Header("Hit Effect")]
            public GameObject hitEffectPrefab = Mod.HitEffect;
            public ParticleSystem.MainModule particleSettings;

            private Rigidbody2D rb;
            private GripBehaviour grip;
            private PowerfulHandSmash lastAppliedSmash;

            void Start()
            {
                rb = GetComponent<Rigidbody2D>();
                grip = GetComponent<GripBehaviour>();
            }

            void Update()
            {
                if (grip.isHolding)
                {
                    GameObject heldObject = grip.CurrentlyHolding.gameObject;
                    PowerfulHandSmash gripPower = heldObject.GetOrAddComponent<PowerfulHandSmash>();
                    gripPower.damageMultiplier = damageMultiplier;
                    gripPower.isPowerEnabled = isPowerEnabled;
                    gripPower.Crush = Crush;
                    gripPower.Slice = Slice;
                    gripPower.maxForce = maxForce;
                    gripPower.hitEffectPrefab = hitEffectPrefab;
                    lastAppliedSmash = gripPower;
                }
                else
                {
                    if (lastAppliedSmash != null)
                    {
                        Destroy(lastAppliedSmash);
                        lastAppliedSmash = null;
                    }
                }
            }

            public void TogglePower()
            {
                isPowerEnabled = !isPowerEnabled;
                ModAPI.Notify("Super Punch " + (isPowerEnabled ? "Enabled" : "Disabled"));
            }

            public void ToggleCrush()
            {
                Crush = !Crush;
                ModAPI.Notify("Crush " + (Crush ? "Enabled" : "Disabled"));
            }

            public void ToggleSlice()
            {
                Slice = !Slice;
                ModAPI.Notify("Slice " + (Slice ? "Enabled" : "Disabled"));
            }

            void OnCollisionEnter2D(Collision2D collision)
            {
                if (!isPowerEnabled || rb.velocity.magnitude < minVelocity) return;
                if (!SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>())) return;
                if (TryGetComponent(out PickUpItems pickUp) && pickUp.isHolding) return;
                ApplySmashEffect(collision, rb.velocity.magnitude);
            }

            private void ApplySmashEffect(Collision2D collision, float impactForce)
            {
                float finalForce = 0f;

                if (collision.gameObject.TryGetComponent(out Rigidbody2D otherRb))
                {
                    float totalForce = impactForce * 100f;

                    float normalizedForce = Mathf.Clamp01(totalForce / maxForce);

                    float massIgnoreFactor = Mathf.Pow(normalizedForce, 0.3f);

                    float baseForceDivider = 300f;
                    float forceWithMass = totalForce / baseForceDivider;

                    float forceWithoutMass = totalForce / 10f;

                    finalForce = Mathf.Lerp(forceWithMass, forceWithoutMass, massIgnoreFactor);

                    otherRb.AddForce(rb.velocity.normalized * finalForce, ForceMode2D.Impulse);
                }

                CameraShakeBehaviour.main.Shake(impactForce * 5f, collision.GetContact(0).point);

                collision.transform.SendMessage("Break", SendMessageOptions.DontRequireReceiver);

                CreateHitEffect(collision.GetContact(0).point, impactForce);

                if (collision.gameObject.TryGetComponent(out LimbBehaviour limb))
                {
                    float damage = impactForce * damageMultiplier;
                    if (limb.InitialHealth <= damage && Slice)
                    {
                        limb.Slice();
                        return;
                    }
                    if (limb.InitialHealth <= damage && Crush)
                    {
                        limb.Crush();
                    }
                    else
                    {
                        limb.Health -= damage;
                        limb.SkinMaterialHandler.AddDamagePoint(DamageType.Blunt, collision.GetContact(0).point, finalForce);
                    }
                }

                collision.gameObject.GetComponent<DestroyableBehaviour>()?.Break();
            }

            private void CreateHitEffect(Vector2 position, float impactForce)
            {
                if (hitEffectPrefab != null)
                {
                    float scale = Mathf.Clamp(impactForce / 5f, 0.5f, 3f);
                    GameObject effect = Instantiate(hitEffectPrefab, position, Quaternion.identity);
                    effect.transform.localScale = Vector3.one * scale;

                    var main = effect.GetComponent<ParticleSystem>().main;
                    main.simulationSpeed *= 4;
                }
            }
        }

        public class PickUpItems : MonoBehaviour
        {
            public GameObject heldObject;
            private FixedJoint2D joint;
            public bool isHolding = false;
            private float holdTime = 0f;
            private bool isChargingThrow = false;

            void Update()
            {
                if (Input.GetKeyDown(KeyCode.H) && SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()))
                {
                    if (!isHolding && heldObject != null) AttachObject();
                    else if (isHolding) StartChargingThrow();
                }

                if (Input.GetKey(KeyCode.H) && isHolding && isChargingThrow)
                    holdTime += Time.deltaTime;

                if (Input.GetKeyUp(KeyCode.H) && isHolding && isChargingThrow)
                    ReleaseObject();
            }

            void OnCollisionEnter2D(Collision2D collision)
            {
                if (!isHolding) heldObject = collision.gameObject;
            }

            void OnCollisionExit2D(Collision2D collision)
            {
                if (!isHolding && collision.gameObject == heldObject) heldObject = null;
            }

            private void AttachObject()
            {
                if (joint != null) Destroy(joint);

                joint = gameObject.AddComponent<FixedJoint2D>();
                if (heldObject.TryGetComponent(out Rigidbody2D heldRb))
                {
                    joint.connectedBody = heldRb;
                    joint.autoConfigureConnectedAnchor = false;
                    joint.enableCollision = true;
                    joint.breakForce = Mathf.Infinity;
                }
                isHolding = true;
            }

            private void StartChargingThrow()
            {
                isChargingThrow = true;
                holdTime = 0f;
            }

            private void ReleaseObject()
            {
                isHolding = false;
                isChargingThrow = false;

                if (joint != null)
                {
                    Destroy(joint);
                    joint = null;
                }

                if (heldObject != null && heldObject.TryGetComponent(out Rigidbody2D heldRb) == true)
                {
                    var handSmash = GetComponent<PowerfulHandSmash>();
                    float throwForce = (handSmash.damageMultiplier / 100 * holdTime);
                    Vector2 throwDirection = transform.TransformDirection(Vector2.down).normalized;
                    heldRb.AddForce(throwDirection * throwForce, ForceMode2D.Impulse);
                }

                heldObject = null;
                holdTime = 0f;
            }
        }

        public class SlowTime : AbilityBase
        {
            [Header("Main Settings")]
            public float targetSlowFactor = 0.1f;
            public float speedBoostFactor = 10f;
            public float effectRadius = 99999999f;
            public float slowSmoothness = 0.05f;
            public UnityEngine.Gradient timeDistortionColor;
            public GameObject timeDistortionEffect;

            [Header("State")]
            public bool Can;

            [Header("Velocity Tracking")]
            public float velocityThreshold = 0.5f;

            private bool isTimeSlowed = false;
            private List<GameObject> activeEffects = new List<GameObject>();

            private static float globalSlowFactor = 1f;
            private static SlowTime activeSlowTime = null;

            private HashSet<Rigidbody2D> affectedRigidbodies = new HashSet<Rigidbody2D>();
            private Dictionary<PhysicalBehaviour, float> originalGravityScales = new Dictionary<PhysicalBehaviour, float>();
            private Dictionary<LimbBehaviour, LimbStats> originalLimbStats = new Dictionary<LimbBehaviour, LimbStats>();
            private Dictionary<ParticleSystem, float> originalParticleSpeeds = new Dictionary<ParticleSystem, float>();

            private Dictionary<Rigidbody2D, Vector2> storedVelocities = new Dictionary<Rigidbody2D, Vector2>();
            private Dictionary<Rigidbody2D, float> storedAngularVelocities = new Dictionary<Rigidbody2D, float>();
            private Dictionary<Rigidbody2D, Vector2> peakVelocities = new Dictionary<Rigidbody2D, Vector2>();
            private Dictionary<Rigidbody2D, float> peakAngularVelocities = new Dictionary<Rigidbody2D, float>();
            private HashSet<Rigidbody2D> switchedToPeakTracking = new HashSet<Rigidbody2D>();

            [Header("Timer Settings")]
            public float timeStopDuration = 5f;
            private Coroutine timeStopTimer;

            private FlashTrail[] flashTrails;
            private PersonBehaviour person;

            private struct LimbStats
            {
                public float Health;
                public float InitialHealth;
                public float BreakingThreshold;
                public float BaseStrength;
                public float Vitality;
            }

            public override void OnCanChanged(bool value)
            {
                Can = value;
                if (!value)
                {
                    ForceDeactivate();
                }
            }

            void Awake()
            {
                person = transform.root.GetComponent<PersonBehaviour>();
            }

            private void FindFlashTrails()
            {
                if (person != null && (flashTrails == null || flashTrails.Length == 0))
                {
                    flashTrails = person.Limbs
                        .Select(l => l?.GetComponent<FlashTrail>())
                        .Where(t => t != null)
                        .ToArray();
                }
            }

            public void Use()
            {
                FindFlashTrails();

                if (!isTimeSlowed)
                {
                    if (activeSlowTime != null && activeSlowTime != this)
                    {
                        if (targetSlowFactor < globalSlowFactor)
                        {
                            activeSlowTime.ForceDeactivate();

                            ApplyTimeSlow();
                            isTimeSlowed = true;
                            globalSlowFactor = targetSlowFactor;
                            activeSlowTime = this;
                        }
                        else
                        {
                            isTimeSlowed = true;
                        }

                        foreach (var trail in flashTrails)
                            if (trail != null) trail.StartEff();
                    }
                    else
                    {
                        ApplyTimeSlow();
                        isTimeSlowed = true;
                        globalSlowFactor = targetSlowFactor;
                        activeSlowTime = this;

                        foreach (var trail in flashTrails)
                            if (trail != null) trail.StartEff();
                    }
                }
                else
                {
                    if (activeSlowTime == this)
                    {
                        ApplySpeedBoost();
                        globalSlowFactor = 1f;
                        activeSlowTime = null;
                    }

                    isTimeSlowed = false;

                    foreach (var trail in flashTrails)
                        if (trail != null) trail.EndEff();
                }
            }

            private void ForceDeactivate()
            {
                FindFlashTrails();

                ApplySpeedBoost();
                isTimeSlowed = false;

                foreach (var trail in flashTrails)
                    if (trail != null) trail.EndEff();
            }

            void Update()
            {
                if (isTimeSlowed)
                {
                    UpdateTimeSlow();

                    if (targetSlowFactor == 0f)
                    {
                        foreach (var rb in affectedRigidbodies)
                        {
                            if (rb != null)
                            {
                                float currentSpeed = rb.velocity.magnitude;
                                float currentAngularSpeed = Mathf.Abs(rb.angularVelocity);

                                if (currentSpeed >= velocityThreshold || currentAngularSpeed >= velocityThreshold)
                                {
                                    if (!switchedToPeakTracking.Contains(rb))
                                    {
                                        switchedToPeakTracking.Add(rb);
                                        peakVelocities[rb] = rb.velocity;
                                        peakAngularVelocities[rb] = rb.angularVelocity;
                                        storedVelocities.Remove(rb);
                                        storedAngularVelocities.Remove(rb);
                                    }
                                    else
                                    {
                                        if (peakVelocities.TryGetValue(rb, out var storedVelocity))
                                        {
                                            if (currentSpeed > storedVelocity.magnitude)
                                            {
                                                peakVelocities[rb] = rb.velocity;
                                            }
                                        }

                                        if (peakAngularVelocities.TryGetValue(rb, out var storedAngularVelocity))
                                        {
                                            if (currentAngularSpeed > Mathf.Abs(storedAngularVelocity))
                                            {
                                                peakAngularVelocities[rb] = rb.angularVelocity;
                                            }
                                        }
                                    }
                                }

                                rb.velocity *= 0.93f;
                                rb.angularVelocity *= 0.93f;
                            }
                        }
                    }
                }
            }

            private void ApplyTimeSlow()
            {
                affectedRigidbodies.Clear();
                originalGravityScales.Clear();
                originalLimbStats.Clear();
                storedVelocities.Clear();
                storedAngularVelocities.Clear();
                peakVelocities.Clear();
                peakAngularVelocities.Clear();
                switchedToPeakTracking.Clear();

                foreach (var col in Physics2D.OverlapCircleAll(transform.position, effectRadius))
                {
                    Rigidbody2D rb = col.attachedRigidbody;
                    SlowIgnore slowIgnore = col.GetComponent<SlowIgnore>();
                    if (slowIgnore == null && rb != null)
                    {
                        slowIgnore = rb.GetComponent<SlowIgnore>();
                    }

                    if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
                    {
                        float effectiveSlowFactor = targetSlowFactor;
                        if (slowIgnore != null)
                        {
                            if (targetSlowFactor == 0f)
                            {
                                effectiveSlowFactor = slowIgnore.slowResistance == 0f ? 0f : slowIgnore.slowResistance;
                            }
                            else
                            {
                                effectiveSlowFactor = Mathf.Max(targetSlowFactor, slowIgnore.slowResistance);
                            }
                            slowIgnore.currentSlowFactor = effectiveSlowFactor;
                        }

                        affectedRigidbodies.Add(rb);
                        storedVelocities[rb] = rb.velocity;
                        storedAngularVelocities[rb] = rb.angularVelocity;
                        rb.velocity *= effectiveSlowFactor;
                        rb.angularVelocity *= effectiveSlowFactor;
                    }

                    PhysicalBehaviour pb = col.GetComponent<PhysicalBehaviour>();
                    SlowIgnore slowIgnoreForPB = col.GetComponent<SlowIgnore>();
                    if (slowIgnoreForPB == null && pb != null && pb.rigidbody != null)
                    {
                        slowIgnoreForPB = pb.rigidbody.GetComponent<SlowIgnore>();
                    }

                    if (pb != null)
                    {
                        float effectiveSlowFactor = targetSlowFactor;
                        if (slowIgnoreForPB != null)
                        {
                            if (targetSlowFactor == 0f)
                            {
                                effectiveSlowFactor = slowIgnore.slowResistance == 0f ? 0f : slowIgnore.slowResistance;
                            }
                            else
                            {
                                effectiveSlowFactor = Mathf.Max(targetSlowFactor, slowIgnore.slowResistance);
                            }
                        }

                        if (!originalGravityScales.ContainsKey(pb))
                        {
                            originalGravityScales[pb] = pb.rigidbody.gravityScale;
                            pb.rigidbody.gravityScale *= effectiveSlowFactor;
                        }
                    }

                    LimbBehaviour limb = col.GetComponent<LimbBehaviour>();
                    SlowIgnore slowIgnoreForLimb = col.GetComponent<SlowIgnore>();
                    if (slowIgnoreForLimb == null && limb != null && limb.PhysicalBehaviour != null && limb.PhysicalBehaviour.rigidbody != null)
                    {
                        slowIgnoreForLimb = limb.PhysicalBehaviour.rigidbody.GetComponent<SlowIgnore>();
                    }

                    if (limb != null && !originalLimbStats.ContainsKey(limb))
                    {
                        float effectiveSlowFactor = targetSlowFactor;
                        if (slowIgnoreForLimb != null)
                        {
                            if (targetSlowFactor == 0f)
                            {
                                effectiveSlowFactor = slowIgnore.slowResistance == 0f ? 0f : slowIgnore.slowResistance;
                            }
                            else
                            {
                                effectiveSlowFactor = Mathf.Max(targetSlowFactor, slowIgnore.slowResistance);
                            }
                        }

                        if (effectiveSlowFactor > 0f)
                        {
                            originalLimbStats[limb] = new LimbStats
                            {
                                Health = limb.Health,
                                InitialHealth = limb.InitialHealth,
                                BreakingThreshold = limb.BreakingThreshold,
                                BaseStrength = limb.BaseStrength,
                                Vitality = limb.Vitality
                            };

                            limb.Health *= effectiveSlowFactor;
                            limb.InitialHealth *= effectiveSlowFactor;
                            limb.BreakingThreshold *= effectiveSlowFactor;
                            limb.BaseStrength *= effectiveSlowFactor;
                        }
                        else
                        {
                            originalLimbStats[limb] = new LimbStats
                            {
                                BaseStrength = limb.BaseStrength,
                                Vitality = limb.Vitality
                            };

                            limb.BaseStrength = 0f;
                            limb.Vitality = 0f;
                        }
                    }
                }

                foreach (var ps in FindObjectsOfType<ParticleSystem>())
                {
                    if (!originalParticleSpeeds.ContainsKey(ps))
                    {
                        originalParticleSpeeds[ps] = ps.main.simulationSpeed;
                    }

                    var main = ps.main;
                    main.simulationSpeed = originalParticleSpeeds[ps] * targetSlowFactor;
                }
            }

            private void ApplySpeedBoost()
            {
                FindFlashTrails();

                if (targetSlowFactor == 0f)
                {
                    foreach (var rb in affectedRigidbodies)
                    {
                        if (rb != null)
                        {
                            if (peakVelocities.TryGetValue(rb, out var peakVel))
                            {
                                rb.velocity = peakVel;
                            }
                            else if (storedVelocities.TryGetValue(rb, out var storedVel))
                            {
                                rb.velocity = storedVel;
                            }

                            if (peakAngularVelocities.TryGetValue(rb, out var peakAngVel))
                            {
                                rb.angularVelocity = peakAngVel;
                            }
                            else if (storedAngularVelocities.TryGetValue(rb, out var storedAngVel))
                            {
                                rb.angularVelocity = storedAngVel;
                            }

                            SlowIgnore slowIgnore = rb.GetComponent<SlowIgnore>();
                            if (slowIgnore != null)
                            {
                                slowIgnore.currentSlowFactor = 1f;
                            }
                        }
                    }
                }
                else
                {
                    foreach (var rb in affectedRigidbodies)
                    {
                        if (rb != null)
                        {
                            SlowIgnore slowIgnore = rb.GetComponent<SlowIgnore>();

                            float effectiveFactor = targetSlowFactor;
                            if (slowIgnore != null)
                            {
                                effectiveFactor = Mathf.Max(targetSlowFactor, slowIgnore.slowResistance);
                            }

                            float recoveryMultiplier = 1f / effectiveFactor;

                            rb.velocity *= recoveryMultiplier;
                            rb.angularVelocity *= recoveryMultiplier;

                            if (slowIgnore != null)
                            {
                                slowIgnore.currentSlowFactor = 1f;
                            }
                        }
                    }
                }

                affectedRigidbodies.Clear();
                storedVelocities.Clear();
                storedAngularVelocities.Clear();
                peakVelocities.Clear();
                peakAngularVelocities.Clear();
                switchedToPeakTracking.Clear();

                foreach (var kvp in originalGravityScales)
                {
                    if (kvp.Key != null)
                    {
                        kvp.Key.rigidbody.gravityScale = kvp.Value;
                    }
                }
                originalGravityScales.Clear();

                if (targetSlowFactor > 0)
                {
                    foreach (var kvp in originalLimbStats)
                    {
                        if (kvp.Key != null)
                        {
                            kvp.Key.Health *= speedBoostFactor;
                            kvp.Key.InitialHealth = kvp.Value.InitialHealth;
                            kvp.Key.BreakingThreshold = kvp.Value.BreakingThreshold;
                            kvp.Key.BaseStrength = kvp.Value.BaseStrength;
                            kvp.Key.Vitality = kvp.Value.Vitality;
                        }
                    }
                }
                else
                {
                    foreach (var kvp in originalLimbStats)
                    {
                        if (kvp.Key != null)
                        {
                            kvp.Key.BaseStrength = kvp.Value.BaseStrength;
                            kvp.Key.Vitality = kvp.Value.Vitality;
                        }
                    }
                }
                originalLimbStats.Clear();

                foreach (var kvp in originalParticleSpeeds)
                {
                    if (kvp.Key != null)
                    {
                        var main = kvp.Key.main;
                        main.simulationSpeed = kvp.Value;
                    }
                }
                originalParticleSpeeds.Clear();

                foreach (var trail in flashTrails)
                    if (trail != null) trail.EndEff();
            }

            private void UpdateTimeSlow()
            {
                foreach (var col in Physics2D.OverlapCircleAll(transform.position, effectRadius))
                {
                    Rigidbody2D rb = col.attachedRigidbody;
                    SlowIgnore slowIgnore = col.GetComponent<SlowIgnore>();
                    if (slowIgnore == null && rb != null)
                    {
                        slowIgnore = rb.GetComponent<SlowIgnore>();
                    }

                    if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic && !affectedRigidbodies.Contains(rb))
                    {
                        float effectiveSlowFactor = targetSlowFactor;
                        if (slowIgnore != null)
                        {
                            if (targetSlowFactor == 0f)
                            {
                                effectiveSlowFactor = slowIgnore.slowResistance == 0f ? 0f : slowIgnore.slowResistance;
                            }
                            else
                            {
                                effectiveSlowFactor = Mathf.Max(targetSlowFactor, slowIgnore.slowResistance);
                            }
                            slowIgnore.currentSlowFactor = effectiveSlowFactor;
                        }

                        affectedRigidbodies.Add(rb);
                        storedVelocities[rb] = rb.velocity;
                        storedAngularVelocities[rb] = rb.angularVelocity;
                        rb.velocity *= effectiveSlowFactor;
                        rb.angularVelocity *= effectiveSlowFactor;
                    }

                    PhysicalBehaviour pb = col.GetComponent<PhysicalBehaviour>();
                    SlowIgnore slowIgnoreForPB = col.GetComponent<SlowIgnore>();
                    if (slowIgnoreForPB == null && pb != null && pb.rigidbody != null)
                    {
                        slowIgnoreForPB = pb.rigidbody.GetComponent<SlowIgnore>();
                    }

                    if (pb != null && !originalGravityScales.ContainsKey(pb))
                    {
                        float effectiveSlowFactor = targetSlowFactor;
                        if (slowIgnoreForPB != null)
                        {
                            if (targetSlowFactor == 0f)
                            {
                                effectiveSlowFactor = slowIgnore.slowResistance == 0f ? 0f : slowIgnore.slowResistance;
                            }
                            else
                            {
                                effectiveSlowFactor = Mathf.Max(targetSlowFactor, slowIgnore.slowResistance);
                            }
                        }

                        originalGravityScales[pb] = pb.rigidbody.gravityScale;
                        pb.rigidbody.gravityScale *= effectiveSlowFactor;
                    }

                    LimbBehaviour limb = col.GetComponent<LimbBehaviour>();
                    SlowIgnore slowIgnoreForLimb = col.GetComponent<SlowIgnore>();
                    if (slowIgnoreForLimb == null && limb != null && limb.PhysicalBehaviour != null && limb.PhysicalBehaviour.rigidbody != null)
                    {
                        slowIgnoreForLimb = limb.PhysicalBehaviour.rigidbody.GetComponent<SlowIgnore>();
                    }

                    if (limb != null && !originalLimbStats.ContainsKey(limb))
                    {
                        float effectiveSlowFactor = targetSlowFactor;
                        if (slowIgnoreForLimb != null)
                        {
                            if (targetSlowFactor == 0f)
                            {
                                effectiveSlowFactor = slowIgnore.slowResistance == 0f ? 0f : slowIgnore.slowResistance;
                            }
                            else
                            {
                                effectiveSlowFactor = Mathf.Max(targetSlowFactor, slowIgnore.slowResistance);
                            }
                        }

                        if (effectiveSlowFactor > 0f)
                        {
                            originalLimbStats[limb] = new LimbStats
                            {
                                Health = limb.Health,
                                InitialHealth = limb.InitialHealth,
                                BreakingThreshold = limb.BreakingThreshold,
                                BaseStrength = limb.BaseStrength,
                                Vitality = limb.Vitality
                            };

                            limb.Health *= effectiveSlowFactor;
                            limb.InitialHealth *= effectiveSlowFactor;
                            limb.BreakingThreshold *= effectiveSlowFactor;
                            limb.BaseStrength *= effectiveSlowFactor;
                        }
                        else
                        {
                            originalLimbStats[limb] = new LimbStats
                            {
                                BaseStrength = limb.BaseStrength,
                                Vitality = limb.Vitality
                            };

                            limb.BaseStrength = 0f;
                            limb.Vitality = 0f;
                        }
                    }
                }

                foreach (var ps in FindObjectsOfType<ParticleSystem>())
                {
                    if (!originalParticleSpeeds.ContainsKey(ps))
                    {
                        originalParticleSpeeds[ps] = ps.main.simulationSpeed;
                        var main = ps.main;
                        main.simulationSpeed = originalParticleSpeeds[ps] * targetSlowFactor;
                    }
                }
            }

            private void OnDestroy()
            {
                if (isTimeSlowed)
                {
                    ApplySpeedBoost();
                }

                FindFlashTrails();
                foreach (var trail in flashTrails)
                    if (trail != null) trail.EndEff();
            }
        }

        public class SlowIgnore : MonoBehaviour
        {
            [Header("Slow Resistance Settings")]
            [Range(0f, 1f)]
            [Tooltip("Порог сопротивления замедлению (0 = нет сопротивления, 1 = полное сопротивление)")]
            public float slowResistance = 0f;

            [Header("Child Objects Settings")]
            [Tooltip("Применить SlowIgnore ко всем дочерним объектам")]
            public bool applyToChildren = true;

            [HideInInspector]
            public float currentSlowFactor = 1f;

            private bool hasAppliedToChildren = false;

            void Start()
            {
                ApplyToChildrenIfNeeded();
            }

            void OnEnable()
            {
                ApplyToChildrenIfNeeded();
            }

            private void ApplyToChildrenIfNeeded()
            {
                if (applyToChildren && !hasAppliedToChildren)
                {
                    ApplyToAllChildren();
                    hasAppliedToChildren = true;
                }
            }

            private void ApplyToAllChildren()
            {
                Rigidbody2D[] childRigidbodies = GetComponentsInChildren<Rigidbody2D>(true);

                foreach (Rigidbody2D rb in childRigidbodies)
                {
                    if (rb.transform == transform)
                        continue;

                    SlowIgnore existingIgnore = rb.GetComponent<SlowIgnore>();

                    if (existingIgnore == null)
                    {
                        SlowIgnore newIgnore = rb.gameObject.AddComponent<SlowIgnore>();
                        newIgnore.slowResistance = this.slowResistance;
                        newIgnore.applyToChildren = false;
                        newIgnore.currentSlowFactor = this.currentSlowFactor;
                    }
                }

                Collider2D[] childColliders = GetComponentsInChildren<Collider2D>(true);

                foreach (Collider2D col in childColliders)
                {
                    if (col.transform == transform)
                        continue;

                    if (col.GetComponent<Rigidbody2D>() == null)
                    {
                        SlowIgnore existingIgnore = col.GetComponent<SlowIgnore>();

                        if (existingIgnore == null)
                        {
                            SlowIgnore newIgnore = col.gameObject.AddComponent<SlowIgnore>();
                            newIgnore.slowResistance = this.slowResistance;
                            newIgnore.applyToChildren = false;
                            newIgnore.currentSlowFactor = this.currentSlowFactor;
                        }
                    }
                }
            }

            public void UpdateChildrenResistance(float newResistance)
            {
                slowResistance = newResistance;

                if (applyToChildren)
                {
                    SlowIgnore[] childIgnores = GetComponentsInChildren<SlowIgnore>(true);

                    foreach (SlowIgnore ignore in childIgnores)
                    {
                        if (ignore != this)
                        {
                            ignore.slowResistance = newResistance;
                        }
                    }
                }
            }

            public void ForceApplyToChildren()
            {
                hasAppliedToChildren = false;
                ApplyToChildrenIfNeeded();
            }

            void OnValidate()
            {
                if (Application.isPlaying && applyToChildren)
                {
                    UpdateChildrenResistance(slowResistance);
                }
            }
        }

        public abstract class AbilityBase : MonoBehaviour
        {
            public bool Can = false;

            public void SetCan(bool value)
            {
                if (Can == value) return;

                Can = value;

                if (Can)
                {
                    AbilityBase[] allAbilities = GetComponents<AbilityBase>();
                    foreach (var ab in allAbilities)
                    {
                        if (ab != this)
                        {
                            ab.Can = false;
                            ab.OnCanChanged(false);
                        }
                    }
                }

                OnCanChanged(Can);
            }

            public virtual void OnCanChanged(bool value)
            {
            }
        }

        public class OutlineDisabler : MonoBehaviour
        {
            void Start()
            {
                DisableOutline();
            }

            void Update()
            {
                DisableOutline();
            }

            private void DisableOutline()
            {
                var physicalBehaviours = GetComponentsInChildren<PhysicalBehaviour>();
                foreach (var phys in physicalBehaviours)
                {
                    if (phys != null)
                    {
                        try
                        {
                            var outlineField = typeof(PhysicalBehaviour).GetField("Outline",
                                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                            if (outlineField != null)
                            {
                                var outlineObj = outlineField.GetValue(phys);
                                if (outlineObj != null)
                                {
                                    var enabledProp = outlineObj.GetType().GetProperty("enabled");
                                    if (enabledProp != null)
                                    {
                                        enabledProp.SetValue(outlineObj, false, null);
                                    }
                                }
                            }

                            var outlineRenderer = phys.transform.Find("Outline");
                            if (outlineRenderer != null)
                            {
                                var renderer = outlineRenderer.GetComponent<Renderer>();
                                if (renderer != null)
                                {
                                    renderer.enabled = false;
                                }
                            }
                        }
                        catch (System.Exception e)
                        {
                        }
                    }
                }
            }
        }

        #endregion

        #endregion
    }
}
