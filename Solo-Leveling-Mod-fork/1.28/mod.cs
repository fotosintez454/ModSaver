using MUtil;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;
using UnityEngine.U2D;
using UnityEngine.UI;
using static UnityEngine.UI.Image;


namespace Mod
{
    public class Mod
    {
        public static GameObject EMPParticle;
        public static int SpeedForceCount = 0;
        public static float TimeScaleMultiplier = 1f;
        internal static bool BLOCKADE = true;
        public static string ModName;
        public static string ModPath;
        public static GameObject hitEffect;
        public static GameObject hitEffectpr;
        public static GameObject flasheffect;
        public static Material frezingmat;

        public static Texture2D DamageTexture = ModAPI.LoadSprite("DamageTexture.png").texture;
        public static Texture2D BarrageTexture = ModAPI.LoadTexture("air.png");
        public static Sprite sad = ModAPI.LoadSprite("Art/Ant King/adsd.png");
        public static Sprite bar = ModAPI.LoadSprite("bar.png");
        public static Sprite Null = ModAPI.LoadSprite("s.png");
        public static AudioClip arise = ModAPI.LoadSound("arise.wav");
        
        public static void OnLoad()
		{
            ModName = ModAPI.Metadata.Name;
            ModPath = ModAPI.Metadata.MetaLocation;
            if (!InputSystem.Has("chestnutspecialactivation")){
            ModAPI.RegisterInput("[Chestnut Studio] & [MAgma Studio] Special Activation", "chestnutspecialactivation", KeyCode.H);
            }

            hitEffectpr = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/midhit", "midhit");
        }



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

        public static void SetLimbTextures(LimbBehaviour limb, string sprite, string fleshTexture, string boneTexture, string damageTexture)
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
    
            renderer.sprite = ModAPI.LoadSprite(sprite);
            renderer.material.SetTexture("_FleshTex", ModAPI.LoadTexture(fleshTexture));
            renderer.material.SetTexture("_BoneTex", ModAPI.LoadTexture(boneTexture));
            renderer.material.SetTexture("_DamageTex", ModAPI.LoadTexture(damageTexture));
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

        private static GameObject CreateSilladIciclePrefab(GameObject sourcePrefab, Material freezeMaterial)
        {
            var prefab = UnityEngine.Object.Instantiate(sourcePrefab);
            prefab.name = "SilladIcicleProjectilePrefab";

            foreach (var component in prefab.GetComponents<Component>())
            {
                if (component is Transform || component is SpriteRenderer || component is Rigidbody2D || component is Collider2D || component is PhysicalBehaviour || component is TrailRenderer || component is SilladIcicleProjectile)
                {
                    continue;
                }

                UnityEngine.Object.Destroy(component);
            }

            var spriteRenderer = prefab.GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = prefab.AddComponent<SpriteRenderer>();
            }
            if (SilladArmPowers.IcicleSprite != null)
            {
                spriteRenderer.sprite = SilladArmPowers.IcicleSprite;
            }
            if (freezeMaterial != null)
            {
                spriteRenderer.material = freezeMaterial;
            }
            else if (spriteRenderer != null)
            {
                spriteRenderer.material = ModAPI.FindMaterial("Sprites-Default");
            }

            var rigidbody = prefab.GetComponent<Rigidbody2D>();
            if (rigidbody == null)
            {
                rigidbody = prefab.AddComponent<Rigidbody2D>();
            }
            rigidbody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
            rigidbody.gravityScale = 0.5f;
            rigidbody.angularDrag = 0.05f;
            rigidbody.drag = 0.05f;

            var collider = prefab.GetComponent<Collider2D>();
            if (!(collider is PolygonCollider2D))
            {
                if (collider != null)
                {
                    UnityEngine.Object.Destroy(collider);
                }
                collider = prefab.AddComponent<PolygonCollider2D>();
            }
            collider.isTrigger = false;
            collider.gameObject.layer = LayerMask.NameToLayer("Objects");
            Utils.FixColliders(prefab);

            var trail = prefab.GetComponent<TrailRenderer>();
            if (trail == null)
            {
                trail = prefab.AddComponent<TrailRenderer>();
            }
            trail.startWidth = 0.1f;
            trail.endWidth = 0f;
            trail.time = 0.9f;
            trail.startColor = new Color(0.6f, 0.95f, 1f, 0.4f);
            trail.endColor = new Color(0.6f, 0.95f, 1f, 0.1f);
            trail.material = ModAPI.FindMaterial("Sprites-Default");

            var physicalBehaviour = prefab.GetComponent<PhysicalBehaviour>();
            if (physicalBehaviour == null)
            {
                physicalBehaviour = prefab.AddComponent<PhysicalBehaviour>();
            }
            var referencePhysical = sourcePrefab.GetComponent<PhysicalBehaviour>();
            if (referencePhysical != null)
            {
                physicalBehaviour.Properties = referencePhysical.Properties;
            }
            if (physicalBehaviour.rigidbody != null)
            {
                physicalBehaviour.rigidbody.mass = Mathf.Max(physicalBehaviour.rigidbody.mass * 0.2f, 0.05f);
            }
            physicalBehaviour.SpawnSpawnParticles = false;

            var projectile = prefab.GetComponent<SilladIcicleProjectile>();
            if (projectile == null)
            {
                projectile = prefab.AddComponent<SilladIcicleProjectile>();
            }

            prefab.SetActive(false);
            UnityEngine.Object.DontDestroyOnLoad(prefab);
            return prefab;
        }

