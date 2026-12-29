using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
    public class Mod : MonoBehaviour
    {

        public static AudioClip Wobble = ModAPI.LoadSound("Audio/Wiggle.wav");
        public static AudioClip Caught = ModAPI.LoadSound("Audio/Caught2.wav");
        public static AudioClip Catch = ModAPI.LoadSound("Audio/Catch.wav");
        public static AudioClip Release = ModAPI.LoadSound("Audio/Open.wav");
        public static AudioClip Healing = ModAPI.LoadSound("Audio/Healing.wav");

        public static Sprite Pokeball = ModAPI.LoadSprite("Art/Objects/Pokeball.png");
        public static Sprite PokeballActive = ModAPI.LoadSprite("Art/Objects/PokeballActive.png");
        public static Sprite[] Zaps =
        {
             ModAPI.LoadSprite("Art/Misc/ZapBig.png"),
             ModAPI.LoadSprite("Art/Misc/ZapBig2.png"),
             ModAPI.LoadSprite("Art/Misc/ZapBig3.png"),
             ModAPI.LoadSprite("Art/Misc/ZapBig4.png"),
             ModAPI.LoadSprite("Art/Misc/ZapBig5.png"),
    };

        public static void Main()
        {
            ModAPI.RegisterCategory("Pokemon", "Gotta catch 'em all", ModAPI.LoadSprite("icon.png"));

            #region Objects

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bowling Ball"),
                    NameOverride = "Poke Ball",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "A device for catching wild Pokemon. It is thrown like a ball at the target. It is designed as a capsule system.",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/PokeballT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Pokeball.png");
                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = ModAPI.FindSpawnable("Brick").Prefab.GetComponent<PhysicalBehaviour>().HoldingPositions;
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        foreach (var ObjectColliders in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(ObjectColliders);
                        }

                        CircleCollider2D circle = Instance.AddComponent<CircleCollider2D>();
                        PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.bounciness = 0.2f;
                        circle.sharedMaterial = mat;

                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.AddComponent<Pokeball>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bowling Ball"),
                    NameOverride = "Great Ball",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "A device for catching wild Pokemon. It is thrown like a ball at the target. It is designed as a capsule system. has a better chance then the Poke Ball",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/GreatballT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Greatball.png");
                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = ModAPI.FindSpawnable("Brick").Prefab.GetComponent<PhysicalBehaviour>().HoldingPositions;
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        foreach (var ObjectColliders in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(ObjectColliders);
                        }

                        CircleCollider2D circle = Instance.AddComponent<CircleCollider2D>();
                        PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.bounciness = 0.2f;
                        circle.sharedMaterial = mat;

                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.AddComponent<Pokeball>();
                        Instance.GetComponent<Pokeball>().CatchChance = 2;
                        Instance.GetComponent<Pokeball>().PokeballInactive = ModAPI.LoadSprite("Art/Objects/Greatball.png");
                        Instance.GetComponent<Pokeball>().PokeballActive = ModAPI.LoadSprite("Art/Objects/GreatballActive.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bowling Ball"),
                    NameOverride = "Ultra Ball",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "A device for catching wild Pokemon. It is thrown like a ball at the target. It is designed as a capsule system. has a better chance then the Great Ball",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/UltraballT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Ultraball.png");
                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = ModAPI.FindSpawnable("Brick").Prefab.GetComponent<PhysicalBehaviour>().HoldingPositions;
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        foreach (var ObjectColliders in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(ObjectColliders);
                        }

                        CircleCollider2D circle = Instance.AddComponent<CircleCollider2D>();
                        PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.bounciness = 0.2f;
                        circle.sharedMaterial = mat;

                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.AddComponent<Pokeball>();
                        Instance.GetComponent<Pokeball>().CatchChance = 1;
                        Instance.GetComponent<Pokeball>().PokeballInactive = ModAPI.LoadSprite("Art/Objects/Ultraball.png");
                        Instance.GetComponent<Pokeball>().PokeballActive = ModAPI.LoadSprite("Art/Objects/UltraballActive.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bowling Ball"),
                    NameOverride = "Master Ball",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "A device for catching wild Pokemon. It is thrown like a ball at the target. It is designed as a capsule system. It will capture any Pokemon first try.",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/MasterballT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Masterball.png");
                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = ModAPI.FindSpawnable("Brick").Prefab.GetComponent<PhysicalBehaviour>().HoldingPositions;
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        foreach (var ObjectColliders in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(ObjectColliders);
                        }

                        CircleCollider2D circle = Instance.AddComponent<CircleCollider2D>();
                        PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.bounciness = 0.2f;
                        circle.sharedMaterial = mat;

                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.AddComponent<Pokeball>();
                        Instance.GetComponent<Pokeball>().CatchChance = 0;
                        Instance.GetComponent<Pokeball>().PokeballInactive = ModAPI.LoadSprite("Art/Objects/Masterball.png");
                        Instance.GetComponent<Pokeball>().PokeballActive = ModAPI.LoadSprite("Art/Objects/MasterballActive.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Metal Cube"),
                    NameOverride = "Pokemon Healing Machine",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "A device for healing your captured Pokemon. Simply place up to 3 pokeballs into the machine and it will heal your Pokemon!",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/HealMachineT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/HealMachine.png");
                        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        foreach (var ObjectColliders in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(ObjectColliders);
                        }

                        var Col1 = Instance.AddComponent<BoxCollider2D>();

                        Col1.offset = new Vector2(-0.4986766f, 0f);
                        Col1.size = new Vector2(0.145504f, 0.6857143f);

                        var Col2 = Instance.AddComponent<BoxCollider2D>();

                        Col2.offset = new Vector2(0.5144202f, -0.0430133f);
                        Col2.size = new Vector2(0.114017f, 0.5996878f);

                        var Col3 = Instance.AddComponent<BoxCollider2D>();

                        Col3.offset = new Vector2(0f, -0.08718914f);
                        Col3.size = new Vector2(1.142857f, 0.5113361f);

                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponents<Collider2D>();

                        Instance.AddComponent<HealMachine>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Fire Extinguisher"),
                    NameOverride = "Potion",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "Heals a pokemon by 20hp!",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/PotionT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Potion.png");
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Potion.png");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bottle");
                        Instance.transform.FindChild("Fire extinguisher handle").gameObject.SetActive(false);
                        Instance.transform.FindChild("Muzzle").localPosition = new Vector2(0.1f, 0.2f);
                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = ModAPI.FindSpawnable("Knife").Prefab.GetComponent<PhysicalBehaviour>().HoldingPositions;
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        Instance.FixColliders();

                        if (!Instance.GetComponent<HealSpray>())
                            Instance.AddComponent<HealSpray>();

                        var cookie = Instantiate(ModAPI.FindSpawnable("Fire Extinguisher").Prefab.GetComponent<FlamethrowerBehaviour>().particlePrefab);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab = Instantiate(cookie);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.GetComponent<ParticleSystem>().colorOverLifetime.Equals(false);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.GetComponent<ParticleSystem>().startColor = new Color32(153, 128, 203, 200);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.GetComponent<ParticleSystem>().startSize = .4f;
                        var flamtrans = Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.transform.localScale;
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.transform.localScale = new Vector3(flamtrans.x * 0.6f, flamtrans.y * 0.6f, flamtrans.z * 0.6f);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.name = "Spraycan Spray" + UnityEngine.Random.Range(0, 20000).ToString();
                        Instance.GetComponent<HealSpray>().spraycanthingname = Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.name;
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Fire Extinguisher"),
                    NameOverride = "Burn Heal",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "Immediately heals an entity from burning!",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/BurnHealT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/BurnHeal.png");
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/BurnHeal.png");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bottle");
                        Instance.transform.FindChild("Fire extinguisher handle").gameObject.SetActive(false);
                        Instance.transform.FindChild("Muzzle").localPosition = new Vector2(0.1f, 0.2f);
                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = ModAPI.FindSpawnable("Knife").Prefab.GetComponent<PhysicalBehaviour>().HoldingPositions;
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        Instance.FixColliders();

                        if (!Instance.GetComponent<BurnHeal>())
                            Instance.AddComponent<BurnHeal>();

                        var cookie = Instantiate(ModAPI.FindSpawnable("Fire Extinguisher").Prefab.GetComponent<FlamethrowerBehaviour>().particlePrefab);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab = Instantiate(cookie);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.GetComponent<ParticleSystem>().colorOverLifetime.Equals(false);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.GetComponent<ParticleSystem>().startColor = Color.green;
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.GetComponent<ParticleSystem>().startSize = .4f;
                        var flamtrans = Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.transform.localScale;
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.transform.localScale = new Vector3(flamtrans.x * 0.6f, flamtrans.y * 0.6f, flamtrans.z * 0.6f);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.name = "Spraycan Spray" + UnityEngine.Random.Range(0, 20000).ToString();
                        Instance.GetComponent<BurnHeal>().spraycanthingname = Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.name;
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Fire Extinguisher"),
                    NameOverride = "Full Heal",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "Revives the pokemon, bringing it to full health",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/FullHealT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/FullHeal.png");
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/FullHeal.png");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bottle");
                        Instance.transform.FindChild("Fire extinguisher handle").gameObject.SetActive(false);
                        Instance.transform.FindChild("Muzzle").localPosition = new Vector2(0.1f, 0.2f);
                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = ModAPI.FindSpawnable("Knife").Prefab.GetComponent<PhysicalBehaviour>().HoldingPositions;
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        Instance.FixColliders();

                        if (!Instance.GetComponent<FullHeal>())
                            Instance.AddComponent<FullHeal>();

                        var cookie = Instantiate(ModAPI.FindSpawnable("Fire Extinguisher").Prefab.GetComponent<FlamethrowerBehaviour>().particlePrefab);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab = Instantiate(cookie);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.GetComponent<ParticleSystem>().colorOverLifetime.Equals(false);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.GetComponent<ParticleSystem>().startSize = .4f;
                        var flamtrans = Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.transform.localScale;
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.transform.localScale = new Vector3(flamtrans.x * 0.6f, flamtrans.y * 0.6f, flamtrans.z * 0.6f);
                        Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.name = "Spraycan Spray" + UnityEngine.Random.Range(0, 20000).ToString();
                        Instance.GetComponent<FullHeal>().spraycanthingname = Instance.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject.name;
                    }
                }
            );

            #endregion

            #region Entities

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Pikachu",
                    DescriptionOverride = "An electric type starter pokemon!",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/PikachuT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (!limb.HasBrain)
                            {
                                limb.transform.parent.localPosition = Vector3.zero;
                            }
                            else
                            {
                                limb.transform.GetChild(0).gameObject.SetActive(false);
                            }
                            if (limb.gameObject.GetComponent<GripBehaviour>() != null)
                            {
                                GameObject.Destroy(limb.gameObject.GetComponent<GripBehaviour>());
                            }
                        }

                        PersonBehaviour person = Instance.GetComponent<PersonBehaviour>();
                        person.CountDeathAsStat = false;
                        GameObject Limb1 = person.Limbs[0].gameObject;
                        Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteSkin1.png");
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteFlesh1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteBone1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteDamage1.png").texture);
                        Limb1.transform.localPosition = new Vector3(0f, -0.2f, 0f);
                        Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb1.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb1.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb1.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb1.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb1.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb1.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb1.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb1.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb1.GetComponent<LimbBehaviour>().VitalParts = new Bounds[] {
                        new Bounds(new Vector3(0.001311323f,0f,-2f),new Vector3(0.1285714f,0.1285714f,1f)),
                        };
                        Limb1.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb1.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb1.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb1.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb2 = person.Limbs[1].gameObject;
                        Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteSkin2.png");
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteFlesh2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteBone2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteDamage2.png").texture);
                        Limb2.transform.localPosition = new Vector3(0.01428571f, 0.1428571f, 0f);
                        Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                        Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb2.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb2.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb2.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb2.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb2.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb2.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb2.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb2.GetComponent<LimbBehaviour>().Vitality = 2f;
                        ElectricBeam.AddAbility(Limb2.GetComponent<LimbBehaviour>());
                        Limb2.GetComponent<LimbBehaviour>().VitalParts = new Bounds[] {
                        new Bounds(new Vector3(0f,0f,-2f),new Vector3(0.1428571f,0.1142857f,1f)),
                        };
                        Limb2.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb2.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb2.GetComponent<LimbBehaviour>().IsLethalToBreak = true;
                        Limb2.GetComponent<LimbBehaviour>().HasBrain = true;



                        GameObject Limb3 = person.Limbs[2].gameObject;
                        Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteSkin3.png");
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteFlesh3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteBone3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteDamage3.png").texture);
                        Limb3.transform.localPosition = new Vector3(-0.3285714f, -0.1f, 0f);
                        Limb3.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb3.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb3.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb3.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb3.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb3.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb3.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb3.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb3.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb3.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb3.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb3.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb3.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb3.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb3.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb3.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb4 = person.Limbs[3].gameObject;
                        Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteSkin4.png");
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteFlesh4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteBone4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteDamage4.png").texture);
                        Limb4.transform.localPosition = new Vector3(0f, -0.3714286f, 0.1f);
                        Limb4.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb4.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb4.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb4.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb4.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb4.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb4.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb4.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb4.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb4.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb4.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb4.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb4.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb4.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb5 = person.Limbs[4].gameObject;
                        Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteSkin5.png");
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteFlesh5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteBone5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteDamage5.png").texture);
                        Limb5.transform.localPosition = new Vector3(0f, -0.3714286f, -0.1f);
                        Limb5.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb5.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb5.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb5.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb5.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb5.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb5.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb5.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb5.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb5.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb5.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb5.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb5.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb5.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb5.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb5.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb6 = person.Limbs[5].gameObject;
                        Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteSkin6.png");
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteFlesh6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteBone6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteDamage6.png").texture);
                        Limb6.transform.localPosition = new Vector3(-0.1428571f, 0.3571429f, -0.1f);
                        Limb6.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb6.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb6.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb6.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb6.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb6.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb6.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb6.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb6.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb6.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb6.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb6.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb6.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb6.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb7 = person.Limbs[6].gameObject;
                        Limb7.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteSkin7.png");
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteFlesh7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteBone7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteDamage7.png").texture);
                        Limb7.transform.localPosition = new Vector3(-0.1428571f, 0.3571429f, 0.1f);
                        Limb7.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb7.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb7.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb7.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb7.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb7.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb7.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb7.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb7.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb7.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb7.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb7.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb7.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb7.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb7.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb7.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb8 = person.Limbs[7].gameObject;
                        Limb8.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteSkin8.png");
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteFlesh8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteBone8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteDamage8.png").texture);
                        Limb8.transform.localPosition = new Vector3(0.1285714f, -0.1571429f, 0.1f);
                        Limb8.transform.eulerAngles = new Vector3(0f, 0f, 45f) * Mathf.Sign(person.transform.localScale.x);
                        Limb8.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb8.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb8.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb8.GetComponent<LimbBehaviour>().BaseStrength = 1f;
                        Limb8.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb8.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb8.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb8.GetComponent<LimbBehaviour>().FakeUprightForce = 0f;
                        Limb8.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb8.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb8.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb8.AddComponent<GripBehaviour>().GripPosition = new Vector3(0.02020305f, -0.1010153f, ModAPI.PixelSize * 6f);
                        Limb8.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb8.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb8.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb8.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb9 = person.Limbs[8].gameObject;
                        Limb9.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteSkin9.png");
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteFlesh9.png").texture);
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteBone9.png").texture);
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/PikachuCreatureSprites/LimbSpriteDamage9.png").texture);
                        Limb9.transform.localPosition = new Vector3(0.1285714f, -0.1571429f, -0.1f);
                        Limb9.transform.eulerAngles = new Vector3(0f, 0f, 45f) * Mathf.Sign(person.transform.localScale.x);
                        Limb9.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb9.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb9.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb9.GetComponent<LimbBehaviour>().BaseStrength = 1f;
                        Limb9.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb9.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb9.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb9.GetComponent<LimbBehaviour>().FakeUprightForce = 0f;
                        Limb9.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb9.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb9.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb9.AddComponent<GripBehaviour>().GripPosition = new Vector3(0.02020305f, -0.1010153f, ModAPI.PixelSize * 6f);
                        Limb9.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb9.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb9.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb9.GetComponent<LimbBehaviour>().HasBrain = false;
                        int limbCount = 9;

                        Limb1.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb1Joint = Limb1.GetComponent<LimbBehaviour>().Joint;
                        Limb1Joint.anchor = new Vector2(2.799928E-05f, 0.1503076f);
                        Limb1Joint.autoConfigureConnectedAnchor = true; Limb1Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim1 = Limb1Joint.limits;
                        lim1.min = -45f;
                        lim1.max = 45f;
                        Limb1Joint.limits = lim1;
                        Limb1.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
                   Limb8.GetComponent<ConnectedNodeBehaviour>(),
                   Limb9.GetComponent<ConnectedNodeBehaviour>(),
                   Limb3.GetComponent<ConnectedNodeBehaviour>(),
                   Limb5.GetComponent<ConnectedNodeBehaviour>(),
                   Limb4.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb1.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
                   Limb8.GetComponent<CirculationBehaviour>(),
                   Limb9.GetComponent<CirculationBehaviour>(),
                   Limb3.GetComponent<CirculationBehaviour>(),
                   Limb5.GetComponent<CirculationBehaviour>(),
                   Limb4.GetComponent<CirculationBehaviour>(),
               };
                        Limb1.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
                   Limb8.GetComponent<LimbBehaviour>(),
                   Limb9.GetComponent<LimbBehaviour>(),
                   Limb3.GetComponent<LimbBehaviour>(),
                   Limb5.GetComponent<LimbBehaviour>(),
                   Limb4.GetComponent<LimbBehaviour>(),
               };
                        Limb1.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
                   Limb8.GetComponent<SkinMaterialHandler>(),
                   Limb9.GetComponent<SkinMaterialHandler>(),
                   Limb3.GetComponent<SkinMaterialHandler>(),
                   Limb5.GetComponent<SkinMaterialHandler>(),
                   Limb4.GetComponent<SkinMaterialHandler>(),
               };
                        Limb1Joint.useLimits = true;
                        GameObject.Destroy(Limb2.GetComponent<LimbBehaviour>().Joint);
                        Limb2.GetComponent<LimbBehaviour>().HasJoint = false;
                        Limb2.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb7.GetComponent<ConnectedNodeBehaviour>(),
                   Limb6.GetComponent<ConnectedNodeBehaviour>(),
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb2.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb7.GetComponent<CirculationBehaviour>(),
                   Limb6.GetComponent<CirculationBehaviour>(),
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb2.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb7.GetComponent<LimbBehaviour>(),
                   Limb6.GetComponent<LimbBehaviour>(),
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb2.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb7.GetComponent<SkinMaterialHandler>(),
                   Limb6.GetComponent<SkinMaterialHandler>(),
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb3.GetComponent<LimbBehaviour>().Joint = Limb3.AddComponent<HingeJoint2D>();
                        Limb3.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb3.AddComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb3Joint = Limb3.GetComponent<LimbBehaviour>().Joint;
                        Limb3Joint.anchor = new Vector2(0.1877915f, -0.1712069f);
                        Limb3Joint.autoConfigureConnectedAnchor = true; Limb3Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim3 = Limb3Joint.limits;
                        lim3.min = -80.88214f;
                        lim3.max = 53.35435f;
                        Limb3Joint.limits = lim3;
                        Limb3.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb3.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb3.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb3.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb3Joint.useLimits = true;
                        Limb4.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb4Joint = Limb4.GetComponent<LimbBehaviour>().Joint;
                        Limb4Joint.anchor = new Vector2(0.0002366006f, 0.04182085f);
                        Limb4Joint.autoConfigureConnectedAnchor = true; Limb4Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim4 = Limb4Joint.limits;
                        lim4.min = -67.63058f;
                        lim4.max = 90f;
                        Limb4Joint.limits = lim4;
                        Limb4.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb4.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb4.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb4.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb4Joint.useLimits = true;
                        Limb5.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb5Joint = Limb5.GetComponent<LimbBehaviour>().Joint;
                        Limb5Joint.anchor = new Vector2(-2.917647E-05f, 0.04182908f);
                        Limb5Joint.autoConfigureConnectedAnchor = true; Limb5Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim5 = Limb5Joint.limits;
                        lim5.min = -67.53105f;
                        lim5.max = 90f;
                        Limb5Joint.limits = lim5;
                        Limb5.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb5.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb5.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb5.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb5Joint.useLimits = true;
                        Limb6.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb6Joint = Limb6.GetComponent<LimbBehaviour>().Joint;
                        Limb6Joint.anchor = new Vector2(0.05683154f, -0.0579702f);
                        Limb6Joint.autoConfigureConnectedAnchor = true; Limb6Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim6 = Limb6Joint.limits;
                        lim6.min = -69.55316f;
                        lim6.max = 90f;
                        Limb6Joint.limits = lim6;
                        Limb6.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb6.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb6.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb6.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb6Joint.useLimits = true;
                        Limb7.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb7Joint = Limb7.GetComponent<LimbBehaviour>().Joint;
                        Limb7Joint.anchor = new Vector2(0.0613288f, -0.0579702f);
                        Limb7Joint.autoConfigureConnectedAnchor = true; Limb7Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim7 = Limb7Joint.limits;
                        lim7.min = -71.73708f;
                        lim7.max = 90f;
                        Limb7Joint.limits = lim7;
                        Limb7.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb7.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb7.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb7.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb7Joint.useLimits = true;
                        Limb8.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb8Joint = Limb8.GetComponent<LimbBehaviour>().Joint;
                        Limb8Joint.anchor = new Vector2(0.0006145239f, 0.1143843f);
                        Limb8Joint.autoConfigureConnectedAnchor = true; Limb8Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim8 = Limb8Joint.limits;
                        lim8.min = -270f;
                        lim8.max = 90f;
                        Limb8Joint.limits = lim8;
                        Limb8.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb8.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb8.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb8.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb8Joint.useLimits = false;
                        Limb9.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb9Joint = Limb9.GetComponent<LimbBehaviour>().Joint;
                        Limb9Joint.anchor = new Vector2(0.0002176762f, 0.1153102f);
                        Limb9Joint.autoConfigureConnectedAnchor = true; Limb9Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim9 = Limb9Joint.limits;
                        lim9.min = -270f;
                        lim9.max = 90f;
                        Limb9Joint.limits = lim9;
                        Limb9.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb9.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb9.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb9.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb9Joint.useLimits = false;


                        for (int i = limbCount; i < person.Limbs.Length; i++)
                        {
                            person.Limbs[i].PhysicalBehaviour.Disintegrate();
                        }

                        foreach (var Limb in person.Limbs)
                        {
                            Limb.gameObject.FixColliders();
                        }
                        var nocol = Instance.AddComponent<NoCollide>();
                        nocol.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                        nocol.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();

                        person.LinkedPoses[PoseState.Rest].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {
                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Rest].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Rest].ConstructDictionary();

                        person.LinkedPoses[PoseState.Protective].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {
                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Protective].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Protective].ConstructDictionary();

                        foreach (var item in person.Limbs)
                        {
                            if (item.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {
                                item.NodeBehaviour.IsRoot = true;
                                item.NodeBehaviour.Value = 1000000;
                            }
                            else
                            {
                                item.NodeBehaviour.IsRoot = false;
                                item.NodeBehaviour.Value = 100000;
                            }
                        }

                        foreach (var item in person.Limbs)
                        {
                            if (item.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {
                                item.NodeBehaviour.RootPropagation();
                            }
                        }
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Charmander",
                    DescriptionOverride = "A fire type starter pokemon!",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/CharmanderT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (!limb.HasBrain)
                            {
                                limb.transform.parent.localPosition = Vector3.zero;
                            }
                            else
                            {
                                limb.transform.GetChild(0).gameObject.SetActive(false);
                            }
                            if (limb.gameObject.GetComponent<GripBehaviour>() != null)
                            {
                                GameObject.Destroy(limb.gameObject.GetComponent<GripBehaviour>());
                            }
                        }


                        PersonBehaviour person = Instance.GetComponent<PersonBehaviour>();
                        person.CountDeathAsStat = false;
                        GameObject Limb1 = person.Limbs[0].gameObject;
                        Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteSkin1.png");
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteFlesh1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteBone1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteDamage1.png").texture);
                        Limb1.transform.localPosition = new Vector3(-0.1f, -0.05714286f, 0f);
                        Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb1.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb1.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb1.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb1.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb1.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb1.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb1.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb1.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb1.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb1.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb1.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb1.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb1.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb2 = person.Limbs[1].gameObject;
                        Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteSkin2.png");
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteFlesh2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteBone2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteDamage2.png").texture);
                        Limb2.transform.localPosition = new Vector3(0.05714286f, 0.2571429f, 0f);
                        Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                        Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb2.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb2.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb2.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb2.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb2.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb2.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb2.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb2.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb2.gameObject.AddComponent<FirebenderAbility>().Activate(Limb2.GetComponent<LimbBehaviour>());
                        Limb2.GetComponent<LimbBehaviour>().VitalParts = new Bounds[] {
            new Bounds(new Vector3(0f,0f,-2f),new Vector3(0.2166214f,0.1811199f,1f)),
            };
                        Limb2.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb2.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb2.GetComponent<LimbBehaviour>().IsLethalToBreak = true;
                        Limb2.GetComponent<LimbBehaviour>().HasBrain = true;
                        GameObject Limb3 = person.Limbs[2].gameObject;
                        Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteSkin3.png");
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteFlesh3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteBone3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteDamage3.png").texture);
                        Limb3.transform.localPosition = new Vector3(0.04285714f, -0.2571429f, 0.1f);
                        Limb3.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb3.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb3.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb3.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb3.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb3.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb3.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb3.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb3.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb3.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb3.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb3.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb3.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb3.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb3.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb3.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb4 = person.Limbs[3].gameObject;
                        Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteSkin4.png");
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteFlesh4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteBone4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteDamage4.png").texture);
                        Limb4.transform.localPosition = new Vector3(0.1142857f, -0.04285714f, -0.1f);
                        Limb4.transform.eulerAngles = new Vector3(0f, 0f, 45f) * Mathf.Sign(person.transform.localScale.x);
                        Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb4.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb4.GetComponent<LimbBehaviour>().BaseStrength = 1f;
                        Limb4.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb4.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb4.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb4.GetComponent<LimbBehaviour>().FakeUprightForce = 0f;
                        Limb4.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb4.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb4.GetComponent<LimbBehaviour>().VitalParts = new Bounds[] {
            new Bounds(new Vector3(0f,0f,-2f),new Vector3(0.001053333f,0.005633354f,1f)),
            };
                        Limb4.AddComponent<GripBehaviour>().GripPosition = new Vector3(-1.490116E-08f, -0.1212183f, ModAPI.PixelSize * 6f);
                        Limb4.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb4.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb4.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb4.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb5 = person.Limbs[4].gameObject;
                        Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteSkin5.png");
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteFlesh5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteBone5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteDamage5.png").texture);
                        Limb5.transform.localPosition = new Vector3(0.1142857f, -0.04285714f, 0.1f);
                        Limb5.transform.eulerAngles = new Vector3(0f, 0f, 45f) * Mathf.Sign(person.transform.localScale.x);
                        Limb5.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb5.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb5.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb5.GetComponent<LimbBehaviour>().BaseStrength = 1f;
                        Limb5.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb5.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb5.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb5.GetComponent<LimbBehaviour>().FakeUprightForce = 0f;
                        Limb5.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb5.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb5.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb5.AddComponent<GripBehaviour>().GripPosition = new Vector3(-1.490116E-08f, -0.1212183f, ModAPI.PixelSize * 6f);
                        Limb5.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb5.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb5.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb5.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb6 = person.Limbs[5].gameObject;
                        Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteSkin6.png");
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteFlesh6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteBone6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/CharmanderCreatureSprites/LimbSpriteDamage6.png").texture);
                        Limb6.transform.localPosition = new Vector3(0.04285714f, -0.2571429f, -0.1f);
                        Limb6.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb6.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb6.GetComponent<LimbBehaviour>().BaseStrength = 6f;
                        Limb6.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb6.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb6.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb6.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb6.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb6.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb6.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb6.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb6.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb6.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb6.GetComponent<LimbBehaviour>().HasBrain = false;
                        int limbCount = 6;

                        GameObject.Destroy(Limb1.GetComponent<LimbBehaviour>().Joint);
                        Limb1.GetComponent<LimbBehaviour>().HasJoint = false;
                        Limb1.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
                   Limb4.GetComponent<ConnectedNodeBehaviour>(),
                   Limb5.GetComponent<ConnectedNodeBehaviour>(),
                   Limb3.GetComponent<ConnectedNodeBehaviour>(),
                   Limb6.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb1.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
                   Limb4.GetComponent<CirculationBehaviour>(),
                   Limb5.GetComponent<CirculationBehaviour>(),
                   Limb3.GetComponent<CirculationBehaviour>(),
                   Limb6.GetComponent<CirculationBehaviour>(),
               };
                        Limb1.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
                   Limb4.GetComponent<LimbBehaviour>(),
                   Limb5.GetComponent<LimbBehaviour>(),
                   Limb3.GetComponent<LimbBehaviour>(),
                   Limb6.GetComponent<LimbBehaviour>(),
               };
                        Limb1.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
                   Limb4.GetComponent<SkinMaterialHandler>(),
                   Limb5.GetComponent<SkinMaterialHandler>(),
                   Limb3.GetComponent<SkinMaterialHandler>(),
                   Limb6.GetComponent<SkinMaterialHandler>(),
               };
                        Limb2.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb2Joint = Limb2.GetComponent<LimbBehaviour>().Joint;
                        Limb2Joint.anchor = new Vector2(-0.02871849f, -0.1334924f);
                        Limb2Joint.autoConfigureConnectedAnchor = true; Limb2Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim2 = Limb2Joint.limits;
                        lim2.min = -45f;
                        lim2.max = 45f;
                        Limb2Joint.limits = lim2;
                        Limb2.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb2.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb2.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb2.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb2Joint.useLimits = true;
                        Limb3.GetComponent<LimbBehaviour>().Joint = Limb3.AddComponent<HingeJoint2D>();
                        Limb3.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb3.AddComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb3Joint = Limb3.GetComponent<LimbBehaviour>().Joint;
                        Limb3Joint.anchor = new Vector2(-0.03952217f, 0.0301578f);
                        Limb3Joint.autoConfigureConnectedAnchor = true; Limb3Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim3 = Limb3Joint.limits;
                        lim3.min = -90f;
                        lim3.max = 90f;
                        Limb3Joint.limits = lim3;
                        Limb3.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb3.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb3.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb3.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb3Joint.useLimits = true;
                        Limb4.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb4Joint = Limb4.GetComponent<LimbBehaviour>().Joint;
                        Limb4Joint.anchor = new Vector2(-0.01634445f, 0.1130958f);
                        Limb4Joint.autoConfigureConnectedAnchor = true; Limb4Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim4 = Limb4Joint.limits;
                        lim4.min = -45f;
                        lim4.max = 45f;
                        Limb4Joint.limits = lim4;
                        Limb4.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb4.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb4.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb4.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb4Joint.useLimits = false;
                        Limb5.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb5Joint = Limb5.GetComponent<LimbBehaviour>().Joint;
                        Limb5Joint.anchor = new Vector2(-0.0129166f, 0.1144595f);
                        Limb5Joint.autoConfigureConnectedAnchor = true; Limb5Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim5 = Limb5Joint.limits;
                        lim5.min = 0f;
                        lim5.max = 90f;
                        Limb5Joint.limits = lim5;
                        Limb5.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb5.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb5.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb5.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb5Joint.useLimits = false;
                        Limb6.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb6Joint = Limb6.GetComponent<LimbBehaviour>().Joint;
                        Limb6Joint.anchor = new Vector2(-0.04361044f, 0.02903646f);
                        Limb6Joint.autoConfigureConnectedAnchor = true; Limb6Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim6 = Limb6Joint.limits;
                        lim6.min = -90f;
                        lim6.max = 90f;
                        Limb6Joint.limits = lim6;
                        Limb6.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb6.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb6.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb6.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb6Joint.useLimits = true;


                        for (int i = limbCount; i < person.Limbs.Length; i++)
                        {
                            person.Limbs[i].PhysicalBehaviour.Disintegrate();
                        }

                        foreach (var Limb in person.Limbs)
                        {
                            Limb.gameObject.FixColliders();
                        }
                        var nocol = Instance.AddComponent<NoCollide>();
                        nocol.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                        nocol.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();

                        person.LinkedPoses[PoseState.Rest].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {
                            var newprops = GameObject.Instantiate(limb.PhysicalBehaviour.Properties);
                            newprops.Flammability = 0;
                            limb.PhysicalBehaviour.Properties = newprops;

                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Rest].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Rest].ConstructDictionary();

                        person.LinkedPoses[PoseState.Protective].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {
                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Protective].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Protective].ConstructDictionary();

                        foreach (var item in person.Limbs)
                        {
                            if (item.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {
                                item.NodeBehaviour.IsRoot = true;
                                item.NodeBehaviour.Value = 1000000;
                            }
                            else
                            {
                                item.NodeBehaviour.IsRoot = false;
                                item.NodeBehaviour.Value = 100000;
                            }
                        }

                        foreach (var item in person.Limbs)
                        {
                            if (item.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {
                                item.NodeBehaviour.RootPropagation();
                            }
                        }
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Greninja",
                    DescriptionOverride = "Greninja is a bipedal, frog-like Pokémon.",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/GreninjaT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (!limb.HasBrain)
                            {
                                limb.transform.parent.localPosition = Vector3.zero;
                            }
                            else
                            {
                                limb.transform.GetChild(0).gameObject.SetActive(false);
                            }
                            if (limb.gameObject.GetComponent<GripBehaviour>() != null)
                            {
                                GameObject.Destroy(limb.gameObject.GetComponent<GripBehaviour>());
                            }
                        }


                        PersonBehaviour person = Instance.GetComponent<PersonBehaviour>();
                        person.CountDeathAsStat = false;
                        GameObject Limb1 = person.Limbs[0].gameObject;
                        Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin1.png");
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage1.png").texture);
                        Limb1.transform.localPosition = new Vector3(-0.1714286f, 0.5142857f, 0f);
                        Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                        Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb1.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb1.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb1.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb1.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb1.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb1.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb1.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb1.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb1.GetComponent<LimbBehaviour>().VitalParts = new Bounds[] {
new Bounds(new Vector3(0f,-0.02857146f,-2f),new Vector3(0.4f,0.1142857f,1f)),
};
                        Limb1.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb1.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb1.GetComponent<LimbBehaviour>().IsLethalToBreak = true;
                        Limb1.GetComponent<LimbBehaviour>().HasBrain = true;
                        Limb1.gameObject.AddComponent<Watergun>();
                        GameObject Limb2 = person.Limbs[1].gameObject;
                        Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin2.png");
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage2.png").texture);
                        Limb2.transform.localPosition = new Vector3(0f, 0.1714286f, 0f);
                        Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb2.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb2.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb2.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb2.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb2.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb2.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb2.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb2.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb2.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb2.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb2.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb2.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb2.GetComponent<LimbBehaviour>().HasBrain = false;
                        Limb2.AddComponent<SpawnWeaponInFront>().WeaponSprite = ModAPI.LoadSprite("Art/Objects/IceShuriken.png");
                        Limb2.GetComponent<SpawnWeaponInFront>().Crushes = true;
                        GameObject Limb3 = person.Limbs[2].gameObject;
                        Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin3.png");
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage3.png").texture);
                        Limb3.transform.localPosition = new Vector3(-0.05714286f, -0.1428571f, 0f);
                        Limb3.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb3.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb3.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb3.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb3.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb3.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb3.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb3.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb3.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb3.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb3.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb3.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb3.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb3.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb3.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb3.GetComponent<LimbBehaviour>().HasBrain = false;
                        Limb3.AddComponent<SpawnWeaponInFront>().WeaponSprite = ModAPI.LoadSprite("Art/Objects/IceSword.png");
                        Limb3.GetComponent<SpawnWeaponInFront>().Stabs = true;
                        GameObject Limb4 = person.Limbs[3].gameObject;
                        Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin4.png");
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage4.png").texture);
                        Limb4.transform.localPosition = new Vector3(-0.01428571f, -0.5f, 0.1f);
                        Limb4.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb4.GetComponent<SpriteRenderer>().sortingOrder = 5;
                        Limb4.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb4.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb4.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb4.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb4.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb4.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb4.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb4.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb4.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb4.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb4.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb4.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb5 = person.Limbs[4].gameObject;
                        Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin5.png");
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage5.png").texture);
                        Limb5.transform.localPosition = new Vector3(-0.02857143f, -0.9285715f, 0.1f);
                        Limb5.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb5.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb5.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb5.GetComponent<SpriteRenderer>().sortingOrder = 4;
                        Limb5.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb5.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb5.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb5.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb5.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb5.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb5.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb5.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb5.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb5.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb5.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb5.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb6 = person.Limbs[5].gameObject;
                        Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin6.png");
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage6.png").texture);
                        Limb6.transform.localPosition = new Vector3(0.08571429f, -1.142857f, 0.1f);
                        Limb6.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb6.GetComponent<SpriteRenderer>().sortingOrder = 3;
                        Limb6.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb6.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb6.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb6.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb6.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb6.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb6.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb6.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb6.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb6.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb6.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb6.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb7 = person.Limbs[6].gameObject;
                        Limb7.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin7.png");
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage7.png").texture);
                        Limb7.transform.localPosition = new Vector3(-0.01428571f, -0.5f, -0.1f);
                        Limb7.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb7.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb7.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb7.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb7.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb7.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb7.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb7.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb7.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb7.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb7.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb7.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb7.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb7.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb7.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb7.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb8 = person.Limbs[7].gameObject;
                        Limb8.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin8.png");
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage8.png").texture);
                        Limb8.transform.localPosition = new Vector3(-0.02857143f, -0.9285715f, -0.1f);
                        Limb8.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb8.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb8.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb8.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb8.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb8.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb8.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb8.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb8.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb8.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb8.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb8.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb8.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb8.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb8.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb8.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb9 = person.Limbs[8].gameObject;
                        Limb9.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin9.png");
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh9.png").texture);
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone9.png").texture);
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage9.png").texture);
                        Limb9.transform.localPosition = new Vector3(0.08571429f, -1.142857f, -0.1f);
                        Limb9.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb9.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb9.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb9.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb9.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb9.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb9.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb9.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb9.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb9.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb9.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb9.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb9.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb9.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb9.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb9.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb10 = person.Limbs[9].gameObject;
                        Limb10.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin10.png");
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh10.png").texture);
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone10.png").texture);
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage10.png").texture);
                        Limb10.transform.localPosition = new Vector3(-0.05714286f, 0.1285714f, 0.1f);
                        Limb10.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb10.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb10.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb10.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb10.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb10.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb10.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb10.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb10.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb10.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb10.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb10.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb10.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb10.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb10.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb10.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb11 = person.Limbs[10].gameObject;
                        Limb11.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin11.png");
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh11.png").texture);
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone11.png").texture);
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage11.png").texture);
                        Limb11.transform.localPosition = new Vector3(-0.05714286f, -0.1857143f, 0.1f);
                        Limb11.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb11.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb11.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb11.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb11.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb11.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb11.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb11.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb11.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb11.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb11.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb11.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb11.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb11.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb11.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb11.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb12 = person.Limbs[11].gameObject;
                        Limb12.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin12.png");
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh12.png").texture);
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone12.png").texture);
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage12.png").texture);
                        Limb12.transform.localPosition = new Vector3(-0.05714286f, -0.4857143f, 0.1f);
                        Limb12.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb12.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb12.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb12.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb12.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb12.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb12.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb12.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb12.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb12.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb12.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb12.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb12.AddComponent<GripBehaviour>().GripPosition = new Vector3(0f, 0f, ModAPI.PixelSize * 6f);
                        Limb12.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb12.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb12.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb12.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb13 = person.Limbs[12].gameObject;
                        Limb13.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin13.png");
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh13.png").texture);
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone13.png").texture);
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage13.png").texture);
                        Limb13.transform.localPosition = new Vector3(-0.05714286f, 0.1285714f, -0.1f);
                        Limb13.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb13.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb13.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb13.GetComponent<SpriteRenderer>().sortingOrder = 3;
                        Limb13.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb13.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb13.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb13.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb13.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb13.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb13.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb13.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb13.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb13.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb13.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb13.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb14 = person.Limbs[13].gameObject;
                        Limb14.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin14.png");
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh14.png").texture);
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone14.png").texture);
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage14.png").texture);
                        Limb14.transform.localPosition = new Vector3(-0.05714286f, -0.1857143f, -0.1f);
                        Limb14.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb14.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb14.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb14.GetComponent<SpriteRenderer>().sortingOrder = 4;
                        Limb14.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb14.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb14.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb14.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb14.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb14.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb14.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb14.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb14.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb14.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb14.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb14.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb15 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                        var limbos15 = person.Limbs.ToList();
                        limbos15.Add(Limb15.GetComponent<LimbBehaviour>());
                        person.Limbs = limbos15.ToArray();
                        GameObject.Destroy(Limb15.GetComponent<HingeJoint2D>());
                        Limb15.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteSkin15.png");
                        Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteFlesh15.png").texture);
                        Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteBone15.png").texture);
                        Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/GreninjaCreatureSprites/LimbSpriteDamage15.png").texture);
                        Limb15.transform.localPosition = new Vector3(-0.05714286f, -0.4857143f, -0.1f);
                        Limb15.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb15.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb15.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb15.GetComponent<SpriteRenderer>().sortingOrder = 5;
                        Limb15.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb15.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb15.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb15.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb15.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb15.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb15.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb15.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb15.AddComponent<GripBehaviour>().GripPosition = new Vector3(0f, 0f, ModAPI.PixelSize * 6f);
                        Limb15.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb15.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb15.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb15.GetComponent<LimbBehaviour>().HasBrain = false;
                        int limbCount = 15;

                        Limb1.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb1Joint = Limb1.GetComponent<LimbBehaviour>().Joint;
                        Limb1Joint.anchor = new Vector2(0.1618972f, -0.1714013f);
                        Limb1Joint.autoConfigureConnectedAnchor = true; Limb1Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim1 = Limb1Joint.limits;
                        lim1.min = -40.08523f;
                        lim1.max = 29.18457f;
                        Limb1Joint.limits = lim1;
                        Limb1.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb2.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb1.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb2.GetComponent<CirculationBehaviour>(),
   };
                        Limb1.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb2.GetComponent<LimbBehaviour>(),
   };
                        Limb1.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb2.GetComponent<SkinMaterialHandler>(),
   };
                        Limb1Joint.useLimits = true;
                        Limb2.GetComponent<GoreStringBehaviour>().Other = Limb3.GetComponent<Rigidbody2D>();
                        var Limb2Joint = Limb2.GetComponent<LimbBehaviour>().Joint;
                        Limb2Joint.anchor = new Vector2(0.014475f, -0.1722244f);
                        Limb2Joint.autoConfigureConnectedAnchor = true; Limb2Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                        var lim2 = Limb2Joint.limits;
                        lim2.min = -14.47184f;
                        lim2.max = 25.1892f;
                        Limb2Joint.limits = lim2;
                        Limb2.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb1.GetComponent<ConnectedNodeBehaviour>(),
       Limb3.GetComponent<ConnectedNodeBehaviour>(),
       Limb10.GetComponent<ConnectedNodeBehaviour>(),
       Limb13.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb2.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb1.GetComponent<CirculationBehaviour>(),
       Limb3.GetComponent<CirculationBehaviour>(),
       Limb10.GetComponent<CirculationBehaviour>(),
       Limb13.GetComponent<CirculationBehaviour>(),
   };
                        Limb2.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb1.GetComponent<LimbBehaviour>(),
       Limb3.GetComponent<LimbBehaviour>(),
       Limb10.GetComponent<LimbBehaviour>(),
       Limb13.GetComponent<LimbBehaviour>(),
   };
                        Limb2.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb1.GetComponent<SkinMaterialHandler>(),
       Limb3.GetComponent<SkinMaterialHandler>(),
       Limb10.GetComponent<SkinMaterialHandler>(),
       Limb13.GetComponent<SkinMaterialHandler>(),
   };
                        Limb3.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb7.GetComponent<ConnectedNodeBehaviour>(),
       Limb4.GetComponent<ConnectedNodeBehaviour>(),
       Limb2.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb3.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb7.GetComponent<CirculationBehaviour>(),
       Limb4.GetComponent<CirculationBehaviour>(),
   };
                        Limb3.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb7.GetComponent<LimbBehaviour>(),
       Limb4.GetComponent<LimbBehaviour>(),
       Limb2.GetComponent<LimbBehaviour>(),
   };
                        Limb3.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb7.GetComponent<SkinMaterialHandler>(),
       Limb4.GetComponent<SkinMaterialHandler>(),
       Limb2.GetComponent<SkinMaterialHandler>(),
   };


                        Limb2Joint.useLimits = true;
                        Limb4.GetComponent<GoreStringBehaviour>().Other = Limb3.GetComponent<Rigidbody2D>();
                        var Limb4Joint = Limb4.GetComponent<LimbBehaviour>().Joint;
                        Limb4Joint.anchor = new Vector2(0.001794785f, 0.2134506f);
                        Limb4Joint.autoConfigureConnectedAnchor = true; Limb4Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                        var lim4 = Limb4Joint.limits;
                        lim4.min = -135f;
                        lim4.max = 90f;
                        Limb4Joint.limits = lim4;
                        Limb4.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb5.GetComponent<ConnectedNodeBehaviour>(),
       Limb3.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb4.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb5.GetComponent<CirculationBehaviour>(),
       Limb3.GetComponent<CirculationBehaviour>(),
   };
                        Limb4.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb5.GetComponent<LimbBehaviour>(),
       Limb3.GetComponent<LimbBehaviour>(),
   };
                        Limb4.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb5.GetComponent<SkinMaterialHandler>(),
       Limb3.GetComponent<SkinMaterialHandler>(),
   };
                        Limb4Joint.useLimits = true;
                        Limb5.GetComponent<GoreStringBehaviour>().Other = Limb4.GetComponent<Rigidbody2D>();
                        var Limb5Joint = Limb5.GetComponent<LimbBehaviour>().Joint;
                        Limb5Joint.anchor = new Vector2(0.0004191697f, 0.1688045f);
                        Limb5Joint.autoConfigureConnectedAnchor = true; Limb5Joint.connectedBody = Limb4.GetComponent<Rigidbody2D>();
                        var lim5 = Limb5Joint.limits;
                        lim5.min = 0f;
                        lim5.max = 135f;
                        Limb5Joint.limits = lim5;
                        Limb5.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb6.GetComponent<ConnectedNodeBehaviour>(),
       Limb4.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb5.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb6.GetComponent<CirculationBehaviour>(),
       Limb4.GetComponent<CirculationBehaviour>(),
   };
                        Limb5.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb6.GetComponent<LimbBehaviour>(),
       Limb4.GetComponent<LimbBehaviour>(),
   };
                        Limb5.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb6.GetComponent<SkinMaterialHandler>(),
       Limb4.GetComponent<SkinMaterialHandler>(),
   };
                        Limb5Joint.useLimits = true;
                        Limb6.GetComponent<GoreStringBehaviour>().Other = Limb5.GetComponent<Rigidbody2D>();
                        var Limb6Joint = Limb6.GetComponent<LimbBehaviour>().Joint;
                        Limb6Joint.anchor = new Vector2(-0.08243133f, 0.03139579f);
                        Limb6Joint.autoConfigureConnectedAnchor = true; Limb6Joint.connectedBody = Limb5.GetComponent<Rigidbody2D>();
                        var lim6 = Limb6Joint.limits;
                        lim6.min = -45f;
                        lim6.max = 90f;
                        Limb6Joint.limits = lim6;
                        Limb6.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb5.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb6.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb5.GetComponent<CirculationBehaviour>(),
   };
                        Limb6.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb5.GetComponent<LimbBehaviour>(),
   };
                        Limb6.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb5.GetComponent<SkinMaterialHandler>(),
   };
                        Limb6Joint.useLimits = true;
                        Limb7.GetComponent<GoreStringBehaviour>().Other = Limb3.GetComponent<Rigidbody2D>();
                        var Limb7Joint = Limb7.GetComponent<LimbBehaviour>().Joint;
                        Limb7Joint.anchor = new Vector2(-0.001075268f, 0.2111106f);
                        Limb7Joint.autoConfigureConnectedAnchor = true; Limb7Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                        var lim7 = Limb7Joint.limits;
                        lim7.min = -153.9071f;
                        lim7.max = 90f;
                        Limb7Joint.limits = lim7;
                        Limb7.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb8.GetComponent<ConnectedNodeBehaviour>(),
       Limb3.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb7.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb8.GetComponent<CirculationBehaviour>(),
       Limb3.GetComponent<CirculationBehaviour>(),
   };
                        Limb7.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb8.GetComponent<LimbBehaviour>(),
       Limb3.GetComponent<LimbBehaviour>(),
   };
                        Limb7.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb8.GetComponent<SkinMaterialHandler>(),
       Limb3.GetComponent<SkinMaterialHandler>(),
   };
                        Limb7Joint.useLimits = true;
                        Limb8.GetComponent<GoreStringBehaviour>().Other = Limb7.GetComponent<Rigidbody2D>();
                        var Limb8Joint = Limb8.GetComponent<LimbBehaviour>().Joint;
                        Limb8Joint.anchor = new Vector2(0.0006598234f, 0.1678849f);
                        Limb8Joint.autoConfigureConnectedAnchor = true; Limb8Joint.connectedBody = Limb7.GetComponent<Rigidbody2D>();
                        var lim8 = Limb8Joint.limits;
                        lim8.min = 0f;
                        lim8.max = 135f;
                        Limb8Joint.limits = lim8;
                        Limb8.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb9.GetComponent<ConnectedNodeBehaviour>(),
       Limb7.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb8.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb9.GetComponent<CirculationBehaviour>(),
       Limb7.GetComponent<CirculationBehaviour>(),
   };
                        Limb8.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb9.GetComponent<LimbBehaviour>(),
       Limb7.GetComponent<LimbBehaviour>(),
   };
                        Limb8.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb9.GetComponent<SkinMaterialHandler>(),
       Limb7.GetComponent<SkinMaterialHandler>(),
   };
                        Limb8Joint.useLimits = true;
                        Limb9.GetComponent<GoreStringBehaviour>().Other = Limb8.GetComponent<Rigidbody2D>();
                        var Limb9Joint = Limb9.GetComponent<LimbBehaviour>().Joint;
                        Limb9Joint.anchor = new Vector2(-0.08392322f, 0.02927172f);
                        Limb9Joint.autoConfigureConnectedAnchor = true; Limb9Joint.connectedBody = Limb8.GetComponent<Rigidbody2D>();
                        var lim9 = Limb9Joint.limits;
                        lim9.min = -45f;
                        lim9.max = 90f;
                        Limb9Joint.limits = lim9;
                        Limb9.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb8.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb9.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb8.GetComponent<CirculationBehaviour>(),
   };
                        Limb9.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb8.GetComponent<LimbBehaviour>(),
   };
                        Limb9.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb8.GetComponent<SkinMaterialHandler>(),
   };
                        Limb9Joint.useLimits = true;
                        Limb10.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb10Joint = Limb10.GetComponent<LimbBehaviour>().Joint;
                        Limb10Joint.anchor = new Vector2(0.001512408f, 0.1103727f);
                        Limb10Joint.autoConfigureConnectedAnchor = true; Limb10Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim10 = Limb10Joint.limits;
                        lim10.min = 0f;
                        lim10.max = 90f;
                        Limb10Joint.limits = lim10;
                        Limb10.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb11.GetComponent<ConnectedNodeBehaviour>(),
       Limb2.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb10.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb11.GetComponent<CirculationBehaviour>(),
       Limb2.GetComponent<CirculationBehaviour>(),
   };
                        Limb10.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb11.GetComponent<LimbBehaviour>(),
       Limb2.GetComponent<LimbBehaviour>(),
   };
                        Limb10.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb11.GetComponent<SkinMaterialHandler>(),
       Limb2.GetComponent<SkinMaterialHandler>(),
   };
                        Limb10Joint.useLimits = false;
                        Limb11.GetComponent<GoreStringBehaviour>().Other = Limb10.GetComponent<Rigidbody2D>();
                        var Limb11Joint = Limb11.GetComponent<LimbBehaviour>().Joint;
                        Limb11Joint.anchor = new Vector2(-8.60095E-05f, 0.1557184f);
                        Limb11Joint.autoConfigureConnectedAnchor = true; Limb11Joint.connectedBody = Limb10.GetComponent<Rigidbody2D>();
                        var lim11 = Limb11Joint.limits;
                        lim11.min = -135f;
                        lim11.max = 0f;
                        Limb11Joint.limits = lim11;
                        Limb11.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb12.GetComponent<ConnectedNodeBehaviour>(),
       Limb10.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb11.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb12.GetComponent<CirculationBehaviour>(),
       Limb10.GetComponent<CirculationBehaviour>(),
   };
                        Limb11.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb12.GetComponent<LimbBehaviour>(),
       Limb10.GetComponent<LimbBehaviour>(),
   };
                        Limb11.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb12.GetComponent<SkinMaterialHandler>(),
       Limb10.GetComponent<SkinMaterialHandler>(),
   };
                        Limb11Joint.useLimits = true;
                        Limb12.GetComponent<GoreStringBehaviour>().Other = Limb11.GetComponent<Rigidbody2D>();
                        var Limb12Joint = Limb12.GetComponent<LimbBehaviour>().Joint;
                        Limb12Joint.anchor = new Vector2(-8.618832E-05f, 0.142022f);
                        Limb12Joint.autoConfigureConnectedAnchor = true; Limb12Joint.connectedBody = Limb11.GetComponent<Rigidbody2D>();
                        var lim12 = Limb12Joint.limits;
                        lim12.min = -24.12099f;
                        lim12.max = 22.79651f;
                        Limb12Joint.limits = lim12;
                        Limb12.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb11.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb12.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb11.GetComponent<CirculationBehaviour>(),
   };
                        Limb12.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb11.GetComponent<LimbBehaviour>(),
   };
                        Limb12.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb11.GetComponent<SkinMaterialHandler>(),
   };
                        Limb12Joint.useLimits = true;
                        Limb13.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb13Joint = Limb13.GetComponent<LimbBehaviour>().Joint;
                        Limb13Joint.anchor = new Vector2(0.001299381f, 0.1087743f);
                        Limb13Joint.autoConfigureConnectedAnchor = true; Limb13Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim13 = Limb13Joint.limits;
                        lim13.min = 0f;
                        lim13.max = 90f;
                        Limb13Joint.limits = lim13;
                        Limb13.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb14.GetComponent<ConnectedNodeBehaviour>(),
       Limb2.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb13.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb14.GetComponent<CirculationBehaviour>(),
       Limb2.GetComponent<CirculationBehaviour>(),
   };
                        Limb13.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb14.GetComponent<LimbBehaviour>(),
       Limb2.GetComponent<LimbBehaviour>(),
   };
                        Limb13.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb14.GetComponent<SkinMaterialHandler>(),
       Limb2.GetComponent<SkinMaterialHandler>(),
   };
                        Limb13Joint.useLimits = false;
                        Limb14.GetComponent<GoreStringBehaviour>().Other = Limb13.GetComponent<Rigidbody2D>();
                        var Limb14Joint = Limb14.GetComponent<LimbBehaviour>().Joint;
                        Limb14Joint.anchor = new Vector2(0.001399636f, 0.1557184f);
                        Limb14Joint.autoConfigureConnectedAnchor = true; Limb14Joint.connectedBody = Limb13.GetComponent<Rigidbody2D>();
                        var lim14 = Limb14Joint.limits;
                        lim14.min = -135f;
                        lim14.max = 0f;
                        Limb14Joint.limits = lim14;
                        Limb14.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb15.GetComponent<ConnectedNodeBehaviour>(),
       Limb13.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb14.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb15.GetComponent<CirculationBehaviour>(),
       Limb13.GetComponent<CirculationBehaviour>(),
   };
                        Limb14.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb15.GetComponent<LimbBehaviour>(),
       Limb13.GetComponent<LimbBehaviour>(),
   };
                        Limb14.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb15.GetComponent<SkinMaterialHandler>(),
       Limb13.GetComponent<SkinMaterialHandler>(),
   };
                        Limb14Joint.useLimits = true;
                        Limb15.GetComponent<LimbBehaviour>().Joint = Limb15.AddComponent<HingeJoint2D>();
                        Limb15.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb15.GetComponent<GoreStringBehaviour>().Other = Limb14.GetComponent<Rigidbody2D>();
                        var Limb15Joint = Limb15.GetComponent<LimbBehaviour>().Joint;
                        Limb15Joint.anchor = new Vector2(-0.003395796f, 0.1404236f);
                        Limb15Joint.autoConfigureConnectedAnchor = true; Limb15Joint.connectedBody = Limb14.GetComponent<Rigidbody2D>();
                        var lim15 = Limb15Joint.limits;
                        lim15.min = -17.87869f;
                        lim15.max = 29.05462f;
                        Limb15Joint.limits = lim15;
                        Limb15.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb14.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb15.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb14.GetComponent<CirculationBehaviour>(),
   };
                        Limb15.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb14.GetComponent<LimbBehaviour>(),
   };
                        Limb15.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb14.GetComponent<SkinMaterialHandler>(),
   };
                        Limb15Joint.useLimits = true;


                        for (int i = limbCount; i < person.Limbs.Length; i++)
                        {
                            person.Limbs[i].PhysicalBehaviour.Disintegrate();
                        }

                        foreach (var Limb in person.Limbs)
                        {
                            Limb.gameObject.FixColliders();
                        }
                        var nocol = Instance.AddComponent<NoCollide>();
                        nocol.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                        nocol.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();

                        person.LinkedPoses[PoseState.Rest].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {

                            var newprops = GameObject.Instantiate(limb.PhysicalBehaviour.Properties);
                            newprops.Flammability = 0;
                            limb.PhysicalBehaviour.Properties = newprops;

                            if (!limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                            {
                                limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                            }
                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Rest].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Rest].ConstructDictionary();

                        person.LinkedPoses[PoseState.Protective].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {
                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Protective].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Protective].ConstructDictionary();

                        foreach (var item in person.Limbs)
                        {
                            if (item.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {
                                item.NodeBehaviour.IsRoot = true;
                                item.NodeBehaviour.Value = 1000000;
                            }
                            else
                            {
                                item.NodeBehaviour.IsRoot = false;
                                item.NodeBehaviour.Value = 100000;
                            }
                        }

                        foreach (var item in person.Limbs)
                        {
                            if (item.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {
                                item.NodeBehaviour.RootPropagation();
                            }
                        }
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Squirtle",
                    DescriptionOverride = "A water type starter pokemon!",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/SquirtleT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (!limb.HasBrain)
                            {
                                limb.transform.parent.localPosition = Vector3.zero;
                            }
                            else
                            {
                                limb.transform.GetChild(0).gameObject.SetActive(false);
                            }
                            if (limb.gameObject.GetComponent<GripBehaviour>() != null)
                            {
                                GameObject.Destroy(limb.gameObject.GetComponent<GripBehaviour>());
                            }
                        }


                        PersonBehaviour person = Instance.GetComponent<PersonBehaviour>();
                        person.CountDeathAsStat = false;
                        GameObject Limb1 = person.Limbs[0].gameObject;
                        Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteSkin1.png");
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteFlesh1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteBone1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteDamage1.png").texture);
                        Limb1.transform.localPosition = new Vector3(0.01428571f, 0.3f, 0f);
                        Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                        Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb1.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb1.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb1.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb1.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb1.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb1.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb1.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb1.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb1.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb1.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb1.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb1.GetComponent<LimbBehaviour>().IsLethalToBreak = true;
                        Limb1.GetComponent<LimbBehaviour>().HasBrain = true;
                        Limb1.gameObject.AddComponent<Watergun>();
                        GameObject Limb2 = person.Limbs[1].gameObject;
                        Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteSkin2.png");
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteFlesh2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteBone2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteDamage2.png").texture);
                        Limb2.transform.localPosition = new Vector3(-0.01428571f, -0.01428571f, 0f);
                        Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb2.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb2.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb2.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb2.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb2.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb2.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb2.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb2.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb2.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb2.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb2.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb2.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb2.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb3 = person.Limbs[2].gameObject;
                        Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteSkin3.png");
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteFlesh3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteBone3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteDamage3.png").texture);
                        Limb3.transform.localPosition = new Vector3(0.01428571f, -0.2428571f, -0.1f);
                        Limb3.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb3.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb3.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb3.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb3.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb3.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb3.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb3.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb3.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb3.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb3.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb3.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb3.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb3.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb3.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb3.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb4 = person.Limbs[3].gameObject;
                        Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteSkin4.png");
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteFlesh4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteBone4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteDamage4.png").texture);
                        Limb4.transform.localPosition = new Vector3(0.01428571f, -0.2428571f, 0.1f);
                        Limb4.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb4.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb4.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb4.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb4.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb4.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb4.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb4.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb4.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb4.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb4.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb4.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb4.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb4.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb5 = person.Limbs[4].gameObject;
                        Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteSkin5.png");
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteFlesh5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteBone5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteDamage5.png").texture);
                        Limb5.transform.localPosition = new Vector3(0.1142857f, 0.01428571f, -0.1f);
                        Limb5.transform.eulerAngles = new Vector3(0f, 0f, 45f) * Mathf.Sign(person.transform.localScale.x);
                        Limb5.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb5.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb5.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb5.GetComponent<LimbBehaviour>().BaseStrength = 1f;
                        Limb5.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb5.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb5.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb5.GetComponent<LimbBehaviour>().FakeUprightForce = 0f;
                        Limb5.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb5.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb5.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb5.AddComponent<GripBehaviour>().GripPosition = new Vector3(0.01010152f, -0.1111168f, ModAPI.PixelSize * 6f);
                        Limb5.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb5.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb5.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb5.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb6 = person.Limbs[5].gameObject;
                        Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteSkin6.png");
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteFlesh6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteBone6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteDamage6.png").texture);
                        Limb6.transform.localPosition = new Vector3(0.1142857f, 0.01428571f, 0.1f);
                        Limb6.transform.eulerAngles = new Vector3(0f, 0f, 45f) * Mathf.Sign(person.transform.localScale.x);
                        Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb6.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb6.GetComponent<LimbBehaviour>().BaseStrength = 1f;
                        Limb6.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb6.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb6.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb6.GetComponent<LimbBehaviour>().FakeUprightForce = 0f;
                        Limb6.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb6.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb6.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb6.AddComponent<GripBehaviour>().GripPosition = new Vector3(0.01010152f, -0.1111168f, ModAPI.PixelSize * 6f);
                        Limb6.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb6.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb6.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb6.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb7 = person.Limbs[6].gameObject;
                        Limb7.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteSkin7.png");
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteFlesh7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteBone7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/CustomEntities/SquirtleCreatureSprites/LimbSpriteDamage7.png").texture);
                        Limb7.transform.localPosition = new Vector3(-0.3f, -0.07142857f, 0f);
                        Limb7.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb7.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb7.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb7.GetComponent<SpriteRenderer>().sortingOrder = -1;
                        Limb7.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb7.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb7.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb7.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb7.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb7.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb7.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb7.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb7.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb7.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb7.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb7.GetComponent<LimbBehaviour>().HasBrain = false;
                        int limbCount = 7;

                        Limb1.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb1Joint = Limb1.GetComponent<LimbBehaviour>().Joint;
                        Limb1Joint.anchor = new Vector2(-0.01150635f, -0.1283016f);
                        Limb1Joint.autoConfigureConnectedAnchor = true; Limb1Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim1 = Limb1Joint.limits;
                        lim1.min = -56.76899f;
                        lim1.max = 77.27274f;
                        Limb1Joint.limits = lim1;
                        Limb1.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb1.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb1.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb1.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb1Joint.useLimits = true;
                        GameObject.Destroy(Limb2.GetComponent<LimbBehaviour>().Joint);
                        Limb2.GetComponent<LimbBehaviour>().HasJoint = false;
                        Limb2.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
                   Limb4.GetComponent<ConnectedNodeBehaviour>(),
                   Limb3.GetComponent<ConnectedNodeBehaviour>(),
                   Limb7.GetComponent<ConnectedNodeBehaviour>(),
                   Limb6.GetComponent<ConnectedNodeBehaviour>(),
                   Limb5.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb2.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
                   Limb4.GetComponent<CirculationBehaviour>(),
                   Limb3.GetComponent<CirculationBehaviour>(),
                   Limb7.GetComponent<CirculationBehaviour>(),
                   Limb6.GetComponent<CirculationBehaviour>(),
                   Limb5.GetComponent<CirculationBehaviour>(),
               };
                        Limb2.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
                   Limb4.GetComponent<LimbBehaviour>(),
                   Limb3.GetComponent<LimbBehaviour>(),
                   Limb7.GetComponent<LimbBehaviour>(),
                   Limb6.GetComponent<LimbBehaviour>(),
                   Limb5.GetComponent<LimbBehaviour>(),
               };
                        Limb2.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
                   Limb4.GetComponent<SkinMaterialHandler>(),
                   Limb3.GetComponent<SkinMaterialHandler>(),
                   Limb7.GetComponent<SkinMaterialHandler>(),
                   Limb6.GetComponent<SkinMaterialHandler>(),
                   Limb5.GetComponent<SkinMaterialHandler>(),
               };
                        Limb3.GetComponent<LimbBehaviour>().Joint = Limb3.AddComponent<HingeJoint2D>();
                        Limb3.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb3.AddComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb3Joint = Limb3.GetComponent<LimbBehaviour>().Joint;
                        Limb3Joint.anchor = new Vector2(-0.02829233f, 0.08523379f);
                        Limb3Joint.autoConfigureConnectedAnchor = true; Limb3Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim3 = Limb3Joint.limits;
                        lim3.min = -90f;
                        lim3.max = 90f;
                        Limb3Joint.limits = lim3;
                        Limb3.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb3.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb3.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb3.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb3Joint.useLimits = true;
                        Limb4.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb4Joint = Limb4.GetComponent<LimbBehaviour>().Joint;
                        Limb4Joint.anchor = new Vector2(-0.02986701f, 0.08219004f);
                        Limb4Joint.autoConfigureConnectedAnchor = true; Limb4Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim4 = Limb4Joint.limits;
                        lim4.min = -90f;
                        lim4.max = 90f;
                        Limb4Joint.limits = lim4;
                        Limb4.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb4.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb4.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb4.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb4Joint.useLimits = true;
                        Limb5.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb5Joint = Limb5.GetComponent<LimbBehaviour>().Joint;
                        Limb5Joint.anchor = new Vector2(-0.01365715f, 0.0987228f);
                        Limb5Joint.autoConfigureConnectedAnchor = true; Limb5Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim5 = Limb5Joint.limits;
                        lim5.min = 0f;
                        lim5.max = 90f;
                        Limb5Joint.limits = lim5;
                        Limb5.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb5.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb5.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb5.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb5Joint.useLimits = false;
                        Limb6.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb6Joint = Limb6.GetComponent<LimbBehaviour>().Joint;
                        Limb6Joint.anchor = new Vector2(-0.01593018f, 0.09902729f);
                        Limb6Joint.autoConfigureConnectedAnchor = true; Limb6Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim6 = Limb6Joint.limits;
                        lim6.min = 0f;
                        lim6.max = 90f;
                        Limb6Joint.limits = lim6;
                        Limb6.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb6.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb6.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb6.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb6Joint.useLimits = false;
                        Limb7.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb7Joint = Limb7.GetComponent<LimbBehaviour>().Joint;
                        Limb7Joint.anchor = new Vector2(0.1573754f, -0.05813145f);
                        Limb7Joint.autoConfigureConnectedAnchor = true; Limb7Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim7 = Limb7Joint.limits;
                        lim7.min = -90f;
                        lim7.max = 45f;
                        Limb7Joint.limits = lim7;
                        Limb7.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb7.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb7.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb7.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb7Joint.useLimits = true;


                        for (int i = limbCount; i < person.Limbs.Length; i++)
                        {
                            person.Limbs[i].PhysicalBehaviour.Disintegrate();
                        }

                        foreach (var Limb in person.Limbs)
                        {
                            Limb.gameObject.FixColliders();
                        }
                        var nocol = Instance.AddComponent<NoCollide>();
                        nocol.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                        nocol.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();

                        person.LinkedPoses[PoseState.Rest].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {
                            var newprops = GameObject.Instantiate(limb.PhysicalBehaviour.Properties);
                            newprops.Flammability = 0;
                            limb.PhysicalBehaviour.Properties = newprops;

                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Rest].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Rest].ConstructDictionary();

                        person.LinkedPoses[PoseState.Protective].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {
                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Protective].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Protective].ConstructDictionary();

                        foreach (var item in person.Limbs)
                        {
                            if (item.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {
                                item.NodeBehaviour.IsRoot = true;
                                item.NodeBehaviour.Value = 1000000;
                            }
                            else
                            {
                                item.NodeBehaviour.IsRoot = false;
                                item.NodeBehaviour.Value = 100000;
                            }
                        }

                        foreach (var item in person.Limbs)
                        {
                            if (item.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {
                                item.NodeBehaviour.RootPropagation();
                            }
                        }
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Sprigatito",
                    DescriptionOverride = "Sprigatito",
                    CategoryOverride = ModAPI.FindCategory("Pokemon"),
                    ThumbnailOverride = ModAPI.LoadSprite(".png"),
                    AfterSpawn = (Instance) =>
                    {
                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (!limb.HasBrain)
                            {
                                limb.transform.parent.localPosition = Vector3.zero;
                            }
                            else
                            {
                                limb.transform.GetChild(0).gameObject.SetActive(false);
                            }
                            if (limb.gameObject.GetComponent<GripBehaviour>() != null)
                            {
                                GameObject.Destroy(limb.gameObject.GetComponent<GripBehaviour>());
                            }
                        }


                        PersonBehaviour person = Instance.GetComponent<PersonBehaviour>();
                        person.CountDeathAsStat = false;
                        GameObject Limb1 = person.Limbs[0].gameObject;
                        Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteSkin1.png");
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteFlesh1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteBone1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteDamage1.png").texture);
                        Limb1.transform.localPosition = new Vector3(0.1142857f, 0.2285714f, 0f);
                        Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                        Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb1.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb1.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb1.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb1.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb1.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb1.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb1.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb1.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb1.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb1.AddComponent<GripBehaviour>().GripPosition = new Vector3(0.1714286f, -0.1285714f, ModAPI.PixelSize * 6f);
                        Limb1.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb1.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb1.GetComponent<LimbBehaviour>().IsLethalToBreak = true;
                        Limb1.GetComponent<LimbBehaviour>().HasBrain = true;
                        GameObject Limb2 = person.Limbs[1].gameObject;
                        Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteSkin2.png");
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteFlesh2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteBone2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteDamage2.png").texture);
                        Limb2.transform.localPosition = new Vector3(-0.07142857f, 0f, 0f);
                        Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb2.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb2.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb2.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb2.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb2.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb2.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb2.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb2.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb2.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb2.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb2.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb2.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb2.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb3 = person.Limbs[2].gameObject;
                        Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteSkin3.png");
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteFlesh3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteBone3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteDamage3.png").texture);
                        Limb3.transform.localPosition = new Vector3(-0.4f, -0.01428571f, 0f);
                        Limb3.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb3.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb3.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb3.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb3.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb3.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb3.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb3.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb3.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb3.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb3.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb3.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb3.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb3.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb3.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb3.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb4 = person.Limbs[3].gameObject;
                        Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteSkin4.png");
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteFlesh4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteBone4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteDamage4.png").texture);
                        Limb4.transform.localPosition = new Vector3(-0.1857143f, -0.1857143f, 0.1f);
                        Limb4.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb4.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb4.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb4.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb4.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb4.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb4.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb4.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb4.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb4.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb4.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb4.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb4.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb4.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb5 = person.Limbs[4].gameObject;
                        Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteSkin5.png");
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteFlesh5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteBone5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteDamage5.png").texture);
                        Limb5.transform.localPosition = new Vector3(-0.1857143f, -0.1857143f, -0.1f);
                        Limb5.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb5.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb5.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb5.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb5.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb5.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb5.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb5.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb5.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb5.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb5.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb5.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb5.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb5.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb5.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb5.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb6 = person.Limbs[5].gameObject;
                        Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteSkin6.png");
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteFlesh6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteBone6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteDamage6.png").texture);
                        Limb6.transform.localPosition = new Vector3(0.04285714f, -0.1857143f, 0.1f);
                        Limb6.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb6.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb6.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb6.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb6.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb6.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb6.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb6.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb6.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb6.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb6.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb6.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb6.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb6.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb7 = person.Limbs[6].gameObject;
                        Limb7.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteSkin7.png");
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteFlesh7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteBone7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("SprigatitoCreatureSprites/LimbSpriteDamage7.png").texture);
                        Limb7.transform.localPosition = new Vector3(0.04285714f, -0.1857143f, -0.1f);
                        Limb7.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb7.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb7.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb7.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb7.GetComponent<LimbBehaviour>().BaseStrength = 7f;
                        Limb7.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb7.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb7.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb7.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb7.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb7.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb7.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb7.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb7.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb7.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb7.GetComponent<LimbBehaviour>().HasBrain = false;
                        int limbCount = 7;

                        GameObject.Destroy(Limb1.GetComponent<LimbBehaviour>().Joint);
                        Limb1.GetComponent<LimbBehaviour>().HasJoint = false;
                        Limb1.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb1.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb1.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb1.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb2.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb2Joint = Limb2.GetComponent<LimbBehaviour>().Joint;
                        Limb2Joint.anchor = new Vector2(0.1334765f, 0.05695242f);
                        Limb2Joint.autoConfigureConnectedAnchor = true; Limb2Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim2 = Limb2Joint.limits;
                        lim2.min = -65.6236f;
                        lim2.max = 67.87809f;
                        Limb2Joint.limits = lim2;
                        Limb2.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
                   Limb7.GetComponent<ConnectedNodeBehaviour>(),
                   Limb6.GetComponent<ConnectedNodeBehaviour>(),
                   Limb5.GetComponent<ConnectedNodeBehaviour>(),
                   Limb4.GetComponent<ConnectedNodeBehaviour>(),
                   Limb3.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb2.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
                   Limb7.GetComponent<CirculationBehaviour>(),
                   Limb6.GetComponent<CirculationBehaviour>(),
                   Limb5.GetComponent<CirculationBehaviour>(),
                   Limb4.GetComponent<CirculationBehaviour>(),
                   Limb3.GetComponent<CirculationBehaviour>(),
               };
                        Limb2.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
                   Limb7.GetComponent<LimbBehaviour>(),
                   Limb6.GetComponent<LimbBehaviour>(),
                   Limb5.GetComponent<LimbBehaviour>(),
                   Limb4.GetComponent<LimbBehaviour>(),
                   Limb3.GetComponent<LimbBehaviour>(),
               };
                        Limb2.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
                   Limb7.GetComponent<SkinMaterialHandler>(),
                   Limb6.GetComponent<SkinMaterialHandler>(),
                   Limb5.GetComponent<SkinMaterialHandler>(),
                   Limb4.GetComponent<SkinMaterialHandler>(),
                   Limb3.GetComponent<SkinMaterialHandler>(),
               };
                        Limb2Joint.useLimits = true;
                        Limb3.GetComponent<LimbBehaviour>().Joint = Limb3.AddComponent<HingeJoint2D>();
                        Limb3.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb3.AddComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb3Joint = Limb3.GetComponent<LimbBehaviour>().Joint;
                        Limb3Joint.anchor = new Vector2(0.1309633f, -0.01275664f);
                        Limb3Joint.autoConfigureConnectedAnchor = true; Limb3Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim3 = Limb3Joint.limits;
                        lim3.min = -90f;
                        lim3.max = 90f;
                        Limb3Joint.limits = lim3;
                        Limb3.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb3.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb3.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb3.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb3Joint.useLimits = true;
                        Limb4.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb4Joint = Limb4.GetComponent<LimbBehaviour>().Joint;
                        Limb4Joint.anchor = new Vector2(-0.01387799f, 0.0818201f);
                        Limb4Joint.autoConfigureConnectedAnchor = true; Limb4Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim4 = Limb4Joint.limits;
                        lim4.min = -90f;
                        lim4.max = 90f;
                        Limb4Joint.limits = lim4;
                        Limb4.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb4.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb4.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb4.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb4Joint.useLimits = true;
                        Limb5.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb5Joint = Limb5.GetComponent<LimbBehaviour>().Joint;
                        Limb5Joint.anchor = new Vector2(-0.01612666f, 0.08327514f);
                        Limb5Joint.autoConfigureConnectedAnchor = true; Limb5Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim5 = Limb5Joint.limits;
                        lim5.min = -90f;
                        lim5.max = 90f;
                        Limb5Joint.limits = lim5;
                        Limb5.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb5.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb5.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb5.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb5Joint.useLimits = true;
                        Limb6.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb6Joint = Limb6.GetComponent<LimbBehaviour>().Joint;
                        Limb6Joint.anchor = new Vector2(-0.0141425f, 0.08327514f);
                        Limb6Joint.autoConfigureConnectedAnchor = true; Limb6Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim6 = Limb6Joint.limits;
                        lim6.min = -90f;
                        lim6.max = 90f;
                        Limb6Joint.limits = lim6;
                        Limb6.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb6.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb6.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb6.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb6Joint.useLimits = true;
                        Limb7.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb7Joint = Limb7.GetComponent<LimbBehaviour>().Joint;
                        Limb7Joint.anchor = new Vector2(-0.01255521f, 0.08221692f);
                        Limb7Joint.autoConfigureConnectedAnchor = true; Limb7Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim7 = Limb7Joint.limits;
                        lim7.min = -90f;
                        lim7.max = 90f;
                        Limb7Joint.limits = lim7;
                        Limb7.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb7.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb7.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb7.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb7Joint.useLimits = true;


                        for (int i = limbCount; i < person.Limbs.Length; i++)
                        {
                            person.Limbs[i].PhysicalBehaviour.Disintegrate();
                        }

                        foreach (var Limb in person.Limbs)
                        {
                            Limb.gameObject.FixColliders();
                        }
                        var nocol = Instance.AddComponent<NoCollide>();
                        nocol.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                        nocol.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();

                        person.LinkedPoses[PoseState.Rest].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {
                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Rest].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Rest].ConstructDictionary();

                        person.LinkedPoses[PoseState.Protective].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {
                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Protective].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Protective].ConstructDictionary();

                        foreach (var item in person.Limbs)
                        {
                            if (item.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {
                                item.NodeBehaviour.IsRoot = true;
                                item.NodeBehaviour.Value = 1000000;
                            }
                            else
                            {
                                item.NodeBehaviour.IsRoot = false;
                                item.NodeBehaviour.Value = 100000;
                            }
                        }

                        foreach (var item in person.Limbs)
                        {
                            if (item.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {
                                item.NodeBehaviour.RootPropagation();
                            }
                        }
                    }
                }
            );

            #endregion
        }
    }

    public class SpawnWeaponInFront : MonoBehaviour, Messages.IUse
    {

        public Sprite WeaponSprite;

        public bool Crushes;

        public bool Stabs;

        public void Use(ActivationPropagation activation)
        {
            var weapon = ModAPI.CreatePhysicalObject("SummonedWeapon", WeaponSprite);

            weapon.AddComponent<SpawnedWeaponShit>().crushes = Crushes;
            weapon.GetComponent<SpawnedWeaponShit>().stabs = Stabs;
            weapon.GetComponent<PhysicalBehaviour>().HoldingPositions = ModAPI.FindSpawnable("Brick").Prefab.GetComponent<PhysicalBehaviour>().HoldingPositions;
            weapon.GetComponent<Rigidbody2D>().mass -= 0.1f;
            if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
            {
                weapon.transform.position = transform.position + new Vector3(-1, 0);
            }else
            {
                weapon.transform.position = transform.position + new Vector3(1, 0);
            }
            ModAPI.CreateParticleEffect("Disintegration", weapon.transform.position);
        }

    }

    public class SpawnedWeaponShit : MonoBehaviour
    {
        public bool crushes = false;

        public bool stabs = false;

        public void Start()
        {
            if (stabs)
            {
                GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindSpawnable("Sword").Prefab.GetComponent<PhysicalBehaviour>().Properties;
                GetComponent<PhysicalBehaviour>().HoldingPositions = ModAPI.FindSpawnable("Sword").Prefab.GetComponent<PhysicalBehaviour>().HoldingPositions;
            }
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.gameObject.GetComponent<LimbBehaviour>() && crushes)
            {
                col.collider.gameObject.GetComponent<LimbBehaviour>().BreakBone();
                col.collider.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.AddDamagePoint(DamageType.Stab, col.contacts[0].point, 5);
            }
        }
    }

    public class FirebenderAbility : MonoBehaviour, Messages.IUseContinuous
    {
        public FlamethrowerBehaviour flame;
        public Transform pos;


        public void UseContinuous(ActivationPropagation activation)
        {
            RaycastHit2D hit;

            if (GetComponent<LimbBehaviour>().Person.transform.localScale.x > 0)
            {
                hit = Physics2D.Raycast(transform.position, transform.right, 5);
            }else
            {
                hit = Physics2D.Raycast(transform.position, -transform.right, 5);
            }

            if (hit.collider != null)
            {
                if (hit.collider.GetComponent<PhysicalBehaviour>())
                {
                    hit.collider.GetComponent<PhysicalBehaviour>().Ignite();
                }
            }
        }

        public void Activate(LimbBehaviour limb)
        {
            ModAPI.Notify("Ability Activated!");

            flame = limb.gameObject.AddComponent<FlamethrowerBehaviour>();
            GameObject flamethrowerPrefab = ModAPI.FindSpawnable("Flamethrower").Prefab;
            FlamethrowerBehaviour prefabFlame = flamethrowerPrefab.GetComponent<FlamethrowerBehaviour>();

            flame.particlePrefab = prefabFlame.particlePrefab;
            flame.Effect = FlamethrowerBehaviour.SprayEffect.Ignite;
            
            flame.Range = prefabFlame.Range;
            flame.Angle = 90;
            if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
            {
                flame.Angle = 270;
            }
            flame.RayCount = prefabFlame.RayCount;
            flame.LayerMask = prefabFlame.LayerMask;
            flame.IgnitionSound = prefabFlame.IgnitionSound;
            var sound = limb.gameObject.AddComponent<AudioSource>();
            sound.spatialBlend = 1;
            sound.volume = 2f;
            sound.loop = true;
            limb.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            flame.IgnitionSource = sound;
            limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            GameObject muzzle = new GameObject("Muzzle");
            muzzle.transform.parent = limb.transform;
            muzzle.transform.localPosition = new Vector2(0.2f, 0);
            if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
            {
                muzzle.transform.localRotation = Quaternion.Euler(0, 0, 180);
            }
            flame.Point = muzzle.transform.position;
            flame.Muzzle = muzzle.transform;
        }
    }

    public class FullHeal : MonoBehaviour, Messages.IUseContinuous
    {
        [SerializeField]
        public Color Color;

        [SerializeField]
        int HealthToAdd = 0;
        [SkipSerialisation]
        public string spraycanthingname;
        RaycastHit2D hit;
        public float colorChangeSpeed = 3f;
        public float raycastDistance = 2.5f;

        LayerMask Layers;

        public void UseContinuous(ActivationPropagation activation)
        {
            if (transform.localScale.x > 0)
            {
                hit = Physics2D.Raycast(transform.FindChild("Muzzle").transform.position, transform.right, raycastDistance, Layers);
            }
            else
            {
                hit = Physics2D.Raycast(transform.FindChild("Muzzle").transform.position, -transform.right, raycastDistance, Layers);
            }


            if (hit.collider != null)
            {
                if (hit.collider.TryGetComponent<LimbBehaviour>(out var limbb))
                {
                    foreach (var limb in limbb.Person.Limbs)
                    {
                        limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 2);
                    }
                }
            }
        }

        public void Start()
        {
            Layers = LayerMask.GetMask("Default", "Objects", "Bounds");

            Color = Color.yellow;
        }
    }

    public class BurnHeal : MonoBehaviour, Messages.IUseContinuous
    {
        [SerializeField]
        public Color Color;

        [SerializeField]
        int HealthToAdd = 0;
        [SkipSerialisation]
        public string spraycanthingname;
        RaycastHit2D hit;
        public float colorChangeSpeed = 3f;
        public float raycastDistance = 2.5f;

        LayerMask Layers;

        public void UseContinuous(ActivationPropagation activation)
        {
            if (transform.localScale.x > 0)
            {
                hit = Physics2D.Raycast(transform.FindChild("Muzzle").transform.position, transform.right, raycastDistance, Layers);
            }
            else
            {
                hit = Physics2D.Raycast(transform.FindChild("Muzzle").transform.position, -transform.right, raycastDistance, Layers);
            }


            if (hit.collider != null)
            {
                if (hit.collider.TryGetComponent<LimbBehaviour>(out var limbb))
                {
                    foreach (var limb in limbb.Person.Limbs)
                    {
                        if (limb.Broken)
                        {
                            limb.HealBone();
                        }
                        limb.PhysicalBehaviour.Extinguish();
                        limb.PhysicalBehaviour.BurnIntensity = 0;
                    }
                }
            }
        }

        public void Start()
        {
            Layers = LayerMask.GetMask("Default", "Objects", "Bounds");

            Color = Color.yellow;
        }
    }

    public class HealSpray : MonoBehaviour, Messages.IUseContinuous
    {
        [SerializeField]
        public Color Color;

        [SerializeField]
        int HealthToAdd = 2;
        [SkipSerialisation]
        public string spraycanthingname;
        RaycastHit2D hit;
        public float colorChangeSpeed = 3f;
        public float raycastDistance = 2.5f;

        LayerMask Layers;

        public void UseContinuous(ActivationPropagation activation)
        {
            if (transform.localScale.x > 0)
            {
                hit = Physics2D.Raycast(transform.FindChild("Muzzle").transform.position, transform.right, raycastDistance, Layers);
            }
            else
            {
                hit = Physics2D.Raycast(transform.FindChild("Muzzle").transform.position, -transform.right, raycastDistance, Layers);
            }


            if (hit.collider != null)
            {
                if (hit.collider.TryGetComponent<LimbBehaviour>(out var limbb))
                {
                    foreach (var limb in limbb.Person.Limbs)
                    {
                        if (limb.Broken)
                        {
                            limb.HealBone();
                        }
                        limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("BLOOD"), 0.1f);
                        limb.CirculationBehaviour.HealBleeding();
                        limb.LungsPunctured = false;
                        limb.Health += HealthToAdd;
                        limb.SkinMaterialHandler.RottenProgress -= 1;
                    }
                }
            }
        }

        public void Start()
        {
            Layers = LayerMask.GetMask("Default", "Objects", "Bounds");

            Color = new Color32(153, 128, 203, 200);
        }
    }

    public class ElectricBeam : MonoBehaviour, Messages.IUseContinuous
    {
        private LimbBehaviour limb;
        private AudioSource audioSource;
        private LightningGunBehaviour lightningPrefab;
        private LightningGunBehaviour lightning;
        private Transform bolts;
        private Transform searching;

        public void OnEnable()
        {
            audioSource.Stop();
        }

        public void Start()
        {
            GameObject prefab = ModAPI.FindSpawnable("Stormbaan").Prefab;
            lightningPrefab = prefab.GetComponent<LightningGunBehaviour>();
            bolts = Instantiate(prefab.transform.GetChild(0));
            searching = bolts.transform.GetChild(0);

            foreach (Transform child in bolts)
            {
                if (child.name != searching.name)
                {
                    child.gameObject.SetActive(false);
                }
            }

            lightning = limb.gameObject.GetOrAddComponent<LightningGunBehaviour>();

            audioSource = limb.gameObject.AddComponent<AudioSource>();
            audioSource.clip = Instantiate(lightningPrefab.LoopSource.clip);
            audioSource.loop = true;
            limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            searching.GetChild(0).GetComponent<ParticleSystemRenderer>().materials[1].color = new Color(10f, 10f, 0f, 1f);
            searching.GetChild(0).GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f, 1f);
            searching.GetChild(0).GetComponent<ParticleSystem>().startSize = 0.1f;

            bolts.GetComponent<ParticleSystemRenderer>().materials[1].color = new Color(10f, 10f, 0f, 1f);
            bolts.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f, 1f);
            bolts.GetComponent<ParticleSystem>().startSize = 0.05f;
            bolts.GetComponent<ParticleSystem>().startLifetime = 2.5f;
            bolts.GetComponent<ParticleSystem>().startSpeed = 10f;
            bolts.GetComponent<ParticleSystem>().maxParticles = 5;

            lightning.Range = lightningPrefab.Range;
            lightning.Radius = lightningPrefab.Radius;
            lightning.ChargeOnHit = 0f;
            lightning.PushForce = 5f;
            lightning.VibrateIntensity = 0f;
            lightning.CameraShakeIntensity = 0f;
            lightning.IgnitionChance = 0f;
            lightning.PriorityLayer = lightningPrefab.PriorityLayer;
            lightning.Layers = lightningPrefab.Layers;
            lightning.Start = lightningPrefab.Start;
            lightning.End = lightningPrefab.End;
            lightning.Phys = limb.GetComponent<PhysicalBehaviour>();
            lightning.LoopSource = audioSource;
            lightning.ParticleSystem = bolts.GetComponent<ParticleSystem>();
        }

        public static void AddAbility(LimbBehaviour activationLimb)
        {
            ElectricBeam ability = activationLimb.gameObject.GetOrAddComponent<ElectricBeam>();
            ability.limb = activationLimb;

            activationLimb.gameObject.GetOrAddComponent<UseEventTrigger>().Action = () =>
            {
                ability.Activate();
            };
        }

        public void Activate() { }

        public void UseContinuous(ActivationPropagation activation)
        {
            RaycastHit2D hit = new RaycastHit2D();
            var direction = Modd.CalculateDirection(limb);
            bolts.position = limb.transform.position;
            bolts.rotation = direction == Vector2.left ? limb.transform.rotation * Quaternion.Euler(0, 180, -90) : limb.transform.rotation * Quaternion.Euler(0, 0, -90);

            RaycastHit2D[] hits = Physics2D.RaycastAll(limb.transform.position, Modd.CalculateDirection(limb), 5);
            foreach (var hitt in hits)
            {
                if (hitt.collider.GetComponent<PhysicalBehaviour>())
                {
                    if (hitt.collider.GetComponent<LimbBehaviour>())
                    {
                        if (hitt.collider.GetComponent<LimbBehaviour>().Person != limb.Person)
                        {
                            hit = hitt;
                        }
                    }else
                    {
                        hit = hitt;
                    }
                }
            }
            if (hit.collider.GetComponent<PhysicalBehaviour>())
            {
                hit.collider.GetComponent<PhysicalBehaviour>().charge = 10;
                hit.collider.GetComponent<PhysicalBehaviour>().ChargeBurns = true;
            }
        }
    }

    public class Watergun : MonoBehaviour
    {
        public AudioClip splat;
        private ParticleSystem particleSystem;

        private void Start()
        {
            particleSystem = Instantiate<ParticleSystem>(ModAPI.FindSpawnable("Blood Tank").Prefab.GetComponent<BloodTankBehaviour>().BloodDrainParticles, transform, false);

            particleSystem.transform.localPosition = new Vector2(0.5f, 0);
            ParticleSystem.MainModule main = particleSystem.main;
            ParticleSystem.EmissionModule emission2 = particleSystem.emission;
            main.startColor = new Color(0.1362f, 0.3f, 0.5244f, 1);

            main.startSpeedMultiplier = 20f;
            emission2.rateOverTimeMultiplier = 50f;
            particleSystem.startSpeed = 12;
            particleSystem.emissionRate = 200;
            particleSystem.Stop();
        }

        private void FixedUpdate()
        {
            if (gameObject.GetComponent<PhysicalBehaviour>().IsBeingUsedContinuously())
            {
                particleSystem.Play();
                RaycastHit2D[] hit;

                if (GetComponent<LimbBehaviour>().Person.transform.localScale.x > 0)
                {
                    hit = Physics2D.RaycastAll(transform.position, transform.right, 4);

                }else
                {
                    hit = Physics2D.RaycastAll(transform.position, -transform.right, 4);
                }

                RaycastHit2D hitt = Physics2D.Raycast(new Vector2(9999999, 9999999), Vector2.down);

                foreach (var hi in hit)
                {
                    foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                        if (hi.collider.gameObject != limb.gameObject)
                            hitt = hi;
                }

                if (hitt.collider.TryGetComponent<LimbBehaviour>(out var limbb))
                {
                    foreach (var limb in limbb.Person.Limbs)
                    {
                        limb.PhysicalBehaviour.Extinguish();
                        limb.PhysicalBehaviour.BurnIntensity = 0;

                        limb.Damage(0.1f);
                        limb.SkinMaterialHandler.AddDamagePoint(DamageType.Blunt, hitt.point, Random.Range(0.5f, 5f));
                    }
                }
            }
            else
            {
                particleSystem.Stop();
            }
        }
    }

    public class Modd : MonoBehaviour
    {
        public static Vector2 CalculateDirection(LimbBehaviour limb)
        {
            if (limb.transform.root.localScale.x < 0)
            {
                return Vector2.left;
            }

            return Vector2.right;
        }
    }

    public class Pokeball : MonoBehaviour, Messages.IUse
    {
        public bool Empty = true;

        public bool Active = false;

        public LineRenderer lineRenderer;

        public GameObject Pokemon = null;

        public int CatchChance = 3;
        int randomChance;

        GameObject currentTarget;
        bool releasing = false;

        public bool PokemonOutOfBall = false;

        bool currentlyDoingSomething = false;

        bool HasCaught = false;

        RaycastHit2D hit;

        Vector2 raycastOrigin;

        public Sprite PokeballInactive = Mod.Pokeball;

        public Sprite PokeballActive = Mod.PokeballActive;

        ContextMenuButton PokemonRemover;

        public IEnumerator ZapAnimation()
        {
            while (lineRenderer.enabled)
            {
                yield return new WaitForSeconds(0.1f);

                if (lineRenderer.material.mainTexture == Mod.Zaps[1].texture)
                {
                    lineRenderer.material.mainTexture = Mod.Zaps[0].texture;
                }else
                {
                    lineRenderer.material.mainTexture = Mod.Zaps[1].texture;
                }
                
                lineRenderer.material.mainTextureScale = new Vector2(0.1f, 1f);
                lineRenderer.material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                yield return null;
            }
            yield return null;
        }

        void Start()
        {
            lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
                lineRenderer.textureMode = LineTextureMode.Tile;
                lineRenderer.startWidth = 0.7f;
                lineRenderer.endWidth = 0.7f;
                lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
                lineRenderer.startColor = Color.white;
                lineRenderer.endColor = Color.white;
                lineRenderer.enabled = false;
                lineRenderer.sortingLayerName = "";
                lineRenderer.material.mainTexture = Mod.Zaps[0].texture;
                lineRenderer.material.mainTextureScale = new Vector2(0.1f, 1f);
                lineRenderer.material.mainTexture.wrapMode = TextureWrapMode.Repeat;
            }

            PokemonRemover = new ContextMenuButton("Release Pokemon", "Release Pokemon", "Release Pokemon", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(Pokemon != null && !PokemonOutOfBall)
                        {
                            StartCoroutine(ReleasePokemon(Pokemon));
                        }
                    }
                )
            });
        }

        public void FixedUpdate()
        {
            hit = Physics2D.Raycast(raycastOrigin, transform.right, 10);

            gameObject.GetComponent<Rigidbody2D>().angularVelocity *= 0.9f;

            raycastOrigin = transform.localPosition;

            if (transform.localScale.x < 0)
            {
                hit = Physics2D.Raycast(raycastOrigin, -transform.right, 10);
            }
            else
            {
                hit = Physics2D.Raycast(raycastOrigin, transform.right, 10);
            }

            if (currentTarget != null)
            {
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, transform.position);
                lineRenderer.SetPosition(1, currentTarget.transform.position);
                ModAPI.CreateParticleEffect("Spark", currentTarget.transform.position);
            }

            if (releasing)
            {
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, transform.position);
                lineRenderer.SetPosition(1, currentTarget.transform.position);
                ModAPI.CreateParticleEffect("Spark", currentTarget.transform.position);
            }

            if (PokemonOutOfBall && Pokemon != null)
            {
                if (!Pokemon.GetComponent<PersonBehaviour>().IsAlive())
                {
                    PokemonOutOfBall = false;
                    StartCoroutine(RecapturePokemon(Pokemon));
                }
            }

            if (Pokemon == null && HasCaught)
            {
                Empty = true;
                PokemonOutOfBall = false;
                HasCaught = false;
                Active = false;
                gameObject.GetComponent<SpriteRenderer>().sprite = PokeballInactive;
            }

            
            if (Pokemon != null && !gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Contains(PokemonRemover) && HasCaught)
            {
                GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(PokemonRemover);
            }else if(gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Contains(PokemonRemover) && Pokemon == null)
            {
                GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Remove(PokemonRemover);
            }
        }

        public void Use(ActivationPropagation activation)
        {
            if (Active && Empty)
            {
                Active = false;
                gameObject.GetComponent<SpriteRenderer>().sprite = PokeballInactive;
            }
            else if (!Active && Empty)
            {
                Active = true;
                gameObject.GetComponent<SpriteRenderer>().sprite = PokeballActive;
            }

            if (!PokemonOutOfBall && Pokemon != null && !Empty && !currentlyDoingSomething && HasCaught)
            {
                if (Pokemon.GetComponent<PersonBehaviour>().IsAlive())
                {
                    StartCoroutine(SummonPokemon(Pokemon));
                }
                
            }else if (PokemonOutOfBall && Pokemon != null && !Empty && !currentlyDoingSomething && HasCaught)
            {
                StartCoroutine(RecapturePokemon(Pokemon));
            }

            if (Pokemon != null && HasCaught)
            {
                if (!Pokemon.GetComponent<PersonBehaviour>().IsAlive())
                {
                    ModAPI.CreateParticleEffect("Spark", transform.position);
                }
            }
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (Empty && Active && col.gameObject.GetComponent<LimbBehaviour>() && col.relativeVelocity.magnitude >= 3)
            {
                if (!col.gameObject.GetComponent<LimbBehaviour>().Person.Braindead)
                {
                    foreach (var limb in col.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                    {
                        if (limb.Joint != null)
                        {
                            limb.Joint.autoConfigureConnectedAnchor = false;
                        }
                    }

                    StartCoroutine(CaptureTarget(col.transform));
                }
            }
        }

        IEnumerator CaptureTarget(Transform thing)
        {
            currentlyDoingSomething = true;
            Empty = false;
            gameObject.GetComponent<Rigidbody2D>().velocity = Vector3.zero;

            if (transform.localScale.x > 0)
            {
                gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(-2, 5), ForceMode2D.Impulse);
            }
            else
            {
                gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(2, 5), ForceMode2D.Impulse);
            }
            
            yield return new WaitForSeconds(1);
            gameObject.GetComponent<Rigidbody2D>().simulated = false;
            Vector3 targetDirection = thing.transform.position - transform.position;
            float angle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            lineRenderer.enabled = true;

            StartCoroutine(ZapAnimation());

            foreach (var limb in thing.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
            {
                StartCoroutine(TransparentOverTime(limb.gameObject));
            }

            currentTarget = thing.gameObject;
            StartCoroutine(PlaySound(Mod.Catch));
            yield return new WaitForSeconds(3.5f);

            thing.gameObject.GetComponent<LimbBehaviour>().Person.gameObject.SetActive(false);

            var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

            foreach (var status in limbStatusObjects)
            {
                foreach (var limb in thing.GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                    {
                        status.GetComponent<LimbStatusBehaviour>().enabled = false;
                        var color = status.GetComponent<SpriteRenderer>().color;
                        status.GetComponent<SpriteRenderer>().color = new Color(color.r, color.g, color.b, 0);
                        var color2 = status.transform.GetChild(0).GetComponent<SpriteRenderer>().color;
                        status.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(color2.r, color2.g, color2.b, 0);
                    }
                }
            }

            Pokemon = thing.GetComponent<LimbBehaviour>().Person.gameObject;
            currentTarget = null;
            lineRenderer.enabled = false;
            StartCoroutine(TryCatching(thing.gameObject));
            currentlyDoingSomething = true;
        }

        IEnumerator TransparentOverTime(GameObject AffectedObject)
        {
            var duration = 3.5f;
            float elapsedTime = 0;

            while (elapsedTime < duration)
            {
                AffectedObject.GetComponent<SpriteRenderer>().color = Color.Lerp(Color.white, new Color(1, 1, 1, 0), (elapsedTime / duration));
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator UnTransparentOverTime(GameObject AffectedObject)
        {
            var duration = 3.5f;
            float elapsedTime = 0;

            while (elapsedTime < duration)
            {
                AffectedObject.GetComponent<SpriteRenderer>().color = Color.Lerp(new Color(1, 1, 1, 0), Color.white, (elapsedTime / duration));
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator TryCatching(GameObject Target)
        {
            currentlyDoingSomething = true;
            gameObject.GetComponent<Rigidbody2D>().simulated = true;

            float AvgHealth = 0;
            float AvgInitial = 0;

            foreach (var limb in Pokemon.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limb.Health > -1)
                {
                    AvgHealth += limb.Health;
                }else
                {
                    limb.Health = 0;
                }

                AvgInitial += limb.InitialHealth;
            }

            AvgInitial /= Pokemon.GetComponent<PersonBehaviour>().Limbs.Length;
            AvgHealth /= Pokemon.GetComponent<PersonBehaviour>().Limbs.Length;

            if (AvgHealth > AvgInitial * 0.60)
            {
                randomChance = (UnityEngine.Random.Range(0, CatchChance * 2));
            }
            else if (AvgHealth < AvgInitial * 0.60)
            {
                randomChance = (UnityEngine.Random.Range(0, CatchChance));
            }

            yield return new WaitForSeconds(1);

            gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(0, 1), ForceMode2D.Impulse);
            StartCoroutine(PlaySound(Mod.Wobble));
            yield return new WaitForSeconds(1);

            gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(0, 1), ForceMode2D.Impulse);
            StartCoroutine(PlaySound(Mod.Wobble));
            yield return new WaitForSeconds(1);

            gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(0, 1), ForceMode2D.Impulse);
            StartCoroutine(PlaySound(Mod.Wobble));
            yield return new WaitForSeconds(2);

            if (randomChance == 0 && Pokemon.GetComponent<PersonBehaviour>().IsAlive())
            {
                StartCoroutine(PlaySound(Mod.Caught));
                ModAPI.CreateParticleEffect("BrokenElectronicsSpark", transform.position);
#pragma warning disable CS0618
                ModAPI.CreateParticleEffect("Vapor", transform.position).GetComponent<ParticleSystem>().startColor = Color.cyan;
                ModAPI.CreateParticleEffect("Vapor", transform.position).GetComponent<ParticleSystem>().startColor = Color.cyan;
                ModAPI.CreateParticleEffect("Vapor", transform.position).GetComponent<ParticleSystem>().startColor = Color.cyan;
#pragma warning restore CS0618
                Empty = false;
                Active = false;
                HasCaught = true;
                gameObject.GetComponent<SpriteRenderer>().sprite = PokeballActive;
            }
            else
            {
                StartCoroutine(ReleasePokemon(Pokemon));
            }

            currentlyDoingSomething = false;
        }

        IEnumerator ReleasePokemon(GameObject Target)
        {
            if (!PokemonOutOfBall)
            {
                currentlyDoingSomething = true;
                lineRenderer.enabled = true;
                StartCoroutine(ZapAnimation());
                currentTarget = Target.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
                StartCoroutine(PlaySound(Mod.Release));

                foreach (var limb in Target.GetComponent<PersonBehaviour>().Limbs)
                {

                    Collider2D collider = limb.GetComponent<Collider2D>();

                    foreach (var otherObj in Target.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (otherObj != limb)
                        {
                            Collider2D otherCollider = otherObj.GetComponent<Collider2D>();

                            Physics2D.IgnoreCollision(collider, otherCollider);
                        }
                    }

                }

                if (transform.localScale.x > 0)
                {
                    Vector3 HeadDist = new Vector3(transform.position.x + 3, transform.position.y + 1) - Target.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;

                    foreach (var Limbs in Target.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Limbs.gameObject.transform.position += HeadDist + new Vector3(0f, 0f);
                    }
                }
                else
                {
                    Vector3 HeadDist = new Vector3(transform.position.x - 3, transform.position.y + 1) - Target.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;

                    foreach (var Limbs in Target.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Limbs.gameObject.transform.position += HeadDist + new Vector3(0f, 0f);
                    }
                }



                Target.gameObject.SetActive(true);

                var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

                foreach (var status in limbStatusObjects)
                {
                    foreach (var limb in Target.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                        {
                            status.GetComponent<LimbStatusBehaviour>().enabled = true;
                            var color = status.GetComponent<SpriteRenderer>().color;
                            status.GetComponent<SpriteRenderer>().color = new Color(color.r, color.g, color.b, 1);
                            var color2 = status.transform.GetChild(0).GetComponent<SpriteRenderer>().color;
                            status.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(color2.r, color2.g, color2.b, 1);
                        }
                    }
                }

                foreach (var limb in Target.GetComponent<PersonBehaviour>().Limbs)
                {
                    StartCoroutine(UnTransparentOverTime(limb.gameObject));
                }
                Active = false;
                gameObject.GetComponent<SpriteRenderer>().sprite = PokeballActive;

                yield return new WaitForSeconds(5);

                Pokemon = null;
                Empty = true;
                currentTarget = null;
                lineRenderer.enabled = false;
                HasCaught = false;
                currentlyDoingSomething = false;
            }
        }

        IEnumerator SummonPokemon(GameObject Target)
        {
            currentlyDoingSomething = true;
            lineRenderer.enabled = true;
            StartCoroutine(ZapAnimation());
            currentTarget = Target.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
            StartCoroutine(PlaySound(Mod.Release));

            foreach (var limb in Target.GetComponent<PersonBehaviour>().Limbs)
            {

                Collider2D collider = limb.GetComponent<Collider2D>();

                foreach (var otherObj in Target.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (otherObj != limb)
                    {
                        Collider2D otherCollider = otherObj.GetComponent<Collider2D>();

                        Physics2D.IgnoreCollision(collider, otherCollider);
                    }
                }

            }

            if (transform.localScale.x > 0)
            {
                Vector3 HeadDist = new Vector3(transform.position.x + 3, transform.position.y + 1) - Target.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;

                foreach (var Limbs in Target.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.gameObject.transform.position += HeadDist + new Vector3(0f, 0f);
                }
            }
            else
            {
                Vector3 HeadDist = new Vector3(transform.position.x - 3, transform.position.y + 1) - Target.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;

                foreach (var Limbs in Target.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.gameObject.transform.position += HeadDist + new Vector3(0f, 0f);
                }
            }


            Target.gameObject.SetActive(true);

            var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

            foreach (var status in limbStatusObjects)
            {
                foreach (var limb in Target.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                    {
                        status.GetComponent<LimbStatusBehaviour>().enabled = true;
                        var color = status.GetComponent<SpriteRenderer>().color;
                        status.GetComponent<SpriteRenderer>().color = new Color(color.r, color.g, color.b, 1);
                        var color2 = status.transform.GetChild(0).GetComponent<SpriteRenderer>().color;
                        status.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(color2.r, color2.g, color2.b, 1);
                    }
                }
            }

            foreach (var limb in Target.GetComponent<PersonBehaviour>().Limbs)
            {
                StartCoroutine(UnTransparentOverTime(limb.gameObject));
            }
            Active = false;
            gameObject.GetComponent<SpriteRenderer>().sprite = PokeballActive;

            yield return new WaitForSeconds(3.5f);

            currentTarget = null;
            lineRenderer.enabled = false;

            PokemonOutOfBall = true;
            currentlyDoingSomething = false;
        }

        IEnumerator RecapturePokemon(GameObject Target)
        {
            currentlyDoingSomething = true;
            lineRenderer.enabled = true;
            StartCoroutine(ZapAnimation());
            currentTarget = Target.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
            StartCoroutine(PlaySound(Mod.Catch));

            foreach (var limb in Target.GetComponent<PersonBehaviour>().Limbs)
            {
                StartCoroutine(TransparentOverTime(limb.gameObject));
            }
            gameObject.GetComponent<SpriteRenderer>().sprite = PokeballActive;

            yield return new WaitForSeconds(3.5f);

            lineRenderer.enabled = false;
            currentTarget = null;

            Target.gameObject.SetActive(false);

            var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

            foreach (var status in limbStatusObjects)
            {
                foreach (var limb in Target.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                    {
                        status.GetComponent<LimbStatusBehaviour>().enabled = false;
                        var color = status.GetComponent<SpriteRenderer>().color;
                        status.GetComponent<SpriteRenderer>().color = new Color(color.r, color.g, color.b, 0);
                        var color2 = status.transform.GetChild(0).GetComponent<SpriteRenderer>().color;
                        status.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(color2.r, color2.g, color2.b, 0);
                    }
                }
            }

            PokemonOutOfBall = false;

            currentlyDoingSomething = false;
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX";
            sound.transform.SetParent(gameObject.transform);
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = true;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(4);

            Destroy(sound);
        }

    }

    public class HealMachine : MonoBehaviour, Messages.IUse
    {

        public GameObject FirstCapsule;
        public GameObject SecondCapsule;
        public GameObject ThirdCapsule;

        Vector2 Capsule1Pos;
        Vector2 Capsule2Pos;
        Vector2 Capsule3Pos;

        FixedJoint2D Joint1;
        FixedJoint2D Joint2;
        FixedJoint2D Joint3;

        public void Start()
        {
            Capsule1Pos = new Vector2(-0.28571f, 0.02857f);
            Capsule2Pos = new Vector2(0.0f, 0.02857f);
            Capsule3Pos = new Vector2(0.28571f, 0.02857f);
        }

        public void Use(ActivationPropagation activation)
        {
            StartCoroutine(Heal());
        }

        public IEnumerator Heal()
        {
            StartCoroutine(PlaySound(Mod.Healing));
            yield return new WaitForSeconds(2);
            if (FirstCapsule != null)
            {
                FirstCapsule.transform.parent = null;
                FirstCapsule.GetComponent<SpriteRenderer>().sprite = FirstCapsule.GetComponent<Pokeball>().PokeballActive;
                foreach (var limb in FirstCapsule.GetComponent<Pokeball>().Pokemon.GetComponent<PersonBehaviour>().Limbs)
                {
                    limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 50);
                }
            }

            if (SecondCapsule != null)
            {
                SecondCapsule.transform.parent = null;
                SecondCapsule.GetComponent<SpriteRenderer>().sprite = SecondCapsule.GetComponent<Pokeball>().PokeballActive;
                foreach (var limb in SecondCapsule.GetComponent<Pokeball>().Pokemon.GetComponent<PersonBehaviour>().Limbs)
                {
                    limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 50);
                }
            }

            if (ThirdCapsule != null)
            {
                ThirdCapsule.transform.parent = null;
                ThirdCapsule.GetComponent<SpriteRenderer>().sprite = ThirdCapsule.GetComponent<Pokeball>().PokeballActive;
                foreach (var limb in ThirdCapsule.GetComponent<Pokeball>().Pokemon.GetComponent<PersonBehaviour>().Limbs)
                {
                    limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 50);
                }
            }

            if (Joint1 != null)
            {
                Destroy(Joint1);
            }

            if (Joint2 != null)
            {
                Destroy(Joint2);
            }

            if (Joint3 != null)
            {
                Destroy(Joint3);
            }
            
            FirstCapsule = null;
            SecondCapsule = null;
            ThirdCapsule = null;
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX";
            sound.transform.SetParent(gameObject.transform);
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = true;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(4);

            Destroy(sound);
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.GetComponent<Pokeball>())
            {
                if (col.gameObject.GetComponent<Pokeball>().Pokemon != null)
                {
                    if (!col.gameObject.GetComponent<Pokeball>().Pokemon.GetComponent<PersonBehaviour>().IsAlive() && !col.gameObject.GetComponent<Pokeball>().PokemonOutOfBall)
                    {
                        if (FirstCapsule == null)
                        {
                            FirstCapsule = col.gameObject;
                            FirstCapsule.transform.parent = transform;
                            FirstCapsule.transform.localPosition = Capsule1Pos;
                            FirstCapsule.transform.rotation = new Quaternion();
                            Joint1 = gameObject.AddComponent<FixedJoint2D>();
                            Joint1.connectedBody = col.gameObject.GetComponent<Rigidbody2D>();
                            FirstCapsule.GetComponent<SpriteRenderer>().sprite = FirstCapsule.GetComponent<Pokeball>().PokeballInactive;
                        }
                        else if (SecondCapsule == null)
                        {
                            SecondCapsule = col.gameObject;
                            SecondCapsule.transform.parent = transform;
                            SecondCapsule.transform.localPosition = Capsule2Pos;
                            SecondCapsule.transform.rotation = new Quaternion();
                            Joint2 = gameObject.AddComponent<FixedJoint2D>();
                            Joint2.connectedBody = col.gameObject.GetComponent<Rigidbody2D>();
                            SecondCapsule.GetComponent<SpriteRenderer>().sprite = SecondCapsule.GetComponent<Pokeball>().PokeballInactive;
                        }
                        else if (ThirdCapsule == null)
                        {
                            ThirdCapsule = col.gameObject;
                            ThirdCapsule.transform.parent = transform;
                            ThirdCapsule.transform.localPosition = Capsule3Pos;
                            ThirdCapsule.transform.rotation = new Quaternion();
                            Joint3 = gameObject.AddComponent<FixedJoint2D>();
                            Joint3.connectedBody = col.gameObject.GetComponent<Rigidbody2D>();
                            ThirdCapsule.GetComponent<SpriteRenderer>().sprite = ThirdCapsule.GetComponent<Pokeball>().PokeballInactive;
                        }
                    }
                }
            }
        }
    };
}
