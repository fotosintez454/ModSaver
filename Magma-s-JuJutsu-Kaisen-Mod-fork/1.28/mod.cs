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
using UnityEngine.Diagnostics;
using UnityEngine.Events;
using UnityEngine.PlayerLoop;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using static DoAtTimeOnce;
using static LimbBehaviour;
using static Messages;
using static Mod.AbilityLimbMenu;
using static Mod.Mod;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.ParticleSystem;
using static UnityEngine.UI.Image;


namespace Mod
{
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

        public static Texture2D DamageTexture = ModAPI.LoadSprite("damage.png").texture;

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

        public static Sprite dismantle = ModAPI.LoadSprite("sprites/dismantle.png");
        public static Sprite slice = ModAPI.LoadSprite("sprites/slice.png");
        public static Sprite target = ModAPI.LoadSprite("sprites/snipe.png");
        public static Sprite light = ModAPI.LoadSprite("sprites/light.png");
        public static Sprite dark = ModAPI.LoadSprite("sprites/BlackHole.png");
        public static Texture2D blood = ModAPI.LoadTexture("sprites/blood.png");

        public static Sprite DaburaHair1 = ModAPI.LoadSprite("skins/dabura/hair1.png");
        public static Sprite DaburaHair2 = ModAPI.LoadSprite("skins/dabura/hair2.png");
        public static Sprite DaburaHair3 = ModAPI.LoadSprite("skins/dabura/hair3.png");
        public static Sprite DaburaEar1 = ModAPI.LoadSprite("skins/dabura/Ear1.png");
        public static Sprite DaburaEar2 = ModAPI.LoadSprite("skins/dabura/Ear2.png");
        public static Sprite DaburaEar3 = ModAPI.LoadSprite("skins/dabura/Ear3.png");
        public static Sprite DaburaIdk = ModAPI.LoadSprite("skins/dabura/idk.png");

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

        #region Textures
        public static Texture2D BarrageTexture = ModAPI.LoadTexture("air.png");
        public static Texture2D BlackFlashTex = ModAPI.LoadTexture("sprites/blackflashthing.png");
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

            HitEffect = AssetBundleLoader.LoadPrefabFromAssetBundle("UnityEngine.AssetBundleModule.dll", "impact", "ImpactVFX");
            SimpleDomain = AssetBundleLoader.LoadPrefabFromAssetBundle("UnityEngine.AssetBundleModule.dll", "simpledomain", "simpledomain");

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

            ModAPI.RegisterCategory(Mod.catname2, "", ModAPI.LoadSprite("logo.png"));
            EMPParticle = ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect;