        public static void Main()
        {
            var category = "<color=#762e85> Solo Leveling Mod";
            ModAPI.RegisterCategory(category, "", ModAPI.LoadSprite("Icon.png"));
            ChoiArmPowers.FlamethrowerPrefab = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/flamethrower", "flamethrower");
            ChoiArmPowers.FireballPrefab = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/fireball", "fireball");
            ChoiArmPowers.FireballHandPrefab = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/fireballhand", "fireballhand");
            ChoiArmPowers.FireSpearPrefab = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/firespear", "firespear");
            Fireball.explosionPrefab = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/explosion", "explosion 1");
            FireSpearBehaviour.explosionEffectPrefab = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/exsp", "exsp");
            YoonhoBaekTransformation.originalSkin = Mod.LimbSprites("Art/yoonho baek/");
            YoonhoBaekTransformation.tigerSkin = Mod.LimbSprites("Art/yoonho baek2/");
            Aura.auramagicPrefab = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/auramagic", "auramagic");
            Hair.FirePrefab = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/firehair", "firehair");
            Transformation.originalSkin = Mod.LimbSprites("Art/Thomas Andre/");
            Transformation.tigerSkin = Mod.LimbSprites("Art/Thomas Andre armor/");
            ShadowForm.shadowMaterial = chestnut.loadAssetBundle<Material>(ModAPI.Metadata.MetaLocation + "/shadow", "shadow");
            SmokeReveal.smokePrefab = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/smoke", "smoke");

            hitEffect = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/sillad", "Hit");
            flasheffect = chestnut.loadAssetBundle<GameObject>(ModAPI.Metadata.MetaLocation + "/sillad", "Flash");
            frezingmat = chestnut.loadAssetBundle<Material>(ModAPI.Metadata.MetaLocation + "/sillad", "Freezing");
            SilladArmPowers.IcicleSprite = ModAPI.LoadSprite("Art/Sillad/projectile.png");
            
            var crystalSpawnable = ModAPI.FindSpawnable("Crystal");
            if (crystalSpawnable != null && crystalSpawnable.Prefab != null)
            {
                SilladArmPowers.IciclePrefab = CreateSilladIciclePrefab(crystalSpawnable.Prefab, frezingmat);
            }

            EMPParticle = ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect;









            
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Sillad",
        DescriptionOverride = "",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Sillad/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var head = Instance.transform.Find("Head");

            var person = Instance.GetComponent<PersonBehaviour>();
            person.gameObject.AddComponent<FireResistance>();

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkRed);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Sillad/"), false, true);

            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb.GetComponent<GripBehaviour>() != null)
                {
                    var icePower = limb.gameObject.AddComponent<SilladArmPowers>();
                }

                limb.SkinMaterialHandler.intensityMultiplier = 0.9f;
                limb.Health = 100000f;
                limb.InitialHealth = 100000f;
                limb.BreakingThreshold = 10000f;
                limb.Vitality *= 4f;
                limb.BaseStrength *= 4f;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= 3f;
                    phys.TrueInitialMass *= 3f;
                    phys.rigidbody.mass *= 3f;
                }
            }

            Vector3 scale = new Vector3(1.07647058824f, 1.07647058824f, 1.07647058824f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;

            var upperbody = person.Limbs[0].gameObject;
            var cape = upperbody.AddComponent<Cape>();
            cape.capeholder = chestnut.CreateSpriteObject(Instance.transform.Find("Body").Find("LowerBody"), new Vector3(0, 0, 0), new Vector3(1, 1, 1), ModAPI.LoadSprite("caprddd.png"), new Color(1, 1, 1, 1f), ModAPI.FindMaterial("Spries-Default")).gameObject;
            cape.capeTexture = ModAPI.LoadTexture("coldboyhair.png");
            cape.sizeMultiplier = 4.1f;
            cape.pointSpacing = 0.018f;
            cape.offset = new Vector3(-0.185f, -0.155f, 0);
            cape.layer2 = "Foreground";
            cape.layer = 1;
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Choi Jong-In",
        DescriptionOverride = "Powers:\n- Passive: Fire resistance\n- Active: Flame Stream, Fireball, Fire Spear\nActivate: Hold 'H' on limbs with GripBehaviour",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Choi Jong-In/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var head = Instance.transform.Find("Head");


            var person = Instance.GetComponent<PersonBehaviour>();
            person.gameObject.AddComponent<FireResistance>();

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkRed);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Choi Jong-In/"), false, true);

            foreach (LimbBehaviour limb in person.Limbs)
            {

                if (limb.GetComponent<GripBehaviour>() != null)
                {
                    var Smash = limb.gameObject.AddComponent<ChoiArmPowers>();


                }
            }
            head.gameObject.AddComponent<MageSystem>();
            head.gameObject.GetComponent<MageSystem>().mage = 0;
            head.gameObject.GetComponent<MageSystem>().initalmage = 2000;

            Vector3 scale = new Vector3(1.07647058824f, 1.07647058824f, 1.07647058824f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Sung Jin Woo Start",
        DescriptionOverride = "Powers:\n- Passive: None\n- Active: None\n(Starter version)",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Sung Jinwoo bruh version/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var head = Instance.transform.Find("Head");


            var person = Instance.GetComponent<PersonBehaviour>();

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkRed);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Sung Jinwoo bruh version/"), false, true);

            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.Health = 400f;
                limb.InitialHealth = 400f;
            }

            head.gameObject.AddComponent<MageSystem>();
            head.gameObject.GetComponent<MageSystem>().mage = 0;
            head.gameObject.GetComponent<MageSystem>().initalmage = 10;

            Vector3 scale = new Vector3(1f, 1f, 1f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Sword"),
        NameOverride = "Cha Hae In's Sword",
        NameToOrderByOverride = "!C",
        DescriptionOverride = "Enhanced sword with custom collider and soft katana mechanics.",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("swordthumb.png"),
        AfterSpawn = (instance) =>
        {
            instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sword.png");
            UnityEngine.Object.Destroy(instance.GetComponent<Collider2D>());
            var soft = instance.GetOrAddComponent<SoftKatana>();     
            var boxcoll = instance.AddComponent<BoxCollider2D>();
            boxcoll.size = new Vector2(0.0673076923f, 0.75384615384f);          
            boxcoll.offset = new Vector2(0f, -0.88846153846f);  
            soft.MainCollider = boxcoll;
            var polygonCollider = instance.AddComponent<PolygonCollider2D>();
            polygonCollider.points = new Vector2[] {
                new Vector2(-0.09423076923f, -0.51153846153f),
                new Vector2(0.09423076923f, -0.51153846153f),
                new Vector2(0f, 1.26538461538f),
                new Vector2(0f, 1.26538461538f)
            };

            Vector3 scale = new Vector3(0.6f, 0.6f, 0.6f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(instance.transform.localScale.x);
            instance.transform.localScale = scale;
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Sword"),
        NameOverride = "Igris's Sword",
        NameToOrderByOverride = "!C",
        DescriptionOverride = "Enhanced sword with custom collider and soft katana mechanics.",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("sword2thumb.png"),
        AfterSpawn = (instance) =>
        {
            instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("igris_w.png");
            UnityEngine.Object.Destroy(instance.GetComponent<Collider2D>());
            var soft = instance.GetOrAddComponent<SoftKatana>();     
            var boxcoll = instance.AddComponent<BoxCollider2D>();
            boxcoll.size = new Vector2(0.09423076923f, 1.81730769231f);          
            boxcoll.offset = new Vector2(0f, -1.11730769231f);  
            soft.MainCollider = boxcoll;
            var polygonCollider = instance.AddComponent<PolygonCollider2D>();
            polygonCollider.points = new Vector2[] {
                new Vector2(-0.47115384615f, -0.7f),
                new Vector2(0.47115384615f, -0.7f),
                new Vector2(0.09423076923f, 1.83076923077f),
                new Vector2(-0.09423076923f, 1.83076923077f)
            };

            Vector3 scale = new Vector3(0.75f, 0.75f, 0.75f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(instance.transform.localScale.x);
            instance.transform.localScale = scale;
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Cha Hae In",
        DescriptionOverride = "Powers:\n- Passive: Enhanced durability and strength\n- Active: Super Smash\nActivate: Hold 'H' on limbs with GripBehaviour",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Cha Hae In/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var head = Instance.transform.Find("Head");

            var person = Instance.GetComponent<PersonBehaviour>();
            person.gameObject.AddComponent<dead>();

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkRed);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Cha Hae In/"), false, true);

            PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
            punch.maxDamage = 520f;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.gameObject.AddComponent<LimbAwakening>();
                limb.SkinMaterialHandler.intensityMultiplier = 0.4f;
                limb.Health = 400000f;
                limb.InitialHealth = 400000f;
                limb.BreakingThreshold = 40000f;
                limb.Vitality *= 6f;
                limb.BaseStrength *= 6f;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= 4f;
                    phys.TrueInitialMass *= 4f;
                    phys.rigidbody.mass *= 4f;
                }
            }

            head.gameObject.AddComponent<MageSystem>();
            head.gameObject.GetComponent<MageSystem>().mage = 0;
            head.gameObject.GetComponent<MageSystem>().initalmage = 500;

            person.Limbs[3].GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";

            Vector3 scale = new Vector3(0.97058823529f, 0.97058823529f, 0.97058823529f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;
            
            var upperbody = person.Limbs[3].gameObject;
            var cape = upperbody.AddComponent<Cape>();
            cape.capeholder = chestnut.CreateSpriteObject(Instance.transform.Find("Body").Find("LowerBody"), new Vector3(0, 0, 0), new Vector3(1, 1, 1), ModAPI.LoadSprite("caprddd.png"), new Color(1, 1, 1, 1f), ModAPI.FindMaterial("Spries-Default")).gameObject;
            cape.capeTexture = ModAPI.LoadTexture("cha.png");
            cape.sizeMultiplier = 4.75f;
            cape.pointSpacing = 0.014f;
            cape.offset = new Vector3(0.03f, -0.17f, 0);
            cape.layer2 = "Foreground";
            cape.layer = 1;
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Sung Jinwoo",
        DescriptionOverride = "Powers:\n- Passive: Immense vitality, strength, resistance to poison and bullets\n- Active: Summon Shadows (H on Head), Invisibility (H on Torso), Aura (H on Torso), Ruler's Hand (H on limbs with GripBehaviour)\nActivate: Hold or press 'H' on the corresponding limb",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Sung Jinwoo/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var head = Instance.transform.Find("Head");

            var person = Instance.GetComponent<PersonBehaviour>();
            person.gameObject.AddComponent<Summuncoolguys>();
            person.gameObject.AddComponent<Invisible>();
            person.gameObject.AddComponent<Aura>();
            person.gameObject.GetComponent<Aura>().flameColor = new Color(0.408f, 0.752f, 0.9f);
            person.gameObject.AddComponent<PoisonResistance>();
            person.gameObject.AddComponent<dead>();
            person.Limbs[0].gameObject.AddComponent<SlowTime>();

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkRed);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Sung Jinwoo/"), false, true);

            PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
            punch.maxDamage = 1000f;

            BarragePower barragePower = person.Limbs[1].gameObject.AddComponent<BarragePower>();
            barragePower.Damage = 100f;
            barragePower.Speed = 10f;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.gameObject.AddComponent<LimbAwakening>();
                limb.gameObject.AddComponent<SlowIgnore>();
                limb.SkinMaterialHandler.intensityMultiplier = 0.25f;
                limb.Health = 2000000f;
                limb.InitialHealth = 2000000f;
                limb.BreakingThreshold = 200000f;
                limb.Vitality *= 14f;
                limb.BaseStrength *= 14f;

                if (limb.GetComponent<GripBehaviour>() != null)
                {
                    limb.gameObject.AddComponent<RulersHand>();
                    limb.gameObject.GetComponent<RulersHand>().color = new Color(0f, 0f, 1f);
                }
                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= 7f;
                    phys.TrueInitialMass *= 7f;
                    phys.rigidbody.mass *= 7f;
                }
            }

            head.gameObject.AddComponent<MageSystem>();
            head.gameObject.GetComponent<MageSystem>().mage = 0;
            head.gameObject.GetComponent<MageSystem>().initalmage = 9000;
            head.gameObject.GetComponent<MageSystem>().color = new Color(0.53725490196f, 0.32156862745f, 1f);

            Vector3 scale = new Vector3(1.05882352941f, 1.05882352941f, 1.05882352941f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;
            
            var upperbody = person.Limbs[3].gameObject;
            var cape = upperbody.AddComponent<Cape>();
            cape.capeholder = chestnut.CreateSpriteObject(Instance.transform.Find("Body").Find("LowerBody"), new Vector3(0, 0, 0), new Vector3(1, 1, 1), ModAPI.LoadSprite("caprddd.png"), new Color(1, 1, 1, 1f), ModAPI.FindMaterial("Spries-Default")).gameObject;
            cape.capeTexture = ModAPI.LoadTexture("jin.png");
            cape.sizeMultiplier = 3.9f;
            cape.pointSpacing = 0.024f;
            cape.offset = new Vector3(-0.11f, -0.17f, 0);
            cape.layer2 = "Foreground";
            cape.layer = 1;
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Thomas Andre",
        DescriptionOverride = "Powers:\n- Passive: Extreme durability and strength\n- Active: Transformation (H on Head)\nActivate: Hold 'H' on Head",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Thomas Andre/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var head = Instance.transform.Find("Head");

            var person = Instance.GetComponent<PersonBehaviour>();
            person.gameObject.AddComponent<Aura>();
            person.gameObject.GetComponent<Aura>().flameColor = new Color(1f, 0.77647058823f, 0.09411764705f);
            person.gameObject.AddComponent<dead>();

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkRed);

            Instance.transform.Find("Head").gameObject.AddComponent<Transformation>();

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Thomas Andre/"), false, true);

            Mod.SetLimbTextures(person.Limbs[11], "Art/Thomas Andre/LowerArm2.png", "flesh larm.png", "bone larm.png", "damage larm.png");

            PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
            punch.maxDamage = 800f;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.gameObject.AddComponent<LimbAwakening>();
                limb.SkinMaterialHandler.intensityMultiplier = 0.35f;
                limb.Health = 800000f;
                limb.InitialHealth = 800000f;
                limb.BreakingThreshold = 80000f;
                limb.Vitality *= 7f;
                limb.BaseStrength *= 7f;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= 5f;
                    phys.TrueInitialMass *= 5f;
                    phys.rigidbody.mass *= 5f;
                }

                if (limb.GetComponent<GripBehaviour>() != null)
                {
                    limb.gameObject.AddComponent<BlackHole>();
                }
            }

            head.gameObject.AddComponent<MageSystem>();
            head.gameObject.GetComponent<MageSystem>().mage = 0;
            head.gameObject.GetComponent<MageSystem>().initalmage = 1500;

            Vector3 scale = new Vector3(1.17647058824f, 1.17647058824f, 1.17647058824f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;
        }
    }
);
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Baran",
        DescriptionOverride = "Powers:\n- Passive: High durability and strength\n- Active: ",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Baran/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var head = Instance.transform.Find("Head");
            var person = Instance.GetComponent<PersonBehaviour>();
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            person.gameObject.AddComponent<dead>();
            person.gameObject.AddComponent<LighteningBreath>();
            person.gameObject.AddComponent<Aura>();
            person.gameObject.GetComponent<Aura>().flameColor = new Color(0.46f, 1, 0.84f);

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkCyan);
            MUtil.ColorHelper.ChangeBloodColor(person, Mod.BasicColor.DarkCyan);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Baran/"), false, true);

            PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
            punch.maxDamage = 600f;

            BarragePower barragePower = person.Limbs[1].gameObject.AddComponent<BarragePower>();
            barragePower.Damage = 60f;
            barragePower.Speed = 6f;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.gameObject.AddComponent<LimbAwakening>();
                limb.SkinMaterialHandler.intensityMultiplier = 0.3f;
                limb.Health = 600000f;
                limb.InitialHealth = 600000f;
                limb.BreakingThreshold = 60000f;
                limb.Vitality *= 6.5f;
                limb.BaseStrength *= 6.5f;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= 4.5f;
                    phys.TrueInitialMass *= 4.5f;
                    phys.rigidbody.mass *= 4.5f;
                }
            }
            head.gameObject.AddComponent<MageSystem>();
            head.gameObject.GetComponent<MageSystem>().mage = 0;
            head.gameObject.GetComponent<MageSystem>().initalmage = 3000;
            head.gameObject.GetComponent<MageSystem>().color = new Color(1f, 0.09411764705f, 0.09411764705f);

            Vector3 scale = new Vector3(1.29411764706f, 1.29411764706f, 1.29411764706f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;
        }
    }
);
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Igris",
        DescriptionOverride = "Powers:\n- Passive: Enhanced durability and strength\n- Active: Ruler's Hand\nActivate: Hold 'H' on limbs with GripBehaviour",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Igris/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");

            person.gameObject.AddComponent<dead>();

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkRed);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Igris/"), false, true);



            PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
            punch.maxDamage = 360f;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.gameObject.AddComponent<LimbAwakening>();
                limb.SkinMaterialHandler.intensityMultiplier = 0.7f;
                limb.IsAndroid = true;
                limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                limb.Health = 400000f;
                limb.InitialHealth = 400000f;
                limb.BreakingThreshold = 40000f;
                limb.Vitality *= 1.2f;
                limb.BaseStrength *= 1.2f;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= 3.5f;
                    phys.TrueInitialMass *= 3.5f;
                    phys.rigidbody.mass *= 3.5f;
                }

                if (limb.GetComponent<GripBehaviour>() != null)
                {
                    limb.gameObject.AddComponent<RulersHand>();
                }
            }




            Vector3 scale = new Vector3(1.3f, 1.3f, 1.3f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;

            head.gameObject.AddComponent<MageSystem>();
            head.gameObject.GetComponent<MageSystem>().mage = 0;
            head.gameObject.GetComponent<MageSystem>().initalmage = 1000;
            head.gameObject.GetComponent<MageSystem>().color = new Color(1f, 0.09411764705f, 0.09411764705f);

            var upperbody = person.Limbs[1].gameObject;
            var cape = upperbody.AddComponent<Cape>();
            cape.capeholder = chestnut.CreateSpriteObject(Instance.transform.Find("Body").Find("UpperBody"), new Vector3(0, 0, 0), new Vector3(1, 1, 1), ModAPI.LoadSprite("caprddd.png"), new Color(1, 1, 1, 1f), ModAPI.FindMaterial("Spries-Default")).gameObject;
            cape.capeTexture = ModAPI.LoadTexture("cape.png");
            cape.sizeMultiplier = 3.5f;
            cape.pointSpacing = 0.06f;
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Ant King",
        DescriptionOverride = "Powers:\n- Passive: High durability and strength\n- Active: Fly (H on UpperBody), Aura (H on Torso), Scream (H on Head)\nActivate: Hold 'H' on the corresponding limb",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Ant King/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var head = Instance.transform.Find("Head");
            var person = Instance.GetComponent<PersonBehaviour>();
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            person.gameObject.AddComponent<Fly>();
            person.gameObject.AddComponent<FlySpeedChanger>();
            person.gameObject.AddComponent<dead>();
            Instance.gameObject.AddComponent<AntmanPower>();
            person.gameObject.AddComponent<Aura>();
            head.gameObject.AddComponent<Scream>();
            person.gameObject.GetComponent<Aura>().flameColor = new Color(1f, 0.09411764705f, 0.09411764705f);

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkGreen);
            MUtil.ColorHelper.ChangeBloodColor(person, Mod.BasicColor.DarkGreen);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Ant King/"), false, true);

            PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
            punch.maxDamage = 800f;

            BarragePower barragePower = person.Limbs[1].gameObject.AddComponent<BarragePower>();
            barragePower.Damage = 80f;
            barragePower.Speed = 8f;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.gameObject.AddComponent<LimbAwakening>();
                limb.SkinMaterialHandler.intensityMultiplier = 0.35f;
                limb.Health = 800000f;
                limb.InitialHealth = 800000f;
                limb.BreakingThreshold = 80000f;
                limb.Vitality *= 7f;
                limb.BaseStrength *= 7f;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= 5f;
                    phys.TrueInitialMass *= 5f;
                    phys.rigidbody.mass *= 5f;
                }
            }
            head.gameObject.AddComponent<MageSystem>();
            head.gameObject.GetComponent<MageSystem>().mage = 0;
            head.gameObject.GetComponent<MageSystem>().initalmage = 5000;
            head.gameObject.GetComponent<MageSystem>().color = new Color(1f, 0.09411764705f, 0.09411764705f);

            Vector3 scale = new Vector3(1.29411764706f, 1.29411764706f, 1.29411764706f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Yoonho Baek",
        DescriptionOverride = "Powers:\n- Passive: Enhanced durability and strength\n- Active: Transformation (H on Head)\nActivate: Hold 'H' on Head",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Yoonho Baek/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var person = Instance.GetComponent<PersonBehaviour>();
            var head = Instance.transform.Find("Head");
            person.gameObject.AddComponent<dead>();

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkRed);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/yoonho baek/"), false, true);

            PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
            punch.maxDamage = 40f;

            Instance.transform.Find("Head").gameObject.AddComponent<YoonhoBaekTransformation>();
            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.gameObject.AddComponent<LimbAwakening>();
                limb.SkinMaterialHandler.intensityMultiplier = 0.2f;
                limb.Health = 200000f;
                limb.InitialHealth = 200000f;
                limb.BreakingThreshold = 20000f;
                limb.Vitality *= 4f;
                limb.BaseStrength *= 4f;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= 3f;
                    phys.TrueInitialMass *= 3f;
                    phys.rigidbody.mass *= 3f;
                }
            }
            head.gameObject.AddComponent<MageSystem>();
            head.gameObject.GetComponent<MageSystem>().mage = 0;
            head.gameObject.GetComponent<MageSystem>().initalmage = 800;

            Vector3 scale = new Vector3(1.07647058824f, 1.07647058824f, 1.07647058824f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Iron",
        DescriptionOverride = "Powers:\n- Passive: High durability and strength\n- Active: Scream (H on Head)\nActivate: Hold 'H' on Head",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Iron/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var person = Instance.GetComponent<PersonBehaviour>();
            person.gameObject.AddComponent<dead>();
            person.Limbs[0].gameObject.AddComponent<Scream>();

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.Blue);
            MUtil.ColorHelper.ChangeBloodColor(person, Mod.BasicColor.Blue);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Iron/"), false, true);

            PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
            punch.maxDamage = 240f;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.gameObject.AddComponent<LimbAwakening>();
                limb.SkinMaterialHandler.intensityMultiplier = 0.7f;
                limb.Health = 200000f;
                limb.InitialHealth = 200000f;
                limb.BreakingThreshold = 20000f;
                limb.Vitality *= 5f;
                limb.BaseStrength *= 5f;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= 4f;
                    phys.TrueInitialMass *= 4f;
                    phys.rigidbody.mass *= 4f;
                }
            }

            Vector3 scale = new Vector3(1.76470588235f, 1.76470588235f, 1.76470588235f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Baruka",
        DescriptionOverride = "Powers:\n- Passive: Enhanced durability and strength\n- Active: Super Smash\nActivate: Hold 'H' on limbs with GripBehaviour",
        CategoryOverride = ModAPI.FindCategory(category),
        ThumbnailOverride = ModAPI.LoadSprite("Art/Baruka/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var head = Instance.transform.Find("Head");

            var person = Instance.GetComponent<PersonBehaviour>();
            person.gameObject.AddComponent<dead>();

            MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.DarkRed);

            chestnut.MakeCustomSkin(person, Mod.LimbSprites("Art/Baruka/"), false, true);

            person.gameObject.AddComponent<Aura>();
            person.gameObject.GetComponent<Aura>().flameColor = new Color(0.52f, 0.86f, 1f);
            person.gameObject.AddComponent<Invisible>();
            person.gameObject.AddComponent<dead>();
            person.Limbs[0].gameObject.AddComponent<SlowTime>();
            person.Limbs[0].gameObject.GetComponent<SlowTime>().targetSlowFactor = 0.5f;

            PowerfulHandSmashCont punch = person.gameObject.AddComponent<PowerfulHandSmashCont>();
            punch.maxDamage = 600f;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.gameObject.AddComponent<LimbAwakening>();
                limb.SkinMaterialHandler.intensityMultiplier = 0.3f;
                limb.Health = 500000f;
                limb.InitialHealth = 500000f;
                limb.BreakingThreshold = 50000f;
                limb.Vitality *= 6f;
                limb.BaseStrength *= 6f;

                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= 4.5f;
                    phys.TrueInitialMass *= 4.5f;
                    phys.rigidbody.mass *= 4.5f;
                }
            }

            head.gameObject.AddComponent<MageSystem>();
            head.gameObject.GetComponent<MageSystem>().mage = 0;
            head.gameObject.GetComponent<MageSystem>().initalmage = 2000;
            head.gameObject.GetComponent<MageSystem>().color = new Color(1f, 0.09411764705f, 0.09411764705f);

            person.Limbs[3].GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";

            Vector3 scale = new Vector3(1.05882352941f, 1.05882352941f, 1.05882352941f);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(Instance.transform.localScale.x);
            Instance.transform.localScale = scale;

            var upperbody = person.Limbs[3].gameObject;
            var cape = upperbody.AddComponent<Cape>();
            cape.capeholder = chestnut.CreateSpriteObject(Instance.transform.Find("Body").Find("LowerBody"), new Vector3(0, 0, 0), new Vector3(1, 1, 1), ModAPI.LoadSprite("caprddd.png"), new Color(1, 1, 1, 1f), ModAPI.FindMaterial("Spries-Default")).gameObject;
            cape.capeTexture = ModAPI.LoadTexture("bar.png");
            cape.sizeMultiplier = 3.65f;
            cape.pointSpacing = 0.02f;
            cape.offset = new Vector3(-0.042f, -0.17f, 0);
            cape.layer2 = "Foreground";
            cape.layer = 1;
        }
    }
);
        }
    }

    public class LighteningBreath : MonoBehaviour
    {
        private GameObject head;
        private MageSystem mageSystem;
        private PersonBehaviour person;
        private Collider2D[] origins;
        private PhysicalBehaviour physicalBehaviour;

        private GameObject chargingSphere;
        private bool isCharging = false;
        private float currentChargeSize = 0.01f;
        private float maxChargeSize = 0.5f;
        private float chargeSpeed = 0.2f;
        private float manaDrainPerSecond = 200f;

        private float raycastDistance = 50f;
        private int minRaycastCount = 1;
        private int maxRaycastCount = 10;
        private float raycastSpread = 0.25f;
        private float lightningDamage = 50f;

        private float lightningJaggedeness = 0.5f;
        private int segmentsPerUnit = 3;

        void Start()
        {
            Transform headTransform = gameObject.transform.Find("Head");
            if (headTransform != null)
            {
                head = headTransform.gameObject;
                mageSystem = head.GetComponent<MageSystem>();
                if (mageSystem == null)
                {
                    mageSystem = head.AddComponent<MageSystem>();
                    mageSystem.initalmage = 9000f;
                    mageSystem.mage = 9000f;
                    mageSystem.mageplus = 10f;
                }
            }

            physicalBehaviour = GetComponent<PhysicalBehaviour>();
            person = GetComponent<PersonBehaviour>();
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
            bool isActivationKeyHeld = InputSystem.Held("chestnutspecialactivation") &&
                        SelectionController.Main.SelectedObjects.Contains(person.Limbs[0].gameObject.GetComponent<PhysicalBehaviour>());

            if (isActivationKeyHeld && !isCharging)
            {
                StartCharging();
            }

            if (isCharging && isActivationKeyHeld)
            {
                ChargeUpdate();
            }

            if (isCharging && !isActivationKeyHeld)
            {
                ReleaseCharge();
            }
        }

        int GetFacingDirection()
        {
            return transform.localScale.x < 0 ? -1 : 1;
        }

        void StartCharging()
        {
            isCharging = true;
            currentChargeSize = 0.01f;

            int direction = GetFacingDirection();

            chargingSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            chargingSphere.transform.position = head.transform.position + head.transform.right * (0.5f * direction);
            chargingSphere.transform.localScale = Vector3.one * currentChargeSize;

            Renderer renderer = chargingSphere.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = new Color(0.5f, 0.8f, 1f, 0.6f);
            renderer.material = mat;

            Destroy(chargingSphere.GetComponent<Collider>());
        }

        void ChargeUpdate()
        {
            bool isMaxCharge = currentChargeSize >= maxChargeSize;

            if (!isMaxCharge)
            {
                float sizeIncrease = chargeSpeed * Time.deltaTime;
                currentChargeSize += sizeIncrease;
                currentChargeSize = Mathf.Min(currentChargeSize, maxChargeSize);

                if (chargingSphere != null)
                {
                    chargingSphere.transform.localScale = Vector3.one * currentChargeSize;
                }
            }

            int direction = GetFacingDirection();

            if (chargingSphere != null)
            {
                chargingSphere.transform.position = head.transform.position + head.transform.right * ((0.2f + currentChargeSize * 0.5f) * direction);
            }

            if (!isMaxCharge)
            {
                float manaToDrain = manaDrainPerSecond * Time.deltaTime;
                if (!mageSystem.minus(manaToDrain))
                {
                    ReleaseCharge();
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
            float chargePercent = (currentChargeSize - 0.01f) / (maxChargeSize - 0.01f);
            int rayCount = Mathf.RoundToInt(Mathf.Lerp(minRaycastCount, maxRaycastCount, chargePercent));

            int direction = GetFacingDirection();

            Vector3 startPosition = head.transform.position + head.transform.right * (0.2f * direction);
            Vector3 baseDirection = head.transform.right * direction;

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
                    bool hitSomething = false;
                    bool targetDestroyed = false;

                    if (hit.collider != null && !ignoreColliders.Contains(hit.collider))
                    {
                        endPoint = hit.point;
                        hitSomething = true;

                        var targetPhys = hit.collider.GetComponent<PhysicalBehaviour>();
                        if (targetPhys != null)
                        {
                            targetPhys.Charge += lightningDamage * (chargePercent * 100);
                        }

                        var limbBehaviour = hit.collider.GetComponent<LimbBehaviour>();
                        if (limbBehaviour != null)
                        {
                            limbBehaviour.Health -= lightningDamage * (chargePercent * 100);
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

                    if (targetDestroyed)
                    {
                        currentPosition = endPoint + shootDirection * 0.01f;
                        remainingDistance -= hit.distance;
                        bounceCount++;
                    }
                    else if (hitSomething && UnityEngine.Random.value > 0.5f)
                    {
                        Vector3 reflection = Vector3.Reflect(shootDirection.normalized, hit.normal);

                        Vector3 randomOffset = new Vector3(
                            UnityEngine.Random.Range(-0.3f, 0.3f),
                            UnityEngine.Random.Range(-0.3f, 0.3f),
                            0
                        );

                        shootDirection = (reflection + randomOffset).normalized;
                        currentPosition = (Vector3)hit.point + shootDirection * 0.01f;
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
                lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
                lineRenderer.startColor = new Color(0.7f, 0.9f, 1f, 1f);
                lineRenderer.endColor = new Color(0.3f, 0.6f, 1f, 0.5f);

                float lineWidth = currentChargeSize * 1f;
                lineRenderer.startWidth = lineWidth * 0.1f;
                lineRenderer.endWidth = lineWidth;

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
                        lineRenderer.startColor = new Color(0.7f, 0.9f, 1f, alpha);
                        lineRenderer.endColor = new Color(0.3f, 0.6f, 1f, alpha * 0.5f);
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
                        lineRenderer.startColor = new Color(0.7f, 0.9f, 1f, alpha);
                        lineRenderer.endColor = new Color(0.3f, 0.6f, 1f, alpha * 0.5f);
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

    public class CustomBlackHoleBehaviour : MonoBehaviour
    {
        [Header("Игнорируемые объекты")]
        public Transform ignoreRoot;
        public GameObject ignoreGauntlet;

        [Header("Параметры черной дыры")]
        public float rotationSpeed = 25f;
        public float attractionForce = 150f;
        public float effectRange = 4f;
        public float deletionRange = 4f;

        private static readonly Collider2D[] buffer = new Collider2D[256];
        private int mask;
        private const float SHAKE_INTENSITY = 0.5f;
        private const float SHAKE_RANGE = 0.5f;

        private void Awake()
        {
            mask = Physics2D.GetLayerCollisionMask(gameObject.layer);
        }

        private void FixedUpdate()
        {
            ApplyBlackHoleEffect();
        }

        private void ApplyBlackHoleEffect()
        {
            Vector3 position = transform.position;
            int colliderCount = Physics2D.OverlapCircleNonAlloc(position, effectRange, buffer, mask);

            if (CameraShakeBehaviour.main != null)
            {
                CameraShakeBehaviour.main.Shake(SHAKE_INTENSITY, position, SHAKE_RANGE);
            }

            for (int i = 0; i < Mathf.Min(colliderCount, buffer.Length); i++)
            {
                Collider2D collider = buffer[i];

                if (!IsValidTarget(collider))
                    continue;

                ApplyGravitationalForce(collider, position);
                CheckForDeletion(collider, position);
            }
        }

        private bool IsValidTarget(Collider2D collider)
        {
            if (collider == null || collider.transform == transform || !collider.attachedRigidbody)
                return false;

            Transform root = collider.transform.root;
            return !((ignoreRoot != null && root == ignoreRoot) ||
                    (ignoreGauntlet != null && collider.transform == ignoreGauntlet.transform));
        }

        private void ApplyGravitationalForce(Collider2D collider, Vector3 blackHolePosition)
        {
            Vector3 direction = blackHolePosition - collider.transform.position;
            float distance = direction.magnitude;

            if (distance > 0.01f)
            {
                Vector3 normalizedDirection = direction / distance;
                float force = attractionForce * collider.attachedRigidbody.mass;
                collider.attachedRigidbody.AddForce(force * normalizedDirection);
            }
        }

        private void CheckForDeletion(Collider2D collider, Vector3 blackHolePosition)
        {
            float distance = Vector3.Distance(blackHolePosition, collider.transform.position);

            if (distance <= deletionRange && !collider.isTrigger)
            {
                if (Global.main?.PhysicalObjectsInWorldByTransform != null &&
                    Global.main.PhysicalObjectsInWorldByTransform.TryGetValue(collider.transform, out PhysicalBehaviour physicalBehaviour) &&
                    physicalBehaviour.Deletable)
                {
                    Destroy(collider.transform.root.gameObject);
                }
            }
        }
    }

    public class BlackHole : MonoBehaviour
    {
        [Header("Настройки префаба")]
        public static GameObject projectilePrefab;

        [Header("Позиция спавна")]
        public Vector2 spawnOffset = new Vector2(0f, -1f);

        [Header("Система маны")]
        [SerializeField] private float creationManaCost = 50f;
        [SerializeField] private float maintainManaCost = 5f;
        [SerializeField] private float growthManaCost = 10f;
        [SerializeField] private float manaTickInterval = 0.1f;

        private AudioSource audioSource;
        private Transform headTransform;
        private MageSystem mageSystem;

        private GameObject currentBlackHole;
        private bool isHolding = false;
        private float manaTickTimer = 0f;

        private void Awake()
        {
            InitializeAudioSource();
            FindMageSystem();
        }

        private void InitializeAudioSource()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
            audioSource.volume = 1.2f;
        }

        private void FindMageSystem()
        {
            headTransform = transform.root.Find("Head");
            if (headTransform == null)
            {
                GameObject headObject = GameObject.Find("Head");
                if (headObject != null)
                    headTransform = headObject.transform;
            }

            if (headTransform != null)
            {
                mageSystem = headTransform.GetComponent<MageSystem>();
                if (mageSystem == null)
                {
                    mageSystem = headTransform.gameObject.AddComponent<MageSystem>();
                    InitializeMageSystem();
                }
            }
        }

        private void InitializeMageSystem()
        {
            if (mageSystem != null)
            {
                mageSystem.initalmage = 2000f;
                mageSystem.mage = 2000f;
                mageSystem.mageplus = 10f;
            }
        }

        private void Update()
        {
            HandleInput();
            HandleManaConsumption();
        }

        private void HandleInput()
        {
            if (Input.GetKeyDown(KeyCode.H))
            {
                if (currentBlackHole == null)
                {
                    if (HasSufficientMana(creationManaCost))
                    {
                        SpawnBlackHole();
                        isHolding = true;
                    }
                }
                else
                {
                    DestroyBlackHole();
                    return;
                }
            }

            if (Input.GetKeyUp(KeyCode.H))
            {
                isHolding = false;
            }
        }

        private void HandleManaConsumption()
        {
            if (currentBlackHole == null) return;

            manaTickTimer += Time.deltaTime;
            if (manaTickTimer >= manaTickInterval)
            {
                manaTickTimer = 0f;

                float totalCost = maintainManaCost + (isHolding ? growthManaCost : 0f);

                if (!HasSufficientMana(totalCost))
                {
                    DestroyBlackHole();
                    return;
                }

                if (isHolding && currentBlackHole != null)
                {
                    GrowBlackHole();
                }
            }
        }

        private bool HasSufficientMana(float cost)
        {
            return mageSystem != null && mageSystem.minus(cost);
        }

        private void SpawnBlackHole()
        {
            if (projectilePrefab == null) return;

            Vector2 spawnPosition = transform.TransformPoint(spawnOffset);
            currentBlackHole = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);

            SetupBlackHoleCollider();
            AddVisualEffects();
            RemoveRigidbody();
            SetupHeldBlackHole();
        }

        private void SetupBlackHoleCollider()
        {
            var collider = currentBlackHole.AddComponent<CircleCollider2D>();
            collider.radius = 0.05f;
            collider.isTrigger = true;
            collider.gameObject.layer = LayerMask.NameToLayer("Objects");
        }

        private void AddVisualEffects()
        {
            try
            {
                var decimatorPrefab = ModAPI.FindSpawnable("Decimator")?.Prefab;
                var blackHolePrefab = decimatorPrefab?.GetComponent<DecimatorBehaviour>()?.BlackHole;

                if (blackHolePrefab != null)
                {
                    var lensing = blackHolePrefab.transform.Find("lensing");
                    if (lensing != null)
                    {
                        var visualEffect = Instantiate(lensing.gameObject, currentBlackHole.transform);
                        visualEffect.SetActive(true);
                        ApplyYellowTint(visualEffect);
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Не удалось загрузить визуальные эффекты: {e.Message}");
            }
        }

        private void ApplyYellowTint(GameObject visualEffect)
        {
            Color semiTransparentYellow = new Color(1f, 1f, 0f, 0.25f);

            foreach (var ps in visualEffect.GetComponentsInChildren<ParticleSystem>(true))
            {
                var main = ps.main;
                main.startColor = semiTransparentYellow;
            }

            foreach (var psr in visualEffect.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                if (psr.material != null)
                {
                    var material = psr.material;
                    material.color = semiTransparentYellow;

                    if (material.HasProperty("_Color"))
                        material.SetColor("_Color", semiTransparentYellow);
                    if (material.HasProperty("_TintColor"))
                        material.SetColor("_TintColor", semiTransparentYellow);
                }
            }
        }

        private void RemoveRigidbody()
        {
            var rigidbody = currentBlackHole.GetComponent<Rigidbody2D>();
            if (rigidbody != null)
            {
                DestroyImmediate(rigidbody);
            }
        }

        private void SetupHeldBlackHole()
        {
            var blackHoleComponent = currentBlackHole.AddComponent<HeldBlackHole>();
            blackHoleComponent.Initialize(transform, spawnOffset);

            var gauntlet = GetComponent<PhysicalBehaviour>();
            if (gauntlet != null)
            {
                blackHoleComponent.SetIgnoreObjects(gauntlet.transform.root, gauntlet.gameObject);
            }

            blackHoleComponent.SetHolding(true);
        }

        private void GrowBlackHole()
        {
            if (currentBlackHole != null)
            {
                var blackHoleComponent = currentBlackHole.GetComponent<HeldBlackHole>();
                blackHoleComponent?.Grow();
            }
        }

        private void DestroyBlackHole()
        {
            if (currentBlackHole != null)
            {
                Destroy(currentBlackHole);
                currentBlackHole = null;
            }
            isHolding = false;
        }
    }

    public class HeldBlackHole : MonoBehaviour
    {
        [Header("Параметры роста")]
        [SerializeField] private float growRate = 0.8f;
        [SerializeField] private float forceGrowRate = 15f;
        [SerializeField] private float rotationGrowRate = 10f;
        [SerializeField] private float rangeGrowRate = 3f;
        [SerializeField] private float offsetGrowRate = 0.5f;

        [Header("Начальные параметры")]
        [SerializeField] private float initialScale = 0.1f;
        [SerializeField] private float initialAttractionForce = 5f;
        [SerializeField] private float initialDeletionRange = 0.05f;
        [SerializeField] private float initialRotationSpeed = 25f;
        [SerializeField] private float initialEffectRange = 0.5f;

        private float currentScale;
        private float attractionForce;
        private float deletionRange;
        private float rotationSpeed;
        private float effectRange;

        private Transform holder;
        private Vector2 baseOffset;
        private Vector2 currentOffset;
        private bool isHolding = false;
        private bool isActive = true;

        private Transform ignoreRoot;
        private GameObject ignoreGauntlet;

        private static readonly Collider2D[] colliderBuffer = new Collider2D[64];

        public void Initialize(Transform holderTransform, Vector2 offset)
        {
            holder = holderTransform;
            baseOffset = offset;
            currentOffset = baseOffset;

            InitializeParameters();
            transform.localScale = Vector3.one * currentScale;
        }

        public void SetIgnoreObjects(Transform root, GameObject gauntlet)
        {
            ignoreRoot = root;
            ignoreGauntlet = gauntlet;
        }

        public void SetHolding(bool holding)
        {
            isHolding = holding;
        }

        private void InitializeParameters()
        {
            currentScale = initialScale;
            attractionForce = initialAttractionForce;
            deletionRange = initialDeletionRange;
            rotationSpeed = initialRotationSpeed;
            effectRange = initialEffectRange;
        }

        private void Update()
        {
            if (holder != null && isActive)
            {
                UpdatePosition();
                ApplyBlackHoleEffect();
            }
        }

        private void UpdatePosition()
        {
            Vector2 worldOffset = holder.TransformDirection(currentOffset);
            transform.position = holder.position + (Vector3)worldOffset;
        }

        public void Grow()
        {
            if (!isHolding) return;

            float deltaTime = Time.deltaTime;

            currentScale = Mathf.Min(currentScale + growRate * deltaTime, 5f);
            transform.localScale = Vector3.one * currentScale;

            attractionForce += forceGrowRate * deltaTime;
            rotationSpeed = Mathf.Min(rotationSpeed + rotationGrowRate * deltaTime, 200f);
            effectRange = Mathf.Min(effectRange + rangeGrowRate * deltaTime, 15f);
            deletionRange = Mathf.Min(deletionRange + (rangeGrowRate * 0.1f) * deltaTime, 2f);

            float offsetMagnitude = currentOffset.magnitude + offsetGrowRate * deltaTime;
            currentOffset = currentOffset.normalized * Mathf.Min(offsetMagnitude, 3f);
        }

        public void Release()
        {
            isHolding = false;
            StartCoroutine(DestroyAfterDelay(5f));
        }

        private void ApplyBlackHoleEffect()
        {
            Vector3 position = transform.position;
            int colliderCount = Physics2D.OverlapCircleNonAlloc(position, effectRange, colliderBuffer);

            for (int i = 0; i < colliderCount; i++)
            {
                Collider2D collider = colliderBuffer[i];

                if (!IsValidTarget(collider))
                    continue;

                ApplyAttraction(collider, position);
                CheckForDeletion(collider, position);
            }
        }

        private bool IsValidTarget(Collider2D collider)
        {
            if (collider == null || collider.transform == transform || !collider.attachedRigidbody)
                return false;

            Transform root = collider.transform.root;
            return !((ignoreRoot != null && root == ignoreRoot) ||
                    (ignoreGauntlet != null && collider.transform == ignoreGauntlet.transform));
        }

        private void ApplyAttraction(Collider2D collider, Vector3 blackHolePosition)
        {
            Vector2 direction = (blackHolePosition - collider.transform.position);
            float distance = direction.magnitude;

            if (distance > 0.1f)
            {
                float force = attractionForce * collider.attachedRigidbody.mass / (distance * distance);
                collider.attachedRigidbody.AddForce(direction.normalized * force);
            }
        }

        private void CheckForDeletion(Collider2D collider, Vector3 blackHolePosition)
        {
            float distance = Vector2.Distance(blackHolePosition, collider.transform.position);

            if (distance <= deletionRange && !collider.isTrigger)
            {
                if (Global.main?.PhysicalObjectsInWorldByTransform != null &&
                    Global.main.PhysicalObjectsInWorldByTransform.TryGetValue(collider.transform, out PhysicalBehaviour physicalBehaviour) &&
                    physicalBehaviour.Deletable)
                {
                    Destroy(collider.transform.root.gameObject);
                }
            }
        }

        private IEnumerator DestroyAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (gameObject != null)
            {
                Destroy(gameObject);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, effectRange);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, deletionRange);
        }
    }
    [System.Obsolete("Используйте HeldBlackHole вместо BlackHoleProjectile")]
    public class BlackHoleProjectile : MonoBehaviour
    {
        [Header("Параметры (устарело)")]
        public float AttractionForce = 45f;
        public float DeletionRange = 0.4f;
        public float RotationSpeed = 125f;
        public float EffectRange = 15f;

        [Header("Параметры роста")]
        public float growRate = 0.5f;
        public float forceGrowRate = 2f;
        public float rotationGrowRate = 2f;
        public float rangeGrowRate = 2f;

        [Header("Игнорируемые объекты")]
        public Transform ignoreRoot;
        public GameObject ignoreGauntlet;

        private bool growing = true;
        private AudioSource loopAudioSource;

        private void Start()
        {
            SetupAudio();
        }

        private void SetupAudio()
        {
            try
            {
                loopAudioSource = gameObject.AddComponent<AudioSource>();
                loopAudioSource.loop = true;
                loopAudioSource.playOnAwake = true;
                loopAudioSource.spatialBlend = 1f;
                loopAudioSource.volume = 1f;

                var decimatorAudio = ModAPI.FindSpawnable("Decimator")?.Prefab?.GetComponent<DecimatorBehaviour>()?.BlackHole?.GetComponent<AudioSource>();
                if (decimatorAudio?.clip != null)
                {
                    loopAudioSource.clip = decimatorAudio.clip;
                    loopAudioSource.Play();
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Не удалось настроить аудио: {e.Message}");
            }
        }

        private void Update()
        {
            if (growing)
            {
                float deltaTime = Time.deltaTime;
                transform.localScale += Vector3.one * growRate * deltaTime;
                AttractionForce += forceGrowRate * deltaTime;
                RotationSpeed += rotationGrowRate * deltaTime;
                EffectRange += rangeGrowRate * deltaTime;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!growing) return;

            growing = false;
            ConvertToStaticBlackHole();
        }

        private void ConvertToStaticBlackHole()
        {
            var blackHoleBehaviour = gameObject.AddComponent<CustomBlackHoleBehaviour>();
            blackHoleBehaviour.attractionForce = AttractionForce;
            blackHoleBehaviour.rotationSpeed = RotationSpeed;
            blackHoleBehaviour.effectRange = EffectRange;
            blackHoleBehaviour.ignoreRoot = ignoreRoot;
            blackHoleBehaviour.ignoreGauntlet = ignoreGauntlet;

            var particleSystem = GetComponent<ParticleSystem>();
            if (particleSystem != null)
            {
                StartCoroutine(CleanupParticles(particleSystem));
            }

            gameObject.AddComponent<FreezeBehaviour>();
        }

        private IEnumerator CleanupParticles(ParticleSystem particleSystem)
        {
            yield return new WaitForSeconds(3f);

            particleSystem.Stop();
            if (loopAudioSource != null)
            {
                loopAudioSource.Stop();
            }

            var blackHoleBehaviour = GetComponent<BlackHoleBehaviour>();
            if (blackHoleBehaviour != null)
            {
                Destroy(blackHoleBehaviour, 0.8f);
            }

            Destroy(gameObject, 2f);
        }
    }

    public class SlowTime : MonoBehaviour
    {
        [Header("Main Settings")]
        public float targetSlowFactor = 0.1f;
        public float speedBoostFactor = 10f;
        public float effectRadius = 99999999f;
        public float slowSmoothness = 0.05f;
        public Gradient timeDistortionColor;
        public GameObject timeDistortionEffect;

        [Header("Velocity Tracking")]
        public float velocityThreshold = 0.5f;

        private bool isTimeSlowed = false;
        private List<GameObject> activeEffects = new List<GameObject>();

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

        [Header("Smooth Effects Settings")]
        public float effectGrowDuration = 0.5f;
        public float effectFadeDuration = 1.0f;
        public float maxLightIntensity = 2.0f;
        public float maxWarpScale = 15f;

        private struct LimbStats
        {
            public float Health;
            public float InitialHealth;
            public float BreakingThreshold;
            public float BaseStrength;
            public float Vitality;
        }

        public void Use()
        {
            if (!isTimeSlowed)
            {
                ApplyTimeSlow();
                isTimeSlowed = true;
            }
            else
            {
                ApplySpeedBoost();
                isTimeSlowed = false;
            }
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
                if (rb != null && !col.GetComponent<SlowIgnore>() && rb.bodyType == RigidbodyType2D.Dynamic)
                {
                    affectedRigidbodies.Add(rb);
                    storedVelocities[rb] = rb.velocity;
                    storedAngularVelocities[rb] = rb.angularVelocity;
                    rb.velocity *= targetSlowFactor;
                    rb.angularVelocity *= targetSlowFactor;
                }

                PhysicalBehaviour pb = col.GetComponent<PhysicalBehaviour>();
                if (pb != null && !col.GetComponent<SlowIgnore>())
                {
                    originalGravityScales[pb] = pb.rigidbody.gravityScale;
                    pb.rigidbody.gravityScale *= targetSlowFactor;
                }

                if (targetSlowFactor > 0f)
                {
                    LimbBehaviour limb = col.GetComponent<LimbBehaviour>();
                    if (limb != null && !col.GetComponent<SlowIgnore>() && !originalLimbStats.ContainsKey(limb))
                    {
                        originalLimbStats[limb] = new LimbStats
                        {
                            Health = limb.Health,
                            InitialHealth = limb.InitialHealth,
                            BreakingThreshold = limb.BreakingThreshold,
                            BaseStrength = limb.BaseStrength,
                            Vitality = limb.Vitality
                        };

                        limb.Health *= targetSlowFactor;
                        limb.InitialHealth *= targetSlowFactor;
                        limb.BreakingThreshold *= targetSlowFactor;
                        limb.BaseStrength *= targetSlowFactor;
                    }
                }
                else
                {
                    LimbBehaviour limb = col.GetComponent<LimbBehaviour>();
                    if (limb != null && !col.GetComponent<SlowIgnore>() && !originalLimbStats.ContainsKey(limb))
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
            foreach (var rb in affectedRigidbodies)
            {
                if (rb != null)
                {
                    rb.velocity *= speedBoostFactor;
                    rb.angularVelocity *= speedBoostFactor;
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
                    kvp.Key.rigidbody.gravityScale = 1f;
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
                if (rb != null && !col.GetComponent<SlowIgnore>() && rb.bodyType == RigidbodyType2D.Dynamic && !affectedRigidbodies.Contains(rb))
                {
                    affectedRigidbodies.Add(rb);
                    storedVelocities[rb] = rb.velocity;
                    storedAngularVelocities[rb] = rb.angularVelocity;
                    rb.velocity *= targetSlowFactor;
                    rb.angularVelocity *= targetSlowFactor;
                }

                PhysicalBehaviour pb = col.GetComponent<PhysicalBehaviour>();
                if (pb != null && !col.GetComponent<SlowIgnore>() && !originalGravityScales.ContainsKey(pb))
                {
                    originalGravityScales[pb] = pb.rigidbody.gravityScale;
                    pb.rigidbody.gravityScale *= targetSlowFactor;
                }

                if (targetSlowFactor > 0f)
                {
                    LimbBehaviour limb = col.GetComponent<LimbBehaviour>();
                    if (limb != null && !col.GetComponent<SlowIgnore>() && !originalLimbStats.ContainsKey(limb))
                    {
                        originalLimbStats[limb] = new LimbStats
                        {
                            Health = limb.Health,
                            InitialHealth = limb.InitialHealth,
                            BreakingThreshold = limb.BreakingThreshold,
                            BaseStrength = limb.BaseStrength,
                            Vitality = limb.Vitality
                        };

                        limb.Health *= targetSlowFactor;
                        limb.InitialHealth *= targetSlowFactor;
                        limb.BreakingThreshold *= targetSlowFactor;
                        limb.BaseStrength *= targetSlowFactor;
                    }
                }
                else
                {
                    LimbBehaviour limb = col.GetComponent<LimbBehaviour>();
                    if (limb != null && !col.GetComponent<SlowIgnore>() && !originalLimbStats.ContainsKey(limb))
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

    public class SlowIgnore : MonoBehaviour { }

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

            if (limb.IsConsideredAlive && Input.GetKey(KeyCode.F) &&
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

            GameObject effect = Instantiate(Mod.hitEffectpr, collision.GetContact(0).point, Quaternion.identity);
            effect.transform.localScale = Vector3.one;

            if (other.TryGetComponent(out DestroyableBehaviour d)) d.Break();
            if (CameraShakeBehaviour.main) CameraShakeBehaviour.main.Shake(rb.velocity.magnitude * 0.4f, transform.position);

            Destroy(gameObject);
        }
    }

    public class SoftKatana : MonoBehaviour, Messages.IOnBeforeSerialise, Messages.IOnAfterDeserialise
    {
        public PhysicalBehaviour PhysicalBehaviour;
        public Collider2D MainCollider;
        public Collider2D BladeCollider;
        public float minimumVelocity = 1f;
        public float softnes = 20f;
        public LineSegment LocalBladeLine;
        public LayerMask LayerMask = 10752;
        public bool slicing = true;

        public float slicingChance = 2.5f;
        public float damageMultiplier = 5f;

        private readonly Collider2D[] buffer = new Collider2D[16];
        private static readonly RaycastHit2D[] rayBuffer = new RaycastHit2D[16];
        private readonly Dictionary<PhysicalBehaviour, SoftConnection> softConnections = new Dictionary<PhysicalBehaviour, SoftConnection>();
        public Guid[] SerialisableVictims = new Guid[0];

        private void Start()
        {
            PhysicalBehaviour = GetComponent<PhysicalBehaviour>();
            BladeCollider = GetComponent<PolygonCollider2D>();
        }

        private void FixedUpdate()
        {
            this.ProcessSoftConnections(true, softnes);
        }

        private void ProcessSoftConnections(bool shouldCut = true, float connectionStrength = 0.5f)
        {
            int num = this.BladeCollider.OverlapCollider(new ContactFilter2D
            {
                layerMask = this.LayerMask,
                useLayerMask = true
            }, this.buffer);

            foreach (KeyValuePair<PhysicalBehaviour, SoftConnection> kvp in this.softConnections)
            {
                kvp.Value.shouldBeDeleted = true;
            }

            float num2 = this.PhysicalBehaviour.Charge * 0.1f;
            float num3 = Time.fixedDeltaTime * 0.02f;
            bool flag = false;

            for (int i = 0; i < num; i++)
            {
                Collider2D collider2D = buffer[i];
                if (collider2D.transform.root == transform.root) continue;

                if (Global.main.PhysicalObjectsInWorldByTransform.TryGetValue(collider2D.transform, out PhysicalBehaviour otherPhys))
                {
                    if (this.softConnections.TryGetValue(otherPhys, out SoftConnection softConnection))
                    {
                        softConnection.shouldBeDeleted = (!softConnection.coll || !softConnection.joint || !softConnection.phys);
                        if (!softConnection.shouldBeDeleted)
                        {
                            flag = true;
                            Vector3 position = this.GetHitPoint(collider2D);
                            softConnection.joint.anchor = softConnection.phys.transform.InverseTransformPoint(position);
                            softConnection.joint.maxForce = connectionStrength;
                            softConnection.joint.maxTorque = connectionStrength;
                        }
                    }
                    else if (shouldCut && !Physics2D.GetIgnoreCollision(collider2D, this.MainCollider))
                    {
                        this.SoftConnect(otherPhys, collider2D, connectionStrength);
                    }
                }
            }

            while (true)
            {
                KeyValuePair<PhysicalBehaviour, SoftConnection>? toRemove = null;
                foreach (var kv in this.softConnections)
                {
                    if (kv.Value.shouldBeDeleted)
                    {
                        toRemove = kv;
                        if (kv.Value.coll)
                        {
                            IgnoreCollisionStackController.RequestDontIgnoreCollision(kv.Value.coll, this.BladeCollider);
                            break;
                        }
                        break;
                    }
                }

                if (toRemove == null) break;

                var entry = toRemove.Value;
                if (entry.Value.joint)
                {
                    UnityEngine.Object.Destroy(entry.Value.joint);
                }

                this.softConnections.Remove(entry.Key);
            }
        }

        private void OnDestroy()
        {
            foreach (var kvp in this.softConnections)
            {
                IgnoreCollisionStackController.RequestDontIgnoreCollision(kvp.Value.coll, this.BladeCollider);
                UnityEngine.Object.Destroy(kvp.Value.joint);
            }
        }

        private Vector2 GetHitPoint(Collider2D coll)
        {
            Vector3 a = transform.TransformPoint(this.LocalBladeLine.A);
            Vector3 b = transform.TransformPoint(this.LocalBladeLine.B);
            Vector3 v = b - a;
            int hits = Physics2D.CircleCastNonAlloc(a, 0.05f, v, SoftKatana.rayBuffer, v.magnitude);
            for (int i = 0; i < hits; i++)
            {
                if (SoftKatana.rayBuffer[i].collider == coll)
                {
                    return SoftKatana.rayBuffer[i].point;
                }
            }

            Vector2 position = coll.ClosestPoint(transform.position);
            return this.BladeCollider.ClosestPoint(position);
        }

        public void OnBeforeSerialise()
        {
            this.SerialisableVictims = this.softConnections
                .Where(p => !p.Value.shouldBeDeleted && p.Value.phys && p.Value.joint && p.Value.coll)
                .Select(p =>
                {
                    try
                    {
                        return p.Value.phys.GetComponent<SerialisableIdentity>().UniqueIdentity;
                    }
                    catch
                    {
                        Debug.LogWarning("SoftKatana victim missing SerialisableIdentity");
                        return default(Guid);
                    }
                }).ToArray();
        }

        public void OnAfterDeserialise(List<GameObject> gameobjects)
        {
            var ids = gameobjects.SelectMany(c => c.GetComponentsInChildren<SerialisableIdentity>());
            for (int i = 0; i < this.SerialisableVictims.Length; i++)
            {
                var id = this.SerialisableVictims[i];
                var match = ids.FirstOrDefault(s => s.UniqueIdentity == id);
                if (match != null && match.TryGetComponent(out PhysicalBehaviour phys))
                {
                    this.SoftConnect(phys, phys.GetComponent<Collider2D>(), 0.5f);
                }
                else
                {
                    Debug.LogWarning($"SoftKatana: Failed to reconnect victim {id}");
                }
            }
        }

        private void SoftConnect(PhysicalBehaviour otherPhys, Collider2D coll, float connectionStrength)
        {
            if (!otherPhys || !coll) return;

            Vector2 hitPoint = this.GetHitPoint(coll);
            ContactPoint2D[] contacts = new ContactPoint2D[10];
            int numContacts = coll.GetContacts(contacts);

            float actualConnectionStrength = connectionStrength;

            var joint = otherPhys.gameObject.AddComponent<FrictionJoint2D>();
            joint.autoConfigureConnectedAnchor = true;
            joint.enableCollision = true;
            joint.maxForce = actualConnectionStrength;
            joint.maxTorque = actualConnectionStrength;
            joint.connectedBody = this.PhysicalBehaviour.rigidbody;
            joint.anchor = otherPhys.transform.InverseTransformPoint(hitPoint);

            LimbBehaviour limb = otherPhys.GetComponent<LimbBehaviour>();

            otherPhys.BroadcastMessage("Stabbed", SendMessageOptions.DontRequireReceiver);
            otherPhys.BroadcastMessage("Shot", new Shot((transform.position - otherPhys.transform.position).normalized, hitPoint, 50f), SendMessageOptions.DontRequireReceiver);

            if (UnityEngine.Random.value >= slicingChance && !limb.ImmuneToDamage)
            {
                otherPhys.BroadcastMessage("Slice", SendMessageOptions.DontRequireReceiver);
            }

            IgnoreCollisionStackController.RequestIgnoreCollision(coll, this.BladeCollider);
            this.softConnections.Add(otherPhys, new SoftConnection(joint, otherPhys, coll));
        }
    }

    public class SoftConnection
    {
        public FrictionJoint2D joint;
        public PhysicalBehaviour phys;
        public Collider2D coll;
        public bool shouldBeDeleted;

        public SoftConnection(FrictionJoint2D joint, PhysicalBehaviour phys, Collider2D coll)
        {
            this.joint = joint;
            this.phys = phys;
            this.coll = coll;
            this.shouldBeDeleted = false;
        }
    }

    public class Transformation : MonoBehaviour
{
    private bool isTransformed = false;
    private bool isTransforming = false;
    private PersonBehaviour person;
    private Transform head;
    private MageSystem mageSystem;
    private float transformationDuration = 2.0f;
    private Vector3 originalScale;
    private Vector3 tigerScale = new Vector3(1.5f, 1.5f, 1.5f);
    private float originalStrength;
    private float originalVitality;
    private float originalHealth;
    private float originalBreakingThreshold;
    private float originaldamageMultiplier;
    private float originalMass;
    public static List<Sprite> originalSkin = new List<Sprite>();
    public static List<Sprite> tigerSkin = new List<Sprite>();
    bool hasPlayedSound = false;
    private void Start()
    {
        head = transform.root.transform.Find("Head");
        if (head == null)
        {
            GameObject headObject = GameObject.Find("Head");
            if (headObject != null)
            {
                head = headObject.transform;
            }
        }
        if (head != null)
        {
            mageSystem = head.GetComponent<MageSystem>();
            if (mageSystem == null)
            {
                mageSystem = head.gameObject.AddComponent<MageSystem>();
                mageSystem.initalmage = 2000f;
                mageSystem.mage = 2000f;
                mageSystem.mageplus = 10f;
            }
        }
        person = transform.root.GetComponent<PersonBehaviour>();
        originalScale = transform.root.localScale;
        if (person?.Limbs?.Length > 0)
        {
            var limb = person.Limbs[0];
            originalStrength = limb.BaseStrength;
            originalVitality = limb.Vitality;
            originalHealth = limb.InitialHealth;
            originalBreakingThreshold = limb.BreakingThreshold;
            if (limb.GetComponent<GripBehaviour>() != null)
            {
                var Smash = limb.gameObject.GetComponent<PowerfulHandSmash>();
                originaldamageMultiplier = Smash.damageMultiplier;
            }
            var phys = limb.GetComponent<PhysicalBehaviour>();
            if (phys != null)
            {
                originalMass = phys.InitialMass;
            }
        }
    }
    void Update()
    {
        bool isActivationKeyPressed = InputSystem.Down("chestnutspecialactivation") && 
                                        SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>());
                                
        if (isActivationKeyPressed && !hasPlayedSound)
        {
            ToggleTransformation();
        }
        if (!isActivationKeyPressed)
        {
            hasPlayedSound = false;
        }
    }
    private void ToggleTransformation()
    {
        if (isTransforming) return;

        StopAllCoroutines();

        if (isTransformed)
        {
            if (mageSystem.minus(250f))
            {
                StartCoroutine(RevertToHuman());
            }
        }
        else
        {
            if (mageSystem.minus(250f))
            {
                StartCoroutine(TransformToTiger());
            }
        }
    }
    private IEnumerator TransformToTiger()
    {
        isTransforming = true;
        
        head.gameObject.AddComponent<Hair>();

        chestnut.FadeCustomSkin(person, tigerSkin, false, true, transformationDuration);
        yield return StartCoroutine(Shrinking(person.transform, tigerScale, transformationDuration));
        
        UpdateLimbsStats(tigerMode: true);
        
        isTransformed = true;
        isTransforming = false;
    }

    private IEnumerator RevertToHuman()
    {
        isTransforming = true;

        Destroy(head.gameObject.GetComponent<Hair>());

        chestnut.FadeCustomSkin(person, originalSkin, false, true, transformationDuration);
        yield return StartCoroutine(Shrinking(person.transform, new Vector3(1f, 1f, 1f), transformationDuration));
        
        UpdateLimbsStats(tigerMode: false);
        
        isTransformed = false;
        isTransforming = false;
    }

    private void UpdateLimbsStats(bool tigerMode)
    {
        if (person.Limbs == null) return;

        foreach (var limb in person.Limbs)
        {
            if (limb == null) continue;
            
            if (tigerMode)
            {
                limb.BaseStrength = originalStrength * 1.5f;
                limb.Vitality = originalVitality * 1.5f;
                limb.InitialHealth = originalHealth * 2f;
                limb.Health = limb.InitialHealth;
                limb.BreakingThreshold = originalBreakingThreshold * 2f;

                if (limb.GetComponent<GripBehaviour>() != null)
                {
                    var Smash = limb.gameObject.GetComponent<PowerfulHandSmash>();
                    Smash.damageMultiplier *= 1.25f;
                }
            }
            else
            {
                limb.BaseStrength = originalStrength;
                limb.Vitality = originalVitality;
                limb.InitialHealth = originalHealth;
                limb.Health = limb.InitialHealth;
                limb.BreakingThreshold = originalBreakingThreshold;

                if (limb.GetComponent<GripBehaviour>() != null)
                {
                    var Smash = limb.gameObject.GetComponent<PowerfulHandSmash>();
                    Smash.damageMultiplier /= 1.25f;
                }
            }
            
            var phys = limb.GetComponent<PhysicalBehaviour>();
            if (phys != null)
            {
                phys.InitialMass = tigerMode ? originalMass * 1.5f : originalMass;
                phys.TrueInitialMass = phys.InitialMass;
                phys.rigidbody.mass = phys.InitialMass;
            }
        }
    }
    public IEnumerator Shrinking(Transform targetObject, Vector3 newSize, float changeDuration)
    {
        if (targetObject == null) yield break;
        
        var personBehaviour = targetObject.GetComponent<PersonBehaviour>();
        if (personBehaviour == null || personBehaviour.Limbs == null) yield break;

        var limbs = personBehaviour.Limbs.Where(l => l != null).ToArray();
        if (limbs.Length == 0) yield break;

        Vector3[] initialSizes = limbs.Select(limb => limb.transform.localScale).ToArray();

        foreach (var limb in limbs)
        {
            var joint = limb.GetComponent<HingeJoint2D>();
            if (joint != null)
            {
                joint.autoConfigureConnectedAnchor = false;
            }
        }

        float elapsedTime = 0f;

        while (elapsedTime < changeDuration)
        {
            float t = Mathf.Clamp01(elapsedTime / changeDuration);

            for (int i = 0; i < limbs.Length; i++)
            {
                if (limbs[i] != null)
                {
                    limbs[i].transform.localScale = Vector3.Lerp(initialSizes[i], newSize, t);
                }
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < limbs.Length; i++)
        {
            if (limbs[i] != null)
            {
                limbs[i].transform.localScale = newSize;
            }
        }
    }
}

public class Hair : MonoBehaviour
{
    public static GameObject FirePrefab;
    private ParticleSystem PS;

    void Start()
    {
        var Particles5 = GameObject.Instantiate(FirePrefab, transform.position, Quaternion.identity, transform);

        PS = Particles5.GetComponent<ParticleSystem>();
        ParticleSystemRenderer PSR = Particles5.GetComponent<ParticleSystemRenderer>();
        PSR.transform.Find("Sparkles").gameObject.SetActive(false);
        PSR.transform.Find("Glow").gameObject.SetActive(false);

        foreach (var psr in Particles5.GetComponentsInChildren<ParticleSystemRenderer>()) 
        {
            psr.sortingOrder = PSR.sortingOrder;
            psr.sortingLayerName = PSR.sortingLayerName;
            psr.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            psr.transform.localPosition = Vector3.zero;
        }

        var renderer = Particles5.GetComponent<ParticleSystem>().GetComponent<Renderer>();
        renderer.sortingLayerName = "Background";
        renderer.sortingOrder -= 1;

        Particles5.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

        PS.Play();
    }

    void OnDestroy()
    {
        PS.Stop();
    }
}

public class YoonhoBaekTransformation : MonoBehaviour
{
    private bool isTransformed = false;
    private bool isTransforming = false;
    private PersonBehaviour person;
    private Transform head;
    private MageSystem mageSystem;
    private float transformationDuration = 2.0f;
    private Vector3 originalScale;
    private Vector3 tigerScale = new Vector3(1.15f, 1.15f, 1.15f);
    private float originalStrength;
    private float originalVitality;
    private float originalHealth;
    private float originalBreakingThreshold;
    private float originaldamageMultiplier;
    private float originalMass;
    public static List<Sprite> originalSkin = new List<Sprite>();
    public static List<Sprite> tigerSkin = new List<Sprite>();
    bool hasPlayedSound = false;
    private void Start()
    {
        head = transform.root.transform.Find("Head");
        if (head == null)
        {
            GameObject headObject = GameObject.Find("Head");
            if (headObject != null)
            {
                head = headObject.transform;
            }
        }
        if (head != null)
        {
            mageSystem = head.GetComponent<MageSystem>();
            if (mageSystem == null)
            {
                mageSystem = head.gameObject.AddComponent<MageSystem>();
                mageSystem.initalmage = 2000f;
                mageSystem.mage = 2000f;
                mageSystem.mageplus = 10f;
            }
        }
        person = transform.root.GetComponent<PersonBehaviour>();
        originalScale = transform.root.localScale;
        if (person?.Limbs?.Length > 0)
        {
            var limb = person.Limbs[0];
            originalStrength = limb.BaseStrength;
            originalVitality = limb.Vitality;
            originalHealth = limb.InitialHealth;
            originalBreakingThreshold = limb.BreakingThreshold;
            if (limb.GetComponent<GripBehaviour>() != null)
            {
                var Smash = limb.gameObject.GetComponent<PowerfulHandSmash>();
                originaldamageMultiplier = Smash.damageMultiplier;
            }
            var phys = limb.GetComponent<PhysicalBehaviour>();
            if (phys != null)
            {
                originalMass = phys.InitialMass;
            }
        }
    }
    void Update()
    {
        bool isActivationKeyPressed = InputSystem.Down("chestnutspecialactivation") && 
                                        SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>());
                                
        if (isActivationKeyPressed && !hasPlayedSound)
        {
            ToggleTransformation();
        }
        if (!isActivationKeyPressed)
        {
            hasPlayedSound = false;
        }
    }
    private void ToggleTransformation()
    {
        if (isTransforming) return;

        StopAllCoroutines();

        if (isTransformed)
        {
            if (mageSystem.minus(100f))
            {
                StartCoroutine(RevertToHuman());
            }
        }
        else
        {
            if (mageSystem.minus(100f))
            {
                StartCoroutine(TransformToTiger());
            }
        }
    }

    private IEnumerator TransformToTiger()
    {
        isTransforming = true;
        
        chestnut.FadeCustomSkin(person, tigerSkin, false, true, transformationDuration);
        yield return StartCoroutine(Shrinking(person.transform, tigerScale, transformationDuration));
        
        UpdateLimbsStats(tigerMode: true);
        
        isTransformed = true;
        isTransforming = false;
    }

    private IEnumerator RevertToHuman()
    {
        isTransforming = true;
        
        chestnut.FadeCustomSkin(person, originalSkin, false, true, transformationDuration);
        yield return StartCoroutine(Shrinking(person.transform, new Vector3(1f, 1f, 1f), transformationDuration));
        
        UpdateLimbsStats(tigerMode: false);
        
        isTransformed = false;
        isTransforming = false;
    }

    private void UpdateLimbsStats(bool tigerMode)
    {
        if (person.Limbs == null) return;

        foreach (var limb in person.Limbs)
        {
            if (limb == null) continue;
            
            if (tigerMode)
            {
                limb.BaseStrength = originalStrength * 2f;
                limb.Vitality = originalVitality * 2f;
                limb.InitialHealth = originalHealth * 2f;
                limb.Health = limb.InitialHealth;
                limb.BreakingThreshold = originalBreakingThreshold * 2f;

                if (limb.GetComponent<GripBehaviour>() != null)
                {
                    var Smash = limb.gameObject.GetComponent<PowerfulHandSmash>();
                    Smash.damageMultiplier *= 2f;
                }
            }
            else
            {
                limb.BaseStrength = originalStrength;
                limb.Vitality = originalVitality;
                limb.InitialHealth = originalHealth;
                limb.Health = limb.InitialHealth;
                limb.BreakingThreshold = originalBreakingThreshold;

                if (limb.GetComponent<GripBehaviour>() != null)
                {
                    var Smash = limb.gameObject.GetComponent<PowerfulHandSmash>();
                    Smash.damageMultiplier /= 2f;
                }
            }
            
            var phys = limb.GetComponent<PhysicalBehaviour>();
            if (phys != null)
            {
                phys.InitialMass = tigerMode ? originalMass * 2f : originalMass;
                phys.TrueInitialMass = phys.InitialMass;
                phys.rigidbody.mass = phys.InitialMass;
            }
        }
    }
    public IEnumerator Shrinking(Transform targetObject, Vector3 newSize, float changeDuration)
    {
        if (targetObject == null) yield break;
        
        var personBehaviour = targetObject.GetComponent<PersonBehaviour>();
        if (personBehaviour == null || personBehaviour.Limbs == null) yield break;

        var limbs = personBehaviour.Limbs.Where(l => l != null).ToArray();
        if (limbs.Length == 0) yield break;

        Vector3[] initialSizes = limbs.Select(limb => limb.transform.localScale).ToArray();

        foreach (var limb in limbs)
        {
            var joint = limb.GetComponent<HingeJoint2D>();
            if (joint != null)
            {
                joint.autoConfigureConnectedAnchor = false;
            }
        }

        float elapsedTime = 0f;

        while (elapsedTime < changeDuration)
        {
            float t = Mathf.Clamp01(elapsedTime / changeDuration);

            for (int i = 0; i < limbs.Length; i++)
            {
                if (limbs[i] != null)
                {
                    limbs[i].transform.localScale = Vector3.Lerp(initialSizes[i], newSize, t);
                }
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < limbs.Length; i++)
        {
            if (limbs[i] != null)
            {
                limbs[i].transform.localScale = newSize;
            }
        }
    }
}
public class ChoiArmPowers : MonoBehaviour 
{
    public int movetypelol = 2;
    public ContextMenuButton headabilitybuttonthingloliloveyoukaz;

    public static GameObject FlamethrowerPrefab;
    public static GameObject FireSpearPrefab;

    public ParticleSystem flamethrowerparticles;

    private Transform head;
    private MageSystem mageSystem;
    private bool isFlamethrowerActive = false;

    [SerializeField] private float flamethrowerManaCostPerTick = 20f;
    [SerializeField] private float fireballInitialManaCost = 200f;
    [SerializeField] private float fireballManaCostPerTick = 20f;
    [SerializeField] private float fireSpearManaCost = 300f;
    private float manaTickTimer = 0f;
    private float manaTickInterval = 0.1f;

    void Start() 
    {
        head = transform.root.transform.Find("Head");
        if (head == null)
        {
            GameObject headObject = GameObject.Find("Head");
            if (headObject != null)
            {
                head = headObject.transform;
            }
        }

        if (head != null)
        {
            mageSystem = head.GetComponent<MageSystem>();
            if (mageSystem == null)
            {
                mageSystem = head.gameObject.AddComponent<MageSystem>();
                mageSystem.initalmage = 2000f;
                mageSystem.mage = 2000f;
                mageSystem.mageplus = 10f;
            }
        }

        var Particles5 = GameObject.Instantiate(FlamethrowerPrefab, transform.position, Quaternion.identity, transform);

        ParticleSystem PS = Particles5.GetComponent<ParticleSystem>();
        ParticleSystemRenderer PSR = Particles5.GetComponent<ParticleSystemRenderer>();

        PSR.sortingOrder = GetComponent<SkinMaterialHandler>().renderer.sortingOrder + 1;
        PSR.sortingLayerName = "Decals";
        foreach (var psr in Particles5.GetComponentsInChildren<ParticleSystemRenderer>()) 
        {
            psr.sortingOrder = PSR.sortingOrder;
            psr.sortingLayerName = PSR.sortingLayerName;
            psr.transform.localRotation = Quaternion.identity;
            psr.transform.localPosition = Vector3.zero;
        }

        Particles5.transform.localPosition = new Vector3(0f, -0.4f, 0f);
        Particles5.transform.localRotation = Quaternion.identity;
        Particles5.transform.localRotation = Quaternion.Euler(90f, 90f, 140f);
        PSR.transform.Find("ex").GetComponent<ParticleSystem>().playOnAwake = false;
        foreach (var ps in Particles5.GetComponentsInChildren<ParticleSystem>())
        {
            ps.simulationSpace = ParticleSystemSimulationSpace.World;
        }

        var subEmitters = PS.subEmitters;
        for (int i = 0; i < subEmitters.subEmittersCount; i++) {
            subEmitters.RemoveSubEmitter(i);
        }

        subEmitters.AddSubEmitter(
            PSR.transform.Find("ex").GetComponent<ParticleSystem>(),
            ParticleSystemSubEmitterType.Collision,
            ParticleSystemSubEmitterProperties.InheritColor | ParticleSystemSubEmitterProperties.InheritSize
        );

        subEmitters.AddSubEmitter(
            PSR.transform.Find("ex/Smoke (1)").GetComponent<ParticleSystem>(),
            ParticleSystemSubEmitterType.Collision,
            ParticleSystemSubEmitterProperties.InheritSize
        );

        subEmitters.AddSubEmitter(
            PSR.transform.Find("ex/Sparks").GetComponent<ParticleSystem>(),
            ParticleSystemSubEmitterType.Collision,
            ParticleSystemSubEmitterProperties.InheritSize
        );

        subEmitters.AddSubEmitter(
            PSR.transform.Find("ex/Glow").GetComponent<ParticleSystem>(),
            ParticleSystemSubEmitterType.Collision,
            ParticleSystemSubEmitterProperties.InheritColor | ParticleSystemSubEmitterProperties.InheritSize
        );

        flamethrowerparticles = PS;

        flamethrowerparticles.gameObject.AddComponent<FireEffect>();
        var collisionModule = flamethrowerparticles.collision;
        collisionModule.sendCollisionMessages = true;

        if (Mathf.Sign(transform.root.localScale.x)==-1)
        {
            flamethrowerparticles.transform.localScale = new Vector3(-1f,1f,1f);
            flamethrowerparticles.transform.Rotate(0,0,180);
        }

        headabilitybuttonthingloliloveyoukaz = new ContextMenuButton("movetype", "Change Arm Ability", "Change Arm Ability", delegate 
        {
            DialogBox dialog = (DialogBox)null;
            dialog = DialogBoxManager.TextEntry("Switch the type of power you want to use.", "",
            new DialogButton("Flame Stream", true, new UnityAction[1] 
            {
                (UnityAction)(() => 
                {
                    movetypelol = 1;
                })
            }),
            new DialogButton("Fireball", true, new UnityAction[1] 
            {
                (UnityAction)(() => 
                {
                    movetypelol = 2;
                })
            }),
            new DialogButton("Fire Spear", true, new UnityAction[1] 
            {
                (UnityAction)(() => 
                {
                    movetypelol = 3;
                })
            }),
            new DialogButton("None", true, new UnityAction[1] 
            {
                (UnityAction)(() => 
                {
                    movetypelol = 0;
                })
            }));
            dialog.ShowTextBox = false;
        });

        var PB = gameObject.GetComponent<PhysicalBehaviour>();
        PB.ContextMenuOptions.Buttons.Add(headabilitybuttonthingloliloveyoukaz);
    }

    void Update() 
    {
        bool isActivationKeyHeld = InputSystem.Held("chestnutspecialactivation") && 
                                  SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>());
        bool isActivationKeyPressed = InputSystem.Down("chestnutspecialactivation") && 
                                      SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>());
        
        manaTickTimer += Time.deltaTime;
        bool shouldConsumeMana = manaTickTimer >= manaTickInterval;
        
        if (isActivationKeyHeld) 
        {
            switch (movetypelol)
            {
                case 1:
                    HandleFlamethrower(shouldConsumeMana);
                    break;
                    
                case 2:
                    HandleFireball(shouldConsumeMana);
                    break;

                case 3:
                    if (isActivationKeyPressed)
                    {
                        HandleFireSpear();
                    }
                    break;
                    
                default:
                    StopFlamethrower();
                    break;
            }
        } 
        else 
        {
            StopFlamethrower();
            
            if (movetypelol == 2 && fireballInstance != null) 
            {
                ShootFireball();
            }
        }
        
        if (shouldConsumeMana)
        {
            manaTickTimer = 0f;
        }
    }

    private void HandleFireSpear()
    {
        if (mageSystem.minus(fireSpearManaCost))
        {
            ShootFireSpear();
        }
    }

    private void ShootFireSpear()
    {
        var spear = Instantiate(FireSpearPrefab, transform.position, Quaternion.identity);

        var rb = spear.AddComponent<Rigidbody2D>();

        var fireSpearBehaviour = spear.AddComponent<FireSpearBehaviour>();

        var collider = spear.GetComponent<Collider2D>();
        if (collider == null)
        {
            collider = spear.AddComponent<Collider2D>();
            
        }
        collider.gameObject.layer = LayerMask.NameToLayer("Objects");
        foreach (var col in transform.root.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(collider, col);
        }
        spear.AddComponent<PhysicalBehaviour>();
        var spearProperties = ModAPI.FindSpawnable("Crystal")?.Prefab.GetComponent<PhysicalBehaviour>()?.Properties;
        if (spearProperties != null)
        {
            spear.GetComponent<PhysicalBehaviour>().Properties = spearProperties;
        }
        spear.transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z - 180);

         rb.AddForce(transform.TransformDirection(-Vector2.up) * 50f, ForceMode2D.Impulse);
    }

    private void HandleFlamethrower(bool shouldConsumeMana)
    {
        if (shouldConsumeMana)
        {
            if (mageSystem.minus(flamethrowerManaCostPerTick))
            {
                if (!isFlamethrowerActive)
                {
                    flamethrowerparticles.Play();
                    isFlamethrowerActive = true;
                }
            }
            else
            {
                StopFlamethrower();
            }
        }
        else if (!isFlamethrowerActive && CanAfford(flamethrowerManaCostPerTick))
        {
            flamethrowerparticles.Play();
            isFlamethrowerActive = true;
        }
    }
    
    private void StopFlamethrower()
    {
        if (isFlamethrowerActive)
        {
            flamethrowerparticles.Stop();
            isFlamethrowerActive = false;
        }
    }

    private void HandleFireball(bool shouldConsumeMana)
    {
        if (fireballInstance == null)
        {
            if (mageSystem.minus(fireballInitialManaCost))
            {
                CreateFireballInstance();
            }
        }
        else if (shouldConsumeMana)
        {
            if (mageSystem.minus(fireballManaCostPerTick))
            {
                GrowFireball();
            }
            else
            {
                ShootFireball();
            }
        }
        else
        {
            GrowFireball();
        }
    }
    
    private void CreateFireballInstance()
    {
        fireballInstance = Instantiate(FireballHandPrefab, transform.position, Quaternion.identity, transform);
        fireballInstance.GetComponent<ParticleSystemRenderer>().sortingOrder = GetComponent<SkinMaterialHandler>().renderer.sortingOrder + 1;
        fireballInstance.GetComponent<ParticleSystemRenderer>().sortingLayerName = "Decals";
        fireballInstance.transform.localPosition = new Vector3(0f, -0.4f, 0f);
        holdTime = 0f;
    }
    
    private void GrowFireball()
    {
        holdTime += Time.deltaTime;
        fireballInstance.transform.localScale = Vector3.one * (0.25f + holdTime);
        fireballInstance.transform.localPosition = new Vector3(0f, -0.4f, 0f);
    }

    private void ShootFireball() 
    {
        if (fireballInstance == null) return;
        
        var fireball = Instantiate(FireballPrefab, fireballInstance.transform.position, fireballInstance.transform.rotation);
        fireball.GetComponent<ParticleSystemRenderer>().sortingOrder = GetComponent<SkinMaterialHandler>().renderer.sortingOrder + 1;
        fireball.GetComponent<ParticleSystemRenderer>().sortingLayerName = "Decals";
        
        var rb = fireball.GetComponent<Rigidbody2D>();
        if (rb == null) 
        {
            rb = fireball.AddComponent<Rigidbody2D>();
        }

        var collider = fireball.GetComponent<CircleCollider2D>();
        if (collider == null) 
        {
            collider = fireball.AddComponent<CircleCollider2D>();
            collider.radius = 0.5f;
            collider.gameObject.layer = LayerMask.NameToLayer("Objects");
        }

        float force = holdTime * fireballForceMultiplier;
        rb.AddForce(transform.TransformDirection(-Vector2.up) * force, ForceMode2D.Impulse);
        fireball.transform.localScale = Vector3.one * (0.25f + holdTime);
        
        var fireballComponent = fireball.AddComponent<Fireball>();
        fireballComponent.damage = 3f * fireball.transform.localScale.x;
        fireballComponent.explosionRadius = 5f * fireball.transform.localScale.x;

        foreach (var col in transform.root.GetComponentsInChildren<Collider2D>()) 
        {
            Physics2D.IgnoreCollision(collider, col);
        }

        Destroy(fireballInstance);
        fireballInstance = null;
        holdTime = 0f;
    }

    private bool CanAfford(float cost)
    {
        return mageSystem.mage >= cost;
    }

    public static GameObject FireballPrefab;
    public static GameObject FireballHandPrefab;
    private GameObject fireballInstance;
    private float holdTime = 0f;
    private float fireballForceMultiplier = 10f;
}

public class SilladArmPowers : MonoBehaviour
{
    public int mode = 2;
    public ContextMenuButton menuButton;
    
    public static GameObject IciclePrefab;
    public static Sprite IcicleSprite;

    private GameObject preview;
    private float charge;
    private Transform owner;
    private bool menuAdded;
    private readonly HashSet<LimbBehaviour> touched = new HashSet<LimbBehaviour>();

    private const float minIcicleScale = 0.4f;
    private const float maxIcicleScale = 0.8f;
    private const float chargeDuration = 0.85f;
    private const float minLaunchForce = 7f;
    private const float maxLaunchForce = 16f;
    
    void Start()
    {
        menuButton = new ContextMenuButton("icepower", "Change Ice Power", "Change Ice Power", () =>
        {
            var dlg = DialogBoxManager.TextEntry("Switch the type of power you want to use.", "",
                new DialogButton("Ice Touch", true, new UnityAction[1] { () =>
                {
                    mode = 1;
                    ClearCharge();
                    touched.Clear();
                }}),
                new DialogButton("Ice Projectile", true, new UnityAction[1] { () =>
                {
                    mode = 2;
                    touched.Clear();
                }}),
                new DialogButton("None", true, new UnityAction[1] { () =>
                {
                    mode = 0;
                    ClearCharge();
                    touched.Clear();
                }}));
            dlg.ShowTextBox = false;
        });

        var pb = GetComponent<PhysicalBehaviour>();
        pb.ContextMenuOptions.Buttons.Add(menuButton);
        menuAdded = true;
        owner = transform.root;
        if (mode != 2)
        {
            ClearCharge();
        }
        touched.Clear();
    }

    void OnDestroy()
    {
        var pb = GetComponent<PhysicalBehaviour>();
        if (menuAdded && pb && pb.ContextMenuOptions.Buttons.Contains(menuButton))
        {
            pb.ContextMenuOptions.Buttons.Remove(menuButton);
        }

        ClearCharge();
        touched.Clear();
    }
    
    void Update()
    {
        if (mode != 2)
        {
            ClearCharge();
            return;
        }

        var phys = GetComponent<PhysicalBehaviour>();
        bool selected = phys && SelectionController.Main.SelectedObjects.Contains(phys);
        bool charging = selected && InputSystem.Held("poweractivation");

        if (charging)
        {
            if (!preview)
            {
                BeginCharge();
            }
            else
            {
                UpdateCharge();
            }
        }
        else if (preview)
        {
            ReleaseCharge();
        }
    }

    private void BeginCharge()
    {

        preview = new GameObject("SilladIciclePreview");
        preview.transform.SetParent(transform, false);
        preview.transform.localPosition = new Vector3(0f, -0.4f, 0f);
        preview.transform.localRotation = Quaternion.identity;
        preview.transform.localScale = Vector3.one * minIcicleScale;

        var spriteRenderer = preview.AddComponent<SpriteRenderer>();
        if (IcicleSprite != null)
        {
            spriteRenderer.sprite = IcicleSprite;
        }
        else if (IciclePrefab != null)
        {
            spriteRenderer.sprite = IciclePrefab.GetComponent<SpriteRenderer>()?.sprite;
        }
        if (spriteRenderer.sprite == null && IciclePrefab != null)
        {
            spriteRenderer.sprite = IciclePrefab.GetComponentInChildren<SpriteRenderer>()?.sprite;
        }
        if (Mod.frezingmat != null)
        {
            spriteRenderer.material = Mod.frezingmat;
        }
        else
        {
            spriteRenderer.material = ModAPI.FindMaterial("Sprites-Default");
        }
            spriteRenderer.sortingOrder = GetComponent<SkinMaterialHandler>().renderer.sortingOrder + 1;
            spriteRenderer.sortingLayerName = "Decals";

        charge = 0f;
    }

    private void UpdateCharge()
    {
        if (!preview)
        {
            return;
        }

        charge += Time.deltaTime;
        float t = Mathf.Clamp01(charge / chargeDuration);
        float targetScale = Mathf.Lerp(minIcicleScale, maxIcicleScale, t);

        preview.transform.localScale = Vector3.one * targetScale;
        preview.transform.localPosition = new Vector3(0f, -0.4f - targetScale * 0.3f, 0f);
    }

    private void ReleaseCharge()
    {
        if (IciclePrefab == null || !preview)
        {
            ClearCharge();
            return;
        }

        float scale = Mathf.Clamp(preview.transform.localScale.x, minIcicleScale, maxIcicleScale);
        Vector2 dir = transform.TransformDirection(-Vector2.up).normalized;
        
        if (Mod.flasheffect != null)
        {
            var flash = Instantiate(Mod.flasheffect, preview.transform.position, Quaternion.identity);
            foreach (var psr in flash.GetComponentsInChildren<ParticleSystemRenderer>())
            {
                psr.sortingLayerName = "Decals";
            }
            Destroy(flash, 2f);
        }

        var shot = Instantiate(IciclePrefab, preview.transform.position, Quaternion.identity);
        shot.SetActive(true);
        shot.transform.localScale = Vector3.one * scale;
        shot.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);

        float normalizedCharge = Mathf.InverseLerp(minIcicleScale, maxIcicleScale, scale);
        float launchForce = Mathf.Lerp(minLaunchForce, maxLaunchForce, normalizedCharge);

        var rb = shot.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.AddForce(dir * launchForce, ForceMode2D.Impulse);
        }

        Utils.FixColliders(shot);

        var proj = shot.GetComponent<SilladIcicleProjectile>();
        if (proj != null)
        {
            proj.SetOwner(owner);
        }

        var sr = shot.GetComponent<SpriteRenderer>() ?? shot.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            if (IcicleSprite != null)
            {
                sr.sprite = IcicleSprite;
            }
            sr.material = Mod.frezingmat ? new Material(Mod.frezingmat) : ModAPI.FindMaterial("Sprites-Default");
            sr.sortingOrder = GetComponent<SkinMaterialHandler>().renderer.sortingOrder + 1;
            sr.sortingLayerName = "Decals";
        }
        
        ClearCharge();
    }

    private void ClearCharge()
    {
        if (preview != null)
        {
            Destroy(preview);
            preview = null;
        }
        charge = 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (mode != 1)
        {
            return;
        }

        if (!collision.collider.TryGetComponent(out LimbBehaviour limb) || limb == null)
        {
            return;
        }

        if (owner && limb.transform.root == owner)
        {
            return;
        }

        if (collision.contactCount <= 0)
        {
            return;
        }

        if (!touched.Add(limb))
        {
            return;
        }

        var contact = collision.GetContact(0);

        FlashAt(transform.position);
        FreezeWhole(limb, contact.point);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent(out LimbBehaviour limb))
        {
            touched.Remove(limb);
        }
    }

    private void OnEnable()
    {
        ClearCharge();
    }

    private void FreezeWhole(LimbBehaviour limb, Vector2 hit)
    {
        if (!limb)
        {
            return;
        }

        HitAt(hit);

        var limbs = limb.Person?.Limbs;
        if (limbs == null)
        {
            FreezeLimb(limb);
            return;
        }

        foreach (var l in limbs)
        {
            if (!l)
            {
                continue;
            }
            HitAt(l.transform.position);
            FreezeLimb(l);
        }
    }

    private void FreezeLimb(LimbBehaviour limb)
    {
        if (!limb)
        {
            return;
        }

        limb.Frozen = true;
        var sr = limb.GetComponent<SpriteRenderer>();
        if (!sr)
        {
            return;
        }

        if (Mod.frezingmat)
        {
            sr.material = new Material(Mod.frezingmat);
            StartCoroutine(FadeMat(sr.material));
        }
    }

    private void FlashAt(Vector3 pos)
    {
        if (!Mod.flasheffect)
        {
            return;
        }

        var fx = Instantiate(Mod.flasheffect, pos, Quaternion.identity);
        foreach (var psr in fx.GetComponentsInChildren<ParticleSystemRenderer>())
        {
            psr.sortingLayerName = "Decals";
        }
        Destroy(fx, 2f);
    }

    private void HitAt(Vector2 pos)
    {
        if (!Mod.hitEffect)
        {
            return;
        }

        var fx = Instantiate(Mod.hitEffect, pos, Quaternion.identity);
        foreach (var psr in fx.GetComponentsInChildren<ParticleSystemRenderer>())
        {
            psr.sortingLayerName = "Decals";
        }
        Destroy(fx, 2f);
    }

    private IEnumerator FadeMat(Material mat)
    {
        const string prop = "_FadingFade";
        if (!mat || !mat.HasProperty(prop))
        {
            yield break;
        }

        float t = 0f;
        mat.SetFloat(prop, 0f);
        while (t < 1f)
        {
            t += Time.deltaTime;
            mat.SetFloat(prop, Mathf.Lerp(0f, 1f, t));
            yield return null;
        }
        mat.SetFloat(prop, 1f);
    }
}
public class FireSpearBehaviour : MonoBehaviour
{
    public float explosionRadius = 5f;
    public float explosionDamage = 50f;
    public float fireDamagePerSecond = 10f;
    public float fireDuration = 5f;
    public GameObject fireEffectPrefab;
    public static GameObject explosionEffectPrefab;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out LimbBehaviour limb))
        {
        }
        else
        {
            Explode(collision.GetContact(0).point);
        }
    }


    private void Lodged(Stabbing stab)
    {
        if (stab.victim.TryGetComponent(out LimbBehaviour limb))
        {
            var limbd = stab.victim.GetComponent<LimbBehaviour>();
            foreach (var limbo in limbd.Person.Limbs)
            {
                StartCoroutine(ApplyFireDamage(limbo));
                limbo.PhysicalBehaviour.Ignite(true);
                StartCoroutine(ExtinguishFire(limbo));
            }
            
        }
        else
        {
            Explode(transform.position);
        }
    }
    private IEnumerator ExtinguishFire(LimbBehaviour limb)
    {
        float elapsedTime = 0f;
        while (elapsedTime < fireDuration)
        {
            if (limb != null && limb.IsConsideredAlive)
            {
                limb.PhysicalBehaviour.Extinguish();
            }
    
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator ApplyFireDamage(LimbBehaviour limb)
    {
        float elapsedTime = 0f;
        while (elapsedTime < fireDuration)
        {
            if (limb != null && limb.IsConsideredAlive)
            {
                limb.Health -= fireDamagePerSecond * Time.deltaTime;
                if (limb.Health <= 0)
                {
                    limb.Crush();
                    Explode(limb.transform.position);

                }
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }
    private void Explode(Vector2 position)
    {
        if (UnityEngine.Random.value <= 0.75f)
        {
            if (explosionEffectPrefab != null)
            {
                var explosionEffect = Instantiate(explosionEffectPrefab, position, Quaternion.identity);
                foreach (var psr in explosionEffect.GetComponentsInChildren<ParticleSystemRenderer>())
                {
                    psr.sortingLayerName = "Decals";
                }

                var particleSystems = explosionEffect.GetComponentsInChildren<ParticleSystem>();
                foreach (var ps in particleSystems)
                {
                    var main = ps.main;
                    main.maxParticles = Mathf.Min(main.maxParticles, 50);
                }

                Destroy(explosionEffect, 2f);
            }

            Collider2D[] colliders = Physics2D.OverlapCircleAll(position, explosionRadius);
            foreach (var collider in colliders)
            {
                if (collider.TryGetComponent(out LimbBehaviour limb))
                {
                    float distance = Vector2.Distance(position, limb.transform.position);
                    float damage = Mathf.Lerp(explosionDamage, 0, distance / explosionRadius);
                    limb.Health -= damage;
                    if (limb.Health <= 0)
                    {
                        limb.Crush();
                    }
                }
                else if (collider.TryGetComponent(out DestroyableBehaviour destroyable))
                {
                    destroyable.Break();
                }
            }
        }

        Destroy(gameObject);
    }

    

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}

public class FireEffect : MonoBehaviour
{
    void OnParticleCollision(GameObject other)
    {
        PhysicalBehaviour physicalBehaviour = other.GetComponent<PhysicalBehaviour>();

        if (physicalBehaviour != null)
        {
            physicalBehaviour.Temperature += 10f; 
            Debug.Log(other.gameObject.name + "skibidi sigma");
        }
    }
}

public class SilladIcicleProjectile : MonoBehaviour, Messages.ILodged
{
    private const float stick = 0.05f;


    private Rigidbody2D rb;
    private PhysicalBehaviour phys;
    private SpriteRenderer sr;
    private Transform owner;
    private bool stuck;
    private SliderJoint2D joint;
    private Collider2D col;
    private readonly List<Collider2D> ignored = new List<Collider2D>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>() ?? gameObject.AddComponent<Rigidbody2D>();
        phys = GetComponent<PhysicalBehaviour>() ?? gameObject.AddComponent<PhysicalBehaviour>();
        sr = GetComponent<SpriteRenderer>() ?? gameObject.AddComponent<SpriteRenderer>();
        phys.SpawnSpawnParticles = false;

        if (SilladArmPowers.IcicleSprite != null)
        {
            sr.sprite = SilladArmPowers.IcicleSprite;
        }
        if (Mod.frezingmat != null)
        {
            sr.material = Mod.frezingmat;
        }
        else
        {
            sr.material = ModAPI.FindMaterial("Sprites-Default");
        }

        var collider = GetComponent<Collider2D>();
        if (!(collider is PolygonCollider2D))
        {
            if (collider != null)
            {
                Destroy(collider);
            }
            collider = gameObject.AddComponent<PolygonCollider2D>();
        }
        col = collider;
        col.isTrigger = false;
        col.gameObject.layer = LayerMask.NameToLayer("Objects");
        Utils.FixColliders(gameObject);
        ignored.Clear();
    }

    public void SetOwner(Transform root)
    {
        owner = root;
        ignored.Clear();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (stuck || collision.collider == null)
        {
            return;
        }

        if (collision.collider.TryGetComponent(out LimbBehaviour limb))
        {
            if (owner && limb.transform.root == owner)
            {
                return;
            }

            var contact = collision.GetContact(0);
            LodgeIntoLimb(limb, contact.point, contact.normal);
        }
        else
        {
            var contactPoint = collision.GetContact(0).point;
            HitAt(contactPoint);
            Destroy(gameObject);
        }
    }

    private void LodgeIntoLimb(LimbBehaviour limb, Vector2 point, Vector2 normal)
    {
        stuck = true;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.isKinematic = false;
        }

        transform.position = point - normal * stick;
        transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(normal.y, normal.x) * Mathf.Rad2Deg + 90f);

        if (joint)
        {
            Destroy(joint);
        }
        joint = gameObject.AddComponent<SliderJoint2D>();
        joint.autoConfigureConnectedAnchor = false;
        joint.autoConfigureAngle = false;
        joint.enableCollision = false;
        joint.connectedBody = limb.PhysicalBehaviour ? limb.PhysicalBehaviour.rigidbody : null;
        joint.anchor = transform.InverseTransformPoint(point);
        joint.connectedAnchor = limb.transform.InverseTransformPoint(point);
        joint.angle = transform.eulerAngles.z;
        joint.useLimits = true;
        float limitExtent = Mathf.Lerp(0.05f, 0.12f, Mathf.Clamp01(transform.localScale.x));
        joint.limits = new JointTranslationLimits2D
        {
            min = -limitExtent * 0.5f,
            max = limitExtent
        };
        joint.breakForce = 80f;
        joint.breakTorque = 80f;

        ignored.Clear();
        if (col == null)
        {
            col = GetComponent<Collider2D>();
        }
        if (col != null && limb.transform.root != null)
        {
            foreach (var other in limb.transform.root.GetComponentsInChildren<Collider2D>())
            {
                if (!other || other == col)
                {
                    continue;
                }
                Physics2D.IgnoreCollision(col, other, true);
                ignored.Add(other);
            }
        }

        var stabbing = new Stabbing(phys, limb.PhysicalBehaviour, normal, point);
        SendMessage("Lodged", stabbing, SendMessageOptions.DontRequireReceiver);
        limb.gameObject.SendMessage("Stabbed", stabbing, SendMessageOptions.DontRequireReceiver);

        FreezeAround(limb, point);
    }

    
    public void Lodged(Stabbing stab)
    {
        if (stab.victim == null)
        {
            return;
        }

        var limb = stab.victim.GetComponent<LimbBehaviour>();
        FreezeAround(limb, limb.transform.position);
        Destroy(gameObject.GetComponent<TrailRenderer>());
    }

    private void RestoreRootCollisions()
    {
        if (col == null || ignored.Count == 0)
        {
            return;
        }
        foreach (var other in ignored)
        {
            if (other)
            {
                Physics2D.IgnoreCollision(col, other, false);
            }
        }
        ignored.Clear();
    }

    private void OnJointBreak2D(Joint2D brokenJoint)
    {
        if (brokenJoint == joint)
        {
            RestoreRootCollisions();
            joint = null;
        }
    }

    private void OnDestroy()
    {
        RestoreRootCollisions();
    }

    private void FreezeAround(LimbBehaviour limb, Vector2 hit)
    {
        if (!limb)
        {
            return;
        }

        HitAt(hit);
        FreezeLimb(limb);

        var limbs = limb.Person?.Limbs;
        if (limbs == null)
        {
            return;
        }

        foreach (var l in limbs.Where(x => x && x != limb)
                               .OrderBy(x => Vector2.Distance(limb.transform.position, x.transform.position))
                               .Take(2))
        {
            HitAt(l.transform.position);
            FreezeLimb(l);
        }
    }

    private void FreezeLimb(LimbBehaviour limb)
    {
        if (!limb)
        {
            return;
        }

        limb.Frozen = true;
        var sr = limb.GetComponent<SpriteRenderer>();
        if (!sr)
        {
            return;
        }

        if (Mod.frezingmat)
        {
            sr.material = new Material(Mod.frezingmat);
            StartCoroutine(FadeMat(sr.material));
        }
    }

    private void HitAt(Vector2 pos)
    {
        if (!Mod.hitEffect)
        {
            return;
        }

        var fx = Instantiate(Mod.hitEffect, pos, Quaternion.identity);
        foreach (var psr in fx.GetComponentsInChildren<ParticleSystemRenderer>())
        {
            psr.sortingLayerName = "Decals";
        }
        Destroy(fx, 2f);
    }

    private IEnumerator FadeMat(Material mat)
    {
        const string prop = "_FadingFade";
        if (!mat || !mat.HasProperty(prop))
        {
            yield break;
        }

        float t = 0f;
        mat.SetFloat(prop, 0f);
        while (t < 1f)
        {
            t += Time.deltaTime;
            mat.SetFloat(prop, Mathf.Lerp(0f, 1f, t));
            yield return null;
        }
        mat.SetFloat(prop, 1f);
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
    public class Fireball : MonoBehaviour
{
    public static GameObject explosionPrefab;
    public float damage = 3f;
    public float explosionRadius = 5f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 pos = collision.GetContact(0).point;

 
            var explosion = Instantiate(explosionPrefab, pos, Quaternion.identity);
            explosion.transform.localScale = transform.localScale * 1.5f;
            explosion.GetComponent<ParticleSystemRenderer>().sortingOrder = 10;
            explosion.GetComponent<ParticleSystemRenderer>().sortingLayerName = "Foreground";
        

        Collider2D[] colliders = Physics2D.OverlapCircleAll(pos, explosionRadius);
        foreach (var collider in colliders)
        {
            if (collider.TryGetComponent(out PhysicalBehaviour phys)) phys.Temperature += 150f;
            if (collider.TryGetComponent(out LimbBehaviour limb))
            {
                limb.Health -= damage;
                if (limb.Health <= 0)
                {
                    limb.Crush();
                }
            }
            else if (collider.TryGetComponent(out DestroyableBehaviour destroyable))
            {
                destroyable.Break();
            }
        }

        ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters
        {
            Position = pos,
            CreateParticlesAndSound = true,
            LargeExplosionParticles = false,
            DismemberChance = 0.5f,
            FragmentForce = 3,
            FragmentationRayCount = 16,
            Range = explosionRadius,
        });
        SpawnLavaImpactParticle(pos);

        Destroy(gameObject);
    }


    private void SpawnLavaImpactParticle(Vector2 where)
    {
        var lavaimpact = Instantiate(Resources.Load<Map>("maps/Lava").Prefab.transform
            .Find("Lava pool").GetComponent<LavaBehaviour>().ImpactPrefab, where, Quaternion.identity);
    }
}
    public class Summuncoolguys : MonoBehaviour
    {
        [SerializeField] private float maxSpawnRadius = 5.0f;
        [SerializeField] private int maxSpawnAttempts = 10;
        [SerializeField] private int currentShadowIndex = 0;

        public Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();
        private PersonBehaviour person;
        private Collider2D[] origins;
        private PhysicalBehaviour physicalBehaviour;
        private TextMeshPro text;
        private GameObject textObject;
        public AudioSource audioSource;
        private GameObject head;
        private MageSystem mageSystem;
        private GameObject shadowManagerUI;
        private TMPro.TextMeshProUGUI shadowManagerTitleText;
        private List<GameObject> shadowButtons = new List<GameObject>();
        private bool Secondlife = false;

        public static readonly string[] DefaultSummons = new string[] { "Igris", "Iron", "Ant King" };

        public Dictionary<string, int> shadowCountByName = new Dictionary<string, int>();

        public Dictionary<string, int> summonedCountByName = new Dictionary<string, int>();

        void Start()
        {
            Transform headTransform = gameObject.transform.Find("Head");
            if (headTransform != null)
            {
                head = headTransform.gameObject;
                mageSystem = head.GetComponent<MageSystem>();
                if (mageSystem == null)
                {
                    mageSystem = head.AddComponent<MageSystem>();
                    mageSystem.initalmage = 9000f;
                    mageSystem.mage = 9000f;
                    mageSystem.mageplus = 10f;
                }
            }

            physicalBehaviour = GetComponent<PhysicalBehaviour>();
            person = GetComponent<PersonBehaviour>();
            if (person == null)
            {
                person = GetComponentInParent<PersonBehaviour>();
                if (person == null)
                {
                    Debug.LogWarning("PersonBehaviour not found for Summuncoolguys!");
                }
            }

            origins = GetComponentsInChildren<Collider2D>();

            AddContextMenuOption();

            foreach (string defaultSummon in DefaultSummons)
            {
                if (!shadowCountByName.ContainsKey(defaultSummon))
                {
                    shadowCountByName[defaultSummon] = 1;
                    summonedCountByName[defaultSummon] = 0;
                    Debug.Log($"Added default shadow {defaultSummon} to shadows list with count 1");
                }
            }

            Debug.Log("Summuncoolguys initialized successfully");
        }

        public void AddShadowToSummons(GameObject shadow, Vector3 position)
        {
            if (shadow == null) return;

            string shadowName = shadow.name;

            if (shadowCountByName.ContainsKey(shadowName))
            {
                shadowCountByName[shadowName]++;
                Debug.Log($"Added another {shadowName}. Total count: {shadowCountByName[shadowName]}");
            }
            else
            {
                shadowCountByName[shadowName] = 1;
                summonedCountByName[shadowName] = 0;
                Debug.Log($"Added new shadow {shadowName} to shadows list with count 1");
            }

            Vector2 spawnPosition = new Vector2(
                position.x,
                position.y
            );

            string uniqueKey = $"{shadowName}_{Guid.NewGuid()}";
            GameObject summonedObject = SpawnObject(shadowName, spawnPosition);

            if (summonedObject != null)
            {
                spawnedObjects[uniqueKey] = summonedObject;
                IgnoreCollisions(summonedObject);
                Debug.Log($"Entity {shadowName} summoned successfully at {spawnPosition}");
            }
            else
            {
                Debug.LogError($"Failed to spawn entity {shadowName}");
            }
        }

        private string GenerateUniqueKey(string objectName)
        {
            if (string.IsNullOrEmpty(objectName)) return "null_" + Guid.NewGuid().ToString();
            return $"{objectName}_{Guid.NewGuid()}";
        }

        private void AddContextMenuOption()
        {
            if (physicalBehaviour == null)
            {
                var head = transform.Find("Head");

                physicalBehaviour = head.GetComponent<PhysicalBehaviour>();
                if (physicalBehaviour == null)
                {
                    Debug.LogError("PhysicalBehaviour not found for context menu!");
                    return;
                }
            }

            var savedShadows = new ContextMenuButton("summonSettings", "Change Summon Settings", "Change Summon Settings", () => ShowSavedShadowsDialog());
            var clearSummons = new ContextMenuButton("clearSummons", "Clear All Summons", "Remove all summoned entities", () => DeleteAllSummons());

            physicalBehaviour.ContextMenuOptions.Buttons.Add(savedShadows);
            physicalBehaviour.ContextMenuOptions.Buttons.Add(clearSummons);

            Debug.Log("Context menu options added successfully");
        }

        void OnDestroy()
        {
            DeleteAllSummons();
            if (textObject != null)
            {
                Destroy(textObject);
                textObject = null;
                text = null;
            }
        }

        private int savedShadowsPage = 0;
        private const int itemsPerPage = 2;
        private void ShowSavedShadowsDialog()
        {
            ShowShadowManagerUI();
        }

        bool hasPlayedSound = false;

        void Update()
        {
            bool isActivationKeyHeld = InputSystem.Held("chestnutspecialactivation") &&
                                    SelectionController.Main.SelectedObjects.Contains(person.Limbs[0].gameObject.GetComponent<PhysicalBehaviour>());

            if (isActivationKeyHeld && !hasPlayedSound)
            {
                if (mageSystem.minus(700f))
                {
                    MakeNewShadows();
                }

                if (!person.IsAlive() && !Secondlife)
                {
                    SecondLife();
                }

                ShowText();

                audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
                audioSource.transform.SetParent(transform, false);
                audioSource.spatialBlend = 1;
                audioSource.volume = 7f;
                audioSource.maxDistance = 10;

                audioSource.PlayOneShot(Mod.arise);
                hasPlayedSound = true;
            }

            if (!isActivationKeyHeld)
            {
                hasPlayedSound = false;
            }
        }

        void SecondLife()
        {
            for (int i = 0; i < 4; i++)
            {
                GameObject effect = ModAPI.CreateParticleEffect("RedBarrelExplosion", head.transform.position);

                if (effect == null)
                {
                    Debug.LogWarning("[SmokeBomb] Failed to create particle effect!");
                    continue;
                }

                effect.transform.localScale *= 1f;

                ParticleSystem ps = effect.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    var main = ps.main;
                    main.startColor = new Color(0f, 0f, 0f, 10f);

                    var renderer = ps.GetComponent<ParticleSystemRenderer>();
                    if (renderer != null)
                    {
                        renderer.sortingLayerName = "Bubbles";
                        renderer.sortingOrder = 1;
                    }
                }
            }

            var immor = person.gameObject.AddComponent<HealthRegenerator>();
            immor.Immortal = true;

            BarragePower baragge = person.Limbs[1].gameObject.GetComponent<BarragePower>();
            baragge.Damage = 150;

            PowerfulHandSmashCont powerc = person.gameObject.GetComponent<PowerfulHandSmashCont>();
            powerc.defaultDamage = 1500;

            mageSystem.initalmage = 1400;
            mageSystem.mageplus = 30;

            Secondlife = true;
        }

        void ShowText()
        {
            if (textObject != null)
            {
                Destroy(textObject);
            }

            textObject = new GameObject("TextDisplay");
            PersonBehaviour person = transform.root.GetComponent<PersonBehaviour>();

            if (person?.Limbs?.Length > 0 && person.Limbs[0] != null)
            {
                textObject.transform.position = person.Limbs[0].transform.position + new Vector3(0f, 1f);

                if (person.Limbs[0].transform.root.transform.localScale.x < 0)
                {
                    textObject.transform.localScale = new Vector3(-0.1f, 0.1f, 0.1f);
                }
                else
                {
                    textObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                }
                textObject.transform.rotation = transform.rotation;

                text = textObject.AddComponent<TextMeshPro>();
                text.text = "Arise";
                text.alignment = TextAlignmentOptions.Center;
                text.color = new Color(1f, 1f, 1f, 0f);

                StartCoroutine(FadeAndMoveText(textObject));
            }
            else
            {
                Destroy(textObject);
                textObject = null;
            }
        }

        IEnumerator FadeAndMoveText(GameObject textObj)
        {
            if (textObj == null || text == null) yield break;

            Transform textTransform = textObj.transform;

            float fadeInDuration = 1.5f;
            float stayDuration = 1.0f;
            float fadeOutDuration = 1.5f;
            float moveSpeed = 0.1f;

            Vector3 startPosition = textTransform.position;
            Vector3 endPosition = startPosition + new Vector3(0f, 1f, 0f);

            for (float t = 0; t < fadeInDuration; t += Time.deltaTime)
            {
                if (textObj == null || text == null) yield break;

                float alpha = Mathf.Lerp(0f, 1f, t / fadeInDuration);
                text.color = new Color(1f, 1f, 1f, alpha);

                textTransform.position = Vector3.Lerp(startPosition, endPosition, t / (fadeInDuration + stayDuration + fadeOutDuration));

                yield return null;
            }

            if (textObj == null || text == null) yield break;
            text.color = new Color(0.69411764705f, 0.61960784313f, 1f, 1f);

            float stayTime = 0;
            while (stayTime < stayDuration)
            {
                if (textObj == null || text == null) yield break;

                textTransform.position += new Vector3(0f, moveSpeed * Time.deltaTime, 0f);
                stayTime += Time.deltaTime;
                yield return null;
            }

            for (float t = 0; t < fadeOutDuration; t += Time.deltaTime)
            {
                if (textObj == null || text == null) yield break;

                float alpha = Mathf.Lerp(1f, 0f, t / fadeOutDuration);
                text.color = new Color(1f, 1f, 1f, alpha);

                textTransform.position += new Vector3(0f, moveSpeed * Time.deltaTime, 0f);

                yield return null;
            }

            if (textObj != null)
            {
                Destroy(textObj);
                textObject = null;
                text = null;
            }
        }

        void MakeNewShadows()
        {
            GameObject prefab = ModAPI.FindSpawnable("Metal Wheel")?.Prefab;

            if (prefab == null)
            {
                Debug.LogWarning("Projectile prefab not found via ModAPI.");
                return;
            }

            GameObject detector = Instantiate(prefab, transform.position, transform.rotation);

            detector.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;

            CircleCollider2D collider = detector.GetComponent<CircleCollider2D>() ?? detector.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 15f;

            SpriteRenderer renderer = detector.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.sprite = Mod.Null;
            }

            DetectDeadBodies detectComponent = detector.AddComponent<DetectDeadBodies>();
            detectComponent.owner = this;

            Destroy(detector, 0.1f);
        }

        private void DeleteAllSummons()
        {
            int count = 0;
            foreach (var obj in spawnedObjects.Values.Where(o => o != null))
            {
                Destroy(obj);
                count++;
            }
            spawnedObjects.Clear();

            foreach (var key in summonedCountByName.Keys.ToList())
            {
                summonedCountByName[key] = 0;
            }

            Debug.Log($"Deleted {count} summoned objects");
        }

        public Vector2 FindRandomAvailablePosition()
        {
            Transform footTransform = null;
            if (person != null && person.transform != null)
            {
                var root = person.transform;
                footTransform = root.Find("FrontLeg/FootFront");
                if (footTransform == null)
                {
                    var allChildren = root.GetComponentsInChildren<Transform>();
                    foreach (var t in allChildren)
                    {
                        if (t.name == "FootFront")
                        {
                            footTransform = t;
                            break;
                        }
                    }
                }
            }

            Vector2 basePos;
            if (footTransform != null)
            {
                basePos = (Vector2)footTransform.position;
            }
            else
            {
                basePos = person.Limbs[2].transform.position;
            }

            GameObject groundObj = null;
            Collider2D[] allColliders = Physics2D.OverlapCircleAll(basePos, maxSpawnRadius + 4f);
            foreach (var col in allColliders)
            {
                if (col != null && col.gameObject != null)
                {
                    int layer = col.gameObject.layer;
                    if (layer == LayerMask.NameToLayer("Ground") || layer == LayerMask.NameToLayer("Objects"))
                    {
                        groundObj = col.gameObject;
                        break;
                    }
                }
            }

            for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
            {
                float offsetX = UnityEngine.Random.Range(-maxSpawnRadius, maxSpawnRadius);
                float offsetY = UnityEngine.Random.Range(0, maxSpawnRadius / 2);

                Vector2 spawnPosition = new Vector2(basePos.x + offsetX, basePos.y + offsetY);

                if (groundObj != null)
                {
                    Collider2D groundCol = groundObj.GetComponent<Collider2D>();
                    if (groundCol != null)
                    {
                        Vector2 checkPos = new Vector2(spawnPosition.x, groundCol.bounds.max.y + 0.1f);
                        if (Physics2D.OverlapCircle(checkPos, 0.5f) == null)
                        {
                            return checkPos;
                        }
                    }
                }
                else
                {
                    if (Physics2D.OverlapCircle(spawnPosition, 0.5f) == null)
                    {
                        return spawnPosition;
                    }
                }
            }

            if (groundObj != null)
            {
                Debug.Log("groundObj found");
                Collider2D groundCol = groundObj.GetComponent<Collider2D>();
                if (groundCol != null)
                {
                    Vector2 fallbackPos = new Vector2(basePos.x, groundCol.bounds.max.y + 0.1f);
                    if (Physics2D.OverlapCircle(fallbackPos, 0.5f) == null)
                    {
                        return fallbackPos;
                    }
                }
            }

            return new Vector2(basePos.x, basePos.y);
        }

        public GameObject SpawnObject(string objectName, Vector2 position)
        {
            var spawnable = ModAPI.FindSpawnable(objectName);
            if (spawnable == null)
            {
                Debug.LogError($"Spawnable not found for {objectName}");
                return null;
            }

            GameObject spawned = Instantiate(spawnable.Prefab, position, Quaternion.identity);
            if (spawned == null)
            {
                Debug.LogError($"Failed to instantiate {objectName}");
                return null;
            }

            CatalogBehaviour.PerformMod(spawnable, spawned);

            Vector3 scale = spawned.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(transform.localScale.x);
            spawned.transform.localScale = scale;

            spawned.AddComponent<ShadowForm>();

            return spawned;
        }

        public void IgnoreCollisions(GameObject spawned)
        {
            if (spawned == null) return;

            var noCollide = spawned.AddComponent<NoCollide>();
            noCollide.NoCollideSetA = gameObject.transform.root.transform.GetComponentsInChildren<Collider2D>();
            noCollide.NoCollideSetB = spawned.transform.root.transform.GetComponentsInChildren<Collider2D>();

            var noCollide2 = gameObject.AddComponent<NoCollide>();
            noCollide2.NoCollideSetA = spawned.transform.root.transform.GetComponentsInChildren<Collider2D>();
            noCollide2.NoCollideSetB = gameObject.transform.root.transform.GetComponentsInChildren<Collider2D>();

            foreach (var existingShadow in spawnedObjects.Values)
            {
                if (existingShadow != null && existingShadow != spawned)
                {
                    var shadowNoCollide1 = spawned.AddComponent<NoCollide>();
                    shadowNoCollide1.NoCollideSetA = spawned.transform.root.transform.GetComponentsInChildren<Collider2D>();
                    shadowNoCollide1.NoCollideSetB = existingShadow.transform.root.transform.GetComponentsInChildren<Collider2D>();

                    var shadowNoCollide2 = existingShadow.AddComponent<NoCollide>();
                    shadowNoCollide2.NoCollideSetA = existingShadow.transform.root.transform.GetComponentsInChildren<Collider2D>();
                    shadowNoCollide2.NoCollideSetB = spawned.transform.root.transform.GetComponentsInChildren<Collider2D>();
                }
            }
        }

        public void ShowShadowManagerUI()
        {
            if (shadowManagerUI != null)
                UnityEngine.Object.Destroy(shadowManagerUI);

            GameObject canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                Debug.LogError("Canvas not found in the scene!");
                return;
            }

            shadowManagerUI = new GameObject("ShadowManagerUI", typeof(RectTransform));
            shadowManagerUI.transform.SetParent(canvas.transform);
            shadowManagerUI.transform.SetSiblingIndex(1);

            var panel = shadowManagerUI.AddComponent<UnityEngine.UI.Image>();
            panel.color = new Color(0f, 0f, 0f, 0.7f);

            var uiTransform = shadowManagerUI.GetComponent<RectTransform>();
            uiTransform.sizeDelta = new Vector2(600, 870f);
            uiTransform.anchoredPosition = Vector2.zero;
            uiTransform.localScale = new Vector3(1, 1, 1);

            GameObject titleObj = new GameObject("Title", typeof(RectTransform));
            titleObj.transform.SetParent(shadowManagerUI.transform);
            shadowManagerTitleText = titleObj.AddComponent<TMPro.TextMeshProUGUI>();
            shadowManagerTitleText.text = "<b>Saved Shadows</b>";
            shadowManagerTitleText.fontSize = 40;
            shadowManagerTitleText.color = Color.cyan;
            var titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.sizeDelta = new Vector2(400, 60);
            titleRect.anchoredPosition = new Vector2(0, 370);
            titleRect.localScale = Vector3.one;
            shadowManagerTitleText.alignment = TMPro.TextAlignmentOptions.Center;

            float yStart = 300f;
            float yStep = -70f;
            int i = 0;
            if (shadowCountByName == null) Debug.LogError("shadowCountByName is null!");
            if (summonedCountByName == null) Debug.LogError("summonedCountByName is null!");
            if (mageSystem == null) Debug.LogError("mageSystem is null!");
            if (person == null) Debug.LogError("person is null!");


            GameObject closeBtnObj = new GameObject("CloseButton", typeof(RectTransform));
            closeBtnObj.transform.SetParent(shadowManagerUI.transform);
            var closeBtnImg = closeBtnObj.AddComponent<UnityEngine.UI.Image>();
            closeBtnImg.color = new Color(0.8f, 0.2f, 0.2f, 0.8f);
            var closeBtnRect = closeBtnObj.GetComponent<RectTransform>();
            closeBtnRect.sizeDelta = new Vector2(200, 60);
            closeBtnRect.anchoredPosition = new Vector2(0, -370);
            closeBtnRect.localScale = Vector3.one;
            var closeBtn = closeBtnObj.AddComponent<UnityEngine.UI.Button>();
            closeBtn.onClick.AddListener(() => { HideShadowManagerUI(); });
            GameObject closeBtnTextObj = new GameObject("CloseButtonText", typeof(RectTransform));
            closeBtnTextObj.transform.SetParent(closeBtnObj.transform);
            var closeBtnText = closeBtnTextObj.AddComponent<TMPro.TextMeshProUGUI>();
            closeBtnText.text = "Close";
            closeBtnText.fontSize = 30;
            closeBtnText.color = Color.white;
            closeBtnText.alignment = TMPro.TextAlignmentOptions.Center;
            var closeBtnTextRect = closeBtnTextObj.GetComponent<RectTransform>();
            closeBtnTextRect.sizeDelta = new Vector2(200, 60);
            closeBtnTextRect.anchoredPosition = Vector2.zero;
            closeBtnTextRect.localScale = Vector3.one;

            GameObject scrollViewObj = new GameObject("ShadowScrollView", typeof(RectTransform));
            scrollViewObj.transform.SetParent(shadowManagerUI.transform);
            var scrollRect = scrollViewObj.AddComponent<UnityEngine.UI.ScrollRect>();
            var scrollRectTransform = scrollViewObj.GetComponent<RectTransform>();
            scrollRectTransform.sizeDelta = new Vector2(500, 650);
            scrollRectTransform.localScale = Vector3.one;
            scrollRect.horizontal = false;
            scrollViewObj.AddComponent<UnityEngine.UI.RectMask2D>();


            GameObject contentObj = new GameObject("Content", typeof(RectTransform));
            contentObj.transform.SetParent(scrollViewObj.transform);
            var contentRect = contentObj.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(0, 0);
            var layout = contentObj.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.spacing = 20f;
            var fitter = contentObj.AddComponent<UnityEngine.UI.ContentSizeFitter>();
            fitter.verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
            fitter.horizontalFit = UnityEngine.UI.ContentSizeFitter.FitMode.Unconstrained;
            scrollRect.content = contentRect;


            var contentImage = contentObj.GetComponent<UnityEngine.UI.Image>();
            if (contentImage != null) GameObject.Destroy(contentImage);
            scrollRectTransform.anchorMin = new Vector2(0.5f, 1f);
            scrollRectTransform.anchorMax = new Vector2(0.5f, 1f);
            scrollRectTransform.pivot = new Vector2(0.5f, 1f);
            scrollRectTransform.anchoredPosition = new Vector2(0, 280);
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.anchoredPosition = Vector2.zero;


            foreach (Transform child in contentObj.transform)
            {
                GameObject.Destroy(child.gameObject);
            }
            shadowButtons.Clear();

            foreach (var kvp in shadowCountByName)
            {
                string shadowName = kvp.Key;
                int totalCount = kvp.Value;
                int summonedCount = summonedCountByName != null && summonedCountByName.ContainsKey(shadowName) ? summonedCountByName[shadowName] : 0;
                int availableCount = totalCount - summonedCount;
                string buttonText = $"{shadowName} ({summonedCount}/{totalCount})";
                bool canSummon = availableCount > 0;

                GameObject entryObj = new GameObject($"Entry_{shadowName}", typeof(RectTransform));
                entryObj.transform.SetParent(contentObj.transform);
                var entryRect = entryObj.GetComponent<RectTransform>();
                entryRect.sizeDelta = new Vector2(480, 100);
                entryRect.localScale = Vector3.one;
                var entryLayout = entryObj.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
                entryLayout.childAlignment = TextAnchor.MiddleCenter;
                entryLayout.childForceExpandHeight = true;
                entryLayout.childForceExpandWidth = true;
                entryLayout.childControlHeight = true;
                entryLayout.childControlWidth = true;
                entryLayout.spacing = 2f;

                GameObject bgObj = new GameObject($"EntryBG_{shadowName}", typeof(RectTransform));
                bgObj.transform.SetParent(entryObj.transform, false);
                bgObj.transform.SetAsFirstSibling();
                var bgRect = bgObj.GetComponent<RectTransform>();
                bgRect.anchorMin = new Vector2(0, 0);
                bgRect.anchorMax = new Vector2(1, 1);
                bgRect.offsetMin = Vector2.zero;
                bgRect.offsetMax = Vector2.zero;
                bgRect.pivot = new Vector2(0.5f, 0.5f);
                var bgImg = bgObj.AddComponent<UnityEngine.UI.Image>();
                bgImg.color = new Color(0, 0, 0, 0.6f);
                var bgLayout = bgObj.AddComponent<UnityEngine.UI.LayoutElement>();
                bgLayout.ignoreLayout = true;

                GameObject imgObj = new GameObject($"HeadImage_{shadowName}", typeof(RectTransform));
                imgObj.transform.SetParent(entryObj.transform);
                imgObj.AddComponent<CanvasRenderer>();
                var imgRect = imgObj.GetComponent<RectTransform>();
                imgRect.sizeDelta = new Vector2(64, 64);
                imgRect.localScale = Vector3.one;
                imgRect.anchoredPosition = Vector2.zero;
                var img = imgObj.AddComponent<UnityEngine.UI.Image>();
                var layoutElement = imgObj.AddComponent<UnityEngine.UI.LayoutElement>();
                layoutElement.preferredWidth = 64;
                layoutElement.preferredHeight = 64;
                layoutElement.minWidth = 64;
                layoutElement.minHeight = 64;
                var spawnable = ModAPI.FindSpawnable(shadowName);
                img.sprite = spawnable.ViewSprite;
                img.preserveAspect = true;
                var imgBtn = imgObj.AddComponent<UnityEngine.UI.Button>();
                imgBtn.interactable = canSummon;
                string capturedShadow = shadowName;
                imgBtn.onClick.AddListener(() => {
                    if (canSummon && mageSystem != null && mageSystem.minus(400f))
                    {
                        Vector3 spawnPosition = FindRandomAvailablePosition();
                        string uniqueKey = GenerateUniqueKey(capturedShadow);
                        GameObject newSummon = SpawnObject(capturedShadow, spawnPosition);
                        if (newSummon != null)
                        {
                            spawnedObjects[uniqueKey] = newSummon;
                            if (summonedCountByName.ContainsKey(capturedShadow))
                                summonedCountByName[capturedShadow]++;
                            else
                                summonedCountByName[capturedShadow] = 1;
                            IgnoreCollisions(newSummon);
                            var audioSourceObj = new GameObject("AriseAudioSource");
                            var audioSource = audioSourceObj.AddComponent<AudioSource>();
                            audioSource.transform.SetParent(transform, false);
                            audioSource.spatialBlend = 1;
                            audioSource.volume = 7f;
                            audioSource.maxDistance = 10;
                            audioSource.PlayOneShot(Mod.arise);
                            UnityEngine.Object.Destroy(audioSourceObj, 3f);
                            RefreshShadowManagerUI();
                        }
                    }
                });

                GameObject txtObj = new GameObject($"EntryText_{shadowName}", typeof(RectTransform));
                txtObj.transform.SetParent(entryObj.transform);
                var txt = txtObj.AddComponent<TMPro.TextMeshProUGUI>();
                txt.text = buttonText;
                txt.fontSize = 28;
                txt.color = Color.white;
                txt.alignment = TMPro.TextAlignmentOptions.Center;
                txt.raycastTarget = false;
                var txtRect = txtObj.GetComponent<RectTransform>();
                txtRect.sizeDelta = new Vector2(400, 32);
                txtRect.localScale = Vector3.one;

                shadowButtons.Add(entryObj);
            }
            scrollRectTransform.localPosition = new Vector3(0, 315, 0);
        }

        public void RefreshShadowManagerUI()
        {
            foreach (var btn in shadowButtons)
            {
                Destroy(btn);
            }
            shadowButtons.Clear();
            if (shadowManagerUI != null)
            {
                Destroy(shadowManagerUI);
                shadowManagerUI = null;
            }
            ShowShadowManagerUI();
        }

        public void HideShadowManagerUI()
        {
            if (shadowManagerUI != null)
            {
                Destroy(shadowManagerUI);
                shadowManagerUI = null;
            }
            shadowButtons.Clear();
        }
    }
