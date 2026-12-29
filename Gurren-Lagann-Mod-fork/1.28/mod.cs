using MUtil;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Diagnostics;
using UnityEngine.Events;
using UnityEngine.U2D;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using static DoAtTimeOnce;


namespace Mod
{
    public struct swithersouls
    {
        public static bool Health = true;
    }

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
        public static GameObject EMPParticle;
        public static int SpeedForceCount = 0;
        public static float TimeScaleMultiplier = 1f;
        internal static bool BLOCKADE = true;
        public static string ModName;
        public static string ModPath;

        public static Texture2D DamageTexture = MUtil.MUtil.LoadSpriteCached("damage.png").texture;

        #region Textures
        public static Texture2D BarrageTexture = MUtil.MUtil.LoadTextureCached("air.png");
        public static Texture2D tex1 = MUtil.MUtil.LoadTextureCached("sprites/preview (1).webp");
        public static Texture2D tex2 = MUtil.MUtil.LoadTextureCached("sprites/preview (2).webp");
        public static Texture2D tex3 = MUtil.MUtil.LoadTextureCached("sprites/preview (3).webp");
        public static Texture2D tex4 = MUtil.MUtil.LoadTextureCached("sprites/preview.webp");
        #endregion

        #region Sprites
        public static Sprite SimonURF = MUtil.MUtil.LoadSpriteCached("skins/simon/UpperArm1.png");
        public static Sprite SimonLRF = MUtil.MUtil.LoadSpriteCached("skins/simon/LowerArm1.png");
        public static Sprite SimonURB = MUtil.MUtil.LoadSpriteCached("skins/simon/UpperArm1F.png");
        public static Sprite SimonLRB = MUtil.MUtil.LoadSpriteCached("skins/simon/LowerArm1F.png");

        public static Sprite snipe = MUtil.MUtil.LoadSpriteCached("sprites/snipe.png", 2f);

        public static Sprite riverstab1 = MUtil.MUtil.LoadSpriteCached("sprites/Anti-spiral/Blackwhip1.png", 4f);
        public static Sprite riverstab2 = MUtil.MUtil.LoadSpriteCached("sprites/Anti-spiral/Blackwhip2.png", 4f);
        #endregion

        #region UI
        public static Sprite Background = MUtil.MUtil.LoadSpriteCached("skinmenuicons/Background.png");
        public static Sprite Exit = MUtil.MUtil.LoadSpriteCached("skinmenuicons/ExitButton.png");
        public static Sprite Button = MUtil.MUtil.LoadSpriteCached("skinmenuicons/button.png");

        public static Sprite Head = MUtil.MUtil.LoadSpriteCached("forward human/Head.png");
        public static Sprite UpperBody = MUtil.MUtil.LoadSpriteCached("forward human/UpperBody.png");
        public static Sprite MiddleBody = MUtil.MUtil.LoadSpriteCached("forward human/MiddleBody.png");
        public static Sprite LowerBody = MUtil.MUtil.LoadSpriteCached("forward human/LowerBody.png");
        public static Sprite UpperLeg = MUtil.MUtil.LoadSpriteCached("forward human/UpperLeg.png");
        public static Sprite LowerLeg = MUtil.MUtil.LoadSpriteCached("forward human/LowerLeg.png");
        public static Sprite Foot = MUtil.MUtil.LoadSpriteCached("forward human/Foot.png");
        public static Sprite Foot2 = MUtil.MUtil.LoadSpriteCached("forward human/Foot2.png");
        public static Sprite UpperArm = MUtil.MUtil.LoadSpriteCached("forward human/UpperArm.png");
        public static Sprite LowerArm = MUtil.MUtil.LoadSpriteCached("forward human/LowerArm.png");
        #endregion

        #region Particle
        public static GameObject HitEffect;
        #endregion

        public static string catname = "Gurren Lagann";

        public static List<Sprite> LimbSprites(string FilePath)
        {
            List<Sprite> limbSprites = new List<Sprite>();
            string[] spriteNames = { "Head", "UpperBody", "MiddleBody", "LowerBody", "UpperArm", "UpperArmFront", "LowerArm", "LowerArmFront", "UpperLeg", "UpperLegFront", "LowerLeg", "LowerLegFront", "Foot", "FootFront" };

            foreach (string spriteName in spriteNames)
            {
                try
                {
                    Debug.Log(FilePath + spriteName + ".png");
                    var sprit = MUtil.MUtil.LoadSpriteCached(FilePath + spriteName + ".png");
                    sprit.name = spriteName;
                    limbSprites.Add(sprit);
                }
                catch

                {
                    Debug.Log("No " + spriteName + " Sprite");
                }
            }

            return limbSprites;
        }

        public static GameObject CreateHair(
            Transform parent,
            Rigidbody2D connectTo,
            Sprite sprite,
            Vector2 anchor,
            Vector2 connectedAnchor,
            bool useLimits,
            float minAngle,
            float maxAngle,
            int sortingOffset = 0,
            string sortingNameOffset = null,
            float mass = 0.01f)
        {
            var spawnable = ModAPI.FindSpawnable("Bulletproof Sheet");
            if (spawnable == null)
                return null;

            GameObject obj = GameObject.Instantiate(spawnable.Prefab, parent);

            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.layer = parent.gameObject.layer;

            SetupRenderer(obj, parent, sprite, sortingOffset, sortingNameOffset);
            SetupPhysics(obj, mass);
            SetupJoint(obj, connectTo, anchor, connectedAnchor, useLimits, minAngle, maxAngle);

            return obj;
        }

        private static void SetupRenderer(GameObject obj, Transform parent, Sprite sprite, int sortingOffset, string sortingNameOffset)
        {
            var parentRenderer = parent.GetComponent<SpriteRenderer>();
            var renderer = obj.GetComponent<SpriteRenderer>();

            if (renderer == null || parentRenderer == null)
                return;

            renderer.sprite = sprite;
            if (sortingNameOffset == null)
                renderer.sortingLayerName = parentRenderer.sortingLayerName;
            else
                renderer.sortingLayerName = sortingNameOffset;
            renderer.sortingOrder = parentRenderer.sortingOrder + sortingOffset;
        }

        private static void SetupPhysics(GameObject obj, float mass)
        {
            MUtil.MUtil.BetterFixCollider2DBox(obj);

            var phys = obj.GetComponent<PhysicalBehaviour>();
            if (phys == null) return;

            phys.InitialMass = mass;
            phys.TrueInitialMass = mass;

            if (phys.rigidbody != null)
                phys.rigidbody.mass = mass;
        }

        private static void SetupJoint(
            GameObject obj,
            Rigidbody2D connectTo,
            Vector2 anchor,
            Vector2 connectedAnchor,
            bool useLimits,
            float minAngle,
            float maxAngle)
        {
            if (connectTo == null)
                return;

            var joint = obj.AddComponent<HingeJoint2D>();

            joint.autoConfigureConnectedAnchor = false;
            joint.connectedBody = connectTo;
            joint.anchor = anchor;
            joint.connectedAnchor = connectedAnchor;
            joint.enableCollision = false;

            joint.useLimits = useLimits;

            if (useLimits)
            {
                joint.limits = new JointAngleLimits2D
                {
                    min = minAngle,
                    max = maxAngle
                };
            }
        }

        public static class BasicColor
        {
            public static readonly Color32 Red32 = new Color32(255, 0, 0, 255);
            public static readonly Color32 Orange32 = new Color32(255, 165, 0, 255);
            public static readonly Color32 Yellow32 = new Color32(255, 255, 0, 255);
            public static readonly Color32 Green32 = new Color32(0, 255, 0, 255);
            public static readonly Color32 Cyan32 = new Color32(0, 255, 255, 255);
            public static readonly Color32 Blue32 = new Color32(0, 0, 255, 255);
            public static readonly Color32 Purple32 = new Color32(128, 0, 128, 255);
            public static readonly Color32 White32 = new Color32(255, 255, 255, 255);

            public static readonly Color32 DarkRed32 = new Color32(127, 0, 0, 255);
            public static readonly Color32 DarkOrange32 = new Color32(127, 82, 0, 255);
            public static readonly Color32 DarkYellow32 = new Color32(127, 127, 0, 255);
            public static readonly Color32 DarkGreen32 = new Color32(0, 127, 0, 255);
            public static readonly Color32 DarkCyan32 = new Color32(0, 127, 127, 255);
            public static readonly Color32 DarkBlue32 = new Color32(0, 0, 127, 255);
            public static readonly Color32 DarkPurple32 = new Color32(64, 0, 64, 255);
            public static readonly Color32 DarkWhite32 = new Color32(127, 127, 127, 255);

            public static readonly Color Red = Red32;
            public static readonly Color Orange = Orange32;
            public static readonly Color Yellow = Yellow32;
            public static readonly Color Green = Green32;
            public static readonly Color Cyan = Cyan32;
            public static readonly Color Blue = Blue32;
            public static readonly Color Purple = Purple32;
            public static readonly Color White = White32;

            public static readonly Color DarkRed = DarkRed32;
            public static readonly Color DarkOrange = DarkOrange32;
            public static readonly Color DarkYellow = DarkYellow32;
            public static readonly Color DarkGreen = DarkGreen32;
            public static readonly Color DarkCyan = DarkCyan32;
            public static readonly Color DarkBlue = DarkBlue32;
            public static readonly Color DarkPurple = DarkPurple32;
            public static readonly Color DarkWhite = DarkWhite32;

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

            public static Color GetDarker(Color color, float factor)
            {
                factor = Mathf.Clamp01(factor);
                return new Color(
                    color.r * factor,
                    color.g * factor,
                    color.b * factor,
                    color.a
                );
            }

            public static Color ToColor(Color32 color32) => color32;
            public static Color32 ToColor32(Color color) => (Color32)color;
        }

        public static void OnLoad()
        {
            ModName = ModAPI.Metadata.Name;
            ModPath = ModAPI.Metadata.MetaLocation;

            var spriteFolders = new string[] { "Icon", "Quirk", "skinmenuicons", "Abilities" };
            foreach (string folder in spriteFolders)
            {
                string fullFolder = Path.Combine(ModAPI.Metadata.MetaLocation, folder);
                if (!Directory.Exists(fullFolder)) continue;
                foreach (string file in Directory.GetFiles(fullFolder, "*.png", SearchOption.AllDirectories))
                {
                    string relativePath = file
                        .Replace(ModAPI.Metadata.MetaLocation + Path.DirectorySeparatorChar, "")
                        .Replace("\\", "/");
                    MUtil.MUtil.LoadSpriteCached(relativePath);
                }
            }

            var rootSprites = new string[] { "logo.png" };
            foreach (string f in rootSprites)
                MUtil.MUtil.LoadSpriteCached(f);

            var textureFolders = new string[] { "capes", "flesh", "bone" };
            foreach (string folder in textureFolders)
            {
                string fullFolder = Path.Combine(ModAPI.Metadata.MetaLocation, folder);
                if (!Directory.Exists(fullFolder)) continue;
                foreach (string file in Directory.GetFiles(fullFolder, "*.png", SearchOption.AllDirectories))
                {
                    string relativePath = file
                        .Replace(ModAPI.Metadata.MetaLocation + Path.DirectorySeparatorChar, "")
                        .Replace("\\", "/");
                    MUtil.MUtil.LoadTextureCached(relativePath);
                }
            }

            var rootTextures = new string[] { "damage.png", "air.png" };
            foreach (string f in rootTextures)
                MUtil.MUtil.LoadTextureCached(f);

            string skinsRoot = Path.Combine(ModAPI.Metadata.MetaLocation, "skins");
            if (Directory.Exists(skinsRoot))
            {
                foreach (string fullPath in Directory.GetDirectories(skinsRoot, "*", SearchOption.AllDirectories))
                {
                    if (Directory.GetFiles(fullPath, "*.png").Length == 0) continue;

                    string relativePath = fullPath
                        .Replace(ModAPI.Metadata.MetaLocation + Path.DirectorySeparatorChar, "")
                        .Replace("\\", "/");

                    bool hasFlipped = Directory.Exists(fullPath + "_Flipped");

                    bool hasBack = Directory.GetFiles(fullPath, "*_Back.png").Length > 0;

                    MUtil.MUtil.PreloadSkinSprites(relativePath, hasFlippedVersion: hasFlipped, hasBackVersion: hasBack);
                }
            }

            HitEffect = AssetBundleLoader.LoadPrefabFromAssetBundle("UnityEngine.AssetBundleModule.dll", "assets/hit67", "hit67");
            Teleport.HolePrefab = AssetBundleLoader.LoadPrefabFromAssetBundle("UnityEngine.AssetBundleModule.dll", "assets/voidaaa", "voidaaa");

            if (!InputSystem.Has("actmagma"))
            {
                ModAPI.RegisterInput("[Magma Studio] Special Activation", "actmagma", KeyCode.H);
            }

            if (!InputSystem.Has("actmagma2"))
            {
                ModAPI.RegisterInput("[Magma Studio] Special Activation Second", "actmagma2", KeyCode.J);
            }

            if (!InputSystem.Has("actmagmaOpen"))
            {
                ModAPI.RegisterInput("[Magma Studio] Special Open Power Menu", "actmagmaOpen", KeyCode.X);
            }
        }