            #region items
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stick"),
                    NameOverride = " Manager Tool",
                    NameToOrderByOverride = "A0",
                    DescriptionOverride = ".",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname2),
                    ThumbnailOverride = ModAPI.LoadSprite("sprites/CursedGiver.png"),
                    AfterSpawn = (instance) =>
                    {
                        GameObject menuLogic = new GameObject("QuirkMenuLogic");
                        menuLogic.AddComponent<QuirkMenu>();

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
                    NameOverride = "<color=#5cecff>[JuJutsu Kaisen|||Modulo]<color=white> Yuji Itadori",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname2),
                    ThumbnailOverride = ModAPI.LoadSprite("skins/yuji/yuji modulo/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        MUtil.ColorHelper.ChangeBruiseColor(person, BasicColor.DarkRed32);
                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/yuji/yuji modulo");
                        MUtil.MUtil.SetMass(person, 4);
                        SkinMenu skin = person.Limbs[0].gameObject.AddComponent<SkinMenu>();
                        person.Limbs[0].gameObject.AddComponent<LimbAwakening>();
                        person.gameObject.AddComponent<dead>();

                        #region skins
                        MUtil.MUtil.PreloadSkinSprites("skins/yuji/yuji modulo");
                        MUtil.MUtil.PreloadSkinSprites("skins/yuji/modulo without");
                        skin.AddButton("Main", ModAPI.LoadSprite("skins/yuji/yuji modulo/thumb.png"), "skins/yuji/yuji modulo");
                        skin.AddButton("Without Cloack", ModAPI.LoadSprite("skins/yuji/modulo without/thumb.png"), "skins/yuji/modulo without");
                        person.Limbs[0].gameObject.GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[1].gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        person.Limbs[0].gameObject.GetComponent<SpriteRenderer>().sortingLayerName = person.Limbs[1].gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                        #endregion

                        #region powers
                        var menu = person.gameObject.AddComponent<AbilityLimbMenu>();
                        var CEsys = person.Limbs[0].gameObject.AddComponent<CursedEnergySystem>();

                        var iconNoThumb = ModAPI.LoadSprite("sprites/nothumb.png");

                        ReverseCursedTechnique regen = person.gameObject.AddComponent<ReverseCursedTechnique>();
                        regen.regenerationDelay = 0.1f;
                        regen.autoRegenerate = true;
                        regen.debugMode = true;
                        menu.AddAbilityToLimb(2, "Reverse Cursed Technique", Mod.rct, regen, true, true);

                        var UntouchableSliceController = person.gameObject.AddComponent<UntouchableSliceController>();
                        menu.AddAbilityToLimb(2, "Untouchable", Mod.st, UntouchableSliceController, true, false);

                        var PowerScaler = person.gameObject.AddComponent<PowerScalerByCurse>();
                        menu.AddAbilityToLimb(2, "Power Scaler", Mod.cs, PowerScaler, true, false);

                        var SliceZone = person.Limbs[0].gameObject.AddComponent<SliceZone>();
                        menu.AddAbilityToLimb(0, "Slice Zone", Mod.sz, SliceZone, false, true);

                        var SimpleDomain = person.Limbs[2].gameObject.AddComponent<SimpleDomain>();
                        menu.AddAbilityToLimb(2, "Simple Domain", iconNoThumb, SliceZone, false, true);

                        var SuperDismantle13 = person.Limbs[13].gameObject.AddComponent<SuperDismantle>();
                        var SuperDismantle11 = person.Limbs[11].gameObject.AddComponent<SuperDismantle>();
                        menu.AddAbilityToLimb(11, "Super Dismantle", Mod.md, SuperDismantle11, false, true);
                        menu.AddAbilityToLimb(13, "Super Dismantle", Mod.md, SuperDismantle13, false, true);

                        var BlackFlash13 = person.Limbs[13].gameObject.AddComponent<BlackFlash>();
                        var BlackFlash11 = person.Limbs[11].gameObject.AddComponent<BlackFlash>();
                        menu.AddAbilityToLimb(11, "Black Flash", Mod.bf, BlackFlash11, false, false);
                        menu.AddAbilityToLimb(13, "Black Flash", Mod.bf, BlackFlash13, false, false);

                        var PiercingBlood13 = person.Limbs[13].gameObject.AddComponent<PiercingBlood>();
                        var PiercingBlood11 = person.Limbs[11].gameObject.AddComponent<PiercingBlood>();
                        menu.AddAbilityToLimb(11, "Piercing Blood", Mod.pb, PiercingBlood11, false, false);
                        menu.AddAbilityToLimb(13, "Piercing Blood", Mod.pb, PiercingBlood13, false, false);
                        #endregion

                        var dc = person.gameObject.AddComponent<DamageController>();

                        dc.GlobalStates.DamageSettings = new DamageControllerBehaviour.DamageSettings()
                        {
                            threshold = 2000f,
                            multiplier = 0.4f,
                            crushThreshold = 5000f,
                            numbness = 0.5f,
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
                        barrage.Force = 100f;
                        PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
                        punch.maxDamage = 1000f;

                        foreach (LimbBehaviour limb in person.Limbs)
                        {
                            limb.SkinMaterialHandler.intensityMultiplier = 0.2f;
                            limb.Health = 50000f;
                            limb.InitialHealth = 50000f;
                            limb.BreakingThreshold = 5000f;
                        }

                        MUtil.MUtil.StaticHeight(Instance, 1.75f);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "<color=#5cecff>[JuJutsu Kaisen|||Modulo]<color=white> Dabura Karaba",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname2),
                    ThumbnailOverride = ModAPI.LoadSprite("skins/dabura/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        MUtil.ColorHelper.ChangeBruiseColor(person, BasicColor.DarkRed32);
                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/dabura");
                        MUtil.MUtil.SetMass(person, 3);
                        SkinMenu skin = person.Limbs[0].gameObject.AddComponent<SkinMenu>();
                        person.Limbs[0].gameObject.AddComponent<LimbAwakening>();
                        person.gameObject.AddComponent<dead>();

                        #region attachment
                        var headRb = person.Limbs[0].GetComponent<Rigidbody2D>();
                        var armRb = person.Limbs[3].GetComponent<Rigidbody2D>();

                        GameObject hair1 = Mod.CreateHair(
                            parent: person.Limbs[0].transform,
                            connectTo: headRb,
                            sprite: Mod.DaburaHair1,
                            anchor: new Vector2(0.07f, 0.125f),
                            connectedAnchor: new Vector2(-0.173f, - 0.117f),
                            useLimits: true,
                            minAngle: -80f,
                            maxAngle: 30f,
                            sortingOffset: 3,
                            mass: 0.1f
                        );
                        hair1.GetComponent<Rigidbody2D>().drag = 0.1f;

                        GameObject hair2 = Mod.CreateHair(
                            parent: hair1.transform,
                            connectTo: hair1.GetComponent<Rigidbody2D>(),
                            sprite: Mod.DaburaHair2,
                            anchor: new Vector2(0.015f, 0.142f),
                            connectedAnchor: new Vector2(0.015f, -0.143f),
                            useLimits: true,
                            minAngle: -50f,
                            maxAngle: 30f,
                            mass: 0.1f
                        );
                        hair2.GetComponent<Rigidbody2D>().drag = 0.1f;

                        GameObject hair3 = Mod.CreateHair(
                            parent: hair2.transform,
                            connectTo: hair2.GetComponent<Rigidbody2D>(),
                            sprite: Mod.DaburaHair3,
                            anchor: new Vector2(0f, 0.142f),
                            connectedAnchor: new Vector2(0f, -0.143f),
                            useLimits: true,
                            minAngle: -50f,
                            maxAngle: 30f,
                            mass: 0.1f
                        );
                        hair3.GetComponent<Rigidbody2D>().drag = 0.1f;

                        GameObject ear1 = Mod.CreateHair(
                            parent: person.Limbs[0].transform,
                            connectTo: headRb,
                            sprite: Mod.DaburaEar1,
                            anchor: new Vector2(0.015f, 0.099f),
                            connectedAnchor: new Vector2(-0.042f, - 0.158f),
                            useLimits: true,
                            minAngle: -60f,
                            maxAngle: 60f,
                            sortingOffset: 4,
                            mass: 0.1f
                        );
                        ear1.GetComponent<Rigidbody2D>().drag = 0.1f;

                        GameObject ear2 = Mod.CreateHair(
                            parent: ear1.transform,
                            connectTo: ear1.GetComponent<Rigidbody2D>(),
                            sprite: Mod.DaburaEar2,
                            anchor: new Vector2(-0.0143f, 0.1f),
                            connectedAnchor: new Vector2(0.0144f, - 0.099f),
                            useLimits: true,
                            minAngle: -60f,
                            maxAngle: 60f,
                            mass: 0.1f
                        );
                        ear2.GetComponent<Rigidbody2D>().drag = 0.1f;

                        GameObject ear3 = Mod.CreateHair(
                            parent: ear2.transform,
                            connectTo: ear2.GetComponent<Rigidbody2D>(),
                            sprite: Mod.DaburaEar3,
                            anchor: new Vector2(-0.0143f, 0.129f),
                            connectedAnchor: new Vector2(0.0428f, - 0.099f),
                            useLimits: true,
                            minAngle: -60f,
                            maxAngle: 60f,
                            mass: 0.1f
                        );
                        ear3.GetComponent<Rigidbody2D>().drag = 0.1f;

                        GameObject idk1 = Mod.CreateHair(
                            person.Limbs[3].transform,
                            armRb,
                            Mod.DaburaIdk,
                            new Vector2(0f, 0.144f),
                            new Vector2(-0.1f, 0.0155f),
                            false,
                            0f,
                            0f,
                            1,
                            "Foreground",
                            0.05f
                        );
                        idk1.GetComponent<Rigidbody2D>().drag = 0.1f;

                        GameObject idk2 = Mod.CreateHair(
                            person.Limbs[3].transform,
                            armRb,
                            Mod.DaburaIdk,
                            new Vector2(0f, 0.144f),
                            new Vector2(0f, 0.045f),
                            false,
                            0f,
                            0f,
                            1,
                            "Foreground",
                            0.05f
                        );
                        idk2.GetComponent<Rigidbody2D>().drag = 0.1f;
                        idk2.GetComponent<SpriteRenderer>().flipX = true;

                        GameObject idk3 = Mod.CreateHair(
                            person.Limbs[3].transform,
                            armRb,
                            Mod.DaburaIdk,
                            new Vector2(0f, 0.144f),
                            new Vector2(0.1f, 0.073f),
                            false,
                            0f,
                            0f,
                            1,
                            "Foreground",
                            0.05f
                        );
                        idk3.GetComponent<Rigidbody2D>().drag = 0.1f;
                        idk3.GetComponent<SpriteRenderer>().flipX = true;

                        MUtil.MUtil.SpawnCustomAttachment(
                            headRb.transform,
                            "3rd eye",
                            ModAPI.LoadSprite("skins/dabura/Headd.png", 2),
                            Color.white,
                            Vector3.zero,
                            Vector3.one
                        );

                        int[] uparms = { 10, 12 };
                        foreach (var uparm in uparms)
                        {
                            MUtil.MUtil.SpawnCustomAttachment(
                                person.Limbs[uparm].transform,
                                "3rd eye",
                                ModAPI.LoadSprite("skins/dabura/UpperArmm.png", 2),
                                Color.white,
                                Vector3.zero,
                                Vector3.one
                            );
                        }

                        int[] lowarms = { 11, 13 };
                        foreach (var lowarm in lowarms)
                        {
                            MUtil.MUtil.SpawnCustomAttachment(
                                person.Limbs[lowarm].transform,
                                "3rd eye",
                                ModAPI.LoadSprite("skins/dabura/LowerArmm.png", 2f),
                                Color.white,
                                Vector3.zero,
                                Vector3.one
                            );
                        }
                        #endregion

                        #region skins
                        MUtil.MUtil.PreloadSkinSprites("skins/dabura");
                        skin.AddButton("Main", ModAPI.LoadSprite(".png"), "skins/dabura");
                        #endregion

                        #region powers
                        var menu = person.gameObject.AddComponent<AbilityLimbMenu>();
                        var CEsys = person.Limbs[0].gameObject.AddComponent<CursedEnergySystem>();
                        CEsys.color = BasicColor.Yellow;
                        CEsys.initalmage = 20000f;

                        var iconNoThumb = ModAPI.LoadSprite("sprites/nothumb.png");

                        ReverseCursedTechnique regen = person.gameObject.AddComponent<ReverseCursedTechnique>();
                        regen.regenerationDelay = 0.3f;
                        regen.autoRegenerate = true;
                        regen.debugMode = true;
                        menu.AddAbilityToLimb(2, "Reverse Cursed Technique", Mod.rct, regen, true, true);

                        var PowerScaler = person.gameObject.AddComponent<PowerScalerByCurse>();
                        PowerScaler.MaxLevel = 15f;
                        menu.AddAbilityToLimb(2, "Power Scaler", Mod.cs, PowerScaler, true, false);

                        var LightDash = person.Limbs[2].gameObject.AddComponent<LightDash>();
                        menu.AddAbilityToLimb(2, "Light Dash", Mod.ld, LightDash, false, true);

                        var LightShoot13 = person.Limbs[13].gameObject.AddComponent<LightShoot>();
                        var LightShoot11 = person.Limbs[11].gameObject.AddComponent<LightShoot>();
                        menu.AddAbilityToLimb(11, "Light Shoot", Mod.ls, LightShoot11, false, true);
                        menu.AddAbilityToLimb(13, "Light Shoot", Mod.ls, LightShoot13, false, true);

                        var LightLaser13 = person.Limbs[13].gameObject.AddComponent<LightLaser>();
                        var LightLaser11 = person.Limbs[11].gameObject.AddComponent<LightLaser>();
                        menu.AddAbilityToLimb(11, "Light Laser", Mod.ll, LightLaser11, false, false);
                        menu.AddAbilityToLimb(13, "Light Laser", Mod.ll, LightLaser13, false, false);

                        var ReverseDark13 = person.Limbs[13].gameObject.AddComponent<ReverseDark>();
                        var ReverseDark11 = person.Limbs[11].gameObject.AddComponent<ReverseDark>();
                        menu.AddAbilityToLimb(11, "Reverse Dark Mass", Mod.darkt, ReverseDark11, false, false);
                        menu.AddAbilityToLimb(13, "Reverse Dark Mass", Mod.darkt, ReverseDark13, false, false);
                        #endregion

                        var dc = person.gameObject.AddComponent<DamageController>();

                        dc.GlobalStates.DamageSettings = new DamageControllerBehaviour.DamageSettings()
                        {
                            threshold = 1000f,
                            multiplier = 1f,
                            crushThreshold = 3000f,
                            numbness = 0.5f,
                            vitalMultiplier = 7f,
                            bluntMultiplier = 4f
                        };

                        dc.UpdateAllStates(dc.GlobalStates);

                        var heal = person.gameObject.AddComponent<UltimateRegenerator>();
                        heal.healthHealSpeed = 0.025f;
                        heal.healBones = true;
                        heal.healAcid = true;
                        heal.healRot = true;
                        person.gameObject.AddComponent<NoFear>();
                        BarragePower barrage = person.Limbs[1].gameObject.AddComponent<BarragePower>();
                        barrage.Force = 50f;
                        PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
                        punch.maxDamage = 500f;

                        foreach (LimbBehaviour limb in person.Limbs)
                        {
                            limb.SkinMaterialHandler.intensityMultiplier = 0.4f;
                            limb.Health = 30000f;
                            limb.InitialHealth = 30000f;
                            limb.BreakingThreshold = 3000f;
                        }

                        var noCollide = Instance.AddComponent<NoCollide>();
                        noCollide.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                        noCollide.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();

                        MUtil.MUtil.StaticHeight(Instance, 2.13f);
                    }
                }
            );
            #endregion

            #region Villains
            #endregion
        }
    }

    #region Dabura
    public class ReverseDark : AbilityBase
    {
        private GameObject chargingSphere;
        private float currentChargeSize;
        private float chargeSpeed = 1f;
        private float maxChargeSize = 0.5f;
        private bool isCharging = false;
        private GravityField gravityField;
        private PersonBehaviour originObject;
        private CursedEnergySystem Curse;
        private FixedJoint2D handJoint;
        private LimbBehaviour handLimb;
        private GameObject warpEffect;

        void Start()
        {
            originObject = gameObject.GetComponentInParent<PersonBehaviour>();
            Curse = originObject.Limbs[0].gameObject.GetComponent<CursedEnergySystem>();

            handLimb = gameObject.GetComponent<LimbBehaviour>();
        }

        void Update()
        {
            if (!Can) return;

            bool isSelected = SelectionController.Main != null &&
                              SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>());

            if (isSelected)
            {
                if (InputSystem.Down("actmagma"))
                {
                    if (!isCharging && Curse.minus(1000))
                    {
                        StartCoroutine(SpawnDarkMass());
                    }
                    else
                    {
                        StartCoroutine(DismissDarkMass());
                    }
                }
            }
        }

        private IEnumerator SpawnDarkMass()
        {
            isCharging = true;
            currentChargeSize = 0.01f;

            var swordAsset = ModAPI.FindSpawnable("Bulletproof Sheet");
            if (swordAsset == null)
            {
                Debug.LogWarning($"Could not find spawnable item: Bulletproof Sheet");
                isCharging = false;
                yield break;
            }

            chargingSphere = Instantiate(swordAsset.Prefab);
            CatalogBehaviour.PerformMod(swordAsset, chargingSphere);

            chargingSphere.transform.position = handLimb.transform.position + -gameObject.transform.up * 0.3f;
            chargingSphere.transform.localScale = Vector3.one * currentChargeSize;

            warpEffect = new GameObject("TimeWarp");
            warpEffect.AddComponent<SpriteRenderer>();
            warpEffect.transform.SetParent(chargingSphere.transform);
            warpEffect.transform.position = chargingSphere.transform.position;
            warpEffect.transform.rotation = chargingSphere.transform.rotation;

            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            UnityEngine.Object blackHolePrefab = null;

            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "Black hole")
                {
                    blackHolePrefab = prefab;
                    break;
                }
            }

            if (blackHolePrefab != null)
            {
                GameObject tempBlackHole = GameObject.Instantiate(blackHolePrefab, transform.position, Quaternion.identity) as GameObject;
                Transform lensing = tempBlackHole.transform.Find("lensing");

                if (lensing != null)
                {
                    warpEffect.GetComponent<SpriteRenderer>().material = lensing.GetComponent<SpriteRenderer>().material;
                    warpEffect.GetComponent<SpriteRenderer>().sprite = lensing.GetComponent<SpriteRenderer>().sprite;
                }

                Destroy(tempBlackHole);
            }

            warpEffect.transform.localScale = Vector3.zero;
            warpEffect.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
            warpEffect.GetComponent<SpriteRenderer>().sortingOrder = 0;

            SpriteRenderer renderer = chargingSphere.GetComponent<SpriteRenderer>();
            Material mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = Color.white;
            renderer.material = mat;
            renderer.sprite = Mod.dark;

            chargingSphere.FixColliders();

            Rigidbody2D sphereRb = chargingSphere.GetComponent<Rigidbody2D>();
            if (sphereRb == null)
            {
                sphereRb = chargingSphere.AddComponent<Rigidbody2D>();
            }

            sphereRb.gravityScale = 0f;
            sphereRb.mass = 5f;

            handJoint = handLimb.gameObject.AddComponent<FixedJoint2D>();
            handJoint.connectedBody = sphereRb;
            handJoint.enableCollision = false;
            handJoint.breakForce = Mathf.Infinity;

            gravityField = chargingSphere.AddComponent<GravityField>();
            gravityField.originObject = originObject;
            gravityField.gravityStrength = 0f;
            gravityField.sphereObject = chargingSphere;

            var noCollide = chargingSphere.AddComponent<NoCollide>();
            noCollide.NoCollideSetA = originObject.GetComponentsInChildren<Collider2D>();
            noCollide.NoCollideSetB = chargingSphere.GetComponentsInChildren<Collider2D>();

            while (currentChargeSize < maxChargeSize)
            {
                float sizeIncrease = chargeSpeed * Time.deltaTime;
                currentChargeSize += sizeIncrease;
                currentChargeSize = Mathf.Min(currentChargeSize, maxChargeSize);

                chargingSphere.transform.localScale = Vector3.one * currentChargeSize;
                warpEffect.transform.localScale = Vector3.one * currentChargeSize * 40f;
                gravityField.gravityStrength = currentChargeSize * 3000f;
                gravityField.maxDistance = currentChargeSize * 200;

                yield return null;
            }
        }

        private IEnumerator DismissDarkMass()
        {
            if (chargingSphere == null)
            {
                isCharging = false;
                yield break;
            }

            while (currentChargeSize > 0.01f)
            {
                float sizeDecrease = chargeSpeed * 2f * Time.deltaTime;
                currentChargeSize -= sizeDecrease;
                currentChargeSize = Mathf.Max(currentChargeSize, 0f);

                chargingSphere.transform.localScale = Vector3.one * currentChargeSize;
                if (warpEffect != null)
                {
                    warpEffect.transform.localScale = Vector3.one * currentChargeSize * 20f;
                }

                if (gravityField != null)
                {
                    gravityField.gravityStrength = currentChargeSize * 3333f;
                }

                yield return null;
            }

            if (handJoint != null)
            {
                Destroy(handJoint);
                handJoint = null;
            }

            Destroy(chargingSphere);
            chargingSphere = null;
            gravityField = null;
            isCharging = false;
        }

        int GetFacingDirection()
        {
            return transform.localScale.x < 0 ? -1 : 1;
        }

        void OnDestroy()
        {
            if (chargingSphere != null)
                Destroy(chargingSphere);
        }
    }

    public class GravityField : MonoBehaviour
    {
        public float gravityStrength = 200f;
        public float maxDistance = 30f;
        public PersonBehaviour originObject;
        public GameObject sphereObject;
        public bool ignoreMass = true;

        void FixedUpdate()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, maxDistance);

            foreach (Collider2D col in colliders)
            {
                if (col.gameObject == gameObject)
                    continue;

                if (col.gameObject.layer != 9 && col.gameObject.layer != 13 && col.gameObject.layer != 10)
                    continue;

                if (originObject != null && IsPartOfPerson(col.gameObject, originObject))
                    continue;

                Rigidbody2D rb = col.GetComponent<Rigidbody2D>();
                if (rb != null && !rb.isKinematic)
                {
                    DisableCollisionWithSphere(col.gameObject);

                    DisableCollisionWithPerson(col.gameObject);

                    Vector2 direction = (Vector2)transform.position - rb.position;
                    float distance = direction.magnitude;

                    if (distance > 0.1f)
                    {
                        float forceMagnitude = gravityStrength / (distance * distance);

                        if (ignoreMass)
                        {
                            Vector2 acceleration = direction.normalized * forceMagnitude;
                            rb.velocity += acceleration * Time.fixedDeltaTime;

                            Vector2 tangent = new Vector2(-direction.y, direction.x).normalized;
                            rb.velocity += tangent * (forceMagnitude * 0.3f) * Time.fixedDeltaTime;
                        }
                        else
                        {
                            Vector2 force = direction.normalized * forceMagnitude;
                            rb.AddForce(force);

                            Vector2 tangent = new Vector2(-direction.y, direction.x).normalized;
                            rb.AddForce(tangent * (forceMagnitude * 0.3f));
                        }
                    }
                }
            }
        }

        private void DisableCollisionWithSphere(GameObject obj)
        {
            if (sphereObject == null) return;

            Collider2D[] objColliders = obj.GetComponentsInChildren<Collider2D>();
            Collider2D[] sphereColliders = sphereObject.GetComponentsInChildren<Collider2D>();

            foreach (Collider2D objCol in objColliders)
            {
                foreach (Collider2D sphereCol in sphereColliders)
                {
                    Physics2D.IgnoreCollision(objCol, sphereCol, true);
                }
            }
        }

        private void DisableCollisionWithPerson(GameObject obj)
        {
            if (originObject == null) return;

            Collider2D[] objColliders = obj.GetComponentsInChildren<Collider2D>();

            foreach (LimbBehaviour limb in originObject.Limbs)
            {
                if (limb == null) continue;

                Collider2D[] limbColliders = limb.GetComponentsInChildren<Collider2D>();

                foreach (Collider2D objCol in objColliders)
                {
                    if (objCol == null) continue;

                    foreach (Collider2D limbCol in limbColliders)
                    {
                        if (limbCol == null) continue;
                        Physics2D.IgnoreCollision(objCol, limbCol, true);
                    }
                }
            }
        }

        private bool IsPartOfPerson(GameObject obj, PersonBehaviour person)
        {
            if (person == null || person.Limbs == null) return false;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb != null && limb.gameObject == obj)
                    return true;
            }

            PersonBehaviour objPerson = obj.GetComponentInParent<PersonBehaviour>();
            if (objPerson == person)
                return true;

            return false;
        }
    }

    public class LightShoot : AbilityBase
    {
        [Header("Sword Configuration")]
        public string swordItemName = "Bulletproof Sheet";
        public int swordCount = 20;
        public float swordLifetime = 5f;

        [Header("Spawn Settings")]
        public float spawnRadius = 1f;
        public float spawnDelay = 0.1f;

        [Header("Launch Settings")]
        public float launchSpeed = 100f;
        public LayerMask collisionMask;

        [Header("Targeting")]
        public Vector2 startPositionOffset = new Vector2(0f, -0.6f);
        public Vector2 targetDirection = new Vector2(0f, -10f);
        public float raycastDistance = 1000f;

        private Collider2D objectCollider;
        private List<GameObject> activeSwords = new List<GameObject>();
        private Collider2D[] originColliders;
        private PhysicalBehaviour physical;
        private CursedEnergySystem curse;
        private bool hasSetupNoCollide = false;

        private void Start()
        {
            objectCollider = GetComponent<Collider2D>();
            var personBehaviour = GetComponentInParent<PersonBehaviour>();

            if (personBehaviour != null)
            {
                originColliders = personBehaviour.gameObject.GetComponentsInChildren<Collider2D>();
            }

            physical = gameObject.GetComponent<PhysicalBehaviour>();

            var person = transform.root.GetComponent<PersonBehaviour>();
            if (person != null && person.Limbs != null && person.Limbs.Length > 0)
            {
                curse = person.Limbs[0].gameObject.GetComponent<CursedEnergySystem>();
                if (curse == null)
                {
                    Debug.LogWarning("[LightShoot] CursedEnergySystem not found on limb!");
                }
            }

            AddContextMenuOption();

            Can = true;
            Debug.Log("[LightShoot] Initialized successfully");
        }

        public override void OnCanChanged(bool value)
        {
            Debug.Log($"[LightShoot] SwordSpawner active: {value}");
            Can = value;
        }

        private void AddContextMenuOption()
        {
            if (physical != null)
            {
                var contextMenu = physical.ContextMenuOptions;
                contextMenu.Buttons.Add(CreateSetSwordCountButton());
            }
        }

        private ContextMenuButton CreateSetSwordCountButton()
        {
            return new ContextMenuButton(
                "setSwordCount",
                "Set Sword Count",
                "Change how many swords will spawn",
                delegate
                {
                    Utils.OpenTextInputDialog<PhysicalBehaviour>($"{swordCount}",
                        gameObject.GetComponent<PhysicalBehaviour>(),
                        (phys, input) =>
                        {
                            if (int.TryParse(input.Trim(), out int newCount))
                            {
                                swordCount = Mathf.Clamp(newCount, 1, 100);
                                Debug.Log($"[LightShoot] Sword count set to: {swordCount}");
                            }
                        },
                        "Set Sword Count",
                        "Sword Count"
                    );
                }
            );
        }

        public void Update()
        {
            if (!Can)
            {
                return;
            }

            bool isSelected = SelectionController.Main != null &&
                              SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>());

            if (isSelected && InputSystem.Down("actmagma"))
            {
                Debug.Log("[LightShoot] Ability triggered!");
                StartCoroutine(SpawnSwords());
            }
        }

        private IEnumerator SpawnSwords()
        {
            if (!Can)
            {
                Debug.Log("[LightShoot] Cannot spawn - ability disabled");
                yield break;
            }

            if (curse == null)
            {
                Debug.LogWarning("[LightShoot] CursedEnergySystem is null!");
                yield break;
            }

            Vector3 targetPoint = GetTargetPoint();
            CleanupDestroyedSwords();

            if (!hasSetupNoCollide)
            {
                SetupPersonNoCollide();
                hasSetupNoCollide = true;
            }

            int successCount = 0;
            for (int i = 0; i < swordCount; i++)
            {
                if (curse.minus(200f))
                {
                    Vector3 spawnPosition = GetRandomSpawnPosition();

                    var swordAsset = ModAPI.FindSpawnable(swordItemName);
                    if (swordAsset == null)
                    {
                        Debug.LogWarning($"[LightShoot] Could not find spawnable item: {swordItemName}");
                        yield break;
                    }

                    GameObject sword = Instantiate(swordAsset.Prefab, spawnPosition, Quaternion.identity);
                    CatalogBehaviour.PerformMod(swordAsset, sword);

                    CreateSpawnEffect(spawnPosition);

                    SetupSword(sword, targetPoint, spawnPosition);
                    activeSwords.Add(sword);

                    StartCoroutine(DestroySwordAfterDelay(sword, swordLifetime));

                    successCount++;
                    yield return new WaitForSeconds(spawnDelay);
                }
                else
                {
                    Debug.Log($"[LightShoot] Not enough energy. Spawned {successCount} swords.");
                    yield break;
                }
            }

            Debug.Log($"[LightShoot] Successfully spawned {successCount} swords");
        }

        private void CreateSpawnEffect(Vector3 position)
        {
            var eff = ModAPI.CreateParticleEffect("Disintegration", position);
            if (eff == null) return;

            ParticleSystem[] particleSystems = eff.GetComponentsInChildren<ParticleSystem>(true);
            foreach (var ps in particleSystems)
            {
                if (ps == null) continue;

                var main = ps.main;
                main.startColor = new Color(1f, 1f, 0f, 1f);
            }

            ParticleSystemRenderer[] renderers = eff.GetComponentsInChildren<ParticleSystemRenderer>(true);
            foreach (var psr in renderers)
            {
                if (psr != null && psr.material != null)
                {
                    Material materialCopy = new Material(psr.material);
                    materialCopy.color = new Color(1f, 1f, 0f, 1f);
                    psr.material = materialCopy;
                }
            }
        }

        private void SetupSword(GameObject sword, Vector3 targetPoint, Vector3 spawnPosition)
        {
            Vector3 direction = (targetPoint - spawnPosition).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            bool facingLeft = transform.root.transform.localScale.x < 0;
            sword.transform.rotation = Quaternion.Euler(0, 0, angle + (facingLeft ? 270 : -90));

            var renderer = sword.GetComponent<SpriteRenderer>();
            if (renderer != null && Mod.light != null)
            {
                renderer.sprite = Mod.light;

                var mat = new Material(Shader.Find("Sprites/Default"));
                mat.color = Color.white * 3f;
                renderer.material = mat;
            }

            sword.transform.localScale = Vector3.one * 1.5f;

            var oldCollider = sword.GetComponent<Collider2D>();
            if (oldCollider != null)
            {
                UnityEngine.Object.Destroy(oldCollider);
            }

            var slay = sword.GetOrAddComponent<SlayMechanic>();
            slay.gripPower = 20f;
            slay.severingThreshold = 2.5f;
            slay.heatEnabled = true;
            slay.heatTarget = 0f;

            var poly = sword.AddComponent<PolygonCollider2D>();
            poly.points = new Vector2[] {
                new Vector2(-0.03f, -0.4f),
                new Vector2(0.03f, -0.4f),
                new Vector2(0.03f, 0.4f),
                new Vector2(-0.03f, 0.4f)
            };

            slay.weaponEdge = poly;

            Rigidbody2D swordRigidbody = sword.GetComponent<Rigidbody2D>();
            if (swordRigidbody != null)
            {
                swordRigidbody.velocity = direction * launchSpeed;
                swordRigidbody.angularVelocity = 0f;
            }

            IgnoreCollisionsWithOrigin(sword);
            IgnoreCollisionsWithOtherSwords(sword);
        }

        private IEnumerator DestroySwordAfterDelay(GameObject sword, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (sword != null)
            {
                activeSwords.Remove(sword);
                Destroy(sword);
            }
        }

        private Vector3 GetTargetPoint()
        {
            Vector2 startPos = transform.TransformPoint(startPositionOffset);
            Vector2 direction = transform.TransformDirection(targetDirection).normalized;

            RaycastHit2D hit = Physics2D.Raycast(startPos, direction, raycastDistance, collisionMask);
            if (hit.collider != null)
            {
                Debug.Log($"[LightShoot] Target hit: {hit.collider.name}");
                return hit.point;
            }

            return startPos + direction * 10f;
        }

        private Vector3 GetRandomSpawnPosition()
        {
            Vector2 center = transform.position;
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * spawnRadius;
            return new Vector3(center.x + randomOffset.x, center.y + randomOffset.y, transform.position.z);
        }

        private void SetupPersonNoCollide()
        {
            var personBehaviour = transform.root.gameObject.GetComponent<PersonBehaviour>();
            if (personBehaviour?.Limbs == null) return;

            foreach (var limb in personBehaviour.Limbs)
            {
                if (limb?.gameObject == null) continue;

                if (limb.gameObject.GetComponent<NoCollide>() == null)
                {
                    limb.gameObject.AddComponent<NoCollide>();
                }
            }
        }

        private void IgnoreCollisionsWithOrigin(GameObject sword)
        {
            var swordColliders = sword.GetComponentsInChildren<Collider2D>();

            if (originColliders != null)
            {
                foreach (var swordCol in swordColliders)
                {
                    if (swordCol == null) continue;

                    foreach (var originCol in originColliders)
                    {
                        if (originCol == null) continue;
                        Physics2D.IgnoreCollision(swordCol, originCol, true);
                    }
                }
            }
        }

        private void IgnoreCollisionsWithOtherSwords(GameObject newSword)
        {
            if (newSword == null) return;

            Collider2D[] newSwordColliders = newSword.GetComponentsInChildren<Collider2D>();

            foreach (GameObject existingSword in activeSwords)
            {
                if (existingSword == null || existingSword == newSword) continue;

                Collider2D[] existingColliders = existingSword.GetComponentsInChildren<Collider2D>();

                foreach (Collider2D newCollider in newSwordColliders)
                {
                    if (newCollider == null) continue;

                    foreach (Collider2D existingCollider in existingColliders)
                    {
                        if (existingCollider == null) continue;
                        Physics2D.IgnoreCollision(newCollider, existingCollider, true);
                    }
                }
            }
        }

        private void CleanupDestroyedSwords()
        {
            activeSwords.RemoveAll(sword => sword == null);
        }

        private void OnDestroy()
        {
            foreach (GameObject sword in activeSwords)
            {
                if (sword != null)
                {
                    Destroy(sword);
                }
            }
            activeSwords.Clear();
        }
    }

    public class LightLaser : AbilityBase
    {
        private PersonBehaviour person;
        private Collider2D[] origins;
        private PhysicalBehaviour physicalBehaviour;
        private CursedEnergySystem curse;

        private GameObject chargingSphere;
        private bool isCharging = false;
        private float currentChargeSize = 0.01f;
        private float maxChargeSize = 0.5f;
        private float chargeSpeed = 0.2f;
        private float manaDrainPerSecond = 200f;

        private float raycastDistance = 100f;
        private int minRaycastCount = 1;
        private int maxRaycastCount = 10;
        private float raycastSpread = 0.01f;
        private float lightningDamage = 10000f;

        private float lightningJaggedeness = 0.5f;
        private int segmentsPerUnit = 3;

        void Start()
        {
            physicalBehaviour = GetComponent<PhysicalBehaviour>();
            person = GetComponentInParent<PersonBehaviour>();
            curse = person.Limbs[0].GetComponent<CursedEnergySystem>();

            if (person == null)
            {
                person = GetComponentInParent<PersonBehaviour>();
                if (person == null)
                {
                    Debug.LogWarning("PersonBehaviour not found for LighteningBreath!");
                }
            }

            origins = GetComponentsInChildren<Collider2D>();
        }

        void Update()
        {
            if (!Can) return;

            if (SelectionController.Main != null &&
                SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()))
            {
                if (InputSystem.Down("actmagma") && !isCharging && curse.minus(500f))
                {
                    StartCharging();
                }
                else if (isCharging && InputSystem.Held("actmagma"))
                {
                    ChargeUpdate();
                }
                else if (isCharging && InputSystem.Up("actmagma"))
                {
                    ReleaseCharge();
                }
            }
        }

        int GetFacingDirection()
        {
            return transform.localScale.x < 0 ? -1 : 1;
        }

        void StartCharging()
        {
            if (gameObject == null) return;

            isCharging = true;
            currentChargeSize = 0.01f;
            int direction = GetFacingDirection();

            chargingSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            chargingSphere.transform.position = gameObject.transform.position + -gameObject.transform.up * (0.2f * direction);
            chargingSphere.transform.localScale = Vector3.one * currentChargeSize;

            Renderer renderer = chargingSphere.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = new Color(1, 0.78f, 0, 0.6f);
            renderer.material = mat;

            Destroy(chargingSphere.GetComponent<Collider>());
        }

        void ChargeUpdate()
        {
            if (gameObject == null || chargingSphere == null) return;

            bool isMaxCharge = currentChargeSize >= maxChargeSize;

            if (!isMaxCharge)
            {
                float sizeIncrease = chargeSpeed * Time.deltaTime;
                if (curse.minus(2000f * Time.deltaTime))
                {
                    currentChargeSize += sizeIncrease;
                    currentChargeSize = Mathf.Min(currentChargeSize, maxChargeSize);
                    chargingSphere.transform.localScale = Vector3.one * currentChargeSize;
                }
                else
                {
                    ReleaseCharge();
                }
            }

            int direction = GetFacingDirection();
            chargingSphere.transform.position = gameObject.transform.position +
                -gameObject.transform.up * ((0.2f + currentChargeSize * 0.5f) * direction);
        }

        void ReleaseCharge()
        {
            isCharging = false;

            if (chargingSphere != null)
            {
                Destroy(chargingSphere);
            }

            StartCoroutine(FireLightningRays());
        }

        List<Vector3> GenerateJaggedPath(Vector3 start, Vector3 end, float jaggedness)
        {
            List<Vector3> path = new List<Vector3>();
            path.Add(start);

            float distance = Vector3.Distance(start, end);
            int segments = Mathf.Max(2, Mathf.RoundToInt(distance * segmentsPerUnit));

            for (int i = 1; i < segments; i++)
            {
                float t = i / (float)segments;
                Vector3 straightPoint = Vector3.Lerp(start, end, t);
                Vector3 direction = (end - start).normalized;
                Vector3 perpendicular = new Vector3(-direction.y, direction.x, 0);

                float offsetAmount = UnityEngine.Random.Range(-jaggedness, jaggedness);
                float forwardBackOffset = UnityEngine.Random.Range(-jaggedness * 0.3f, jaggedness * 0.3f);

                Vector3 jaggedPoint = straightPoint + perpendicular * offsetAmount + direction * forwardBackOffset;
                path.Add(jaggedPoint);
            }

            path.Add(end);
            return path;
        }

        IEnumerator FireLightningRays()
        {
            if (gameObject == null) yield break;

            float chargePercent = (currentChargeSize - 0.01f) / (maxChargeSize - 0.01f);
            int rayCount = Mathf.RoundToInt(Mathf.Lerp(minRaycastCount, maxRaycastCount, chargePercent));

            int direction = GetFacingDirection();
            Vector3 startPosition = gameObject.transform.position + -gameObject.transform.up * (0.2f * direction);
            Vector3 baseDirection = -gameObject.transform.up * direction;

            List<GameObject> lineObjects = new List<GameObject>();
            List<LineRenderer> lineRenderers = new List<LineRenderer>();

            for (int i = 0; i < rayCount; i++)
            {
                float verticalOffset = UnityEngine.Random.Range(-raycastSpread, raycastSpread) * (i / (float)rayCount);
                Vector3 shootDirection = (baseDirection + Vector3.up * verticalOffset).normalized;

                List<Vector3> finalPath = new List<Vector3>();
                Vector3 currentPosition = startPosition;
                float remainingDistance = raycastDistance;
                int maxBounces = 5;
                int bounceCount = 0;

                HashSet<Collider2D> ignoreColliders = new HashSet<Collider2D>();
                foreach (var col in transform.root.GetComponentsInChildren<Collider2D>())
                {
                    ignoreColliders.Add(col);
                }

                while (remainingDistance > 0 && bounceCount < maxBounces)
                {
                    RaycastHit2D hit = Physics2D.Raycast(currentPosition, shootDirection, remainingDistance);

                    Vector3 endPoint;
                    bool targetDestroyed = false;

                    if (hit.collider != null && !ignoreColliders.Contains(hit.collider))
                    {
                        endPoint = hit.point;

                        hit.rigidbody.AddForce(shootDirection * 200f, ForceMode2D.Impulse);

                        var limbBehaviour = hit.collider.GetComponent<LimbBehaviour>();
                        if (limbBehaviour != null)
                        {
                            limbBehaviour.Health -= lightningDamage * chargePercent;
                            if (limbBehaviour.Health <= 0)
                            {
                                limbBehaviour.Crush();
                                targetDestroyed = true;
                            }
                        }

                        var destroy = hit.collider.GetComponent<DestroyableBehaviour>();
                        if (destroy != null)
                        {
                            destroy.Break();
                            targetDestroyed = true;
                        }
                    }
                    else
                    {
                        endPoint = currentPosition + shootDirection * remainingDistance;
                    }

                    List<Vector3> segmentPath = GenerateJaggedPath(currentPosition, endPoint, lightningJaggedeness);
                    for (int j = (finalPath.Count > 0 ? 1 : 0); j < segmentPath.Count; j++)
                    {
                        finalPath.Add(segmentPath[j]);
                    }

                    if (targetDestroyed && hit.collider != null)
                    {
                        currentPosition = endPoint + shootDirection * 0.2f;
                        remainingDistance -= hit.distance;
                        bounceCount++;
                    }
                    else
                    {
                        break;
                    }
                }

                GameObject lineObj = new GameObject("LightningRay" + i);
                LineRenderer lineRenderer = lineObj.AddComponent<LineRenderer>();
                lineRenderer.material = new Material(Shader.Find("Sprites/Default")) { color = Color.white * 2 };
                lineRenderer.startColor = new Color(1, 0.78f, 0, 0.6f);
                lineRenderer.endColor = new Color(1, 0.9f, 0, 0.6f);

                float lineWidth = currentChargeSize * 1f;
                lineRenderer.startWidth = lineWidth;
                lineRenderer.endWidth = lineWidth * 0.5f;

                lineRenderer.positionCount = finalPath.Count;
                for (int j = 0; j < finalPath.Count; j++)
                {
                    lineRenderer.SetPosition(j, finalPath[j]);
                }

                lineObjects.Add(lineObj);
                lineRenderers.Add(lineRenderer);

                yield return new WaitForSeconds(0.05f);
            }

            float flickerDuration = 0.5f;
            float flickerElapsed = 0f;
            while (flickerElapsed < flickerDuration)
            {
                foreach (var lineRenderer in lineRenderers)
                {
                    if (lineRenderer != null)
                    {
                        float alpha = UnityEngine.Random.Range(0.3f, 1f);
                        lineRenderer.startColor = new Color(1, 0.78f, 0, alpha);
                        lineRenderer.endColor = new Color(1, 0.9f, 0, alpha * 0.5f);
                    }
                }
                flickerElapsed += Time.deltaTime;
                yield return null;
            }

            float fadeDuration = 0.3f;
            float fadeElapsed = 0f;
            while (fadeElapsed < fadeDuration)
            {
                float fadePercent = fadeElapsed / fadeDuration;
                float alpha = 1f - fadePercent;
                foreach (var lineRenderer in lineRenderers)
                {
                    if (lineRenderer != null)
                    {
                        lineRenderer.startColor = new Color(1, 0.78f, 0, alpha);
                        lineRenderer.endColor = new Color(1, 0.9f, 0, alpha * 0.5f);
                    }
                }
                fadeElapsed += Time.deltaTime;
                yield return null;
            }

            foreach (var lineObj in lineObjects)
            {
                if (lineObj != null)
                {
                    Destroy(lineObj);
                }
            }
        }
    }

    public class LightDash : AbilityBase
    {
        public PersonBehaviour person;
        private PhysicalBehaviour phys;
        private LineRenderer line;
        private CursedEnergySystem curse;

        private bool isTargeting = false;
        private List<Vector3> dashPoints = new List<Vector3>();
        private float maxDistance = 100f;

        private const float DashForce = 800f;
        private const float AttackForce = 1000f;
        private const float TravelMaxDuration = 0.35f;

        void Awake()
        {
            person = GetComponentInParent<PersonBehaviour>();
            phys = GetComponent<PhysicalBehaviour>();
            curse = person.Limbs[0].gameObject.GetComponent<CursedEnergySystem>();
        }

        void Start()
        {
            line = gameObject.AddComponent<LineRenderer>();
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = Color.yellow;
            line.endColor = Color.yellow;
            line.startWidth = 0.12f;
            line.endWidth = 0.12f;
            line.positionCount = 2;
            line.sortingLayerName = "Foreground";
            line.sortingOrder = 100;
            line.enabled = false;
        }

        public override void OnCanChanged(bool value)
        {
            if (!value)
            {
                isTargeting = false;
                if (line != null) line.enabled = false;
                dashPoints.Clear();
            }
        }

        void Update()
        {
            if (!Can || person == null || !person.gameObject.activeInHierarchy) return;

            PhysicalBehaviour rootPhys = person.GetComponent<PhysicalBehaviour>();
            bool isSelected = SelectionController.Main.SelectedObjects.Contains(phys) ||
                              (rootPhys != null && SelectionController.Main.SelectedObjects.Contains(rootPhys));

            if (isSelected && InputSystem.Down("actmagma") && curse.minus(1000f))
            {
                if (!isTargeting && !GetComponent<CoroutineManager>())
                {
                    isTargeting = true;
                    line.enabled = true;
                    dashPoints.Clear();
                }
                else
                {
                    isTargeting = false;
                    line.enabled = false;
                }
            }

            if (isTargeting) UpdateTargeting();
        }

        private void UpdateTargeting()
        {
            Vector3 headPos = person.Limbs[2].transform.position;
            Vector3 lastPoint = dashPoints.Count > 0 ? dashPoints[dashPoints.Count - 1] : headPos;

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0f;

            Vector3 direction = (mousePos - lastPoint).normalized;
            float distance = Vector3.Distance(lastPoint, mousePos);
            if (distance > maxDistance) distance = maxDistance;

            Vector3 currentTarget = lastPoint + direction * distance;

            line.positionCount = dashPoints.Count + 2;
            line.SetPosition(0, headPos);
            for (int i = 0; i < dashPoints.Count; i++)
            {
                line.SetPosition(i + 1, dashPoints[i]);
            }
            line.SetPosition(line.positionCount - 1, currentTarget);

            if (InputSystem.Down("actmagma2") && dashPoints.Count < 10 && curse.minus(200f))
            {
                dashPoints.Add(currentTarget);
                ModAPI.CreateParticleEffect("Flash", currentTarget);
            }

            if (Input.GetMouseButtonDown(0))
            {
                var hit = Physics2D.OverlapPoint(mousePos);
                PersonBehaviour targetPerson = null;
                if (hit && hit.transform.root.TryGetComponent(out PersonBehaviour p) && p != person)
                    targetPerson = p;

                isTargeting = false;
                line.enabled = false;

                List<Vector3> finalPath = new List<Vector3>(dashPoints);
                finalPath.Add(currentTarget);

                StartCoroutine(FaJinDashRoutine(finalPath, targetPerson));
            }
        }

        private IEnumerator FaJinDashRoutine(List<Vector3> path, PersonBehaviour targetEnemy)
        {
            if (GetComponent<CoroutineManager>()) yield break;
            gameObject.AddComponent<CoroutineManager>();

            var dc = person.gameObject.GetComponent<DamageController>() ?? person.gameObject.AddComponent<DamageController>();
            var originalSettings = dc.GlobalStates.DamageSettings;
            dc.GlobalStates.DamageSettings = new DamageControllerBehaviour.DamageSettings() { multiplier = 0f, crushThreshold = 999999f };
            dc.UpdateAllStates(dc.GlobalStates);

            List<GameObject> tempVisuals = new List<GameObject>();

            foreach (var limb in person.Limbs)
            {
                var limbRenderer = limb.GetComponent<SpriteRenderer>();

                GameObject vRoot = new GameObject("FajinVisuals");
                vRoot.transform.SetParent(limb.transform);
                vRoot.transform.localPosition = Vector3.zero;
                vRoot.transform.localRotation = Quaternion.identity;
                vRoot.transform.localScale = Vector3.one;
                tempVisuals.Add(vRoot);

                var tObj = new GameObject("Trail");
                tObj.transform.SetParent(vRoot.transform);
                tObj.transform.localPosition = Vector3.zero;
                var trail = tObj.AddComponent<TrailRenderer>();
                trail.time = 0.25f;
                trail.startWidth = 0.15f;
                trail.endWidth = 0f;
                trail.material = new Material(Shader.Find("Sprites/Default"));
                trail.sortingOrder = limbRenderer.sortingOrder - 1;

                UnityEngine.Gradient grad = new UnityEngine.Gradient();
                grad.SetKeys(
                    new GradientColorKey[] { new GradientColorKey(Color.yellow, 0f), new GradientColorKey(Color.yellow, 1f) },
                    new GradientAlphaKey[] { new GradientAlphaKey(0.8f, 0f), new GradientAlphaKey(0f, 1f) }
                );
                trail.colorGradient = grad;

                var glow = ModAPI.CreateLight(vRoot.transform, Color.yellow, 2f, 1.5f);
                glow.transform.SetParent(vRoot.transform);
                ModAPI.CreateParticleEffect("Flash", limb.transform.position);
            }

            PoseManager.CreateAndSetPose(true, 0.3f, 10f, 10f, person, 15, 30, 20, -20, -80, -100, 80, -100, -110, 90, 10, -40, 110, 50);

            yield return new WaitForSeconds(0.05f);

            foreach (Vector3 currentTarget in path)
            {
                float startTime = Time.time;
                bool reached = false;
                float forceMag = (path.IndexOf(currentTarget) == path.Count - 1 && targetEnemy != null) ? AttackForce : DashForce;

                while (Time.time - startTime < TravelMaxDuration && !reached)
                {
                    Vector2 currentPos = person.Limbs[2].transform.position;
                    Vector2 dir = ((Vector2)currentTarget - currentPos).normalized;

                    Collider2D[] around = Physics2D.OverlapCircleAll(currentPos, 2.5f);
                    foreach (var col in around)
                    {
                        if (col.transform.root == person.transform) continue;
                        col.GetComponent<DestroyableBehaviour>()?.Break();
                        if (col.TryGetComponent(out Rigidbody2D rigid))
                        {
                            Vector2 pushDir = (col.transform.position - (Vector3)currentPos).normalized;
                            rigid.AddForce(pushDir * 200f, ForceMode2D.Impulse);
                        }
                    }

                    foreach (var limb in person.Limbs)
                    {
                        var rb = limb.PhysicalBehaviour.rigidbody;
                        rb.velocity = Vector2.Lerp(rb.velocity, dir * (forceMag / 5f), 0.4f);
                        rb.AddForce(dir * forceMag * rb.mass);
                    }

                    if (Vector2.Distance(currentPos, currentTarget) < 1.6f) reached = true;
                    yield return new WaitForFixedUpdate();
                }
                ModAPI.CreateParticleEffect("Flash", currentTarget);
            }

            if (targetEnemy != null)
            {
                foreach (var victimLimb in targetEnemy.Limbs)
                {
                    var vRb = victimLimb.PhysicalBehaviour.rigidbody;
                    victimLimb.Health -= 3000f;
                    vRb.AddForce((path[path.Count - 1] - person.transform.position).normalized * 2f, ForceMode2D.Impulse);
                    vRb.velocity *= 0.1f;
                    vRb.angularVelocity *= 0.1f;
                }
            }

            foreach (var limb in person.Limbs)
            {
                var rb = limb.PhysicalBehaviour.rigidbody;
                rb.velocity *= 0.01f;
                rb.angularVelocity *= 0.01f;
            }

            yield return new WaitForSeconds(0.15f);
            PoseManager.Clear(person);

            foreach (var v in tempVisuals) if (v) GameObject.Destroy(v);
            if (dc != null)
            {
                dc.GlobalStates.DamageSettings = originalSettings;
                dc.UpdateAllStates(dc.GlobalStates);
                GameObject.Destroy(dc);
            }
            if (GetComponent<CoroutineManager>()) Destroy(GetComponent<CoroutineManager>());
        }

        void OnDestroy() { if (line) GameObject.Destroy(line); }
    }
    #endregion

    #region yujis
    public class PiercingBlood : AbilityBase
    {
        private CursedEnergySystem curse;

        [Header("Settings")]
        public float speed = 5f;
        public float targetInfluence = 0.5f;
        public float trailFadeSpeed = 10f;
        public LayerMask hitLayers = -1;

        [Header("Visual")]
        public LineRenderer lineRenderer;
        public Color lineColor = new Color(0.8f, 0f, 0f, 0.8f);
        public float lineWidth = 0.15f;

        private bool isSelectingTarget = false;
        private GameObject targetMarker;
        private List<Transform> targets = new List<Transform>();
        private const int MaxTargets = 10;
        private bool isMoving = false;

        private List<Vector3> pathPoints = new List<Vector3>();

        void Start()
        {
            var person = gameObject.GetComponentInParent<PersonBehaviour>();
            curse = person.Limbs[0].GetComponent<CursedEnergySystem>();

            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
                lineRenderer.startWidth = lineWidth;
                lineRenderer.endWidth = lineWidth;
                Material mat = new Material(Shader.Find("Sprites/Default")) { mainTexture = Mod.blood };
                lineRenderer.material = mat;
                lineRenderer.startColor = lineColor;
                lineRenderer.endColor = lineColor;
            }
            lineRenderer.enabled = false;
        }

        void Update()
        {
            if (!Can) return;

            bool isSelected = SelectionController.Main != null &&
                              SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>());

            if (isSelected)
            {
                if (InputSystem.Down("actmagma") && !isSelectingTarget && !isMoving)
                {
                    targets.Clear();
                    StartTargetSelection();
                }
            }

            if (isSelectingTarget)
            {
                UpdateTargetMarker();

                if (Input.GetMouseButtonDown(0))
                {
                    TryAddTarget();
                }

                if (Input.GetMouseButtonDown(1))
                {
                    if (targets.Count > 0)
                        LaunchRays();
                    else
                        CancelTargetSelection();
                }
            }
        }

        public override void OnCanChanged(bool value)
        {
            if (!value)
            {
                CancelTargetSelection();
            }
        }

        void StartTargetSelection()
        {
            if (targetMarker == null)
            {
                targetMarker = new GameObject("TargetMarker");
                targetMarker.transform.localScale /= 4f;
                var sr = targetMarker.AddComponent<SpriteRenderer>();
                sr.sortingLayerName = "Top";
                sr.sprite = Mod.target;
                sr.color = Color.red;
            }
            targetMarker.transform.position = Global.main.MousePosition;
            isSelectingTarget = true;
        }

        void UpdateTargetMarker()
        {
            if (targetMarker != null)
                targetMarker.transform.position = Global.main.MousePosition;
        }

        void TryAddTarget()
        {
            var cast = Physics2D.OverlapCircle(Global.main.MousePosition, ModAPI.PixelSize * 3f,
                       LayerMask.GetMask("Objects", "CollidingDebris", "Debris", "Limbs"));

            if (cast != null)
            {
                var other = cast.transform.gameObject;
                if (other.TryGetComponent(out PhysicalBehaviour hitPhys))
                {
                    if (!targets.Contains(hitPhys.transform))
                    {
                        targets.Add(hitPhys.transform);

                        Debug.Log($"Target added: {hitPhys.name} ({targets.Count}/{MaxTargets})");
                    }
                }
            }

            if (targets.Count >= MaxTargets)
            {
                LaunchRays();
            }
        }

        void LaunchRays()
        {
            isSelectingTarget = false;
            if (targetMarker != null)
                Destroy(targetMarker);

            if (!curse.minus(1000)) return;

            foreach (var t in targets)
            {
                if (t != null)
                    StartCoroutine(FireAtTarget(t));
            }

            targets.Clear();
        }

        IEnumerator FireAtTarget(Transform target)
        {
            isMoving = true;

            List<Vector3> myPath = new List<Vector3>();
            Vector3 currentPosition = transform.position;
            myPath.Add(currentPosition);

            GameObject lineObj = new GameObject("BloodRay_Line");
            LineRenderer myLine = lineObj.AddComponent<LineRenderer>();
            myLine.startWidth = lineWidth;
            myLine.endWidth = lineWidth;
            Material mat = new Material(Shader.Find("Sprites/Default")) { mainTexture = Mod.blood };
            myLine.material = mat;
            myLine.startColor = lineColor;
            myLine.endColor = lineColor;
            myLine.sortingLayerName = "Top";

            HashSet<Collider2D> ignoreColliders = new HashSet<Collider2D>();
            foreach (var col in transform.root.GetComponentsInChildren<Collider2D>())
                ignoreColliders.Add(col);

            HashSet<Collider2D> targetColliders = new HashSet<Collider2D>();
            if (target != null)
            {
                Transform targetRoot = target.parent != null ? target.parent : target;

                foreach (var col in targetRoot.GetComponentsInChildren<Collider2D>(true))
                    targetColliders.Add(col);

                foreach (var col in target.GetComponentsInChildren<Collider2D>(true))
                    targetColliders.Add(col);
            }

            bool hitTarget = false;
            int maxIterations = 2000;
            int iteration = 0;

            while (!hitTarget && iteration < maxIterations)
            {
                iteration++;

                if (target == null)
                {
                    hitTarget = true;
                    break;
                }

                Vector3 toTarget = (target.position - currentPosition).normalized;

                RaycastHit2D obstacle = Physics2D.Raycast(
                    currentPosition,
                    toTarget,
                    Vector2.Distance(currentPosition, target.position),
                    hitLayers
                );

                Vector3 moveDirection;

                if (obstacle.collider != null && targetColliders.Contains(obstacle.collider))
                    moveDirection = toTarget;
                else if (obstacle.collider != null && !ignoreColliders.Contains(obstacle.collider))
                    moveDirection = FindBypassDirection(currentPosition, target.position, obstacle, ignoreColliders, targetColliders);
                else
                    moveDirection = toTarget;

                float stepSize = speed * 0.15f;

                RaycastHit2D stepHit = Physics2D.Raycast(currentPosition, moveDirection, stepSize, hitLayers);

                if (stepHit.collider != null && !ignoreColliders.Contains(stepHit.collider))
                {
                    myPath.Add(stepHit.point);
                    UpdateLineRenderer(myLine, myPath);
                    yield return new WaitForSeconds(0.01f);

                    OnHitObject(stepHit, moveDirection);

                    if (targetColliders.Contains(stepHit.collider) ||
                        stepHit.collider.transform == target ||
                        stepHit.collider.transform.IsChildOf(target.root))
                    {
                        hitTarget = true;
                    }
                    else
                    {
                        currentPosition = (Vector3)stepHit.point + moveDirection * (ModAPI.PixelSize * 2f);
                    }

                    if (hitTarget)
                    {
                        StartCoroutine(FadeAndDestroyLine(myLine, myPath, lineObj));
                        break;
                    }
                }
                else
                {
                    Vector3 endPoint = currentPosition + moveDirection * stepSize;
                    myPath.Add(endPoint);
                    currentPosition = endPoint;
                }

                if (Vector2.Distance(currentPosition, target.position) < stepSize * 2f)
                {
                    RaycastHit2D finalHit = Physics2D.Raycast(
                        currentPosition,
                        (target.position - currentPosition).normalized,
                        stepSize * 3f,
                        hitLayers
                    );

                    if (finalHit.collider != null && !ignoreColliders.Contains(finalHit.collider))
                    {
                        myPath.Add(finalHit.point);
                        UpdateLineRenderer(myLine, myPath);
                        yield return new WaitForSeconds(0.01f);
                        OnHitObject(finalHit, (target.position - currentPosition).normalized);
                    }

                    hitTarget = true;
                    StartCoroutine(FadeAndDestroyLine(myLine, myPath, lineObj));
                    break;
                }

                UpdateLineRenderer(myLine, myPath);
                yield return new WaitForSeconds(0.03f);
            }

            if (!hitTarget)
                StartCoroutine(FadeAndDestroyLine(myLine, myPath, lineObj));

            isMoving = false;
        }

        void UpdateLineRenderer(LineRenderer lr, List<Vector3> points)
        {
            if (points.Count > 0)
            {
                lr.enabled = true;
                lr.positionCount = points.Count;
                for (int i = 0; i < points.Count; i++)
                    lr.SetPosition(i, points[i]);
            }
        }

        IEnumerator FadeAndDestroyLine(LineRenderer lr, List<Vector3> points, GameObject lineObj)
        {
            while (points.Count > 1)
            {
                int toRemove = Mathf.CeilToInt(trailFadeSpeed * 0.03f);
                toRemove = Mathf.Min(toRemove, points.Count - 1);
                if (toRemove > 0)
                    points.RemoveRange(0, toRemove);

                UpdateLineRenderer(lr, points);
                yield return new WaitForSeconds(0.02f);
            }

            if (lineObj != null)
                Destroy(lineObj);
        }

        Vector3 FindBypassDirection(Vector3 from, Vector3 targetPos, RaycastHit2D obstacle,
            HashSet<Collider2D> ignoreColliders, HashSet<Collider2D> targetColliders)
        {
            Vector3 toTarget = (targetPos - from).normalized;
            float[] angles = { 30f, 45f, 60f, 75f, 90f, 105f, 120f };

            Vector3 bestDir = toTarget;
            float bestScore = float.MinValue;

            foreach (float angle in angles)
            {
                Vector3 dirRight = Quaternion.Euler(0, 0, -angle) * toTarget;
                Vector3 dirLeft = Quaternion.Euler(0, 0, angle) * toTarget;

                foreach (Vector3 dir in new[] { dirRight, dirLeft })
                {
                    RaycastHit2D check = Physics2D.Raycast(from, dir, speed * 3f, hitLayers);

                    bool pathFree = check.collider == null ||
                                    ignoreColliders.Contains(check.collider) ||
                                    targetColliders.Contains(check.collider);

                    if (pathFree)
                    {
                        float score = Vector3.Dot(dir, toTarget);
                        Vector3 futurePos = from + dir * speed * 3f;
                        float distToObstacle = Vector2.Distance(futurePos, obstacle.collider.bounds.center);
                        score += distToObstacle * 0.1f;

                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestDir = dir;
                        }
                    }
                }
            }

            return bestDir.normalized;
        }

        void OnHitObject(RaycastHit2D hit, Vector3 direction)
        {
            var eff = ModAPI.CreateParticleEffect("BloodExplosion", hit.point);
            if (eff != null) eff.transform.localScale = Vector3.one * 0.4f;

            var limb = hit.collider.GetComponent<LimbBehaviour>();
            if (limb != null)
            {
                limb.Health -= speed * 500f;
                if (limb.Health <= 0)
                {
                    if (UnityEngine.Random.value > 0.5f) limb.Crush();
                    else limb.Slice();
                }
            }

            if (hit.collider.TryGetComponent(out PhysicalBehaviour phys))
            {
                if (phys.gameObject.GetComponent<Rigidbody2D>() != null)
                {
                    Vector2 hitPoint = hit.point;

                    Vector2 shotDir = new Vector2(
                        UnityEngine.Random.Range(-0.5f, 0.5f),
                        UnityEngine.Random.Range(-0.5f, 0.5f)
                    ).normalized;

                    Shot shot = new Shot(shotDir, hitPoint, UnityEngine.Random.Range(100f, 500f));

                    phys.SendMessage("Stabbed", SendMessageOptions.DontRequireReceiver);
                    phys.SendMessage("Shot", shot, SendMessageOptions.DontRequireReceiver);
                }
            }

            var rb = hit.collider.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.AddForce((Vector2)direction * speed * 15f, ForceMode2D.Impulse);

            var destroy = hit.collider.GetComponent<DestroyableBehaviour>();
            if (destroy != null)
                destroy.Break();
        }

        void UpdateLine()
        {
            if (pathPoints.Count > 0)
            {
                lineRenderer.enabled = true;
                lineRenderer.positionCount = pathPoints.Count;
                for (int i = 0; i < pathPoints.Count; i++)
                    lineRenderer.SetPosition(i, pathPoints[i]);
            }
        }

        IEnumerator FadeTrail()
        {
            while (isMoving || pathPoints.Count > 0)
            {
                yield return new WaitForSeconds(0.01f);

                int toRemove = Mathf.CeilToInt(trailFadeSpeed * 0.01f);
                if (pathPoints.Count > 2)
                {
                    toRemove = Mathf.Min(toRemove, pathPoints.Count - 2);
                    if (toRemove > 0)
                    {
                        pathPoints.RemoveRange(0, toRemove);
                        UpdateLine();
                    }
                }
            }

            pathPoints.Clear();
            lineRenderer.enabled = false;
        }

        void CancelTargetSelection()
        {
            isSelectingTarget = false;
            targets.Clear();
            if (targetMarker != null)
                Destroy(targetMarker);
        }

        void OnDestroy()
        {
            if (targetMarker != null)
                Destroy(targetMarker);
        }
    }

    public class SliceZone : AbilityBase
    {
        public float zoneSize = 30f;
        public int gridCount = 25;
        public float damage = 50f;
        public float waveDelay = 0.02f;

        private bool isActive;
        private CursedEnergySystem curse;
        private PersonBehaviour person;
        private List<GameObject> activeSlashes = new List<GameObject>();

        void Start()
        {
            person = gameObject.GetComponentInParent<PersonBehaviour>();
            curse = person.Limbs[0].GetComponent<CursedEnergySystem>();
        }

        void Update()
        {
            if (!Can || isActive) return;

            if (SelectionController.Main != null &&
                SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()))
            {
                if (InputSystem.Down("actmagma"))
                {
                    if (curse.minus(1000))
                        Activate(transform.position);
                }
            }
        }

        public void Activate(Vector2 center)
        {
            if (isActive) return;
            StartCoroutine(CreateGridSlashes(center));
        }

        IEnumerator CreateGridSlashes(Vector2 center)
        {
            isActive = true;

            float cellSize = zoneSize / gridCount;
            Vector2 start = center - Vector2.one * zoneSize / 2f;

            HashSet<PhysicalBehaviour> hitPhys = new HashSet<PhysicalBehaviour>();
            HashSet<LimbBehaviour> hitLimbs = new HashSet<LimbBehaviour>();

            for (int y = 0; y < gridCount; y++)
            {
                for (int x = 0; x < gridCount; x++)
                {
                    Vector2 cellCenter = start + new Vector2(
                        x * cellSize + cellSize / 2f,
                        y * cellSize + cellSize / 2f
                    );

                    Vector2 dir = ((x + y) % 2 == 0) ? Vector2.right : Vector2.up;

                    CreateSlashEffect(cellCenter, dir);

                    Collider2D[] hits = Physics2D.OverlapBoxAll(cellCenter, Vector2.one * cellSize, 0f);

                    foreach (var hit in hits)
                    {
                        if (hit == null) continue;

                        var hitPerson = hit.GetComponentInParent<PersonBehaviour>();
                        if (hitPerson != null && hitPerson == person)
                            continue;

                        LimbBehaviour limb = hit.GetComponent<LimbBehaviour>();

                        if (limb != null)
                        {
                            if (hitLimbs.Contains(limb)) continue;

                            Vector2 hitPoint = hit.ClosestPoint(cellCenter);

                            hitLimbs.Add(limb);

                            limb.CirculationBehaviour.Cut(hitPoint, dir);

                            limb.Health -= UnityEngine.Random.Range(10000f, 20000f);

                            if (limb.Health <= 0f)
                            {
                                limb.PhysicalBehaviour.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                            }

                            continue;
                        }

                        PhysicalBehaviour phys = hit.GetComponent<PhysicalBehaviour>();

                        if (phys != null && !hitPhys.Contains(phys))
                        {
                            hitPhys.Add(phys);

                            if (phys.gameObject.GetComponent<Rigidbody2D>() != null)
                            {
                                Vector2 hitPoint = hit.ClosestPoint(cellCenter);

                                Vector2 shotDir = new Vector2(
                                    UnityEngine.Random.Range(-0.5f, 0.5f),
                                    UnityEngine.Random.Range(-0.5f, 0.5f)
                                ).normalized;

                                Shot shot = new Shot(shotDir, hitPoint, UnityEngine.Random.Range(1000f, 3000f));

                                phys.SendMessage("Stabbed", SendMessageOptions.DontRequireReceiver);
                                phys.SendMessage("Shot", shot, SendMessageOptions.DontRequireReceiver);
                            }
                        }
                    }
                }

                yield return new WaitForSeconds(waveDelay);
            }

            isActive = false;
        }

        void CreateSlashEffect(Vector2 position, Vector2 direction)
        {
            if (Mod.slice == null) return;

            GameObject slash = new GameObject("SlashEffect");
            slash.transform.position = position;
            activeSlashes.Add(slash);

            SpriteRenderer sr = slash.AddComponent<SpriteRenderer>();
            sr.sprite = Mod.slice;
            sr.sortingLayerName = "Foreground";
            sr.color = Color.white * 2f;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            slash.transform.rotation = Quaternion.Euler(0, 0, angle);

            slash.transform.localScale = new Vector3(0f, 1f, 1f);

            StartCoroutine(AnimateSlash(slash));
        }

        IEnumerator AnimateSlash(GameObject slash)
        {
            float duration = 0.15f;
            float time = 0f;

            while (time < duration && slash != null)
            {
                time += Time.deltaTime;
                float t = time / duration;

                float length = Mathf.Lerp(1f, 0f, t);
                float width = Mathf.Lerp(0f, 4f, t);

                slash.transform.localScale = new Vector3(length, width, 1f);

                yield return null;
            }

            if (slash != null)
            {
                activeSlashes.Remove(slash);
                Destroy(slash);
            }
        }

        void OnDestroy()
        {
            StopAllCoroutines();

            foreach (var slash in activeSlashes)
            {
                if (slash != null)
                    Destroy(slash);
            }

            activeSlashes.Clear();
        }
    }

    public class UntouchableSliceController : AbilityBase
    {
        private readonly List<UntouchableSlice> slices = new List<UntouchableSlice>();
        private PersonBehaviour person;

        void Start()
        {
            person = GetComponent<PersonBehaviour>();
            if (person == null) return;

            foreach (var limb in person.Limbs)
            {
                if (limb == null) continue;

                var slice = limb.gameObject.AddComponent<UntouchableSlice>();
                slices.Add(slice);
            }
        }

        public override void OnCanChanged(bool value)
        {
            foreach (var slice in slices)
            {
                if (slice != null)
                    slice.Can = value;
            }
        }
    }

    public class UntouchableSlice : MonoBehaviour
    {
        private PersonBehaviour person;
        private CursedEnergySystem curse;

        public bool Can = false;

        void Start()
        {
            person = GetComponentInParent<PersonBehaviour>();
            if (person != null)
            {
                curse = person.Limbs[0].GetComponent<CursedEnergySystem>();
            }
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (!Can) return;
            if (collision.contactCount == 0) return;
            if (collision.gameObject.layer != 9) return;
            if (!curse.minus(50)) return;

            if (!collision.gameObject.TryGetComponent(out PhysicalBehaviour phys)) return;

            ContactPoint2D contact = collision.GetContact(0);

            Vector2 hitPoint = contact.point;
            Vector2 shotDir = new Vector2(UnityEngine.Random.value, UnityEngine.Random.value).normalized;

            Shot shot = new Shot(shotDir, hitPoint, UnityEngine.Random.Range(250, 1000));

            phys.SendMessage("Stabbed", SendMessageOptions.DontRequireReceiver);
            phys.SendMessage("Shot", shot, SendMessageOptions.DontRequireReceiver);

            CreateSlashEffect(hitPoint, shotDir);
        }

        void CreateSlashEffect(Vector2 position, Vector2 direction)
        {
            if (Mod.slice == null) return;

            GameObject slash = new GameObject("SlashEffect");
            slash.transform.position = position;

            SpriteRenderer sr = slash.AddComponent<SpriteRenderer>();
            sr.sprite = Mod.slice;
            sr.sortingLayerName = "Foreground";

            sr.color = Color.white * 2f;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            slash.transform.rotation = Quaternion.Euler(0, 0, angle);

            slash.transform.localScale = new Vector3(0f, 1f, 1f);

            StartCoroutine(AnimateSlash(slash));
        }

        IEnumerator AnimateSlash(GameObject slash)
        {
            float duration = 0.15f;
            float time = 0f;

            while (time < duration && slash != null)
            {
                time += Time.deltaTime;
                float t = time / duration;

                float length = Mathf.Lerp(1f, 0f, t);
                float width = Mathf.Lerp(0f, 1f, t);

                slash.transform.localScale = new Vector3(length, width, 1f);

                yield return null;
            }

            if (slash != null)
                Destroy(slash);
        }
    }

    public class BlackFlash : AbilityBase
    {
    }

    public class BlackFlashLightning : MonoBehaviour
    {
        private LineRenderer lr;
        private int segments;
        private float length;

        public void Init(int segmentCount, float len)
        {
            segments = segmentCount;
            length = len;

            lr = GetComponent<LineRenderer>();
            StartCoroutine(JitterRoutine());
        }

        IEnumerator JitterRoutine()
        {
            for (int i = 0; i < 3; i++)
            {
                Generate();
                yield return new WaitForSeconds(0.1f);
            }

            Destroy(gameObject);
        }

        void Generate()
        {
            Vector3[] points = new Vector3[segments];

            Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
            Vector3 localEnd = new Vector3(dir.x, dir.y, 0f) * length;

            points[0] = Vector3.zero;

            for (int i = 1; i < segments - 1; i++)
            {
                float t = i / (float)(segments - 1);
                Vector3 pos = Vector3.Lerp(Vector3.zero, localEnd, t);

                Vector2 offset = UnityEngine.Random.insideUnitCircle * UnityEngine.Random.Range(0.15f, 0.4f);
                pos += new Vector3(offset.x, offset.y, 0f);

                points[i] = pos;
            }

            points[segments - 1] = localEnd;

            lr.SetPositions(points);
        }
    }

    public class SuperDismantle : AbilityBase
    {
        private PersonBehaviour person;
        private Collider2D[] origins;
        private PhysicalBehaviour physicalBehaviour;
        private CursedEnergySystem cursedEnergy;

        private GameObject chargingSphere;
        private bool isCharging = false;
        private float currentChargeSize = 0.01f;
        private float maxChargeSize = 0.5f;
        private float chargeSpeed = 0.2f;
        private float manaDrainPerSecond = 1000;

        private float raycastDistance = 100f;
        private int minRaycastCount = 1;
        private int maxRaycastCount = 10;
        private float raycastSpread = 0.01f;
        private float lightningDamage = 10000f;

        private float lightningJaggedeness = 0.5f;
        private int segmentsPerUnit = 3;

        void Start()
        {
            physicalBehaviour = GetComponent<PhysicalBehaviour>();
            person = GetComponent<PersonBehaviour>();
            if (person == null)
            {
                person = GetComponentInParent<PersonBehaviour>();
                if (person == null)
                {
                    Debug.LogWarning("PersonBehaviour not found for SuperDismantle!");
                }
            }
            origins = GetComponentsInChildren<Collider2D>();

            cursedEnergy = person.Limbs[0].gameObject.GetComponent<CursedEnergySystem>();
            if (cursedEnergy == null)
                cursedEnergy = person.Limbs[0].gameObject.GetComponent<CursedEnergySystem>();
        }

        void Update()
        {
            if (!Can) return;

            if (SelectionController.Main != null && SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()))
            {
                if (InputSystem.Down("actmagma") && !isCharging)
                {
                    StartCharging();
                }
                else if (isCharging && InputSystem.Held("actmagma"))
                {
                    ChargeUpdate();
                }
                else if (isCharging && InputSystem.Up("actmagma"))
                {
                    ReleaseCharge();
                }
            }
        }

        int GetFacingDirection()
        {
            return transform.localScale.x < 0 ? -1 : 1;
        }

        void StartCharging()
        {
            if (gameObject == null) return;
            if (!cursedEnergy.minus(1000f)) return;

            isCharging = true;
            currentChargeSize = 0.01f;

            int direction = GetFacingDirection();
            chargingSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            chargingSphere.transform.position = gameObject.transform.position + -gameObject.transform.up * (0.2f * direction);
            chargingSphere.transform.localScale = Vector3.one * currentChargeSize;

            Renderer renderer = chargingSphere.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = new Color(0.2f, 0.2f, 0.2f, 0.6f);
            renderer.material = mat;

            Destroy(chargingSphere.GetComponent<Collider>());
        }

        void ChargeUpdate()
        {
            if (gameObject == null || chargingSphere == null) return;

            bool isMaxCharge = currentChargeSize >= maxChargeSize;

            if (!isMaxCharge)
            {
                float sizeIncrease = chargeSpeed * Time.deltaTime;
                currentChargeSize += sizeIncrease;
                currentChargeSize = Mathf.Min(currentChargeSize, maxChargeSize);
                chargingSphere.transform.localScale = Vector3.one * currentChargeSize;
            }

            int direction = GetFacingDirection();
            chargingSphere.transform.position =
                gameObject.transform.position +
                -gameObject.transform.up * ((0.2f + currentChargeSize * 0.5f) * direction);

            if (!isMaxCharge && cursedEnergy != null)
            {
                float cost = manaDrainPerSecond * Time.deltaTime;
                bool hasEnough = cursedEnergy.minus(cost);

                if (!hasEnough)
                {
                    ReleaseCharge();
                    return;
                }
            }
        }


        void ReleaseCharge()
        {
            isCharging = false;
            if (chargingSphere != null)
            {
                Destroy(chargingSphere);
            }
            StartCoroutine(FireLightningRays());
        }

        IEnumerator FireLightningRays()
        {
            if (gameObject == null) yield break;

            float chargePercent = (currentChargeSize - 0.01f) / (maxChargeSize - 0.01f);
            Vector3 startPosition = gameObject.transform.position + -gameObject.transform.up * (0.2f);
            Vector2 direction = (transform.rotation * -Vector2.up).normalized;

            GameObject airObj = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            airObj.transform.position = startPosition;
            airObj.transform.rotation = transform.rotation * Quaternion.Euler(0, 0, 90f);

            SpriteRenderer sr = airObj.GetOrAddComponent<SpriteRenderer>();
            sr.sprite = Mod.dismantle;
            sr.flipX = true;
            sr.sortingOrder = 11;
            sr.material = new Material(Shader.Find("Sprites/Default")) { color = Color.white * 2 };

            CircleCollider2D col = airObj.GetOrAddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.5f;

            float scale = Mathf.Lerp(1f, 4f, chargePercent);
            airObj.transform.localScale = new Vector3(1f, 0.3f, 1f) * scale;

            if (person != null)
            {
                var noCollide = airObj.AddComponent<NoCollide>();
                noCollide.NoCollideSetA = person.GetComponentsInChildren<Collider2D>();
                noCollide.NoCollideSetB = new Collider2D[] { col };
            }

            SuperDismantleImpact imp = airObj.GetOrAddComponent<SuperDismantleImpact>();
            imp.lifetime = Mathf.Lerp(1.5f, 4f, chargePercent);
            imp.damageAmount = lightningDamage * chargePercent;
            imp.lifetimeReductionOnHit = 0.3f;
            imp.person = person;

            Rigidbody2D rb = airObj.GetOrAddComponent<Rigidbody2D>();
            float forceAmount = Mathf.Lerp(25f, 70f, chargePercent);
            rb.velocity = forceAmount * direction;

            imp.flyDirection = direction;

            yield break;
        }
    }

    public class SuperDismantleImpact : MonoBehaviour
    {
        public Vector2 flyDirection;
        public float lifetime = 3f;
        public float damageAmount = 5000f;
        public float lifetimeReductionOnHit = 0.3f;
        public PersonBehaviour person;

        private float timer;
        private Rigidbody2D rb;
        private HashSet<GameObject> hitObjects = new HashSet<GameObject>();

        private void Awake()
        {
            rb = gameObject.GetOrAddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
        }

        void Start()
        {
            timer = lifetime;
        }

        void Update()
        {
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                Destroy(gameObject);
            }
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (other == null || other.isTrigger)
                return;

            if (person != null &&
                (other.gameObject == person.gameObject ||
                 other.transform.IsChildOf(person.transform)))
                return;

            if (hitObjects.Contains(other.gameObject))
                return;

            hitObjects.Add(other.gameObject);

            PhysicalBehaviour phys = other.GetComponent<PhysicalBehaviour>();
            if (phys == null)
                return;

            Vector2 hitPoint = other.ClosestPoint(transform.position);
            Vector2 shotDir = flyDirection.normalized;

            Shot shot = new Shot(shotDir, hitPoint, damageAmount);

            phys.SendMessage("Stabbed", SendMessageOptions.DontRequireReceiver);
            phys.SendMessage("Shot", shot, SendMessageOptions.DontRequireReceiver);

            timer -= 0.001f;

            if (timer <= 0f)
                Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (this == null) return;

            var explosion = ModAPI.CreateParticleEffect("BigExplosion", transform.position);

            if (explosion != null)
            {
                float finalDamage = damageAmount;
                float finalSize = damageAmount * 0.1f;
                float finalKnockback = damageAmount;

                ParticleSystem ps = explosion.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    var main = ps.main;
                    main.startSize = finalSize;
                    main.startColor = new Color(0.7f, 0.7f, 0.7f, 0.8f);
                    main.simulationSpeed = 3f;
                }

                ExplosionDamageHandler handler = explosion.AddComponent<ExplosionDamageHandler>();
                handler.Setup(
                    finalDamage,
                    finalSize,
                    finalKnockback,
                    person?.gameObject ?? gameObject
                );

                PlaySoundEffectOnly(transform.position);

                if (CameraShakeBehaviour.main)
                {
                    CameraShakeBehaviour.main.Shake(Mathf.Clamp(damageAmount * 0.005f, 0.1f, 5f), transform.position);
                }
            }
        }

        private void PlaySoundEffectOnly(Vector2 position)
        {
            GameObject soundOnly = ModAPI.CreateParticleEffect("BigExplosion", position);
            if (soundOnly != null)
            {
                foreach (var renderer in soundOnly.GetComponentsInChildren<Renderer>())
                    renderer.enabled = false;

                foreach (var ps in soundOnly.GetComponentsInChildren<ParticleSystem>())
                {
                    var main = ps.main;
                    main.startSpeed = new ParticleSystem.MinMaxCurve(0f);
                    ps.Clear();
                    ps.Stop();
                }
                Destroy(soundOnly, 3f);
            }
        }
    }

    public class ExplosionDamageHandler : MonoBehaviour
    {
        private float damage;
        private float pushForce;
        private float sizeMultiplier;
        private GameObject owner;

        private HashSet<GameObject> hitObjects = new HashSet<GameObject>();

        public void Setup(float dmg, float sizeMult, float force, GameObject ownerObj)
        {
            damage = dmg;
            pushForce = force;
            sizeMultiplier = sizeMult;
            owner = ownerObj;

            BoxCollider2D boxCol = gameObject.AddComponent<BoxCollider2D>();
            boxCol.isTrigger = true;

            float colliderDimension = Mathf.Clamp(5f * sizeMultiplier, 1f, 20f);
            boxCol.size = new Vector2(colliderDimension, colliderDimension);

            Collider2D[] initialHits = Physics2D.OverlapBoxAll(transform.position, boxCol.size, transform.eulerAngles.z);

            foreach (Collider2D hit in initialHits)
            {
                ProcessHit(hit);
            }

            Destroy(this, 0.1f);
            Destroy(boxCol, 0.1f);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            ProcessHit(other);
        }

        private void ProcessHit(Collider2D other)
        {
            if (other == null || other.isTrigger || IsChildOrSelf(other.gameObject)) return;
            if (hitObjects.Contains(other.gameObject)) return;

            hitObjects.Add(other.gameObject);
            ApplyExplosionEffect(other);
        }

        void ApplyExplosionEffect(Collider2D other)
        {
            LimbBehaviour limb = other.GetComponent<LimbBehaviour>();

            if (other.attachedRigidbody != null)
            {
                Vector2 dir = ((Vector2)other.transform.position - (Vector2)transform.position);
                if (dir.magnitude > 0.01f)
                {
                    dir.Normalize();
                    other.attachedRigidbody.AddForce(dir * pushForce, ForceMode2D.Impulse);
                }
            }

            if (limb != null && !limb.ImmuneToDamage)
            {
                limb.Health -= damage;

                Vector2 hitPoint = other.ClosestPoint(transform.position);
                Vector2 dir = ((Vector2)other.transform.position - (Vector2)transform.position);

                if (dir.magnitude > 0.01f)
                    dir.Normalize();
                else
                    dir = Vector2.up;

                if (damage >= 1500f && UnityEngine.Random.value <= 0.3f)
                {
                    limb.BreakBone();
                }

                other.SendMessage("Shot", new Shot(dir, hitPoint, 100f), SendMessageOptions.DontRequireReceiver);
            }

            other.SendMessage("Break", SendMessageOptions.DontRequireReceiver);
            other.gameObject.GetComponent<DestroyableBehaviour>()?.Break();
        }

        bool IsChildOrSelf(GameObject obj)
        {
            if (obj == null || owner == null) return false;
            return obj == owner || obj.transform.IsChildOf(owner.transform);
        }
    }
    #endregion

    #region Giver
    public class QuirkMenu : MonoBehaviour
    {
        public class CurseEntry
        {
            public string Name;
            public Sprite Icon;
            public string Id;
        }

        private List<CurseEntry> Curses = new List<CurseEntry>();
        private GameObject uiObject;
        private Transform iconContainer;

        public class CursePointer : MonoBehaviour
        {
            public string CurseId;
            private GameObject visual;
            private string[] pool = { "Curse System", "Black Flash", "Mass/Punch" };

            void Start()
            {
                visual = new GameObject("PointerStar");
                var ren = visual.AddComponent<SpriteRenderer>();
                ren.sprite = Mod.target;
                ren.sortingOrder = 1000;
                visual.transform.localScale = Vector3.one * 1.5f;
            }

            void Update()
            {
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                mousePos.z = 0;
                if (visual != null) visual.transform.position = mousePos;
                if (Input.GetMouseButtonDown(0))
                {
                    var hit = Physics2D.OverlapPoint(mousePos);
                    if (hit != null)
                    {
                        var person = hit.GetComponentInParent<PersonBehaviour>();
                        if (person != null) Apply(person);
                        else Cancel();
                    }
                    else Cancel();
                }
                if (Input.GetMouseButtonDown(1)) Cancel();
            }

            void Apply(PersonBehaviour person)
            {
                string finalId = (CurseId == "Random") ? pool[UnityEngine.Random.Range(0, pool.Length)] : CurseId;
                if (!CheckDuplicate(person, finalId))
                {
                    if (finalId == "Curse System") person.gameObject.AddComponent<CursedSystemGiver>();
                    if (finalId == "Black Flash") person.gameObject.AddComponent<BlackFlashGiver>();
                    if (finalId == "Mass/Punch") person.gameObject.AddComponent<PunchPowerGiver>();
                    ModAPI.Notify($"{finalId} Given!");
                }
                else ModAPI.Notify("Already has this Curse!");
                Cancel();
            }

            private bool CheckDuplicate(PersonBehaviour p, string id)
            {
                if (id == "Curse System") return p.GetComponentInChildren<CursedSystemGiver>() || p.GetComponentInChildren<CursedEnergySystem>();
                if (id == "Black Flash") return p.GetComponentInChildren<BlackFlashGiver>() || p.GetComponentInChildren<BlackFlash>();
                if (id == "Mass/Punch") return p.GetComponentInChildren<PunchPowerGiver>() || p.GetComponentInChildren<PowerfulHandSmashCont>();
                return false;
            }
            void Cancel() { if (visual != null) Destroy(visual); Destroy(gameObject); }
        }

        void Start()
        {
            InitQuirks();
            CreateUI();
        }

        void InitQuirks()
        {
            Curses.Add(new CurseEntry { Name = "Curse System", Icon = Mod.cs, Id = "Curse System" });
            Curses.Add(new CurseEntry { Name = "Black Flash", Icon = Mod.bf, Id = "Black Flash" });
            Curses.Add(new CurseEntry { Name = "Mass/Punch", Icon = Mod.pp, Id = "Mass/Punch" });
        }

        private void CreateUI()
        {
            var canvas = GameObject.Find("Canvas");
            uiObject = CreateUIObj("QuirkMenu_Root", canvas.transform);
            RectTransform rt = uiObject.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(1000, 800);

            GameObject bgObj = CreateUIObj("Background", uiObject.transform);
            var bgImage = bgObj.AddComponent<Image>();
            bgImage.sprite = Mod.Background;
            bgImage.type = Image.Type.Simple;

            RectTransform bgrt = bgObj.GetComponent<RectTransform>();
            bgrt.anchorMin = Vector2.zero;
            bgrt.anchorMax = Vector2.one;
            bgrt.offsetMin = bgrt.offsetMax = Vector2.zero;

            var title = CreateTxt(uiObject.transform, 45, FontStyles.Bold);
            title.text = "CURSE SELECTION SYSTEM";
            RectTransform trt = title.rectTransform;
            trt.anchorMin = new Vector2(0, 1); trt.anchorMax = new Vector2(1, 1);
            trt.pivot = new Vector2(0.5f, 1);
            trt.anchoredPosition = new Vector2(0, -20);
            trt.sizeDelta = new Vector2(0, 70);

            GameObject close = CreateUIObj("Close", uiObject.transform);
            RectTransform cr = close.GetComponent<RectTransform>();
            cr.anchorMin = cr.anchorMax = new Vector2(1, 1);
            cr.pivot = new Vector2(1, 1);
            cr.sizeDelta = new Vector2(60, 60);
            cr.anchoredPosition = new Vector2(-10, -10);
            close.AddComponent<Image>().sprite = Mod.Exit;
            close.AddComponent<Button>().onClick.AddListener(() => Destroy(uiObject));

            GameObject scrollFrame = CreateUIObj("ScrollFrame", uiObject.transform);
            RectTransform sfr = scrollFrame.GetComponent<RectTransform>();
            sfr.anchorMin = new Vector2(0.05f, 0.18f);
            sfr.anchorMax = new Vector2(0.95f, 0.85f);
            sfr.offsetMin = sfr.offsetMax = Vector2.zero;

            GameObject viewport = CreateUIObj("Viewport", scrollFrame.transform);
            viewport.AddComponent<RectMask2D>();
            RectTransform vpr = viewport.GetComponent<RectTransform>();
            vpr.anchorMin = Vector2.zero; vpr.anchorMax = Vector2.one; vpr.offsetMin = vpr.offsetMax = Vector2.zero;

            GameObject content = CreateUIObj("Content", viewport.transform);
            iconContainer = content.transform;
            RectTransform ctr = content.GetComponent<RectTransform>();
            ctr.anchorMin = new Vector2(0, 1); ctr.anchorMax = new Vector2(1, 1);
            ctr.pivot = new Vector2(0.5f, 1);
            ctr.offsetMin = ctr.offsetMax = Vector2.zero;

            GridLayoutGroup glg = content.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(200, 200);
            glg.spacing = new Vector2(25, 60);
            glg.constraintCount = 4;
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.padding = new RectOffset(20, 20, 20, 20);
            glg.childAlignment = TextAnchor.UpperCenter;

            content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scrollFrame.AddComponent<ScrollRect>();
            sr.content = ctr; sr.viewport = vpr; sr.horizontal = false;
            sr.scrollSensitivity = 50f;

            FillGrid();
        }

        private void FillGrid()
        {
            foreach (var q in Curses)
            {
                GameObject item = CreateUIObj(q.Id, iconContainer);
                item.AddComponent<Image>().color = new Color(1, 1, 1, 0.01f);

                GameObject ico = CreateUIObj("Icon", item.transform);
                var img = ico.AddComponent<Image>();
                img.sprite = q.Icon;
                img.preserveAspect = true;
                RectTransform irt = ico.GetComponent<RectTransform>();
                irt.anchorMin = Vector2.zero;
                irt.anchorMax = Vector2.one;
                irt.offsetMin = irt.offsetMax = Vector2.zero;

                var label = CreateTxt(item.transform, 18, FontStyles.Normal);
                label.text = q.Name;
                RectTransform lrt = label.rectTransform;
                lrt.anchorMin = new Vector2(0, 0);
                lrt.anchorMax = new Vector2(1, 0.25f);
                lrt.offsetMin = new Vector2(5, 5);
                lrt.offsetMax = new Vector2(-5, 0);

                label.raycastTarget = false;

                item.AddComponent<Button>().onClick.AddListener(() => StartPointer(q.Id));
            }
        }

        private void StartPointer(string id)
        {
            GameObject ptr = new GameObject("CursePointerLogic");
            var logic = ptr.AddComponent<CursePointer>();
            logic.CurseId = id;
            Destroy(uiObject);
        }

        private void CreateBottomBtn(string text, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)
        {
            GameObject btn = CreateUIObj("BottomBtn", uiObject.transform);

            var img = btn.AddComponent<Image>();
            img.sprite = Mod.Button;
            img.type = Image.Type.Simple;

            btn.AddComponent<Button>().onClick.AddListener(action);

            RectTransform rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            var t = CreateTxt(btn.transform, 24, FontStyles.Bold);
            t.text = text;
            t.rectTransform.anchorMin = Vector2.zero;
            t.rectTransform.anchorMax = Vector2.one;
            t.color = Color.white;
        }

        private GameObject CreateUIObj(string name, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<CanvasRenderer>();
            go.AddComponent<RectTransform>();
            return go;
        }

        private TextMeshProUGUI CreateTxt(Transform p, float size, FontStyles style = FontStyles.Normal)
        {
            GameObject go = CreateUIObj("Txt", p);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.fontSize = size; t.fontStyle = style; t.color = Color.white;
            t.alignment = TextAlignmentOptions.Center;
            t.raycastTarget = false;
            return t;
        }
    }

    public class CursedSystemGiver : MonoBehaviour
    {
        void Start()
        {
            PersonBehaviour person = GetComponentInParent<PersonBehaviour>();

            if (person != null)
            {
                #region powers
                var menu = person.gameObject.GetOrAddComponent<AbilityLimbMenu>();
                var CEsys = person.Limbs[0].gameObject.GetOrAddComponent<CursedEnergySystem>();
                CEsys.initalmage = 500f;
                CEsys.mageplus = 10f;

                var PowerScaler = person.gameObject.GetOrAddComponent<PowerScalerByCurse>();
                PowerScaler.MaxLevel = 1f;
                menu.AddAbilityToLimb(2, "Power Scaler", Mod.cs, PowerScaler, true, false);

                BarragePower barrage = person.Limbs[1].gameObject.AddComponent<BarragePower>();
                barrage.Force = 1f;
                PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
                punch.maxDamage = 10f;
                #endregion

                Utils.OpenTextInputDialog<PhysicalBehaviour>(
                    CEsys.initalmage.ToString() ?? "1",
                    person.Limbs[0].GetComponent<PhysicalBehaviour>(),
                    (_, input) =>
                    {
                        if (float.TryParse(input, out float value))
                        {
                            value = Mathf.Clamp(value, 1f, 999999999999999999f);
                            CEsys.initalmage = value;
                            ModAPI.Notify($"Max Energy set to: {value}");

                            Utils.OpenTextInputDialog<PhysicalBehaviour>(
                                CEsys.mageplus.ToString() ?? "1",
                                person.Limbs[0].GetComponent<PhysicalBehaviour>(),
                                (_2, input2) =>
                                {
                                    if (float.TryParse(input2, out float value2))
                                    {
                                        value2 = Mathf.Clamp(value2, 1f, 999999999999999999f);
                                        CEsys.mageplus = value2;
                                        ModAPI.Notify($"Recover Energy set to: {value2}");

                                        Utils.OpenTextInputDialog<PhysicalBehaviour>(
                                            PowerScaler.MaxLevel.ToString() ?? "1",
                                            person.Limbs[0].GetComponent<PhysicalBehaviour>(),
                                            (_3, input3) =>
                                            {
                                                if (float.TryParse(input3, out float value3))
                                                {
                                                    value3 = Mathf.Clamp(value3, 1f, 999999999999999999f);
                                                    PowerScaler.MaxLevel = value3;
                                                    ModAPI.Notify($"Power Scaler set to: {value3}");

                                                    Utils.OpenTextInputDialog<PhysicalBehaviour>(
                                                        punch.maxDamage.ToString() ?? "1",
                                                        person.Limbs[0].GetComponent<PhysicalBehaviour>(),
                                                        (_4, input4) =>
                                                        {
                                                            if (float.TryParse(input4, out float value4))
                                                            {
                                                                value4 = Mathf.Clamp(value4, 1f, 999999999999999999f);
                                                                punch.maxDamage = value4;
                                                                barrage.Force = value4 / 10;
                                                                ModAPI.Notify($"Max Damage set to: {value4}");
                                                            }
                                                        },
                                                        "Set Max Damage", "Max Damage"
                                                    );
                                                }
                                            },
                                            "Set Power Scaler", "Power Scaler"
                                        );
                                    }
                                },
                                "Set Recover Energy", "Recover Energy"
                            );
                        }
                    },
                    "Set Max Energy", "Max Energy"
                );

                Destroy(this);
            }
        }
    }

    public class PunchPowerGiver : MonoBehaviour
    {
        void Start()
        {
            PersonBehaviour person = GetComponentInParent<PersonBehaviour>();

            if (person != null)
            {
                #region powers
                var menu = person.gameObject.GetOrAddComponent<AbilityLimbMenu>();

                BarragePower barrage = person.Limbs[1].gameObject.GetOrAddComponent<BarragePower>();
                barrage.Force = 1f;
                PowerfulHandSmashCont punch = person.gameObject.GetOrAddComponent<PowerfulHandSmashCont>();
                punch.maxDamage = 10f;
                #endregion

                Utils.OpenTextInputDialog<PhysicalBehaviour>(
                    "1",
                    person.Limbs[0].GetComponent<PhysicalBehaviour>(),
                    (_, input) =>
                    {
                        if (float.TryParse(input, out float value))
                        {
                            value = Mathf.Clamp(value, 1f, 999999999999999999f);
                            MUtil.MUtil.SetMass(person, value);
                            ModAPI.Notify($"Mass set to: {value}");

                            Utils.OpenTextInputDialog<PhysicalBehaviour>(
                                punch.maxDamage.ToString() ?? "1",
                                person.Limbs[0].GetComponent<PhysicalBehaviour>(),
                                (_2, input2) =>
                                {
                                    if (float.TryParse(input2, out float value2))
                                    {
                                        value2 = Mathf.Clamp(value2, 1f, 999999999999999999f);
                                        punch.maxDamage = value2;
                                        barrage.Force = value2 / 10;
                                        ModAPI.Notify($"Max Damage set to: {value2}");
                                    }
                                },
                                "Set Max Damage", "Max Damage"
                            );
                        }
                    },
                    "Set Mass", "Mass"
                );

                Destroy(this);
            }
        }
    }

    public class BlackFlashGiver : MonoBehaviour
    {
        void Start()
        {
            PersonBehaviour person = GetComponentInParent<PersonBehaviour>();

            if (person != null)
            {
                #region powers
                var menu = person.gameObject.GetComponent<AbilityLimbMenu>();
                var CEsys = person.Limbs[0].gameObject.GetComponent<CursedEnergySystem>();
                if (CEsys == null)
                {
                    ModAPI.Notify("Need Curse System first!");
                    Destroy(this);
                    return;
                }

                var BlackFlash13 = person.Limbs[13].gameObject.AddComponent<BlackFlash>();
                var BlackFlash11 = person.Limbs[11].gameObject.AddComponent<BlackFlash>();
                menu.AddAbilityToLimb(11, "Black Flash", Mod.bf, BlackFlash11, false, false);
                menu.AddAbilityToLimb(13, "Black Flash", Mod.bf, BlackFlash13, false, false);
                #endregion

                Destroy(this);
            }
        }
    }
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

    public class SimpleDomain : AbilityBase
    {
        private GameObject Simple = Mod.SimpleDomain;
        private GameObject effect;
        private Coroutine activeDomainCoroutine;

        void Update()
        {
            if (!Can) return;

            bool isSelected = SelectionController.Main != null &&
                              SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>());

            if (isSelected && InputSystem.Down("actmagma") && activeDomainCoroutine == null)
            {
                activeDomainCoroutine = StartCoroutine(ActivateDomain());
            }

            if (effect != null)
            {
                effect.transform.position = new Vector3(gameObject.transform.position.x, 0, 0);
            }
        }

        IEnumerator ActivateDomain()
        {
            var limb = GetComponent<LimbBehaviour>();
            if (limb == null || limb.Person == null)
            {
                activeDomainCoroutine = null;
                yield break;
            }

            var person = limb.Person;

            effect = Instantiate(Simple, person.transform.position, Quaternion.identity);
            ParticleSystem ps = effect.GetComponent<ParticleSystem>();
            ParticleSystemRenderer psr = effect.GetComponent<ParticleSystemRenderer>();

            SkinMaterialHandler skinHandler = gameObject.GetComponent<SkinMaterialHandler>();
            if (skinHandler != null && skinHandler.renderer != null)
            {
                psr.sortingOrder = skinHandler.renderer.sortingOrder + 10;
                psr.sortingLayerName = skinHandler.renderer.sortingLayerName;
            }

            foreach (var childPsr in effect.GetComponentsInChildren<ParticleSystemRenderer>())
            {
                childPsr.sortingOrder = psr.sortingOrder;
                childPsr.sortingLayerName = psr.sortingLayerName;
                childPsr.transform.localRotation = Quaternion.identity;
                childPsr.transform.localPosition = Vector3.zero;
            }

            Transform explosionEffect = psr.transform.Find("ex");
            if (explosionEffect != null)
            {
                explosionEffect.GetComponent<ParticleSystem>().playOnAwake = false;
            }

            var subEmitters = ps.subEmitters;

            while (subEmitters.subEmittersCount > 0)
            {
                subEmitters.RemoveSubEmitter(0);
            }

            if (explosionEffect != null)
            {
                subEmitters.AddSubEmitter(
                    explosionEffect.GetComponent<ParticleSystem>(),
                    ParticleSystemSubEmitterType.Collision,
                    ParticleSystemSubEmitterProperties.InheritColor | ParticleSystemSubEmitterProperties.InheritSize
                );

                Transform smokeEffect = explosionEffect.Find("Smoke (1)");
                if (smokeEffect != null)
                {
                    subEmitters.AddSubEmitter(
                        smokeEffect.GetComponent<ParticleSystem>(),
                        ParticleSystemSubEmitterType.Collision,
                        ParticleSystemSubEmitterProperties.InheritSize
                    );
                }

                Transform sparksEffect = explosionEffect.Find("Sparks");
                if (sparksEffect != null)
                {
                    subEmitters.AddSubEmitter(
                        sparksEffect.GetComponent<ParticleSystem>(),
                        ParticleSystemSubEmitterType.Collision,
                        ParticleSystemSubEmitterProperties.InheritSize
                    );
                }

                Transform glowEffect = explosionEffect.Find("Glow");
                if (glowEffect != null)
                {
                    subEmitters.AddSubEmitter(
                        glowEffect.GetComponent<ParticleSystem>(),
                        ParticleSystemSubEmitterType.Collision,
                        ParticleSystemSubEmitterProperties.InheritColor | ParticleSystemSubEmitterProperties.InheritSize
                    );
                }
            }

            ps.Play();

            PoseManager.CreateAndSetPose(true, 2f, 1f, 10f, person,
                -35.4701f,
                49.0901f,
                0,
                -95.8196f,
                -42.8192f,
                -100.2232f,
                49.0901f,
                -95.8196f,
                -54.1635f,
                100.0615f,
                -59.1608f,
                -12.55f,
                110.5299f,
                -34.9476f);

            yield return new WaitForSeconds(5f);

            if (person != null)
            {
                person.OverridePoseIndex = -1;
            }

            if (effect != null)
            {
                Destroy(effect);
                effect = null;
            }

            activeDomainCoroutine = null;
        }

        void OnDestroy()
        {
            if (activeDomainCoroutine != null)
            {
                StopCoroutine(activeDomainCoroutine);
                activeDomainCoroutine = null;
            }

            if (effect != null)
            {
                Destroy(effect);
                effect = null;
            }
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
        public Color AuraColor = new Color(0f, 0.5f, 1f, 0.8f);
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

        private GameObject effectInstance;

        void Start()
        {
            person = gameObject.GetComponentInParent<PersonBehaviour>();
            damageController = person.gameObject.GetOrAddComponent<DamageController>();
            Level = MaxLevel;

            curse = person.Limbs[0].GetComponent<CursedEnergySystem>();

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
                    })
                );

                pb.ContextMenuOptions.Buttons.Add(CreateChangeAuraColorButton(pb));
            }
        }

        private ContextMenuButton CreateChangeAuraColorButton(PhysicalBehaviour pb)
        {
            return new ContextMenuButton(
                "ChangeAuraColor",
                "Change Aura Color",
                "Change the aura's color.",
                () =>
                {
                    OpenColourInputDialog(
                        this.AuraColor,
                        "Aura color",
                        "Set aura color",
                        pb,
                        (PhysicalBehaviour _, Color selectedColor) =>
                        {
                            Color.RGBToHSV(selectedColor, out float h, out float s, out float v);
                            selectedColor = Color.HSVToRGB(h, s, Mathf.Max(0.01f, v));
                            selectedColor.a = 0.8f;
                            SetAuraColor(selectedColor);
                        });
                }
            );
        }

        public static void OpenColourInputDialog<T>(
            Color initialValue,
            string title,
            string description,
            T instance,
            Action<T, Color> setValueFunction)
        {
            ColorpickerDialogBehaviour dialog = ColorpickerDialogBehaviour.Instance;

            dialog.Title.text = title;
            dialog.Description.text = description;
            dialog.Open(initialValue);

            dialog.OnApply.RemoveAllListeners();
            dialog.OnCancel.RemoveAllListeners();

            dialog.OnApply.AddListener(color =>
            {
                setValueFunction(instance, color);
            });
        }

        void SetAuraColor(Color color)
        {
            AuraColor = color;
            UpdateEffectColor();
        }

        void UpdateEffectColor()
        {
            if (effectInstance == null) return;

            var renderers = effectInstance.GetComponentsInChildren<SpriteRenderer>();

            foreach (var r in renderers)
            {
                r.color = AuraColor;
            }
        }

        public override void OnCanChanged(bool value)
        {
            active = value;

            if (active)
            {
                ApplyPowerLevel();
            }
            else
            {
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
                cursedEnergySystem = person.Limbs[0].GetComponent<CursedEnergySystem>();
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
            if (person == null || cursedEnergySystem == null) return;

            float totalCost = 0f;

            foreach (var limb in person.Limbs)
            {
                if (limb == null) continue;

                if (limb.Health < limb.InitialHealth)
                {
                    float healAmount = limb.InitialHealth * healPercentPerSecond * Time.fixedDeltaTime;
                    totalCost += healAmount * healthRegenCostPerSecond;
                }
            }

            if (totalCost <= 0f) return;

            float availableEnergy = cursedEnergySystem.mage;

            if (availableEnergy <= 0f)
                return;

            float energyFactor = Mathf.Clamp01(availableEnergy / totalCost);

            float energyToConsume = totalCost * energyFactor;

            cursedEnergySystem.minus(energyToConsume);

            person.Consciousness = Mathf.Lerp(person.Consciousness, 100f, energyFactor);
            person.PainLevel *= (1f - energyFactor);
            person.AdrenalineLevel = Mathf.Lerp(person.AdrenalineLevel, 100f, energyFactor);
            person.Braindead = false;
            person.BrainDamaged = false;
            person.BrainDamagedTime = 0f;
            person.Heartbeat = Mathf.Lerp(person.Heartbeat, 120f, energyFactor);
            person.OxygenLevel = Mathf.Lerp(person.OxygenLevel, 1f, energyFactor);

            foreach (var limb in person.Limbs)
            {
                if (limb == null) continue;

                float healAmount = limb.InitialHealth * healPercentPerSecond * Time.fixedDeltaTime;
                healAmount *= energyFactor;

                limb.Health = Mathf.Min(limb.Health + healAmount, limb.InitialHealth);

                limb.Numbness *= (1f - energyFactor);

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

                if (healBones && energyFactor > 0.5f)
                    limb.HealBone();

                if (healBurns)
                {
                    limb.PhysicalBehaviour.BurnProgress -=
                        Time.fixedDeltaTime * regenerationProgress * energyFactor;
                }

                if (healAcid)
                {
                    limb.SkinMaterialHandler.AcidProgress -=
                        Time.fixedDeltaTime * (regenerationProgress / 2f) * energyFactor;
                }

                if (healRot)
                {
                    limb.SkinMaterialHandler.RottenProgress -=
                        Time.fixedDeltaTime * (regenerationProgress / 2f) * energyFactor;
                }

                if (healSkinDamage)
                {
                    float factor = Mathf.Pow(regenerationSkin, Time.fixedDeltaTime * energyFactor);

                    for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                    {
                        limb.SkinMaterialHandler.damagePoints[i].z *= factor;
                    }
                }

                limb.SkinMaterialHandler.Sync();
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
                if (NeedsRegen(limb) && SnapOf(limb) != null)
                    damaged.Add(limb);
            }
            if (damaged.Count == 0) return;

            float totalCost = CalculateTotalCost(damaged);
            if (!CanAffordRegeneration(totalCost))
            {
                if (debugMode) Debug.Log($"[RCT] Недостаточно проклятой энергии для регенерации {damaged.Count} конечностей. Требуется: {totalCost:F0}, доступно: {(cursedEnergySystem != null ? cursedEnergySystem.mage : 0):F0}");
                return;
            }

            foreach (var l in damaged) locked.Add(l);
            foreach (var l in damaged)
                if (showPlaceholders) SpawnPlaceholder(l);

            if (!processingQueue)
                StartCoroutine(ProcessBatch(damaged));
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

        private bool NeedsRegen(LimbBehaviour limb)
        {
            if (limb == null) return false;

            if (limb.PhysicalBehaviour != null && limb.PhysicalBehaviour.isDisintegrated) return true;
            if (limb.IsDismembered) return true;
            if (limb.NodeBehaviour.IsRoot) return false;

            if (limb.Joint == null || limb.Joint.connectedBody == null)
            {
                LimbSnapshot snap = SnapOf(limb);
                if (snap != null && snap.hasJoint)
                    return true;
            }

            return false;
        }

        private void SpawnPlaceholder(LimbBehaviour limb)
        {
            try
            {
                if (placeholders.ContainsKey(limb)) return;
                LimbSnapshot snap = SnapOf(limb);
                if (snap == null || !snap.hasJoint) return;
                LimbBehaviour connBody = LimbByPath(snap.jointConnectedBodyPath);
                if (connBody == null) return;

                GameObject ph = new GameObject($"placeholder_{limb.name}");
                ph.transform.SetParent(connBody.transform);
                ph.transform.position = connBody.transform.TransformPoint(snap.jointConnectedAnchor);
                ph.transform.rotation = connBody.transform.rotation;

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

            var l0 = person.Limbs.Length > 0 ? person.Limbs[0] : null;
            var l1 = person.Limbs.Length > 1 ? person.Limbs[1] : null;
            var l2 = person.Limbs.Length > 2 ? person.Limbs[2] : null;

            if (l1 != null && inBatch.Contains(l1)) Visit(l1);
            if (l2 != null && inBatch.Contains(l2)) Visit(l2);
            if (l0 != null && inBatch.Contains(l0)) Visit(l0);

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
                RemovePlaceholder(limb);

                float limbCost = CalculateLimbCost(limb);

                if (!ConsumeEnergy(limbCost))
                {
                    if (debugMode) Debug.Log($"[RCT] Недостаточно энергии для регенерации {limb.name}. Требуется: {limbCost:F0}. Пропускаем.");
                    locked.Remove(limb);
                    continue;
                }

                totalEnergySpent += limbCost;

                LimbSnapshot snap = SnapOf(limb);
                if (snap != null) snap.RefreshVisuals(limb);

                LimbBehaviour parent = ResolveParent(limb, snap);
                if (parent != null && NeedsRegen(parent) && !locked.Contains(parent))
                {
                    float parentCost = CalculateLimbCost(parent);

                    if (!ConsumeEnergy(parentCost))
                    {
                        if (debugMode) Debug.Log($"[RCT] Недостаточно энергии для регенерации родителя {parent.name}. Требуется: {parentCost:F0}. Пропускаем оба.");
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
                foreach (LimbBehaviour limb in person.Limbs)
                {
                    if (limb == null) continue;

                    limb.Health = limb.InitialHealth;
                    limb.Numbness = 0f;
                    limb.Broken = false;
                    limb.HealBone();

                    limb.CirculationBehaviour.HealBleeding();
                    limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                    limb.CirculationBehaviour.BloodFlow = 1f;

                    limb.IsOnFloor = false;

                    try
                    {
                        limb.CirculationBehaviour.AddLiquid(
                            limb.GetOriginalBloodType(),
                            Mathf.Max(0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType())));
                    }
                    catch { }

                    limb.BruiseCount = 0;
                    limb.CirculationBehaviour.GunshotWoundCount = 0;
                    limb.CirculationBehaviour.StabWoundCount = 0;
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

            float totalCost = CalculateTotalCost(toRegen);
            if (!CanAffordRegeneration(totalCost))
            {
                if (debugMode) Debug.Log($"[RCT] Недостаточно энергии для каскадной регенерации {toRegen.Count} конечностей. Требуется: {totalCost:F0}");
                yield break;
            }

            if (debugMode) Debug.Log($"[RCT] Каскад: {toRegen.Count} дочерних конечностей.");

            foreach (var l in toRegen) locked.Add(l);
            foreach (var l in toRegen)
                if (showPlaceholders) SpawnPlaceholder(l);

            StartCoroutine(ProcessBatch(toRegen));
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
            RestoreJoint(limb, snap);

            try { NoChildCollide(person.gameObject); } catch { }
            try { if (limb.TryGetComponent(out GoreStringBehaviour g)) g.DestroyJoint(); } catch { }
            try { if (limb.TryGetComponent(out GripBehaviour g)) g.DropObject(); } catch { }

            ModAPI.CreateParticleEffect("BloodExplosion", limb.transform.position);

            if (debugMode) Debug.Log($"[RCT] ✓ {limb.name}");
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
                rb.bodyType = RigidbodyType2D.Dynamic;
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

            limb.IsOnFloor = false;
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
                if (cl == null || NeedsRegen(cl)) continue;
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
                if (nb == null || NeedsRegen(nb)) continue;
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
            if (snap == null || snap.isRoot || !snap.hasJoint) return null;

            LimbBehaviour direct = LimbByPath(snap.jointConnectedBodyPath);
            if (direct != null && direct.gameObject.activeSelf && !NeedsRegen(direct))
                return direct;

            return FindNearestLiveAncestor(snap.jointConnectedBodyPath);
        }

        private void RestoreJoint(LimbBehaviour limb, LimbSnapshot snap)
        {
            if (snap.isRoot || !snap.hasJoint) return;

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

            float totalCost = CalculateTotalCost(damaged);
            if (!CanAffordRegeneration(totalCost))
            {
                if (debugMode) Debug.Log($"[RCT] Недостаточно энергии для полной регенерации. Требуется: {totalCost:F0}");
                return;
            }

            foreach (var l in damaged)
            {
                locked.Add(l);
                if (showPlaceholders) SpawnPlaceholder(l);
            }
            StartCoroutine(ProcessBatch(damaged));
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

        private TextMeshPro text;
        private GameObject textObject;
        private GameObject fillBarContainer;
        private GameObject fillBar;
        private Transform head;
        private PersonBehaviour person;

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
            yield return new WaitForSeconds(0.1f);

            InitializeTextDisplay();
            InitializeFillBar();
        }

        private void InitializeTextDisplay()
        {
            if (person?.Limbs == null || person.Limbs.Length == 0 || person.Limbs[0] == null)
            {
                Debug.LogWarning("[CursedEnergy] Limbs not ready for text display");
                return;
            }

            textObject = new GameObject("CE_TextDisplay");
            textObject.transform.SetParent(person.Limbs[0].transform);
            textObject.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            textObject.transform.localRotation = Quaternion.identity;

            if (transform.root.transform.localScale.x < 0)
            {
                textObject.transform.localScale = new Vector3(-0.1f, 0.1f, 0.1f);
            }
            else
            {
                textObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            }

            text = textObject.AddComponent<TextMeshPro>();
            text.text = $"CE: {(int)mage}/{(int)initalmage}";
            text.alignment = TextAlignmentOptions.Center;
            text.color = color;
            text.fontSize = 5;

            textObject.AddComponent<ExistInDetailView>();

            Debug.Log("[CursedEnergy] Text display created successfully");
        }

        private void InitializeFillBar()
        {
            fillBarContainer = new GameObject("CE_FillBarContainer");
            fillBarContainer.transform.SetParent(transform);
            fillBarContainer.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            fillBarContainer.transform.localScale = new Vector3(0.03f, 0.02f, 0.02f);
            fillBarContainer.transform.localRotation = Quaternion.identity;
            fillBarContainer.AddComponent<ExistInDetailView>();

            GameObject barBackground = CreateBarSegment("BarBackground", new Vector3(30f, 3f, 0.1f), new Color(0.2f, 0.2f, 0.2f, 0.8f));
            fillBar = CreateBarSegment("FillBar", new Vector3(30f, 3f, 0.2f), color);

            fillBar.GetComponent<MeshRenderer>().sortingOrder += 1;

            Debug.Log("[CursedEnergy] Fill bar created successfully");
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

            UpdateFillBar();
        }

        private bool IsAlive()
        {
            if (person == null || person.Limbs == null || person.Limbs.Length < 3)
                return false;

            return person.Limbs[0] != null && !person.Limbs[0].IsDismembered &&
                   person.Limbs[1] != null && !person.Limbs[1].IsDismembered &&
                   person.Limbs[2] != null && !person.Limbs[2].IsDismembered;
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

    public class Cape : MonoBehaviour
    {
        public int numberOfPoints = 10;
        public float pointSpacing = 0.042f;
        public Vector3 offset = new Vector3(-0.16f, 0.12f, 0);
        public float sizeMultiplier = 4.5f;
        public LineRenderer lineRenderer;
        public GameObject[] capePoints;
        public Color capeColor = Color.white;
        private Vector3[] positions;
        public Texture2D capeTexture;
        private bool capeEnabled = true;
        private ContextMenuButton toggleCapeButton;
        private ContextMenuButton fadeToBlackButton;
        public GameObject capeholder;
        public int layer = 1;
        public string layer2;
        public bool collided = true;

        private bool isTransitioning = false;
        private float transitionDuration = 1.0f;
        private float transitionTimer = 0f;
        public Color startColor;
        private Color originalColor;
        private Color targetColor = Color.black;
        private Vector3[] savedPositions;
        private Vector2[] savedVelocities;

        private Vector3[] fixedPointsLocalPositions;

        void Start()
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
            lineRenderer.positionCount = numberOfPoints;
            lineRenderer.startWidth = 0.1f * sizeMultiplier;
            lineRenderer.endWidth = 0.1f * sizeMultiplier;

            var spriteRenderer = gameObject.GetComponent<SpriteRenderer>();

            if (capeTexture != null)
            {
                Material material = new Material(Shader.Find("Sprites/Default"));
                material.mainTexture = capeTexture;
                lineRenderer.material = material;
                lineRenderer.startColor = capeColor;
                lineRenderer.endColor = capeColor;

                if (spriteRenderer != null)
                {
                    if (layer2 == null)
                    {
                        lineRenderer.sortingLayerName = spriteRenderer.sortingLayerName;
                    }
                    else
                    {
                        lineRenderer.sortingLayerName = layer2;
                    }

                    lineRenderer.sortingOrder = spriteRenderer.sortingOrder + layer;
                }
            }
            else
            {
                lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
                lineRenderer.startColor = Color.red;
                lineRenderer.endColor = Color.red;
            }

            startColor = lineRenderer.startColor;
            originalColor = lineRenderer.startColor;

            lineRenderer.useWorldSpace = false;
            lineRenderer.alignment = LineAlignment.View;

            capePoints = new GameObject[numberOfPoints];
            positions = new Vector3[numberOfPoints];
            fixedPointsLocalPositions = new Vector3[2];

            for (int i = 0; i < numberOfPoints; i++)
            {
                GameObject point = new GameObject("CapePoint" + i);
                point.transform.parent = transform;

                Vector3 localPos;
                if (i == 0)
                {
                    localPos = offset;
                }
                else
                {
                    localPos = offset + new Vector3(0, -i * pointSpacing * sizeMultiplier, 0);
                }

                point.transform.localPosition = localPos;

                if (i < 2)
                {
                    fixedPointsLocalPositions[i] = localPos;
                }

                Rigidbody2D rb = point.AddComponent<Rigidbody2D>();

                if (i < 2)
                {
                    rb.bodyType = RigidbodyType2D.Kinematic;
                    rb.gravityScale = 0f;
                }
                else
                {
                    rb.bodyType = RigidbodyType2D.Dynamic;
                    rb.gravityScale = 1f;
                    rb.mass = 0.01f;
                    rb.drag = 1.2f;
                }

                CircleCollider2D collider = point.AddComponent<CircleCollider2D>();
                collider.radius = 0.02f * sizeMultiplier;

                point.gameObject.AddComponent<SpriteRenderer>();
                point.gameObject.layer = collided ? 9 : 10;
                var pointPhys = point.gameObject.GetOrAddComponent<PhysicalBehaviour>();
                if (pointPhys != null)
                {
                    var softProperties = ModAPI.FindPhysicalProperties("Soft");
                    if (softProperties != null)
                    {
                        pointPhys.Properties = softProperties;
                    }
                    pointPhys.HasOutline = false;
                    pointPhys.ShowOutline = false;
                    pointPhys.SpawnSpawnParticles = false;
                    pointPhys.DisplayBloodDecals = false;

                    pointPhys.TrueInitialMass = 0.01f;
                }

                foreach (var col in transform.root.GetComponentsInChildren<Collider2D>())
                {
                    Physics2D.IgnoreCollision(collider, col);
                }

                capePoints[i] = point;
                positions[i] = point.transform.localPosition;
            }


            for (int i = 0; i < numberOfPoints - 1; i++)
            {
                DistanceJoint2D joint = capePoints[i].AddComponent<DistanceJoint2D>();
                joint.connectedBody = capePoints[i + 1].GetComponent<Rigidbody2D>();
                joint.autoConfigureDistance = false;
                joint.distance = pointSpacing * sizeMultiplier;

                HingeJoint2D hinge = capePoints[i].AddComponent<HingeJoint2D>();
                hinge.connectedBody = capePoints[i + 1].GetComponent<Rigidbody2D>();
                hinge.autoConfigureConnectedAnchor = true;
                hinge.useLimits = true;

                JointAngleLimits2D limits = new JointAngleLimits2D();
                limits.min = -60f;
                limits.max = 60f;
                hinge.limits = limits;
            }

            savedPositions = new Vector3[numberOfPoints];
            savedVelocities = new Vector2[numberOfPoints];

            toggleCapeButton = new ContextMenuButton("toggleCape", "Toggle Cape", "Toggle Cape", ToggleCape);
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(toggleCapeButton);
        }

        public void NewCape(Texture2D tex)
        {
            var spriteRenderer = gameObject.GetComponent<SpriteRenderer>();

            if (tex != null)
            {
                Material material = new Material(Shader.Find("Sprites/Default"));
                material.mainTexture = tex;
                lineRenderer.material = material;
                lineRenderer.startColor = Color.white;
                lineRenderer.endColor = Color.white;

                if (spriteRenderer != null)
                {
                    if (layer2 == null)
                    {
                        lineRenderer.sortingLayerName = spriteRenderer.sortingLayerName;
                    }
                    else
                    {
                        lineRenderer.sortingLayerName = layer2;
                    }

                    lineRenderer.sortingOrder = spriteRenderer.sortingOrder + layer;
                }
            }
            else
            {
                lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
                lineRenderer.startColor = Color.red;
                lineRenderer.endColor = Color.red;
            }
        }

        void Update()
        {
            if (!capeEnabled) return;

            for (int i = 0; i < 2; i++)
            {
                if (capePoints[i] != null)
                {
                    capePoints[i].transform.localPosition = fixedPointsLocalPositions[i];

                    Rigidbody2D rb = capePoints[i].GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        rb.velocity = Vector2.zero;
                        rb.angularVelocity = 0f;
                    }
                }
            }

            Vector3[] positions = new Vector3[(numberOfPoints - 1) * 10 + 1];

            for (int i = 0; i < numberOfPoints - 1; i++)
            {
                Vector3 p0 = (i > 0) ? capePoints[i - 1].transform.localPosition : capePoints[i].transform.localPosition;
                Vector3 p1 = capePoints[i].transform.localPosition;
                Vector3 p2 = capePoints[i + 1].transform.localPosition;
                Vector3 p3 = (i < numberOfPoints - 2) ? capePoints[i + 2].transform.localPosition : capePoints[i + 1].transform.localPosition;

                for (int j = 0; j < 10; j++)
                {
                    float t = j / 10f;
                    positions[i * 10 + j] = 0.5f * ((2 * p1) + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (-p0 + 3 * p1 - 3 * p2 + p3) * t * t * t);
                }
            }

            positions[positions.Length - 1] = capePoints[numberOfPoints - 1].transform.localPosition;

            lineRenderer.positionCount = positions.Length;
            lineRenderer.SetPositions(positions);

            if (transform.root.localScale.x < 0)
            {
                lineRenderer.widthMultiplier = -1f;
            }
            else
            {
                lineRenderer.widthMultiplier = 1f;
            }
        }

        public void SetCapeColor(Color color)
        {
            if (lineRenderer != null)
            {
                lineRenderer.startColor = color;
                lineRenderer.endColor = color;
            }
        }

        public void ToggleCape()
        {
            capeEnabled = !capeEnabled;

            if (lineRenderer != null)
            {
                lineRenderer.enabled = capeEnabled;
            }

            if (capeholder != null)
            {
                capeholder.SetActive(capeEnabled);
            }

            if (capePoints != null)
            {
                for (int i = 0; i < capePoints.Length; i++)
                {
                    var point = capePoints[i];
                    if (point == null) continue;

                    var collider = point.GetComponent<Collider2D>();
                    var rb = point.GetComponent<Rigidbody2D>();
                    var spriteRenderer = point.GetComponent<SpriteRenderer>();

                    if (capeEnabled)
                    {
                        if (spriteRenderer != null)
                            spriteRenderer.enabled = true;

                        if (collider != null)
                            collider.enabled = true;

                        if (rb != null)
                        {
                            if (i < 2)
                            {
                                rb.gravityScale = 0f;
                                rb.bodyType = RigidbodyType2D.Kinematic;
                                point.transform.localPosition = fixedPointsLocalPositions[i];
                            }
                            else
                            {
                                rb.gravityScale = 1f;
                                rb.bodyType = RigidbodyType2D.Dynamic;
                            }
                        }
                    }
                    else
                    {
                        if (spriteRenderer != null)
                            spriteRenderer.enabled = false;

                        if (collider != null)
                            collider.enabled = false;

                        if (rb != null)
                        {
                            rb.gravityScale = 0f;
                            rb.velocity = Vector2.zero;
                            rb.angularVelocity = 0f;
                        }
                    }
                }
            }
        }
    }

    public class SkinMenu : MonoBehaviour
    {
        public static Sprite Background = Mod.Background;
        public static Sprite Exit = Mod.Exit;
        public static Sprite buttonSprite = Mod.Button;

        public GameObject ui;
        public TMPro.TextMeshProUGUI Selnametext;

        public string SelectedSkinPath;
        public UnityEvent SelectedEvent;
        public UnityEvent DeselectedEvent;

        public Transform buttonContainer;
        public List<GameObject> Buttons = new List<GameObject>();

        [Header("Unique Identifier")]
        [Tooltip("Уникальное имя для сохранения дефолтного скина. Если пусто - будет сгенерировано автоматически.")]
        public string uniqueObjectName = "";

        private string DEFAULT_SKIN_PATH_KEY => $"{uniqueObjectName}_DefaultSkinPath";
        private string DEFAULT_SKIN_NAME_KEY => $"{uniqueObjectName}_DefaultSkinName";
        private string DEFAULT_CAPE_COUNT_KEY => $"{uniqueObjectName}_DefaultCapeCount";
        private string DEFAULT_CAPE_PREFIX => $"{uniqueObjectName}_DefaultCape_";

        private List<ButtonData> pendingButtons = new List<ButtonData>();

        private List<Texture2D> selectedCapeTextures = new List<Texture2D>();

        private struct ButtonData
        {
            public string name;
            public Sprite previewSprite;
            public string skinFolderPath;
            public List<Texture2D> capeTextures;
            public UnityEvent OnAddEvent;
            public UnityEvent OnRemoveEvent;
        }

        private void Awake()
        {
            if (string.IsNullOrEmpty(uniqueObjectName))
            {
                uniqueObjectName = GetUniquePath();
                Debug.Log($"[SkinMenu] Generated unique name: {uniqueObjectName}");
            }
        }

        private string GetUniquePath()
        {
            string path = gameObject.name;
            Transform current = transform.parent;

            while (current != null)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }

            return path.Replace(" ", "_").Replace("/", "_");
        }

        private void Start()
        {
            CreateUI();

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                "Change Skin", "Change Skin", "Change Skin", () =>
                {
                    if (ui != null)
                    {
                        ui.SetActive(true);
                    }
                }
            ));

            foreach (var buttonData in pendingButtons)
            {
                AddButtonInternal(
                    buttonData.name,
                    buttonData.previewSprite,
                    buttonData.skinFolderPath,
                    buttonData.capeTextures,
                    buttonData.OnAddEvent,
                    buttonData.OnRemoveEvent
                );
            }
            pendingButtons.Clear();

            ApplyDefaultSkinOnSpawn();
        }

        private void ApplyDefaultSkinOnSpawn()
        {
            if (PlayerPrefs.HasKey(DEFAULT_SKIN_PATH_KEY))
            {
                string defaultPath = PlayerPrefs.GetString(DEFAULT_SKIN_PATH_KEY);
                string defaultName = PlayerPrefs.GetString(DEFAULT_SKIN_NAME_KEY, "");

                Debug.Log($"[SkinMenu] [{uniqueObjectName}] Applying default skin: {defaultPath}");

                List<Texture2D> defaultCapes = LoadSavedCapes();

                ChangeTextureForThisObject(defaultPath, defaultCapes);
            }
            else
            {
                Debug.Log($"[SkinMenu] [{uniqueObjectName}] No default skin found.");
            }
        }

        private List<Texture2D> LoadSavedCapes()
        {
            List<Texture2D> capes = new List<Texture2D>();
            int capeCount = PlayerPrefs.GetInt(DEFAULT_CAPE_COUNT_KEY, 0);

            Debug.Log($"[SkinMenu] [{uniqueObjectName}] Loading {capeCount} saved capes");

            for (int i = 0; i < capeCount; i++)
            {
                string capeKey = DEFAULT_CAPE_PREFIX + i;
                if (PlayerPrefs.HasKey(capeKey))
                {
                    string capePath = PlayerPrefs.GetString(capeKey);
                    Texture2D capeTexture = LoadTextureFromFile(capePath);
                    if (capeTexture != null)
                    {
                        capes.Add(capeTexture);
                        Debug.Log($"[SkinMenu] [{uniqueObjectName}] Loaded cape {i} from: {capePath}");
                    }
                }
            }

            return capes;
        }

        private string SaveTextureToFile(Texture2D texture, string fileName)
        {
            if (texture == null) return "";

            try
            {
                string saveFolder = Path.Combine(Application.persistentDataPath, "SavedCapes", uniqueObjectName);
                if (!Directory.Exists(saveFolder))
                {
                    Directory.CreateDirectory(saveFolder);
                }

                string filePath = Path.Combine(saveFolder, fileName + ".bytes");

                byte[] rawData = texture.GetRawTextureData();
                File.WriteAllBytes(filePath, rawData);

                string infoPath = Path.Combine(saveFolder, fileName + "_info.txt");
                string info = $"{texture.width},{texture.height},{texture.format}";
                File.WriteAllText(infoPath, info);

                Debug.Log($"[SkinMenu] Saved texture to: {filePath} (Size: {texture.width}x{texture.height})");
                return filePath;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SkinMenu] Error saving texture to file: {e.Message}");
                return "";
            }
        }

        public void CreateUI()
        {
            if (ui != null)
                Destroy(ui);

            GameObject canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                Debug.LogError("[SkinMenu] Canvas not found!");
                return;
            }

            ui = new GameObject($"SkinChangeUI_{uniqueObjectName}");
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);

            RectTransform uiTransform = ui.AddComponent<RectTransform>();
            uiTransform.localScale = Vector3.one;
            uiTransform.sizeDelta = new Vector2(900, 870f);
            uiTransform.anchoredPosition = Vector2.zero;

            Image backgroundImage = ui.AddComponent<Image>();
            backgroundImage.sprite = Background ?? null;
            if (backgroundImage.sprite == null)
                backgroundImage.color = new Color(0f, 0f, 0f, 0.75f);

            GameObject gridObj = new GameObject("Grid");
            gridObj.transform.SetParent(ui.transform);
            RectTransform gridTransform = gridObj.AddComponent<RectTransform>();
            gridTransform.anchorMin = new Vector2(0, 0);
            gridTransform.anchorMax = new Vector2(1, 1);
            gridTransform.offsetMin = new Vector2(20, -60);
            gridTransform.offsetMax = new Vector2(-20, -100);
            gridTransform.localScale = Vector3.one;

            GridLayoutGroup grid = gridObj.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(200, 200);
            grid.spacing = new Vector2(15, 15);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 4;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.padding = new RectOffset(10, 10, 10, 10);

            buttonContainer = gridTransform;

            GameObject applyObj = new GameObject("ApplyButton");
            applyObj.transform.SetParent(ui.transform);
            var applyImage = applyObj.AddComponent<Image>();
            applyImage.sprite = buttonSprite;

            Button applyBtn = applyObj.AddComponent<Button>();
            applyBtn.onClick.AddListener(() =>
            {
                if (!string.IsNullOrEmpty(SelectedSkinPath))
                {
                    ChangeTexture(SelectedSkinPath, selectedCapeTextures);
                }
            });

            RectTransform applyRect = applyObj.GetComponent<RectTransform>();
            applyRect.sizeDelta = new Vector2(200, 70);
            applyRect.anchorMin = new Vector2(0.35f, 0);
            applyRect.anchorMax = new Vector2(0.35f, 0);
            applyRect.pivot = new Vector2(0.5f, 0f);
            applyRect.anchoredPosition = new Vector2(0, 15);

            GameObject applyTextObj = new GameObject("ApplyText");
            applyTextObj.transform.SetParent(applyObj.transform);
            var textComponent = applyTextObj.AddComponent<TMPro.TextMeshProUGUI>();
            textComponent.text = "Apply";
            textComponent.fontSize = 40;
            textComponent.color = Color.white;
            textComponent.alignment = TMPro.TextAlignmentOptions.Center;

            RectTransform textRect = applyTextObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            GameObject defaultObj = new GameObject("SetDefaultButton");
            defaultObj.transform.SetParent(ui.transform);
            var defaultImage = defaultObj.AddComponent<Image>();
            defaultImage.sprite = buttonSprite;

            Button defaultBtn = defaultObj.AddComponent<Button>();
            defaultBtn.onClick.AddListener(() => SetAsDefaultSkin());

            RectTransform defaultRect = defaultObj.GetComponent<RectTransform>();
            defaultRect.sizeDelta = new Vector2(200, 70);
            defaultRect.anchorMin = new Vector2(0.65f, 0);
            defaultRect.anchorMax = new Vector2(0.65f, 0);
            defaultRect.pivot = new Vector2(0.5f, 0f);
            defaultRect.anchoredPosition = new Vector2(0, 15);

            GameObject defaultTextObj = new GameObject("DefaultText");
            defaultTextObj.transform.SetParent(defaultObj.transform);
            var defaultTextComponent = defaultTextObj.AddComponent<TMPro.TextMeshProUGUI>();
            defaultTextComponent.text = "Set Default";
            defaultTextComponent.fontSize = 32;
            defaultTextComponent.color = Color.white;
            defaultTextComponent.alignment = TMPro.TextAlignmentOptions.Center;

            RectTransform defaultTextRect = defaultTextObj.GetComponent<RectTransform>();
            defaultTextRect.anchorMin = Vector2.zero;
            defaultTextRect.anchorMax = Vector2.one;
            defaultTextRect.offsetMin = Vector2.zero;
            defaultTextRect.offsetMax = Vector2.zero;

            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(ui.transform);
            var titleText = titleObj.AddComponent<TMPro.TextMeshProUGUI>();
            titleText.text = $"Change Skin - {uniqueObjectName}";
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

            RectTransform closeRect = closeObj.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1, 1);
            closeRect.anchorMax = new Vector2(1, 1);
            closeRect.pivot = new Vector2(1, 1);
            closeRect.anchoredPosition = new Vector2(-5, -5);
            closeRect.sizeDelta = new Vector2(60, 60);
            closeRect.localScale = Vector3.one * 0.7f;

            Button closeBtn = closeObj.AddComponent<Button>();
            closeBtn.onClick.AddListener(() => ui.SetActive(false));

            GameObject selName = new GameObject("SelectedTextureName");
            selName.transform.SetParent(ui.transform);

            Selnametext = selName.AddComponent<TMPro.TextMeshProUGUI>();
            Selnametext.fontSize = 28;
            Selnametext.color = Color.white;
            Selnametext.alignment = TMPro.TextAlignmentOptions.Center;
            Selnametext.text = "";

            RectTransform selNameRect = selName.GetComponent<RectTransform>();
            selNameRect.anchorMin = new Vector2(0, 0);
            selNameRect.anchorMax = new Vector2(1, 0);
            selNameRect.pivot = new Vector2(0.5f, 0f);
            selNameRect.sizeDelta = new Vector2(0, 35);
            selNameRect.anchoredPosition = new Vector2(0, 100);

            ui.SetActive(false);
        }

        private void SetAsDefaultSkin()
        {
            if (string.IsNullOrEmpty(SelectedSkinPath))
            {
                Debug.LogWarning($"[SkinMenu] [{uniqueObjectName}] No skin selected to set as default!");
                return;
            }

            PlayerPrefs.SetString(DEFAULT_SKIN_PATH_KEY, SelectedSkinPath);
            PlayerPrefs.SetString(DEFAULT_SKIN_NAME_KEY, Selnametext.text);

            if (selectedCapeTextures != null && selectedCapeTextures.Count > 0)
            {
                PlayerPrefs.SetInt(DEFAULT_CAPE_COUNT_KEY, selectedCapeTextures.Count);

                for (int i = 0; i < selectedCapeTextures.Count; i++)
                {
                    string filePath = SaveTextureToFile(selectedCapeTextures[i], $"cape_{i}");
                    if (!string.IsNullOrEmpty(filePath))
                    {
                        PlayerPrefs.SetString(DEFAULT_CAPE_PREFIX + i, filePath);
                        Debug.Log($"[SkinMenu] [{uniqueObjectName}] Saved cape {i} to: {filePath}");
                    }
                }
            }
            else
            {
                PlayerPrefs.SetInt(DEFAULT_CAPE_COUNT_KEY, 0);
                Debug.Log($"[SkinMenu] [{uniqueObjectName}] No capes to save");
            }

            PlayerPrefs.Save();

            Debug.Log($"[SkinMenu] [{uniqueObjectName}] Set default skin: {SelectedSkinPath} with {selectedCapeTextures?.Count ?? 0} capes");

            if (Selnametext != null)
            {
                string currentText = Selnametext.text;
                Selnametext.text = "<color=green>✓ Set as Default!</color>";
                StartCoroutine(ResetTextAfterDelay(currentText, 1.5f));
            }
        }

        private IEnumerator ResetTextAfterDelay(string originalText, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (Selnametext != null)
            {
                Selnametext.text = originalText;
            }
        }

        public void AddButton(string name, Sprite previewSprite, string skinFolderPath, Texture2D cape = null, UnityEvent OnAddEvent = null, UnityEvent OnRemoveEvent = null)
        {
            List<Texture2D> capes = new List<Texture2D>();
            if (cape != null)
            {
                capes.Add(cape);
            }
            AddButtonMultipleCapes(name, previewSprite, skinFolderPath, capes, OnAddEvent, OnRemoveEvent);
        }

        public void AddButtonMultipleCapes(string name, Sprite previewSprite, string skinFolderPath, List<Texture2D> capeTextures = null, UnityEvent OnAddEvent = null, UnityEvent OnRemoveEvent = null)
        {
            if (buttonContainer == null)
            {
                pendingButtons.Add(new ButtonData
                {
                    name = name,
                    previewSprite = previewSprite,
                    skinFolderPath = skinFolderPath,
                    capeTextures = capeTextures,
                    OnAddEvent = OnAddEvent,
                    OnRemoveEvent = OnRemoveEvent
                });
                Debug.Log($"[SkinMenu] [{uniqueObjectName}] Button '{name}' added to pending queue.");
                return;
            }

            AddButtonInternal(name, previewSprite, skinFolderPath, capeTextures, OnAddEvent, OnRemoveEvent);
        }

        public void AddButtonMultipleCapes(string name, Sprite previewSprite, string skinFolderPath, Texture2D capeTexture = null, UnityEvent OnAddEvent = null, UnityEvent OnRemoveEvent = null)
        {
            List<Texture2D> capes = new List<Texture2D>();
            if (capeTexture != null)
            {
                capes.Add(capeTexture);
            }
            AddButtonMultipleCapes(name, previewSprite, skinFolderPath, capes, OnAddEvent, OnRemoveEvent);
        }

        private void AddButtonInternal(string name, Sprite previewSprite, string skinFolderPath, List<Texture2D> capeTextures = null, UnityEvent OnAddEvent = null, UnityEvent OnRemoveEvent = null)
        {
            if (previewSprite == null)
            {
                Debug.LogWarning($"[SkinMenu] [{uniqueObjectName}] Preview sprite for button '{name}' is null.");
            }

            Debug.Log($"[SkinMenu] [{uniqueObjectName}] Creating button: {name}, Path: {skinFolderPath}, Capes: {capeTextures?.Count ?? 0}");

            GameObject button = new GameObject(name);
            button.transform.SetParent(buttonContainer, false);

            Image buttonImage = button.AddComponent<Image>();
            buttonImage.sprite = previewSprite;

            RectTransform rect = button.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 200);
            rect.localScale = Vector3.one;

            Button uiButton = button.AddComponent<Button>();
            uiButton.onClick.AddListener(() =>
            {
                SelectedSkinPath = skinFolderPath;
                Debug.Log($"[SkinMenu] [{uniqueObjectName}] Skin selected: {SelectedSkinPath}");

                if (OnAddEvent != null) SelectedEvent = OnAddEvent;
                if (OnRemoveEvent != null) DeselectedEvent = OnRemoveEvent;

                selectedCapeTextures.Clear();
                if (capeTextures != null)
                {
                    selectedCapeTextures.AddRange(capeTextures);
                    Debug.Log($"[SkinMenu] [{uniqueObjectName}] Selected {capeTextures.Count} capes");
                }

                if (Selnametext != null)
                    Selnametext.text = $"<align=center>{name}</align>";
            });

            Buttons.Add(button);

            StartCoroutine(RefreshLayoutNextFrame());
            Debug.Log($"[SkinMenu] [{uniqueObjectName}] Button '{name}' created successfully.");
        }

        private IEnumerator RefreshLayoutNextFrame()
        {
            yield return null;
            if (buttonContainer != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(buttonContainer.GetComponent<RectTransform>());
            }
        }

        private void ChangeTextureForThisObject(string skinPath, List<Texture2D> capes = null)
        {
            Debug.Log($"[SkinMenu] [{uniqueObjectName}] Applying skin to THIS object only: {skinPath}");

            PersonBehaviour person = gameObject.GetComponentInParent<PersonBehaviour>();

            if (person != null)
            {
                Debug.Log($"[SkinMenu] [{uniqueObjectName}] Found PersonBehaviour, applying skin...");
                MUtil.MUtil.ApplySimpleSkinToPerson(person, skinPath);

                if (capes != null && capes.Count > 0)
                {
                    Cape capeManager = person.Limbs[1].gameObject.GetComponent<Cape>();
                    if (capeManager != null)
                    {
                        ApplyCapesToManager(capeManager, capes);
                    }
                    else
                    {
                        Debug.LogWarning($"[SkinMenu] [{uniqueObjectName}] Cape manager not found on limb!");
                    }
                }
                else
                {
                    Debug.Log($"[SkinMenu] [{uniqueObjectName}] No capes to apply");
                }
            }
            else
            {
                Debug.LogError($"[SkinMenu] [{uniqueObjectName}] PersonBehaviour not found!");
            }
        }

        private void ChangeTextureForThisObject(string skinPath, Texture2D cape = null)
        {
            List<Texture2D> capes = new List<Texture2D>();
            if (cape != null)
            {
                capes.Add(cape);
            }
            ChangeTextureForThisObject(skinPath, capes);
        }

        public void ChangeTexture(string skinPath, List<Texture2D> capes = null)
        {
            Debug.Log($"[SkinMenu] [{uniqueObjectName}] Manual texture change: {skinPath}");

            DeselectedEvent?.Invoke();
            SelectedEvent?.Invoke();

            ChangeTextureForThisObject(skinPath, capes);

            if (ui != null)
            {
                ui.SetActive(false);
            }
        }

        public void ChangeTexture(string skinPath, Texture2D cape = null)
        {
            List<Texture2D> capes = new List<Texture2D>();
            if (cape != null)
            {
                capes.Add(cape);
            }
            ChangeTexture(skinPath, capes);
        }

        private void ApplyCapesToManager(Cape capeManager, List<Texture2D> capes)
        {
            Debug.Log($"[SkinMenu] [{uniqueObjectName}] Applying {capes.Count} cape textures to CapeManager...");

            foreach (Texture2D capeTexture in capes)
            {
                if (capeTexture != null)
                {
                    capeManager.NewCape(capeTexture);
                    Debug.Log($"[SkinMenu] [{uniqueObjectName}] Applied cape texture: {capeTexture.name}");
                }
            }
        }

        private Texture2D LoadTextureFromFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string infoPath = filePath.Replace(".bytes", "_info.txt");
                    if (File.Exists(infoPath))
                    {
                        string[] info = File.ReadAllText(infoPath).Split(',');
                        if (info.Length == 3)
                        {
                            int width = int.Parse(info[0]);
                            int height = int.Parse(info[1]);
                            TextureFormat format = (TextureFormat)System.Enum.Parse(typeof(TextureFormat), info[2]);

                            Texture2D texture = new Texture2D(width, height, format, false);

                            byte[] fileData = File.ReadAllBytes(filePath);
                            texture.LoadRawTextureData(fileData);
                            texture.Apply();

                            return texture;
                        }
                    }

                    Debug.LogWarning($"[SkinMenu] Texture info file not found: {infoPath}");
                    return null;
                }
                else
                {
                    Debug.LogWarning($"[SkinMenu] File not found: {filePath}");
                    return null;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SkinMenu] Error loading texture from file: {e.Message}");
                return null;
            }
        }

        private void OnDestroy()
        {
            if (ui != null)
            {
                Destroy(ui);
            }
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
            Debug.Log($"RainIntangibility активен: {value}");
            Can = value;
            if (!value)
            {
                ForceDeactivate();
            }
        }

        public void Use()
        {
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
                        Debug.Log("Не удалось замедлить время: уже есть более сильное замедление");
                        return;
                    }
                }
                else
                {
                    ApplyTimeSlow();
                    isTimeSlowed = true;
                    globalSlowFactor = targetSlowFactor;
                    activeSlowTime = this;
                }
            }
            else
            {
                ApplySpeedBoost();
                isTimeSlowed = false;

                if (activeSlowTime == this)
                {
                    globalSlowFactor = 1f;
                    activeSlowTime = null;
                }
            }
        }

        private void ForceDeactivate()
        {
            ApplySpeedBoost();
            isTimeSlowed = false;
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
                            if (slowIgnore.slowResistance == 0f)
                            {
                                effectiveSlowFactor = 0f;
                            }
                            else
                            {
                                effectiveSlowFactor = slowIgnore.slowResistance;
                            }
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
                        rb.velocity *= speedBoostFactor;
                        rb.angularVelocity *= speedBoostFactor;

                        SlowIgnore slowIgnore = rb.GetComponent<SlowIgnore>();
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

        private readonly int[] armIndices = new int[] { 10, 11, 12, 13 };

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
            else if (!Input.GetKey(KeyCode.H) && doingitrn)
            {
                doingitrn = false;
            }
        }

        private IEnumerator HideArms()
        {
            foreach (var l in person.Limbs)
                if (l.name.Contains("Arm")) l.GetComponent<SpriteRenderer>().color = Color.clear;

            yield return new WaitForSeconds(2f);

            foreach (var l in person.Limbs)
                if (l.name.Contains("Arm")) l.GetComponent<SpriteRenderer>().color = Color.white;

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
            fistR.flipX = srcR.flipX ^ flipped;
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
            fist.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(startDirection.y, startDirection.x) * Mathf.Rad2Deg + 90f);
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

            if (timestopmove) fist.AddComponent<SlowIgnore>();
            Destroy(fist, 0.1f);
        }
    }

    public class PunchForBarrage : MonoBehaviour
    {
        public float Damage;
        public GameObject user;
        public Vector2 TargetPoint;
        public Texture2D Texture = Mod.BarrageTexture;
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
            {
                alpha = Mathf.Lerp(1f, 0f, normalizedTime / 0.5f);
            }
            else
            {
                alpha = Mathf.Lerp(0f, 1f, (normalizedTime - 0.5f) / 0.5f);
            }

            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = alpha;
                spriteRenderer.color = color;

                trail.startColor = color;
            }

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
        internal bool Blackflash = false;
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
            curse = person.Limbs[0].GetComponent<CursedEnergySystem>();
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

            var blackFlashComp = GetComponent<BlackFlash>();
            Blackflash = blackFlashComp != null && blackFlashComp.Can;

            if (collision.rigidbody != null)
            {
                float totalForce = impactForce * 100f;
                float normalizedForce = Mathf.Clamp01(totalForce / maxForce);
                float massIgnoreFactor = Mathf.Pow(normalizedForce, 0.3f);

                float forceWithMass = totalForce / 300f;
                float forceWithoutMass = totalForce / 10f;

                finalForce = Mathf.Lerp(forceWithMass, forceWithoutMass, massIgnoreFactor);

                collision.rigidbody.AddForceAtPosition(rb.velocity.normalized * finalForce, hitPoint, ForceMode2D.Impulse);;
            }

            CameraShakeBehaviour.main?.Shake(impactForce * 5f, hitPoint);

            collision.transform.SendMessage("Break", SendMessageOptions.DontRequireReceiver);

            CreateHitEffect(hitPoint, impactForce);

            HandleLimbDamage(collision, hitPoint, impactForce, finalForce);

            if (Blackflash)
                SpawnBlackFlash(hitPoint);

            collision.gameObject.GetComponent<DestroyableBehaviour>()?.Break();
        }

        private void HandleLimbDamage(Collision2D collision, Vector2 hitPoint, float impactForce, float finalForce)
        {
            if (!collision.gameObject.TryGetComponent(out LimbBehaviour limb))
                return;

            float mult = Blackflash ? 2.5f : 1f;
            float damage = impactForce * damageMultiplier * mult;

            var otherPerson = limb.Person;

            bool usedCurseEnergy = false;

            if (curse != null && curse.mage > curseEnergyMinus * impactForce)
            {
                usedCurseEnergy = curse.minus(curseEnergyMinus * impactForce);
            }

            if (usedCurseEnergy && otherPerson != null && otherPerson.Limbs.Length > 0)
            {
                var curseOther = otherPerson.Limbs[0].GetComponent<CursedEnergySystem>();
                if (curseOther != null)
                {
                    curseOther.mage -= damage / 10f;
                }
            }

            var damageMult = limb.GetComponent<DamageControllerBehaviour>();
            if (damageMult != null)
            {
                damage *= damageMult.states.damage.multiplier;
            }

            limb.Health -= damage;
            limb.SkinMaterialHandler.AddDamagePoint(DamageType.Burn, hitPoint, damage);

            if (Slice && limb.InitialHealth <= damage)
            {
                limb.Slice();
            }
            else if (Crush && limb.InitialHealth <= damage)
            {
                limb.Crush();
            }
        }

        private void SpawnBlackFlash(Vector2 position)
        {
            int flashCount = UnityEngine.Random.Range(3, 6); 
            for (int i = 0; i < flashCount; i++) 
            { 
                GameObject obj = new GameObject("BlackFlashLightning"); 
                obj.transform.position = position; 
                LineRenderer lr = obj.AddComponent<LineRenderer>(); 
                lr.material = new Material(Shader.Find("Sprites/Default")) { color = Color.white * 2 }; 
                lr.material.mainTexture = Mod.BlackFlashTex; 
                lr.startWidth = 0.12f; 
                lr.endWidth = 0f; 
                lr.positionCount = 14; 
                lr.startColor = Color.white; 
                lr.endColor = Color.white; 
                lr.numCapVertices = 4; 
                lr.sortingOrder = 25; 
                lr.sortingLayerName = "Top"; 
                lr.useWorldSpace = false; 
                var bf = obj.AddComponent<BlackFlashLightning>(); 
                bf.Init(14, UnityEngine.Random.Range(1.8f, 3.2f)); 
            }

            var explosion = ModAPI.CreateParticleEffect("RedBarrelExplosion", transform.position); 
            if (explosion != null) 
            { 
                Transform fire = explosion.transform.Find("Fire"); 
                Destroy(fire.gameObject); 
                ParticleSystemRenderer[] renderers = explosion.GetComponentsInChildren<ParticleSystemRenderer>(true); 
                foreach (var psr in renderers) 
                { 
                    if (psr != null && psr.material != null) 
                    { 
                        psr.sortingLayerName = "Top"; 
                    } 
                } 
            }

            for (int i = 0; i < 3; i++)
            {
                var effobj = ModAPI.CreateParticleEffect("BigZap", transform.position);
                if (effobj != null)
                {
                    effobj.transform.localScale *= 2f; ParticleSystem[] particleSystems = effobj.GetComponentsInChildren<ParticleSystem>(true); 
                    foreach (var ps in particleSystems) 
                    { 
                        if (ps == null) continue; 
                        var main = ps.main; 
                        main.startColor = new Color(0f, 0f, 0f, 1f); 
                    }

                    ParticleSystemRenderer[] renderers = effobj.GetComponentsInChildren<ParticleSystemRenderer>(true); 
                    foreach (var psr in renderers)
                    {
                        if (psr != null && psr.material != null)
                        {
                          Material materialCopy = new Material(psr.material); 
                            materialCopy.color = new Color(0f, 0f, 0f, 1f); 
                            psr.material = materialCopy; 
                        } 
                    } 
                } 
            }
        }

        private void CreateHitEffect(Vector2 position, float impactForce)
        {
            if (hitEffectPrefab == null) return;

            float scale = Mathf.Clamp(impactForce / 5f, 0.5f, 3f);

            GameObject effect = Instantiate(hitEffectPrefab, position, Quaternion.identity);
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
    #endregion
}