public class DetectDeadBodies : MonoBehaviour
{
    public Summuncoolguys owner;
    private List<string> processedEntityNames = new List<string>();
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null || other.gameObject == null)
            return;
        
        PersonBehaviour personBehaviour = null;
        
        personBehaviour = other.gameObject.GetComponent<PersonBehaviour>();
        
        if (personBehaviour == null)
        {
            personBehaviour = other.gameObject.GetComponentInParent<PersonBehaviour>();
        }
        
        if (personBehaviour == null)
        {
            personBehaviour = other.transform.root.GetComponent<PersonBehaviour>();
        }
        
        if (personBehaviour == null) return;
        
        GameObject rootObject = personBehaviour.gameObject;
        
        string entityName = rootObject.name;
        entityName = entityName.Replace("(Clone)", "").Trim();
        
        if (processedEntityNames.Contains(entityName) || owner.shadowCountByName.ContainsKey(entityName))
        {
            return;
        }
        
        LimbBehaviour headLimb = null;
        foreach (var limb in personBehaviour.Limbs)
        {
            if (limb.gameObject.name.Contains("Head"))
            {
                headLimb = limb;
                break;
            }
        }
        
        if (headLimb == null)
        {
            Transform headTransform = personBehaviour.transform.Find("Head");
            if (headTransform != null)
            {
                headLimb = headTransform.GetComponent<LimbBehaviour>();
            }
        }
        
        if (headLimb != null && !headLimb.IsConsideredAlive)
        {
            Vector3 spawnPosition = new Vector3(
                rootObject.transform.position.x,
                owner.transform.position.y + 1.0f,
                rootObject.transform.position.z
            );
            
            processedEntityNames.Add(entityName);
            
            owner.AddShadowToSummons(rootObject, spawnPosition);
            
            if (owner.summonedCountByName.ContainsKey(rootObject.name))
            {
                owner.summonedCountByName[rootObject.name]++;
            }
            else
            {
                owner.summonedCountByName[rootObject.name] = 1;
            }
        }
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
        public GameObject hitEffectPrefab = Mod.hitEffectpr;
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
                }
            }

            collision.gameObject.GetComponent<DestroyableBehaviour>()?.Break();
        }

        private void CreateHitEffect(Vector2 position, float impactForce)
        {
            if (hitEffectPrefab != null)
            {
                float scale = Mathf.Clamp(impactForce / 5f, 0.5f, 3f);
                foreach (var effect in new[] { hitEffectPrefab })
                {
                    var e = Instantiate(effect, transform.position, Quaternion.identity);
                    e.transform.localScale = Vector3.one * scale;
                }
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

    public class RulersHand : MonoBehaviour
{
    public float raycastDistance = 20f;
    public float pullStrength = 50f;
    public LayerMask collisionMask;
    public float precisionThreshold = 0.1f;
    public Vector2 startPosition = new Vector2(0f, -0.5f);
    public Vector2 direction = new Vector2(0f, -10f);
    public Color color = Color.red;
    public MageSystem mageSystem;

    private float manaTickTimer = 0f;
    private float manaTickInterval = 0.1f;
    private float manaCostPerTick = 20f;

    private Rigidbody2D rb;
    private Vector2 initialOffset;
    private Transform head;
    private bool isGrabbing = false;

    private List<GameObject> glowObjects = new List<GameObject>();

    private Vector2 StartPosition => transform.TransformPoint(startPosition);
    private Vector2 Direction => transform.TransformDirection(direction).normalized;

    public void Start()
    {
        head = transform.root.transform.Find("Head");
        if (head == null)
        {
            GameObject headObject = GameObject.Find("Head");
            if (headObject != null)
                head = headObject.transform;
        }

        if (head != null)
        {
            mageSystem = head.GetComponent<MageSystem>();
            if (mageSystem == null)
            {
                mageSystem = head.gameObject.AddComponent<MageSystem>();
                mageSystem.initalmage = 2000f;
                mageSystem.mage = 2000f;
                mageSystem.mageplus = 10f;
            }
        }
    }

    private void Update()
    {
        bool isActivationKeyHeld = InputSystem.Held("chestnutspecialactivation") &&
                                    SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>());
        bool isActivationKeyPressed = InputSystem.Down("chestnutspecialactivation") &&
                                    SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>());

        if (isActivationKeyPressed)
        {
            TryUse();
        }

        if (isActivationKeyHeld && isGrabbing)
        {
            TryUseContinuous();
        }
        else if (!isActivationKeyHeld && isGrabbing)
        {
            ReleaseTarget();
        }

        if (isGrabbing && rb == null)
        {
            isGrabbing = false;
            DestroyGlow();
        }
    }

    public void TryUse()
    {
        if (isGrabbing)
        {
            ReleaseTarget();
            return;
        }

        collisionMask = LayerMask.GetMask("Objects");
        RaycastHit2D hit = Physics2D.Raycast(StartPosition, Direction, raycastDistance, collisionMask);

        if (hit.collider != null && hit.rigidbody != null && hit.rigidbody.bodyType != RigidbodyType2D.Static && mageSystem.minus(50f))
        {
            rb = hit.rigidbody;
            initialOffset = rb.position - (Vector2)transform.position;
            isGrabbing = true;
            CreateGlowOnAllParts(rb.transform.root);
        }
    }

    public void TryUseContinuous()
    {
        if (rb == null)
        {
            if (isGrabbing)
            {
                ReleaseTarget();
            }
            else
            {
                DestroyGlow();
            }
            return;
        }

        manaTickTimer += Time.deltaTime;

        if (manaTickTimer >= manaTickInterval)
        {
            manaTickTimer = 0f;

            if (!mageSystem.minus(manaCostPerTick))
            {
                DestroyGlow();
                ReleaseTarget();
                return;
            }
        }

        Grab();
    }

    private void Grab()
    {
        if (rb != null)
        {
            Vector2 targetPosition = (Vector2)transform.position + Direction * initialOffset.magnitude;
            Vector2 directionToMove = targetPosition - rb.position;
            float currentDistance = directionToMove.magnitude;

            if (currentDistance > precisionThreshold)
            {
                Vector2 force = directionToMove.normalized * pullStrength;
                rb.AddForce(force - rb.velocity * 1f);
            }
            else
            {
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            UpdateGlowPositions();
        }
    }

    private void ReleaseTarget()
    {
        if (isGrabbing || rb != null)
        {
            rb = null;
            isGrabbing = false;
            DestroyGlow();
        }
    }

    private void CreateGlowOnAllParts(Transform root)
    {
        DestroyGlow();

        foreach (var part in root.GetComponentsInChildren<Rigidbody2D>())
        {
            var glow = ModAPI.CreateLight(part.transform, color, 5, 1);
            glow.Color = color;
            glow.Brightness = 1.5f;
            glow.Radius = 0.5f;
            glow.transform.localPosition = Vector3.zero;

            glowObjects.Add(glow.gameObject);
        }
    }

    private void UpdateGlowPositions()
    {
        for (int i = glowObjects.Count - 1; i >= 0; i--)
        {
            if (glowObjects[i] == null)
            {
                glowObjects.RemoveAt(i);
            }
        }
    }

    private void DestroyGlow()
    {
        foreach (var glow in glowObjects)
        {
            if (glow != null) GameObject.Destroy(glow);
        }

        glowObjects.Clear();
    }

    private void OnDestroy()
    {
        DestroyGlow();
    }
}

public class Fly : MonoBehaviour
{
    private PhysicalBehaviour phys;
    private bool isFlying = false;
    public SpriteRenderer armSprite;
    private float rotationAngle = 0f;
    private bool rotatingForward = true;
    private Coroutine rotationCoroutine;
    public float speed = 50f;
    bool hasPlayedSound = false;
    Transform upper;

    void Start()
    {
        upper = transform.Find("Body/UpperBody");

        var armObject = new GameObject("Arm");
        armObject.transform.SetParent(upper);
        armObject.transform.localPosition = new Vector3(-0.1f, 0f, 0f);
        armObject.transform.localRotation = Quaternion.identity;
        armObject.transform.localScale = Vector3.one;

        armSprite = armObject.AddComponent<SpriteRenderer>();
        armSprite.sprite = Mod.sad;
        armSprite.sortingLayerName = "Foreground";
        armSprite.sortingOrder = GetComponent<SpriteRenderer>().sortingOrder;

        AddContextMenuOption();
    }

    private void AddContextMenuOption()
    {
        var head = transform.root.transform.Find("Head");
        if (head != null)
        {
            head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                "setSpeed",
                "Set Speed",
                "set speed of ant king",
                delegate
                {
                    Utils.OpenTextInputDialog<PhysicalBehaviour>($"{speed}",
                        head.gameObject.GetComponent<PhysicalBehaviour>(),
                        (phys, input) =>
                        {
                            if (float.TryParse(input.Trim(), out float newSize))
                            {
                                if (newSize < 400f)
                                {
                                    speed = newSize;
                                }
                            }
                        },
                        "Set Speed",
                        "Speed"
                    );
                }
            ));
        }
    }

    public void StopFlying()
    {
        SetFlyState(1f, false);
    }

    void Update()
    {
        bool isActivationKeyHeld = InputSystem.Held("chestnutspecialactivation") && 
                                SelectionController.Main.SelectedObjects.Contains(upper.gameObject.GetComponent<PhysicalBehaviour>());

        if (isFlying)
        {
            StartCoroutine(Slowdown());
            if (rotationCoroutine == null)
            {
                rotationCoroutine = StartCoroutine(RotateSprite());
                StartCoroutine(ResetRotation());
            }

            if (InputSystem.Held("chestnutspecialactivation"))
            {
                PullTowardsMouse();
            }
        }
        else if (rotationCoroutine != null)
        {
            StopCoroutine(rotationCoroutine);
            rotationCoroutine = null;
        }

        if (isActivationKeyHeld && !hasPlayedSound)
        {
            ToggleFly();
        }

        if (!isActivationKeyHeld)
        {
            hasPlayedSound = false;
        }
    }

    private void ToggleFly()
    {
        SetFlyState(isFlying ? 1f : 0f, !isFlying);
    }

    private void SetFlyState(float gravityScale, bool enableFlying)
    {
        foreach (var pb in GetComponentsInChildren<PhysicalBehaviour>())
        {
            if (pb != null)
            {
                pb.rigidbody.gravityScale = gravityScale;
                pb.InitialGravityScale = gravityScale;
            }
        }
        isFlying = enableFlying;
    }

    private IEnumerator Slowdown()
    {
        foreach (var pb in GetComponentsInChildren<PhysicalBehaviour>())
        {
            if (pb != null)
            {
                pb.rigidbody.velocity *= 0.95f;
                yield return null;
            }
        }
    }

    private IEnumerator RotateSprite()
    {
        float flipRotation = gameObject.transform.root.transform.localScale.x;
        float rotationStep = 30f;
        float maxRotation = 135f;

        while (isFlying)
        {
            if (rotatingForward)
            {
                if (flipRotation > 0)
                {
                    rotationAngle -= rotationStep;

                    if (rotationAngle >= maxRotation)
                    {
                        rotationAngle = maxRotation;
                        rotatingForward = false;
                    }
                }
                else
                {
                    rotationAngle += rotationStep;
                    if (rotationAngle >= -maxRotation)
                    {
                        rotationAngle = -maxRotation;
                        rotatingForward = false;
                    }
                }
            }
            else
            {
                if (flipRotation > 0)
                {
                    rotationAngle += rotationStep;
                    if (rotationAngle >= 0)
                    {
                        rotationAngle = 0;
                        rotatingForward = true;
                    }
                }
                else
                {
                    rotationAngle -= rotationStep;
                    if (rotationAngle >= 0)
                    {
                        rotationAngle = 0;
                        rotatingForward = true;
                    }
                }
            }
            
            armSprite.transform.localRotation = Quaternion.Euler(0, 0, rotationAngle);
            yield return new WaitForSeconds(0.05f);
        }
    }

    private IEnumerator ResetRotation()
    {
        while (Mathf.Abs(rotationAngle) > 0.1f)
        {
            rotationAngle = Mathf.Lerp(rotationAngle, 0, 0.1f);
            armSprite.transform.localRotation = Quaternion.Euler(0, 0, rotationAngle);
            yield return new WaitForSeconds(0.01f);
        }
        rotationAngle = 0f;
    }

    private void PullTowardsMouse()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        GameObject mb = transform.Find("Body").Find("UpperBody").gameObject;
        Rigidbody2D mbrb = mb.GetComponent<Rigidbody2D>();

        Vector2 mousePos2D = new Vector2(mouseWorldPos.x, mouseWorldPos.y);

        Vector2 direction = (mousePos2D - mbrb.position).normalized;

        mbrb.MovePosition(mbrb.position + direction * speed * Time.deltaTime);
    }
}

