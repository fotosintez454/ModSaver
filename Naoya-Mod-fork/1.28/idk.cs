using MUtil;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.PlayerLoop;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using static DoAtTimeOnce;
using static FunLittleGames.Linkage.Linkage;
using static Messages;
using static Mod.AbilityLimbMenu;
using static ShatteredColliderShapeCache;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.ParticleSystem;
using static UnityEngine.UI.Image;


namespace Mod
{
    public struct swithersouls
    {
        public static bool Health = true;
    }

    public static class AssetBundleLoader
    {
        public static T LoadAssetFromAssetBundle<T>(
            string assemblyPath,
            string bundlePath,
            string assetName
        ) where T : UnityEngine.Object
        {
            Assembly assembly = Assembly.LoadFrom(
                Path.Combine(ModAPI.Metadata.MetaLocation, assemblyPath)
            );

            System.Type assetBundleType = assembly.GetType("UnityEngine.AssetBundle");

            MethodInfo loadFromFileMethod = assetBundleType.GetMethod(
                "LoadFromFile",
                new System.Type[] { typeof(string) }
            );

            MethodInfo loadAssetMethod = assetBundleType.GetMethod(
                "LoadAsset",
                new System.Type[] { typeof(string), typeof(System.Type) }
            );

            MethodInfo unloadMethod = assetBundleType.GetMethod("Unload");

            object assetBundle = loadFromFileMethod.Invoke(
                null,
                new object[] { Path.Combine(ModAPI.Metadata.MetaLocation, bundlePath) }
            );

            if (assetBundle == null)
            {
                Debug.LogError("Failed to load AssetBundle!");
                return null;
            }

            T asset = (T)loadAssetMethod.Invoke(
                assetBundle,
                new object[] { assetName, typeof(T) }
            );

            if (asset == null)
            {
                Debug.LogError($"Failed to load {typeof(T).Name} '{assetName}' from AssetBundle!");
                return null;
            }

            unloadMethod.Invoke(assetBundle, new object[] { false });

            return asset;
        }

        public static Material LoadMaterialFromAssetBundle(
            string assemblyPath,
            string bundlePath,
            string materialName
        )
        {
            return LoadAssetFromAssetBundle<Material>(
                assemblyPath,
                bundlePath,
                materialName
            );
        }

        public static GameObject LoadPrefabFromAssetBundle(
            string assemblyPath,
            string bundlePath,
            string prefabName
        )
        {
            return LoadAssetFromAssetBundle<GameObject>(
                assemblyPath,
                bundlePath,
                prefabName
            );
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

        #region Icons
        public static Sprite cs = ModAPI.LoadSprite("PowerIcons/Cursedsys.png");
        public static Sprite bf = ModAPI.LoadSprite("PowerIcons/BlackFlash.png");
        public static Sprite pp = ModAPI.LoadSprite("PowerIcons/Power.png");
        public static Sprite darkt = ModAPI.LoadSprite("PowerIcons/Dark.png");
        public static Sprite ld = ModAPI.LoadSprite("PowerIcons/LightDash.png");
        public static Sprite ll = ModAPI.LoadSprite("PowerIcons/LightLaser.png");
        public static Sprite ls = ModAPI.LoadSprite("PowerIcons/LightShoot.png");
        public static Sprite md = ModAPI.LoadSprite("PowerIcons/MegaDismantle.png");
        public static Sprite pb = ModAPI.LoadSprite("PowerIcons/PearcingBlood.png");
        public static Sprite st = ModAPI.LoadSprite("PowerIcons/SliceTouch.png");
        public static Sprite sz = ModAPI.LoadSprite("PowerIcons/SliceZone.png");
        public static Sprite rct = ModAPI.LoadSprite("PowerIcons/ReverseCurseT.png");
        #endregion

        #region Sprites
        public static Sprite NaoyaUR = ModAPI.LoadSprite("skins/naoya/UpperArm1.png");
        public static Sprite NaoyaLR = ModAPI.LoadSprite("skins/naoya/LowerArm1.png");
        public static Sprite NaoyaUL = ModAPI.LoadSprite("skins/naoya/UpperLeg1.png");
        public static Sprite NaoyaLL = ModAPI.LoadSprite("skins/naoya/LowerLeg1.png");
        #endregion

        #region UI
        public static Sprite Background = ModAPI.LoadSprite("skinmenuicons/Background.png");
        public static Sprite Exit = ModAPI.LoadSprite("skinmenuicons/ExitButton.png");
        public static Sprite Button = ModAPI.LoadSprite("skinmenuicons/button.png");

        public static Sprite Head = ModAPI.LoadSprite("forward human/Head.png");
        public static Sprite UpperBody = ModAPI.LoadSprite("forward human/UpperBody.png");
        public static Sprite MiddleBody = ModAPI.LoadSprite("forward human/MiddleBody.png");
        public static Sprite LowerBody = ModAPI.LoadSprite("forward human/LowerBody.png");
        public static Sprite UpperLeg = ModAPI.LoadSprite("forward human/UpperLeg.png");
        public static Sprite LowerLeg = ModAPI.LoadSprite("forward human/LowerLeg.png");
        public static Sprite Foot = ModAPI.LoadSprite("forward human/Foot.png");
        public static Sprite Foot2 = ModAPI.LoadSprite("forward human/Foot2.png");
        public static Sprite UpperArm = ModAPI.LoadSprite("forward human/UpperArm.png");
        public static Sprite LowerArm = ModAPI.LoadSprite("forward human/LowerArm.png");
        #endregion

        #region Textures
        public static Texture2D BarrageTexture = ModAPI.LoadTexture("air.png");
        public static Texture2D BlackFlashTex = ModAPI.LoadTexture("sprites/blackflashthing.png");
        public static Texture2D DamageTexture = ModAPI.LoadSprite("damage.png").texture;
        #endregion

        #region Particle
        public static GameObject HitEffect;
        public static GameObject SimpleDomain;
        #endregion

        public static string catname = "JuJutsu Kaisen";
        public static string catname2 = "JuJutsu Kaisen [Modulo]";

        public static List<Sprite> LimbSprites(string FilePath)
        {
            List<Sprite> limbSprites = new List<Sprite>();
            string[] spriteNames = { "Head", "UpperBody", "MiddleBody", "LowerBody", "UpperArm", "UpperArmFront", "LowerArm", "LowerArmFront", "UpperLeg", "UpperLegFront", "LowerLeg", "LowerLegFront", "Foot", "FootFront" };

            foreach (string spriteName in spriteNames)
            {
                try
                {
                    Debug.Log(FilePath + spriteName + ".png");
                    var sprit = ModAPI.LoadSprite(FilePath + spriteName + ".png");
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
            SimpleDomain = AssetBundleLoader.LoadPrefabFromAssetBundle("UnityEngine.AssetBundleModule.dll", "assets/simpledomain", "simpledomain");
            PowerScalerByCurse.effectprefab = AssetBundleLoader.LoadPrefabFromAssetBundle("UnityEngine.AssetBundleModule.dll", "assets/ce1", "ce1");
            FramesRecord.FrameMat = AssetBundleLoader.LoadMaterialFromAssetBundle("UnityEngine.AssetBundleModule.dll", "assets/projectmepls", "projectmepls");
            GlassBreak.GlassYaicha = AssetBundleLoader.LoadMaterialFromAssetBundle("UnityEngine.AssetBundleModule.dll", "assets/canwebelikeglassbro", "canwebelikeglassbro");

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

            ModAPI.RegisterCategory(Mod.catname, "", ModAPI.LoadSprite("logo.png"));
            EMPParticle = ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect;

            #region items
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "<color=#5cecff>[JuJutsu Kaisen]<color=white> On/Off HealthRegenerator",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Toggle HealthRegenerator.",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname2),
                    ThumbnailOverride = ModAPI.LoadSprite(swithersouls.Health ? "sprites/Health.png" : "sprites/Health2.png"),
                    AfterSpawn = (instance) =>
                    {
                        swithersouls.Health = !swithersouls.Health;

                        ModAPI.Notify(swithersouls.Health ? "HealthRegenerator On" : "HealthRegenerator Off");

                        Sprite newIcon = ModAPI.LoadSprite(swithersouls.Health ? "sprites/Health.png" : "sprites/Health2.png");

                        var catalog = GameObject.FindObjectOfType<CatalogBehaviour>();
                        if (catalog != null)
                        {
                            var field = typeof(CatalogBehaviour).GetField("items", BindingFlags.NonPublic | BindingFlags.Instance);
                            if (field != null)
                            {
                                var buttons = (List<ItemButtonBehaviour>)field.GetValue(catalog);
                                var targetButton = buttons.FirstOrDefault(btn => btn.Item.name == "<color=#5cecff>[JuJutsu Kaisen|||Modulo]<color=white> On/Off HealthRegenerator");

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

                        UnityEngine.Object.Destroy(instance);
                    }
                }
            );
            #endregion

            #region Heros
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "<color=#5cecff>[JuJutsu Kaisen]<color=white> Naoya Zenin",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = ModAPI.LoadSprite("skins/naoya/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        GameObject CreateHair(
                            GameObject game,
                            GameObject Maingame,
                            Sprite sprite,
                            Vector2 anchor,
                            Vector2 connectedAnchor,
                            bool useLimits,
                            float minAngle,
                            float maxAngle,
                            int sortingOffset,
                            bool haveRotation
                        )
                        {
                            GameObject hair = Mod.CreateHair(
                                parent: game.transform,
                                connectTo: game.GetComponent<PhysicalBehaviour>().rigidbody,
                                sprite: sprite,
                                anchor: anchor,
                                connectedAnchor: connectedAnchor,
                                useLimits: useLimits,
                                minAngle: minAngle,
                                maxAngle: maxAngle,
                                sortingOffset: sortingOffset,
                                mass: 0.01f
                            );

                            hair.GetComponent<Rigidbody2D>().drag = 0.1f;
                            hair.layer = 10;

                            var clock = hair.AddComponent<ClockIdk>();
                            clock.MainObj = Maingame;
                            clock.haveRotation = haveRotation;

                            var phys = hair.GetComponent<PhysicalBehaviour>();
                            if (phys != null)
                            {
                                var props = ModAPI.FindPhysicalProperties("Soft");
                                if (props != null)
                                    phys.Properties = props;
                            }

                            return hair;
                        }

                        var person = Instance.GetComponent<PersonBehaviour>();
                        MUtil.ColorHelper.ChangeBruiseColor(person, BasicColor.DarkRed32);
                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/naoya");
                        person.Limbs[0].gameObject.AddComponent<LimbAwakening>();
                        person.gameObject.AddComponent<dead>();

                        #region shit
                        person.Limbs[3].GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[4].GetComponent<SpriteRenderer>().sortingOrder;
                        person.Limbs[3].GetComponent<SpriteRenderer>().sortingLayerName = person.Limbs[4].GetComponent<SpriteRenderer>().sortingLayerName;

                        person.Limbs[10].GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[4].GetComponent<SpriteRenderer>().sortingOrder + 4;
                        person.Limbs[10].GetComponent<SpriteRenderer>().sortingLayerName = person.Limbs[4].GetComponent<SpriteRenderer>().sortingLayerName;

                        person.Limbs[11].GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[4].GetComponent<SpriteRenderer>().sortingOrder + 3;
                        person.Limbs[11].GetComponent<SpriteRenderer>().sortingLayerName = person.Limbs[4].GetComponent<SpriteRenderer>().sortingLayerName;

                        var hair1 = CreateHair(
                            person.Limbs[10].gameObject,
                            person.Limbs[10].gameObject,
                            Mod.NaoyaUR,
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 5),
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 5),
                            true,
                            -7f,
                            7f,
                            2,
                            false
                        );

                        CreateHair(
                            hair1,
                            person.Limbs[11].gameObject,
                            Mod.NaoyaLR,
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 8),
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * -5),
                            false,
                            0f,
                            0f,
                            -1,
                            true
                        );