        public static void Main()
        {

            ModAPI.RegisterCategory(Mod.catname, "", MUtil.MUtil.LoadSpriteCached("logo.png"));
            EMPParticle = ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect;

            #region items
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[" + Mod.catname + "]" + " On/Off HealthRegenerator.",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Toggle HealthRegenerator.",
                    CategoryOverride = ModAPI.FindCategory(catname),
                    ThumbnailOverride = MUtil.MUtil.LoadSpriteCached(swithersouls.Health ? "Icon/Health.png" : "Icon/Health2.png"),
                    AfterSpawn = (instance) =>
                    {
                        swithersouls.Health = !swithersouls.Health;

                        ModAPI.Notify(swithersouls.Health ? "HealthRegenerator On" : "HealthRegenerator Off");

                        Sprite newIcon = MUtil.MUtil.LoadSpriteCached(swithersouls.Health ? "Icon/Health.png" : "Icon/Health2.png");

                        var catalog = GameObject.FindObjectOfType<CatalogBehaviour>();
                        if (catalog != null)
                        {
                            var field = typeof(CatalogBehaviour).GetField("items", BindingFlags.NonPublic | BindingFlags.Instance);
                            if (field != null)
                            {
                                var buttons = (List<ItemButtonBehaviour>)field.GetValue(catalog);
                                var targetButton = buttons.FirstOrDefault(btn => btn.Item.name == "[" + Mod.catname + "]" + " On/Off HealthRegenerator.");

                                if (targetButton != null)
                                {
                                    var image = targetButton.GetComponent<UnityEngine.UI.Image>();
                                    if (image != null)
                                    {
                                        image.sprite = newIcon;
                                        image.overrideSprite = null;
                                    }

                                    targetButton.Item.ViewSprite = newIcon;

                                    LayoutRebuilder.ForceRebuildLayoutImmediate(targetButton.transform as RectTransform);
                                }
                            }
                        }

                        UnityEngine.Object.Destroy(instance.gameObject);
                    }
                }
            );
            #endregion

            #region Heros
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[" + Mod.catname + "]" + " Antispiral",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = MUtil.MUtil.LoadSpriteCached("skins/simon/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        MUtil.ColorHelper.ChangeBruiseColor(person, BasicColor.DarkRed32);
                        person.Limbs[0].gameObject.AddComponent<LimbAwakening>();
                        person.gameObject.AddComponent<dead>();
                        person.gameObject.AddComponent<OutlineManager>();

                        #region powers
                        var menu = person.gameObject.AddComponent<AbilityLimbMenu>();

                        var iconNoThumb = MUtil.MUtil.LoadSpriteCached("sprites/nothumb.png");

                        var Tentacles11 = person.Limbs[11].gameObject.AddComponent<Tentacles>();
                        var Tentacles13 = person.Limbs[13].gameObject.AddComponent<Tentacles>();
                        menu.AddAbilityToLimb(11, "Tentacles", iconNoThumb, Tentacles11, false, true);
                        menu.AddAbilityToLimb(13, "Tentacles", iconNoThumb, Tentacles13, false, true);

                        var Teleport = person.Limbs[1].gameObject.AddComponent<Teleport>();
                        menu.AddAbilityToLimb(1, "Teleport", iconNoThumb, Teleport, false, true);

                        var PermeationController = person.Limbs[2].gameObject.AddComponent<PermeationController>();
                        menu.AddAbilityToLimb(2, "Permeation", iconNoThumb, PermeationController, false, false);

                        var ChangingPowerScaler = person.Limbs[0].gameObject.AddComponent<ChangingPowerScaler>();
                        menu.AddAbilityToLimb(0, "Changing Power Scaler", iconNoThumb, ChangingPowerScaler, false, true);
                        #endregion

                        var dc = person.gameObject.AddComponent<DamageController>();
                        dc.ApplySettings(GlobalDamageSettings.Uniform(new DamageSettingsParams
                        {
                            threshold = float.MaxValue,
                            multiplier = 0f,
                            crushThreshold = float.MaxValue,
                            numbness = 0.5f,
                            vitalMultiplier = 2.8f,
                            bluntMultiplier = 1.6f
                        }));

                        var heal = person.gameObject.AddComponent<UltimateRegenerator>();
                        heal.healthHealSpeed = 0.025f;
                        heal.healBones = true;
                        heal.healAcid = true;
                        heal.healRot = true;
                        person.gameObject.AddComponent<NoFear>();
                        PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
                        punch.maxDamage = 2f;

                        foreach (LimbBehaviour limb in person.Limbs)
                        {
                            limb.SkinMaterialHandler.intensityMultiplier = 0;
                            limb.Health = float.MaxValue;
                            limb.InitialHealth = float.MaxValue;
                            limb.BreakingThreshold = float.MaxValue;
                            limb.CirculationBehaviour.ImmuneToDamage = true;
                        }

                        MUtil.MUtil.StaticHeight(Instance, 1.80f);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[" + Mod.catname + "]" + " Simon",
                    NameToOrderByOverride = "The Digger",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = MUtil.MUtil.LoadSpriteCached("skins/simon/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        MUtil.ColorHelper.ChangeBruiseColor(person, BasicColor.DarkRed32);
                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/simon");
                        person.Limbs[0].gameObject.AddComponent<LimbAwakening>();
                        person.gameObject.AddComponent<dead>();

                        #region shit

                        #endregion

                        #region powers
                        var menu = person.gameObject.AddComponent<AbilityLimbMenu>();

                        person.gameObject.AddComponent<SpiralCursedEnergyUI>();

                        var iconNoThumb = MUtil.MUtil.LoadSpriteCached("sprites/nothumb.png");

                        #endregion
                        var dc = person.gameObject.AddComponent<DamageController>();
                        dc.ApplySettings(GlobalDamageSettings.Uniform(new DamageSettingsParams
                        {
                            threshold = 0f,
                            multiplier = 0.5f,
                            crushThreshold = 100f,
                            numbness = 0.5f,
                            vitalMultiplier = 2.8f,
                            bluntMultiplier = 1.6f
                        }));

                        var heal = person.gameObject.AddComponent<UltimateRegenerator>();
                        heal.healthHealSpeed = 0.025f;
                        heal.healBones = true;
                        heal.healAcid = true;
                        heal.healRot = true;
                        person.gameObject.AddComponent<NoFear>();
                        PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
                        punch.maxDamage = 2f;

                        foreach (LimbBehaviour limb in person.Limbs)
                        {
                            limb.SkinMaterialHandler.intensityMultiplier = 1f;
                            limb.Health = 100f;
                            limb.InitialHealth = 100f;
                            limb.BreakingThreshold = 100f;
                        }

                        MUtil.MUtil.StaticHeight(Instance, 1.80f);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "[" + Mod.catname + "]" + " Lagann",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = MUtil.MUtil.LoadSpriteCached("skins/lagann/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.gameObject.AddComponent<dead>();

                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/lagann");
                        MUtil.MUtil.StaticHeight(person.gameObject, 1.80f, 0.80f);

                        ColorHelper.ChangeBruiseColor(person, BasicColor.White32);
                        var controller = new LimbController(person);

                        controller.ResetAllCirculation();

                        controller.SetupCirculation(0, null, 10, 11, 13, 4, 7, 12);

                        controller.SetupCirculation(5, 4);
                        controller.SetupCirculation(8, 7);

                        controller.SetupCirculation(10, 11);
                        controller.SetupCirculation(12, 13);

                        var config = new LimbController.LimbConfig
                        {
                            LimbIndex = 11,
                            SortingLayerName = person.Limbs[10].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[10].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config);

                        int[] uparmLimbs = { 10, 12 };
                        controller.ApplyBatchConfig(uparmLimbs, new LimbController.LimbConfig
                        {
                            ConnectedToIndex = 0,
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, 0.058f),
                            ConnectedAnchor = new Vector2(-0.0135f, 0.1725f)
                        });

                        int[] armLimbs = { 11, 13 };
                        controller.ApplyBatchConfig(armLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, 0.225f),
                            ConnectedAnchor = new Vector2(0, -0.22f)
                        });

                        int[] uplegLimbs = { 4, 7 };
                        controller.ApplyBatchConfig(uplegLimbs, new LimbController.LimbConfig
                        {
                            ConnectedToIndex = 0,
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, 0.08f),
                            ConnectedAnchor = new Vector2(0, -0.277f)
                        });

                        int[] legLimbs = { 5, 8 };
                        controller.ApplyBatchConfig(legLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(-0.05f, 0.05f),
                            ConnectedAnchor = new Vector2(-0.05f, -0.121f)
                        });

                        controller.DisableLimbs(6, 9, 1, 2, 3);

                        foreach (var limb in person.Limbs)
                        {
                            limb.gameObject.AddComponent<LimbAwakening>();
                            limb.SkinMaterialHandler.intensityMultiplier = 1f;
                            limb.Health = 10000f;
                            limb.InitialHealth = 10000f;
                            limb.BreakingThreshold = 10f;

                            limb.gameObject.FixColliders();

                            MUtil.MUtil.SetMassBySize(limb.gameObject, 7.8f);
                        }

                        var noCollide = Instance.AddComponent<NoCollide>();
                        noCollide.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                        noCollide.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "[" + Mod.catname + "]" + " Gurren",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = MUtil.MUtil.LoadSpriteCached("skins/gurren/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.gameObject.AddComponent<dead>();

                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/gurren");
                        MUtil.MUtil.StaticHeight(person.gameObject, 7.965f, 3.54f);

                        ColorHelper.ChangeBruiseColor(person, BasicColor.White32);

                        var controller = new LimbController(person);

                        controller.ResetAllCirculation();

                        controller.SetupCirculation(0, null, 1, 10, 12);

                        controller.SetupCirculation(4, 1);
                        controller.SetupCirculation(7, 1);

                        controller.SetupCirculation(5, 4);
                        controller.SetupCirculation(8, 7);

                        controller.SetupCirculation(10, 11);
                        controller.SetupCirculation(12, 13);

                        var config = new LimbController.LimbConfig
                        {
                            LimbIndex = 0,
                            MinAngle = -30,
                            MaxAngle = 0
                        };
                        controller.ApplyConfig(config);

                        int[] bodyLimbs = { 0 };
                        controller.ApplyBatchConfig(bodyLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, - 0.9f),
                            ConnectedAnchor = new Vector2(-0.1715f, 0.3f)
                        });

                        int[] uparmLimbs = { 10, 12 };
                        controller.ApplyBatchConfig(uparmLimbs, new LimbController.LimbConfig
                        {
                            ConnectedToIndex = 0,
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, 0),
                            ConnectedAnchor = new Vector2(0, 0)
                        });

                        int[] armLimbs = { 11, 13 };
                        controller.ApplyBatchConfig(armLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, 0.62f),
                            ConnectedAnchor = new Vector2(0, - 0.6f)
                        });

                        int[] uplegLimbs = { 4, 7 };
                        controller.ApplyBatchConfig(uplegLimbs, new LimbController.LimbConfig
                        {
                            ConnectedToIndex = 1,
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, 0.3f),
                            ConnectedAnchor = new Vector2(-0.015f, - 0.2f)
                        });

                        int[] legLimbs = { 5, 8 };
                        controller.ApplyBatchConfig(legLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(-0.056f, 0.35f),
                            ConnectedAnchor = new Vector2(0, - 0.5f)
                        });

                        int[] footLimbs = { 6, 9 };
                        controller.ApplyBatchConfig(footLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(-0.171f, 0.2f),
                            ConnectedAnchor = new Vector2(0, - 0.5f)
                        });

                        var config5 = new LimbController.LimbConfig
                        {
                            LimbIndex = 5,
                            SortingLayerName = person.Limbs[4].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[4].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config5);

                        var config8 = new LimbController.LimbConfig
                        {
                            LimbIndex = 8,
                            SortingLayerName = person.Limbs[7].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[7].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config8);

                        controller.DisableLimbs(2, 3);

                        foreach (var limb in person.Limbs)
                        {
                            limb.gameObject.AddComponent<LimbAwakening>();
                            limb.SkinMaterialHandler.intensityMultiplier = 1f;
                            limb.Health = 10000f;
                            limb.InitialHealth = 10000f;
                            limb.BreakingThreshold = 10f;

                            limb.Vitality *= 15;
                            limb.BaseStrength *= 15;

                            limb.gameObject.FixColliders();

                            MUtil.MUtil.SetMassBySize(limb.gameObject, 7.8f);
                        }

                        var noCollide = Instance.AddComponent<NoCollide>();
                        noCollide.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                        noCollide.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "[" + Mod.catname + "]" + " Arc Gurren Lagann",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = MUtil.MUtil.LoadSpriteCached("skins/arc gurren lagann/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.gameObject.AddComponent<dead>();
                        person.gameObject.AddComponent<Fly>();

                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/arc gurren lagann");
                        MUtil.MUtil.StaticHeight(person.gameObject, 213.31f, 8.30f);

                        ColorHelper.ChangeBruiseColor(person, BasicColor.White32);

                        var controller = new LimbController(person);

                        controller.ResetAllCirculation();

                        controller.SetupCirculation(1, null, 0, 2);

                        controller.SetupCirculation(4, 2);
                        controller.SetupCirculation(7, 2);

                        controller.SetupCirculation(5, 4);
                        controller.SetupCirculation(8, 7);

                        controller.SetupCirculation(2, 10);
                        controller.SetupCirculation(2, 12);

                        controller.SetupCirculation(10, 11);
                        controller.SetupCirculation(12, 13);

                        int[] headLimbs = { 0 };
                        controller.ApplyBatchConfig(headLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(ModAPI.PixelSize * -3, ModAPI.PixelSize * -7),
                            ConnectedAnchor = new Vector2(ModAPI.PixelSize * 17, ModAPI.PixelSize * -15.5f)
                        });

                        int[] bodyLimbs = { 1 };
                        controller.ApplyBatchConfig(bodyLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(ModAPI.PixelSize * -1, ModAPI.PixelSize * -82.5f),
                            ConnectedAnchor = new Vector2(ModAPI.PixelSize * -3, ModAPI.PixelSize * 33.5f)
                        });

                        int[] uparmLimbs = { 10, 12 };
                        controller.ApplyBatchConfig(uparmLimbs, new LimbController.LimbConfig
                        {
                            ConnectedToIndex = 1,
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(ModAPI.PixelSize * 7, ModAPI.PixelSize * -21),
                            ConnectedAnchor = new Vector2(ModAPI.PixelSize * -17, ModAPI.PixelSize * -40.5f)
                        });

                        int[] armLimbs = { 11, 13 };
                        controller.ApplyBatchConfig(armLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 42.5f),
                            ConnectedAnchor = new Vector2(ModAPI.PixelSize * 8, ModAPI.PixelSize * -75)
                        });

                        int[] uplegLimbs = { 4, 7 };
                        controller.ApplyBatchConfig(uplegLimbs, new LimbController.LimbConfig
                        {
                            ConnectedToIndex = 2,
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(ModAPI.PixelSize * -1.5f, ModAPI.PixelSize * 21),
                            ConnectedAnchor = new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * -0.5f)
                        });

                        int[] legLimbs = { 5, 8 };
                        controller.ApplyBatchConfig(legLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(ModAPI.PixelSize * -4.5f, ModAPI.PixelSize * 53.5f),
                            ConnectedAnchor = new Vector2(ModAPI.PixelSize * -1.5f, ModAPI.PixelSize * -23)
                        });

                        controller.DisableLimbs(3, 6, 9);

                        var config0 = new LimbController.LimbConfig
                        {
                            LimbIndex = 0,
                            SortingLayerName = person.Limbs[1].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[1].GetComponent<SpriteRenderer>().sortingOrder - 1
                        };
                        controller.ApplyConfig(config0);

                        var config5 = new LimbController.LimbConfig
                        {
                            LimbIndex = 5,
                            SortingLayerName = person.Limbs[4].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[4].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config5);

                        var config8 = new LimbController.LimbConfig
                        {
                            LimbIndex = 8,
                            SortingLayerName = person.Limbs[7].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[7].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config8);

                        var config2 = new LimbController.LimbConfig
                        {
                            LimbIndex = 2,
                            SortingLayerName = person.Limbs[4].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[4].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config2);

                        var config10 = new LimbController.LimbConfig
                        {
                            LimbIndex = 10,
                            SortingLayerName = person.Limbs[2].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[2].GetComponent<SpriteRenderer>().sortingOrder + 2
                        };
                        controller.ApplyConfig(config10);

                        var config11 = new LimbController.LimbConfig
                        {
                            LimbIndex = 11,
                            SortingLayerName = person.Limbs[10].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[10].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config11);

                        foreach (var limb in person.Limbs)
                        {
                            limb.gameObject.AddComponent<LimbAwakening>();
                            limb.SkinMaterialHandler.intensityMultiplier = 1f;
                            limb.Health = 100000000f;
                            limb.InitialHealth = 100000000f;
                            limb.BreakingThreshold = 10000000f;

                            limb.Vitality *= 200;
                            limb.BaseStrength *= 200;

                            limb.gameObject.FixColliders();

                            MUtil.MUtil.SetMassBySize(limb.gameObject, 7.8f);
                        }

                        var noCollide = Instance.AddComponent<NoCollide>();
                        noCollide.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                        noCollide.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "[" + Mod.catname + "]" + " Gurren Lagann",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = MUtil.MUtil.LoadSpriteCached("skins/gurren lagann/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.gameObject.AddComponent<dead>();

                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/gurren lagann");
                        MUtil.MUtil.StaticHeight(person.gameObject, 11.205f, 4.98f);

                        ColorHelper.ChangeBruiseColor(person, BasicColor.White32);

                        var controller = new LimbController(person);

                        controller.ResetAllCirculation();

                        controller.SetupCirculation(1, null, 0, 2);

                        controller.SetupCirculation(4, 2);
                        controller.SetupCirculation(7, 2);

                        controller.SetupCirculation(5, 4);
                        controller.SetupCirculation(8, 7);

                        controller.SetupCirculation(2, 10);
                        controller.SetupCirculation(2, 12);

                        controller.SetupCirculation(10, 11);
                        controller.SetupCirculation(12, 13);

                        int[] headLimbs = { 0 };
                        controller.ApplyBatchConfig(headLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, - 0.65f),
                            ConnectedAnchor = new Vector2(0.128f, 0.905f)
                        });

                        int[] bodyLimbs = { 1 };
                        controller.ApplyBatchConfig(bodyLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, - 0.9f),
                            ConnectedAnchor = new Vector2(-0.1715f, 0.5573f)
                        });

                        int[] uparmLimbs = { 10, 12 };
                        controller.ApplyBatchConfig(uparmLimbs, new LimbController.LimbConfig
                        {
                            ConnectedToIndex = 1,
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, 0),
                            ConnectedAnchor = new Vector2(0.05f, 0.3f)
                        });

                        int[] armLimbs = { 11, 13 };
                        controller.ApplyBatchConfig(armLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, 0.7f),
                            ConnectedAnchor = new Vector2(0, - 0.75f)
                        });

                        int[] uplegLimbs = { 4, 7 };
                        controller.ApplyBatchConfig(uplegLimbs, new LimbController.LimbConfig
                        {
                            ConnectedToIndex = 2,
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0, 0.5f),
                            ConnectedAnchor = new Vector2(0f, 0.1f)
                        });

                        int[] legLimbs = { 5, 8 };
                        controller.ApplyBatchConfig(legLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(0f, 0.5f),
                            ConnectedAnchor = new Vector2(0.03f, - 0.5f)
                        });

                        int[] footLimbs = { 6, 9 };
                        controller.ApplyBatchConfig(footLimbs, new LimbController.LimbConfig
                        {
                            AutoConfigureAnchor = false,
                            Anchor = new Vector2(-0.2f, 0.2f),
                            ConnectedAnchor = new Vector2(-0.025f, - 0.65f)
                        });

                        controller.DisableLimbs(3);

                        var config5 = new LimbController.LimbConfig
                        {
                            LimbIndex = 5,
                            SortingLayerName = person.Limbs[4].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[4].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config5);

                        var config8 = new LimbController.LimbConfig
                        {
                            LimbIndex = 8,
                            SortingLayerName = person.Limbs[7].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[7].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config8);

                        var config2 = new LimbController.LimbConfig
                        {
                            LimbIndex = 2,
                            SortingLayerName = person.Limbs[4].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[4].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config2);

                        var config10 = new LimbController.LimbConfig
                        {
                            LimbIndex = 10,
                            SortingLayerName = person.Limbs[2].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[2].GetComponent<SpriteRenderer>().sortingOrder + 2
                        };
                        controller.ApplyConfig(config10);

                        var config11 = new LimbController.LimbConfig
                        {
                            LimbIndex = 11,
                            SortingLayerName = person.Limbs[2].GetComponent<SpriteRenderer>().sortingLayerName,
                            SortingOrder = person.Limbs[2].GetComponent<SpriteRenderer>().sortingOrder + 1
                        };
                        controller.ApplyConfig(config11);

                        foreach (var limb in person.Limbs)
                        {
                            limb.gameObject.AddComponent<LimbAwakening>();
                            limb.SkinMaterialHandler.intensityMultiplier = 1f;
                            limb.Health = 1000000f;
                            limb.InitialHealth = 1000000f;
                            limb.BreakingThreshold = 100000f;

                            limb.Vitality *= 15;
                            limb.BaseStrength *= 15;

                            limb.gameObject.FixColliders();

                            MUtil.MUtil.SetMassBySize(limb.gameObject, 7.8f);
                        }

                        var noCollide = Instance.AddComponent<NoCollide>();
                        noCollide.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                        noCollide.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();
                    }
                }
            );
            #endregion

            #region Villains
            #endregion
        }
    }

    #region Anti-spiral
    public class ChangingPowerScaler : AbilityBase
    {
        private PowerfulHandSmashCont smashCont;
        private PersonBehaviour person;

        private const float DAMAGE_TO_WEIGHT_RATIO = 2f;
        private float currentScale = 1f;

        private struct LimbBaseData
        {
            public float mass;
            public float initialMass;
            public float trueInitialMass;
            public float vitality;
            public float baseStrength;
        }

        private LimbBaseData[] baseLimbData;

        private float scaleUpTimer;
        private float scaleDownTimer;
        private const float HOLD_INTERVAL = 0.1f;

        void Start()
        {
            person = GetComponentInParent<PersonBehaviour>();
            smashCont = GetComponent<PowerfulHandSmashCont>();

            SaveBaseData();
            AddScaleButton();
        }

        public override void OnCanChanged(bool value)
        {
            if (!value && currentScale != 1)
            {
                ApplyScale(1);
            }
        }

        void Update()
        {
            if (!Can) return;

            bool isSelected = SelectionController.Main?.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()) == true;
            if (!isSelected) return;

            if (InputSystem.Down("actmagma"))
                ScaleUp();

            if (InputSystem.Down("actmagma2"))
                ScaleDown();

            if (InputSystem.Held("actmagma"))
            {
                scaleUpTimer += Time.deltaTime;

                if (scaleUpTimer >= 0.1f)
                {
                    scaleUpTimer = 0f;
                    ScaleUp();
                }
            }
            else
            {
                scaleUpTimer = 0f;
            }

            if (InputSystem.Held("actmagma2"))
            {
                scaleDownTimer += Time.deltaTime;

                if (scaleDownTimer >= 0.1f)
                {
                    scaleDownTimer = 0f;
                    ScaleDown();
                }
            }
            else
            {
                scaleDownTimer = 0f;
            }
        }

        private void SaveBaseData()
        {
            if (person == null) return;

            baseLimbData = new LimbBaseData[person.Limbs.Length];

            for (int i = 0; i < person.Limbs.Length; i++)
            {
                var limb = person.Limbs[i];
                if (limb == null) continue;

                var phys = limb.GetComponent<PhysicalBehaviour>();

                baseLimbData[i] = new LimbBaseData
                {
                    mass = phys != null ? phys.rigidbody.mass : 1f,
                    initialMass = phys != null ? phys.InitialMass : 1f,
                    trueInitialMass = phys != null ? phys.TrueInitialMass : 1f,
                    vitality = limb.Vitality,
                    baseStrength = limb.BaseStrength
                };
            }
        }

        private void AddScaleButton()
        {
            var head = transform.Find("Head");
            if (head == null || !head.TryGetComponent(out PhysicalBehaviour pb)) return;

            pb.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                "SetPowerScale", "Set Power Scale", "",
                () =>
                {
                    Utils.OpenTextInputDialog<PhysicalBehaviour>(
                        currentScale.ToString("F2"),
                        pb,
                        (_, input) =>
                        {
                            if (float.TryParse(input, out float value) && value > 0f)
                                ApplyScale(value);
                            else
                                ModAPI.Notify("Invalid value. Enter a positive number.");
                        },
                        "Power Scale (1 = base)", "Scale"
                    );
                }
            ));
        }

        public void ApplyScale(float scale)
        {
            if (person == null || baseLimbData == null) return;

            currentScale = scale;

            for (int i = 0; i < person.Limbs.Length; i++)
            {
                var limb = person.Limbs[i];
                if (limb == null) continue;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                ref var baseData = ref baseLimbData[i];

                if (phys != null)
                {
                    phys.rigidbody.mass = baseData.mass * scale;
                    phys.InitialMass = baseData.initialMass * scale;
                    phys.TrueInitialMass = baseData.trueInitialMass * scale;
                }

                limb.Vitality = baseData.vitality * scale - 1;
                limb.BaseStrength = baseData.baseStrength * scale -1 ;
            }

            if (smashCont != null)
                smashCont.SetDamageMultiplier(scale * DAMAGE_TO_WEIGHT_RATIO);

            ModAPI.Notify($"Scale ×{scale:F2} | Damage ×{scale * DAMAGE_TO_WEIGHT_RATIO:F2}");
        }

        public void ScaleUp(float step = 0.5f) => ApplyScale(currentScale + step);
        public void ScaleDown(float step = 0.5f) => ApplyScale(Mathf.Max(0.1f, currentScale - step));
        public float CurrentScale => currentScale;
    }

    public class PermeationController : AbilityBase
    {
        private PersonBehaviour _person;
        private List<Permeation> _allLimbs = new List<Permeation>();

        public List<LimbBehaviour> PhasedLimbs = new List<LimbBehaviour>();
        public Dictionary<LimbBehaviour, GameObject> Overlays = new Dictionary<LimbBehaviour, GameObject>();
        public bool FullBodyActive = false;

        void Start()
        {
            _person = transform.root.GetComponent<PersonBehaviour>();
            if (_person != null)
            {
                foreach (var limb in _person.Limbs)
                {
                    var permeation = limb.gameObject.AddComponent<Permeation>();
                    permeation.controller = this;
                    permeation.isMain = limb.gameObject == gameObject;
                    _allLimbs.Add(permeation);
                }
            }
        }

        void Update()
        {
            foreach (var limb in _allLimbs)
                if (limb != null) limb.CanOverride = Can;
        }

        public override void OnCanChanged(bool value)
        {
            if (!value)
                foreach (var limb in _allLimbs)
                    if (limb != null) limb.ForceDeactivateAll();
        }
    }

    public class Permeation : MonoBehaviour
    {
        public PermeationController controller;
        public bool CanOverride = false;
        public bool isMain = false;

        private PersonBehaviour _person;
        private PhysicalBehaviour _phys;
        private LimbBehaviour _thisLimb;

        private bool _singleActive = false;

        void Awake()
        {
            _phys = GetComponent<PhysicalBehaviour>();
            _thisLimb = GetComponent<LimbBehaviour>();
            _person = transform.root.GetComponent<PersonBehaviour>();
        }

        void Update()
        {
            if (_phys == null || !CanOverride) return;

            bool isSelected = SelectionController.Main != null &&
                              SelectionController.Main.SelectedObjects.Contains(_phys);

            if (!isSelected) return;

            if (InputSystem.Down("actmagma2"))
            {
                if (controller != null && !controller.Can) return;
                if (_singleActive) DeactivateSingle();
                else ActivateSingle();
            }

            if (isMain && InputSystem.Down("actmagma"))
            {
                if (controller != null && !controller.Can) return;
                if (controller.FullBodyActive) DeactivateFullBody();
                else ActivateFullBody();
            }
        }

        private void ActivateSingle()
        {
            _singleActive = true;
            PhaseIn(_thisLimb);
        }

        private void DeactivateSingle()
        {
            _singleActive = false;
            if (!controller.FullBodyActive)
                PhaseOut(_thisLimb);
        }

        private void ActivateFullBody()
        {
            controller.FullBodyActive = true;
            if (_person == null) return;

            foreach (var limb in _person.Limbs)
                PhaseIn(limb);
        }

        private void DeactivateFullBody()
        {
            controller.FullBodyActive = false;
            if (_person == null) return;

            foreach (var limb in _person.Limbs)
            {
                var permeation = limb.GetComponent<Permeation>();
                if (permeation != null && permeation._singleActive) continue;
                PhaseOut(limb);
            }
        }

        public void ForceDeactivateAll()
        {
            _singleActive = false;
            controller.FullBodyActive = false;
            StopAllCoroutines();

            var copy = new LimbBehaviour[controller.PhasedLimbs.Count];
            controller.PhasedLimbs.CopyTo(copy);
            foreach (var limb in copy)
                PhaseOut(limb);
        }

        private void PhaseIn(LimbBehaviour limb)
        {
            if (limb == null) return;
            if (controller.PhasedLimbs.Contains(limb)) return;

            controller.PhasedLimbs.Add(limb);
            limb.gameObject.layer = 10;

            var overlay = new GameObject("PermeationOverlay");
            overlay.transform.SetParent(limb.transform);
            overlay.transform.localPosition = Vector3.zero;
            overlay.transform.localRotation = Quaternion.identity;
            overlay.transform.localScale = Vector3.one;

            overlay.AddComponent<ExistInDetailView>();

            var sr = overlay.AddComponent<SpriteRenderer>();
            var limbSr = limb.GetComponent<SpriteRenderer>();

            if (limbSr != null)
            {
                sr.sprite = limbSr.sprite;
                sr.sortingLayerName = limbSr.sortingLayerName;
                sr.sortingOrder = limbSr.sortingOrder + 1;
                sr.material = limbSr.material;
            }

            sr.color = new Color(1f, 0.15f, 0.15f, 0.35f);
            controller.Overlays[limb] = overlay;
        }

        private void PhaseOut(LimbBehaviour limb)
        {
            if (limb == null) return;
            if (!controller.PhasedLimbs.Contains(limb)) return;

            controller.PhasedLimbs.Remove(limb);
            limb.gameObject.layer = 9;

            if (controller.Overlays.TryGetValue(limb, out var overlay))
            {
                if (overlay != null) Destroy(overlay);
                controller.Overlays.Remove(limb);
            }
        }

        void OnDestroy()
        {
            if (controller != null) ForceDeactivateAll();
        }
    }

    public class Tentacles : AbilityBase
    {
        private bool isActive = false;
        private List<GameObject> whipSegments = new List<GameObject>();
        private List<List<GameObject>> allWhipSegments = new List<List<GameObject>>();
        private PersonBehaviour person;
        private LimbBehaviour limb;
        private PhysicalBehaviour phys;

        [Header("Target")]
        public Transform target;
        public float targetAddingForce = 15f;

        public int segmentCount = 15;
        public int whipCount = 1;
        public float segmentSpacing = 0.3f;
        public float damage = 250f;
        public float minVelocityForDamage = 10f;

        private GameObject targetMarker;
        private bool isSelectingTarget = false;

        void Awake()
        {
            limb = GetComponent<LimbBehaviour>();
            phys = GetComponent<PhysicalBehaviour>();
            if (limb != null) person = limb.Person;
        }

        void Start()
        {
            if (phys != null)
            {
                phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                    "set_whip_count",
                    "Set Whip Count",
                    "Set number of whips (1-4)",
                    OpenWhipCountDialog
                ));

                phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                    "set_segment_count",
                    "Set Segment Count",
                    "Set number of segments",
                    OpenSegmentCountDialog
                ));
            }
        }
        public override void OnCanChanged(bool value)
        {
            if (!value && isActive)
            {
                DestroyWhip();
                CancelTargetSelection();
            }
        }

        void Update()
        {
            if (!Can) return;

            bool isSelected = SelectionController.Main?.SelectedObjects.Contains(phys) == true;

            if (isSelected && InputSystem.Down("actmagma"))
            {
                ToggleBlackwhip();
            }

            if (isSelected && InputSystem.Down("actmagma2") && !isSelectingTarget && !isActive)
            {
                StartTargetSelection();
            }

            if (isSelectingTarget)
            {
                UpdateTargetMarker();

                if (Input.GetMouseButtonDown(0))
                {
                    TrySetTarget();
                }

                if (Input.GetMouseButtonDown(1))
                {
                    CancelTargetSelection();
                }
            }
        }

        void FixedUpdate()
        {
            if (!isActive || person == null || target == null) return;

            foreach (var whip in allWhipSegments)
            {
                GameObject lastSegment = GetLastConnectedSegment(whip);
                if (lastSegment == null) continue;

                Rigidbody2D segRb = lastSegment.GetComponent<Rigidbody2D>();
                if (segRb == null) continue;

                Vector2 dir = ((Vector2)target.position - segRb.position).normalized;
                segRb.AddForce(dir * targetAddingForce, ForceMode2D.Force);
            }
        }

        private GameObject GetLastConnectedSegment(List<GameObject> whip)
        {
            if (whip == null || whip.Count == 0)
                return null;

            GameObject lastValid = whip[0];

            for (int i = 1; i < whip.Count; i++)
            {
                if (whip[i] == null)
                    break;

                var joint = whip[i].GetComponent<HingeJoint2D>();
                if (joint == null || joint.connectedBody == null)
                    break;

                lastValid = whip[i];
            }

            return lastValid;
        }

        void StartTargetSelection()
        {
            if (targetMarker == null)
            {
                targetMarker = new GameObject("TargetMarker");
                targetMarker.transform.localScale *= 1f;
                var spriteRenderer = targetMarker.AddComponent<SpriteRenderer>();
                spriteRenderer.sortingLayerName = "Top";
                spriteRenderer.sprite = Mod.snipe;
            }

            targetMarker.transform.position = Global.main.MousePosition;
            isSelectingTarget = true;
        }

        void UpdateTargetMarker()
        {
            if (targetMarker != null)
                targetMarker.transform.position = Global.main.MousePosition;
        }

        void TrySetTarget()
        {
            var cast = Physics2D.OverlapCircle(Global.main.MousePosition, ModAPI.PixelSize, LayerMask.GetMask("Objects", "CollidingDebris", "Debris"));

            if (cast != null)
            {
                var other = cast.transform.gameObject;
                if (other.TryGetComponent(out PhysicalBehaviour hitPhys))
                {
                    target = hitPhys.transform;
                    Debug.Log($"Target set to: {hitPhys.name}");
                }
            }

            isSelectingTarget = false;
            if (targetMarker != null)
                Destroy(targetMarker);
        }

        void CancelTargetSelection()
        {
            isSelectingTarget = false;
            if (targetMarker != null)
                Destroy(targetMarker);
        }

        private void ToggleBlackwhip()
        {
            if (isActive)
            {
                DestroyWhip();
            }
            else
            {
                CreateWhip();
            }
        }

        private void CreateWhip()
        {
            if (isActive || !Can) return;

            for (int whipIndex = 0; whipIndex < whipCount; whipIndex++)
            {
                CreateSingleWhip(whipIndex);
            }

            isActive = true;
        }

        private void CreateSingleWhip(int whipIndex)
        {
            Vector2 direction = (transform.rotation * -Vector2.up).normalized;

            if (whipCount > 1)
            {
                float angleSpread = 30f;
                float angleStep = angleSpread / (whipCount - 1);
                float currentAngle = -angleSpread / 2f + whipIndex * angleStep;
                direction = Quaternion.Euler(0, 0, currentAngle) * direction;
            }

            Vector3 spawnPos = transform.position + (Vector3)(direction * 0.4f);
            List<GameObject> currentWhipSegments = new List<GameObject>();

            for (int i = 0; i < segmentCount; i++)
            {
                GameObject segment = CreateWhipSegment(i == segmentCount - 1);
                if (segment == null) continue;

                segment.transform.position = spawnPos + (Vector3)(direction * (i * segmentSpacing));
                segment.transform.rotation = Quaternion.LookRotation(Vector3.forward, direction) * Quaternion.Euler(0f, 0f, 90f);

                if (i > 0 && currentWhipSegments.Count > 0)
                {
                    Rigidbody2D prevRb = currentWhipSegments[i - 1].GetComponent<Rigidbody2D>();
                    Rigidbody2D currRb = segment.GetComponent<Rigidbody2D>();

                    HingeJoint2D joint = segment.AddComponent<HingeJoint2D>();
                    joint.connectedBody = prevRb;
                    joint.autoConfigureConnectedAnchor = false;

                    joint.anchor = new Vector2(-0.15f, 0f);
                    joint.connectedAnchor = new Vector2(0.15f, 0f);

                    joint.useLimits = true;
                    joint.limits = new JointAngleLimits2D
                    {
                        min = -60f,
                        max = 60f
                    };

                    FrictionJoint2D friction = segment.AddComponent<FrictionJoint2D>();
                    friction.connectedBody = prevRb;

                    friction.autoConfigureConnectedAnchor = false;
                    friction.anchor = new Vector2(-0.15f, 0f);
                    friction.connectedAnchor = new Vector2(0.15f, 0f);

                    friction.maxForce = 1f;
                    friction.maxTorque = 1f;
                }

                currentWhipSegments.Add(segment);
                whipSegments.Add(segment);
            }

            if (currentWhipSegments.Count > 0)
            {
                FixedJoint2D handJoint = currentWhipSegments[0].AddComponent<FixedJoint2D>();
                handJoint.connectedBody = GetComponent<Rigidbody2D>();
                handJoint.autoConfigureConnectedAnchor = false;
                handJoint.anchor = Vector2.zero;
                handJoint.connectedAnchor = transform.InverseTransformPoint(spawnPos);
            }

            foreach (var segment in currentWhipSegments) SetupNoCollideWithOwner(segment);
            IgnoreCollisionsBetweenSegments(currentWhipSegments);

            IgnoreCollisionsBetweenWhips(currentWhipSegments);

            allWhipSegments.Add(currentWhipSegments);
        }

        private GameObject CreateWhipSegment(bool isLastSegment)
        {
            var brickSpawnable = ModAPI.FindSpawnable("Brick");
            if (brickSpawnable?.Prefab == null) return null;

            GameObject segment = Instantiate(brickSpawnable.Prefab);
            SpriteRenderer sr = segment.GetComponent<SpriteRenderer>();

            if (sr != null)
            {
                if (isLastSegment && Mod.riverstab2 != null) sr.sprite = Mod.riverstab2;
                else if (Mod.riverstab1 != null) sr.sprite = Mod.riverstab1;
                sr.color = Color.white;
                sr.material = new Material(Shader.Find("Sprites/Default")) { color = Color.white * 2f };
            }

            Rigidbody2D srb = segment.GetComponent<Rigidbody2D>();
            if (srb != null)
            {
                srb.gravityScale = 1f;
                srb.mass = 0.01f;
                srb.drag = 0.1f;
            }

            PhysicalBehaviour sphys = segment.GetComponent<PhysicalBehaviour>();
            if (sphys != null) sphys.TrueInitialMass = 0.01f;


            UnityEngine.Object.Destroy(segment.GetComponent<Collider2D>());

            var slay = segment.GetOrAddComponent<SlayMechanic>();
            slay.gripPower = 20f;
            slay.severingThreshold = 2.5f;
            slay.heatEnabled = true;
            slay.heatTarget = 0f;

            var box = segment.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0f, 0f);
            box.offset = new Vector2(0f, 0f);

            var poly = segment.AddComponent<PolygonCollider2D>();
            poly.points = new Vector2[] {
                    new Vector2(-0.2f, -0.04f),
                    new Vector2(0.2f, -0.04f),
                    new Vector2(0.2f, 0.04f),
                    new Vector2(-0.2f, 0.04f)
                    };

            slay.weaponEdge = poly;

            var des = segment.GetOrAddComponent<DestroyableBehaviour>();
            des.DebrisPrefab = null;

            return segment;
        }

        private void IgnoreCollisionsBetweenSegments(List<GameObject> segments)
        {
            for (int i = 0; i < segments.Count; i++)
            {
                var colsA = segments[i].GetComponentsInChildren<Collider2D>();

                for (int j = i + 1; j < segments.Count; j++)
                {
                    var colsB = segments[j].GetComponentsInChildren<Collider2D>();

                    foreach (var a in colsA)
                        foreach (var b in colsB)
                            Physics2D.IgnoreCollision(a, b, true);
                }
            }
        }
        private void IgnoreCollisionsBetweenWhips(List<GameObject> currentWhip)
        {
            foreach (var previousWhip in allWhipSegments)
            {
                foreach (var segmentA in currentWhip)
                {
                    var colsA = segmentA.GetComponentsInChildren<Collider2D>();

                    foreach (var segmentB in previousWhip)
                    {
                        var colsB = segmentB.GetComponentsInChildren<Collider2D>();

                        foreach (var a in colsA)
                            foreach (var b in colsB)
                                Physics2D.IgnoreCollision(a, b, true);
                    }
                }
            }
        }

        private void SetupNoCollideWithOwner(GameObject segment)
        {
            if (segment == null || person == null) return;
            var noCollide = segment.AddComponent<NoCollide>();
            noCollide.NoCollideSetA = person.GetComponentsInChildren<Collider2D>();
            noCollide.NoCollideSetB = segment.GetComponentsInChildren<Collider2D>();
        }

        private void DestroyWhip()
        {
            foreach (GameObject segment in whipSegments)
            {
                if (segment != null) Destroy(segment);
            }
            whipSegments.Clear();
            allWhipSegments.Clear();
            isActive = false;
        }

        private void OpenWhipCountDialog()
        {
            Utils.OpenTextInputDialog<PhysicalBehaviour>(whipCount.ToString(), phys, (pb, input) => SetWhipCount(input), "Whip Count", "1-5");
        }

        private void OpenSegmentCountDialog()
        {
            Utils.OpenTextInputDialog<PhysicalBehaviour>(segmentCount.ToString(), phys, (pb, input) => SetSegmentCount(input), "Segments", "1-50");
        }

        public void SetWhipCount(string input)
        {
            if (int.TryParse(input, out int value))
            {
                whipCount = Mathf.Clamp(value, 1, 5);
                if (isActive) { DestroyWhip(); CreateWhip(); }
            }
        }

        public void SetSegmentCount(string input)
        {
            if (int.TryParse(input, out int value))
            {
                segmentCount = Mathf.Clamp(value, 1, 50);
                if (isActive) { DestroyWhip(); CreateWhip(); }
            }
        }

        void OnDestroy()
        {
            DestroyWhip();
            if (targetMarker != null)
                Destroy(targetMarker);
        }
    }

    public class PortalRingAnim : MonoBehaviour
    {
        public Color ringColor = Color.cyan;
        public bool isPulsingMarker = false;
        public bool isOneShot = false;

        private SpriteRenderer sr;
        private float timer;
        private float life;

        void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = ringColor;
        }

        void Update()
        {
            timer += Time.deltaTime;
            life += Time.deltaTime;

            if (sr == null) return;

            if (isOneShot)
            {
                float t = life / 0.5f;
                float scale = Mathf.Lerp(1f, 5f, t);
                transform.localScale = Vector3.one * scale;
                sr.color = new Color(ringColor.r, ringColor.g, ringColor.b, Mathf.Lerp(0.8f, 0f, t));
                return;
            }

            if (isPulsingMarker)
            {
                float alpha = 0.5f + Mathf.Sin(timer * 10f) * 0.5f;
                sr.color = new Color(ringColor.r, ringColor.g, ringColor.b, alpha);
            }
            else
            {
                float alpha = 0.2f + Mathf.Sin(timer * 3f) * 0.2f;
                sr.color = new Color(ringColor.r, ringColor.g, ringColor.b, alpha);
            }
        }
    }

    public class Teleport : AbilityBase
    {
        private const float captureRadius = 2f;

        private PhysicalBehaviour physical;
        private PersonBehaviour person;

        private bool waitingForPlacement = false;

        private readonly List<CapturedEntry> captured = new List<CapturedEntry>();

        private class CapturedEntry
        {
            public GameObject obj;
            public Rigidbody2D rb;
            public Vector2 offset;
            public Vector2 velocity;
            public float angularVelocity;
            public bool wasKinematic;
            public SpriteRenderer[] renderers;
        }

        private GameObject entryHole;
        private GameObject markerHole;

        public static GameObject HolePrefab;
        public Color teleportColor = new Color(0.09f, 0.87f, 1f);

        void Start()
        {
            physical = GetComponent<PhysicalBehaviour>();
            person = GetComponentInParent<PersonBehaviour>();
        }

        void Update()
        {
            if (!Can) return;

            if (waitingForPlacement)
            {
                UpdateMarker();

                if (Input.GetMouseButtonDown(0))
                    ExecuteTeleport(Global.main.MousePosition);

                if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
                    CancelTeleport();

                return;
            }

            if (InputSystem.Down("actmagma") && IsSelected())
            {
                BeginTeleport();
            }
        }

        private void BeginTeleport()
        {
            captured.Clear();

            Vector2 origin = person.Limbs[2] != null
                ? (Vector2)person.Limbs[2].transform.position
                : (Vector2)transform.position;

            if (person != null)
            {
                foreach (var limb in person.GetComponentsInChildren<Rigidbody2D>())
                {
                    var entry = new CapturedEntry
                    {
                        obj = limb.gameObject,
                        rb = limb,
                        offset = (Vector2)limb.transform.position - origin,
                        velocity = limb.velocity,
                        angularVelocity = limb.angularVelocity,
                        wasKinematic = limb.isKinematic,
                        renderers = limb.GetComponentsInChildren<SpriteRenderer>()
                    };
                    captured.Add(entry);
                    HideObject(entry);
                }
            }

            var hits = Physics2D.OverlapCircleAll(origin, captureRadius, 9);
            var seen = new HashSet<GameObject>();

            foreach (var e in captured)
                seen.Add(e.obj);

            foreach (var col in hits)
            {
                GameObject root = col.attachedRigidbody != null
                    ? col.attachedRigidbody.gameObject
                    : col.gameObject;

                if (!seen.Add(root)) continue;

                if (person != null)
                {
                    if (root == person.gameObject) continue;
                    if (root.transform.IsChildOf(person.transform)) continue;
                    if (root.GetComponentInParent<PersonBehaviour>() == person) continue;
                }
                else
                {
                    if (root == gameObject) continue;
                    if (root.transform.IsChildOf(transform)) continue;
                }

                var rb = root.GetComponent<Rigidbody2D>();

                var entry = new CapturedEntry
                {
                    obj = root,
                    rb = rb,
                    offset = (Vector2)root.transform.position - origin,
                    velocity = rb != null ? rb.velocity : Vector2.zero,
                    angularVelocity = rb != null ? rb.angularVelocity : 0f,
                    wasKinematic = rb != null && rb.isKinematic,
                    renderers = root.GetComponentsInChildren<SpriteRenderer>()
                };

                captured.Add(entry);
                HideObject(entry);
            }

            SpawnMarkers(origin);

            waitingForPlacement = true;

            int external = person != null
                ? captured.Count - person.GetComponentsInChildren<Rigidbody2D>().Length
                : captured.Count;

            ModAPI.Notify(external > 0
                ? $"Teleport: +{external} object(s) — click to place"
                : "Teleport: click to place");
        }

        private void ExecuteTeleport(Vector2 targetPos)
        {
            waitingForPlacement = false;

            CloseEntryHole();
            CloseMarkerHole();

            SpawnHoleLifecycle(targetPos, 1.5f);

            SpawnAppearEffect(targetPos);

            foreach (var e in captured)
            {
                if (e.obj == null) continue;

                Vector2 newPos = targetPos + e.offset;
                e.obj.transform.position = newPos;

                if (e.rb != null)
                {
                    e.rb.position = newPos;
                    e.rb.velocity = e.velocity;
                    e.rb.angularVelocity = e.angularVelocity;
                }

                ShowObject(e);
            }

            captured.Clear();
            ModAPI.Notify("Teleport: done!");
        }

        private void CancelTeleport()
        {
            waitingForPlacement = false;

            CloseEntryHole();
            CloseMarkerHole();

            foreach (var e in captured)
                if (e.obj != null) ShowObject(e);

            captured.Clear();
            ModAPI.Notify("Teleport: cancelled");
        }

        private void HideObject(CapturedEntry e)
        {
            if (e.rb != null)
            {
                e.wasKinematic = e.rb.isKinematic;
                e.rb.isKinematic = true;
                e.rb.velocity = Vector2.zero;
                e.rb.angularVelocity = 0f;
            }

            e.obj.layer = 30;

            foreach (var sr in e.obj.GetComponentsInChildren<SpriteRenderer>(true))
                sr.enabled = false;
        }

        private void ShowObject(CapturedEntry e)
        {
            if (e.rb != null)
            {
                e.rb.isKinematic = e.wasKinematic;
                e.rb.velocity = e.velocity;
                e.rb.angularVelocity = e.angularVelocity;
            }

            e.obj.layer = 9;

            foreach (var sr in e.obj.GetComponentsInChildren<SpriteRenderer>(true))
                sr.enabled = true;
        }

        private void SpawnMarkers(Vector2 origin)
        {
            if (HolePrefab == null) return;

            entryHole = Instantiate(HolePrefab, (Vector3)origin, Quaternion.identity);
            entryHole.transform.rotation = Quaternion.Euler(0, 90, 90);
            entryHole.transform.localScale = Vector3.one * 1f;

            markerHole = Instantiate(HolePrefab, Global.main.MousePosition, Quaternion.identity);
            markerHole.transform.rotation = Quaternion.Euler(0, 90, 90);
            markerHole.transform.localScale = Vector3.one * 0.1f;
        }

        private void UpdateMarker()
        {
            if (markerHole == null) return;
            markerHole.transform.position = Global.main.MousePosition;
            markerHole.transform.localScale = Vector3.one * 0.1f;
        }

        private void CloseEntryHole()
        {
            if (entryHole != null)
            {
                StartCoroutine(HoleFadeOut(entryHole, 0.5f, 0.15f));
                entryHole = null;
            }
        }

        private void CloseMarkerHole()
        {
            if (markerHole != null)
            {
                Destroy(markerHole);
                markerHole = null;
            }
        }

        private void SpawnHoleLifecycle(Vector2 pos, float holdDuration)
        {
            if (HolePrefab == null) return;

            GameObject hole = Instantiate(HolePrefab, (Vector3)pos, Quaternion.identity);
            hole.transform.rotation = Quaternion.Euler(0, 90, 90);
            hole.transform.localScale = Vector3.one * 1f;
            StartCoroutine(HoleLifecycle(hole, holdDuration));
        }


        private IEnumerator HoleFadeIn(GameObject hole, float alphaDuration, float scaleDuration)
        {
            if (hole == null) yield break;

            float elapsed = 0f;
            while (elapsed < scaleDuration)
            {
                if (hole == null) yield break;
                float t = elapsed / scaleDuration;
                float eased = 1f - Mathf.Pow(1f - t, 5f);
                hole.transform.localScale = Vector3.one * Mathf.Lerp(0.1f, 1f, eased);
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (hole != null)
                hole.transform.localScale = Vector3.one * 1f;
        }

        private IEnumerator HoleFadeOut(GameObject hole, float scaleDuration, float stopDuration)
        {
            if (hole == null) yield break;

            float startScale = hole.transform.localScale.x;
            float elapsed = 0f;

            while (elapsed < scaleDuration)
            {
                if (hole == null) yield break;
                float t = elapsed / scaleDuration;
                float eased = Mathf.Pow(t, 3f);
                hole.transform.localScale = Vector3.one * Mathf.Lerp(startScale, 0f, eased);
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (hole != null)
            {
                hole.transform.localScale = Vector3.zero;
                var ps = hole.GetComponent<ParticleSystem>();
                if (ps != null) ps.Stop();
                yield return new WaitForSeconds(stopDuration);
                Destroy(hole);
            }
        }

        private IEnumerator HoleLifecycle(GameObject hole, float holdDuration)
        {
            if (hole == null) yield break;
            hole.transform.localScale = Vector3.one * 1f;
            yield return new WaitForSeconds(holdDuration);
            yield return StartCoroutine(HoleFadeOut(hole, 0.5f, 0.15f));
        }

        private void SpawnAppearEffect(Vector2 pos)
        {
            var fx = new GameObject("TeleportAppearFx");
            fx.transform.position = pos;
            var sr = fx.AddComponent<SpriteRenderer>();
            sr.sortingLayerName = "Top";
            sr.sprite = Mod.snipe;
            sr.color = new Color(teleportColor.r, teleportColor.g, teleportColor.b, 0.9f);
            fx.transform.localScale = Vector3.one * 3f;
            var anim = fx.AddComponent<PortalRingAnim>();
            anim.ringColor = teleportColor;
            anim.isOneShot = true;
            Destroy(fx, 0.5f);
        }

        bool IsSelected() =>
            SelectionController.Main != null &&
            physical != null &&
            SelectionController.Main.SelectedObjects.Contains(physical);

        public override void OnCanChanged(bool value)
        {
            if (!value) CancelTeleport();
        }

        void OnDestroy()
        {
            foreach (var e in captured)
                if (e.obj != null) ShowObject(e);

            if (entryHole != null) Destroy(entryHole);
            if (markerHole != null) Destroy(markerHole);
        }
    }
    #endregion

    #region Simon
    #endregion

    #region etc

    public class SlayMechanicData
    {
        public FrictionJoint2D Link { get; set; }
        public PhysicalBehaviour VictimBody { get; set; }
        public Collider2D VictimCollider { get; set; }
        public bool MarkForRemoval { get; set; }

        public SlayMechanicData(FrictionJoint2D link, PhysicalBehaviour body, Collider2D collider)
        {
            Link = link;
            VictimBody = body;
            VictimCollider = collider;
            MarkForRemoval = false;
        }
    }

    public class SlayMechanic : MonoBehaviour, Messages.IOnBeforeSerialise, Messages.IOnAfterDeserialise
    {
        [Header("Main Settings")]
        public PhysicalBehaviour weaponPhys;
        public Collider2D weaponEdge;
        public LayerMask victimLayers = 10752;

        [Space]
        public float gripPower = 20f;
        public float severingThreshold = 2.5f;
        public LineSegment bladeRange;

        [Header("Temperature Settings")]
        public bool heatEnabled = true;
        public float heatTarget = -100f;

        private readonly List<SlayMechanicData> _activeConnections = new List<SlayMechanicData>();
        private readonly Collider2D[] _overlapResults = new Collider2D[16];
        public Guid[] savedVictimIds = Array.Empty<Guid>();

        private void Start()
        {
            weaponPhys = GetComponent<PhysicalBehaviour>();
            weaponEdge = GetComponent<PolygonCollider2D>();
        }

        private void ExecuteSlicingLogic()
        {
            _activeConnections.ForEach(c => c.MarkForRemoval = true);

            ContactFilter2D filter = new ContactFilter2D { layerMask = victimLayers, useLayerMask = true };
            int hitCount = weaponEdge.OverlapCollider(filter, _overlapResults);

            for (int i = 0; i < hitCount; i++)
            {
                Collider2D col = _overlapResults[i];

                if (col.transform.root == transform.root) continue;

                if (Global.main.PhysicalObjectsInWorldByTransform.TryGetValue(col.transform, out PhysicalBehaviour target))
                {
                    var existing = _activeConnections.FirstOrDefault(x => x.VictimBody == target);

                    if (existing != null)
                    {
                        UpdateLinkPosition(existing, col);
                    }
                    else if (!Physics2D.GetIgnoreCollision(col, weaponEdge))
                    {
                        TryAttachNewVictim(target, col);
                    }
                }
            }

            CleanupExpiredLinks();
        }

        private void UpdateLinkPosition(SlayMechanicData data, Collider2D col)
        {
            if (!data.Link || !data.VictimBody)
            {
                data.MarkForRemoval = true;
                return;
            }

            data.MarkForRemoval = false;
            Vector2 worldPoint = CalculateSharpContact(col);
            data.Link.anchor = data.VictimBody.transform.InverseTransformPoint(worldPoint);
            data.Link.maxForce = gripPower;
            data.Link.maxTorque = gripPower;
        }

        private void TryAttachNewVictim(PhysicalBehaviour victim, Collider2D col)
        {
            if (victim == null || col == null) return;

            Vector2 impactPos = CalculateSharpContact(col);

            var joint = victim.gameObject.AddComponent<FrictionJoint2D>();
            joint.autoConfigureConnectedAnchor = true;
            joint.enableCollision = true;
            joint.maxForce = gripPower;
            joint.maxTorque = gripPower;
            joint.connectedBody = weaponPhys.rigidbody;
            joint.anchor = victim.transform.InverseTransformPoint(impactPos);

            if (heatEnabled)
            {
                victim.Temperature = heatTarget;
            }

            victim.BroadcastMessage("Stabbed", SendMessageOptions.DontRequireReceiver);
            victim.BroadcastMessage("Shot", new Shot((transform.position - victim.transform.position).normalized, impactPos, 50f), SendMessageOptions.DontRequireReceiver);

            if (UnityEngine.Random.value >= severingThreshold)
            {
                LimbBehaviour limb = victim.GetComponent<LimbBehaviour>();
                if (limb == null || !limb.ImmuneToDamage)
                    victim.BroadcastMessage("Slice", SendMessageOptions.DontRequireReceiver);
            }

            IgnoreCollisionStackController.RequestIgnoreCollision(col, weaponEdge);
            _activeConnections.Add(new SlayMechanicData(joint, victim, col));
        }

        private void CleanupExpiredLinks()
        {
            for (int i = _activeConnections.Count - 1; i >= 0; i--)
            {
                var connection = _activeConnections[i];
                if (connection.MarkForRemoval)
                {
                    if (connection.VictimCollider)
                        IgnoreCollisionStackController.RequestDontIgnoreCollision(connection.VictimCollider, weaponEdge);

                    if (connection.Link)
                        Destroy(connection.Link);

                    _activeConnections.RemoveAt(i);
                }
            }
        }

        private void FixedUpdate()
        {
            ExecuteSlicingLogic();
        }

        private Vector2 CalculateSharpContact(Collider2D victimCol)
        {
            Vector3 worldA = transform.TransformPoint(bladeRange.A);
            Vector3 worldB = transform.TransformPoint(bladeRange.B);
            Vector3 path = worldB - worldA;

            RaycastHit2D[] results = new RaycastHit2D[5];
            int hits = Physics2D.CircleCastNonAlloc(worldA, 0.05f, path.normalized, results, path.magnitude);

            for (int i = 0; i < hits; i++)
            {
                if (results[i].collider == victimCol) return results[i].point;
            }

            return weaponEdge.ClosestPoint(victimCol.ClosestPoint(transform.position));
        }

        public void OnBeforeSerialise()
        {
            savedVictimIds = _activeConnections
                .Where(c => !c.MarkForRemoval && c.VictimBody != null)
                .Select(c =>
                {
                    var id = c.VictimBody.GetComponent<SerialisableIdentity>();
                    return id != null ? id.UniqueIdentity : Guid.Empty;
                })
                .Where(g => g != Guid.Empty)
                .ToArray();
        }

        public void OnAfterDeserialise(List<GameObject> allObjects)
        {
            var worldIdentities = allObjects.SelectMany(obj => obj.GetComponentsInChildren<SerialisableIdentity>());
            foreach (var savedId in savedVictimIds)
            {
                var found = worldIdentities.FirstOrDefault(x => x.UniqueIdentity == savedId);
                if (found && found.TryGetComponent(out PhysicalBehaviour p))
                {
                    TryAttachNewVictim(p, p.GetComponent<Collider2D>());
                }
            }
        }

        private void OnDestroy()
        {
            foreach (var conn in _activeConnections)
            {
                if (conn.VictimCollider) IgnoreCollisionStackController.RequestDontIgnoreCollision(conn.VictimCollider, weaponEdge);
                if (conn.Link) Destroy(conn.Link);
            }
        }
    }

    public class Fly : MonoBehaviour
    {
        private bool isFlying = true;

        void Start()
        {
            ToggleFly(0f, false);

            var head = transform.root.Find("Head");
            if (head != null && head.TryGetComponent(out PhysicalBehaviour pb))
            {
                pb.ContextMenuOptions.Buttons.Add(
                    new ContextMenuButton("ToggleFly", "Toggle Fly", "Enable or disable Fly", () => ToggleFly()));
            }

            StartCoroutine(SlowdownLoop());
        }

        void ToggleFly(float? gravity = null, bool? flyingChange = null)
        {
            float g = gravity ?? (isFlying ? 1f : 0f);

            foreach (var pb in GetComponentsInChildren<PhysicalBehaviour>())
            {
                pb.rigidbody.gravityScale = g;
                pb.InitialGravityScale = g;
            }

            if (flyingChange ?? true)
            {
                isFlying = !isFlying;
            }
        }

        IEnumerator SlowdownLoop()
        {
            while (true)
            {
                if (isFlying)
                {
                    foreach (var pb in GetComponentsInChildren<PhysicalBehaviour>())
                    {
                        pb.rigidbody.velocity *= 0.95f;

                        if (pb.name.Contains("Body") || pb.name.Contains("Head"))
                        {
                            float angle = pb.transform.eulerAngles.z;

                            if (angle > 180f)
                                angle -= 360f;

                            pb.rigidbody.angularVelocity = -angle * 5f;
                        }
                    }
                }
                yield return new WaitForFixedUpdate();
            }
        }
    }

    public class OutlineManager : MonoBehaviour
    {
        [Header("Outline Settings")]
        public float outlineDistance = 0.01f;
        public float jitterStrength = 0.015f;
        public float updateRate = 0.1f;

        [Range(0f, 1f)]
        public float outlineAlpha = 0.35f;

        public int outlineCount = 8;

        private readonly List<OutlinePart> parts = new List<OutlinePart>();

        private float timer;
        private List<SpriteRenderer> sprites;

        void Start()
        {
            sprites = new List<SpriteRenderer>(GetComponentsInChildren<SpriteRenderer>());

            foreach (SpriteRenderer sr in sprites)
            {
                if (!sr.sprite)
                    continue;

                CreateOutline(sr);
            }
        }

        void Update()
        {
            timer += Time.deltaTime;

            if (timer >= updateRate)
            {
                timer = 0f;

                foreach (var p in parts)
                    p.Jitter();

                var col = new Color(UnityEngine.Random.RandomRange(0, 0.25f), UnityEngine.Random.RandomRange(0, 0.25f), UnityEngine.Random.RandomRange(0, 0.25f));

                foreach (var limb in sprites)
                {
                    limb.color = col;
                }
            }

            foreach (var p in parts)
                p.Update();
        }

        void CreateOutline(SpriteRenderer target)
        {
            for (int i = 0; i < outlineCount; i++)
            {
                float angle = (360f / outlineCount) * i * Mathf.Deg2Rad;

                Vector2 dir = new Vector2(
                    Mathf.Cos(angle),
                    Mathf.Sin(angle)
                );

                Vector3 offset = dir * UnityEngine.Random.Range(outlineDistance * 0.4f, outlineDistance);

                GameObject go = new GameObject("Outline_" + i);

                go.transform.SetParent(target.transform);
                go.transform.localScale = Vector3.one;
                go.transform.localRotation = Quaternion.identity;

                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();

                sr.sprite = target.sprite;
                sr.sortingLayerID = target.sortingLayerID;
                sr.sortingOrder = target.sortingOrder - 1;
                sr.material.color = Color.white * 2;

                Color c = Color.white;
                c.a = outlineAlpha;

                sr.color = c;

                parts.Add(new OutlinePart(
                    target.transform,
                    go.transform,
                    target,
                    sr,
                    offset,
                    jitterStrength
                ));
            }
        }
    }

    public class OutlinePart
    {
        Transform target;
        Transform obj;

        SpriteRenderer targetRenderer;
        SpriteRenderer outlineRenderer;

        Vector3 baseOffset;
        Vector3 currentOffset;

        float strength;

        public OutlinePart(
            Transform target,
            Transform obj,
            SpriteRenderer targetRenderer,
            SpriteRenderer outlineRenderer,
            Vector3 offset,
            float strength)
        {
            this.target = target;
            this.obj = obj;

            this.targetRenderer = targetRenderer;
            this.outlineRenderer = outlineRenderer;

            this.baseOffset = offset;
            this.currentOffset = offset;

            this.strength = strength;
        }

        public void Jitter()
        {
            Vector3 random = new Vector3(
                UnityEngine.Random.Range(-strength, strength),
                UnityEngine.Random.Range(-strength, strength),
                0f
            );

            currentOffset = baseOffset + random;

            currentOffset = Vector3.ClampMagnitude(currentOffset, 0.05f);
        }

        public void Update()
        {
            if (!target || !obj)
                return;

            obj.position = target.position + currentOffset;
            obj.rotation = target.rotation;

            if (targetRenderer && outlineRenderer)
            {
                outlineRenderer.sortingLayerID = targetRenderer.sortingLayerID;
                outlineRenderer.sortingOrder = targetRenderer.sortingOrder - 1;
            }
        }
    }

    public class SpiralCursedEnergyUI : MonoBehaviour
    {
        [Header("Energy")]
        public float mage = 100000f;
        public float initalmage = 100000f;

        [Tooltip("Максимум оверчарджа = x2")]
        public float maxMultiplier = 2f;

        public float regen = 100f;

        [Header("Visual")]
        public Color normalColor = Color.white;
        public Color overloadColor = new Color(0.2f, 0.6f, 1f);

        public Material segmentMaterial;

        [Header("Spiral")]
        public int segments = 120;
        public float radius = 0.1f;
        public float spiralStrength = 0.15f;
        public float thickness = 0.05f;

        public float followSpeed = 15f;

        [Header("Loading Animation")]
        public float loadingSpeed = 2f;

        private GameObject uiRoot;
        private Transform head;

        private PersonBehaviour person;
        private LimbBehaviour targetLimb;

        private readonly List<Transform> normalSegments = new List<Transform>();
        private readonly List<Transform> overloadSegments = new List<Transform>();
        private readonly List<MeshRenderer> normalRenderers = new List<MeshRenderer>();
        private readonly List<MeshRenderer> overloadRenderers = new List<MeshRenderer>();

        private bool initialized;
        private float animationTime = 0f;

        void Start()
        {
            person = transform.root.GetComponent<PersonBehaviour>();
            head = transform.root.Find("Head");

            mage = 0;

            StartCoroutine(Init());
            StartCoroutine(Regenerate());
        }

        IEnumerator Init()
        {
            yield return new WaitForEndOfFrame();

            CreateUI();

            initialized = true;
        }

        void CreateUI()
        {
            uiRoot = new GameObject("SpiralCE_UI");
            uiRoot.transform.position = transform.position;

            uiRoot.AddComponent<ExistInDetailView>();

            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)segments;

                GameObject seg = CreateSegment("Normal_" + i, normalColor);

                PositionSpiralSegment(seg.transform, t, false);

                normalSegments.Add(seg.transform);
                normalRenderers.Add(seg.GetComponent<MeshRenderer>());
            }

            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)segments;

                Color rainbowColor = GetRainbowColor(t);

                GameObject seg = CreateSegment("Overload_" + i, rainbowColor);

                PositionSpiralSegment(seg.transform, t, true);

                overloadSegments.Add(seg.transform);
                overloadRenderers.Add(seg.GetComponent<MeshRenderer>());
            }
        }

        Color GetRainbowColor(float t)
        {
            return Color.HSVToRGB(t, 0.8f, 1f);
        }

        GameObject CreateSegment(string name, Color color)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Quad);

            Destroy(obj.GetComponent<Collider>());

            obj.name = name;

            obj.transform.SetParent(uiRoot.transform);

            obj.transform.localScale = new Vector3(thickness, thickness * 0.5f, 1f);

            MeshRenderer renderer = obj.GetComponent<MeshRenderer>();

            if (segmentMaterial != null)
            {
                renderer.material = new Material(segmentMaterial);
            }
            else
            {
                renderer.material = new Material(Shader.Find("Sprites/Default"));
            }

            renderer.material.color = color;

            renderer.sortingOrder = 5000;

            obj.AddComponent<ExistInDetailView>();

            return obj;
        }

        void PositionSpiralSegment(Transform seg, float t, bool overload)
        {
            float angle = t * Mathf.PI * 10f;

            float r = overload
                ? radius * 0.45f + t * spiralStrength
                : radius + t * spiralStrength;

            Vector3 pos = new Vector3(
                Mathf.Cos(angle) * r,
                Mathf.Sin(angle) * r,
                0f
            );

            seg.localPosition = pos;

            float rot = angle * Mathf.Rad2Deg + 90f;

            seg.localRotation = Quaternion.Euler(0f, 0f, rot);
        }

        void Update()
        {
            if (!initialized) return;

            UpdateFollow();
            UpdateVisuals();

            animationTime += Time.deltaTime * loadingSpeed;
        }

        void UpdateFollow()
        {
            targetLimb = GetBestLimb();

            if (targetLimb == null) return;

            Vector3 targetPos =
                targetLimb.transform.position + new Vector3(0f, 0.6f, 0f);

            uiRoot.transform.position = Vector3.Lerp(
                uiRoot.transform.position,
                targetPos,
                Time.deltaTime * followSpeed
            );
        }

        LimbBehaviour GetBestLimb()
        {
            if (person?.Limbs == null) return null;

            for (int i = 0; i < person.Limbs.Length; i++)
            {
                var limb = person.Limbs[i];

                if (!limb.PhysicalBehaviour.isDisintegrated &&
                    !limb.IsDismembered)
                {
                    return limb;
                }
            }

            return null;
        }

        void UpdateVisuals()
        {
            float maxMana = initalmage * maxMultiplier;


            float greenFill = Mathf.Clamp01(mage / initalmage);


            float overloadAmount = Mathf.Max(mage - initalmage, 0f);
            float overloadFill = Mathf.Clamp01(overloadAmount / initalmage);


            for (int i = 0; i < normalSegments.Count; i++)
            {
                float t = i / (float)segments;

                bool visible = t <= greenFill;

                normalSegments[i].gameObject.SetActive(visible);

                if (visible)
                {
                    Color green = new Color(0.75f, 1f, 0.85f, 1f);
                    normalRenderers[i].material.color = green;
                }
            }


            bool showOverload = greenFill >= 1f && overloadAmount > 0f;

            for (int i = 0; i < overloadSegments.Count; i++)
            {
                float t = i / (float)segments;

                bool visible = showOverload && t <= overloadFill;

                overloadSegments[i].gameObject.SetActive(visible);

                if (visible)
                {
                    float hue = Mathf.Repeat(t * 0.5f + Time.time * 0.15f, 1f);

                    Color rainbow = Color.HSVToRGB(hue, 0.7f, 1f);
                    rainbow.a = 0.9f;

                    overloadRenderers[i].material.color = rainbow;
                }
            }


            float totalPercent = mage / maxMana;

            float targetScale = Mathf.Lerp(0.8f, 1.15f, totalPercent);

            uiRoot.transform.localScale = Vector3.Lerp(
                uiRoot.transform.localScale,
                Vector3.one * targetScale,
                Time.deltaTime * 4f
            );


            uiRoot.transform.rotation = Quaternion.Euler(0f, 0f, Time.time * -20f);
        }

        IEnumerator Regenerate()
        {
            while (true)
            {
                yield return new WaitForSeconds(0.1f);

                if (mage < initalmage * maxMultiplier)
                {
                    mage += regen;

                    mage = Mathf.Min(
                        mage,
                        initalmage * maxMultiplier
                    );
                }
            }
        }

        public bool minus(float cost)
        {
            if (mage >= cost)
            {
                mage -= cost;
                return true;
            }

            return false;
        }

        public void AddEnergy(float amount)
        {
            mage += amount;

            mage = Mathf.Clamp(
                mage,
                0f,
                initalmage * maxMultiplier
            );
        }

        void OnDestroy()
        {
            if (uiRoot != null)
            {
                Destroy(uiRoot);
            }
        }
    }

    public class ClockIdk : MonoBehaviour
    {
        public bool haveRotation = true;
        public GameObject MainObj;

        private WearableDamageReceiver wear;
        private LimbBehaviour limb;
        private Rigidbody2D rb;

        void Start()
        {
            if (MainObj == null) return;

            limb = MainObj.GetComponent<LimbBehaviour>();
            rb = GetComponent<Rigidbody2D>();

            wear = gameObject.AddComponent<WearableDamageReceiver>();
            wear.DamagePassthroughRatio = 0;

            if (limb != null)
                wear.WearerLimb = limb;

            if (rb != null)
            {
                rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            }
        }

        void FixedUpdate()
        {
            if (limb == null || rb == null) return;

            if (limb.IsDismembered || limb.PhysicalBehaviour.isDisintegrated)
            {
                haveRotation = false;
            }

            if (haveRotation)
            {
                rb.MoveRotation(MainObj.transform.rotation.eulerAngles.z);
            }
        }
    }

    public class CoroutineManager : MonoBehaviour { }

    public class PoseManager
    {
        public static void Clear(PersonBehaviour Person)
        {
            Person.OverridePoseIndex = -1;
        }

        public static void CreateAndSetPose(
            bool UpRight, float UprightForce, float Speed, float Rigidity, PersonBehaviour Person,
            float AngleHead,
            float AngleUB,
            float AngleMB,
            float AngleLB,
            float AngleUAF,
            float AngleLAF,
            float AngleUA,
            float AngleLA,
            float AngleULF,
            float AngleLLF,
            float AngleFootF,
            float AngleUL,
            float AngleLL,
            float AngleFoot
        )
        {
            var Pose = new RagdollPose();
            Pose.ShouldStandUpright = UpRight;
            Pose.UprightForceMultiplier = UprightForce;
            Pose.AnimationSpeedMultiplier = Speed;
            Pose.ForceMultiplier = 1f;
            Pose.ShouldStumble = false;
            Pose.State = PoseState.Sitting;
            Pose.Rigidity = Rigidity;

            Pose.Angles = new List<RagdollPose.LimbPose>
        {
            new RagdollPose.LimbPose(Person.Limbs[0], AngleHead),
            new RagdollPose.LimbPose(Person.Limbs[1], AngleUB),
            new RagdollPose.LimbPose(Person.Limbs[2], AngleMB),
            new RagdollPose.LimbPose(Person.Limbs[3], AngleLB),
            new RagdollPose.LimbPose(Person.Limbs[4], AngleULF),
            new RagdollPose.LimbPose(Person.Limbs[5], AngleLLF),
            new RagdollPose.LimbPose(Person.Limbs[6], AngleFootF),
            new RagdollPose.LimbPose(Person.Limbs[7], AngleUL),
            new RagdollPose.LimbPose(Person.Limbs[8], AngleLL),
            new RagdollPose.LimbPose(Person.Limbs[9], AngleFoot),
            new RagdollPose.LimbPose(Person.Limbs[10], AngleUAF),
            new RagdollPose.LimbPose(Person.Limbs[11], AngleLAF),
            new RagdollPose.LimbPose(Person.Limbs[12], AngleUA),
            new RagdollPose.LimbPose(Person.Limbs[13], AngleLA)
        };

            Pose.ConstructDictionary();
            Person.Poses.Add(Pose);

            Person.OverridePoseIndex = Person.Poses.Count - 1;
        }
    }

    public abstract class AbilityBase : MonoBehaviour
    {
        public bool Can = false;
        public bool IsPassive = false;

        public void SetCan(bool value)
        {
            if (Can == value) return;

            Can = value;

            if (Can && !IsPassive)
            {
                AbilityBase[] allAbilities = GetComponents<AbilityBase>();
                foreach (var ab in allAbilities)
                {
                    if (ab != this && !ab.IsPassive)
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

    public class AbilityLimbMenu : MonoBehaviour
    {
        [System.Serializable]
        public class Ability
        {
            public string name;
            public Sprite icon;
            public MonoBehaviour component;
            public UnityEvent onSelect;
            public bool isActive = false;
            public bool isPassive = false;
            public int limbIndex = -1;
        }

        [System.Serializable]
        public class Limb
        {
            public string name;
            public Sprite icon;
            public List<Ability> abilities = new List<Ability>();
            public List<Ability> passiveAbilities = new List<Ability>();
            public Ability activeAbility;
        }

        public static Sprite Background = Mod.Background;
        public static Sprite Exit = Mod.Exit;
        public static Sprite ButtonSprite = Mod.Button;

        [Header("Limb Sprites")]
        public Sprite headSprite = Mod.Head;
        public Sprite upperBodySprite = Mod.UpperBody;
        public Sprite middleBodySprite = Mod.MiddleBody;
        public Sprite lowerBodySprite = Mod.LowerBody;
        public Sprite upperLegFrontSprite = Mod.UpperLeg;
        public Sprite lowerLegFrontSprite = Mod.LowerLeg;
        public Sprite footFrontSprite = Mod.Foot;
        public Sprite upperLegSprite = Mod.UpperLeg;
        public Sprite lowerLegSprite = Mod.LowerLeg;
        public Sprite footSprite = Mod.Foot2;
        public Sprite upperArmFrontSprite = Mod.UpperArm;
        public Sprite lowerArmFrontSprite = Mod.LowerArm;
        public Sprite upperArmSprite = Mod.UpperArm;
        public Sprite lowerArmSprite = Mod.LowerArm;

        public Limb[] limbs = new Limb[14];
        public Vector2[] limbButtonPositions;

        public GameObject ui;
        public Transform limbContainer;
        public Transform abilityContainer;
        public TextMeshProUGUI selectedLimbText;

        private int selectedLimbIndex = -1;
        private bool showingPassives = false;
        private Dictionary<int, GameObject> limbIndicators = new Dictionary<int, GameObject>();

        private void Start()
        {
            InitializeLimbs();
            if (limbButtonPositions == null || limbButtonPositions.Length != limbs.Length)
                limbButtonPositions = new Vector2[limbs.Length];

            CreateUI();

            PersonBehaviour person = GetComponent<PersonBehaviour>();

            if (person != null && person.Limbs != null)
            {
                for (int i = 0; i < person.Limbs.Length && i < limbs.Length; i++)
                {
                    int limbIndex = i;
                    var limbPhysical = person.Limbs[i].GetComponent<PhysicalBehaviour>();

                    if (limbPhysical != null)
                    {
                        limbPhysical.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                            "Assign Abilities",
                            "Assign Abilities",
                            "Assign Abilities",
                            () => {
                                OpenUIForLimb(limbIndex);
                            }
                        ));
                    }
                }
            }
        }

        void Update()
        {
            bool isActivationKeyHeld = InputSystem.Down("actmagmaOpen");

            if (isActivationKeyHeld)
            {
                PersonBehaviour person = GetComponent<PersonBehaviour>();

                if (person != null && person.Limbs != null)
                {
                    for (int i = 0; i < person.Limbs.Length && i < limbs.Length; i++)
                    {
                        var limbPhysical = person.Limbs[i].GetComponent<PhysicalBehaviour>();

                        if (limbPhysical != null &&
                            SelectionController.Main.SelectedObjects.Contains(limbPhysical))
                        {
                            OpenUIForLimb(i);
                            break;
                        }
                    }
                }
            }
        }

        public void OpenUIForLimb(int limbIndex)
        {
            ui.SetActive(true);
            showingPassives = false;

            if (limbIndex >= 0 && limbIndex < limbs.Length)
            {
                selectedLimbIndex = limbIndex;
                selectedLimbText.text = $"Selected: {limbs[limbIndex].name}";
                CreateAbilityButtons();
                HighlightSelectedLimb(limbIndex);
            }
        }

        private void InitializeLimbs()
        {
            string[] limbNames = new string[] {
            "Head", "UpperBody", "MiddleBody", "LowerBody",
            "UpperLegFront", "LowerLegFront", "FootFront",
            "UpperLeg", "LowerLeg", "Foot",
            "UpperArmFront", "LowerArmFront", "UpperArm", "LowerArm"
        };

            Sprite[] limbSprites = GetLimbSprites();

            for (int i = 0; i < limbs.Length; i++)
            {
                if (limbs[i] == null)
                    limbs[i] = new Limb();

                limbs[i].name = i < limbNames.Length ? limbNames[i] : "Limb " + (i + 1);
                limbs[i].icon = i < limbSprites.Length ? limbSprites[i] : null;

                if (limbs[i].abilities == null)
                    limbs[i].abilities = new List<Ability>();

                if (limbs[i].passiveAbilities == null)
                    limbs[i].passiveAbilities = new List<Ability>();
            }
        }

        private Sprite[] GetLimbSprites()
        {
            return new Sprite[] {
            headSprite, upperBodySprite, middleBodySprite, lowerBodySprite,
            upperLegFrontSprite, lowerLegFrontSprite, footFrontSprite,
            upperLegSprite, lowerLegSprite, footSprite,
            upperArmFrontSprite, lowerArmFrontSprite, upperArmSprite, lowerArmSprite
        };
        }

        public void AddAbilityToLimb(
            int limbIndex,
            string name,
            Sprite icon,
            MonoBehaviour component,
            bool isPassive = false,
            bool startActive = false)
        {
            if (limbIndex < 0 || limbIndex >= limbs.Length) return;

            if (limbs[limbIndex] == null)
                limbs[limbIndex] = new Limb
                {
                    name = $"Limb {limbIndex + 1}",
                    icon = null,
                    abilities = new List<Ability>(),
                    passiveAbilities = new List<Ability>()
                };

            var newAbility = new Ability
            {
                name = name,
                icon = icon,
                component = component,
                isPassive = isPassive,
                limbIndex = limbIndex,
                isActive = startActive
            };

            if (isPassive)
            {
                limbs[limbIndex].passiveAbilities.Add(newAbility);

                if (component is AbilityBase abilityBase)
                {
                    abilityBase.IsPassive = true;
                    abilityBase.SetCan(startActive);
                }
            }
            else
            {
                limbs[limbIndex].abilities.Add(newAbility);

                if (startActive)
                {
                    EnableAbility(newAbility, limbIndex);
                }
                else
                {
                    if (component is AbilityBase abilityBase)
                        abilityBase.SetCan(false);
                }
            }

            if (selectedLimbIndex == limbIndex && !showingPassives)
                CreateAbilityButtons();

            if (ui != null && ui.activeInHierarchy)
                CreateLimbButtons();
        }

        public void CreateUI()
        {
            if (ui != null)
                Destroy(ui);

            GameObject canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                Debug.LogError("Canvas not found!");
                return;
            }

            ui = new GameObject("AbilityLimbUI");
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);

            RectTransform uiTransform = ui.AddComponent<RectTransform>();
            uiTransform.localScale = Vector3.one;
            uiTransform.sizeDelta = new Vector2(1400, 900f);
            uiTransform.anchoredPosition = Vector2.zero;

            Image backgroundImage = ui.AddComponent<Image>();
            backgroundImage.sprite = Background;
            if (backgroundImage.sprite == null)
                backgroundImage.color = new Color(0f, 0f, 0f, 0.75f);

            GameObject limbPanelObj = new GameObject("LimbPanel");
            limbPanelObj.transform.SetParent(ui.transform);
            RectTransform limbPanelTransform = limbPanelObj.AddComponent<RectTransform>();
            limbPanelTransform.anchorMin = new Vector2(0, 0);
            limbPanelTransform.anchorMax = new Vector2(0.5f, 1);
            limbPanelTransform.offsetMin = new Vector2(20, 100);
            limbPanelTransform.offsetMax = new Vector2(-10, -100);

            GameObject limbContainerObj = new GameObject("LimbContainer");
            limbContainerObj.transform.SetParent(limbPanelObj.transform);
            RectTransform limbContainerTransform = limbContainerObj.AddComponent<RectTransform>();
            limbContainerTransform.anchorMin = Vector2.zero;
            limbContainerTransform.anchorMax = Vector2.one;
            limbContainerTransform.offsetMin = Vector2.zero;
            limbContainerTransform.offsetMax = new Vector2(0, -70);

            limbContainer = limbContainerTransform;

            GameObject passiveButtonObj = new GameObject("PassiveButton");
            passiveButtonObj.transform.SetParent(limbPanelObj.transform);

            RectTransform passiveButtonRect = passiveButtonObj.AddComponent<RectTransform>();
            passiveButtonRect.anchorMin = new Vector2(0, 0);
            passiveButtonRect.anchorMax = new Vector2(1, 0);
            passiveButtonRect.pivot = new Vector2(0.5f, 0);
            passiveButtonRect.anchoredPosition = new Vector2(-50, 515);
            passiveButtonRect.sizeDelta = new Vector2(-500, 50);

            Image passiveButtonImg = passiveButtonObj.AddComponent<Image>();
            passiveButtonImg.sprite = ButtonSprite;
            passiveButtonImg.color = new Color(0.3f, 0.3f, 0.8f, 1f);

            Button passiveBtn = passiveButtonObj.AddComponent<Button>();
            passiveBtn.onClick.AddListener(() =>
            {
                showingPassives = !showingPassives;

                if (showingPassives)
                {
                    ShowAllPassiveAbilities();
                    passiveButtonImg.color = new Color(0.2f, 0.8f, 0.2f, 1f);
                }
                else
                {
                    if (selectedLimbIndex >= 0)
                    {
                        CreateAbilityButtons();
                        HighlightSelectedLimb(selectedLimbIndex);
                    }
                    passiveButtonImg.color = new Color(0.3f, 0.3f, 0.8f, 1f);
                }
            });

            GameObject passiveButtonTextObj = new GameObject("Text");
            passiveButtonTextObj.transform.SetParent(passiveButtonObj.transform);
            var passiveButtonText = passiveButtonTextObj.AddComponent<TMPro.TextMeshProUGUI>();
            passiveButtonText.text = "Show Passives";
            passiveButtonText.fontSize = 18;
            passiveButtonText.color = Color.white;
            passiveButtonText.alignment = TMPro.TextAlignmentOptions.Center;
            passiveButtonText.fontStyle = TMPro.FontStyles.Bold;

            RectTransform passiveButtonTextRect = passiveButtonTextObj.GetComponent<RectTransform>();
            passiveButtonTextRect.anchorMin = Vector2.zero;
            passiveButtonTextRect.anchorMax = Vector2.one;
            passiveButtonTextRect.sizeDelta = Vector2.zero;
            passiveButtonTextRect.anchoredPosition = Vector2.zero;

            Outline passiveButtonOutline = passiveButtonTextObj.AddComponent<Outline>();
            passiveButtonOutline.effectColor = Color.black;
            passiveButtonOutline.effectDistance = new Vector2(2, 2);

            GameObject abilityPanelObj = new GameObject("AbilityPanel");
            abilityPanelObj.transform.SetParent(ui.transform);
            RectTransform abilityPanelTransform = abilityPanelObj.AddComponent<RectTransform>();
            abilityPanelTransform.anchorMin = new Vector2(0.5f, 0);
            abilityPanelTransform.anchorMax = new Vector2(0.933f, 0.85f);
            abilityPanelTransform.offsetMin = new Vector2(10, 100);
            abilityPanelTransform.offsetMax = new Vector2(-20, -100);

            Image abilityPanelBg = abilityPanelObj.AddComponent<Image>();
            abilityPanelBg.color = new Color(0.1f, 0.1f, 0.1f, 0.3f);

            GameObject abilityContainerObj = new GameObject("AbilityContainer");
            abilityContainerObj.transform.SetParent(abilityPanelObj.transform);
            RectTransform abilityContainerTransform = abilityContainerObj.AddComponent<RectTransform>();
            abilityContainerTransform.anchorMin = Vector2.zero;
            abilityContainerTransform.anchorMax = Vector2.one;
            abilityContainerTransform.offsetMin = new Vector2(10, 10);
            abilityContainerTransform.offsetMax = new Vector2(-10, -10);

            GridLayoutGroup abilityGrid = abilityContainerObj.AddComponent<GridLayoutGroup>();
            abilityGrid.cellSize = new Vector2(100, 100);
            abilityGrid.spacing = new Vector2(10, 10);
            abilityGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            abilityGrid.constraintCount = 4;
            abilityGrid.childAlignment = TextAnchor.UpperCenter;
            abilityGrid.padding = new RectOffset(5, 5, 5, 5);

            abilityContainer = abilityContainerTransform;

            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(ui.transform);
            var titleText = titleObj.AddComponent<TMPro.TextMeshProUGUI>();
            titleText.text = "Select Limb / Ability";

            var notificationText = canvas.transform.Find("NotificationArea/Notification/TextMeshPro Text")?.GetComponent<TMPro.TextMeshProUGUI>();
            if (notificationText != null)
                titleText.font = notificationText.font;

            titleText.fontSize = 35;
            titleText.color = Color.white;
            titleText.alignment = TMPro.TextAlignmentOptions.Center;

            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 1);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.pivot = new Vector2(0.5f, 1);
            titleRect.sizeDelta = new Vector2(0, 80);
            titleRect.anchoredPosition = new Vector2(0, -10);

            GameObject closeObj = new GameObject("CloseButton");
            closeObj.transform.SetParent(ui.transform);
            var closeImg = closeObj.AddComponent<Image>();
            closeImg.sprite = Exit;
            if (closeImg.sprite == null)
                closeImg.color = Color.red;

            RectTransform closeRect = closeObj.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1, 1);
            closeRect.anchorMax = new Vector2(1, 1);
            closeRect.pivot = new Vector2(1, 1);
            closeRect.anchoredPosition = new Vector2(-5, -5);
            closeRect.sizeDelta = new Vector2(60, 60);
            closeRect.localScale = Vector3.one * 0.7f;

            Button closeBtn = closeObj.AddComponent<Button>();
            closeBtn.onClick.AddListener(() => ui.SetActive(false));

            GameObject selNameObj = new GameObject("SelectedLimbText");
            selNameObj.transform.SetParent(ui.transform);
            selectedLimbText = selNameObj.AddComponent<TMPro.TextMeshProUGUI>();

            if (notificationText != null)
                selectedLimbText.font = notificationText.font;

            selectedLimbText.fontSize = 28;
            selectedLimbText.color = Color.white;
            selectedLimbText.alignment = TMPro.TextAlignmentOptions.Center;
            selectedLimbText.text = "Select a limb to view abilities";

            RectTransform selNameRect = selNameObj.GetComponent<RectTransform>();
            selNameRect.anchorMin = new Vector2(0, 0);
            selNameRect.anchorMax = new Vector2(1, 0);
            selNameRect.pivot = new Vector2(0.5f, 0f);
            selNameRect.sizeDelta = new Vector2(0, 35);
            selNameRect.anchoredPosition = new Vector2(0, 10);

            CreateLimbButtons();

            ui.SetActive(false);
        }

        private void CreateLimbButtons()
        {
            if (limbContainer == null) return;

            foreach (Transform child in limbContainer)
                Destroy(child.gameObject);

            limbIndicators.Clear();

            Vector3[] limbPositions = new Vector3[14]
            {
                new Vector3(-50, 147.5f, 0),
                new Vector3(-50, 76.9183f, 0),
                new Vector3(-50, 22.3007f, 0),
                new Vector3(-50, -42.0441f, 0),
                new Vector3(0, -100.5712f, 0),
                new Vector3(62, -161.9598f, 0),
                new Vector3(108, -191.4936f, 0),
                new Vector3(-101, -100.5712f, 0),
                new Vector3(-163, -162.3961f, 0),
                new Vector3(-209, -191.4936f, 0),
                new Vector3(2, 94.7552f, 0),
                new Vector3(78, 139.0469f, 0),
                new Vector3(-103, 94.7552f, 0),
                new Vector3(-179, 139.0469f, 0)
            };

            Vector3[] limbScales = new Vector3[14]
            {
                new Vector3(0.3586f, 0.3586f, 0.3586f),
                new Vector3(0.3034f, 0.3034f, 0.3034f),
                new Vector3(0.3034f, 0.3034f, 0.3034f),
                new Vector3(0.4021f, 0.4021f, 0.4021f),
                new Vector3(0.5022f, 0.5022f, 0.5022f),
                new Vector3(0.4446f, 0.4446f, 0.4446f),
                new Vector3(0.2828f, 0.2828f, 0.2828f),
                new Vector3(0.5022f, 0.5022f, 0.5022f),
                new Vector3(0.4446f, 0.4446f, 0.4446f),
                new Vector3(0.2828f, 0.2828f, 0.2828f),
                new Vector3(0.4115f, 0.4115f, 0.4115f),
                new Vector3(0.502f, 0.502f, 0.502f),
                new Vector3(0.4115f, 0.4115f, 0.4115f),
                new Vector3(0.502f, 0.502f, 0.502f)
            };

            Vector3[] limbRotations = new Vector3[14]
            {
            Vector3.zero,
            Vector3.zero,
            Vector3.zero,
            Vector3.zero,
            new Vector3(0, 0, 45f),
            new Vector3(0, 0, 45f),
            new Vector3(0, 0, 45f),
            new Vector3(0, 0, -45f),
            new Vector3(0, 0, -45f),
            new Vector3(0, 0, -45f),
            new Vector3(0, 0, 120f),
            new Vector3(0, 0, 120f),
            new Vector3(0, 0, -120f),
            new Vector3(0, 0, -120f),
            };

            for (int i = 0; i < limbs.Length; i++)
            {
                if (limbs[i] == null) continue;

                int index = i;
                var btnObj = new GameObject(limbs[i].name);
                btnObj.transform.SetParent(limbContainer, false);

                if (i < limbPositions.Length)
                {
                    btnObj.transform.localPosition = limbPositions[i];
                    btnObj.transform.localScale = limbScales[i] * 2;
                    btnObj.transform.localRotation = Quaternion.Euler(limbRotations[i]);
                }

                var img = btnObj.AddComponent<Image>();
                img.sprite = limbs[i].icon;
                if (img.sprite != null)
                {
                    img.color = Color.white;
                    img.preserveAspect = true;
                    img.type = Image.Type.Simple;
                }
                else
                {
                    img.color = Color.gray;
                    img.sprite = ButtonSprite;
                }

                var btn = btnObj.AddComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    showingPassives = false;
                    selectedLimbIndex = index;
                    selectedLimbText.text = $"Selected: {limbs[index].name}";
                    CreateAbilityButtons();
                    HighlightSelectedLimb(index);

                    var passiveButton = limbContainer.parent.Find("PassiveButton");
                    if (passiveButton != null)
                    {
                        var passiveImg = passiveButton.GetComponent<Image>();
                        if (passiveImg != null)
                            passiveImg.color = new Color(0.3f, 0.3f, 0.8f, 1f);
                    }
                });

                CreateAbilityIndicator(btnObj, i);
                btnObj.transform.SetSiblingIndex(i);
            }

            UpdateAllAbilityIndicators();
        }

        private void ShowAllPassiveAbilities()
        {
            if (abilityContainer == null) return;

            foreach (Transform child in abilityContainer)
                Destroy(child.gameObject);

            selectedLimbText.text = "All Passive Abilities";

            for (int i = 0; i < limbContainer.childCount; i++)
            {
                var img = limbContainer.GetChild(i).GetComponent<Image>();
                if (img != null)
                {
                    img.color = Color.white;
                }
            }

            List<Ability> allPassives = new List<Ability>();
            for (int i = 0; i < limbs.Length; i++)
            {
                if (limbs[i]?.passiveAbilities != null)
                {
                    allPassives.AddRange(limbs[i].passiveAbilities);
                }
            }

            if (allPassives.Count == 0)
            {
                GameObject noPassivesObj = new GameObject("NoPassives");
                noPassivesObj.transform.SetParent(abilityContainer, false);

                var text = noPassivesObj.AddComponent<TMPro.TextMeshProUGUI>();
                text.text = "No passive abilities";
                text.fontSize = 20;
                text.color = Color.gray;
                text.alignment = TMPro.TextAlignmentOptions.Center;

                RectTransform textRect = noPassivesObj.GetComponent<RectTransform>();
                textRect.sizeDelta = new Vector2(400, 100);
                return;
            }

            foreach (var ability in allPassives)
            {
                if (ability == null) continue;

                var btnObj = new GameObject(ability.name);
                btnObj.transform.SetParent(abilityContainer, false);

                var img = btnObj.AddComponent<Image>();

                if (ability.icon != null)
                {
                    img.sprite = ability.icon;
                    img.color = Color.white;
                    img.type = Image.Type.Simple;
                    img.preserveAspect = true;
                }
                else
                {
                    img.sprite = ButtonSprite;
                    img.color = Color.cyan;
                }

                if (ability.isActive)
                {
                    img.color = Color.green;
                }
                else
                {
                    img.color = Color.red;
                }

                var btn = btnObj.AddComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    TogglePassiveAbility(ability);
                    ability.onSelect?.Invoke();
                    Debug.Log($"Toggled passive ability: {ability.name} to {ability.isActive}");
                });

                GameObject textObj = new GameObject("Text");
                textObj.transform.SetParent(btnObj.transform);
                var text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
                text.text = ability.name;
                text.fontSize = 10;
                text.color = Color.white;
                text.alignment = TMPro.TextAlignmentOptions.Center;

                RectTransform textRect = textObj.GetComponent<RectTransform>();
                textRect.anchorMin = new Vector2(0, 0);
                textRect.anchorMax = new Vector2(1, 0.3f);
                textRect.sizeDelta = Vector2.zero;
                textRect.anchoredPosition = Vector2.zero;

                Outline textOutline = textObj.AddComponent<Outline>();
                textOutline.effectColor = Color.black;
                textOutline.effectDistance = new Vector2(1, 1);

                GameObject limbTextObj = new GameObject("LimbText");
                limbTextObj.transform.SetParent(btnObj.transform);
                var limbText = limbTextObj.AddComponent<TMPro.TextMeshProUGUI>();
                limbText.text = limbs[ability.limbIndex].name;
                limbText.fontSize = 8;
                limbText.color = Color.yellow;
                limbText.alignment = TMPro.TextAlignmentOptions.Center;

                RectTransform limbTextRect = limbTextObj.GetComponent<RectTransform>();
                limbTextRect.anchorMin = new Vector2(0, 0.7f);
                limbTextRect.anchorMax = new Vector2(1, 1);
                limbTextRect.sizeDelta = Vector2.zero;
                limbTextRect.anchoredPosition = Vector2.zero;

                Outline limbTextOutline = limbTextObj.AddComponent<Outline>();
                limbTextOutline.effectColor = Color.black;
                limbTextOutline.effectDistance = new Vector2(1, 1);
            }
        }

        private void CreateAbilityIndicator(GameObject limbButton, int limbIndex)
        {
            GameObject indicator = new GameObject("AbilityIndicator");
            indicator.transform.SetParent(limbButton.transform);

            RectTransform indicatorRect = indicator.AddComponent<RectTransform>();
            indicatorRect.anchorMin = new Vector2(0.5f, 0);
            indicatorRect.anchorMax = new Vector2(0.5f, 0);
            indicatorRect.pivot = new Vector2(0.5f, 0);
            indicatorRect.anchoredPosition = new Vector2(0, 0);
            indicatorRect.sizeDelta = new Vector2(120, 25);

            Canvas canvas = indicator.AddComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingOrder = 5;

            indicator.AddComponent<CanvasRenderer>();

            Image backgroundImg = indicator.AddComponent<Image>();
            backgroundImg.color = new Color(0, 0, 0, 0.7f);

            GameObject textObj = new GameObject("AbilityText");
            textObj.transform.SetParent(indicator.transform);

            TMPro.TextMeshProUGUI text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
            text.text = "None";
            text.fontSize = 10;
            text.color = Color.white;
            text.alignment = TMPro.TextAlignmentOptions.Center;
            text.fontStyle = TMPro.FontStyles.Bold;

            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            textRect.anchoredPosition = Vector2.zero;

            Outline textOutline = textObj.AddComponent<Outline>();
            textOutline.effectColor = Color.black;
            textOutline.effectDistance = new Vector2(1, 1);

            limbIndicators[limbIndex] = indicator;
        }

        private void UpdateAbilityIndicator(int limbIndex)
        {
            if (!limbIndicators.ContainsKey(limbIndex)) return;

            GameObject indicator = limbIndicators[limbIndex];
            if (indicator == null) return;

            var limb = limbs[limbIndex];
            TMPro.TextMeshProUGUI text = indicator.GetComponentInChildren<TMPro.TextMeshProUGUI>();

            if (text != null)
            {
                if (limb?.activeAbility != null)
                {
                    text.text = limb.activeAbility.name;
                    text.color = Color.green;
                }
                else
                {
                    text.text = "None";
                    text.color = Color.white;
                }
            }
        }

        private void UpdateAllAbilityIndicators()
        {
            for (int i = 0; i < limbs.Length; i++)
            {
                UpdateAbilityIndicator(i);
            }
        }

        private void HighlightSelectedLimb(int selectedIndex)
        {
            for (int i = 0; i < limbContainer.childCount; i++)
            {
                var img = limbContainer.GetChild(i).GetComponent<Image>();
                if (img != null)
                {
                    img.color = (i == selectedIndex) ? Color.yellow : Color.white;
                }
            }
        }

        private void CreateAbilityButtons()
        {
            if (abilityContainer == null) return;

            foreach (Transform child in abilityContainer)
                Destroy(child.gameObject);

            if (selectedLimbIndex == -1 || selectedLimbIndex >= limbs.Length) return;

            var limb = limbs[selectedLimbIndex];
            if (limb?.abilities == null) return;

            if (limb.abilities.Count > 0)
            {
                CreateNoneButton(limb);
            }

            foreach (var ability in limb.abilities)
            {
                if (ability == null) continue;

                var btnObj = new GameObject(ability.name);
                btnObj.transform.SetParent(abilityContainer, false);

                var img = btnObj.AddComponent<Image>();

                if (ability.icon != null)
                {
                    img.sprite = ability.icon;
                    img.color = Color.white;
                    img.type = Image.Type.Simple;
                    img.preserveAspect = true;
                }
                else
                {
                    img.sprite = ButtonSprite;
                    img.color = Color.blue;
                }

                if (ability.isActive || limb.activeAbility == ability)
                {
                    img.color = Color.green;
                }

                var btn = btnObj.AddComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    EnableAbility(ability, selectedLimbIndex);
                    ability.onSelect?.Invoke();
                    Debug.Log($"Activated ability: {ability.name}");
                });

                GameObject textObj = new GameObject("Text");
                textObj.transform.SetParent(btnObj.transform);
                var text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
                text.text = ability.name;
                text.fontSize = 12;
                text.color = Color.white;
                text.alignment = TMPro.TextAlignmentOptions.Center;

                RectTransform textRect = textObj.GetComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.sizeDelta = Vector2.zero;
                textRect.anchoredPosition = Vector2.zero;

                Outline textOutline = textObj.AddComponent<Outline>();
                textOutline.effectColor = Color.black;
                textOutline.effectDistance = new Vector2(1, 1);
            }
        }

        private void CreateNoneButton(Limb limb)
        {
            var noneObj = new GameObject("None");
            noneObj.transform.SetParent(abilityContainer, false);

            var img = noneObj.AddComponent<Image>();
            img.sprite = ButtonSprite;
            img.color = limb.activeAbility == null ? Color.green : Color.gray;

            var btn = noneObj.AddComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                DisableAllAbilitiesOnLimb(selectedLimbIndex);
                Debug.Log($"Disabled all abilities on limb: {limb.name}");
            });

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(noneObj.transform);
            var text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
            text.text = "None";
            text.fontSize = 12;
            text.color = Color.white;
            text.alignment = TMPro.TextAlignmentOptions.Center;

            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            textRect.anchoredPosition = Vector2.zero;

            Outline textOutline = textObj.AddComponent<Outline>();
            textOutline.effectColor = Color.black;
            textOutline.effectDistance = new Vector2(1, 1);

            noneObj.transform.SetSiblingIndex(0);
        }

        public void EnableAbility(Ability ability, int limbIndex)
        {
            if (ability?.component == null) return;

            var limb = limbs[limbIndex];

            foreach (var ab in limb.abilities)
            {
                ab.isActive = false;
                if (ab.component is AbilityBase abilityBase)
                {
                    abilityBase.SetCan(false);
                }
            }

            ability.isActive = true;
            limb.activeAbility = ability;

            if (ability.component is AbilityBase selectedAbility)
            {
                selectedAbility.SetCan(true);
            }

            CreateAbilityButtons();
            UpdateAbilityIndicator(limbIndex);
        }

        public void TogglePassiveAbility(Ability ability)
        {
            if (ability?.component == null) return;

            ability.isActive = !ability.isActive;

            if (ability.component is AbilityBase abilityBase)
            {
                abilityBase.SetCan(ability.isActive);
            }

            if (showingPassives)
            {
                ShowAllPassiveAbilities();
            }
        }

        private void DisableAllAbilitiesOnLimb(int limbIndex)
        {
            if (limbIndex < 0 || limbIndex >= limbs.Length) return;

            var limb = limbs[limbIndex];
            if (limb?.abilities == null) return;

            foreach (var ability in limb.abilities)
            {
                ability.isActive = false;
                if (ability.component is AbilityBase abilityBase)
                {
                    abilityBase.SetCan(false);
                }
            }

            limb.activeAbility = null;

            CreateAbilityButtons();
            UpdateAbilityIndicator(limbIndex);
        }

        private void SetCanProperty(MonoBehaviour comp, bool value)
        {
            if (comp == null) return;

            if (comp is AbilityBase ability)
            {
                ability.SetCan(value);
            }
        }

        public void ShowUI()
        {
            if (ui != null)
            {
                ui.SetActive(true);
                UpdateAllAbilityIndicators();
            }
        }

        void OnDestroy()
        {
            HideUI();
        }

        public void HideUI()
        {
            if (ui != null)
                ui.SetActive(false);
        }

        public Ability GetActiveAbility(int limbIndex)
        {
            if (limbIndex >= 0 && limbIndex < limbs.Length && limbs[limbIndex] != null)
            {
                return limbs[limbIndex].activeAbility;
            }
            return null;
        }

        public bool HasActiveAbility(int limbIndex)
        {
            return GetActiveAbility(limbIndex) != null;
        }

        public List<Ability> GetActivePassiveAbilities(int limbIndex)
        {
            List<Ability> activePassives = new List<Ability>();

            if (limbIndex >= 0 && limbIndex < limbs.Length && limbs[limbIndex] != null)
            {
                foreach (var ability in limbs[limbIndex].passiveAbilities)
                {
                    if (ability.isActive)
                    {
                        activePassives.Add(ability);
                    }
                }
            }

            return activePassives;
        }

        public List<Ability> GetAllActivePassiveAbilities()
        {
            List<Ability> allActivePassives = new List<Ability>();

            for (int i = 0; i < limbs.Length; i++)
            {
                if (limbs[i]?.passiveAbilities != null)
                {
                    foreach (var ability in limbs[i].passiveAbilities)
                    {
                        if (ability.isActive)
                        {
                            allActivePassives.Add(ability);
                        }
                    }
                }
            }

            return allActivePassives;
        }
    }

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

        [Header("Barrage Settings")]
        [Tooltip("Количество рук в секунду (по умолчанию 100)")]
        public float FistsPerSecond = 100f;

        [Tooltip("Максимальное количество рук за один барраж (0 = бесконечно)")]
        public int MaxFistsPerBarrage = 0;

        [Tooltip("Разброс углов выстрела")]
        public float AngleSpread = 20f;

        [Tooltip("Разброс позиции спавна")]
        public float SpawnSpread = 0.5f;

        [Tooltip("Клавиша активации")]
        public KeyCode ActivationKey = KeyCode.H;

        [Tooltip("Скрывать руки во время барража")]
        public bool HideArmsDuringBarrage = true;

        [Tooltip("Время жизни кулака")]
        public float FistLifetime = 0.1f;

        [Tooltip("Гравитация кулаков")]
        public float FistGravityScale = 0.3f;

        private List<GameObject> activeFists = new List<GameObject>();
        private Dictionary<Renderer, bool> savedRendererStates = new Dictionary<Renderer, bool>();
        private int currentFistCount = 0;
        private Coroutine hideArmsCoroutine = null;

        private void Start()
        {
            person = transform.root.GetComponent<PersonBehaviour>();
            physical = GetComponent<PhysicalBehaviour>();
            timestopmove = GetComponent<SlowIgnore>() != null;

            if (person == null)
            {
                Debug.LogError("BarragePower: PersonBehaviour не найден!");
                enabled = false;
            }
        }

        private void Update()
        {
            if (person == null) return;

            var limb = GetComponent<LimbBehaviour>();
            if (limb == null) return;

            Force = Mathf.Clamp(Damage / 10f * 2f * transform.lossyScale.magnitude, 20f, 100f);

            activeFists.RemoveAll(f => f == null);

            if (doingitrn)
            {
                foreach (var l in person.Limbs)
                {
                    if (l != null && l.GetComponent<Rigidbody2D>() != null)
                        l.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                }

                if (MaxFistsPerBarrage > 0 && currentFistCount >= MaxFistsPerBarrage)
                {
                    StopBarrage();
                    return;
                }

                if ((punchTimer -= Time.deltaTime) <= 0f)
                {
                    ShootInArc(currentAngle);
                    currentAngle = (currentAngle + 15f > 90f) ? -90f : currentAngle + 15f;

                    punchTimer = FistsPerSecond > 0 ? 1f / FistsPerSecond : 0.01f;
                    currentFistCount++;
                }
            }

            if (limb.IsConsideredAlive && Input.GetKey(ActivationKey) &&
                SelectionController.Main?.SelectedObjects.Contains(physical) == true)
            {
                if (!doingitrn)
                {
                    StartBarrage();
                }
            }
            else
            {
                if (doingitrn)
                {
                    StopBarrage();
                }
            }
        }

        private void StartBarrage()
        {
            doingitrn = true;
            currentFistCount = 0;

            if (HideArmsDuringBarrage)
            {
                if (hideArmsCoroutine != null)
                    StopCoroutine(hideArmsCoroutine);
                hideArmsCoroutine = StartCoroutine(HideArms());
            }
        }

        private void StopBarrage()
        {
            if (HideArmsDuringBarrage)
                ForceShowArms();

            doingitrn = false;
            currentFistCount = 0;
        }

        private void SetArmVisibility(LimbBehaviour l, bool visible)
        {
            if (l == null) return;

            foreach (var renderer in l.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer == null) continue;

                if (visible)
                {
                    if (savedRendererStates.TryGetValue(renderer, out bool savedState))
                        renderer.enabled = savedState;
                }
                else
                {
                    savedRendererStates[renderer] = renderer.enabled;
                    renderer.enabled = false;
                }
            }
        }

        private IEnumerator HideArms()
        {
            savedRendererStates.Clear();

            foreach (var l in person.Limbs)
            {
                if (l != null && l.name.Contains("Arm"))
                    SetArmVisibility(l, false);
            }

            while (doingitrn)
                yield return null;

            ForceShowArms();
        }

        private void ForceShowArms()
        {
            if (person == null || person.Limbs == null) return;

            foreach (var l in person.Limbs)
            {
                if (l != null && l.name.Contains("Arm"))
                {
                    foreach (var renderer in l.GetComponentsInChildren<Renderer>(true))
                    {
                        if (renderer != null)
                            renderer.enabled = true;
                    }
                }
            }

            savedRendererStates.Clear();

            if (hideArmsCoroutine != null)
            {
                StopCoroutine(hideArmsCoroutine);
                hideArmsCoroutine = null;
            }
        }

        private void ShootInArc(float angle)
        {
            if (person == null || person.Limbs == null || person.Limbs.Length < 14) return;

            var leftArm = person.Limbs.Length > 11 ? person.Limbs[11] : null;
            var rightArm = person.Limbs.Length > 13 ? person.Limbs[13] : null;

            if (leftArm == null || rightArm == null) return;

            var src = UnityEngine.Random.value < 0.5f ? leftArm : rightArm;

            var spawnable = ModAPI.FindSpawnable("Brick");
            if (spawnable == null || spawnable.Prefab == null) return;

            var fist = Instantiate(spawnable.Prefab, transform.root);
            var scale = src.transform.localScale;
            bool flipped = transform.localScale.x < 0 || transform.root.localScale.x < 0;
            scale.x *= flipped ? -1 : 1;
            fist.transform.localScale = scale;

            var srcR = src.GetComponent<SpriteRenderer>();
            var fistR = fist.GetComponent<SpriteRenderer>();
            if (srcR != null && fistR != null)
                fistR.sprite = srcR.sprite;

            Utils.FixColliders(fist);

            var rb = fist.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                Destroy(fist);
                return;
            }

            rb.gravityScale = FistGravityScale;

            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * SpawnSpread;
            Vector2 spawnPosition = (Vector2)transform.position + randomOffset;

            Vector2 targetPoint = (Vector2)(transform.position + (flipped ? -transform.right : transform.right) * 1.6f);
            Vector2 baseDirection = (targetPoint - spawnPosition).normalized;

            Vector2 startDirection = Quaternion.Euler(0, 0, UnityEngine.Random.Range(-AngleSpread, AngleSpread)) * baseDirection;

            rb.velocity = startDirection * Force * scale.magnitude * (gameObject.name == "Ball Breaker" ? 1f : 0.6f);
            fist.transform.position = spawnPosition;

            float rotAngle = Mathf.Atan2(startDirection.y, startDirection.x) * Mathf.Rad2Deg;
            fist.transform.rotation = Quaternion.Euler(0f, 0f, rotAngle + 90f);

            rb.mass = 0.01f / (rb.mass * Force);

            var fistPhysical = fist.GetComponent<PhysicalBehaviour>();
            if (fistPhysical != null)
            {
                fistPhysical.TrueInitialMass = 0.1f;
                fistPhysical.SpawnSpawnParticles = false;
            }

            SetupNoCollisions(fist, person);

            if (personUser != null)
                SetupNoCollisions(fist, personUser);

            foreach (var otherFist in activeFists)
            {
                if (otherFist == null) continue;
                AddNoCollisionBetween(fist, otherFist);
            }
            activeFists.Add(fist);

            var punch = fist.AddComponent<PunchForBarrage>();
            punch.Damage = Damage * 20f;
            punch.user = gameObject;
            punch.TargetPoint = targetPoint;
            punch.Tusk = person.gameObject.name == "Task Act 4";
            punch.Flipped = flipped;

            if (timestopmove) fist.AddComponent<SlowIgnore>();

            Destroy(fist, FistLifetime);
        }

        private void SetupNoCollisions(GameObject fist, PersonBehaviour targetPerson)
        {
            if (fist == null || targetPerson == null || targetPerson.Limbs == null) return;

            foreach (var limb in targetPerson.Limbs)
            {
                if (limb == null) continue;

                var noCollide = fist.AddComponent<NoCollide>();
                noCollide.NoCollideSetA = limb.GetComponentsInChildren<Collider2D>();
                noCollide.NoCollideSetB = fist.GetComponentsInChildren<Collider2D>();
            }
        }

        private void AddNoCollisionBetween(GameObject obj1, GameObject obj2)
        {
            if (obj1 == null || obj2 == null) return;

            var noCollide = obj1.AddComponent<NoCollide>();
            noCollide.NoCollideSetA = obj2.GetComponentsInChildren<Collider2D>();
            noCollide.NoCollideSetB = obj1.GetComponentsInChildren<Collider2D>();
        }

        private void OnDestroy()
        {
            if (hideArmsCoroutine != null)
            {
                StopCoroutine(hideArmsCoroutine);
                ForceShowArms();
            }

            foreach (var fist in activeFists)
            {
                if (fist != null)
                    Destroy(fist);
            }
            activeFists.Clear();
        }

        public void SetFistsPerSecond(float value)
        {
            FistsPerSecond = Mathf.Max(1f, value);
        }

        public void SetMaxFists(int value)
        {
            MaxFistsPerBarrage = Mathf.Max(0, value);
        }

        public void ForceStopBarrage()
        {
            StopBarrage();
        }

        public void ForceStartBarrage()
        {
            if (!doingitrn)
                StartBarrage();
        }

        public int GetCurrentFistCount()
        {
            return currentFistCount;
        }

        public bool IsBarraging()
        {
            return doingitrn;
        }

        public int GetActiveFistsCount()
        {
            activeFists.RemoveAll(f => f == null);
            return activeFists.Count;
        }
    }

    public class PunchForBarrage : MonoBehaviour
    {
        public float Damage;
        public GameObject user;
        public Vector2 TargetPoint;
        public Texture2D Texture = Mod.BarrageTexture;
        public bool Tusk = false;
        public bool Flipped = false;

        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private float lifeTime = 0.1f;
        private float currentTime = 0f;
        private TrailRenderer trail;
        private GameObject trailEffect;

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.gravityScale = 0f;

            spriteRenderer = GetComponent<SpriteRenderer>();

            trail = gameObject.AddComponent<TrailRenderer>();
            trail.startWidth = 0.1f;
            trail.endWidth = 0f;
            trail.time = 0.2f;

            Material material = new Material(Shader.Find("Sprites/Default"));
            material.mainTexture = Texture;
            trail.material = material;

            trail.startColor = Color.white;
            trail.endColor = new Color(1f, 1f, 1f, 0f);
        }

        private void FixedUpdate()
        {
            if (rb == null || TargetPoint == Vector2.zero) return;

            currentTime += Time.fixedDeltaTime;

            float normalizedTime = currentTime / lifeTime;
            float alpha;

            if (normalizedTime < 0.5f)
                alpha = Mathf.Lerp(1f, 0f, normalizedTime / 0.5f);
            else
                alpha = Mathf.Lerp(0f, 1f, (normalizedTime - 0.5f) / 0.5f);

            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = alpha;
                spriteRenderer.color = color;

                if (trail != null)
                    trail.startColor = color;
            }

            Vector2 toTarget = (TargetPoint - (Vector2)transform.position).normalized;
            rb.velocity = Vector2.Lerp(rb.velocity, toTarget * rb.velocity.magnitude, 0.04f);

            if (rb.velocity.magnitude > 0.1f)
            {
                float angle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            GameObject other = collision.gameObject;
            if (other.layer != 9) return;

            if (other.TryGetComponent(out Rigidbody2D otherRb))
                otherRb.velocity *= 0.25f;

            if (other.TryGetComponent(out LimbBehaviour limb))
            {
                float damage = Damage;

                limb.PhysicalBehaviour.BroadcastMessage("Damage", damage, SendMessageOptions.DontRequireReceiver);

                if (limb.SkinMaterialHandler != null)
                    limb.SkinMaterialHandler.AddDamagePoint(DamageType.Burn, collision.GetContact(0).point, damage / 25f);

                if (limb.InitialHealth <= damage && !limb.IsConsideredAlive)
                    limb.BreakBone();

                if (limb.transform.root.TryGetComponent(out PersonBehaviour p))
                {
                    foreach (var l in p.Limbs)
                    {
                        if (l != null && l.TryGetComponent(out Rigidbody2D lrb))
                            lrb.velocity *= 0.25f;
                    }
                }
            }

            if (Mod.HitEffect != null)
            {
                GameObject effect = Instantiate(Mod.HitEffect, collision.GetContact(0).point, Quaternion.identity);
                effect.transform.localScale = Vector3.one * 0.2f;

                var ps = effect.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    var main = ps.main;
                    main.simulationSpeed *= 4;
                }
            }

            if (other.TryGetComponent(out DestroyableBehaviour d))
                d.Break();

            if (CameraShakeBehaviour.main && rb != null)
                CameraShakeBehaviour.main.Shake(rb.velocity.magnitude * 0.4f, transform.position);

            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (trailEffect != null)
                Destroy(trailEffect);
        }
    }

    public class PowerfulHandSmashCont : MonoBehaviour
    {
        private PowerfulHandSmash[] handSmashes = new PowerfulHandSmash[4];
        public float maxDamage = 10f;
        public float defaultDamage = 1f;

        void Start()
        {
            var limbs = new Transform[] {
                    transform.root.Find("FrontArm/LowerArmFront"),
                    transform.root.Find("BackArm/LowerArm"),
                    transform.root.Find("FrontLeg/FootFront"),
                    transform.root.Find("BackLeg/Foot")
                };

            var legParents = new Transform[] {
                    transform.root.Find("FrontLeg/LowerLegFront"),
                    transform.root.Find("BackLeg/LowerLeg")
                };

            defaultDamage = maxDamage;

            for (int i = 0; i < 4; i++)
            {
                if (limbs[i] != null)
                {
                    handSmashes[i] = limbs[i].GetComponent<PowerfulHandSmash>() ??
                                     limbs[i].gameObject.AddComponent<PowerfulHandSmash>();

                    if (i < 2)
                    {
                        limbs[i].gameObject.AddComponent<PickUpItems>();
                    }
                    else
                    {
                        handSmashes[i].isLeg = true;
                        Transform legParent = legParents[i - 2];
                        if (legParent != null && legParent.TryGetComponent(out PhysicalBehaviour pb))
                            handSmashes[i].legParentPhysical = pb;
                    }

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

        public void MultiplyDamage(float multiplier)
        {
            foreach (var h in handSmashes)
                if (h != null) h.damageMultiplier *= multiplier;
        }

        public void SetDamageMultiplier(float value)
        {
            maxDamage = value;
            defaultDamage = value;
            foreach (var h in handSmashes)
                if (h != null) h.damageMultiplier = value;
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

        [Header("Health Force Settings")]
        public float lowHealthBoost = 6f;
        public float handSlowMultiplier = 0.35f;

        public bool isLeg = false;
        public PhysicalBehaviour legParentPhysical = null;

        [Header("Hit Effect")]
        public GameObject hitEffectPrefab = Mod.HitEffect;
        public ParticleSystem.MainModule particleSettings;

        [Header("Chain Damage")]
        [Tooltip("Максимальное расстояние (в единицах Unity) для передачи урона следующей конечности")]
        public float chainRange = 0.6f;

        [Tooltip("Какая доля урона передаётся следующей конечности (0–1)")]
        [Range(0f, 1f)]
        public float chainDamageFalloff = 0.45f;

        [Tooltip("Сколько раз урон может «прыгнуть» по цепочке (1 = только одна следующая часть)")]
        public int chainMaxBounces = 2;

        private Rigidbody2D rb;
        private GripBehaviour grip;
        private PowerfulHandSmash lastAppliedSmash;
        private PhysicalBehaviour parentPhysical;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            grip = GetComponent<GripBehaviour>();
            parentPhysical = GetComponentInParent<PhysicalBehaviour>();
        }

        private bool IsSelected()
        {
            var selected = SelectionController.Main.SelectedObjects;

            if (TryGetComponent(out PhysicalBehaviour selfPb) && selected.Contains(selfPb))
                return true;

            if (isLeg && legParentPhysical != null && selected.Contains(legParentPhysical))
                return true;

            return false;
        }

        void Update()
        {
            if (grip == null || isLeg) return;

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
                gripPower.chainRange = chainRange;
                gripPower.chainDamageFalloff = chainDamageFalloff;
                gripPower.chainMaxBounces = chainMaxBounces;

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
            if (!isPowerEnabled || rb == null || collision.relativeVelocity.magnitude < minVelocity)
                return;

            if (!IsSelected())
                return;

            if (!isLeg && TryGetComponent(out PickUpItems pickUp) && pickUp.isHolding)
                return;

            ApplySmashEffect(collision, collision.relativeVelocity.magnitude);
        }

        private void ApplySmashEffect(Collision2D collision, float impactForce)
        {
            Vector2 hitPoint = collision.GetContact(0).point;

            float finalForce = 0f;

            LimbBehaviour limb = collision.gameObject.GetComponent<LimbBehaviour>();

            float totalForce = impactForce * 100f;

            float healthMultiplier = 1f;
            if (limb != null)
            {
                float damage = impactForce * damageMultiplier;
                float maxHealth = Mathf.Max(limb.InitialHealth, 1f);
                float damagePercent = damage / maxHealth;

                healthMultiplier = Mathf.Clamp(damagePercent, 0.05f, lowHealthBoost);
                healthMultiplier = Mathf.Pow(healthMultiplier, 0.75f);
            }

            totalForce *= healthMultiplier;

            if (collision.rigidbody != null)
            {
                float normalizedForce = Mathf.Clamp01(totalForce / maxForce);
                float massIgnoreFactor = Mathf.Pow(normalizedForce, 0.3f);

                float forceWithMass = totalForce / 300f;
                float forceWithoutMass = totalForce / 10f;

                finalForce = Mathf.Lerp(forceWithMass, forceWithoutMass, massIgnoreFactor);

                Vector2 direction = rb.velocity.normalized;

                collision.rigidbody.AddForceAtPosition(
                    direction * finalForce,
                    hitPoint,
                    ForceMode2D.Impulse
                );

                Vector2 oldVelocity = rb.velocity;
                float slowdown = Mathf.Clamp01(finalForce / 250f);
                rb.velocity = Vector2.Lerp(oldVelocity, oldVelocity * handSlowMultiplier, slowdown);
                rb.AddForce(-direction * (finalForce * 0.01f), ForceMode2D.Impulse);
            }

            CameraShakeBehaviour.main?.Shake(finalForce * 5f, hitPoint);

            collision.transform.SendMessage("Break", SendMessageOptions.DontRequireReceiver);

            CreateHitEffect(hitPoint, finalForce);

            float baseDamage = impactForce * damageMultiplier;
            HandleLimbDamage(collision, hitPoint, impactForce, finalForce);

            collision.gameObject.GetComponent<DestroyableBehaviour>()?.Break();

            if (limb != null && chainMaxBounces > 0 && chainDamageFalloff > 0f)
            {
                HashSet<LimbBehaviour> visited = new HashSet<LimbBehaviour>();
                visited.Add(limb);
                PropagateChainDamage(limb, baseDamage, hitPoint, 1, visited);
            }
        }

        private void PropagateChainDamage(
            LimbBehaviour sourceLimb,
            float incomingDamage,
            Vector2 originPoint,
            int bounce,
            HashSet<LimbBehaviour> visited)
        {
            if (bounce > chainMaxBounces) return;

            float chainDamage = incomingDamage * chainDamageFalloff;
            if (chainDamage < 0.01f) return;

            LimbBehaviour nearest = null;
            float nearestDistSq = chainRange * chainRange;

            foreach (LimbBehaviour connected in sourceLimb.ConnectedLimbs)
            {
                if (connected == null) continue;
                if (visited.Contains(connected)) continue;

                float distSq = ((Vector2)connected.transform.position - originPoint).sqrMagnitude;
                if (distSq < nearestDistSq)
                {
                    nearestDistSq = distSq;
                    nearest = connected;
                }
            }

            if (nearest == null) return;

            visited.Add(nearest);

            Vector2 chainHitPoint = nearest.transform.position;

            ApplyChainLimbDamage(nearest, chainHitPoint, chainDamage, bounce);

            PropagateChainDamage(nearest, chainDamage, chainHitPoint, bounce + 1, visited);
        }

        private void ApplyChainLimbDamage(LimbBehaviour limb, Vector2 hitPoint, float damage, int bounce)
        {
            if (limb == null) return;

            Rigidbody2D targetRb = limb.GetComponent<Rigidbody2D>();
            if (targetRb != null)
            {
                Vector2 dir = ((Vector2)limb.transform.position - hitPoint).normalized;
                float chainForce = damage * 5f / Mathf.Pow(1.5f, bounce);
                targetRb.AddForce(dir * chainForce, ForceMode2D.Impulse);
            }

            limb.PhysicalBehaviour.BroadcastMessage(
                "Damage",
                damage,
                SendMessageOptions.DontRequireReceiver
            );

            if (limb.SkinMaterialHandler != null)
            {
                limb.SkinMaterialHandler.AddDamagePoint(
                    DamageType.Blunt,
                    hitPoint,
                    damage
                );
            }

            if (limb.Person != null)
                limb.Person.ShockLevel = Mathf.Min(limb.Person.ShockLevel + 0.05f * damage, 1f);

            if (!limb.ImmuneToDamage)
            {
                if (Slice && limb.InitialHealth <= damage)
                {
                    limb.Slice();
                }
                else if (Crush && limb.InitialHealth <= damage)
                {
                    if (limb.ImmuneToDamage)
                    {
                        limb.ImmuneToDamage = false;
                        limb.Crush();
                        limb.ImmuneToDamage = true;
                    }
                    else
                    {
                        limb.Crush();
                    }
                }
                else if (limb.InitialHealth * 0.5f <= damage)
                {
                    limb.BreakBone();
                }
            }
        }

        private void HandleLimbDamage(Collision2D collision, Vector2 hitPoint, float impactForce, float finalForce)
        {
            if (!collision.gameObject.TryGetComponent(out LimbBehaviour limb))
                return;

            float damage = impactForce * damageMultiplier;

            limb.PhysicalBehaviour.BroadcastMessage(
                "Damage",
                damage,
                SendMessageOptions.DontRequireReceiver
            );

            if (limb.SkinMaterialHandler != null)
            {
                limb.SkinMaterialHandler.AddDamagePoint(
                    DamageType.Burn,
                    hitPoint,
                    damage
                );
            }

            if (Slice && limb.InitialHealth <= damage)
            {
                limb.Slice();
                limb.PhysicalBehaviour.BroadcastMessage(
                    "Slice",
                    SendMessageOptions.DontRequireReceiver
                );
            }
            else if (Crush && limb.InitialHealth <= damage)
            {
                if (limb.ImmuneToDamage)
                {
                    limb.ImmuneToDamage = false;
                    limb.Crush();
                    limb.ImmuneToDamage = true;
                }
                else
                {
                    limb.Crush();
                }
            }
        }

        private void CreateHitEffect(Vector2 position, float impactForce)
        {
            if (hitEffectPrefab == null) return;

            float scale = Mathf.Clamp(impactForce / 5f, 0.05f, 0.35f);

            GameObject effect = Instantiate(
                hitEffectPrefab,
                position,
                Quaternion.identity
            );
            effect.transform.localScale = Vector3.one * scale;

            var ps = effect.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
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

    public class SlowTime : MonoBehaviour
    {
        public float targetSlowFactor = 0.1f;
        public float effectRadius = 99999999f;
        public float velocityThreshold = 0.5f;

        private bool isTimeSlowed = false;
        private static List<SlowTime> activeStack = new List<SlowTime>();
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

        private Dictionary<Rigidbody2D, float> appliedFactors = new Dictionary<Rigidbody2D, float>();

        private struct LimbStats
        {
            public float Health, InitialHealth, BreakingThreshold, BaseStrength, Vitality;
        }


        public void Activate(float slowFactor)
        {
            targetSlowFactor = Mathf.Clamp(slowFactor, 0f, 1f);

            if (isTimeSlowed)
            {
                globalSlowFactor = targetSlowFactor;
                for (int i = 0; i < activeStack.Count; i++)
                    if (activeStack[i] == this) { activeStack[i] = this; break; }
                RecalcActive();
                return;
            }

            isTimeSlowed = true;
            if (!activeStack.Contains(this))
                activeStack.Add(this);

            RecalcActive();
        }

        public void Deactivate()
        {
            if (!isTimeSlowed) return;
            isTimeSlowed = false;
            activeStack.Remove(this);

            if (activeSlowTime == this)
            {
                ApplySpeedBoost();
                activeSlowTime = null;
                globalSlowFactor = 1f;
                RecalcActive();
            }
        }


        public void UpdateFactor(float newFactor)
        {
            targetSlowFactor = Mathf.Clamp(newFactor, 0f, 1f);
            if (!isTimeSlowed) return;
            RecalcActive();
        }

        private static void RecalcActive()
        {
            if (activeStack.Count == 0)
            {
                activeSlowTime = null;
                globalSlowFactor = 1f;
                return;
            }

            SlowTime strongest = null;
            float minFactor = float.MaxValue;
            foreach (var st in activeStack)
            {
                if (st.isTimeSlowed && st.targetSlowFactor < minFactor)
                {
                    minFactor = st.targetSlowFactor;
                    strongest = st;
                }
            }

            if (strongest == null) return;

            if (strongest == activeSlowTime)
            {
                activeSlowTime.UpdateParticleFactor();
                return;
            }

            if (activeSlowTime != null && activeSlowTime != strongest)
            {
                activeSlowTime.ApplySpeedBoost();
            }

            activeSlowTime = strongest;
            globalSlowFactor = strongest.targetSlowFactor;
            strongest.ApplyTimeSlow();
        }


        void Update()
        {
            if (!isTimeSlowed || activeSlowTime != this) return;

            foreach (var col in Physics2D.OverlapCircleAll(transform.position, effectRadius))
                ProcessCollider(col);

            foreach (var ps in FindObjectsOfType<ParticleSystem>())
            {
                if (originalParticleSpeeds.ContainsKey(ps)) continue;
                if (IsParticleIgnored(ps)) continue;
                var m = ps.main;
                originalParticleSpeeds[ps] = m.simulationSpeed;
                m.simulationSpeed *= targetSlowFactor;
            }

            if (targetSlowFactor == 0f)
            {
                foreach (var rb in affectedRigidbodies)
                {
                    if (rb == null) continue;
                    float spd = rb.velocity.magnitude;
                    float ang = Mathf.Abs(rb.angularVelocity);

                    if (spd >= velocityThreshold || ang >= velocityThreshold)
                    {
                        if (!switchedToPeakTracking.Contains(rb))
                        {
                            switchedToPeakTracking.Add(rb);
                            peakVelocities[rb] = rb.velocity;
                            peakAngularVelocities[rb] = rb.angularVelocity;
                        }
                        else
                        {
                            if (peakVelocities.TryGetValue(rb, out var pv) && spd > pv.magnitude)
                                peakVelocities[rb] = rb.velocity;
                            if (peakAngularVelocities.TryGetValue(rb, out var pa) && ang > Mathf.Abs(pa))
                                peakAngularVelocities[rb] = rb.angularVelocity;
                        }
                    }

                    rb.velocity *= 0.93f;
                    rb.angularVelocity *= 0.93f;
                }
            }
        }


        private void ApplyTimeSlow()
        {
            affectedRigidbodies.Clear();
            originalGravityScales.Clear();
            originalLimbStats.Clear();
            originalParticleSpeeds.Clear();
            storedVelocities.Clear();
            storedAngularVelocities.Clear();
            peakVelocities.Clear();
            peakAngularVelocities.Clear();
            switchedToPeakTracking.Clear();
            appliedFactors.Clear();

            foreach (var col in Physics2D.OverlapCircleAll(transform.position, effectRadius))
                ProcessCollider(col);

            foreach (var ps in FindObjectsOfType<ParticleSystem>())
            {
                if (originalParticleSpeeds.ContainsKey(ps)) continue;
                if (IsParticleIgnored(ps)) continue;
                originalParticleSpeeds[ps] = ps.main.simulationSpeed;
                var m = ps.main;
                m.simulationSpeed = originalParticleSpeeds[ps] * targetSlowFactor;
            }
        }

        private void ProcessCollider(Collider2D col)
        {
            Rigidbody2D rb = col.attachedRigidbody;
            if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic) return;
            if (affectedRigidbodies.Contains(rb)) return;

            SlowIgnore ignore = col.GetComponent<SlowIgnore>()
                             ?? rb.GetComponent<SlowIgnore>()
                             ?? col.transform.root.GetComponent<SlowIgnore>();

            if (ignore != null && ignore.ShouldIgnore(targetSlowFactor)) return;

            float effectiveFactor = targetSlowFactor;

            affectedRigidbodies.Add(rb);
            appliedFactors[rb] = effectiveFactor;
            storedVelocities[rb] = rb.velocity;
            storedAngularVelocities[rb] = rb.angularVelocity;
            rb.velocity *= effectiveFactor;
            rb.angularVelocity *= effectiveFactor;

            PhysicalBehaviour pb = col.GetComponent<PhysicalBehaviour>();
            if (pb != null && !originalGravityScales.ContainsKey(pb))
            {
                originalGravityScales[pb] = pb.rigidbody.gravityScale;
                pb.rigidbody.gravityScale *= (effectiveFactor <= 0f ? 0f : effectiveFactor);
            }

            LimbBehaviour limb = col.GetComponent<LimbBehaviour>();
            if (limb != null && !originalLimbStats.ContainsKey(limb))
            {
                originalLimbStats[limb] = new LimbStats
                {
                    Health = limb.Health,
                    InitialHealth = limb.InitialHealth,
                    BreakingThreshold = limb.BreakingThreshold,
                    BaseStrength = limb.BaseStrength,
                    Vitality = limb.Vitality
                };
                if (effectiveFactor > 0f)
                {
                    limb.Health *= effectiveFactor;
                    limb.InitialHealth *= effectiveFactor;
                    limb.BreakingThreshold *= effectiveFactor;
                    limb.BaseStrength *= effectiveFactor;
                }
                else
                {
                    limb.BaseStrength = 0f;
                    limb.Vitality = 0f;
                }
            }
        }

        private void ApplySpeedBoost()
        {
            if (targetSlowFactor == 0f)
            {
                foreach (var rb in affectedRigidbodies)
                {
                    if (rb == null) continue;
                    if (peakVelocities.TryGetValue(rb, out var pv)) rb.velocity = pv;
                    else if (storedVelocities.TryGetValue(rb, out var sv)) rb.velocity = sv;
                    if (peakAngularVelocities.TryGetValue(rb, out var pa)) rb.angularVelocity = pa;
                    else if (storedAngularVelocities.TryGetValue(rb, out var sa)) rb.angularVelocity = sa;
                }
            }
            else
            {
                foreach (var rb in affectedRigidbodies)
                {
                    if (rb == null) continue;
                    if (!appliedFactors.TryGetValue(rb, out float eff)) eff = targetSlowFactor;
                    float boost = (1f / eff - 1f) / 3f + 1f;
                    rb.velocity *= boost;
                    rb.angularVelocity *= boost;
                }
            }

            foreach (var kvp in originalGravityScales)
                if (kvp.Key != null && kvp.Key.rigidbody != null)
                    kvp.Key.rigidbody.gravityScale = kvp.Value;

            foreach (var kvp in originalLimbStats)
            {
                if (kvp.Key == null) continue;
                kvp.Key.Health = kvp.Value.Health;
                kvp.Key.InitialHealth = kvp.Value.InitialHealth;
                kvp.Key.BreakingThreshold = kvp.Value.BreakingThreshold;
                kvp.Key.BaseStrength = kvp.Value.BaseStrength;
                kvp.Key.Vitality = kvp.Value.Vitality;
            }

            foreach (var kvp in originalParticleSpeeds)
                if (kvp.Key != null) { var m = kvp.Key.main; m.simulationSpeed = kvp.Value; }

            affectedRigidbodies.Clear();
            originalGravityScales.Clear();
            originalLimbStats.Clear();
            originalParticleSpeeds.Clear();
            storedVelocities.Clear();
            storedAngularVelocities.Clear();
            peakVelocities.Clear();
            peakAngularVelocities.Clear();
            switchedToPeakTracking.Clear();
            appliedFactors.Clear();
        }

        private void UpdateParticleFactor()
        {
            foreach (var kvp in originalParticleSpeeds)
            {
                if (kvp.Key == null) continue;
                var m = kvp.Key.main;
                m.simulationSpeed = kvp.Value * targetSlowFactor;
            }
        }

        private bool IsParticleIgnored(ParticleSystem ps)
        {
            SlowIgnore ignore = ps.GetComponent<SlowIgnore>()
                             ?? ps.transform.root.GetComponent<SlowIgnore>();
            return ignore != null && ignore.ShouldIgnore(targetSlowFactor);
        }

        void OnDestroy()
        {
            if (isTimeSlowed) ApplySpeedBoost();
            if (activeSlowTime == this) { activeSlowTime = null; globalSlowFactor = 1f; }
        }
    }

    public class SlowIgnore : MonoBehaviour
    {
        [Range(0f, 1f)]
        public float slowResistance = 1f;

        public bool isActive = false;

        public bool ShouldIgnore(float incomingFactor)
        {
            if (!isActive) return false;
            return slowResistance <= incomingFactor;
        }


        [Tooltip("Распространить SlowIgnore на все дочерние Rigidbody2D и коллайдеры")]
        public bool applyToChildren = false;

        private bool hasAppliedToChildren = false;

        void Start() => ApplyToChildrenIfNeeded();
        void OnEnable() => ApplyToChildrenIfNeeded();

        private void ApplyToChildrenIfNeeded()
        {
            if (!applyToChildren || hasAppliedToChildren) return;
            hasAppliedToChildren = true;

            foreach (var rb in GetComponentsInChildren<Rigidbody2D>(true))
            {
                if (rb.transform == transform) continue;
                var si = rb.gameObject.GetComponent<SlowIgnore>();
                if (si == null)
                {
                    si = rb.gameObject.AddComponent<SlowIgnore>();
                    si.applyToChildren = false;
                }
                si.slowResistance = slowResistance;
                si.isActive = isActive;
            }

            foreach (var col in GetComponentsInChildren<Collider2D>(true))
            {
                if (col.transform == transform) continue;
                if (col.GetComponent<Rigidbody2D>() != null) continue;
                var si = col.gameObject.GetComponent<SlowIgnore>();
                if (si == null)
                {
                    si = col.gameObject.AddComponent<SlowIgnore>();
                    si.applyToChildren = false;
                }
                si.slowResistance = slowResistance;
                si.isActive = isActive;
            }
        }

        public void SetResistance(float resistance, bool active)
        {
            slowResistance = resistance;
            isActive = active;

            if (!applyToChildren) return;

            foreach (var si in GetComponentsInChildren<SlowIgnore>(true))
            {
                if (si == this) continue;
                si.slowResistance = resistance;
                si.isActive = active;
            }
        }
    }
    #endregion
}