public class FlySpeedChanger : MonoBehaviour
{
    void Start()
    {
        AddContextMenuOption();
    }

    private void AddContextMenuOption()
    {
        var head = transform.root.transform.Find("Head");
        if (head != null)
        {
            var contextMenu = head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions;
            contextMenu.Buttons.Add(CreateSetSpeedButton());
        }
    }

    private ContextMenuButton CreateSetSpeedButton()
    {
        var head = transform.root.transform.Find("Head");
        return new ContextMenuButton(
            "setSpeed",
            "Set Speed",
            "set speed of ant king",
            delegate
            {
                Utils.OpenTextInputDialog<PhysicalBehaviour>($"{gameObject.GetComponent<PersonBehaviour>().gameObject.GetComponent<Fly>().speed}",
                    head.gameObject.GetComponent<PhysicalBehaviour>(),
                    (phys, input) =>
                    {
                        if (float.TryParse(input.Trim(), out float newSize))
                        {
                            gameObject.GetComponent<PersonBehaviour>().gameObject.GetComponent<Fly>().speed = Mathf.Clamp(newSize, 0f, 400f);
                        }
                    },
                    "Set Speed",
                    "Speed"
                );
            }
        );
    }
}

public class AntmanPower : MonoBehaviour
{
    private Vector3 startSize = new Vector3(1f, 1f, 1f);
    public Vector3 outSize = new Vector3(1.5f, 1.5f, 1.5f);
    private bool dead = false;
    private Collider2D[] objectColliders;
    private bool changing = false;
    private bool changed = false;
    public AudioSource audioSource;
    private float initialMass;
    private float health;
    private float breakingThreshold;
    private float vitality;
    private float baseStrength;