                        var hair2 = CreateHair(
                            person.Limbs[12].gameObject,
                            person.Limbs[12].gameObject,
                            Mod.NaoyaUR,
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 5),
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 5),
                            true,
                            -7f,
                            7f,
                            2,
                            false
                        );

                        CreateHair(
                            hair2,
                            person.Limbs[13].gameObject,
                            Mod.NaoyaLR,
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 8),
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * -5),
                            false,
                            0f,
                            0f,
                            -1,
                            true
                        );

                        var hair1l = CreateHair(
                            person.Limbs[4].gameObject,
                            person.Limbs[4].gameObject,
                            Mod.NaoyaUL,
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 8),
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 8),
                            true,
                            -4f,
                            4f,
                            2,
                            false
                        );

                        CreateHair(
                            hair1l,
                            person.Limbs[5].gameObject,
                            Mod.NaoyaLL,
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 7),
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * -8),
                            false,
                            0f,
                            0f,
                            -1,
                            true
                        );

                        var hair2l = CreateHair(
                            person.Limbs[7].gameObject,
                            person.Limbs[7].gameObject,
                            Mod.NaoyaUL,
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 8),
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 8),
                            true,
                            -4f,
                            4f,
                            2,
                            false
                        );

                        CreateHair(
                            hair2l,
                            person.Limbs[8].gameObject,
                            Mod.NaoyaLL,
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * 7),
                            new Vector2(ModAPI.PixelSize * 0, ModAPI.PixelSize * -8),
                            false,
                            0f,
                            0f,
                            -1,
                            true
                        );

                        #endregion

                        #region powers
                        var menu = person.gameObject.AddComponent<AbilityLimbMenu>();
                        var CEsys = person.gameObject.AddComponent<CursedEnergySystem>();
                        CEsys.initalmage = 1500;
                        CEsys.mageplus = 20;

                        var iconNoThumb = ModAPI.LoadSprite("sprites/nothumb.png");

                        var PowerScaler = person.gameObject.AddComponent<PowerScalerByCurse>();
                        PowerScaler.MaxLevel = 4;
                        menu.AddAbilityToLimb(2, "Power Scaler", Mod.cs, PowerScaler, true, false);

                        var FramesRecord = person.gameObject.AddComponent<FramesRecord>();
                        menu.AddAbilityToLimb(0, "Frames Record", Mod.cs, FramesRecord, false, true);

                        var GlassBreak11 = person.Limbs[11].gameObject.AddComponent<GlassBreak>();
                        var GlassBreak13 = person.Limbs[13].gameObject.AddComponent<GlassBreak>();
                        menu.AddAbilityToLimb(11, "Glass Brea", Mod.cs, GlassBreak11, false, true);
                        menu.AddAbilityToLimb(13, "Glass Brea", Mod.cs, GlassBreak13, false, true);
                        #endregion

                        var dc = person.gameObject.AddComponent<DamageController>();

                        dc.GlobalStates.DamageSettings = new DamageControllerBehaviour.DamageSettings()
                        {
                            threshold = 100f,
                            multiplier = 0.5f,
                            crushThreshold = 200f,
                            numbness = 0.4f,
                            vitalMultiplier = 2.8f,
                            bluntMultiplier = 1.6f
                        };

                        dc.UpdateAllStates(dc.GlobalStates);

                        var heal = person.gameObject.AddComponent<UltimateRegenerator>();
                        heal.healthHealSpeed = 0.025f;
                        heal.healBones = true;
                        heal.healAcid = true;
                        heal.healRot = true;
                        person.gameObject.AddComponent<NoFear>();
                        BarragePower barrage = person.Limbs[1].gameObject.AddComponent<BarragePower>();
                        barrage.Damage = 7;
                        PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
                        punch.maxDamage = 70f;

                        foreach (LimbBehaviour limb in person.Limbs)
                        {
                            limb.SkinMaterialHandler.intensityMultiplier = 0.6f;
                            limb.Health = 2000f;
                            limb.InitialHealth = 2000f;
                            limb.BreakingThreshold = 200f;
                        }

                        MUtil.MUtil.StaticHeight(Instance, 1.80f);
                    }
                }
            );
            #endregion
        }
    }

    #region Naoya
    public class FramesRecord : AbilityBase
    {
        public static Material FrameMat;

        [SerializeField] private float recordingInterval = 0.2f;
        [SerializeField] private int playbackFrameRate = 24;
        [SerializeField] private Color outlineColor = new Color(0, 0.88f, 1f, 0.5f);
        [SerializeField] private float pushForceMultiplier = 23f;

        private PersonBehaviour person;
        private List<Transform> limbs = new List<Transform>();

        private bool isRecording = false;
        private bool isPlayingBack = false;

        private float recordTimer = 0f;
        private float playbackTimer = 0f;
        private float playbackFrameDuration;

        private List<FrameData> recordedFrames = new List<FrameData>();

        private PhysicalBehaviour physicalBehaviour;

        private List<GameObject> outlineTrail = new List<GameObject>();
        private List<GameObject> frozenObjects = new List<GameObject>();
        private HashSet<GameObject> excludedObjects = new HashSet<GameObject>();
        private Dictionary<GameObject, int> originalLayers = new Dictionary<GameObject, int>();

        private Dictionary<GameObject, bool> originalFreezeStates = new Dictionary<GameObject, bool>();

        private Dictionary<ParticleSystem, float> originalParticleSpeeds = new Dictionary<ParticleSystem, float>();

        private int originalLayer;
        private const int RECORDING_LAYER = 10;

        [System.Serializable]
        public class FrameData
        {
            public Dictionary<Transform, Vector2> limbPositions = new Dictionary<Transform, Vector2>();
            public Dictionary<Transform, Quaternion> limbRotations = new Dictionary<Transform, Quaternion>();
        }

        void Awake()
        {
            playbackFrameDuration = 1f / playbackFrameRate;
            person = GetComponentInParent<PersonBehaviour>();

            if (person != null && person.Limbs != null && person.Limbs.Length > 0)
            {
                physicalBehaviour = person.Limbs[0].gameObject.GetComponent<PhysicalBehaviour>();
            }

            originalLayer = gameObject.layer;
        }

        void Start()
        {
            if (person == null) return;

            foreach (var limb in person.GetComponentsInChildren<Transform>())
            {
                if (limb == null) continue;
                limbs.Add(limb);
                foreach (var t in limb.GetComponentsInChildren<Transform>())
                {
                    if (t != null && t.gameObject != null)
                        excludedObjects.Add(t.gameObject);
                }
            }
            excludedObjects.Add(gameObject);
        }

        void Update()
        {
            if (!Can) return;
            if (SelectionController.Main == null) return;

            var selectedObject = physicalBehaviour;
            if (selectedObject == null || SelectionController.Main.SelectedObjects.Contains(selectedObject))
                HandleInput();

            if (isRecording)
                UpdateRecording();
            else if (isPlayingBack)
                UpdatePlayback();
        }

        void HandleInput()
        {
            if (InputSystem.Down("actmagma"))
            {
                if (!isRecording && !isPlayingBack)
                    StartRecord();
                else if (isRecording)
                    EndRecord();
            }
        }

        void UpdateRecording()
        {
            recordTimer += Time.deltaTime;
            if (recordTimer >= recordingInterval)
            {
                RecordFrame();
                CreateOutlineFrame();
                recordTimer -= recordingInterval;
            }
        }

        void UpdatePlayback()
        {
            playbackTimer += Time.deltaTime;

            int currentFrameIndex = Mathf.FloorToInt(playbackTimer / playbackFrameDuration);

            if (currentFrameIndex >= recordedFrames.Count)
            {
                StopPlayback();
                return;
            }

            if (currentFrameIndex < outlineTrail.Count && outlineTrail[currentFrameIndex] != null)
            {
                Destroy(outlineTrail[currentFrameIndex]);
                outlineTrail[currentFrameIndex] = null;
            }

            ApplyFrameData(currentFrameIndex);
        }

        private Dictionary<GameObject, int> originalLayersForSelf = new Dictionary<GameObject, int>();

        void StartRecord()
        {
            isRecording = true;
            recordTimer = 0f;
            recordedFrames.Clear();
            ClearOutlineTrail();

            originalLayersForSelf.Clear();
            SetLayerRecursive(gameObject, RECORDING_LAYER);
            FreezeAllObjects();
            FreezeParticles();

            RecordFrame();
            CreateOutlineFrame();

            Debug.Log($"<color=cyan>[FramesRecord] Запись началась!</color>");
        }

        void RecordFrame()
        {
            FrameData frameData = new FrameData();
            foreach (var limb in limbs)
            {
                if (limb == null) continue;
                frameData.limbPositions[limb] = limb.transform.position;
                frameData.limbRotations[limb] = limb.transform.rotation;
            }
            recordedFrames.Add(frameData);
        }

        void CreateOutlineFrame()
        {
            GameObject outlineFrame = new GameObject("OutlineFrame_" + recordedFrames.Count);

            foreach (var limb in limbs)
            {
                if (limb == null) continue;

                SpriteRenderer sr = limb.GetComponent<SpriteRenderer>();
                if (sr == null || sr.sprite == null) continue;

                GameObject outlinePart = new GameObject(limb.gameObject.name + "_Outline");
                outlinePart.transform.SetParent(outlineFrame.transform);
                outlinePart.transform.position = sr.transform.position;
                outlinePart.transform.rotation = sr.transform.rotation;
                outlinePart.transform.localScale = sr.transform.lossyScale;
                outlinePart.layer = 16;
                outlinePart.AddComponent<Optout>();

                SpriteRenderer outlineSR = outlinePart.AddComponent<SpriteRenderer>();
                outlineSR.sprite = sr.sprite;
                outlineSR.sortingLayerName = "Top";
                outlineSR.sortingOrder = int.MaxValue;
                var newColor = Color.white;
                newColor.a = 0.2f;
                outlineSR.color = newColor;
                outlineSR.material = FrameMat;

                GenerateOutline(outlinePart);
            }

            outlineTrail.Add(outlineFrame);
        }

        void GenerateOutline(GameObject obj)
        {
            SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null) return;

            Texture2D sourceTex = sr.sprite.texture;

            if (!sourceTex.isReadable)
            {
                Debug.LogWarning($"[FramesRecord] Текстура {sourceTex.name} не readable, пропускаем outline");
                return;
            }

            int thickness = 1;

            int width = sourceTex.width;
            int height = sourceTex.height;

            int newWidth = width + thickness * 2;
            int newHeight = height + thickness * 2;

            Texture2D newTex = new Texture2D(newWidth, newHeight, TextureFormat.RGBA32, false);
            newTex.filterMode = FilterMode.Point;

            Color[] pixels = sourceTex.GetPixels();
            Color[] newPixels = new Color[newWidth * newHeight];

            for (int i = 0; i < newPixels.Length; i++)
                newPixels[i] = Color.clear;

            int offsetX = thickness;
            int offsetY = thickness;

            for (int y = 0; y < newHeight; y++)
            {
                for (int x = 0; x < newWidth; x++)
                {
                    int i = y * newWidth + x;

                    int srcX = x - offsetX;
                    int srcY = y - offsetY;

                    if (srcX < 0 || srcY < 0 || srcX >= width || srcY >= height)
                    {
                        bool isEdge =
                            HasSolid(pixels, width, height, srcX + 1, srcY) ||
                            HasSolid(pixels, width, height, srcX - 1, srcY) ||
                            HasSolid(pixels, width, height, srcX, srcY + 1) ||
                            HasSolid(pixels, width, height, srcX, srcY - 1);

                        if (isEdge)
                            newPixels[i] = outlineColor;

                        continue;
                    }

                    int srcIndex = srcY * width + srcX;

                    if (pixels[srcIndex].a == 0)
                    {
                        bool isEdge =
                            HasSolid(pixels, width, height, srcX + 1, srcY) ||
                            HasSolid(pixels, width, height, srcX - 1, srcY) ||
                            HasSolid(pixels, width, height, srcX, srcY + 1) ||
                            HasSolid(pixels, width, height, srcX, srcY - 1);

                        if (isEdge)
                            newPixels[i] = outlineColor;
                    }
                }
            }

            newTex.SetPixels(newPixels);
            newTex.Apply();

            GameObject outlineObj = new GameObject("RealOutline");
            outlineObj.transform.SetParent(obj.transform);
            outlineObj.transform.localPosition = Vector3.zero;
            outlineObj.transform.localRotation = Quaternion.identity;
            outlineObj.transform.localScale = Vector3.one;

            SpriteRenderer outlineSR = outlineObj.AddComponent<SpriteRenderer>();
            outlineSR.material = new Material(Shader.Find("Sprites/Default")) { color = Color.white * 1.5f };
            outlineSR.color = new Color(1, 1, 1, 0.5f);
            outlineSR.sprite = Sprite.Create(
                newTex,
                new Rect(0, 0, newWidth, newHeight),
                new Vector2(0.5f, 0.5f),
                sr.sprite.pixelsPerUnit
            );

            outlineSR.sortingLayerID = sr.sortingLayerID;
            outlineSR.sortingOrder = sr.sortingOrder - 1;
        }

        bool HasSolid(Color[] pixels, int width, int height, int x, int y)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return false;
            return pixels[y * width + x].a > 0;
        }

        void ClearOutlineTrail()
        {
            foreach (var outline in outlineTrail)
                if (outline != null) Destroy(outline);
            outlineTrail.Clear();
        }

        void EndRecord()
        {
            if (!isRecording) return;
            isRecording = false;

            SetLayerRecursive(gameObject, originalLayer);
            UnfreezeAllObjects();
            UnfreezeParticles();

            Debug.Log($"<color=cyan>[FramesRecord] Запись окончена! Фреймов: {recordedFrames.Count}</color>");

            if (recordedFrames.Count > 0)
                StartPlayback();
        }

        void SetLayerRecursive(GameObject obj, int layer)
        {
            if (obj == null) return;

            if (layer == RECORDING_LAYER)
            {
                originalLayersForSelf[obj] = obj.layer;
                obj.layer = layer;
                foreach (Transform child in obj.transform)
                {
                    if (child != null && child.gameObject != null)
                        SetLayerRecursive(child.gameObject, layer);
                }
            }
            else
            {
                if (originalLayersForSelf.TryGetValue(obj, out int origLayer))
                    obj.layer = origLayer;
                else
                    obj.layer = layer;

                foreach (Transform child in obj.transform)
                {
                    if (child != null && child.gameObject != null)
                        SetLayerRecursive(child.gameObject, layer);
                }
            }
        }

        void FreezeAllObjects()
        {
            frozenObjects.Clear();
            originalLayers.Clear();
            originalFreezeStates.Clear();

            PhysicalBehaviour[] allPhysicalObjects = FindObjectsOfType<PhysicalBehaviour>();

            foreach (var physObj in allPhysicalObjects)
            {
                if (physObj == null || physObj.gameObject == null) continue;
                if (excludedObjects.Contains(physObj.gameObject)) continue;

                if (physObj.gameObject.layer != 9 && physObj.gameObject.layer != 13 && physObj.gameObject.layer != 10)
                    continue;

                FreezeBehaviour freeze = physObj.gameObject.GetComponent<FreezeBehaviour>();

                originalFreezeStates[physObj.gameObject] = (freeze != null);

                if (freeze == null)
                    freeze = physObj.gameObject.AddComponent<FreezeBehaviour>();

                frozenObjects.Add(physObj.gameObject);
            }
        }

        void UnfreezeAllObjects()
        {
            foreach (var obj in frozenObjects)
            {
                if (obj == null) continue;

                FreezeBehaviour freeze = obj.GetComponent<FreezeBehaviour>();
                if (freeze != null)
                {
                    if (originalFreezeStates.TryGetValue(obj, out bool wasFrozen))
                    {
                        if (!wasFrozen)
                            Destroy(freeze);
                    }
                    else
                    {
                        Destroy(freeze);
                    }
                }
            }
            frozenObjects.Clear();
            originalLayers.Clear();
            originalFreezeStates.Clear();
        }

        void FreezeParticles()
        {
            originalParticleSpeeds.Clear();

            ParticleSystem[] allParticleSystems = FindObjectsOfType<ParticleSystem>();

            foreach (var ps in allParticleSystems)
            {
                if (ps == null) continue;

                if (!originalParticleSpeeds.ContainsKey(ps))
                {
                    originalParticleSpeeds[ps] = ps.main.simulationSpeed;
                }

                var main = ps.main;
                main.simulationSpeed = 0f;
            }
        }

        void UnfreezeParticles()
        {
            ParticleSystem[] allParticleSystems = FindObjectsOfType<ParticleSystem>();

            foreach (var ps in allParticleSystems)
            {
                if (ps == null) continue;

                if (originalParticleSpeeds.TryGetValue(ps, out float originalSpeed))
                {
                    var main = ps.main;
                    main.simulationSpeed = originalSpeed;
                }
            }
            originalParticleSpeeds.Clear();
        }

        void StartPlayback()
        {
            if (recordedFrames.Count == 0) return;

            FrameData firstFrame = recordedFrames[0];
            foreach (var limb in limbs)
            {
                if (limb == null) continue;
                if (!firstFrame.limbPositions.ContainsKey(limb)) continue;

                var physBehaviour = limb.GetComponent<PhysicalBehaviour>();
                if (physBehaviour == null || physBehaviour.rigidbody == null) continue;

                var rb = physBehaviour.rigidbody;
                limb.transform.position = firstFrame.limbPositions[limb];
                limb.transform.rotation = firstFrame.limbRotations[limb];
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            isPlayingBack = true;
            playbackTimer = 0f;
            Debug.Log($"<color=cyan>[FramesRecord] Воспроизведение {recordedFrames.Count} фреймов...</color>");
        }

        void ApplyFrameData(int frameIndex)
        {
            if (frameIndex < 0 || frameIndex >= recordedFrames.Count) return;

            FrameData currentFrame = recordedFrames[frameIndex];
            FrameData nextFrame = (frameIndex + 1 < recordedFrames.Count) ? recordedFrames[frameIndex + 1] : null;

            foreach (var limb in limbs)
            {
                if (limb == null) continue;
                if (!currentFrame.limbPositions.ContainsKey(limb)) continue;

                var physBehaviour = limb.GetComponent<PhysicalBehaviour>();
                if (physBehaviour == null || physBehaviour.rigidbody == null) continue;

                var rb = physBehaviour.rigidbody;

                Vector2 targetPos = currentFrame.limbPositions[limb];
                Vector2 currentPos = limb.transform.position;
                Vector2 dir = (targetPos - currentPos).normalized;
                float distanceToCurrent = Vector2.Distance(currentPos, targetPos);

                float distanceToNext = 0f;
                if (nextFrame != null && nextFrame.limbPositions.ContainsKey(limb))
                    distanceToNext = Vector2.Distance(targetPos, nextFrame.limbPositions[limb]);

                float force = pushForceMultiplier * distanceToCurrent + pushForceMultiplier * distanceToNext * 0.5f;

                rb.velocity = Vector2.Lerp(rb.velocity, dir * (force / 5f), 0.4f);
                rb.AddForce(dir * force * rb.mass);

                Quaternion deltaRot = currentFrame.limbRotations[limb] * Quaternion.Inverse(limb.transform.rotation);
                deltaRot.ToAngleAxis(out float angle, out Vector3 axis);
                if (angle > 180f) angle -= 360f;
                rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, angle * 23f, 1f);
            }
        }

        void StopPlayback()
        {
            if (!isPlayingBack) return;
            isPlayingBack = false;
            playbackTimer = 0f;
            ClearOutlineTrail();
            Debug.Log($"<color=cyan>[FramesRecord] Воспроизведение завершено!</color>");
        }

        public int GetRecordedFrameCount() => recordedFrames.Count;
        public bool IsRecording() => isRecording;
        public bool IsPlayingBack() => isPlayingBack;

        void OnDestroy()
        {
            ClearOutlineTrail();
        }
    }

    public class GlassBreak : AbilityBase
    {
        private PhysicalBehaviour physicalBehaviour;
        private Dictionary<PersonBehaviour, GameObject> glassContainers = new Dictionary<PersonBehaviour, GameObject>();

        public static Material GlassYaicha;

        void Start()
        {
            physicalBehaviour = GetComponent<PhysicalBehaviour>();
        }

        void Update()
        {
            if (!Can) return;
            if (SelectionController.Main == null) return;

            var selectedObject = physicalBehaviour;
            if (selectedObject == null || SelectionController.Main.SelectedObjects.Contains(selectedObject))
            {
                if (InputSystem.Down("actmagma"))
                {
                    Vector2 boxSize = new Vector2(0.5f, 1f);

                    Vector2 center = transform.position;

                    Collider2D[] hits = Physics2D.OverlapBoxAll(center, boxSize, 0f);

                    PersonBehaviour self = GetComponentInParent<PersonBehaviour>();

                    foreach (var hit in hits)
                    {
                        var limb = hit.GetComponent<LimbBehaviour>();
                        if (limb == null) continue;

                        PersonBehaviour person = limb.Person;
                        if (person == null) continue;

                        if (person == self)
                            continue;

                        if (glassContainers.ContainsKey(person))
                            continue;

                        Bounds personBounds = CalculatePersonBounds(person);

                        GameObject glassContainer = CreateGlassContainer(personBounds);
                        Glass glassComponent = glassContainer.AddComponent<Glass>();
                        glassComponent.Initialize(person, glassContainer, personBounds, this, GlassYaicha);

                        AttachLimbsToGlass(person, glassContainer);
                        glassContainers[person] = glassContainer;

                        break;
                    }
                }
            }
        }

        public void RemovePersonFromDictionary(PersonBehaviour person)
        {
            if (glassContainers.ContainsKey(person))
            {
                glassContainers.Remove(person);
            }
        }

        private GameObject CreateGlassContainer(Bounds bounds)
        {
            GameObject glassContainer = new GameObject("GlassContainer");
            glassContainer.transform.position = bounds.center;
            glassContainer.layer = 9;

            SpriteRenderer sr = glassContainer.AddComponent<SpriteRenderer>();
            sr.sortingLayerName = "Top";

            Texture2D glassTexture = CreateGlassTexture((int)(bounds.size.x * 100), (int)(bounds.size.y * 100));
            Sprite glassSprite = Sprite.Create(
                glassTexture,
                new Rect(0, 0, glassTexture.width, glassTexture.height),
                new Vector2(0.5f, 0.5f),
                100f
            );

            sr.sprite = glassSprite;
            sr.sortingOrder = 100;
            sr.material = GlassYaicha;

            Rigidbody2D rb = glassContainer.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.mass = 5f;
            rb.gravityScale = 1f;

            BoxCollider2D boxCollider = glassContainer.AddComponent<BoxCollider2D>();
            boxCollider.size = new Vector2(bounds.size.x, bounds.size.y);

            PhysicalBehaviour phys = glassContainer.AddComponent<PhysicalBehaviour>();
            var glassProperties = ModAPI.FindPhysicalProperties("Glass");
            if (glassProperties != null)
            {
                phys.Properties = glassProperties;
            }

            return glassContainer;
        }

        private Texture2D CreateGlassTexture(int width, int height)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            Color glassColor = new Color(0.7f, 0.9f, 1f, 0.3f);
            Color edgeColor = new Color(0.8f, 0.95f, 1f, 0.6f);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bool isEdge = x < 3 || x >= width - 3 || y < 3 || y >= height - 3;

                    if (isEdge)
                    {
                        texture.SetPixel(x, y, edgeColor);
                    }
                    else
                    {
                        float noise = UnityEngine.Random.Range(-0.05f, 0.05f);
                        Color pixelColor = new Color(
                            glassColor.r + noise,
                            glassColor.g + noise,
                            glassColor.b + noise,
                            glassColor.a
                        );
                        texture.SetPixel(x, y, pixelColor);
                    }
                }
            }

            texture.Apply();
            return texture;
        }

        private Bounds CalculatePersonBounds(PersonBehaviour person)
        {
            Bounds bounds = new Bounds(person.transform.position, Vector3.zero);
            bool first = true;

            foreach (var limb in person.GetComponentsInChildren<Transform>())
            {
                if (limb == null) continue;

                Collider2D collider = limb.GetComponent<Collider2D>();
                if (collider != null)
                {
                    if (first)
                    {
                        bounds = collider.bounds;
                        first = false;
                    }
                    else
                    {
                        bounds.Encapsulate(collider.bounds);
                    }
                }
            }

            bounds.Expand(0.3f);
            return bounds;
        }

        private void AttachLimbsToGlass(PersonBehaviour person, GameObject glassContainer)
        {
            Rigidbody2D glassRb = glassContainer.GetComponent<Rigidbody2D>();
            if (glassRb == null) return;

            foreach (var limb in person.GetComponentsInChildren<Transform>())
            {
                if (limb == null) continue;

                Rigidbody2D limbRb = limb.GetComponent<Rigidbody2D>();
                if (limbRb == null) continue;

                FixedJoint2D joint = limb.gameObject.AddComponent<FixedJoint2D>();
                joint.connectedBody = glassRb;
                joint.enableCollision = false;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;
            }
        }

        void OnDestroy()
        {
            foreach (var container in glassContainers.Values)
            {
                if (container != null)
                {
                    Destroy(container);
                }
            }
            glassContainers.Clear();
        }
    }

    public class Glass : MonoBehaviour, Messages.IDamage
    {
        private PersonBehaviour attachedPerson;
        private GameObject glassContainer;
        private Rigidbody2D glassRigidbody;
        private Bounds glassBounds;
        private bool isDestroyed = false;
        private GlassBreak glassBreakScript;
        private float autoBreakTimer = 1f;
        private Material GlassYaicha;

        public void Initialize(PersonBehaviour person, GameObject container, Bounds bounds, GlassBreak glassBreak, Material glassYaicha)
        {
            attachedPerson = person;
            glassContainer = container;
            glassRigidbody = container.GetComponent<Rigidbody2D>();
            glassBounds = bounds;
            glassBreakScript = glassBreak;
            GlassYaicha = glassYaicha;
        }

        void Update()
        {
            if (isDestroyed) return;

            autoBreakTimer -= Time.deltaTime;
            if (autoBreakTimer <= 0f)
            {
                ShatterGlass(transform.position, false);
            }
        }

        public void Damage(float damage)
        {
            if (isDestroyed) return;

            if (damage < 200)
            {
                return;
            }

            Vector2 hitPoint = transform.position;

            if (attachedPerson != null)
            {
                TransferDamageToLimbs(damage, hitPoint);
            }

            ShatterGlass(hitPoint, true);
        }

        private void TransferDamageToLimbs(float damage, Vector2 hitPoint)
        {
            if (attachedPerson == null || attachedPerson.Limbs == null) return;

            foreach (var limb in attachedPerson.Limbs)
            {
                if (limb == null) continue;

                float distance = Vector2.Distance(hitPoint, limb.transform.position);

                float distanceFactor = 1f / (1f + distance);

                float limbDamage = damage * 10 * distanceFactor;
                limb.Damage(limbDamage);

                Rigidbody2D limbRb = limb.GetComponent<Rigidbody2D>();
                if (limbRb != null)
                {
                    Vector2 direction = ((Vector2)limb.transform.position - hitPoint).normalized;
                    float impactForce = damage * 10f * distanceFactor;
                    limbRb.AddForce(direction * impactForce / 600, ForceMode2D.Impulse);
                }
            }
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (isDestroyed) return;

            if (collision.contacts.Length > 0)
            {
                Vector2 hitPoint = collision.contacts[0].point;
                float impactForce = collision.relativeVelocity.magnitude;

                if (impactForce > 5f)
                {
                    float damage = impactForce * 15f;

                    if (attachedPerson != null)
                    {
                        TransferDamageToLimbs(damage, hitPoint);
                    }

                    ShatterGlass(hitPoint, true);
                }
            }
        }

        private void ShatterGlass(Vector2 hitPoint, bool dealDamage = false)
        {
            if (isDestroyed) return;
            isDestroyed = true;

            ModAPI.CreateParticleEffect("Flash", transform.position);

            CreateGlassShards(hitPoint);

            DetachLimbs();

            if (glassBreakScript != null && attachedPerson != null)
            {
                glassBreakScript.RemovePersonFromDictionary(attachedPerson);
            }

            Destroy(glassContainer);
        }

        private void CreateGlassShards(Vector2 hitPoint)
        {
            int shardCount = Mathf.Clamp((int)(glassBounds.size.x * glassBounds.size.y * 20), 10, 50);

            Vector2 glassCenter = transform.position;
            float glassWidth = glassBounds.size.x;
            float glassHeight = glassBounds.size.y;

            for (int i = 0; i < shardCount; i++)
            {
                GameObject shard = new GameObject("GlassShard");
                shard.transform.localScale *= 0.5f;
                shard.layer = 1;

                Vector2 shardPos = new Vector2(
                    glassCenter.x + UnityEngine.Random.Range(-glassWidth / 2, glassWidth / 2),
                    glassCenter.y + UnityEngine.Random.Range(-glassHeight / 2, glassHeight / 2)
                );
                shard.transform.position = shardPos;
                shard.transform.rotation = Quaternion.Euler(0, 0, UnityEngine.Random.Range(0f, 360f));

                SpriteRenderer sr = shard.AddComponent<SpriteRenderer>();
                sr.sprite = CreateTriangleShard();
                sr.color = new Color(0.7f, 0.9f, 1f, 0.6f);
                sr.sortingOrder = 99;
                sr.sortingLayerName = "Top";
                sr.material = GlassYaicha;

                Rigidbody2D rb = shard.AddComponent<Rigidbody2D>();
                rb.mass = 0.1f;
                rb.gravityScale = 1.5f;

                PolygonCollider2D collider = shard.AddComponent<PolygonCollider2D>();

                Vector2 direction = (shardPos - hitPoint).normalized;
                float distance = Vector2.Distance(shardPos, hitPoint);

                float forceMagnitude = Mathf.Lerp(15f, 5f, distance / (glassWidth + glassHeight));

                direction += new Vector2(UnityEngine.Random.Range(-0.3f, 0.3f), UnityEngine.Random.Range(-0.3f, 0.3f));
                direction.Normalize();

                rb.AddForce(direction * forceMagnitude * 0.3f, ForceMode2D.Impulse);
                rb.AddTorque(UnityEngine.Random.Range(-5f, 5f), ForceMode2D.Impulse);

                Destroy(shard, UnityEngine.Random.Range(2f, 4f));
            }
        }

        private Sprite CreateTriangleShard()
        {
            int size = 20;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.clear;
            }

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (x < size / 2 && y < size && x + y < size)
                    {
                        pixels[y * size + x] = new Color(0.7f, 0.9f, 1f, 0.8f);
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                size
            );

            return sprite;
        }

        private void DetachLimbs()
        {
            if (attachedPerson != null)
            {
                foreach (var limb in attachedPerson.Limbs)
                {
                    if (limb == null) continue;

                    FixedJoint2D[] joints = limb.GetComponents<FixedJoint2D>();
                    foreach (var joint in joints)
                    {
                        if (joint.connectedBody == glassRigidbody)
                        {
                            Destroy(joint);
                        }
                    }
                }
            }
        }

        void OnDestroy()
        {
            if (!isDestroyed)
            {
                DetachLimbs();

                if (glassBreakScript != null && attachedPerson != null)
                {
                    glassBreakScript.RemovePersonFromDictionary(attachedPerson);
                }
            }
        }
    }
    #endregion

    #region etc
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

    public class PowerScalerByCurse : AbilityBase
    {
        public float Level = 1f;
        public float MaxLevel = 20f;

        public float WeightPerLevel = 0.08f;
        public float DamageReductionPerLevel = 0.05f;
        public float EnergyCostPerSecond = 20f;

        public bool ShowAura = true;
        public float AuraDistance = 0.5f;
        public float FlameWaveSpeed = 3f;
        public float FlameWaveHeight = 0.08f;
        public int AuraSegments = 128;
        public float SmoothingSpeed = 5f;

        private CursedEnergySystem curse;
        private PersonBehaviour person;
        private DamageController damageController;

        private Dictionary<LimbBehaviour, float> originalMasses = new Dictionary<LimbBehaviour, float>();
        private Dictionary<LimbBehaviour, float> originalTrueMasses = new Dictionary<LimbBehaviour, float>();
        private Dictionary<LimbBehaviour, float> originalStrength = new Dictionary<LimbBehaviour, float>();
        private Dictionary<LimbBehaviour, float> originalVitality = new Dictionary<LimbBehaviour, float>();
        private GlobalDamageStates originalDamageStates;

        private bool active;

        public static GameObject effectprefab;
        private Dictionary<LimbBehaviour, GameObject> limbEffects = new Dictionary<LimbBehaviour, GameObject>();

        void Start()
        {
            person = gameObject.GetComponentInParent<PersonBehaviour>();
            damageController = person.gameObject.GetOrAddComponent<DamageController>();
            Level = MaxLevel;

            curse = person.GetComponent<CursedEnergySystem>();

            if (person != null && person.Limbs != null)
            {
                foreach (var limb in person.Limbs)
                {
                    if (limb != null && limb.PhysicalBehaviour != null)
                    {
                        originalMasses[limb] = limb.PhysicalBehaviour.rigidbody.mass;
                        originalTrueMasses[limb] = limb.PhysicalBehaviour.TrueInitialMass;
                        originalStrength[limb] = limb.BaseStrength;
                        originalVitality[limb] = limb.Vitality;
                    }
                }
            }

            if (damageController != null)
            {
                originalDamageStates = CloneDamageStates(damageController.GlobalStates);
            }

            CreateContextMenu();
            CreateEffects();
        }

        void CreateEffects()
        {
            if (effectprefab == null || person == null) return;

            foreach (var limb in person.Limbs)
            {
                if (limb == null) continue;

                if (limbEffects.ContainsKey(limb)) continue;

                GameObject fx = Instantiate(effectprefab, limb.transform);
                fx.transform.localPosition = Vector3.zero;
                fx.transform.localRotation = Quaternion.identity;
                Vector3 scale = Vector3.one * 0.7f;
                scale.x = Mathf.Abs(scale.x) * Mathf.Sign(person.transform.localScale.x);
                fx.transform.localScale = scale;

                var renderers = fx.GetComponentsInChildren<ParticleSystemRenderer>();
                foreach (var r in renderers)
                {
                    r.sortingLayerName = "Bottom";
                }

                limbEffects[limb] = fx;

                fx.GetComponent<ParticleSystem>().Stop();
            }
        }

        void SetEffectsActive(bool state)
        {
            foreach (var fx in limbEffects.Values)
            {
                if (fx != null)
                    if (state)
                    {
                        fx.GetComponent<ParticleSystem>().Play();
                    }
                    else
                    {
                        fx.GetComponent<ParticleSystem>().Stop();
                    }
                   
            }
        }

        private GlobalDamageStates CloneDamageStates(GlobalDamageStates source)
        {
            var clone = new GlobalDamageStates();

            clone.ShotSettings.threshold = source.ShotSettings.threshold;
            clone.ShotSettings.multiplier = source.ShotSettings.multiplier;
            clone.ShotSettings.crushThreshold = source.ShotSettings.crushThreshold;
            clone.ShotSettings.numbness = source.ShotSettings.numbness;
            clone.ShotSettings.vitalMultiplier = source.ShotSettings.vitalMultiplier;
            clone.ShotSettings.bluntMultiplier = source.ShotSettings.bluntMultiplier;

            clone.ExitShotSettings.threshold = source.ExitShotSettings.threshold;
            clone.ExitShotSettings.multiplier = source.ExitShotSettings.multiplier;
            clone.ExitShotSettings.crushThreshold = source.ExitShotSettings.crushThreshold;
            clone.ExitShotSettings.numbness = source.ExitShotSettings.numbness;
            clone.ExitShotSettings.vitalMultiplier = source.ExitShotSettings.vitalMultiplier;
            clone.ExitShotSettings.bluntMultiplier = source.ExitShotSettings.bluntMultiplier;

            clone.DamageSettings.threshold = source.DamageSettings.threshold;
            clone.DamageSettings.multiplier = source.DamageSettings.multiplier;
            clone.DamageSettings.crushThreshold = source.DamageSettings.crushThreshold;
            clone.DamageSettings.numbness = source.DamageSettings.numbness;
            clone.DamageSettings.vitalMultiplier = source.DamageSettings.vitalMultiplier;
            clone.DamageSettings.bluntMultiplier = source.DamageSettings.bluntMultiplier;

            clone.StabbedSettings.threshold = source.StabbedSettings.threshold;
            clone.StabbedSettings.multiplier = source.StabbedSettings.multiplier;
            clone.StabbedSettings.crushThreshold = source.StabbedSettings.crushThreshold;
            clone.StabbedSettings.numbness = source.StabbedSettings.numbness;
            clone.StabbedSettings.vitalMultiplier = source.StabbedSettings.vitalMultiplier;
            clone.StabbedSettings.bluntMultiplier = source.StabbedSettings.bluntMultiplier;

            return clone;
        }

        void CreateContextMenu()
        {
            var head = transform.root.Find("Head");
            if (head == null) return;

            if (head.TryGetComponent(out PhysicalBehaviour pb))
            {
                pb.ContextMenuOptions.Buttons.Add(
                    new ContextMenuButton("SetLevel", "Set Power Level", "",
                    () =>
                    {
                        Utils.OpenTextInputDialog<PhysicalBehaviour>(
                            Level.ToString(),
                            pb,
                            (_, input) =>
                            {
                                if (float.TryParse(input, out float value))
                                {
                                    Level = Mathf.Clamp(value, 0f, MaxLevel);
                                    if (active)
                                    {
                                        ApplyPowerLevel();
                                    }
                                }
                            },
                            "Set Level", "Level"
                        );
                    })
                );

                pb.ContextMenuOptions.Buttons.Add(
                    new ContextMenuButton("ToggleAura", "Toggle Aura", "",
                    () =>
                    {
                        ShowAura = !ShowAura;
                        SetEffectsActive(ShowAura);
                    })
                );
            }
        }

        public override void OnCanChanged(bool value)
        {
            active = value;

            if (active)
            {
                SetEffectsActive(ShowAura);
                ApplyPowerLevel();
            }
            else
            {
                SetEffectsActive(false);
                RestoreDefault();
            }
        }

        void FixedUpdate()
        {
            if (!active || curse == null) return;

            float cost = EnergyCostPerSecond * Level * Time.fixedDeltaTime;

            if (!curse.minus(cost))
            {
                SetCan(false);
                return;
            }
        }

        void ApplyPowerLevel()
        {
            if (person == null || damageController == null) return;

            float totalMass = Level * WeightPerLevel;
            float massMultiplier = 1f + (totalMass / originalTrueMasses[person.Limbs[0]]);

            foreach (var limb in person.Limbs)
            {
                if (limb == null || limb.PhysicalBehaviour == null) continue;

                float originalMass = originalMasses.ContainsKey(limb)
                    ? originalMasses[limb]
                    : limb.PhysicalBehaviour.rigidbody.mass;

                float originalTrueMass = originalTrueMasses.ContainsKey(limb)
                    ? originalTrueMasses[limb]
                    : limb.PhysicalBehaviour.TrueInitialMass;

                limb.PhysicalBehaviour.rigidbody.mass = originalMass + totalMass;
                limb.PhysicalBehaviour.TrueInitialMass = originalTrueMass + totalMass;

                if (originalStrength.ContainsKey(limb))
                {
                    limb.BaseStrength = originalStrength[limb] * massMultiplier;
                }

                if (originalVitality.ContainsKey(limb))
                {
                    limb.Vitality = originalVitality[limb] * massMultiplier;
                }
            }

            float damageReduction = 1f - (Level * DamageReductionPerLevel);
            damageReduction = Mathf.Max(0.01f, damageReduction);

            var newStates = CloneDamageStates(originalDamageStates);

            newStates.ShotSettings.multiplier *= damageReduction;
            newStates.ExitShotSettings.multiplier *= damageReduction;
            newStates.DamageSettings.multiplier *= damageReduction;
            newStates.StabbedSettings.multiplier *= damageReduction;

            float crushMultiplier = 1f + (Level * 0.2f);
            newStates.ShotSettings.crushThreshold *= crushMultiplier;
            newStates.ExitShotSettings.crushThreshold *= crushMultiplier;
            newStates.DamageSettings.crushThreshold *= crushMultiplier;
            newStates.StabbedSettings.crushThreshold *= crushMultiplier;

            damageController.UpdateAllStates(newStates);
        }

        void RestoreDefault()
        {
            if (person == null) return;

            foreach (var limb in person.Limbs)
            {
                if (limb == null || limb.PhysicalBehaviour == null) continue;

                if (originalMasses.ContainsKey(limb))
                {
                    limb.PhysicalBehaviour.rigidbody.mass = originalMasses[limb];
                }

                if (originalTrueMasses.ContainsKey(limb))
                {
                    limb.PhysicalBehaviour.TrueInitialMass = originalTrueMasses[limb];
                }

                if (originalStrength.ContainsKey(limb))
                {
                    limb.BaseStrength = originalStrength[limb];
                }

                if (originalVitality.ContainsKey(limb))
                {
                    limb.Vitality = originalVitality[limb];
                }
            }

            if (damageController != null && originalDamageStates != null)
            {
                damageController.UpdateAllStates(originalDamageStates);
            }
        }

        void OnDestroy()
        {
        }
    }

    public class ReverseCursedTechnique : AbilityBase
    {
        [Header("Основные настройки")]
        public PersonBehaviour person;
        public float regenerationDelay = 1.5f;
        public bool autoRegenerate = true;
        public bool debugMode = false;

        [Header("Стоимость регенерации")]
        [Tooltip("Стоимость регенерации за единицу массы конечности")]
        public float regenerationCostPerMass = 1000f;

        [Tooltip("Стоимость проклятой энергии за процент здоровья в секунду")]
        public float healthRegenCostPerSecond = 0.1f;

        [Header("Health Regeneration Settings")]
        [Tooltip("Включить постепенную регенерацию здоровья")]
        public bool enableHealthRegen = true;

        [Tooltip("Сколько процентов здоровья восстанавливать в секунду (0.01 = 1%)")]
        [Range(0f, 1f)] public float healPercentPerSecond = 0.01f;

        [Tooltip("Множитель уменьшения скорости кровотечения за каждый тик регенерации")]
        [Range(0f, 1f)] public float bleedReduceFactor = 0.9f;

        [Tooltip("Задержка перед началом регенерации после получения урона (в секундах)")]
        [Range(0f, 10f)] public float healthRegenDelay = 0f;

        [Tooltip("Скорость уменьшения прогресса ожогов, кислоты и гниения (единиц в секунду)")]
        [Range(0f, 1f)] public float regenerationProgress = 0.16f;

        [Tooltip("Фактор уменьшения повреждений кожи")]
        [Range(0f, 1f)] public float regenerationSkin = 0.5f;

        [Header("Advanced Healing Settings")]
        public bool healBones = true;
        public bool healBurns = true;
        public bool healAcid = true;
        public bool healRot = true;
        public bool healSkinDamage = true;
        public bool stopBleeding = true;
        public bool restoreBlood = true;
        public float bloodRestoreAmount = 0.5f;

        [Header("Placeholder")]
        [Tooltip("Показывать placeholder (культю) на месте отрезанной конечности.")]
        public bool showPlaceholders = true;

        private LimbSnapshot[] snapshots;
        private readonly HashSet<LimbBehaviour> locked = new HashSet<LimbBehaviour>();
        private readonly Dictionary<LimbBehaviour, GameObject> placeholders = new Dictionary<LimbBehaviour, GameObject>();
        private bool processingQueue = false;
        private CursedEnergySystem cursedEnergySystem;

        private float timeSinceDamage = 0f;
        private float lastHealth = 0f;

        private static MethodInfo _destroyStab;
        private static MethodInfo _undoPen;

        void Start()
        {
            IsPassive = true;

            if (person == null) person = GetComponent<PersonBehaviour>();
            if (person == null) { Debug.LogError("[RCT] PersonBehaviour не найден!"); return; }

            if (person.Limbs != null && person.Limbs.Length > 0 && person.Limbs[0] != null)
            {
                cursedEnergySystem = person.GetComponent<CursedEnergySystem>();
            }

            if (cursedEnergySystem == null)
            {
                Debug.LogWarning("[RCT] CursedEnergySystem не найдена! Регенерация будет работать без затрат энергии.");
            }

            if (person != null)
            {
                lastHealth = GetTotalHealth();
            }

            StartCoroutine(InitCoroutine());
        }

        private IEnumerator InitCoroutine()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            TakeSnapshots();

            if (Can)
            {
                InvokeRepeating(nameof(ProtectFromDisintegration), 0.1f, 0.1f);
                if (autoRegenerate)
                    InvokeRepeating(nameof(CheckLimbs), 1f, 0.25f);
            }
        }

        public override void OnCanChanged(bool value)
        {
            base.OnCanChanged(value);

            if (value)
            {
                if (debugMode) Debug.Log("[RCT] Способность включена");

                if (!IsInvoking(nameof(ProtectFromDisintegration)))
                    InvokeRepeating(nameof(ProtectFromDisintegration), 0.1f, 0.1f);

                if (autoRegenerate && !IsInvoking(nameof(CheckLimbs)))
                    InvokeRepeating(nameof(CheckLimbs), 1f, 0.25f);
            }
            else
            {
                if (debugMode) Debug.Log("[RCT] Способность выключена");

                CancelInvoke(nameof(ProtectFromDisintegration));
                CancelInvoke(nameof(CheckLimbs));

                foreach (var placeholder in placeholders.Values)
                {
                    if (placeholder != null) Destroy(placeholder);
                }
                placeholders.Clear();
            }
        }

        void FixedUpdate()
        {
            if (!Can || !enableHealthRegen || person == null)
                return;

            float currentHealth = GetTotalHealth();
            if (currentHealth < lastHealth)
            {
                timeSinceDamage = 0f;
            }
            lastHealth = currentHealth;
            timeSinceDamage += Time.fixedDeltaTime;

            if (timeSinceDamage >= healthRegenDelay)
            {
                PerformHealthRegeneration();
            }
        }

        void OnDestroy()
        {
            CancelInvoke();
            StopAllCoroutines();

            foreach (var placeholder in placeholders.Values)
            {
                if (placeholder != null) Destroy(placeholder);
            }
            placeholders.Clear();
        }

        private float GetTotalHealth()
        {
            if (person == null) return 0f;
            float total = 0f;
            foreach (var limb in person.Limbs)
                if (limb != null)
                    total += limb.Health;
            return total;
        }

        private void PerformHealthRegeneration()
        {
            if (person == null || person.Limbs == null) return;
            if (cursedEnergySystem == null) return;

            float totalHealNeeded = 0f;
            var limbsToHeal = new List<LimbBehaviour>();

            foreach (var limb in person.Limbs)
            {
                if (limb == null) continue;

                float missing = limb.InitialHealth - limb.Health;
                if (missing > 0.01f)
                {
                    limbsToHeal.Add(limb);
                    float healAmount = limb.InitialHealth * healPercentPerSecond * Time.fixedDeltaTime;
                    totalHealNeeded += healAmount * healthRegenCostPerSecond;
                }
            }

            if (limbsToHeal.Count == 0) return;

            float availableEnergy = cursedEnergySystem.mage;
            if (availableEnergy <= 0f) return;

            float energyFactor = Mathf.Clamp01(availableEnergy / Mathf.Max(totalHealNeeded, 0.01f));
            float energyToConsume = totalHealNeeded * energyFactor;

            if (!cursedEnergySystem.minus(energyToConsume))
            {
                if (debugMode) Debug.Log("[RCT] Не удалось потратить энергию на регенерацию.");
                return;
            }

            person.Consciousness = Mathf.Lerp(person.Consciousness, 100f, energyFactor);
            person.PainLevel *= (1f - energyFactor * 0.5f);
            person.AdrenalineLevel = Mathf.Lerp(person.AdrenalineLevel, 100f, energyFactor);
            person.Braindead = false;
            person.BrainDamaged = false;
            person.BrainDamagedTime = 0f;
            person.Heartbeat = Mathf.Lerp(person.Heartbeat, 120f, energyFactor);
            person.OxygenLevel = Mathf.Lerp(person.OxygenLevel, 1f, energyFactor);

            foreach (var limb in limbsToHeal)
            {
                if (limb == null) continue;

                float healAmount = limb.InitialHealth * healPercentPerSecond * Time.fixedDeltaTime;
                healAmount *= energyFactor;

                limb.Health = Mathf.Min(limb.Health + healAmount, limb.InitialHealth);

                limb.Numbness *= (1f - energyFactor);

                if (limb.CirculationBehaviour != null)
                {
                    if (restoreBlood && limb.CirculationBehaviour.GetAmountOfBlood() <= 1.2f)
                    {
                        limb.CirculationBehaviour.AddLiquid(
                            Liquid.GetLiquid(limb.BloodLiquidType),
                            bloodRestoreAmount * energyFactor
                        );
                    }

                    if (stopBleeding)
                    {
                        limb.CirculationBehaviour.BleedingRate *= Mathf.Lerp(1f, bleedReduceFactor, energyFactor);
                        limb.CirculationBehaviour.InternalBleedingIntensity *= (1f - energyFactor);

                        if (limb.CirculationBehaviour.BleedingRate < 0.01f)
                            limb.CirculationBehaviour.BleedingRate = 0f;
                    }
                }

                if (healBones && energyFactor > 0.5f && limb.CirculationBehaviour != null)
                    limb.HealBone();

                if (healBurns && limb.PhysicalBehaviour != null)
                {
                    limb.PhysicalBehaviour.BurnProgress -=
                        Time.fixedDeltaTime * regenerationProgress * energyFactor;
                }

                if (healAcid && limb.SkinMaterialHandler != null)
                {
                    limb.SkinMaterialHandler.AcidProgress -=
                        Time.fixedDeltaTime * (regenerationProgress / 2f) * energyFactor;
                }

                if (healRot && limb.SkinMaterialHandler != null)
                {
                    limb.SkinMaterialHandler.RottenProgress -=
                        Time.fixedDeltaTime * (regenerationProgress / 2f) * energyFactor;
                }

                if (healSkinDamage && limb.SkinMaterialHandler != null)
                {
                    float factor = Mathf.Pow(regenerationSkin, Time.fixedDeltaTime * energyFactor);

                    for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                    {
                        limb.SkinMaterialHandler.damagePoints[i].z *= factor;
                    }
                    limb.SkinMaterialHandler.Sync();
                }
            }
        }

        private void ProtectFromDisintegration()
        {
            if (!Can || person == null) return;

            try
            {
                var counter = person.GetComponent<DisintegrationCounterBehaviour>();
                if (counter != null) counter.DisintegrationCount = 0;
            }
            catch { }
        }

        public void TakeSnapshots()
        {
            snapshots = new LimbSnapshot[person.Limbs.Length];
            for (int i = 0; i < person.Limbs.Length; i++)
            {
                try { snapshots[i] = new LimbSnapshot(person.Limbs[i], i, GetPath); }
                catch (Exception e) { Debug.LogError($"[RCT] Снимок [{i}] ошибка: {e.Message}"); }
            }
            if (debugMode) Debug.Log($"[RCT] Снимки: {snapshots.Length} конечностей.");
        }

        public void RefreshSnapshots() => TakeSnapshots();

        private string GetPath(Transform t)
        {
            if (t == null) return "";
            string path = t.name;
            Transform current = t.parent;
            Transform root = person.transform.root;
            while (current != null && current != root)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }
            return path;
        }

        private LimbBehaviour LimbByPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            return person.Limbs.FirstOrDefault(l => l != null && GetPath(l.transform) == path);
        }

        private LimbSnapshot SnapOf(LimbBehaviour limb)
        {
            if (snapshots == null || limb == null) return null;
            return snapshots.FirstOrDefault(s => s != null && s.transformPath == GetPath(limb.transform));
        }

        private void CheckLimbs()
        {
            if (!Can || person == null || snapshots == null) return;

            var damaged = new List<LimbBehaviour>();
            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb == null || locked.Contains(limb)) continue;
                if (NeedsRegenFull(limb) && SnapOf(limb) != null)
                    damaged.Add(limb);
            }
            if (damaged.Count == 0) return;

            var canAfford = new List<LimbBehaviour>();
            foreach (var limb in damaged)
            {
                float cost = CalculateLimbCost(limb);
                if (CanAffordRegeneration(cost))
                    canAfford.Add(limb);
                else if (debugMode)
                    Debug.Log($"[RCT] Недостаточно энергии для {limb.name}. Требуется: {cost:F0}");
            }

            if (canAfford.Count == 0) return;

            foreach (var l in canAfford) locked.Add(l);
            foreach (var l in canAfford)
                if (showPlaceholders) SpawnPlaceholder(l);

            if (!processingQueue)
                StartCoroutine(ProcessBatch(canAfford));
        }

        private float CalculateTotalCost(List<LimbBehaviour> limbs)
        {
            float total = 0f;
            foreach (var limb in limbs)
            {
                if (limb?.PhysicalBehaviour != null)
                {
                    total += limb.PhysicalBehaviour.TrueInitialMass * regenerationCostPerMass;
                }
            }
            return total;
        }

        private float CalculateLimbCost(LimbBehaviour limb)
        {
            if (limb?.PhysicalBehaviour != null)
            {
                return limb.PhysicalBehaviour.TrueInitialMass * regenerationCostPerMass;
            }
            return 0f;
        }

        private bool CanAffordRegeneration(float cost)
        {
            if (cursedEnergySystem == null) return true;
            return cursedEnergySystem.mage >= cost;
        }

        private bool ConsumeEnergy(float cost)
        {
            if (cursedEnergySystem == null) return true;
            return cursedEnergySystem.minus(cost);
        }

        private bool NeedsRegenFull(LimbBehaviour limb)
        {
            if (limb == null) return false;

            if (limb.PhysicalBehaviour != null && limb.PhysicalBehaviour.isDisintegrated) return true;

            if (limb.IsDismembered) return true;

            if (!limb.NodeBehaviour.IsRoot)
            {
                if (limb.Joint == null || limb.Joint.connectedBody == null)
                {
                    LimbSnapshot snap = SnapOf(limb);
                    if (snap != null && snap.hasJoint)
                        return true;
                }
            }

            return false;
        }

        private bool NeedsRegen(LimbBehaviour limb)
        {
            return NeedsRegenFull(limb);
        }

        private void SpawnPlaceholder(LimbBehaviour limb)
        {
            try
            {
                if (placeholders.ContainsKey(limb)) return;
                LimbSnapshot snap = SnapOf(limb);

                Transform parentTransform = null;
                Vector3 spawnPos = limb.transform.position;

                if (snap != null && snap.hasJoint)
                {
                    LimbBehaviour connBody = LimbByPath(snap.jointConnectedBodyPath);
                    if (connBody != null)
                    {
                        parentTransform = connBody.transform;
                        spawnPos = connBody.transform.TransformPoint(snap.jointConnectedAnchor);
                    }
                }
                else if (snap != null)
                {
                    foreach (var neighborPath in snap.connectedLimbPaths)
                    {
                        LimbBehaviour neighbor = LimbByPath(neighborPath);
                        if (neighbor != null && !NeedsRegen(neighbor))
                        {
                            parentTransform = neighbor.transform;
                            spawnPos = neighbor.transform.position;
                            break;
                        }
                    }
                }

                if (parentTransform == null) return;

                GameObject ph = new GameObject($"placeholder_{limb.name}");
                ph.transform.SetParent(parentTransform);
                ph.transform.position = spawnPos;
                ph.transform.rotation = parentTransform.rotation;

                var origSr = limb.GetComponent<SpriteRenderer>();
                if (origSr != null && origSr.sprite != null)
                {
                    SpriteRenderer sr = ph.AddComponent<SpriteRenderer>();
                    sr.sprite = origSr.sprite;
                    sr.color = new Color(1f, 1f, 1f, 0.3f);
                    sr.sortingLayerName = origSr.sortingLayerName;
                    sr.sortingOrder = origSr.sortingOrder;
                    StartCoroutine(PulsePlaceholder(sr));
                }
                placeholders[limb] = ph;
            }
            catch (Exception e) { if (debugMode) Debug.LogWarning($"[RCT] SpawnPlaceholder: {e.Message}"); }
        }

        private IEnumerator PulsePlaceholder(SpriteRenderer sr)
        {
            float t = 0f;
            while (sr != null)
            {
                t += Time.deltaTime * 2f;
                float a = Mathf.Lerp(0.1f, 0.4f, (Mathf.Sin(t) + 1f) * 0.5f);
                sr.color = new Color(1f, 1f, 1f, a);
                yield return null;
            }
        }

        private void RemovePlaceholder(LimbBehaviour limb)
        {
            if (placeholders.TryGetValue(limb, out GameObject ph))
            {
                if (ph != null) Destroy(ph);
                placeholders.Remove(limb);
            }
        }

        private List<LimbBehaviour> TopologicalSort(List<LimbBehaviour> batch)
        {
            var result = new List<LimbBehaviour>();
            var inBatch = new HashSet<LimbBehaviour>(batch);
            var visited = new HashSet<LimbBehaviour>();

            void Visit(LimbBehaviour limb)
            {
                if (!inBatch.Contains(limb) || visited.Contains(limb)) return;
                visited.Add(limb);
                LimbSnapshot snap = SnapOf(limb);
                if (snap != null && !string.IsNullOrEmpty(snap.jointConnectedBodyPath))
                {
                    LimbBehaviour parent = LimbByPath(snap.jointConnectedBodyPath);
                    if (parent != null && inBatch.Contains(parent)) Visit(parent);
                }
                result.Add(limb);
            }

            foreach (var l in batch)
            {
                LimbSnapshot s = SnapOf(l);
                if (s != null && s.isRoot) Visit(l);
            }
            foreach (var l in batch) Visit(l);

            return result;
        }

        private IEnumerator ProcessBatch(List<LimbBehaviour> batch)
        {
            processingQueue = true;
            List<LimbBehaviour> sorted = TopologicalSort(batch);
            yield return new WaitForSeconds(regenerationDelay);

            var regenedParents = new HashSet<LimbBehaviour>();
            int regeneratedCount = 0;
            float totalEnergySpent = 0f;

            foreach (LimbBehaviour limb in sorted)
            {
                if (limb == null) continue;

                RemovePlaceholder(limb);

                float limbCost = CalculateLimbCost(limb);

                if (!ConsumeEnergy(limbCost))
                {
                    if (debugMode) Debug.Log($"[RCT] Недостаточно энергии для {limb.name}. Требуется: {limbCost:F0}. Пропускаем.");
                    locked.Remove(limb);
                    continue;
                }

                totalEnergySpent += limbCost;

                LimbSnapshot snap = SnapOf(limb);
                if (snap != null) snap.RefreshVisuals(limb);

                if (snap != null && snap.hasJoint)
                {
                    LimbBehaviour parent = ResolveParent(limb, snap);
                    if (parent != null && NeedsRegen(parent) && !locked.Contains(parent))
                    {
                        float parentCost = CalculateLimbCost(parent);

                        if (!ConsumeEnergy(parentCost))
                        {
                            if (debugMode) Debug.Log($"[RCT] Недостаточно энергии для родителя {parent.name}. Пропускаем.");
                            locked.Remove(limb);
                            continue;
                        }

                        totalEnergySpent += parentCost;

                        if (debugMode) Debug.Log($"[RCT] Принудительный реген родителя {parent.name} для {limb.name}");
                        locked.Add(parent);
                        RemovePlaceholder(parent);
                        LimbSnapshot parentSnap = SnapOf(parent);
                        if (parentSnap != null) parentSnap.RefreshVisuals(parent);
                        try { RegenerateLimb(parent); }
                        catch (Exception e) { Debug.LogError($"[RCT] Predregen {parent.name}: {e.Message}"); }
                        regenedParents.Add(parent);
                        regeneratedCount++;
                        yield return new WaitForFixedUpdate();
                        yield return new WaitForFixedUpdate();
                    }
                }

                try { RegenerateLimb(limb); regeneratedCount++; }
                catch (Exception e) { Debug.LogError($"[RCT] Ошибка {limb?.name}: {e.Message}\n{e.StackTrace}"); }
                regenedParents.Add(limb);

                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
            }

            if (regeneratedCount > 0)
            {
                if (debugMode) Debug.Log($"[RCT] Регенерировано {regeneratedCount} конечностей. Потрачено энергии: {totalEnergySpent:F0}");
            }

            try { NoChildCollide(person.gameObject); } catch { }

            RestoreStanding();

            foreach (var l in batch) locked.Remove(l);
            processingQueue = false;

            StartCoroutine(CascadeChildRegen(regenedParents));
        }

        private void RestoreStanding()
        {
            try
            {
                if (person == null || person.Limbs == null) return;

                foreach (LimbBehaviour limb in person.Limbs)
                {
                    if (limb == null) continue;

                    limb.Health = limb.InitialHealth;
                    limb.Numbness = 0f;
                    limb.Broken = false;

                    if (limb.CirculationBehaviour != null)
                    {
                        limb.HealBone();
                        limb.CirculationBehaviour.HealBleeding();
                        limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                        limb.CirculationBehaviour.BloodFlow = 1f;
                    }

                    limb.IsOnFloor = false;

                    try
                    {
                        if (limb.CirculationBehaviour != null)
                        {
                            limb.CirculationBehaviour.AddLiquid(
                                limb.GetOriginalBloodType(),
                                Mathf.Max(0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType())));
                        }
                    }
                    catch { }

                    limb.BruiseCount = 0;
                    if (limb.CirculationBehaviour != null)
                    {
                        limb.CirculationBehaviour.GunshotWoundCount = 0;
                        limb.CirculationBehaviour.StabWoundCount = 0;
                    }
                    limb.LungsPunctured = false;

                    LimbSnapshot snap = SnapOf(limb);
                    if (snap != null)
                        limb.OriginalJointLimits = snap.originalJointLimits;

                    if (snap != null && !string.IsNullOrEmpty(snap.nearestLimbToBrainPath))
                    {
                        LimbBehaviour nlb = LimbByPath(snap.nearestLimbToBrainPath);
                        if (nlb != null) limb.NearestLimbToBrain = nlb;
                    }
                }

                person.Consciousness = 1f;
                person.ShockLevel = 0f;
                person.PainLevel = 0f;
                person.OxygenLevel = 1f;
                person.AdrenalineLevel = 1f;
                person.Braindead = false;
                person.BrainDamaged = false;
                person.BrainDamagedTime = 0f;
                person.SeizureTime = 0f;

                RestorePoses();

                StartCoroutine(RefreshFloorStateDelayed());

                if (debugMode) Debug.Log("[RCT] Standing restored.");
            }
            catch (Exception e)
            {
                if (debugMode) Debug.LogWarning($"[RCT] RestoreStanding: {e.Message}");
            }
        }

        private IEnumerator RefreshFloorStateDelayed()
        {
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            if (person == null || person.Limbs == null) yield break;

            foreach (var limb in person.Limbs)
            {
                if (limb?.PhysicalBehaviour != null)
                {
                    limb.IsOnFloor = limb.PhysicalBehaviour.IsTouchingSomething;
                }
            }
        }

        private void RestorePoses()
        {
            try
            {
                var poses = person.Poses;
                if (poses == null) return;

                foreach (LimbBehaviour limb in person.Limbs)
                {
                    if (limb == null) continue;
                    LimbSnapshot snap = SnapOf(limb);
                    if (snap == null) continue;

                    for (int i = 0; i < snap.poseIndices.Length; i++)
                    {
                        int poseIdx = snap.poseIndices[i];
                        int angleIdx = snap.poseAngleIndices[i];
                        if (poseIdx < 0 || poseIdx >= poses.Count) continue;
                        if (angleIdx < 0) continue;
                    }
                }
            }
            catch (Exception e)
            {
                if (debugMode) Debug.LogWarning($"[RCT] RestorePoses: {e.Message}");
            }
        }

        private IEnumerator CascadeChildRegen(HashSet<LimbBehaviour> regenedParents)
        {
            yield return new WaitForSeconds(0.1f);

            var toRegen = new List<LimbBehaviour>();

            foreach (LimbBehaviour parent in regenedParents)
            {
                LimbSnapshot snap = SnapOf(parent);
                if (snap == null) continue;

                foreach (string childPath in snap.attachedHingePaths)
                {
                    LimbBehaviour child = LimbByPath(childPath);
                    if (child == null || locked.Contains(child)) continue;
                    if (SnapOf(child) == null) continue;
                    if (!toRegen.Contains(child)) toRegen.Add(child);
                }

                int parentDist = snap.distanceToBrain;
                foreach (string neighborPath in snap.connectedLimbPaths)
                {
                    LimbBehaviour neighbor = LimbByPath(neighborPath);
                    if (neighbor == null || locked.Contains(neighbor)) continue;
                    if (!NeedsRegen(neighbor) || SnapOf(neighbor) == null) continue;
                    LimbSnapshot nSnap = SnapOf(neighbor);
                    if (nSnap != null && nSnap.distanceToBrain > parentDist)
                        if (!toRegen.Contains(neighbor)) toRegen.Add(neighbor);
                }

                string parentPath = GetPath(parent.transform);
                foreach (LimbSnapshot s in snapshots)
                {
                    if (s == null || s.isRoot) continue;
                    if (s.jointConnectedBodyPath != parentPath) continue;
                    LimbBehaviour child = LimbByPath(s.transformPath);
                    if (child == null || locked.Contains(child)) continue;
                    if (!NeedsRegen(child) || SnapOf(child) == null) continue;
                    if (!toRegen.Contains(child)) toRegen.Add(child);
                }
            }

            if (toRegen.Count == 0) yield break;

            var canAfford = new List<LimbBehaviour>();
            foreach (var limb in toRegen)
            {
                float cost = CalculateLimbCost(limb);
                if (CanAffordRegeneration(cost))
                    canAfford.Add(limb);
                else if (debugMode)
                    Debug.Log($"[RCT] Каскад: недостаточно энергии для {limb.name}. Требуется: {cost:F0}");
            }

            if (canAfford.Count == 0) yield break;

            if (debugMode) Debug.Log($"[RCT] Каскад: {canAfford.Count} дочерних конечностей.");

            foreach (var l in canAfford) locked.Add(l);
            foreach (var l in canAfford)
                if (showPlaceholders) SpawnPlaceholder(l);

            StartCoroutine(ProcessBatch(canAfford));
        }

        public void RegenerateLimb(LimbBehaviour limb)
        {
            if (limb == null) return;
            if (!Can) return;
            LimbSnapshot snap = SnapOf(limb);
            if (snap == null) { Debug.LogWarning($"[RCT] Нет снимка: {limb.name}"); return; }

            ResetLimbState(limb, snap);
            RestoreColliders(limb, snap);
            RestoreConnections(limb, snap);

            if (snap.hasJoint)
                RestoreJoint(limb, snap);

            RestoreChildJoints(limb, snap);

            try { NoChildCollide(person.gameObject); } catch { }
            try { if (limb.TryGetComponent(out GoreStringBehaviour g)) g.DestroyJoint(); } catch { }
            try { if (limb.TryGetComponent(out GripBehaviour g)) g.DropObject(); } catch { }

            ModAPI.CreateParticleEffect("BloodExplosion", limb.transform.position);

            if (debugMode) Debug.Log($"[RCT] ✓ {limb.name}");
        }

        private void RestoreChildJoints(LimbBehaviour parentLimb, LimbSnapshot snap)
        {
            try
            {
                var parentRb = parentLimb.GetComponent<Rigidbody2D>();
                if (parentRb == null) return;

                string parentPath = GetPath(parentLimb.transform);

                foreach (LimbSnapshot childSnap in snapshots)
                {
                    if (childSnap == null) continue;
                    if (childSnap.jointConnectedBodyPath != parentPath) continue;

                    LimbBehaviour child = LimbByPath(childSnap.transformPath);
                    if (child == null) continue;
                    if (NeedsRegen(child)) continue;

                    if (child.Joint != null && child.Joint.connectedBody != parentRb)
                    {
                        child.Joint.connectedBody = parentRb;
                        child.IsDismembered = false;
                        if (debugMode) Debug.Log($"[RCT] Переподключён {child.name} → {parentLimb.name}");
                    }
                    else if (child.Joint == null)
                    {
                        HingeJoint2D newJoint = child.gameObject.AddComponent<HingeJoint2D>();
                        newJoint.autoConfigureConnectedAnchor = false;
                        newJoint.anchor = childSnap.jointAnchor;
                        newJoint.connectedAnchor = childSnap.jointConnectedAnchor;
                        newJoint.breakForce = childSnap.jointBreakForce;
                        newJoint.breakTorque = childSnap.jointBreakTorque;
                        newJoint.limits = childSnap.jointLimits;
                        newJoint.useLimits = childSnap.jointUseLimits;
                        newJoint.useMotor = true;
                        newJoint.motor = new JointMotor2D { maxMotorTorque = childSnap.motorStrength, motorSpeed = 0f };
                        newJoint.connectedBody = parentRb;
                        child.Joint = newJoint;
                        child.HasJoint = true;
                        child.IsDismembered = false;
                        child.BreakingThreshold = childSnap.breakingThreshold;
                        InvokeAfterDelay(2f, () => { if (newJoint) newJoint.autoConfigureConnectedAnchor = true; });
                        if (debugMode) Debug.Log($"[RCT] Создан новый джоинт {child.name} → {parentLimb.name}");
                    }
                }
            }
            catch (Exception e)
            {
                if (debugMode) Debug.LogWarning($"[RCT] RestoreChildJoints: {e.Message}");
            }
        }

        private void ResetLimbState(LimbBehaviour limb, LimbSnapshot snap)
        {
            try
            {
                CacheReflection();
                foreach (var p in limb.PhysicalBehaviour.penetrations.ToList())
                    _destroyStab?.Invoke(limb.PhysicalBehaviour, new object[] { p });
                foreach (var vp in limb.PhysicalBehaviour.victimPenetrations.ToList())
                {
                    vp.Active = false;
                    limb.PhysicalBehaviour.stabWoundCount--;
                    limb.PhysicalBehaviour.beingStabbedBy?.Remove(limb.PhysicalBehaviour);
                    vp.Stabber?.penetrations?.Remove(vp);
                    _undoPen?.Invoke(limb.PhysicalBehaviour, new object[] { vp });
                }
                limb.PhysicalBehaviour.victimPenetrations.Clear();
            }
            catch { }

            foreach (var c in limb.GetComponentsInChildren<Collider2D>()) c.enabled = true;
            foreach (var r in limb.GetComponentsInChildren<Renderer>()) r.enabled = true;
            foreach (var rb in limb.GetComponentsInChildren<Rigidbody2D>())
            {
                rb.simulated = true;
            }

            try { if (limb.TryGetComponent(out FreezeBehaviour f)) Destroy(f); } catch { }

            limb.SkinMaterialHandler.damagePoints = new Vector4[limb.SkinMaterialHandler.damagePoints.Length];
            limb.SkinMaterialHandler.damagePointTimeStamps = new float[limb.SkinMaterialHandler.damagePointTimeStamps.Length];
            limb.SkinMaterialHandler.currentDamagePointCount = 0;
            limb.SkinMaterialHandler.Sync();

            try { ClearOnCollisionBuffer(limb.PhysicalBehaviour); } catch { }

            try
            {
                var status = GetF<GameObject>(limb, "myStatus");
                if (status != null && Global.main.ShowLimbStatus) status.SetActive(true);
            }
            catch { }

            limb.gameObject.SetActive(true);
            limb.PhysicalBehaviour.isDisintegrated = false;
            limb.IsDismembered = false;
            limb.Broken = false;
            limb.BreakingThreshold = snap.breakingThreshold;
        }

        private void RestoreColliders(LimbBehaviour limb, LimbSnapshot snap)
        {
            if (snap.colliders == null || snap.colliders.Length == 0) return;

            foreach (var col in limb.GetComponents<Collider2D>())
                try { Destroy(col); } catch { }

            foreach (var colData in snap.colliders)
            {
                Collider2D newCol = null;
                if (colData.typeName == "BoxCollider2D") newCol = limb.gameObject.AddComponent<BoxCollider2D>();
                else if (colData.typeName == "CircleCollider2D") newCol = limb.gameObject.AddComponent<CircleCollider2D>();
                else if (colData.typeName == "PolygonCollider2D") newCol = limb.gameObject.AddComponent<PolygonCollider2D>();
                else if (colData.typeName == "CapsuleCollider2D") newCol = limb.gameObject.AddComponent<CapsuleCollider2D>();
                if (newCol != null) colData.ApplyTo(newCol);
            }
        }

        private static void ClearOnCollisionBuffer(PhysicalBehaviour pb)
        {
            var array = (object[])typeof(PhysicalBehaviour)
                .GetField("onCollisionStayBuffer", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                ?.GetValue(pb);
            if (array == null) return;
            for (int i = 0; i < array.Length; i++) array[i] = null;
            typeof(PhysicalBehaviour)
                .GetField("onCollisionStayBuffer", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                ?.SetValue(pb, array);
        }

        private void RestoreConnections(LimbBehaviour limb, LimbSnapshot snap)
        {
            limb.ConnectedLimbs = new List<LimbBehaviour>();
            foreach (string path in snap.connectedLimbPaths)
            {
                LimbBehaviour cl = LimbByPath(path);
                if (cl == null) continue;
                cl.IsDismembered = false;
                if (!limb.ConnectedLimbs.Contains(cl)) limb.ConnectedLimbs.Add(cl);
                if (!cl.ConnectedLimbs.Contains(limb)) cl.ConnectedLimbs.Add(limb);
            }

            limb.SkinMaterialHandler.adjacentLimbs = snap.adjacentLimbPaths
                .Select(p => LimbByPath(p)).Where(l => l != null)
                .Select(l => l.SkinMaterialHandler).ToArray();
            try { limb.SkinMaterialHandler.Sync(); } catch { }

            var pushList = new List<CirculationBehaviour>();
            foreach (string path in snap.pushToPaths)
            {
                LimbBehaviour pl = LimbByPath(path);
                if (pl == null) continue;
                pushList.Add(pl.CirculationBehaviour);
                if (pl.gameObject.activeSelf) pl.CirculationBehaviour.IsDisconnected = false;
            }
            limb.CirculationBehaviour.PushesTo = pushList.ToArray();
            limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
            limb.CirculationBehaviour.IsDisconnected = false;

            if (!string.IsNullOrEmpty(snap.sourcePath))
            {
                LimbBehaviour src = LimbByPath(snap.sourcePath);
                if (src != null) limb.CirculationBehaviour.Source = src.CirculationBehaviour;
            }

            limb.NodeBehaviour.Connections = snap.nodeConnectionPaths
                .Select(p => LimbByPath(p)).Where(l => l != null)
                .Select(l => l.NodeBehaviour).ToArray();

            foreach (var kv in snap.nodeIndexInNeighbour)
            {
                LimbBehaviour nb = LimbByPath(kv.Key);
                if (nb == null) continue;
                if (kv.Value >= 0 && kv.Value < nb.NodeBehaviour.Connections.Length)
                    nb.NodeBehaviour.Connections[kv.Value] = limb.NodeBehaviour;
            }

            limb.NodeBehaviour.Value = snap.nodeValue;
            limb.NodeBehaviour.IsRoot = snap.isRoot;
            limb.NodeBehaviour.RootPropagation();
            limb.IsDismembered = false;

            if (!string.IsNullOrEmpty(snap.nearestLimbToBrainPath))
            {
                LimbBehaviour nlb = LimbByPath(snap.nearestLimbToBrainPath);
                if (nlb != null) limb.NearestLimbToBrain = nlb;
            }
        }

        private LimbBehaviour ResolveParent(LimbBehaviour limb, LimbSnapshot snap)
        {
            if (snap == null || !snap.hasJoint) return null;

            LimbBehaviour direct = LimbByPath(snap.jointConnectedBodyPath);
            if (direct != null && direct.gameObject.activeSelf && !NeedsRegen(direct))
                return direct;

            return FindNearestLiveAncestor(snap.jointConnectedBodyPath);
        }

        private void RestoreJoint(LimbBehaviour limb, LimbSnapshot snap)
        {
            if (!snap.hasJoint) return;

            LimbBehaviour probablyGoodLimb = null;
            try
            {
                probablyGoodLimb = snap.attachedHingePaths
                    .Select(p => LimbByPath(p))
                    .FirstOrDefault(l => l != null && l.gameObject.activeSelf);
            }
            catch { }

            if (probablyGoodLimb != null)
            {
                limb.transform.position = probablyGoodLimb.transform.position;
                HingeJoint2D childJoint = GetOrCreateJoint(probablyGoodLimb);
                if (childJoint != null)
                {
                    LimbSnapshot childSnap = SnapOf(probablyGoodLimb);
                    if (childSnap != null)
                    {
                        childJoint.autoConfigureConnectedAnchor = false;
                        childJoint.anchor = childSnap.jointAnchor;
                        childJoint.connectedAnchor = childSnap.jointConnectedAnchor;
                        childJoint.breakForce = childSnap.jointBreakForce;
                        childJoint.breakTorque = childSnap.jointBreakTorque;
                        childJoint.limits = childSnap.jointLimits;
                        childJoint.useLimits = childSnap.jointUseLimits;
                        childJoint.useMotor = true;
                        childJoint.motor = new JointMotor2D { maxMotorTorque = probablyGoodLimb.MotorStrength, motorSpeed = 0f };
                        limb.transform.rotation = Quaternion.Euler(0f, 0f, probablyGoodLimb.PhysicalBehaviour.rigidbody.rotation);
                        childJoint.connectedBody = limb.PhysicalBehaviour.rigidbody;
                        probablyGoodLimb.Joint = childJoint;
                        probablyGoodLimb.HasJoint = true;
                        probablyGoodLimb.IsDismembered = false;
                        probablyGoodLimb.BreakingThreshold = childSnap.breakingThreshold;
                    }
                    try { if (probablyGoodLimb.TryGetComponent(out GoreStringBehaviour g)) g.DestroyJoint(); } catch { }
                    InvokeAfterDelay(2f, () => { if (childJoint) childJoint.autoConfigureConnectedAnchor = true; });
                }
            }

            LimbBehaviour connBody = ResolveParent(limb, snap);
            if (connBody == null || !connBody.gameObject.activeSelf)
            {
                if (debugMode) Debug.LogWarning($"[RCT] {limb.name}: не найден живой родитель.");
                return;
            }

            if (limb.Joint != null)
            {
                try { Destroy(limb.Joint); } catch { }
                limb.Joint = null;
                limb.HasJoint = false;
            }

            limb.transform.position = connBody.transform.position;
            limb.transform.rotation = Quaternion.Euler(0f, 0f, connBody.PhysicalBehaviour.rigidbody.rotation);

            HingeJoint2D joint = limb.gameObject.AddComponent<HingeJoint2D>();
            joint.autoConfigureConnectedAnchor = false;
            joint.anchor = snap.jointAnchor;
            joint.connectedAnchor = snap.jointConnectedAnchor;
            joint.breakForce = snap.jointBreakForce;
            joint.breakTorque = snap.jointBreakTorque;
            joint.limits = snap.jointLimits;
            joint.useLimits = snap.jointUseLimits;
            joint.useMotor = true;
            joint.motor = new JointMotor2D { maxMotorTorque = snap.motorStrength, motorSpeed = 0f };
            limb.BreakingThreshold = snap.breakingThreshold;
            joint.connectedBody = connBody.PhysicalBehaviour.rigidbody;
            limb.Joint = joint;
            limb.HasJoint = true;
            limb.IsDismembered = false;

            InvokeAfterDelay(2f, () => { if (joint) joint.autoConfigureConnectedAnchor = true; });

            if (debugMode) Debug.Log($"[RCT] {limb.name} → joint к {connBody.name}");
        }

        private HingeJoint2D GetOrCreateJoint(LimbBehaviour limb)
        {
            if (limb.Joint != null) return limb.Joint;
            LimbSnapshot snap = SnapOf(limb);
            if (snap != null && snap.hasJoint)
            {
                limb.Joint = limb.gameObject.AddComponent<HingeJoint2D>();
                limb.HasJoint = true;
                return limb.Joint;
            }
            return null;
        }

        private LimbBehaviour FindNearestLiveAncestor(string startPath)
        {
            string current = startPath;
            int depth = 0;
            while (!string.IsNullOrEmpty(current) && depth < 10)
            {
                LimbBehaviour c = LimbByPath(current);
                if (c != null && c.gameObject.activeSelf && !NeedsRegen(c)) return c;
                LimbSnapshot ps = snapshots?.FirstOrDefault(s => s != null && s.transformPath == current);
                if (ps == null) break;
                current = ps.jointConnectedBodyPath;
                depth++;
            }
            return null;
        }

        private static void CacheReflection()
        {
            if (_destroyStab != null) return;
            _destroyStab = typeof(PhysicalBehaviour).GetMethod("DestroyStabJoint", BindingFlags.NonPublic | BindingFlags.Instance);
            _undoPen = typeof(PhysicalBehaviour).GetMethod("UndoPenetrationNoCollision", BindingFlags.NonPublic | BindingFlags.Instance);
        }

        private static T GetF<T>(object obj, string name)
        {
            const BindingFlags f = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static;
            var fi = obj.GetType().GetField(name, f);
            if (fi != null) return (T)fi.GetValue(obj);
            var pi = obj.GetType().GetProperty(name, f);
            if (pi != null) return (T)pi.GetValue(obj);
            return default;
        }

        private void InvokeAfterDelay(float delay, System.Action action)
            => StartCoroutine(InvokeAfterDelayCoroutine(delay, action));

        private IEnumerator InvokeAfterDelayCoroutine(float delay, System.Action action)
        {
            yield return new WaitForSeconds(delay);
            try { action?.Invoke(); } catch { }
        }

        private void NoChildCollide(GameObject go, bool ignore = true)
        {
            Collider2D[] cols = go.GetComponentsInChildren<Collider2D>();
            for (int i = 0; i < cols.Length; i++)
                for (int j = i + 1; j < cols.Length; j++)
                    if (cols[i] && cols[j])
                        Physics2D.IgnoreCollision(cols[i], cols[j], ignore);
        }

        public void RegenerateAll()
        {
            if (!Can) return;
            if (person == null || snapshots == null) return;

            var damaged = person.Limbs
                .Where(l => l != null && !locked.Contains(l) && NeedsRegen(l) && SnapOf(l) != null)
                .ToList();
            if (damaged.Count == 0) return;

            var canAfford = damaged.Where(l => CanAffordRegeneration(CalculateLimbCost(l))).ToList();
            if (canAfford.Count == 0)
            {
                if (debugMode) Debug.Log($"[RCT] Недостаточно энергии ни для одного лимба.");
                return;
            }

            foreach (var l in canAfford)
            {
                locked.Add(l);
                if (showPlaceholders) SpawnPlaceholder(l);
            }
            StartCoroutine(ProcessBatch(canAfford));
        }

        public void ManualRegenerate(LimbBehaviour limb)
        {
            if (!Can) return;
            if (limb == null || locked.Contains(limb)) return;

            float cost = CalculateLimbCost(limb);
            if (!CanAffordRegeneration(cost))
            {
                if (debugMode) Debug.Log($"[RCT] Недостаточно энергии для регенерации. Требуется: {cost:F0}");
                return;
            }

            locked.Add(limb);
            if (showPlaceholders) SpawnPlaceholder(limb);
            StartCoroutine(ProcessBatch(new List<LimbBehaviour> { limb }));
        }

        public void SetHealthRegeneration(bool enabled)
        {
            enableHealthRegen = enabled;
        }
    }

    public class CursedEnergySystem : MonoBehaviour
    {
        [Header("Energy Settings")]
        public float mage = 40000f;
        public float initalmage = 40000f;
        public float mageplus = 100f;
        public Color color = new Color(0.36f, 0.93f, 1f);
        public bool curse = false;
        private GameObject uiRoot;
        public float followSpeed = 15f;
        private LimbBehaviour targetLimb;

        private TextMeshPro text;
        private GameObject textObject;
        private GameObject fillBarContainer;
        private GameObject fillBar;
        private Transform head;
        private PersonBehaviour person;

        private bool curseDeathTriggered = false;

        void Start()
        {
            person = transform.root.GetComponent<PersonBehaviour>();
            if (person == null)
            {
                Debug.LogError("[CursedEnergy] PersonBehaviour not found!");
                enabled = false;
                return;
            }

            head = transform.root.Find("Head");
            mage = initalmage;

            StartCoroutine(DelayedInitialize());
            StartCoroutine(RegenerateMana());
        }

        private IEnumerator DelayedInitialize()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

            InitializeUIRoot();
            InitializeTextDisplay();
            InitializeFillBar();
        }

        private void InitializeUIRoot()
        {
            uiRoot = new GameObject("CE_UIRoot");
            uiRoot.transform.position = transform.root.position;

            uiRoot.AddComponent<ExistInDetailView>();
        }

        private void InitializeTextDisplay()
        {
            if (uiRoot == null) return;

            textObject = new GameObject("CE_TextDisplay");
            textObject.transform.SetParent(uiRoot.transform);
            textObject.transform.localPosition = new Vector3(0f, 0.2f, 0f);
            textObject.transform.localRotation = Quaternion.identity;
            textObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

            text = textObject.AddComponent<TextMeshPro>();
            text.text = $"CE: {(int)mage}/{(int)initalmage}";
            text.alignment = TextAlignmentOptions.Center;
            text.color = color;
            text.fontSize = 5;

            textObject.AddComponent<ExistInDetailView>();
        }

        private void InitializeFillBar()
        {
            if (uiRoot == null) return;

            fillBarContainer = new GameObject("CE_FillBarContainer");
            fillBarContainer.transform.SetParent(uiRoot.transform);
            fillBarContainer.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            fillBarContainer.transform.localScale = new Vector3(0.03f, 0.02f, 0.02f);
            fillBarContainer.transform.localRotation = Quaternion.identity;
            fillBarContainer.AddComponent<ExistInDetailView>();

            GameObject barBackground = CreateBarSegment("BarBackground", new Vector3(30f, 3f, 0.1f), new Color(0.2f, 0.2f, 0.2f, 0.8f));
            fillBar = CreateBarSegment("FillBar", new Vector3(30f, 3f, 0.2f), color);

            fillBar.GetComponent<MeshRenderer>().sortingOrder += 1;
        }

        private GameObject CreateBarSegment(string name, Vector3 scale, Color color)
        {
            GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
            segment.name = name;

            var collider = segment.GetComponent<Collider>();
            if (collider != null)
                Destroy(collider);

            segment.transform.SetParent(fillBarContainer.transform);
            segment.transform.localPosition = Vector3.zero;
            segment.transform.localRotation = Quaternion.identity;
            segment.transform.localScale = scale;

            SetRendererColor(segment, color);
            segment.AddComponent<ExistInDetailView>();

            return segment;
        }

        public void SetRendererColor(GameObject obj, Color color)
        {
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material material = new Material(Shader.Find("Sprites/Default"));
                renderer.material = material;
                renderer.material.color = color;
            }
        }

        void Update()
        {
            if (text != null)
            {
                text.text = $"CE: {(int)mage}/{(int)initalmage}";
            }

            if (!IsAlive())
            {
                mage = 0f;
            }

            if (mage <= 0)
            {
                if (curse && !curseDeathTriggered)
                {
                    curseDeathTriggered = true;
                    TriggerCursedDecay();
                }
            }
            else
            {
                curseDeathTriggered = false;
            }

            UpdateFillBar();
            UpdateUIFollow();
        }

        private LimbBehaviour GetBestLimb()
        {
            if (person?.Limbs == null) return null;

            for (int i = 0; i < person.Limbs.Length; i++)
            {
                var limb = person.Limbs[i];
                if (!limb.PhysicalBehaviour.isDisintegrated && !limb.IsDismembered)
                {
                    return limb;
                }
            }

            return null;
        }

        private void UpdateUIFollow()
        {
            if (uiRoot == null) return;

            targetLimb = GetBestLimb();

            if (targetLimb == null) return;

            Vector3 targetPos = targetLimb.transform.position + new Vector3(0f, 0.3f, 0f);

            uiRoot.transform.position = Vector3.Lerp(
                uiRoot.transform.position,
                targetPos,
                Time.deltaTime * followSpeed
            );
        }

        private void TriggerCursedDecay()
        {
            if (person?.Limbs == null) return;

            foreach (var limb in person.Limbs)
            {
                if (limb == null) continue;

                StartCoroutine(SpawnDarkDecayDelayed(limb.gameObject, UnityEngine.Random.Range(0f, 0.4f)));
            }

            Debug.Log("[CursedEnergy] Cursed decay triggered on all limbs");
        }

        private IEnumerator SpawnDarkDecayDelayed(GameObject target, float delay)
        {
            if (delay > 0f)
                yield return new WaitForSeconds(delay);

            if (target == null) yield break;

            target.AddComponent<DarkDecayImpact>();
        }

        private bool IsAlive()
        {
            if (curse) return true;
            if (person == null || person.Limbs == null || person.Limbs.Length < 3)
                return false;

            return !person.Limbs[0].PhysicalBehaviour.isDisintegrated && !person.Limbs[0].IsDismembered &&
                   !person.Limbs[1].PhysicalBehaviour.isDisintegrated && !person.Limbs[1].IsDismembered &&
                   !person.Limbs[2].PhysicalBehaviour.isDisintegrated && !person.Limbs[2].IsDismembered;
        }

        private void UpdateFillBar()
        {
            if (fillBar == null) return;

            float fillAmount = Mathf.Clamp01(mage / initalmage);
            fillBar.transform.localScale = new Vector3(30f * fillAmount, 3f, 0.2f);
            fillBar.transform.localPosition = new Vector3((fillAmount - 1f) * 15f, 0f, 0f);
        }

        private IEnumerator RegenerateMana()
        {
            while (true)
            {
                yield return new WaitForSeconds(0.1f);
                if (IsAlive() && mage < initalmage)
                {
                    mage = Mathf.Min(mage + mageplus, initalmage);
                }
            }
        }

        public bool minus(float cost)
        {
            if (mage >= cost)
            {
                mage -= cost;
                Debug.Log($"[CursedEnergy] Энергия уменьшена на {cost:F0}. Осталось: {mage:F0}");
                return true;
            }

            Debug.Log($"[CursedEnergy] Недостаточно энергии. Требуется: {cost:F0}, доступно: {mage:F0}");
            return false;
        }

        void OnDestroy()
        {
            if (textObject != null)
                Destroy(textObject);
            if (fillBarContainer != null)
                Destroy(fillBarContainer);
        }
    }

    public class DarkDecayImpact : MonoBehaviour
    {
        [Header("Decay Settings")]
        [Range(0.01f, 5f)]
        public float decaySpeed = 2f;
        [Range(0.01f, 0.2f)]
        public float pixelSpawnInterval = 0.01f;
        public float delayBetweenAdds = 0.1f;

        [Header("Fallback Settings")]
        public float fallbackDecayDuration = 2f;
        public float decayDuration = 2f;

        [Header("Collider Settings")]
        public float colliderLifetime = 3f;

        [Header("Dark Decay Settings")]
        [Range(0f, 0.3f)]
        [Tooltip("Яркость тёмного цвета при распаде. 0 = чёрный, 0.15 = тёмно-серый")]
        public float darkBrightness = 0.12f;

        private SpriteRenderer spriteRenderer;
        private Texture2D newTex;
        private Color[] originalPixels;
        private Color[] currentPixels;
        private Rect spriteRect;
        private Vector2 spritePivot;

        private float t = 0f;
        private bool darkFinished = false;
        private bool deletingPixels = false;
        private bool isSpriteMode = false;
        private float fallbackTimer = 0f;
        private bool isInitialized = false;

        void Start()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInParent<SpriteRenderer>();

            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                try
                {
                    InitializeSpriteMode();
                    isSpriteMode = true;
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning("[DarkDecay] Ошибка инициализации спрайт-режима: " + e.Message);
                    isSpriteMode = false;
                }
            }
            else
            {
                isSpriteMode = false;
            }

            isInitialized = true;
        }

        void InitializeSpriteMode()
        {
            Texture2D originalTex = spriteRenderer.sprite.texture;
            if (originalTex == null)
                throw new System.Exception("Texture не найдена в спрайте");

            newTex = new Texture2D(originalTex.width, originalTex.height, TextureFormat.RGBA32, false);
            newTex.filterMode = originalTex.filterMode;
            newTex.wrapMode = originalTex.wrapMode;

            originalPixels = originalTex.GetPixels();
            currentPixels = new Color[originalPixels.Length];
            originalPixels.CopyTo(currentPixels, 0);

            spriteRect = spriteRenderer.sprite.rect;
            spritePivot = spriteRenderer.sprite.pivot;

            Vector2 pivot = spritePivot / spriteRect.size;
            spriteRenderer.sprite = Sprite.Create(newTex, spriteRect, pivot, spriteRenderer.sprite.pixelsPerUnit);
        }

        void Update()
        {
            if (!isInitialized) return;

            if (!isSpriteMode)
            {
                UpdateFallbackDecay();
                return;
            }

            if (!darkFinished)
            {
                UpdateDarkening();
                return;
            }

            if (!deletingPixels)
            {
                StartCoroutine(DeletePixelsRoutine());
                deletingPixels = true;
            }
        }

        void UpdateFallbackDecay()
        {
            fallbackTimer += Time.deltaTime * decaySpeed;

            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                float progress = fallbackTimer / fallbackDecayDuration;
                c.r = Mathf.Lerp(c.r, darkBrightness, progress);
                c.g = Mathf.Lerp(c.g, darkBrightness, progress);
                c.b = Mathf.Lerp(c.b, darkBrightness, progress);
                c.a = Mathf.Lerp(1f, 0f, progress);
                spriteRenderer.color = c;
            }

            if (fallbackTimer >= fallbackDecayDuration)
                Destroy(gameObject);
        }

        void UpdateDarkening()
        {
            if (spriteRenderer == null || newTex == null || originalPixels == null)
                return;

            t += Time.deltaTime * decaySpeed;
            t = Mathf.Clamp01(t);

            for (int i = 0; i < originalPixels.Length; i++)
            {
                Color o = originalPixels[i];
                if (o.a <= 0.01f) continue;

                float g = o.grayscale * darkBrightness;
                Color dark = new Color(g, g, g, o.a);
                currentPixels[i] = Color.Lerp(o, dark, t);
            }

            newTex.SetPixels(currentPixels);
            newTex.Apply();

            if (t >= 1f)
                darkFinished = true;
        }

        IEnumerator DeletePixelsRoutine()
        {
            if (spriteRenderer == null || newTex == null)
            {
                Destroy(gameObject);
                yield break;
            }

            while (true)
            {
                int index = GetRandomAlivePixel();
                if (index == -1) break;

                SpawnDarkPixelParticle(index);
                currentPixels[index].a = 0f;
                newTex.SetPixels(currentPixels);
                newTex.Apply();

                yield return new WaitForSeconds(pixelSpawnInterval);
            }

            Destroy(gameObject);
        }

        int GetRandomAlivePixel()
        {
            List<int> alive = new List<int>();
            for (int i = 0; i < currentPixels.Length; i++)
                if (currentPixels[i].a > 0.01f)
                    alive.Add(i);

            if (alive.Count == 0) return -1;
            return alive[UnityEngine.Random.Range(0, alive.Count)];
        }

        void SpawnDarkPixelParticle(int index)
        {
            if (spriteRenderer == null || newTex == null) return;

            int width = (int)spriteRect.width;

            int x = index % width;
            int y = index / width;

            float pixelsPerUnit = spriteRenderer.sprite.pixelsPerUnit;
            float localX = ((x + 0.5f) / pixelsPerUnit) - (spritePivot.x / pixelsPerUnit);
            float localY = ((y + 0.5f) / pixelsPerUnit) - (spritePivot.y / pixelsPerUnit);

            Vector3 worldPos = spriteRenderer.transform.TransformPoint(new Vector3(localX, localY, 0));

            GameObject go = new GameObject("DarkPixelParticle");
            go.transform.position = worldPos;
            go.transform.rotation = transform.rotation;
            go.layer = gameObject.layer;

            SpriteRenderer particleSprite = go.AddComponent<SpriteRenderer>();
            particleSprite.sortingOrder = spriteRenderer.sortingOrder + 1;

            Color originalColor = currentPixels[index];
            float g = originalColor.grayscale * darkBrightness;
            Color darkColor = new Color(g, g, g, originalColor.a);

            Texture2D pixelTex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            pixelTex.SetPixel(0, 0, darkColor);
            pixelTex.Apply();

            Sprite pixelSprite = Sprite.Create(pixelTex, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, pixelsPerUnit);
            particleSprite.sprite = pixelSprite;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0.5f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.mass = 0.01f;
            rb.drag = 0.5f;

            Vector2 randomDir = UnityEngine.Random.insideUnitCircle.normalized;
            rb.velocity = randomDir * UnityEngine.Random.Range(1f, 3f);

            float lifetime = UnityEngine.Random.Range(0.5f, 1.5f);
            StartCoroutine(FadeAndDestroy(go, lifetime, particleSprite));
        }

        IEnumerator FadeAndDestroy(GameObject go, float lifetime, SpriteRenderer sr)
        {
            float elapsed = 0f;
            Color startColor = sr.color;

            while (elapsed < lifetime)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsed / lifetime);
                Color newColor = startColor;
                newColor.a = alpha;
                sr.color = newColor;
                yield return null;
            }

            Destroy(go);
        }

        void OnDestroy()
        {
            if (newTex != null)
                Destroy(newTex);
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
        private List<GameObject> activeFists = new List<GameObject>();
        private Dictionary<Renderer, bool> savedRendererStates = new Dictionary<Renderer, bool>();
        private void Start()
        {
            person = transform.root.GetComponent<PersonBehaviour>();
            physical = GetComponent<PhysicalBehaviour>();
        }

        private void Update()
        {
            var limb = GetComponent<LimbBehaviour>();
            Force = Mathf.Clamp(Damage / 10f * 2f * transform.lossyScale.magnitude, 20f, 100f);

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
            }

            if (limb.IsConsideredAlive && Input.GetKey(KeyCode.H) &&
                SelectionController.Main?.SelectedObjects.Contains(physical) == true)
            {
                if (!doingitrn)
                {
                    doingitrn = true;
                    StartCoroutine(HideArms());
                }
            }
            else doingitrn = false;
        }

        private void SetArmVisibility(LimbBehaviour l, bool visible)
        {
            foreach (var renderer in l.GetComponentsInChildren<Renderer>(true))
            {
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
                if (l.name.Contains("Arm"))
                    SetArmVisibility(l, false);

            yield return new WaitForSeconds(2f);

            foreach (var l in person.Limbs)
                if (l.name.Contains("Arm"))
                    SetArmVisibility(l, true);

            savedRendererStates.Clear();
            doingitrn = false;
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
            Utils.FixColliders(fist);

            var rb = fist.GetComponent<Rigidbody2D>();
            rb.gravityScale = 0.3f;

            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * 0.5f;
            Vector2 spawnPosition = (Vector2)transform.position + randomOffset;

            Vector2 targetPoint = (Vector2)(transform.position + (flipped ? -transform.right : transform.right) * 1.6f);
            Vector2 baseDirection = (targetPoint - spawnPosition).normalized;
            Vector2 startDirection = Quaternion.Euler(0, 0, UnityEngine.Random.Range(-20f, 20f)) * baseDirection;

            rb.velocity = startDirection * Force * scale.magnitude * (gameObject.name == "Ball Breaker" ? 1f : 0.6f);
            fist.transform.position = spawnPosition;

            float rotAngle = Mathf.Atan2(startDirection.y, startDirection.x) * Mathf.Rad2Deg;
            fist.transform.rotation = Quaternion.Euler(0f, 0f, rotAngle + 90f);

            rb.mass = 0.01f / (rb.mass * Force);
            fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;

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
            punch.Tusk = person.gameObject.name == "Task Act 4";
            punch.Flipped = flipped;

            Destroy(fist, 0.1f);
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

            if (other.TryGetComponent(out Rigidbody2D otherRb)) otherRb.velocity *= 0.25f;

            if (other.TryGetComponent(out LimbBehaviour limb))
            {
                float damage = Damage;

                limb.PhysicalBehaviour.BroadcastMessage("Damage", damage, SendMessageOptions.DontRequireReceiver);
                limb.SkinMaterialHandler.AddDamagePoint(DamageType.Burn, collision.GetContact(0).point, damage / 25f);
                if (limb.InitialHealth <= damage && !limb.IsConsideredAlive) limb.BreakBone();

                if (limb.transform.root.TryGetComponent(out PersonBehaviour p))
                    foreach (var l in p.Limbs)
                        if (l.TryGetComponent(out Rigidbody2D lrb)) lrb.velocity *= 0.25f;
            }

            GameObject effect = Instantiate(Mod.HitEffect, collision.GetContact(0).point, Quaternion.identity);
            effect.transform.localScale = Vector3.one * 0.15f;

            var main = effect.GetComponent<ParticleSystem>().main;
            main.simulationSpeed *= 4;

            if (other.TryGetComponent(out DestroyableBehaviour d)) d.Break();
            if (CameraShakeBehaviour.main) CameraShakeBehaviour.main.Shake(rb.velocity.magnitude * 0.4f, transform.position);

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
        public float curseEnergyMinus;

        [Header("Hit Effect")]
        public GameObject hitEffectPrefab = Mod.HitEffect;
        public ParticleSystem.MainModule particleSettings;

        private Rigidbody2D rb;
        private GripBehaviour grip;
        private PowerfulHandSmash lastAppliedSmash;
        private CursedEnergySystem curse;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            grip = GetComponent<GripBehaviour>();
            var person = gameObject.GetComponentInParent<PersonBehaviour>();
            curse = person.GetComponent<CursedEnergySystem>();
            curseEnergyMinus = curse.initalmage / 1000;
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
            Vector2 hitPoint = collision.GetContact(0).point;
            float finalForce = 0f;

            if (collision.rigidbody != null)
            {
                float totalForce = impactForce * 100f;
                float normalizedForce = Mathf.Clamp01(totalForce / maxForce);
                float massIgnoreFactor = Mathf.Pow(normalizedForce, 0.3f);

                float forceWithMass = totalForce / 300f;
                float forceWithoutMass = totalForce / 10f;

                finalForce = Mathf.Lerp(forceWithMass, forceWithoutMass, massIgnoreFactor);

                collision.rigidbody.AddForceAtPosition(rb.velocity.normalized * finalForce, hitPoint, ForceMode2D.Impulse); ;
            }

            CameraShakeBehaviour.main?.Shake(impactForce * 5f, hitPoint);

            collision.transform.SendMessage("Break", SendMessageOptions.DontRequireReceiver);

            CreateHitEffect(hitPoint, impactForce);

            HandleLimbDamage(collision, hitPoint, impactForce, finalForce);

            collision.gameObject.GetComponent<DestroyableBehaviour>()?.Break();
        }

        private void HandleLimbDamage(Collision2D collision, Vector2 hitPoint, float impactForce, float finalForce)
        {
            if (!collision.gameObject.TryGetComponent(out LimbBehaviour limb))
                return;

            float damage = impactForce * damageMultiplier;

            var otherPerson = limb.Person;

            bool usedCurseEnergy = false;

            if (curse != null && curse.mage > curseEnergyMinus * impactForce)
            {
                usedCurseEnergy = curse.minus(curseEnergyMinus * impactForce);
            }

            float damageMult = limb.GetComponent<DamageControllerBehaviour>() == null ? 1 : limb.GetComponent<DamageControllerBehaviour>().states.damage.multiplier;

            if (usedCurseEnergy && otherPerson != null && otherPerson.Limbs.Length > 0)
            {
                var curseOther = otherPerson.GetComponent<CursedEnergySystem>();
                if (curseOther != null)
                {
                    curseOther.mage -= damage / 10f * damageMult;
                }
            }

            limb.PhysicalBehaviour.BroadcastMessage("Damage", damage, SendMessageOptions.DontRequireReceiver);
            limb.SkinMaterialHandler.AddDamagePoint(DamageType.Burn, hitPoint, damage);

            if (Slice && limb.InitialHealth <= damage * damageMult)
            {
                limb.Slice();
                limb.PhysicalBehaviour.BroadcastMessage("Slice", SendMessageOptions.DontRequireReceiver);
            }
            else if (Crush && limb.InitialHealth <= damage * damageMult)
            {
                if (limb.ImmuneToDamage)
                {
                    limb.ImmuneToDamage = false;
                    limb.Crush();
                    limb.ImmuneToDamage = true;
                }
                else 
                    limb.Crush();
            }
        }

        private void CreateHitEffect(Vector2 position, float impactForce)
        {
            if (hitEffectPrefab == null) return;

            float scale = Mathf.Clamp(impactForce / 5f, 0.5f, 3f);

            GameObject effect = Instantiate(hitEffectPrefab, position, Quaternion.identity);
            effect.transform.localScale = Vector3.one * scale * 0.2f;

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
    #endregion
}