    private void Start()
    {
        objectColliders = FindObjectsOfType<Collider2D>();
    
        foreach (LimbBehaviour limb in gameObject.transform.root.GetComponent<PersonBehaviour>().Limbs)
        {
            var phys = limb.GetComponent<PhysicalBehaviour>();
        
            initialMass = phys.InitialMass;
            health = limb.Health;
            breakingThreshold = limb.BreakingThreshold;
            vitality = limb.Vitality;
            baseStrength = limb.BaseStrength;
        }

        var head = transform.root.transform.Find("Head");
        if (head != null)
        {
            Debug.Log("Adding UseEventTrigger...");
            UseEventTrigger useEventTrigger = head.gameObject.AddComponent<UseEventTrigger>();
            useEventTrigger.Action = () =>
            {
                Debug.Log("Trigger Action activated.");
                if (!changing)
                {
                    TriggerAction();
                }
            };
        }
        else
        {
            Debug.LogError("FrontArm/LowerArmFront not found!");
        }
    
        AddContextMenuOption();
    }

    private void TriggerAction()
    {
        Debug.Log("TriggerAction() activated.");
        StartCoroutine(SpawnStand());
        if (!changed)
        {
            Debug.Log("Shrinking object...");
            StartCoroutine(Shrinking(gameObject.transform, outSize, 2.0f));
            changed = true;
        }
        else
        {
            Debug.Log("Expanding object...");
            StartCoroutine(Shrinking(gameObject.transform, startSize, 2.0f));
            changed = false;
        }
    }

    private void AddContextMenuOption()
    {
        var head = transform.root.transform.Find("Head");
        if (head != null)
        {

            head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                "setOutSize",
                "Set Out Size",
                "Set the scale for shrinking",
                delegate
                {
                    Utils.OpenTextInputDialog<PhysicalBehaviour>($"{outSize.x}",
                        head.gameObject.GetComponent<PhysicalBehaviour>(),
                        (phys, input) =>
                        {
                            if (float.TryParse(input.Trim(), out float newSize))
                            {
                                if (newSize < 2f || newSize > 0.5f)
                                {
                                    outSize = new Vector3(newSize, newSize, newSize);
                                }
                                ModAPI.Notify($"OutSize set to: {newSize}");
                            }
                            else
                            {
                                ModAPI.Notify("Invalid input. Please enter a single number.");
                            }
                        },
                        "Set Shrink Size",
                        "Out Size"
                    );
                }
            ));
            Debug.Log("ContextMenuButton added.");
        }
        else
        {
            Debug.LogError("Head not found!");
        }
    }

    private IEnumerator SpawnStand()
    {
        SyncLimbsWithStand();

        yield return new WaitForSeconds(0.2f);
    }

    private void SyncLimbsWithStand()
    {
        var summonerLimbs = transform.root.GetComponent<PersonBehaviour>()?.Limbs;

        for (int i = 0; i < summonerLimbs.Length; i++)
        {
            var limb = summonerLimbs[i];
            var phys = limb.GetComponent<PhysicalBehaviour>();
            float scale = limb.transform.localScale.x;
            float mul = Mathf.Pow(10000, scale);
            float multi = Mathf.Pow(10, scale);
            float multiplier = Mathf.Pow(2, scale);

            if (scale > 1)
            {
                limb.InitialHealth = health * multiplier * multi;
                limb.Health = limb.InitialHealth;
                limb.BreakingThreshold = breakingThreshold * multiplier * multi * mul;
                limb.Vitality = vitality * multiplier ;
                limb.BaseStrength = baseStrength * multiplier;

                if (phys != null)
                {
                    phys.InitialMass = initialMass * multiplier;
                    phys.TrueInitialMass = initialMass * multiplier;
                    phys.rigidbody.mass = initialMass * multiplier;
                }
            }
            else if (scale < 1)
            {
                limb.Health = health;
                limb.InitialHealth = health;
                limb.BreakingThreshold = breakingThreshold;
                limb.Vitality = vitality * scale;
                limb.BaseStrength = baseStrength * scale;

                if (phys != null)
                {
                    phys.InitialMass = initialMass * (multiplier / 2);
                    phys.TrueInitialMass = initialMass * (multiplier / 2);
                    phys.rigidbody.mass = initialMass * (multiplier / 2);
                }
            }
            else
            {
                limb.Health = health;
                limb.InitialHealth = health;
                limb.BreakingThreshold = breakingThreshold;
                limb.Vitality = vitality;
                limb.BaseStrength = baseStrength;

                if (phys != null)
                {
                    phys.InitialMass = initialMass;
                    phys.TrueInitialMass = initialMass;
                    phys.rigidbody.mass = initialMass;
                }
            }
        }
    }

    public IEnumerator Shrinking(Transform targetObject, Vector3 newSize, float changeDuration)
    {
        changing = true;

        var personBehaviour = targetObject.GetComponent<PersonBehaviour>();
        if (personBehaviour == null)
        {
            Debug.LogError("PersonBehaviour not found on targetObject!");
            changing = false;
            yield break;
        }

        var limbs = personBehaviour.Limbs;
        Vector3[] initialSizes = limbs.Select(limb => limb.transform.localScale).ToArray();

        foreach (var limb in limbs)
        {
            var joint = limb.GetComponent<HingeJoint2D>();
            if (joint != null)
            {
                joint.autoConfigureConnectedAnchor = false;
            }
        }

        float elapsedTime = 0f;

        while (elapsedTime < changeDuration)
        {
            float t = elapsedTime / changeDuration;

            for (int i = 0; i < limbs.Length; i++)
            {
                limbs[i].transform.localScale = Vector3.Lerp(initialSizes[i], newSize, t);
            }

            yield return null;
            elapsedTime += Time.deltaTime;

            if (IsHeadAlive())
            {
                heal();
            }
        }

        for (int i = 0; i < limbs.Length; i++)
        {
            limbs[i].transform.localScale = newSize;
        }

        changing = false;
    }

    void heal()
    {
        foreach (LimbBehaviour limb in gameObject.transform.root.GetComponent<PersonBehaviour>().Limbs)
        {
            limb.HealBone();
            limb.Person.BrainDamaged = false;
            limb.Person.Braindead = false;
            limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
            limb.Person.SeizureTime = 0f;
            limb.BruiseCount = 0;
            limb.Numbness = 0f;
            limb.CirculationBehaviour.StabWoundCount = 0;
            limb.Person.BrainDamagedTime = 0f;
            limb.CirculationBehaviour.BloodFlow = 1f;
            limb.CirculationBehaviour.GunshotWoundCount = 0;
            limb.Health = limb.InitialHealth;
            limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), Mathf.Max(0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType())));
            limb.CirculationBehaviour.HealBleeding();
        }
    }

    private bool IsHeadAlive()
    {
        var head = transform.Find("Head");
        if (head == null) return false;

        return head.GetComponent<LimbBehaviour>()?.IsConsideredAlive ?? false;
    }
}
public class MageSystem : MonoBehaviour
{
    public float mage = 1000f;
    public float initalmage = 1000f;
    public float mageplus = 10f;
    public Color color = new Color(0.408f, 0.752f, 0.9f);

    private TextMeshPro text;
    private GameObject textObject;
    private GameObject fillBarContainer;
    private GameObject fillBar;
    private Transform head;

    void Start()
    {
        head = transform.root.Find("Head");
        InitializeTextDisplay();
        InitializeFillBar();
        mage = initalmage;
        StartCoroutine(RegenerateMana());
    }

    private void InitializeTextDisplay()
    {
        textObject = new GameObject("TextDisplay");
        PersonBehaviour person = transform.root.GetComponent<PersonBehaviour>();

        if (person?.Limbs?.Length > 0 && person.Limbs[0] != null)
        {
            textObject.transform.SetParent(person.Limbs[0].transform);
            textObject.transform.localPosition = new Vector3(0f, 0.4f);

            if (transform.root.transform.localScale.x < 0)
            {
                textObject.transform.localScale = new Vector3(-0.01f, 0.01f, 0.01f);
            }
            else
            {
                textObject.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
            }
            textObject.transform.rotation = transform.rotation;

            text = textObject.AddComponent<TextMeshPro>();
            textObject.AddComponent<ExistInDetailView>();
            text.text = "";
            text.alignment = TextAlignmentOptions.Center;
            text.color = color;
        }
        else
        {
            Destroy(textObject);
            textObject = null;
        }
    }

    private void InitializeFillBar()
    {
        fillBarContainer = new GameObject("FillBarContainer");
        fillBarContainer.transform.SetParent(transform);
        fillBarContainer.transform.localPosition = new Vector3(0f, 0.5f);
        fillBarContainer.transform.localScale = new Vector3(0.03f, 0.02f, 0.02f);
        fillBarContainer.transform.rotation = transform.rotation;
        fillBarContainer.AddComponent<ExistInDetailView>();

        fillBar = CreateBarSegment("FillBar", new Vector3(30f, 3f, 0.2f), color);
        GameObject barBackground = CreateBarSegment("BarBackground", new Vector3(30f, 3f, 0.1f), new Color(0.2f, 0.2f, 0.2f, 0.8f));
    }

    private GameObject CreateBarSegment(string name, Vector3 scale, Color color)
    {
        GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
        segment.name = name;
        segment.AddComponent<ExistInDetailView>();
        segment.transform.SetParent(fillBarContainer.transform);
        segment.transform.localPosition = Vector3.zero;
        segment.transform.localScale = scale;
        SetRendererColor(segment, color);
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
            text.text = $"MP: {(int)mage}/{(int)initalmage}";
        }

        if (!IsAlive())
        {
            mage = 0f;
        }

        UpdateFillBar();
    }

    private bool IsAlive()
    {
        return head?.GetComponent<LimbBehaviour>()?.IsConsideredAlive ?? false;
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
        float adjustedCost = cost;
        if (mage >= adjustedCost)
        {
            mage -= adjustedCost;
            Debug.Log($"Мана уменьшена на {adjustedCost}. Осталось маны: {mage}");
            return true;
        }
        Debug.Log($"Недостаточно маны. Требуется: {adjustedCost}, доступно: {mage}");
        return false;
    }
}

public class ShadowForm : MonoBehaviour
{
    public static Material shadowMaterial;
    void Start()
    {
        if (gameObject.name == "Iron") return;

        SpriteRenderer[] spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            if (spriteRenderer.sprite != null && spriteRenderer.sprite.texture != null)
            {
                spriteRenderer.material = shadowMaterial;
            }
        }
        foreach (LineRenderer lineRenderer in GetComponentsInChildren<LineRenderer>())
        {
            var tex = lineRenderer.material.mainTexture;
            lineRenderer.material = shadowMaterial;
            lineRenderer.material.mainTexture = tex;
        }

        PersonBehaviour person = GetComponent<PersonBehaviour>();
        person.gameObject.AddComponent<SmokeReveal>();

        MUtil.ColorHelper.ChangeBruiseColor(person, Mod.BasicColor.Blue);
        MUtil.ColorHelper.ChangeBloodColor(person, Mod.BasicColor.Blue);
    }


}

    public class SmokeReveal : MonoBehaviour
    {
        [System.Serializable]
        public class SmokeLerp
        {
            public Transform smokeTransform;
            public Vector3 start;
            public Vector3 end;
            public float t;
            public float duration;
            public SpriteRenderer limbRenderer;
        }

        public static GameObject smokePrefab;
        public int smokesPerLimb = 3;
        public float smokeInterval = 0.05f;
        public float limbInterval = 0.3f;
        public float smokeLerpDuration = 0.1f;
        public float yGroupingThreshold = 0.05f;

        private List<SpriteRenderer> limbRenderers;
        private List<List<SpriteRenderer>> groupedLimbs;
        private Vector3 lowestLimbPos;

        private List<ParticleSystem> allSpawnedSmokes = new List<ParticleSystem>();

        void Start()
        {
            foreach (var r in GetComponentsInChildren<SpriteRenderer>())
            {
                if (r.GetComponent<Rigidbody2D>() != null)
                {
                    r.gameObject.AddComponent<FreezeBehaviour>();
                }
            }

            foreach (var line in GetComponentsInChildren<LineRenderer>())
            {
                line.enabled = false;
            }

            var renderersArray = GetComponentsInChildren<SpriteRenderer>();
            var renderersList = new List<SpriteRenderer>(renderersArray);
            renderersList.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));
            limbRenderers = renderersList;

            groupedLimbs = new List<List<SpriteRenderer>>();
            foreach (var r in limbRenderers)
            {
                bool added = false;
                foreach (var group in groupedLimbs)
                {
                    if (Mathf.Abs(group[0].transform.position.y - r.transform.position.y) < yGroupingThreshold)
                    {
                        group.Add(r);
                        added = true;
                        break;
                    }
                }
                if (!added)
                    groupedLimbs.Add(new List<SpriteRenderer> { r });
            }

            if (limbRenderers.Count > 0)
                lowestLimbPos = limbRenderers[0].transform.position;

            foreach (var r in limbRenderers)
                r.enabled = false;

            StartCoroutine(RevealSequence());
        }

        void OnDestroy()
        {
            foreach (var smoke in allSpawnedSmokes)
            {
                if (smoke != null)
                    Destroy(smoke.gameObject);
            }
        }

        IEnumerator RevealSequence()
        {
            foreach (var group in groupedLimbs)
            {
                for (int s = 0; s < smokesPerLimb; s++)
                {
                    List<SmokeLerp> lerps = new List<SmokeLerp>();
                    foreach (var limb in group)
                    {
                        var smokeObj = Instantiate(smokePrefab, lowestLimbPos, Quaternion.identity).GetComponent<ParticleSystem>();

                        smokeObj.Play();
                        var smokeRenderer = smokeObj.GetComponent<ParticleSystemRenderer>();
                        smokeRenderer.sortingLayerName = "Foreground";
                        smokeRenderer.sortingOrder = 100;

                        allSpawnedSmokes.Add(smokeObj);

                        lerps.Add(new SmokeLerp
                        {
                            smokeTransform = smokeObj.transform,
                            start = lowestLimbPos,
                            end = limb.transform.position,
                            t = 0f,
                            duration = smokeLerpDuration,
                            limbRenderer = limb
                        });
                    }

                    float t = 0f;
                    while (t < smokeLerpDuration)
                    {
                        t += Time.deltaTime;
                        foreach (var lerp in lerps)
                        {
                            float lerpT = Mathf.Clamp01(t / lerp.duration);
                            lerp.smokeTransform.position = Vector3.Lerp(lerp.start, lerp.end, lerpT);
                        }
                        yield return null;
                    }

                    yield return new WaitForSeconds(smokeInterval);
                }

                foreach (var limb in group)
                    limb.enabled = true;

                yield return new WaitForSeconds(limbInterval);
            }

            foreach (var smoke in allSpawnedSmokes)
            {
                if (smoke != null)
                {
                    smoke.Stop();
                    Destroy(smoke.gameObject, 5.5f);
                }
            }

            foreach (var r in GetComponentsInChildren<SpriteRenderer>())
            {
                if (r.GetComponent<LimbBehaviour>() != null)
                {
                    CreateAuraForBodyPart(r.gameObject);
                }

                if (r.GetComponent<Rigidbody2D>() != null)
                {
                    Destroy(r.GetComponent<FreezeBehaviour>());
                }
            }

            foreach (var line in GetComponentsInChildren<LineRenderer>())
            {
                line.enabled = true;
            }

            allSpawnedSmokes.Clear();
        }

        private void CreateAuraForBodyPart(GameObject bodyPart)
        {
            var particles = Instantiate(Aura.auramagicPrefab, bodyPart.transform.position, Quaternion.identity, bodyPart.transform);
            var ps = particles.GetComponent<ParticleSystem>();
            var psr = particles.GetComponent<ParticleSystemRenderer>();

            var semiTransparentColor = new Color(0.05f, 0.36f, 1f, 0.2f);

            foreach (var subPs in particles.GetComponentsInChildren<ParticleSystem>(true))
            {
                var main = subPs.main;
                main.startColor = semiTransparentColor;
            }

            foreach (var subPsr in particles.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                if (subPsr.material != null)
                    subPsr.material.color = semiTransparentColor;
            }

            var skinHandler = bodyPart.GetComponent<SkinMaterialHandler>();
            if (skinHandler != null && skinHandler.renderer != null)
            {
                psr.sortingOrder = skinHandler.renderer.sortingOrder + 1;
            }

            psr.sortingLayerName = "Foreground";

            foreach (var childPsr in particles.GetComponentsInChildren<ParticleSystemRenderer>())
            {
                childPsr.sortingOrder = psr.sortingOrder;
                childPsr.sortingLayerName = psr.sortingLayerName;
                childPsr.transform.localRotation = Quaternion.identity;
                childPsr.transform.localPosition = Vector3.zero;
            }

            var explosionEffect = psr.transform.Find("ex");
            var glowEffect = psr.transform.Find("Glow");

            if (explosionEffect != null)
                explosionEffect.GetComponent<ParticleSystem>().playOnAwake = false;

            var subEmitters = ps.subEmitters;
            for (int i = subEmitters.subEmittersCount - 1; i >= 0; i--)
                subEmitters.RemoveSubEmitter(i);

            void AddIfFound(string name, ParticleSystemSubEmitterProperties props)
            {
                var effect = explosionEffect?.Find(name);
                if (effect != null)
                {
                    subEmitters.AddSubEmitter(effect.GetComponent<ParticleSystem>(), ParticleSystemSubEmitterType.Collision, props);
                }
            }

            AddIfFound("Smoke (1)", ParticleSystemSubEmitterProperties.InheritSize);
            AddIfFound("Sparks", ParticleSystemSubEmitterProperties.InheritSize);

            if (glowEffect != null)
            {
                subEmitters.AddSubEmitter(
                    glowEffect.GetComponent<ParticleSystem>(),
                    ParticleSystemSubEmitterType.Collision,
                    ParticleSystemSubEmitterProperties.InheritColor | ParticleSystemSubEmitterProperties.InheritSize
                );

                var glowPs = glowEffect.GetComponent<ParticleSystem>();
                var main = glowPs.main;
                var startColor = main.startColor.color;
                startColor.a = 0.1f;
                main.startColor = startColor;

                var col = glowPs.colorOverLifetime;
                col.enabled = false;
            }

            ps.Play();

            StartCoroutine(StopAndDestroy(ps, 3f, 10f));
        }

        IEnumerator StopAndDestroy(ParticleSystem ps, float stopTime, float destroyTime)
        {
            yield return new WaitForSeconds(stopTime);

            float elapsed = 0f;
            var duration = destroyTime;
            var particleSystems = ps.GetComponentsInChildren<ParticleSystem>(true);
            var originalColors = new List<Color>();

            foreach (var p in particleSystems)
            {
                originalColors.Add(p.main.startColor.color);
            }

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                for (int i = 0; i < particleSystems.Length; i++)
                {
                    var main = particleSystems[i].main;
                    var color = originalColors[i];
                    color.a = Mathf.Lerp(color.a, 0f, t);
                    main.startColor = color;
                }
                elapsed += Time.deltaTime;
                yield return null;
            }

            foreach (var p in particleSystems)
            {
                var main = p.main;
                var color = main.startColor.color;
                color.a = 0f;
                main.startColor = color;
            }

            Destroy(ps.gameObject);
        }
    }

    public class Aura : MonoBehaviour
{
    private bool active = false;
    public Color flameColor = Color.white;
    private PersonBehaviour person;
    private GameObject colorWheel;
    public static GameObject auramagicPrefab;
    private List<ParticleSystem> bodyPartAuras = new List<ParticleSystem>();
    private bool keyPreviouslyDown = false;

    void Start()
    {
        person = gameObject.GetComponent<PersonBehaviour>();

        foreach (var limb in person.Limbs)
        {
            CreateAuraForBodyPart(limb.gameObject);
        }

        AddAuraColorChangeContextMenu();
    }

    private void AddAuraColorChangeContextMenu()
    {
        ContextMenuButton changeColorBtn = new ContextMenuButton(
            "Change Aura Color",
            "Change Aura Color",
            "Change the aura's color.",
            () => {
                OpenColourInputDialog(this.flameColor, "Aura color", "Set aura color", this, (Aura auraInstance, Color selectedColor) =>
                {
                    Color.RGBToHSV(selectedColor, out float h, out float s, out float v);
                    selectedColor = Color.HSVToRGB(h, s, Mathf.Max(0.01f, v));
                    auraInstance.flameColor = selectedColor;
                    auraInstance.ApplyColorToAllAuras();
                });
            }
        );

        person.Limbs[2].GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(changeColorBtn);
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

    private void ApplyColorToAllAuras()
    {
        Color semiTransparentColor = new Color(flameColor.r, flameColor.g, flameColor.b, 0.25f);

        foreach (var psRoot in bodyPartAuras)
        {
            if (psRoot == null) continue;

            foreach (var ps in psRoot.GetComponentsInChildren<ParticleSystem>(true))
            {
                var main = ps.main;
                main.startColor = semiTransparentColor;
            }

            foreach (var psr in psRoot.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                if (psr.material != null)
                {
                    psr.material.color = semiTransparentColor;
                }
            }

            if (active && psRoot.isPlaying)
            {
                psRoot.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                psRoot.Play();
            }
        }
    }

    private void CreateAuraForBodyPart(GameObject bodyPart)
    {
        var particles = GameObject.Instantiate(auramagicPrefab, bodyPart.transform.position, Quaternion.identity, bodyPart.transform);
        ParticleSystem ps = particles.GetComponent<ParticleSystem>();
        ParticleSystemRenderer psr = particles.GetComponent<ParticleSystemRenderer>();

        Color semiTransparentColor = new Color(flameColor.r, flameColor.g, flameColor.b, 0.25f);

        foreach (var subPs in particles.GetComponentsInChildren<ParticleSystem>(true))
        {
            var main = subPs.main;
            main.startColor = semiTransparentColor;
        }

        foreach (var subPsr in particles.GetComponentsInChildren<ParticleSystemRenderer>(true))
        {
            if (subPsr.material != null)
            {
                subPsr.material.color = semiTransparentColor;
            }
        }

        SkinMaterialHandler skinHandler = bodyPart.GetComponent<SkinMaterialHandler>();
        if (skinHandler != null && skinHandler.renderer != null)
        {
            psr.sortingOrder = skinHandler.renderer.sortingOrder + 99;
        }

        psr.sortingLayerName = "Foreground";;

        foreach (var childPsr in particles.GetComponentsInChildren<ParticleSystemRenderer>())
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
        for (int i = 0; i < subEmitters.subEmittersCount; i++)
        {
            subEmitters.RemoveSubEmitter(i);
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

        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        bodyPartAuras.Add(ps);
    }

    void Update()
    {
        bool isActivationKeyHeld = InputSystem.Held("chestnutspecialactivation") &&
                                   SelectionController.Main.SelectedObjects.Contains(person.Limbs[2].GetComponent<PhysicalBehaviour>());

        if (isActivationKeyHeld && !keyPreviouslyDown)
        {
            if (active)
            {
                EndEffect();
            }
            else
            {
                StartEffect();
            }
        }

        keyPreviouslyDown = isActivationKeyHeld;
    }

    private void StartEffect()
    {
        active = true;
        foreach (var aura in bodyPartAuras)
        {
            if (aura != null)
            {
                aura.Play();
            }
        }
    }

    private void EndEffect()
    {
        active = false;
        foreach (var aura in bodyPartAuras)
        {
            if (aura != null)
            {
                aura.Stop();
            }
        }
    }

    void OnDestroy()
    {
        EndEffect();
    }
}
    public class Invisible : MonoBehaviour
    {
        private Dictionary<SpriteRenderer, Color> originalColors = new Dictionary<SpriteRenderer, Color>();
        private bool hasPlayedSound = false;
        private bool isInvisible = false;
        private SpriteRenderer[] spriteRenderers;
        private float fadeDuration = 1.0f;
        private GameObject head;
        private MageSystem mageSystem;
        private PersonBehaviour person;

        private Cape cape;
        private LineRenderer capeLine;
        private Color originalCapeStartColor;
        private Color originalCapeEndColor;

        void Start()
        {
            Transform headTransform = transform.Find("Head");
            if (headTransform != null)
            {
                head = headTransform.gameObject;
                mageSystem = head.GetComponent<MageSystem>();
                if (mageSystem == null)
                {
                    mageSystem = head.AddComponent<MageSystem>();
                    mageSystem.initalmage = 9000f;
                    mageSystem.mage = 9000f;
                    mageSystem.mageplus = 10f;
                }
            }

            person = GetComponent<PersonBehaviour>();

            cape = GetComponentInChildren<Cape>();
            if (cape != null)
            {
                capeLine = cape.lineRenderer;
                if (capeLine != null)
                {
                    originalCapeStartColor = capeLine.startColor;
                    originalCapeEndColor = capeLine.endColor;
                }
            }
            else
            {
                Debug.LogWarning("Invisible: Компонент Cape не найден.");
            }
        }

        void Update()
        {
            bool isActivationKeyPressed = InputSystem.Down("chestnutspecialactivation") &&
                SelectionController.Main.SelectedObjects.Contains(person.Limbs[1].gameObject.GetComponent<PhysicalBehaviour>());

            if (isActivationKeyPressed && !hasPlayedSound)
            {
                spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
                originalColors.Clear();

                foreach (var sr in spriteRenderers)
                {
                    originalColors[sr] = sr.color;
                }

                if (isInvisible)
                {
                    Debug.Log("Попытка снова стать видимым");
                    StartCoroutine(FadeToVisible());
                }
                else if (mageSystem != null && mageSystem.minus(50f))
                {
                    Debug.Log("Попытка стать невидимым");
                    StartCoroutine(FadeToInvisible());
                }

                hasPlayedSound = true;
            }

            if (!isActivationKeyPressed)
            {
                hasPlayedSound = false;
            }
        }

        IEnumerator FadeToInvisible()
        {
            float elapsedTime = 0f;
            while (elapsedTime < fadeDuration)
            {
                float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
                Debug.Log("Установка альфы: " + alpha);

                foreach (var sr in spriteRenderers)
                {
                    if (sr != null && originalColors.ContainsKey(sr))
                    {
                        Color c = originalColors[sr];
                        sr.color = new Color(c.r, c.g, c.b, alpha);
                    }
                }

                if (cape != null)
                {
                    cape.SetCapeColor(new Color(1, 1, 1, alpha));
                }

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            foreach (var sr in spriteRenderers)
            {
                if (sr != null && originalColors.ContainsKey(sr))
                {
                    Color c = originalColors[sr];
                    sr.color = new Color(c.r, c.g, c.b, 0f);
                }
            }

            if (cape != null)
            {
                cape.SetCapeColor(new Color(1, 1, 1, 0f));
            }

            isInvisible = true;
            Debug.Log("Теперь невидим");
        }

        IEnumerator FadeToVisible()
        {
            float elapsedTime = 0f;
            while (elapsedTime < fadeDuration)
            {
                float alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
                Debug.Log("Установка альфы: " + alpha);

                foreach (var sr in spriteRenderers)
                {
                    if (sr != null && originalColors.ContainsKey(sr))
                    {
                        Color c = originalColors[sr];
                        sr.color = new Color(c.r, c.g, c.b, alpha);
                    }
                }

                if (cape != null)
                {
                    cape.SetCapeColor(new Color(1, 1, 1, alpha));
                }

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            foreach (var sr in spriteRenderers)
            {
                if (sr != null && originalColors.ContainsKey(sr))
                {
                    Color c = originalColors[sr];
                    sr.color = new Color(c.r, c.g, c.b, 1f);
                }
            }

            if (cape != null)
            {
                cape.SetCapeColor(new Color(1, 1, 1, 1f));
            }

            isInvisible = false;
            Debug.Log("Теперь видим");
        }
    }

    public class Scream : MonoBehaviour
    {
        private PersonBehaviour person;
        private Transform head;
        private MageSystem mageSystem;
        private float manaTickTimer = 0f;
        private float manaTickInterval = 0.1f;
        private float pushRadius = 9f;
        private float basePushForce = 0.1f;

        void Start()
        {
            head = transform.root.transform.Find("Head");
            if (head == null)
            {
                GameObject headObject = GameObject.Find("Head");
                if (headObject != null)
                {
                    head = headObject.transform;
                }
            }

            person = GetComponent<PersonBehaviour>();
            if (person == null)
            {
                person = GetComponentInParent<PersonBehaviour>();
                if (person == null)
                {
                    Debug.LogWarning("PersonBehaviour not found for Summuncoolguys!");
                }
            }

            if (head != null)
            {
                mageSystem = head.GetComponent<MageSystem>();
                if (mageSystem == null)
                {
                    mageSystem = head.gameObject.AddComponent<MageSystem>();
                    mageSystem.initalmage = 2000f;
                    mageSystem.mage = 2000f;
                    mageSystem.mageplus = 10f;
                }
            }
        }

        void Update()
        {
            bool isActivationKeyHeld = InputSystem.Held("chestnutspecialactivation") &&
                                        SelectionController.Main.SelectedObjects.Contains(person.Limbs[0].gameObject.GetComponent<PhysicalBehaviour>());
            bool isActivationKeyPressed = InputSystem.Down("chestnutspecialactivation") &&
                                           SelectionController.Main.SelectedObjects.Contains(person.Limbs[0].gameObject.GetComponent<PhysicalBehaviour>());

            manaTickTimer += Time.deltaTime;
            bool shouldConsumeMana = manaTickTimer >= manaTickInterval;

            if (isActivationKeyHeld && shouldConsumeMana)
            {
                manaTickTimer = 0f;

                var vapor = ModAPI.CreateParticleEffect("Vapor", person.Limbs[0].gameObject.transform.position);
                var eff = vapor.GetComponent<ParticleSystem>();
                var main = eff.main;
                main.startColor = new ParticleSystem.MinMaxGradient(Color.white);
                main.startSize = 30f;

                Collider2D[] colliders = Physics2D.OverlapCircleAll(person.Limbs[0].gameObject.transform.position, pushRadius);
                foreach (Collider2D collider in colliders)
                {
                    Rigidbody2D rb = collider.attachedRigidbody;
                    if (rb != null && !IsSelfLimb(rb))
                    {
                        float massFactor = Mathf.Max(rb.mass, 0.1f);
                        Vector2 direction = (collider.transform.position - person.Limbs[0].gameObject.transform.position);
                        float distance = direction.magnitude;
                        direction.Normalize();

                        float distanceFactor = Mathf.Pow(1f - Mathf.Clamp01(distance / pushRadius), 2f);
                        float adjustedForce = basePushForce * distanceFactor / massFactor;

                        rb.AddForce(direction * adjustedForce, ForceMode2D.Impulse);
                    }
                }
            }
        }

        private bool IsSelfLimb(Rigidbody2D rb)
        {
            foreach (var limb in person.Limbs)
            {
                if (limb.PhysicalBehaviour != null && limb.PhysicalBehaviour.rigidbody == rb)
                {
                    return true;
                }
            }
            return false;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, pushRadius);
        }
    }

public class PoisonResistance : MonoBehaviour
{
    private Coroutine healingCoroutine;

    void Update()
    {
        foreach (LimbBehaviour limb in gameObject.GetComponent<PersonBehaviour>().Limbs)
        {
            if (limb.SkinMaterialHandler.AcidProgress >= 0.6f)
            {
                if (healingCoroutine == null)
                {
                    healingCoroutine = StartCoroutine(HealOverTime());
                }
            }
        }
    }

    IEnumerator HealOverTime()
    {
        var limbs = gameObject.GetComponent<PersonBehaviour>().Limbs;

        while (true)
        {
            bool allClean = true;

            foreach (LimbBehaviour limb in limbs)
            {
                limb.SkinMaterialHandler.AcidProgress = Mathf.Max(0f, limb.SkinMaterialHandler.AcidProgress - 0.05f);
                limb.SkinMaterialHandler.RottenProgress = Mathf.Max(0f, limb.SkinMaterialHandler.RottenProgress - 0.05f);
                limb.GetComponent<PhysicalBehaviour>().BurnProgress = Mathf.Max(0f, limb.GetComponent<PhysicalBehaviour>().BurnProgress - 0.05f);

                if (limb.SkinMaterialHandler.AcidProgress > 0 ||
                    limb.SkinMaterialHandler.RottenProgress > 0 ||
                    limb.GetComponent<PhysicalBehaviour>().BurnProgress > 0)
                {
                    allClean = false;
                }
            }

            if (allClean)
            {
                healingCoroutine = null;
                yield break;
            }

            yield return new WaitForSeconds(0.1f);
        }
    }
}

public class FireResistance : MonoBehaviour
{
    [Header("Настройки защиты от огня")]
    public float healingRate = 5f;
    public float targetTemperature = 33f;

    private PersonBehaviour person;

    void Awake()
    {
        person = GetComponent<PersonBehaviour>();
    }

    void Update()
    {
        if (person == null || person.Limbs == null) return;

        foreach (var limb in person.Limbs)
        {
            ApplyFireResistance(limb);
        }
    }

    private void ApplyFireResistance(LimbBehaviour limb)
    {
        var phys = limb.PhysicalBehaviour;
        var skin = limb.SkinMaterialHandler;
        var properties = Instantiate(limb.PhysicalBehaviour.Properties);

        skin.RottenProgress = 0f;
        phys.BurnProgress = 0f;
        phys.BurnIntensity = 0f;
        phys.BurningProgressionMultiplier = 0f;
        phys.Temperature = targetTemperature;

        properties.Flammability = 0;

        if (phys.OnFire)
        {
            HealLimb(limb);
        }
    }

    private void HealLimb(LimbBehaviour limb)
    {
        limb.Health = Mathf.Min(limb.InitialHealth, limb.Health + healingRate * Time.deltaTime);
    }
}

public class BulletProof : MonoBehaviour
{
    private LimbBehaviour limb;
    private bool conscious = true;

    protected void Start()
    {
        limb = GetComponent<LimbBehaviour>();
    }

    protected void Update()
    {
		limb.LungsPunctured = false;
		limb.Person.Braindead = false;
        limb.Person.BrainDamaged = false;
        limb.ShotDamageMultiplier = -9999999f;
		limb.PhysicalBehaviour.BulletPenetration = false;
		limb.PhysicalBehaviour.Properties.ShotImpact = null;
		limb.PhysicalBehaviour.Properties.BulletSpeedAbsorptionPower = 0f;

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
