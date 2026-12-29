using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.U2D;
#pragma warning disable CS0618
namespace Mod
{
    public class Mod : MonoBehaviour
    {
        public static Texture HeadFlesh = ModAPI.LoadSprite("Art/TempForScripts/HeadSpriteFlesh.png").texture;
        public static Texture HeadBone = ModAPI.LoadSprite("Art/TempForScripts/HeadSpriteBone.png").texture;
        public static Texture HeadDamage = ModAPI.LoadSprite("Art/TempForScripts/HeadSpriteDamage.png").texture;

        public static Texture UpperBodyFlesh = ModAPI.LoadSprite("Art/TempForScripts/UpperBodySpriteFlesh.png").texture;
        public static Texture UpperBodyBone = ModAPI.LoadSprite("Art/TempForScripts/UpperBodySpriteBone.png").texture;
        public static Texture UpperBodyDamage = ModAPI.LoadSprite("Art/TempForScripts/UpperBodySpriteDamage.png").texture;

        public static Texture MiddleBodyFlesh = ModAPI.LoadSprite("Art/TempForScripts/MiddleBodySpriteFlesh.png").texture;
        public static Texture MiddleBodyBone = ModAPI.LoadSprite("Art/TempForScripts/MiddleBodySpriteBone.png").texture;
        public static Texture MiddleBodyDamage = ModAPI.LoadSprite("Art/TempForScripts/MiddleBodySpriteDamage.png").texture;

        public static Texture LowerBodyFlesh = ModAPI.LoadSprite("Art/TempForScripts/LowerBodySpriteFlesh.png").texture;
        public static Texture LowerBodyBone = ModAPI.LoadSprite("Art/TempForScripts/LowerBodySpriteBone.png").texture;
        public static Texture LowerBodyDamage = ModAPI.LoadSprite("Art/TempForScripts/LowerBodySpriteDamage.png").texture;

        public static Texture UpperArmFlesh = ModAPI.LoadSprite("Art/TempForScripts/UpperArmSpriteFlesh.png").texture;
        public static Texture UpperArmBone = ModAPI.LoadSprite("Art/TempForScripts/UpperArmSpriteBone.png").texture;
        public static Texture UpperArmDamage = ModAPI.LoadSprite("Art/TempForScripts/UpperArmSpriteDamage.png").texture;

        public static Texture LowerArmFlesh = ModAPI.LoadSprite("Art/TempForScripts/LowerArmSpriteFlesh.png").texture;
        public static Texture LowerArmBone = ModAPI.LoadSprite("Art/TempForScripts/LowerArmSpriteBone.png").texture;
        public static Texture LowerArmDamage = ModAPI.LoadSprite("Art/TempForScripts/LowerArmSpriteDamage.png").texture;

        public static Texture UpperLegFlesh = ModAPI.LoadSprite("Art/TempForScripts/UpperLegSpriteFlesh.png").texture;
        public static Texture UpperLegBone = ModAPI.LoadSprite("Art/TempForScripts/UpperLegSpriteBone.png").texture;
        public static Texture UpperLegDamage = ModAPI.LoadSprite("Art/TempForScripts/UpperLegSpriteDamage.png").texture;

        public static Texture LowerLegFlesh = ModAPI.LoadSprite("Art/TempForScripts/LowerLegSpriteFlesh.png").texture;
        public static Texture LowerLegBone = ModAPI.LoadSprite("Art/TempForScripts/LowerLegSpriteBone.png").texture;
        public static Texture LowerLegDamage = ModAPI.LoadSprite("Art/TempForScripts/LowerLegSpriteDamage.png").texture;

        public static Texture FootFlesh = ModAPI.LoadSprite("Art/TempForScripts/FootSpriteFlesh.png").texture;
        public static Texture FootBone = ModAPI.LoadSprite("Art/TempForScripts/FootSpriteBone.png").texture;
        public static Texture FootDamage = ModAPI.LoadSprite("Art/TempForScripts/FootSpriteDamage.png").texture;

        public static Texture2D DamageTexture = ModAPI.LoadSprite("Art/TempForScripts/DamageTexture.png").texture;

        public static Sprite ArcBody = ModAPI.LoadSprite("Art/Objects/ArcBody.png");
        public static Sprite RepulsorCannon = ModAPI.LoadSprite("Art/Skins/Mark-85/Cannon.png");
        public static Sprite NanoBlade = ModAPI.LoadSprite("Art/Skins/Mark-85/Sword.png");

        public static Sprite SuperiorRepulsorCannon = ModAPI.LoadSprite("Art/Skins/Superior/Cannon.png");
        public static Sprite SuperiorNanoBlade = ModAPI.LoadSprite("Art/Skins/Superior/Sword.png");

        public static AudioClip ArcBlast = ModAPI.LoadSound("Sounds/Repulsor.wav");
        public static AudioClip ArcBlast2 = ModAPI.LoadSound("Sounds/Repulsor2.wav");
        public static AudioClip Thruster = ModAPI.LoadSound("Sounds/Thruster.wav");
        public static AudioClip Laser = ModAPI.LoadSound("Sounds/Laser.wav");

        public static AudioClip NanoTransform = ModAPI.LoadSound("Sounds/Nanotech.wav");
        public static AudioClip NanoGunTransform = ModAPI.LoadSound("Sounds/BlasterTransform.wav");
        public static AudioClip SuitUp = ModAPI.LoadSound("Sounds/SuitUp.wav");

        public static Sprite AltHulk = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/AltBod.png");
        public static Sprite Hulk = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin2.png");

        public static Sprite HandNormFront = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin12.png");
        public static Sprite HandNormBack = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin14.png");

        public static Sprite HandFistFront = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/FrontArmFist.png");
        public static Sprite HandFistBack = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/BackArmFist.png");

        public static List<Sprite> LimbSprites(string FilePath)
        {
            List<Sprite> limbSprites = new List<Sprite>();

            string[] spriteNames = { "Head", "UpperBody", "MiddleBody", "LowerBody", "UpperArm", "LowerArm", "UpperLeg", "LowerLeg", "Foot" };

            foreach (string spriteName in spriteNames)
            {
                try
                {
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

        public static void Main()
        {
            ModAPI.RegisterCategory("Nova's Iron Man Mod", "Category for Tony Stark and his various types of suits", ModAPI.LoadSprite("icon.png"));

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[Iron Man Mod] Tony Stark",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "I am Iron Man. The suit and I are one. To turn over the Iron Man suit would be to turn over myself, which is tantamount to indentured servitude or prostitution, depending on what state you're in. You can't have it.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Tony.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Tony/Skin1.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Tony/Head1.png"), null, null, null, null, null, null, null, null);
                    }
                }
            );

            #region Custom Entities

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "[Iron Man Mod] Hulkbuster",
                    DescriptionOverride = " Tony Stark's forty-fourth Iron Man suit, made with the help of Bruce Banner. Created solely for the purpose of restraining Hulk, it is a modular suit that Stark donned while already in another armor, such as the Mark XLIII \n Activate Chest to fly \n Activate Arms to toggle lasers \n Right click arms for fist options \n Right click Upper Body / Head to toggle Helmet",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Hulkbuster.png"),
                    AfterSpawn = (Instance) =>
                    {
                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (!limb.HasBrain)
                            {
                                limb.transform.parent.localPosition = Vector3.zero;
                            }

                            if (limb.gameObject.GetComponent<GripBehaviour>() != null)
                            {
                                GameObject.Destroy(limb.gameObject.GetComponent<GripBehaviour>());
                            }
                        }

                        PersonBehaviour person = Instance.GetComponent<PersonBehaviour>();
                        person.gameObject.AddComponent<SuperMass>().person = person;
                        person.CountDeathAsStat = false;
                        GameObject Limb1 = person.Limbs[0].gameObject;
                        Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin1.png");
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage1.png").texture);
                        Limb1.transform.localPosition = new Vector3(-0.4285714f, 1.342857f, 0f);
                        Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb1.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
                        Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                        Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb1.GetComponent<SpriteRenderer>().sortingOrder = -1;
                        Limb1.GetComponent<LimbBehaviour>().BaseStrength = 1f * 7f;
                        Limb1.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb1.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb1.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb1.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb1.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb1.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb1.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb1.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb1.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb1.GetComponent<LimbBehaviour>().IsLethalToBreak = true;
                        Limb1.GetComponent<LimbBehaviour>().HasBrain = true;
                        GameObject Limb2 = person.Limbs[1].gameObject;
                        Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin2.png");
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage2.png").texture);
                        Limb2.transform.localPosition = new Vector3(-0.7857143f, 1.057143f, 0f);
                        Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb2.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb2.GetComponent<LimbBehaviour>().BaseStrength = 1.2f * 7f;
                        Limb2.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb2.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb2.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb2.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb2.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb2.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb2.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb2.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb2.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb2.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb2.GetComponent<LimbBehaviour>().HasBrain = false;
                        Limb2.AddComponent<BusterThrusterHaver>().person = person;
                        Limb2.AddComponent<EnterableArmorBehaviour>().Head = Limb1.GetComponent<SpriteRenderer>();
                        ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Helmet", "Toggle Helmet", "Toggle Helmet", new UnityAction[1]
                        {
                            (UnityAction)
                            (() =>{
                                    if (Limb2.GetComponent<SpriteRenderer>().sprite == Mod.AltHulk)
                                    {
                                        Limb2.GetComponent<SpriteRenderer>().sprite = Mod.Hulk;
                                        Limb1.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
                                        foreach (SpriteRenderer ren in Limb2.GetComponent<EnterableArmorBehaviour>().Head.GetComponentsInChildren<SpriteRenderer>())
                                        {
                                            ren.color = new Color(0, 0, 0, 0);
                                        }
                                    }
                                    else
                                    {
                                        Limb2.GetComponent<SpriteRenderer>().sprite = Mod.AltHulk;

                                        if(Limb2.GetComponent<EnterableArmorBehaviour>().SentaryMode == true || Limb2.GetComponent<EnterableArmorBehaviour>().SomeoneIsInside == true)
                                        {
                                            Limb1.GetComponent<SpriteRenderer>().color = Color.white;
                                            foreach (SpriteRenderer ren in Limb2.GetComponent<EnterableArmorBehaviour>().Head.GetComponentsInChildren<SpriteRenderer>())
                                            {
                                                ren.color = Color.white;
                                            }
                                        }
                                    }
                                }
                            )
                        });

                        Limb2.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                        GameObject Limb3 = person.Limbs[2].gameObject;
                        Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin3.png");
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage3.png").texture);
                        Limb3.transform.localPosition = new Vector3(-0.6714286f, 0.2142857f, 0f);
                        Limb3.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb3.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb3.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb3.GetComponent<SpriteRenderer>().sortingOrder = -1;
                        Limb3.GetComponent<LimbBehaviour>().BaseStrength = 1.2f * 7f;
                        Limb3.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb3.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb3.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb3.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb3.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb3.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb3.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb3.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb3.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb3.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb3.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb4 = person.Limbs[3].gameObject;
                        Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin4.png");
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage4.png").texture);
                        Limb4.transform.localPosition = new Vector3(-0.7142857f, -0.1142857f, 0f);
                        Limb4.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb4.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb4.GetComponent<LimbBehaviour>().BaseStrength = 1.2f * 7f;
                        Limb4.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb4.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb4.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb4.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb4.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb4.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb4.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb4.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb4.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb4.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb4.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb5 = person.Limbs[4].gameObject;
                        Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin5.png");
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage5.png").texture);
                        Limb5.transform.localPosition = new Vector3(-0.5714286f, -0.6714286f, -0.1f);
                        Limb5.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb5.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb5.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb5.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb5.GetComponent<LimbBehaviour>().BaseStrength = 1.2f * 7f;
                        Limb5.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb5.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb5.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb5.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb5.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb5.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb5.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb5.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb5.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb5.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb5.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb6 = person.Limbs[5].gameObject;
                        Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin6.png");
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage6.png").texture);
                        Limb6.transform.localPosition = new Vector3(-0.6285715f, -1.8f, -0.1f);
                        Limb6.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb6.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb6.GetComponent<LimbBehaviour>().BaseStrength = 1f * 7f;
                        Limb6.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb6.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb6.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb6.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb6.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb6.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb6.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb6.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb6.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb6.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb6.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb7 = person.Limbs[6].gameObject;
                        Limb7.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin7.png");
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage7.png").texture);
                        Limb7.transform.localPosition = new Vector3(-0.6f, -2.442857f, -0.1f);
                        Limb7.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb7.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb7.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb7.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb7.GetComponent<LimbBehaviour>().BaseStrength = 1f * 7f;
                        Limb7.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb7.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb7.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb7.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb7.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb7.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb7.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb7.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb7.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb7.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb7.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb8 = person.Limbs[7].gameObject;
                        Limb8.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin8.png");
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage8.png").texture);
                        Limb8.transform.localPosition = new Vector3(-0.5714286f, -0.6714286f, 0.1f);
                        Limb8.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb8.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb8.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb8.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb8.GetComponent<LimbBehaviour>().BaseStrength = 1.2f * 7f;
                        Limb8.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb8.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb8.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb8.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb8.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb8.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb8.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb8.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb8.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb8.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb8.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb9 = person.Limbs[8].gameObject;
                        Limb9.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin9.png");
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh9.png").texture);
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone9.png").texture);
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage9.png").texture);
                        Limb9.transform.localPosition = new Vector3(-0.6285715f, -1.8f, 0.1f);
                        Limb9.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb9.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb9.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb9.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb9.GetComponent<LimbBehaviour>().BaseStrength = 1f * 7f;
                        Limb9.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb9.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb9.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb9.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb9.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb9.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb9.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb9.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb9.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb9.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb9.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb10 = person.Limbs[9].gameObject;
                        Limb10.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin10.png");
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh10.png").texture);
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone10.png").texture);
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage10.png").texture);
                        Limb10.transform.localPosition = new Vector3(-0.6f, -2.442857f, 0.1f);
                        Limb10.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb10.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb10.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb10.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb10.GetComponent<LimbBehaviour>().BaseStrength = 1f * 7f;
                        Limb10.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb10.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb10.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb10.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb10.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb10.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb10.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb10.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb10.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb10.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb10.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb11 = person.Limbs[10].gameObject;
                        Limb11.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin11.png");
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh11.png").texture);
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone11.png").texture);
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage11.png").texture);
                        Limb11.transform.localPosition = new Vector3(-0.8285714f, 0.8285714f, -0.1f);
                        Limb11.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb11.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb11.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb11.GetComponent<SpriteRenderer>().sortingOrder = 3;
                        Limb11.GetComponent<LimbBehaviour>().BaseStrength = 0.1f * 7f;
                        Limb11.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb11.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb11.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb11.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb11.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb11.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb11.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb11.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb11.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb11.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb11.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb12 = person.Limbs[11].gameObject;
                        Limb12.GetComponent<SpriteRenderer>().sprite = Mod.HandNormFront;
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh12.png").texture);
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone12.png").texture);
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage12.png").texture);
                        Limb12.transform.localPosition = new Vector3(-0.6571429f, -0.4571429f, -0.1f);
                        Limb12.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb12.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb12.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb12.GetComponent<SpriteRenderer>().sortingOrder = 4;
                        Limb12.GetComponent<LimbBehaviour>().BaseStrength = 0.4f * 7f;
                        Limb12.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb12.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb12.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb12.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb12.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb12.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb12.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb12.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb12.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb12.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb12.GetComponent<LimbBehaviour>().HasBrain = false;
                        Limb12.AddComponent<ChargeBeam>().person = person;
                        Limb12.AddComponent<SuperPunch>().enabled = false; ;
                        ContextMenuButton RemovePerson2 = new ContextMenuButton("Toggle Fist", "Toggle Fist", "Toggle Fist", new UnityAction[1]
{
                            (UnityAction)
                            (() =>{
                                    if (Limb12.GetComponent<SuperPunch>().enabled == true)
                                    {
                                        Limb12.GetComponent<SuperPunch>().enabled = false;
                                        Limb12.GetComponent<SpriteRenderer>().sprite = Mod.HandNormFront;
                                        Limb12.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    }
                                    else
                                    {
                                        Limb12.GetComponent<SuperPunch>().enabled = true;
                                        Limb12.GetComponent<SpriteRenderer>().sprite = Mod.HandFistFront;
                                        Limb12.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    }
                                }
                            )
});

                        Limb12.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson2);
                        GameObject Limb13 = person.Limbs[12].gameObject;
                        Limb13.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin13.png");
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh13.png").texture);
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone13.png").texture);
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage13.png").texture);
                        Limb13.transform.localPosition = new Vector3(-0.8285714f, 0.8285714f, 0.1f);
                        Limb13.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb13.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb13.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb13.GetComponent<SpriteRenderer>().sortingOrder = 3;
                        Limb13.GetComponent<LimbBehaviour>().BaseStrength = 0.1f * 7f;
                        Limb13.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb13.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb13.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb13.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb13.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb13.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb13.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb13.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb13.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb13.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb13.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb14 = person.Limbs[13].gameObject;
                        Limb14.GetComponent<SpriteRenderer>().sprite = Mod.HandNormBack;
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteFlesh14.png").texture);
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteBone14.png").texture);
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteDamage14.png").texture);
                        Limb14.transform.localPosition = new Vector3(-0.6571429f, -0.4571429f, 0.1f);
                        Limb14.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb14.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb14.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb14.GetComponent<SpriteRenderer>().sortingOrder = 4;
                        Limb14.GetComponent<LimbBehaviour>().BaseStrength = 0.4f * 7f;
                        Limb14.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb14.GetComponent<LimbBehaviour>().InitialHealth = 500f;
                        Limb14.GetComponent<LimbBehaviour>().Health = 500f;
                        Limb14.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb14.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb14.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb14.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb14.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb14.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb14.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb14.GetComponent<LimbBehaviour>().HasBrain = false;
                        Limb14.AddComponent<ChargeBeam>().person = person;
                        Limb14.AddComponent<SuperPunch>().enabled = false;
                        ContextMenuButton RemovePerson3 = new ContextMenuButton("Toggle Fist", "Toggle Fist", "Toggle Fist", new UnityAction[1]
{
                            (UnityAction)
                            (() =>{
                                    if (Limb14.GetComponent<SuperPunch>().enabled == true)
                                    {
                                        Limb14.GetComponent<SuperPunch>().enabled = false;
                                        Limb14.GetComponent<SpriteRenderer>().sprite = Mod.HandNormBack;
                                        Limb14.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    }
                                    else
                                    {
                                        Limb14.GetComponent<SuperPunch>().enabled = true;
                                        Limb14.GetComponent<SpriteRenderer>().sprite = Mod.HandFistBack;
                                        Limb14.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    }
                                }
                            )
});

                        Limb14.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson3);

                        int limbCount = 14;

                        var Limb1Joint = Limb1.GetComponent<LimbBehaviour>().Joint;
                        Limb1Joint.anchor = new Vector2(-0.005162358f, -0.1450598f);
                        Limb1Joint.autoConfigureConnectedAnchor = true; Limb1Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim1 = Limb1Joint.limits;
                        lim1.min = -23.19851f;
                        lim1.max = 19.28338f;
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
                        var Limb2Joint = Limb2.GetComponent<LimbBehaviour>().Joint;
                        Limb2Joint.anchor = new Vector2(0.02723944f, -0.6031726f);
                        Limb2Joint.autoConfigureConnectedAnchor = true; Limb2Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                        var lim2 = Limb2Joint.limits;
                        lim2.min = -14.02487f;
                        lim2.max = 10.54424f;
                        Limb2Joint.limits = lim2;
                        Limb2.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb3.GetComponent<ConnectedNodeBehaviour>(),
                   Limb11.GetComponent<ConnectedNodeBehaviour>(),
                   Limb13.GetComponent<ConnectedNodeBehaviour>(),
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb2.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb3.GetComponent<CirculationBehaviour>(),
                   Limb11.GetComponent<CirculationBehaviour>(),
                   Limb13.GetComponent<CirculationBehaviour>(),
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb2.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb3.GetComponent<LimbBehaviour>(),
                   Limb11.GetComponent<LimbBehaviour>(),
                   Limb13.GetComponent<LimbBehaviour>(),
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb2.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb3.GetComponent<SkinMaterialHandler>(),
                   Limb11.GetComponent<SkinMaterialHandler>(),
                   Limb13.GetComponent<SkinMaterialHandler>(),
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb2Joint.useLimits = true;
                        Limb3.GetComponent<LimbBehaviour>().Joint = Limb3.AddComponent<HingeJoint2D>();
                        Limb3.GetComponent<LimbBehaviour>().HasJoint = true;
                        var Limb3Joint = Limb3.GetComponent<LimbBehaviour>().Joint;
                        Limb3Joint.anchor = new Vector2(-0.04264331f, -0.002065822f);
                        Limb3Joint.autoConfigureConnectedAnchor = true; Limb3Joint.connectedBody = Limb4.GetComponent<Rigidbody2D>();
                        var lim3 = Limb3Joint.limits;
                        lim3.min = -45f;
                        lim3.max = 45f;
                        Limb3Joint.limits = lim3;
                        Limb3.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb4.GetComponent<ConnectedNodeBehaviour>(),
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb3.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb4.GetComponent<CirculationBehaviour>(),
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb3.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb4.GetComponent<LimbBehaviour>(),
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb3.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb4.GetComponent<SkinMaterialHandler>(),
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb3Joint.useLimits = true;
                        GameObject.Destroy(Limb4.GetComponent<LimbBehaviour>().Joint);
                        Limb4.GetComponent<LimbBehaviour>().HasJoint = false;
                        Limb4.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb5.GetComponent<ConnectedNodeBehaviour>(),
                   Limb8.GetComponent<ConnectedNodeBehaviour>(),
                   Limb3.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb4.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb5.GetComponent<CirculationBehaviour>(),
                   Limb8.GetComponent<CirculationBehaviour>(),
                   Limb3.GetComponent<CirculationBehaviour>(),
               };
                        Limb4.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb5.GetComponent<LimbBehaviour>(),
                   Limb8.GetComponent<LimbBehaviour>(),
                   Limb3.GetComponent<LimbBehaviour>(),
               };
                        Limb4.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb5.GetComponent<SkinMaterialHandler>(),
                   Limb8.GetComponent<SkinMaterialHandler>(),
                   Limb3.GetComponent<SkinMaterialHandler>(),
               };
                        var Limb5Joint = Limb5.GetComponent<LimbBehaviour>().Joint;
                        Limb5Joint.anchor = new Vector2(-0.07495201f, 0.1543381f);
                        Limb5Joint.autoConfigureConnectedAnchor = true; Limb5Joint.connectedBody = Limb4.GetComponent<Rigidbody2D>();
                        var lim5 = Limb5Joint.limits;
                        lim5.min = -135f;
                        lim5.max = 90f;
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
                        var Limb6Joint = Limb6.GetComponent<LimbBehaviour>().Joint;
                        Limb6Joint.anchor = new Vector2(0.04086113f, 0.68556f);
                        Limb6Joint.autoConfigureConnectedAnchor = true; Limb6Joint.connectedBody = Limb5.GetComponent<Rigidbody2D>();
                        var lim6 = Limb6Joint.limits;
                        lim6.min = 0f;
                        lim6.max = 119.247f;
                        Limb6Joint.limits = lim6;
                        Limb6.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb7.GetComponent<ConnectedNodeBehaviour>(),
                   Limb5.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb6.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb7.GetComponent<CirculationBehaviour>(),
                   Limb5.GetComponent<CirculationBehaviour>(),
               };
                        Limb6.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb7.GetComponent<LimbBehaviour>(),
                   Limb5.GetComponent<LimbBehaviour>(),
               };
                        Limb6.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb7.GetComponent<SkinMaterialHandler>(),
                   Limb5.GetComponent<SkinMaterialHandler>(),
               };
                        Limb6Joint.useLimits = true;
                        var Limb7Joint = Limb7.GetComponent<LimbBehaviour>().Joint;
                        Limb7Joint.anchor = new Vector2(-0.2406131f, 0.03957844f);
                        Limb7Joint.autoConfigureConnectedAnchor = true; Limb7Joint.connectedBody = Limb6.GetComponent<Rigidbody2D>();
                        var lim7 = Limb7Joint.limits;
                        lim7.min = -45f;
                        lim7.max = 45f;
                        Limb7Joint.limits = lim7;
                        Limb7.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb6.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb7.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb6.GetComponent<CirculationBehaviour>(),
               };
                        Limb7.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb6.GetComponent<LimbBehaviour>(),
               };
                        Limb7.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb6.GetComponent<SkinMaterialHandler>(),
               };
                        Limb7Joint.useLimits = true;
                        var Limb8Joint = Limb8.GetComponent<LimbBehaviour>().Joint;
                        Limb8Joint.anchor = new Vector2(-0.07232326f, 0.153708f);
                        Limb8Joint.autoConfigureConnectedAnchor = true; Limb8Joint.connectedBody = Limb4.GetComponent<Rigidbody2D>();
                        var lim8 = Limb8Joint.limits;
                        lim8.min = -135f;
                        lim8.max = 90f;
                        Limb8Joint.limits = lim8;
                        Limb8.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb9.GetComponent<ConnectedNodeBehaviour>(),
                   Limb4.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb8.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb9.GetComponent<CirculationBehaviour>(),
                   Limb4.GetComponent<CirculationBehaviour>(),
               };
                        Limb8.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb9.GetComponent<LimbBehaviour>(),
                   Limb4.GetComponent<LimbBehaviour>(),
               };
                        Limb8.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb9.GetComponent<SkinMaterialHandler>(),
                   Limb4.GetComponent<SkinMaterialHandler>(),
               };
                        Limb8Joint.useLimits = true;
                        var Limb9Joint = Limb9.GetComponent<LimbBehaviour>().Joint;
                        Limb9Joint.anchor = new Vector2(0.0416764f, 0.6800578f);
                        Limb9Joint.autoConfigureConnectedAnchor = true; Limb9Joint.connectedBody = Limb8.GetComponent<Rigidbody2D>();
                        var lim9 = Limb9Joint.limits;
                        lim9.min = 0f;
                        lim9.max = 118.6182f;
                        Limb9Joint.limits = lim9;
                        Limb9.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb10.GetComponent<ConnectedNodeBehaviour>(),
                   Limb8.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb9.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb10.GetComponent<CirculationBehaviour>(),
                   Limb8.GetComponent<CirculationBehaviour>(),
               };
                        Limb9.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb10.GetComponent<LimbBehaviour>(),
                   Limb8.GetComponent<LimbBehaviour>(),
               };
                        Limb9.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb10.GetComponent<SkinMaterialHandler>(),
                   Limb8.GetComponent<SkinMaterialHandler>(),
               };
                        Limb9Joint.useLimits = true;
                        var Limb10Joint = Limb10.GetComponent<LimbBehaviour>().Joint;
                        Limb10Joint.anchor = new Vector2(-0.2411556f, 0.03660774f);
                        Limb10Joint.autoConfigureConnectedAnchor = true; Limb10Joint.connectedBody = Limb9.GetComponent<Rigidbody2D>();
                        var lim10 = Limb10Joint.limits;
                        lim10.min = -45f;
                        lim10.max = 45f;
                        Limb10Joint.limits = lim10;
                        Limb10.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb9.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb10.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb9.GetComponent<CirculationBehaviour>(),
               };
                        Limb10.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb9.GetComponent<LimbBehaviour>(),
               };
                        Limb10.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb9.GetComponent<SkinMaterialHandler>(),
               };
                        Limb10Joint.useLimits = true;
                        var Limb11Joint = Limb11.GetComponent<LimbBehaviour>().Joint;
                        Limb11Joint.anchor = new Vector2(2.43783E-05f, 0.4687699f);
                        Limb11Joint.autoConfigureConnectedAnchor = true; Limb11Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim11 = Limb11Joint.limits;
                        lim11.min = 0f;
                        lim11.max = 90f;
                        Limb11Joint.limits = lim11;
                        Limb11.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb12.GetComponent<ConnectedNodeBehaviour>(),
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb11.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb12.GetComponent<CirculationBehaviour>(),
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb11.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb12.GetComponent<LimbBehaviour>(),
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb11.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb12.GetComponent<SkinMaterialHandler>(),
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb11Joint.useLimits = false;
                        var Limb12Joint = Limb12.GetComponent<LimbBehaviour>().Joint;
                        Limb12Joint.anchor = new Vector2(-0.1718181f, 0.754497f);
                        Limb12Joint.autoConfigureConnectedAnchor = true; Limb12Joint.connectedBody = Limb11.GetComponent<Rigidbody2D>();
                        var lim12 = Limb12Joint.limits;
                        lim12.min = -135f;
                        lim12.max = 0f;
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
                        var Limb13Joint = Limb13.GetComponent<LimbBehaviour>().Joint;
                        Limb13Joint.anchor = new Vector2(-0.001391411f, 0.4710587f);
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
                        var Limb14Joint = Limb14.GetComponent<LimbBehaviour>().Joint;
                        Limb14Joint.anchor = new Vector2(-0.1709332f, 0.7593105f);
                        Limb14Joint.autoConfigureConnectedAnchor = true; Limb14Joint.connectedBody = Limb13.GetComponent<Rigidbody2D>();
                        var lim14 = Limb14Joint.limits;
                        lim14.min = -135f;
                        lim14.max = 0f;
                        Limb14Joint.limits = lim14;
                        Limb14.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb13.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb14.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb13.GetComponent<CirculationBehaviour>(),
               };
                        Limb14.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb13.GetComponent<LimbBehaviour>(),
               };
                        Limb14.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb13.GetComponent<SkinMaterialHandler>(),
               };
                        Limb14Joint.useLimits = true;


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
                            limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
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

    public class EnterableArmorBehaviour : MonoBehaviour
    {

        public PersonBehaviour Human;
        public bool SomeoneIsInside = false;
        public bool SentaryMode = false;
        public SpriteRenderer Head;
        JointMotor2D LockJoint;
        JointMotor2D LockJoint2;

        public void Start()
        {
            Update();
            LockJoint = new JointMotor2D { maxMotorTorque = 100000 };
            LockJoint2 = new JointMotor2D { maxMotorTorque = 0 };
            ContextMenuButton RemovePerson3 = new ContextMenuButton("Remove From Suit", "Remove From Suit", "Remove From Suit", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        ExitSuit();
                    }
                )
            });

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson3);

            ContextMenuButton RemovePerson4 = new ContextMenuButton("Toggle Sentary Mode", "Toggle Sentary Mode", "Toggle Sentary Mode", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(!SomeoneIsInside)
                        {
                            if(SentaryMode)
                            {
                                SentaryMode = false;
                            }else
                            {
                                SentaryMode = true;
                            }
                            
                        }
                    }
                )
            });

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson4);
        }

        public void Update()
        {
            if (SomeoneIsInside && Human == null)
            {
                SomeoneIsInside = false;
            }

            if (SomeoneIsInside && Human != null && SentaryMode)
            {
                SentaryMode = false;
            }

            if (Human != null && GetComponent<SpriteRenderer>().sprite == Mod.AltHulk)
            {
                Head.color = Color.white;
                foreach (SpriteRenderer ren in Head.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (ren != null && ren.gameObject != Head.gameObject)
                    {
                        ren.color = Color.white;
                    }
                    
                }
            }

            if (SomeoneIsInside || SomeoneIsInside == false && SentaryMode)
            {
                GetComponent<LimbBehaviour>().Person.Consciousness = 1;
                GetComponent<LimbBehaviour>().Person.AdrenalineLevel = 1;

                foreach (var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    limb.Numbness = 0;
                    if (limb.HasJoint)
                    {
                        limb.Joint.motor = LockJoint2;
                    }

                    if (!limb.enabled)
                    {
                        limb.enabled = true;
                    }
                }
            }else
            {
                Head.color = new Color(0, 0, 0, 0);
                foreach (SpriteRenderer ren in Head.GetComponentsInChildren<SpriteRenderer>())
                {
                    ren.color = new Color(0, 0, 0, 0);
                }
                GetComponent<LimbBehaviour>().Person.Consciousness = 0;
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {

                    if (limb.HasJoint)
                    {

                        limb.Joint.motor = LockJoint;
                    }

                    if (limb.enabled)
                    {
                        limb.enabled = false;
                    }
                }
            }
        }

        public void ExitSuit()
        {
            if (SomeoneIsInside)
            {
                Human.gameObject.SetActive(true); StartCoroutine(PlaySound(Mod.SuitUp));

                var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

                foreach (var status in limbStatusObjects)
                {
                    foreach (var limb in Human.Limbs)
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
                StartCoroutine(DisableColliders(Human, GetComponent<LimbBehaviour>().Person, 4f));
                foreach (var limb in Human.Limbs)
                {
                    foreach (var limb2 in Human.Limbs)
                    {
                        Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), limb2.GetComponent<Collider2D>(), true);

                    }
                    if (gameObject.GetComponent<LimbBehaviour>().Person.transform.localScale.x > 0)
                    {
                        limb.transform.position = transform.position - new Vector3(1, 0, 0);
                    }
                    else
                    {
                        limb.transform.position = transform.position + new Vector3(1, 0, 0);
                    }
                }

                foreach (SpriteRenderer ren in Head.GetComponentsInChildren<SpriteRenderer>())
                {
                    if(ren != null && ren.gameObject != Head.gameObject)
                        Destroy(ren.gameObject);
                }
                Human = null;
                SomeoneIsInside = false;
            }
        }

        public void OnDestroy()
        {
            if (SomeoneIsInside)
            {
                Destroy(Human.gameObject);
            }
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {

            if (collision.gameObject.GetComponent<LimbBehaviour>() && collision.relativeVelocity.magnitude >= 3 && !SomeoneIsInside)
            {
                if (collision.gameObject.GetComponent<LimbBehaviour>().SpeciesIdentity != "Android")
                {
                    if (collision.gameObject.GetComponent<LimbBehaviour>().Person.IsAlive())
                    {
                        StartCoroutine(PlaySound(Mod.SuitUp));
                        collision.gameObject.GetComponent<LimbBehaviour>().Person.gameObject.SetActive(false);
                        Human = collision.gameObject.GetComponent<LimbBehaviour>().Person;
                        Head.sprite = collision.gameObject.GetComponent<LimbBehaviour>().Person.Limbs[0].GetComponent<SpriteRenderer>().sprite;
                        SomeoneIsInside = true;
                        SentaryMode = false;

                        var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

                        foreach (var status in limbStatusObjects)
                        {
                            foreach (var limb in Human.Limbs)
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

                        foreach (var limb in collision.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            if(limb.name == "Head")
                            {
                                foreach (SpriteRenderer ren in limb.GetComponentsInChildren<SpriteRenderer>())
                                {
                                    if (ren.gameObject != limb.gameObject)
                                    {
                                        GameObject thing = new GameObject("Accessory");
                                        thing.AddComponent<SpriteRenderer>().sprite = ren.sprite;
                                        if (limb.GetComponent<SpriteRenderer>().sortingOrder > ren.sortingOrder)
                                        {
                                            thing.GetComponent<SpriteRenderer>().sortingOrder = Head.sortingOrder - 1;
                                        }
                                        else
                                        {
                                            thing.GetComponent<SpriteRenderer>().sortingOrder = Head.sortingOrder + 1;
                                        }

                                        thing.transform.parent = Head.transform;
                                        thing.transform.localPosition = Vector2.zero;
                                        thing.transform.localRotation = Quaternion.identity;
                                        thing.transform.localScale = Vector2.one;
                                    }
                                }
                            }

                            if (limb.HasJoint)
                            {
                                limb.Joint.autoConfigureConnectedAnchor = false;
                            }
                        }
                    }
                }
            }

        }

        IEnumerator DisableColliders(PersonBehaviour Hum1, PersonBehaviour Hum2, float forhowlong)
        {
            List<Collider2D> collidersToIgnore = new List<Collider2D>();

            foreach (var limb in Hum1.Limbs)
            {
                foreach (var limb2 in Hum2.Limbs)
                {
                    Collider2D collider1 = limb.GetComponent<Collider2D>();
                    Collider2D collider2 = limb2.GetComponent<Collider2D>();

                    Physics2D.IgnoreCollision(collider1, collider2, true);

                    collidersToIgnore.Add(collider1);
                    collidersToIgnore.Add(collider2);
                }
            }

            yield return new WaitForSeconds(forhowlong);

            foreach (var limb in Hum1.Limbs)
            {
                foreach (var limb2 in Hum2.Limbs)
                {
                    Collider2D collider1 = limb.GetComponent<Collider2D>();
                    Collider2D collider2 = limb2.GetComponent<Collider2D>();

                    Physics2D.IgnoreCollision(collider1, collider2, false);
                }
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "Suit SFX";
            sound.transform.SetParent(gameObject.transform);
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(5);

            Destroy(sound);
        }

    }

    public class SuperMass : MonoBehaviour
    {
        public float Mass = 4;
        public PersonBehaviour person;

        public void FixedUpdate()
        {
            foreach (var limb in person.Limbs)
            {
                if(limb.GetComponent<Rigidbody2D>().mass != Mass && limb.name != "Head")
                    limb.GetComponent<Rigidbody2D>().mass = Mass;
            }
        }

    }

    public class SuperPunch : MonoBehaviour
    {
        bool works = true;
        void OnDisable()
        {
            works = false;
        }

        void OnEnable()
        {
            works = true;
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            Vector2 relativeVelocity = collision.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * 5;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 6 && works == true)
            {
                Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - collision.rigidbody.position).normalized;

                float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                if (dotProduct > 0)
                {
                    collision.gameObject.GetComponent<Rigidbody2D>().velocity = -relativeVelocity.normalized * impactStrength;
                    CameraShakeBehaviour.main.Shake(5, base.transform.position);
                }

            }
        }
    }

    public class ChargeBeam : MonoBehaviour, Messages.IUse
    {
        public PersonBehaviour person;

        AudioSource Source;
        bool doingTransition;
        bool Lasering;

        RaycastHit2D hit;
        LineRenderer line;
        GameObject RaycastPoint;
        GameObject RaycastPoint2;
        public float blastRadius = 20f;
        public float maxForce = 5f;
        public float crushRadius = 5f;

        public void Start()
        {
            line = gameObject.GetOrAddComponent<LineRenderer>();
            line.startColor = Color.yellow;
            line.endColor = Color.yellow;
            line.startWidth = 0.3f;
            line.endWidth = 0.3f;
            line.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));

            line.material.SetFloat("_GlowIntensity", 0.05f);

            line.material.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            line.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
            line.sortingLayerID = gameObject.GetComponent<SpriteRenderer>().sortingLayerID;
            line.positionCount = 2;
            line.enabled = false;
            Source = gameObject.AddComponent<AudioSource>();
            Source.loop = true;
            Source.clip = Mod.Laser;
            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            RaycastPoint = new GameObject("RaycastPoint");
            RaycastPoint.transform.parent = transform;
            RaycastPoint.transform.localPosition = new Vector2(ModAPI.PixelSize * 3, ModAPI.PixelSize * -11);
            RaycastPoint.transform.localRotation = Quaternion.Euler(0, 0, -80);
            RaycastPoint2 = new GameObject("RaycastPoint2");
            RaycastPoint2.transform.parent = transform;
            RaycastPoint2.transform.localPosition = new Vector2(ModAPI.PixelSize * 3, ModAPI.PixelSize * -11);
            RaycastPoint2.transform.localRotation = Quaternion.Euler(0, 0, -80);
        }

        public void Use(ActivationPropagation activation)
        {

            if (!person.Braindead)
            {
                if (!doingTransition && !Lasering)
                {
                    Transition();
                }
                else if (!doingTransition)
                {
                    Source.Stop();
                    DoneTransition();
                }
            }
        }

        public void Update()
        {
            if (Lasering && person.Braindead)
            {
                DoneTransition();
            }


            if (person.transform.localScale.x > 0)
            {
                hit = Physics2D.Raycast(RaycastPoint2.transform.position, RaycastPoint.transform.right, 200000, LayerMask.GetMask(new string[] { "Objects", "Bounds" }));

            }
            else
            {
                hit = Physics2D.Raycast(RaycastPoint2.transform.position, -RaycastPoint.transform.right, 200000, LayerMask.GetMask(new string[] { "Objects", "Bounds" }));

            }

            if (Lasering)
            {
                line.SetPosition(0, RaycastPoint.transform.position);
                line.SetPosition(1, hit.point);
            }
        }

        public void FixedUpdate()
        {
            Vector2 hitPoint = hit.point;

            if (Lasering)
            {
                if (hit.collider != null)
                {
                    ModAPI.CreateParticleEffect("BigZap", hit.point);
                    if (hit.collider.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        if (limb.Person != GetComponent<LimbBehaviour>().Person)
                        {
                            limb.Damage(1f);
                            limb.PhysicalBehaviour.Temperature += 1f;
                            limb.SkinMaterialHandler.AddDamagePoint(DamageType.Blunt, hit.point, 10);
                            if (hit.collider.TryGetComponent<Rigidbody2D>(out var rb) && hit.collider.GetComponent<SpriteRenderer>())
                            {
                                Vector2 direction = (hit.point - (Vector2)transform.position).normalized;
                                rb.AddForce(direction * 3, ForceMode2D.Impulse);
                            }
                        }
                    }
                    else
                    {
                        if (hit.collider.TryGetComponent<Rigidbody2D>(out var rb) && hit.collider.GetComponent<SpriteRenderer>())
                        {
                            Vector2 direction = (hit.point - (Vector2)transform.position).normalized;
                            rb.AddForce(direction * 3, ForceMode2D.Impulse);
                        }
                    }
                }

                CameraShakeBehaviour.main.Shake(0.1f, transform.position);
            }
        }

        public void Transition()
        {
            doingTransition = true;

            Source.Play();
            line.enabled = true;
            Lasering = true;
            doingTransition = false;
        }

        public void DoneTransition()
        {
            doingTransition = true;

            Source.Stop();
            line.enabled = false;
            Lasering = false;
            doingTransition = false;
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
            sound.transform.parent = transform;
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 0.9f;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }
    }

    public class SuperiorNanoBlade : MonoBehaviour
    {
        public bool usingBlade = false;
        public Sprite OGArmSprite;
        public Vector2 OGBoxColliderSize;
        public Superior mark85;
        PhysicalProperties stabhandproperties;

        public void Update()
        {
            if (!usingBlade)
            {
                if (GetComponent<RepulsorCannons>())
                {
                    if (!GetComponent<RepulsorCannons>().usingCannon)
                    {
                        OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                    }
                }
                if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                {
                    OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(5);

            Destroy(sound);
        }

        public void Unblade()
        {
            if (usingBlade)
            {
                gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                gameObject.GetComponent<PhysicalBehaviour>().Properties = GetComponent<LimbBehaviour>().Person.Limbs[2].PhysicalBehaviour.Properties;
                gameObject.GetComponent<BoxCollider2D>().size = OGBoxColliderSize;
                gameObject.GetComponent<BoxCollider2D>().offset = Vector2.zero;
                foreach (var blast in GetComponents<BlasterBehaviour>())
                {
                    Destroy(blast.Muzzleflash.gameObject);
                    Destroy(blast.blasterSoundSource);
                    Destroy(blast);
                }

                if (mark85.isIron)
                {
                    var target = gameObject;
                    var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    Global.main.AddAudioSource(audiosource, false);
                    if (!GetComponent<AudioDistortionFilter>())
                    {
                        gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }

                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();

                }

                usingBlade = false;
            }
        }

        public void Start()
        {
            OGBoxColliderSize = GetComponent<BoxCollider2D>().size;
            ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nano-Blade", "Toggle Nano-Blade", "Toggle Nano-Blade", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(GetComponent<SpriteMergerAnimator>())
                            return;

                        StartCoroutine(PlaySound(Mod.NanoGunTransform));

                        if(usingBlade)
                        {
                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                            gameObject.GetComponent<PhysicalBehaviour>().Properties = GetComponent<LimbBehaviour>().Person.Limbs[2].PhysicalBehaviour.Properties;
                            gameObject.GetComponent<BoxCollider2D>().size = OGBoxColliderSize;
                            gameObject.GetComponent<BoxCollider2D>().offset = Vector2.zero;
                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            if(mark85.isIron)
                            {
                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
                                audiosource.volume = 0.5f;
                                audiosource.spatialBlend = 1;
                                Global.main.AddAudioSource(audiosource, false);
                                if (!GetComponent<AudioDistortionFilter>())
                                {
                                    gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                }

                                if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                                {
                                    gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                                }
                                blaster.blasterSoundSource = audiosource;
                                blaster.Recoil = 1;

                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }

                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();

                                clips.Add(Mod.ArcBlast);

                                blaster.Clips = clips.ToArray();

                            }

                            usingBlade = false;
                        }else
                        {

                            if(GetComponent<RepulsorCannons>())
                            {
                                if(GetComponent<RepulsorCannons>().usingCannon)
                                {
                                    GetComponent<RepulsorCannons>().UnCannon();
                                    return;
                                }
                            }

                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, Mod.SuperiorNanoBlade, gameObject.GetComponent<SpriteRenderer>().material, false);
                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            stabhandproperties = ScriptableObject.Instantiate(ModAPI.FindPhysicalProperties("AndroidArmour"));
                            stabhandproperties.Sharp = true;

                            stabhandproperties.SharpAxes = new SharpAxis[]
                            {
                                new SharpAxis(Vector2.down, -0.74f, 1f, true, true)
                            };

                            gameObject.GetComponent<LimbBehaviour>().PhysicalBehaviour.Properties = stabhandproperties;

                            GetComponent<BoxCollider2D>().size = new Vector2(OGBoxColliderSize.x, OGBoxColliderSize.y + OGBoxColliderSize.y);
                            GetComponent<BoxCollider2D>().offset = new Vector2(0, -0.2f);

                            usingBlade = true;
                        }
                    }
                )
            }
            );
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

    }

    public class SuperiorCannons : MonoBehaviour
    {
        public bool usingCannon = false;

        public Sprite OGArmSprite;

        public Superior mark85;

        public void Update()
        {
            if (!usingCannon)
            {
                if (GetComponent<NanoBlade>())
                {
                    if (!GetComponent<NanoBlade>().usingBlade)
                    {
                        if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                        {
                            OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                        }
                    }
                } else if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                {
                    OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(5);

            Destroy(sound);
        }

        public void UnCannon()
        {
            if (usingCannon)
            {
                gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                foreach (var blast in GetComponents<BlasterBehaviour>())
                {
                    Destroy(blast.Muzzleflash.gameObject);
                    Destroy(blast.blasterSoundSource);
                    Destroy(blast);
                }

                if (mark85.isIron)
                {
                    var target = gameObject;
                    var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    Global.main.AddAudioSource(audiosource, false);
                    if (!GetComponent<AudioDistortionFilter>())
                    {
                        gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }

                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();

                }

                usingCannon = false;
            }
        }

        public void Start()
        {
            ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Repulsor Cannon", "Toggle Repulsor Cannon", "Toggle Repulsor Cannon", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(GetComponent<SpriteMergerAnimator>())
                            return;

                        StartCoroutine(PlaySound(Mod.NanoGunTransform));

                        if(usingCannon)
                        {
                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            if(mark85.isIron)
                            {
                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
                                audiosource.volume = 0.5f;
                                audiosource.spatialBlend = 1;
                                Global.main.AddAudioSource(audiosource, false);
                                if (!GetComponent<AudioDistortionFilter>())
                                {
                                    gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                }

                                if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                                {
                                    gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                                }
                                blaster.blasterSoundSource = audiosource;
                                blaster.Recoil = 1;

                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }

                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();

                                clips.Add(Mod.ArcBlast);

                                blaster.Clips = clips.ToArray();

                            }

                            usingCannon = false;
                        }else
                        {
                            if(GetComponent<NanoBlade>())
                            {
                                if(GetComponent<NanoBlade>().usingBlade)
                                {
                                    GetComponent<NanoBlade>().Unblade();
                                    return;
                                }
                            }

                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, Mod.SuperiorRepulsorCannon, gameObject.GetComponent<SpriteRenderer>().material, false);

                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
                                audiosource.volume = 0.5f;
                                audiosource.spatialBlend = 1;
                                Global.main.AddAudioSource(audiosource, false);
                                if (!GetComponent<AudioDistortionFilter>())
                                {
                                    gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                }

                                if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                                {
                                    gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                                }

                                blaster.blasterSoundSource = audiosource;
                                blaster.Recoil = 1;

                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;
                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.1f);
                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }
                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                                Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);


                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();
                                clips.Add(Mod.ArcBlast2);
                                blaster.Clips = clips.ToArray();

                                usingCannon = true;
                        }
                    }
                )
            }
            );
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

    }

    public class RepulsorCannons : MonoBehaviour
    {
        public bool usingCannon = false;

        public Sprite OGArmSprite;

        public Mark85 mark85;

        public void Update()
        {
            if (!usingCannon)
            {
                if (GetComponent<NanoBlade>())
                {
                    if (!GetComponent<NanoBlade>().usingBlade)
                    {
                        if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                        {
                            OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                        }
                    }
                }
                else if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                {
                    OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(5);

            Destroy(sound);
        }

        public void UnCannon()
        {
            if (usingCannon)
            {
                gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                foreach (var blast in GetComponents<BlasterBehaviour>())
                {
                    Destroy(blast.Muzzleflash.gameObject);
                    Destroy(blast.blasterSoundSource);
                    Destroy(blast);
                }

                if (mark85.isIron)
                {
                    var target = gameObject;
                    var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    Global.main.AddAudioSource(audiosource, false);
                    if (!GetComponent<AudioDistortionFilter>())
                    {
                        gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }

                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();

                }

                usingCannon = false;
            }
        }

        public void Start()
        {
            ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Repulsor Cannon", "Toggle Repulsor Cannon", "Toggle Repulsor Cannon", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(GetComponent<SpriteMergerAnimator>())
                            return;

                        StartCoroutine(PlaySound(Mod.NanoGunTransform));

                        if(usingCannon)
                        {
                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            if(mark85.isIron)
                            {
                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
                                audiosource.volume = 0.5f;
                                audiosource.spatialBlend = 1;
                                Global.main.AddAudioSource(audiosource, false);
                                if (!GetComponent<AudioDistortionFilter>())
                                {
                                    gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                }

                                if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                                {
                                    gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                                }
                                blaster.blasterSoundSource = audiosource;
                                blaster.Recoil = 1;

                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }

                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();

                                clips.Add(Mod.ArcBlast);

                                blaster.Clips = clips.ToArray();

                            }

                            usingCannon = false;
                        }else
                        {
                            if(GetComponent<NanoBlade>())
                            {
                                if(GetComponent<NanoBlade>().usingBlade)
                                {
                                    GetComponent<NanoBlade>().Unblade();
                                    return;
                                }
                            }

                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, Mod.RepulsorCannon, gameObject.GetComponent<SpriteRenderer>().material, false);

                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
                                audiosource.volume = 0.5f;
                                audiosource.spatialBlend = 1;
                                Global.main.AddAudioSource(audiosource, false);
                                if (!GetComponent<AudioDistortionFilter>())
                                {
                                    gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                }

                                if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                                {
                                    gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                                }

                                blaster.blasterSoundSource = audiosource;
                                blaster.Recoil = 1;

                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;
                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.1f);
                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }
                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                                Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);


                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();
                                clips.Add(Mod.ArcBlast2);
                                blaster.Clips = clips.ToArray();

                                usingCannon = true;
                        }
                    }
                )
            }
            );
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

    }

    public class NanoBlade : MonoBehaviour
    {
        public bool usingBlade = false;
        public Sprite OGArmSprite;
        public Vector2 OGBoxColliderSize;
        public Mark85 mark85;
        PhysicalProperties stabhandproperties;

        public void Update()
        {
            if (!usingBlade)
            {
                if (GetComponent<RepulsorCannons>())
                {
                    if (!GetComponent<RepulsorCannons>().usingCannon)
                    {
                        OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                    }
                }
                if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                {
                    OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(5);

            Destroy(sound);
        }

        public void Unblade()
        {
            if (usingBlade)
            {
                gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                gameObject.GetComponent<PhysicalBehaviour>().Properties = GetComponent<LimbBehaviour>().Person.Limbs[2].PhysicalBehaviour.Properties;
                gameObject.GetComponent<BoxCollider2D>().size = OGBoxColliderSize;
                gameObject.GetComponent<BoxCollider2D>().offset = Vector2.zero;
                foreach (var blast in GetComponents<BlasterBehaviour>())
                {
                    Destroy(blast.Muzzleflash.gameObject);
                    Destroy(blast.blasterSoundSource);
                    Destroy(blast);
                }

                if (mark85.isIron)
                {
                    var target = gameObject;
                    var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    Global.main.AddAudioSource(audiosource, false);
                    if (!GetComponent<AudioDistortionFilter>())
                    {
                        gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }

                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();

                }

                usingBlade = false;
            }
        }

        public void Start()
        {
            OGBoxColliderSize = GetComponent<BoxCollider2D>().size;
            ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nano-Blade", "Toggle Nano-Blade", "Toggle Nano-Blade", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(GetComponent<SpriteMergerAnimator>())
                            return;

                        StartCoroutine(PlaySound(Mod.NanoGunTransform));

                        if(usingBlade)
                        {
                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                            gameObject.GetComponent<PhysicalBehaviour>().Properties = GetComponent<LimbBehaviour>().Person.Limbs[2].PhysicalBehaviour.Properties;
                            gameObject.GetComponent<BoxCollider2D>().size = OGBoxColliderSize;
                            gameObject.GetComponent<BoxCollider2D>().offset = Vector2.zero;
                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            if(mark85.isIron)
                            {
                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
                                audiosource.volume = 0.5f;
                                audiosource.spatialBlend = 1;
                                Global.main.AddAudioSource(audiosource, false);
                                if (!GetComponent<AudioDistortionFilter>())
                                {
                                    gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                }

                                if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                                {
                                    gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                                }
                                blaster.blasterSoundSource = audiosource;
                                blaster.Recoil = 1;

                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }

                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();

                                clips.Add(Mod.ArcBlast);

                                blaster.Clips = clips.ToArray();

                            }

                            usingBlade = false;
                        }else
                        {

                            if(GetComponent<RepulsorCannons>())
                            {
                                if(GetComponent<RepulsorCannons>().usingCannon)
                                {
                                    GetComponent<RepulsorCannons>().UnCannon();
                                    return;
                                }
                            }

                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, Mod.NanoBlade, gameObject.GetComponent<SpriteRenderer>().material, false);
                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            stabhandproperties = ScriptableObject.Instantiate(ModAPI.FindPhysicalProperties("AndroidArmour"));
                            stabhandproperties.Sharp = true;

                            stabhandproperties.SharpAxes = new SharpAxis[]
                            {
                                new SharpAxis(Vector2.down, -0.74f, 1f, true, true)
                            };

                            gameObject.GetComponent<LimbBehaviour>().PhysicalBehaviour.Properties = stabhandproperties;

                            GetComponent<BoxCollider2D>().size = new Vector2(OGBoxColliderSize.x, OGBoxColliderSize.y + OGBoxColliderSize.y);
                            GetComponent<BoxCollider2D>().offset = new Vector2(0, -0.2f);

                            usingBlade = true;
                        }
                    }
                )
            }
            );
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

    }

    public class Superior : MonoBehaviour, Messages.IUse
    {
        public bool isIron = false;
        public bool allowotherpixels = false;
        public Sprite Head;
        public Sprite UpperBody;
        public Sprite MiddleBody;
        public Sprite LowerBody;
        public Sprite UpperArm;
        public Sprite LowerArm;
        public Sprite UpperLeg;
        public Sprite LowerLeg;
        public Sprite Foot;

        public Sprite OGHead;
        public Sprite OGUpperBody;
        public Sprite OGMiddleBody;
        public Sprite OGLowerBody;
        public Sprite OGUpperArm;
        public Sprite OGLowerArm;
        public Sprite OGUpperLeg;
        public Sprite OGLowerLeg;
        public Sprite OGFoot;
        public Sprite OGUpperArmFront;
        public Sprite OGLowerArmFront;
        public Sprite OGUpperLegFront;
        public Sprite OGLowerLegFront;
        public Sprite OGFootFront;

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 1f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

        public void Start()
        {
            StartCoroutine(PlaySound(Mod.NanoTransform));

            foreach (var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.name.Contains("Head") && Head != null)
                {
                    OGHead = limb.GetComponent<SpriteRenderer>().sprite;
                    if (allowotherpixels)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, false);
                    }
                    else
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if(allowotherpixels)
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, false);
                                    }else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    Debug.Log("transforming");
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGHead, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("UpperBody") && UpperBody != null)
                {
                    OGUpperBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);


                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                    {
                        Destroy(blast.Muzzleflash.gameObject);
                        Destroy(blast.blasterSoundSource);
                        Destroy(blast);
                    }
                    if (limb.GetComponent<AudioDistortionFilter>())
                    {
                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    var target = limb.gameObject;
                    var TargetPerson = limb.Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                    else
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    if (!target.GetComponent<AudioDistortionFilter>())
                    {
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioDistortionFilter>());
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                    Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);

                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = limb.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();
                    clips.Add(Mod.ArcBlast2);
                    blaster.Clips = clips.ToArray();

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
{
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                                    {
                                        Destroy(blast.Muzzleflash.gameObject);
                                        Destroy(blast.blasterSoundSource);
                                        Destroy(blast);
                                    }
                                    if (limb.GetComponent<AudioDistortionFilter>())
                                    {
                                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                                    }
                                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                                    }

                                    var target2 = limb.gameObject;
                                    var TargetPerson2 = limb.Person;
                                    var blaster2 = target2.AddComponent<BlasterBehaviour>();
                                    var prefGun2 = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                                    if (TargetPerson2.transform.localScale.x > 0)
                                    {
                                        blaster2.barrelDirection = Vector2.right;
                                        blaster2.barrelPosition = new Vector2(0.2f, 0);
                                    }
                                    else
                                    {
                                        blaster2.barrelDirection = Vector2.right;
                                        blaster2.barrelPosition = new Vector2(0.2f, 0);
                                    }
                                    var audiosource2 = target2.AddComponent<AudioSource>();
                                    audiosource2.volume = 0.5f;
                                    audiosource2.spatialBlend = 1;
                                    if (!target2.GetComponent<AudioDistortionFilter>())
                                    {
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }
                                    else
                                    {
                                        Destroy(target2.GetComponent<AudioDistortionFilter>());
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }

                                    if (!target2.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    else
                                    {
                                        Destroy(target2.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    blaster2.blasterSoundSource = audiosource2;
                                    blaster2.Recoil = 1;

                                    blaster2.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                                    Destroy(blaster2.Bolt.transform.FindChild("glow2").gameObject);

                                    var muzzleflash2 = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                    muzzleflash2.transform.parent = limb.transform;
                                    muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 0);
                                    muzzleflash2.transform.localPosition = new Vector2(0.1f, 0);
                                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                    {
                                        muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 180);
                                        muzzleflash2.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                    }
                                    blaster2.Muzzleflash = muzzleflash2.GetComponent<ParticleSystem>();

                                    blaster2.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                    List<AudioClip> clips2 = new List<AudioClip> { Mod.ArcBlast2 };
                                    blaster2.Clips = clips2.ToArray();

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                                    {
                                        Destroy(blast.Muzzleflash.gameObject);
                                        Destroy(blast.blasterSoundSource);
                                        Destroy(blast);
                                    }
                                    if (limb.GetComponent<AudioDistortionFilter>())
                                    {
                                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                                    }
                                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                                    }

                                }

                            }
                        )
});
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                {
                    OGMiddleBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGMiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("LowerBody") && LowerBody != null)
                {
                    OGLowerBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("UpperArm") && UpperArm != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGUpperArmFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGUpperArm = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("LowerArm") && LowerArm != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGLowerArmFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGLowerArm = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                    {
                        Destroy(blast.Muzzleflash.gameObject);
                        Destroy(blast.blasterSoundSource);
                        Destroy(blast);
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    var target = limb.gameObject;
                    var TargetPerson = limb.Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    if (!target.GetComponent<AudioDistortionFilter>())
                    {
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioDistortionFilter>());
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = limb.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0f, -0.3f);
                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();
                    var repuls = limb.gameObject.AddComponent<SuperiorCannons>();
                    repuls.mark85 = this;
                    repuls.OGArmSprite = LowerArm;

                    var repuls2 = limb.gameObject.AddComponent<SuperiorNanoBlade>();
                    repuls2.mark85 = this;
                    repuls2.OGArmSprite = LowerArm;

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if(limb.GetComponent<SuperiorNanoBlade>().usingBlade)
                                    {
                                        limb.GetComponent<SuperiorNanoBlade>().OGArmSprite = LowerArm;
                                        limb.GetComponent<SuperiorNanoBlade>().Unblade();
                                    }else if(limb.GetComponent<SuperiorCannons>().usingCannon)
                                    {
                                        limb.GetComponent<SuperiorCannons>().OGArmSprite = LowerArm;
                                        limb.GetComponent<SuperiorCannons>().UnCannon();
                                    }else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }

                                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                                    {
                                        Destroy(blast.Muzzleflash.gameObject);
                                        Destroy(blast.blasterSoundSource);
                                        Destroy(blast);
                                    }
                                    if (limb.GetComponent<AudioDistortionFilter>())
                                    {
                                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                                    }
                                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                    var target2 = limb.gameObject;
                                    var TargetPerson2 = limb.Person;
                                    var blaster2 = target2.AddComponent<BlasterBehaviour>();
                                    var prefGun2 = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                    blaster2.barrelDirection = Vector2.down;
                                    if (TargetPerson2.transform.localScale.x > 0)
                                    {
                                        blaster2.barrelPosition = new Vector2(0f, -0.25f);
                                    }
                                    else
                                    {
                                        blaster2.barrelPosition = new Vector2(0f, -0.25f);
                                    }

                                    var audiosource2 = target2.AddComponent<AudioSource>();
                                    audiosource2.volume = 0.5f;
                                    audiosource2.spatialBlend = 1;
                                    if (!target2.GetComponent<AudioDistortionFilter>())
                                    {
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }else
                                    {
                                        Destroy(target2.GetComponent<AudioDistortionFilter>());
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }

                                    if (!target2.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }else
                                    {
                                        Destroy(target2.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    blaster2.blasterSoundSource = audiosource2;
                                    blaster2.Recoil = 1;

                                    blaster2.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                                    var muzzleflash2 = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                    muzzleflash2.transform.parent = limb.transform;
                                    muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                    muzzleflash2.transform.localPosition = new Vector2(0f, -0.3f);
                                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                    {
                                        muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                        muzzleflash2.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                    }
                                    blaster2.Muzzleflash = muzzleflash2.GetComponent<ParticleSystem>();

                                    blaster2.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                    List<AudioClip> clips2 = new List<AudioClip> { Mod.ArcBlast };
                                    blaster2.Clips = clips2.ToArray();

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        if(limb.GetComponent<SuperiorNanoBlade>().usingBlade)
                                        {
                                            limb.GetComponent<SuperiorNanoBlade>().OGArmSprite = OGLowerArmFront;
                                            limb.GetComponent<SuperiorNanoBlade>().Unblade();
                                        }else if(limb.GetComponent<SuperiorCannons>().usingCannon)
                                        {
                                            limb.GetComponent<SuperiorCannons>().OGArmSprite = OGLowerArmFront;
                                            limb.GetComponent<SuperiorCannons>().UnCannon();
                                        }else
                                        {
                                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                        }

                                        foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                                        {
                                            Destroy(blast.Muzzleflash.gameObject);
                                            Destroy(blast.blasterSoundSource);
                                            Destroy(blast);
                                        }
                                        if (limb.GetComponent<AudioDistortionFilter>())
                                        {
                                            Destroy(limb.GetComponent<AudioDistortionFilter>());
                                        }
                                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                                        {
                                            Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        }
                                    }
                                    else
                                    {
                                        if(limb.GetComponent<SuperiorNanoBlade>().usingBlade)
                                        {
                                            limb.GetComponent<SuperiorNanoBlade>().OGArmSprite = OGLowerArm;
                                            limb.GetComponent<SuperiorNanoBlade>().Unblade();
                                        }else if(limb.GetComponent<SuperiorCannons>().usingCannon)
                                        {
                                            limb.GetComponent<SuperiorCannons>().OGArmSprite = OGLowerArm;
                                            limb.GetComponent<SuperiorCannons>().UnCannon();
                                        }else
                                        {
                                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                        }

                                        foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                                        {
                                            Destroy(blast.Muzzleflash.gameObject);
                                            Destroy(blast.blasterSoundSource);
                                            Destroy(blast);
                                        }
                                        if (limb.GetComponent<AudioDistortionFilter>())
                                        {
                                            Destroy(limb.GetComponent<AudioDistortionFilter>());
                                        }
                                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                                        {
                                            Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        }

                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGUpperLegFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGUpperLeg = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGLowerLegFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGLowerLeg = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("Foot") && Foot != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGFootFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGFoot = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                                    limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;
                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFootFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFoot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    if (limb.GetComponent<ThrusterHaver>())
                                    {
                                        foreach (var blast in limb.GetComponents<ThrusterHaver>())
                                        {
                                            if(blast.InFlight)
                                                blast.StopThrusting();

                                            Destroy(blast);
                                        }
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                limb.ImmuneToDamage = true;
                limb.CirculationBehaviour.ImmuneToDamage = true;
                limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
            }
            isIron = true;
        }

        public void Use(ActivationPropagation activation)
        {
            if (!isIron && !GetComponent<SpriteMergerAnimator>())
            {
                StartCoroutine(PlaySound(Mod.NanoTransform));
                foreach (var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                {

                    if (limb.name.Contains("Head") && Head != null)
                    {
                        if (allowotherpixels)
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, false);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("UpperBody") && UpperBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        var target = limb.gameObject;
                        var TargetPerson = limb.Person;
                        foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                        {
                            Destroy(blast.Muzzleflash.gameObject);
                            Destroy(blast.blasterSoundSource);
                            Destroy(blast);
                        }
                        if (limb.GetComponent<AudioDistortionFilter>())
                        {
                            Destroy(GetComponent<AudioDistortionFilter>());
                        }
                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            Destroy(GetComponent<AudioSourceTimeScaleBehaviour>());
                        }
                        var blaster = target.AddComponent<BlasterBehaviour>();
                        var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                        if (TargetPerson.transform.localScale.x > 0)
                        {
                            blaster.barrelDirection = Vector2.right;
                            blaster.barrelPosition = new Vector2(0.2f, 0);
                        }
                        else
                        {
                            blaster.barrelDirection = Vector2.right;
                            blaster.barrelPosition = new Vector2(0.2f, 0);
                        }
                        var audiosource = target.AddComponent<AudioSource>();
                        audiosource.volume = 0.5f;
                        audiosource.spatialBlend = 1;
                        Global.main.AddAudioSource(audiosource, false);
                        if (!GetComponent<AudioDistortionFilter>())
                        {
                            gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                        }

                        if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                        }

                        blaster.blasterSoundSource = audiosource;
                        blaster.Recoil = 1;

                        blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                        Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);

                        var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                        muzzleflash.transform.parent = limb.transform;
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                        muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
                        if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                        {
                            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                            muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                        }
                        blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                        blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                        List<AudioClip> clips = new List<AudioClip>();
                        clips.Add(Mod.ArcBlast2);
                        blaster.Clips = clips.ToArray();
                    }
                    else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerBody") && LowerBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperArm") && UpperArm != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerArm") && LowerArm != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        limb.GetComponent<SuperiorNanoBlade>().OGArmSprite = LowerArm;
                        limb.GetComponent<SuperiorNanoBlade>().Unblade();
                        limb.GetComponent<SuperiorCannons>().OGArmSprite = LowerArm;
                        limb.GetComponent<SuperiorCannons>().UnCannon();
                        var target = limb.gameObject;
                        var TargetPerson = limb.Person;

                        foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                        {
                            Destroy(blast.Muzzleflash.gameObject);
                            Destroy(blast.blasterSoundSource);
                            Destroy(blast);
                        }
                        if (limb.GetComponent<AudioDistortionFilter>())
                        {
                            Destroy(limb.GetComponent<AudioDistortionFilter>());
                        }
                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                        }

                        var blaster = target.AddComponent<BlasterBehaviour>();
                        var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                        blaster.barrelDirection = Vector2.down;
                        if (TargetPerson.transform.localScale.x > 0)
                        {
                            blaster.barrelPosition = new Vector2(0f, -0.25f);
                        }
                        else
                        {
                            blaster.barrelPosition = new Vector2(0f, -0.25f);
                        }

                        var audiosource = target.AddComponent<AudioSource>();
                        audiosource.volume = 0.5f;
                        audiosource.spatialBlend = 1;
                        Global.main.AddAudioSource(audiosource, false);
                        if (!GetComponent<AudioDistortionFilter>())
                        {
                            gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                        }

                        if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                        }
                        blaster.blasterSoundSource = audiosource;
                        blaster.Recoil = 1;

                        blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                        var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                        muzzleflash.transform.parent = limb.transform;
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                        muzzleflash.transform.localPosition = new Vector2(0, -0.3f);
                        if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                        {
                            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                            muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                        }
                        blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                        blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                        List<AudioClip> clips = new List<AudioClip>();

                        clips.Add(Mod.ArcBlast);

                        blaster.Clips = clips.ToArray();

                    }
                    else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("Foot") && Foot != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;
                    }
                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    limb.ImmuneToDamage = true;
                    limb.CirculationBehaviour.ImmuneToDamage = true;
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                }
                isIron = true;
            }
            else if (isIron && !GetComponent<SpriteMergerAnimator>())
            {
                StartCoroutine(PlaySound(Mod.NanoTransform));
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                    {
                        Destroy(blast.Muzzleflash.gameObject);
                        Destroy(blast.blasterSoundSource);
                        Destroy(blast);
                    }
                    if (limb.GetComponent<SuperiorCannons>())
                    {
                        limb.GetComponent<SuperiorCannons>().usingCannon = false;
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    if (limb.GetComponent<AudioDistortionFilter>())
                    {
                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                    }

                    if (limb.GetComponent<ThrusterHaver>())
                    {
                        foreach (var blast in limb.GetComponents<ThrusterHaver>())
                        {
                            if (blast.InFlight)
                                blast.StopThrusting();

                            Destroy(blast);
                        }
                    }

                    if (limb.name.Contains("Head") && Head != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGHead, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperBody") && UpperBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGMiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerBody") && LowerBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperArm") && UpperArm != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("LowerArm") && LowerArm != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        limb.GetComponent<SuperiorNanoBlade>().OGArmSprite = OGLowerArm;
                        limb.GetComponent<SuperiorNanoBlade>().Unblade();
                        limb.GetComponent<SuperiorCannons>().OGArmSprite = OGLowerArm;
                        limb.GetComponent<SuperiorCannons>().UnCannon();
                    }
                    else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("Foot") && Foot != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFootFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFoot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    limb.GetComponent<PhysicalBehaviour>().MakeWeightful();
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                    limb.ImmuneToDamage = false;
                    limb.CirculationBehaviour.ImmuneToDamage = false;

                }
                isIron = false;
            }
        }
    }

    public class Mark85 : MonoBehaviour, Messages.IUse
    {
        public bool isIron = false;
        public Sprite Head;
        public Sprite UpperBody;
        public Sprite MiddleBody;
        public Sprite LowerBody;
        public Sprite UpperArm;
        public Sprite LowerArm;
        public Sprite UpperLeg;
        public Sprite LowerLeg;
        public Sprite Foot;

        public Sprite OGHead;
        public Sprite OGUpperBody;
        public Sprite OGMiddleBody;
        public Sprite OGLowerBody;
        public Sprite OGUpperArm;
        public Sprite OGLowerArm;
        public Sprite OGUpperLeg;
        public Sprite OGLowerLeg;
        public Sprite OGFoot;
        public Sprite OGUpperArmFront;
        public Sprite OGLowerArmFront;
        public Sprite OGUpperLegFront;
        public Sprite OGLowerLegFront;
        public Sprite OGFootFront;

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 1f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

        public void Start()
        {
            StartCoroutine(PlaySound(Mod.NanoTransform));

            foreach (var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.name.Contains("Head") && Head != null)
                {
                    OGHead = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    Debug.Log("transforming");
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGHead, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("UpperBody") && UpperBody != null)
                {
                    OGUpperBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);


                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                    {
                        Destroy(blast.Muzzleflash.gameObject);
                        Destroy(blast.blasterSoundSource);
                        Destroy(blast);
                    }
                    if (limb.GetComponent<AudioDistortionFilter>())
                    {
                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    var target = limb.gameObject;
                    var TargetPerson = limb.Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                    else
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    if (!target.GetComponent<AudioDistortionFilter>())
                    {
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioDistortionFilter>());
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                    Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);

                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = limb.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();
                    clips.Add(Mod.ArcBlast2);
                    blaster.Clips = clips.ToArray();

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
{
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                                    {
                                        Destroy(blast.Muzzleflash.gameObject);
                                        Destroy(blast.blasterSoundSource);
                                        Destroy(blast);
                                    }
                                    if (limb.GetComponent<AudioDistortionFilter>())
                                    {
                                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                                    }
                                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                                    }

                                    var target2 = limb.gameObject;
                                    var TargetPerson2 = limb.Person;
                                    var blaster2 = target2.AddComponent<BlasterBehaviour>();
                                    var prefGun2 = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                                    if (TargetPerson2.transform.localScale.x > 0)
                                    {
                                        blaster2.barrelDirection = Vector2.right;
                                        blaster2.barrelPosition = new Vector2(0.2f, 0);
                                    }
                                    else
                                    {
                                        blaster2.barrelDirection = Vector2.right;
                                        blaster2.barrelPosition = new Vector2(0.2f, 0);
                                    }
                                    var audiosource2 = target2.AddComponent<AudioSource>();
                                    audiosource2.volume = 0.5f;
                                    audiosource2.spatialBlend = 1;
                                    if (!target2.GetComponent<AudioDistortionFilter>())
                                    {
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }
                                    else
                                    {
                                        Destroy(target2.GetComponent<AudioDistortionFilter>());
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }

                                    if (!target2.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    else
                                    {
                                        Destroy(target2.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    blaster2.blasterSoundSource = audiosource2;
                                    blaster2.Recoil = 1;

                                    blaster2.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                                    Destroy(blaster2.Bolt.transform.FindChild("glow2").gameObject);

                                    var muzzleflash2 = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                    muzzleflash2.transform.parent = limb.transform;
                                    muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 0);
                                    muzzleflash2.transform.localPosition = new Vector2(0.1f, 0);
                                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                    {
                                        muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 180);
                                        muzzleflash2.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                    }
                                    blaster2.Muzzleflash = muzzleflash2.GetComponent<ParticleSystem>();

                                    blaster2.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                    List<AudioClip> clips2 = new List<AudioClip> { Mod.ArcBlast2 };
                                    blaster2.Clips = clips2.ToArray();

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                                    {
                                        Destroy(blast.Muzzleflash.gameObject);
                                        Destroy(blast.blasterSoundSource);
                                        Destroy(blast);
                                    }
                                    if (limb.GetComponent<AudioDistortionFilter>())
                                    {
                                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                                    }
                                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                                    }

                                }

                            }
                        )
});
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                {
                    OGMiddleBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGMiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("LowerBody") && LowerBody != null)
                {
                    OGLowerBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("UpperArm") && UpperArm != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGUpperArmFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGUpperArm = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }                                    
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("LowerArm") && LowerArm != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGLowerArmFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGLowerArm = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                    {
                        Destroy(blast.Muzzleflash.gameObject);
                        Destroy(blast.blasterSoundSource); 
                        Destroy(blast);
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    var target = limb.gameObject;
                    var TargetPerson = limb.Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    if (!target.GetComponent<AudioDistortionFilter>())
                    {
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }else
                    {
                        Destroy(target.GetComponent<AudioDistortionFilter>());
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }else
                    {
                        Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = limb.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0f, -0.3f);
                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();
                    var repuls = limb.gameObject.AddComponent<RepulsorCannons>();
                    repuls.mark85 = this;
                    repuls.OGArmSprite = LowerArm;

                    var repuls2 = limb.gameObject.AddComponent<NanoBlade>();
                    repuls2.mark85 = this;
                    repuls2.OGArmSprite = LowerArm;

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if(limb.GetComponent<NanoBlade>().usingBlade)
                                    {
                                        limb.GetComponent<NanoBlade>().OGArmSprite = LowerArm;
                                        limb.GetComponent<NanoBlade>().Unblade();
                                    }else if(limb.GetComponent<RepulsorCannons>().usingCannon)
                                    {
                                        limb.GetComponent<RepulsorCannons>().OGArmSprite = LowerArm;
                                        limb.GetComponent<RepulsorCannons>().UnCannon();
                                    }else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }

                                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                                    {
                                        Destroy(blast.Muzzleflash.gameObject);
                                        Destroy(blast.blasterSoundSource);
                                        Destroy(blast);
                                    }
                                    if (limb.GetComponent<AudioDistortionFilter>())
                                    {
                                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                                    }
                                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                    var target2 = limb.gameObject;
                                    var TargetPerson2 = limb.Person;
                                    var blaster2 = target2.AddComponent<BlasterBehaviour>();
                                    var prefGun2 = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                    blaster2.barrelDirection = Vector2.down;
                                    if (TargetPerson2.transform.localScale.x > 0)
                                    {
                                        blaster2.barrelPosition = new Vector2(0f, -0.25f);
                                    }
                                    else
                                    {
                                        blaster2.barrelPosition = new Vector2(0f, -0.25f);
                                    }

                                    var audiosource2 = target2.AddComponent<AudioSource>();
                                    audiosource2.volume = 0.5f;
                                    audiosource2.spatialBlend = 1;
                                    if (!target2.GetComponent<AudioDistortionFilter>())
                                    {
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }else
                                    {
                                        Destroy(target2.GetComponent<AudioDistortionFilter>());
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }

                                    if (!target2.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }else
                                    {
                                        Destroy(target2.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    blaster2.blasterSoundSource = audiosource2;
                                    blaster2.Recoil = 1;

                                    blaster2.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                                    var muzzleflash2 = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                    muzzleflash2.transform.parent = limb.transform;
                                    muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                    muzzleflash2.transform.localPosition = new Vector2(0f, -0.3f);
                                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                    {
                                        muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                        muzzleflash2.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                    }
                                    blaster2.Muzzleflash = muzzleflash2.GetComponent<ParticleSystem>();

                                    blaster2.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                    List<AudioClip> clips2 = new List<AudioClip> { Mod.ArcBlast };
                                    blaster2.Clips = clips2.ToArray();

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        if(limb.GetComponent<NanoBlade>().usingBlade)
                                        {
                                            limb.GetComponent<NanoBlade>().OGArmSprite = OGLowerArmFront;
                                            limb.GetComponent<NanoBlade>().Unblade();
                                        }else if(limb.GetComponent<RepulsorCannons>().usingCannon)
                                        {
                                            limb.GetComponent<RepulsorCannons>().OGArmSprite = OGLowerArmFront;
                                            limb.GetComponent<RepulsorCannons>().UnCannon();
                                        }else
                                        {
                                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                        }

                                        foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                                        {
                                            Destroy(blast.Muzzleflash.gameObject);
                                            Destroy(blast.blasterSoundSource);
                                            Destroy(blast);
                                        }
                                        if (limb.GetComponent<AudioDistortionFilter>())
                                        {
                                            Destroy(limb.GetComponent<AudioDistortionFilter>());
                                        }
                                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                                        {
                                            Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        }
                                    }
                                    else
                                    {
                                        if(limb.GetComponent<NanoBlade>().usingBlade)
                                        {
                                            limb.GetComponent<NanoBlade>().OGArmSprite = OGLowerArm;
                                            limb.GetComponent<NanoBlade>().Unblade();
                                        }else if(limb.GetComponent<RepulsorCannons>().usingCannon)
                                        {
                                            limb.GetComponent<RepulsorCannons>().OGArmSprite = OGLowerArm;
                                            limb.GetComponent<RepulsorCannons>().UnCannon();
                                        }else
                                        {
                                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                        }

                                        foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                                        {
                                            Destroy(blast.Muzzleflash.gameObject);
                                            Destroy(blast.blasterSoundSource);
                                            Destroy(blast);
                                        }
                                        if (limb.GetComponent<AudioDistortionFilter>())
                                        {
                                            Destroy(limb.GetComponent<AudioDistortionFilter>());
                                        }
                                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                                        {
                                            Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        }

                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGUpperLegFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGUpperLeg = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGLowerLegFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGLowerLeg = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("Foot") && Foot != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGFootFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGFoot = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                                    limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;
                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFootFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFoot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    if (limb.GetComponent<ThrusterHaver>())
                                    {
                                        foreach (var blast in limb.GetComponents<ThrusterHaver>())
                                        {
                                            if(blast.InFlight)
                                                blast.StopThrusting();

                                            Destroy(blast);
                                        }
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                limb.ImmuneToDamage = true;
                limb.CirculationBehaviour.ImmuneToDamage = true;
                limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
            }
            isIron = true;
        }

        public void Use(ActivationPropagation activation)
        {
            if (!isIron && !GetComponent<SpriteMergerAnimator>())
            {
                StartCoroutine(PlaySound(Mod.NanoTransform));
                foreach (var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                {

                    if (limb.name.Contains("Head") && Head != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperBody") && UpperBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        var target = limb.gameObject;
                        var TargetPerson = limb.Person;
                        foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                        {
                            Destroy(blast.Muzzleflash.gameObject);
                            Destroy(blast.blasterSoundSource); 
                            Destroy(blast);
                        }
                        if (limb.GetComponent<AudioDistortionFilter>())
                        {
                            Destroy(GetComponent<AudioDistortionFilter>());
                        }
                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            Destroy(GetComponent<AudioSourceTimeScaleBehaviour>());
                        }
                        var blaster = target.AddComponent<BlasterBehaviour>();
                        var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                        if (TargetPerson.transform.localScale.x > 0)
                        {
                            blaster.barrelDirection = Vector2.right;
                            blaster.barrelPosition = new Vector2(0.2f, 0);
                        }
                        else
                        {
                            blaster.barrelDirection = Vector2.right;
                            blaster.barrelPosition = new Vector2(0.2f, 0);
                        }
                        var audiosource = target.AddComponent<AudioSource>();
                        audiosource.volume = 0.5f;
                        audiosource.spatialBlend = 1;
                        Global.main.AddAudioSource(audiosource, false);
                        if (!GetComponent<AudioDistortionFilter>())
                        {
                            gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                        }

                        if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                        }

                        blaster.blasterSoundSource = audiosource;
                        blaster.Recoil = 1;

                        blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                        Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);

                        var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                        muzzleflash.transform.parent = limb.transform;
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                        muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
                        if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                        {
                            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                            muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                        }
                        blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                        blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                        List<AudioClip> clips = new List<AudioClip>();
                        clips.Add(Mod.ArcBlast2);
                        blaster.Clips = clips.ToArray();
                    }
                    else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerBody") && LowerBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperArm") && UpperArm != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerArm") && LowerArm != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        limb.GetComponent<NanoBlade>().OGArmSprite = LowerArm;
                        limb.GetComponent<NanoBlade>().Unblade();
                        limb.GetComponent<RepulsorCannons>().OGArmSprite = LowerArm;
                        limb.GetComponent<RepulsorCannons>().UnCannon();
                        var target = limb.gameObject;
                        var TargetPerson = limb.Person;

                        foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                        {
                            Destroy(blast.Muzzleflash.gameObject);
                            Destroy(blast.blasterSoundSource); 
                            Destroy(blast);
                        }
                        if (limb.GetComponent<AudioDistortionFilter>())
                        {
                            Destroy(limb.GetComponent<AudioDistortionFilter>());
                        }
                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                        }

                        var blaster = target.AddComponent<BlasterBehaviour>();
                        var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                        blaster.barrelDirection = Vector2.down;
                        if (TargetPerson.transform.localScale.x > 0)
                        {
                            blaster.barrelPosition = new Vector2(0f, -0.25f);
                        }
                        else
                        {
                            blaster.barrelPosition = new Vector2(0f, -0.25f);
                        }

                        var audiosource = target.AddComponent<AudioSource>();
                        audiosource.volume = 0.5f;
                        audiosource.spatialBlend = 1;
                        Global.main.AddAudioSource(audiosource, false);
                        if (!GetComponent<AudioDistortionFilter>())
                        {
                            gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                        }

                        if (!GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                        }
                        blaster.blasterSoundSource = audiosource;
                        blaster.Recoil = 1;

                        blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                        var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                        muzzleflash.transform.parent = limb.transform;
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                        muzzleflash.transform.localPosition = new Vector2(0, -0.3f);
                        if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                        {
                            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                            muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                        }
                        blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                        blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                        List<AudioClip> clips = new List<AudioClip>();

                        clips.Add(Mod.ArcBlast);

                        blaster.Clips = clips.ToArray();

                    }
                    else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("Foot") && Foot != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;
                    }
                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    limb.ImmuneToDamage = true;
                    limb.CirculationBehaviour.ImmuneToDamage = true;
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                }
                isIron = true;
            }
            else if (isIron && !GetComponent<SpriteMergerAnimator>())
            {
                StartCoroutine(PlaySound(Mod.NanoTransform));
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                    {
                        Destroy(blast.Muzzleflash.gameObject);
                        Destroy(blast.blasterSoundSource); 
                        Destroy(blast);
                    }
                    if (limb.GetComponent<RepulsorCannons>())
                    {
                        limb.GetComponent<RepulsorCannons>().usingCannon = false;
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    if (limb.GetComponent<AudioDistortionFilter>())
                    {
                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                    }

                    if (limb.GetComponent<ThrusterHaver>())
                    {
                        foreach (var blast in limb.GetComponents<ThrusterHaver>())
                        {
                            if(blast.InFlight)
                                blast.StopThrusting();
                            
                            Destroy(blast);
                        }
                    }

                    if (limb.name.Contains("Head") && Head != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGHead, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperBody") && UpperBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGMiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerBody") && LowerBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperArm") && UpperArm != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("LowerArm") && LowerArm != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        limb.GetComponent<NanoBlade>().OGArmSprite = OGLowerArm;
                        limb.GetComponent<NanoBlade>().Unblade();
                        limb.GetComponent<RepulsorCannons>().OGArmSprite = OGLowerArm;
                        limb.GetComponent<RepulsorCannons>().UnCannon();
                    }
                    else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("Foot") && Foot != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFootFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFoot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    limb.GetComponent<PhysicalBehaviour>().MakeWeightful();
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                    limb.ImmuneToDamage = false;
                    limb.CirculationBehaviour.ImmuneToDamage = false;

                }
                isIron = false;
            }
        }
    }

    public class TestSpriteCol2 : MonoBehaviour
    {
        public Sprite Head;
        public Sprite HeadOther;
        public Sprite UpperBody;
        public Sprite MiddleBody;
        public Sprite LowerBody;
        public Sprite UpperArm;
        public Sprite LowerArm;
        public Sprite UpperLeg;
        public Sprite LowerLeg;
        public Sprite Foot;

        bool OnCooldown = false;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb) && !col.gameObject.GetComponent<SpriteMergerAnimator>() && !OnCooldown)
            {
                if (col.gameObject.name.Contains("UpperBody") && !limb.Person.Limbs[0].GetComponent<Superior>())
                {
                    var testSpriteCol = limb.Person.Limbs[0].gameObject.AddComponent<Superior>();
                    if (limb.Person.name.Contains("Tony"))
                    {
                        testSpriteCol.Head = Head;
                    }else
                    {
                        testSpriteCol.Head = HeadOther;
                        testSpriteCol.allowotherpixels = true;
                    }
                    
                    testSpriteCol.UpperBody = UpperBody;
                    testSpriteCol.MiddleBody = MiddleBody;
                    testSpriteCol.LowerBody = LowerBody;
                    testSpriteCol.UpperArm = UpperArm;
                    testSpriteCol.LowerArm = LowerArm;
                    testSpriteCol.UpperLeg = UpperLeg;
                    testSpriteCol.LowerLeg = LowerLeg;
                    testSpriteCol.Foot = Foot;

                    Destroy(gameObject);
                }
            }
        }

    }

    public class TestSpriteCol : MonoBehaviour
    {
        public Sprite Head;
        public Sprite UpperBody;
        public Sprite MiddleBody;
        public Sprite LowerBody;
        public Sprite UpperArm;
        public Sprite LowerArm;
        public Sprite UpperLeg;
        public Sprite LowerLeg;
        public Sprite Foot;

        bool OnCooldown = false;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb) && !col.gameObject.GetComponent<SpriteMergerAnimator>() && !OnCooldown)
            {
                if (col.gameObject.name.Contains("UpperBody") && !limb.Person.Limbs[0].GetComponent<Mark85>())
                {
                    var testSpriteCol = limb.Person.Limbs[0].gameObject.AddComponent<Mark85>();
                    testSpriteCol.Head = Head;
                    testSpriteCol.UpperBody = UpperBody;
                    testSpriteCol.MiddleBody = MiddleBody;
                    testSpriteCol.LowerBody = LowerBody;
                    testSpriteCol.UpperArm = UpperArm;
                    testSpriteCol.LowerArm = LowerArm;
                    testSpriteCol.UpperLeg = UpperLeg;
                    testSpriteCol.LowerLeg = LowerLeg;
                    testSpriteCol.Foot = Foot;

                    Destroy(gameObject);
                }
            }
        }

    }

    public class Reactor : MonoBehaviour
    {
        public List<Mark42> mk42 = new List<Mark42>();

        public void Start()
        {
            foreach (var piece in mk42)
            {
                foreach (var piece2 in mk42)
                {
                    Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), piece2.GetComponent<Collider2D>());
                }

                Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(),GetComponent<Collider2D>(), true);
            }
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            foreach (var piece in mk42)
            {
                foreach (var piece2 in mk42)
                {
                    Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), piece2.GetComponent<Collider2D>());
                }

                Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), GetComponent<Collider2D>(), true);
            }
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
            {
                if (limb.Person.Limbs[0].GetComponent<Mark85>())
                    return;

                if (limb.name.Contains("UpperBody"))
                {
                    GameObject armor = new GameObject("Reactor");
                    armor.transform.parent = col.transform;
                    armor.AddComponent<SpriteRenderer>().sprite = Mod.ArcBody;
                    armor.transform.localRotation = Quaternion.identity;
                    armor.transform.localScale = Vector3.one;
                    armor.transform.localPosition = Vector2.zero;
                    armor.GetComponent<SpriteRenderer>().sortingLayerName = col.gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                    armor.GetComponent<SpriteRenderer>().sortingOrder = col.gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
                    col.gameObject.GetComponent<PhysicalBehaviour>().Properties = GetComponent<PhysicalBehaviour>().Properties;
                    col.gameObject.AddComponent<MK24Holder>().armorPieces = mk42;
                    foreach (var piece in mk42)
                    {
                        piece.TargetPerson = col.gameObject.GetComponent<LimbBehaviour>().Person;
                        foreach (var Limb in col.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            if (Limb.name == piece.LimbName)
                            {
                                piece.target = Limb.gameObject;
                            }
                        }
                    }
                    col.gameObject.AddComponent<DestroyTheseIfDestroyed>();
                    foreach (var piece in mk42)
                    {
                        col.gameObject.GetComponent<DestroyTheseIfDestroyed>().DestroyObjects.Add(piece.gameObject);
                        foreach (var piece2 in mk42)
                        {
                            Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), piece2.GetComponent<Collider2D>());
                        }

                        Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), GetComponent<Collider2D>(), true);
                    }
                    gameObject.SetActive(false);
                }
            }
        }
    }

    public class MK24Holder : MonoBehaviour, Messages.IUse
    {

        public List<Mark42> armorPieces;

        public void Start()
        {
            ContextMenuButton RemovePerson = new ContextMenuButton("Remove Armor", "Remove Armor", "Remove Armor", new UnityAction[1]
            {
            (UnityAction)
            (() =>{
                    foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                    {
                        if (limb.gameObject.name.Contains("UpperBody"))
                        {
                            limb.transform.FindChild("Reactor").gameObject.SetActive(true);
                        }
                        if (limb.GetComponent<BlasterBehaviour>())
                        {
                            Destroy(limb.GetComponent<BlasterBehaviour>());
                        }

                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                        }

                        if (limb.GetComponent<ThrusterHaver>())
                        {
                            if(limb.GetComponent<ThrusterHaver>().InFlight)
                            {
                                limb.GetComponent<ThrusterHaver>().StopThrusting();
                            }
                            
                            Destroy(limb.GetComponent<ThrusterHaver>());
                        }

                        if (limb.GetComponent<AudioDistortionFilter>())
                        {
                            Destroy(limb.GetComponent<AudioDistortionFilter>());
                        }

                        limb.GetComponent<SpriteRenderer>().color = Color.white;
                        limb.GetComponent<PhysicalBehaviour>().MakeWeightful();
                        foreach (var child in GetComponent<LimbBehaviour>().Person.transform.GetComponentsInChildren<SpriteRenderer>())
                        {
                            if (child.name.Contains("Armor"))
                            {
                                Destroy(child.gameObject);
                            }
                        }

                        limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                        limb.ImmuneToDamage = false;
                        limb.CirculationBehaviour.ImmuneToDamage = false;
                    }

                    foreach (var armor in armorPieces)
                    {
                        armor.gameObject.SetActive(true);
                        armor.isFloating = false;
                        armor.afterFlight = false;
                        armor.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                        armor.GetComponent<Rigidbody2D>().angularVelocity = 0;
                        foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), armor.GetComponent<Collider2D>());
                        }
                        foreach(var armor2 in armorPieces)
                        {
                            Physics2D.IgnoreCollision(armor2.GetComponent<Collider2D>(), armor.GetComponent<Collider2D>());
                        }
                        armor.transform.position = armor.target.transform.position;
                    }
                }
            )
            });

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

        public void Use(ActivationPropagation activation)
        {
            if (armorPieces.Count > 0)
            {
                if (armorPieces[0].gameObject.activeSelf)
                {
                    foreach (var armor in armorPieces)
                    {
                        armor.isFloating = true;
                        armor.StartCoroutine(armor.afterFlightDoer());
                    }
                }
            }
        }
    }

    public class DestroyTheseIfDestroyed : MonoBehaviour
    {
        public List<GameObject> DestroyObjects = new List<GameObject>();

        void OnDestroy()
        {
            foreach (var destroyable in DestroyObjects)
            {
                Destroy(destroyable);
            }
        }
    }

    public class BusterThrusterHaver : MonoBehaviour, Messages.IUse
    {
        public bool InFlight = false;
        public PersonBehaviour person;
        GameObject SpriteLightFlash;
        GameObject SpriteLightFlash2;
        GameObject SpriteLightFlash3;
        GameObject SpriteLightFlash4;
        float gravity;
        float ogbasestrength = 8.5f;

        void OnDestroy()
        {
            Destroy(SpriteLightFlash);
            Destroy(SpriteLightFlash2);
            Destroy(SpriteLightFlash3);
            Destroy(SpriteLightFlash4);
        }

        public void Start()
        {
            SpriteLightFlash = Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab.gameObject);
            foreach (Component comp in SpriteLightFlash.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType() != typeof(ParticleSystem) || comp.GetType() != typeof(ParticleSystemRenderer) || comp.GetType() != typeof(Transform) || comp.GetType() != typeof(GameObject))
                {
                    Destroy(comp);
                }
            }
            Destroy(SpriteLightFlash.GetComponent<GlowingHotMetalBehaviour>());
            Destroy(SpriteLightFlash.GetComponent<PhysicalBehaviour>());
            Destroy(SpriteLightFlash.GetComponent<Rigidbody2D>());
            Destroy(SpriteLightFlash.GetComponent<BoxCollider2D>());
            Destroy(SpriteLightFlash.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash.GetComponent<SpriteRenderer>());
            SpriteLightFlash.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash.transform.parent = transform;
            SpriteLightFlash.transform.localPosition = Vector2.zero;
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash.transform.localRotation = Quaternion.Euler(0, 0, 80);
            }
            else
            {
                SpriteLightFlash.transform.localRotation = Quaternion.Euler(0, 0, 260);
            }

            SpriteLightFlash.transform.localScale = new Vector3(2, 1, 1);
            SpriteLightFlash.transform.localPosition = new Vector3(-0.3857f, - 0.471f, 0);

            SpriteLightFlash2 = Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab.gameObject);
            foreach (Component comp in SpriteLightFlash2.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType() != typeof(ParticleSystem) || comp.GetType() != typeof(ParticleSystemRenderer) || comp.GetType() != typeof(Transform) || comp.GetType() != typeof(GameObject))
                {
                    Destroy(comp);
                }
            }
            Destroy(SpriteLightFlash2.GetComponent<GlowingHotMetalBehaviour>());
            Destroy(SpriteLightFlash2.GetComponent<PhysicalBehaviour>());
            Destroy(SpriteLightFlash2.GetComponent<Rigidbody2D>());
            Destroy(SpriteLightFlash2.GetComponent<BoxCollider2D>());
            Destroy(SpriteLightFlash2.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash2.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash2.GetComponent<SpriteRenderer>());
            SpriteLightFlash2.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash2.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash2.transform.parent = transform;
            SpriteLightFlash2.transform.localPosition = Vector2.zero;
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash2.transform.localRotation = Quaternion.Euler(0, 0, 70);
            }
            else
            {
                SpriteLightFlash2.transform.localRotation = Quaternion.Euler(0, 0, 250);
            }
            SpriteLightFlash2.transform.localScale = new Vector3(2, 1, 1);
            SpriteLightFlash2.transform.localPosition = new Vector3(-0.4857f, 0.471f, 0);

            SpriteLightFlash3 = Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab.gameObject);
            foreach (Component comp in SpriteLightFlash3.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType() != typeof(ParticleSystem) || comp.GetType() != typeof(ParticleSystemRenderer) || comp.GetType() != typeof(Transform) || comp.GetType() != typeof(GameObject))
                {
                    Destroy(comp);
                }
            }
            Destroy(SpriteLightFlash3.GetComponent<GlowingHotMetalBehaviour>());
            Destroy(SpriteLightFlash3.GetComponent<PhysicalBehaviour>());
            Destroy(SpriteLightFlash3.GetComponent<Rigidbody2D>());
            Destroy(SpriteLightFlash3.GetComponent<BoxCollider2D>());
            Destroy(SpriteLightFlash3.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash3.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash3.GetComponent<SpriteRenderer>());
            SpriteLightFlash3.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash3.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash3.transform.parent = person.Limbs[6].transform;
            SpriteLightFlash3.transform.localPosition = Vector2.zero;
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash3.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            else
            {
                SpriteLightFlash3.transform.localRotation = Quaternion.Euler(0, 0, -90);
            }
            SpriteLightFlash3.transform.localScale = new Vector3(2, 1, 1);
            SpriteLightFlash3.transform.localPosition = new Vector2(ModAPI.PixelSize * -9, ModAPI.PixelSize * -11);

            SpriteLightFlash4 = Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab.gameObject);
            foreach (Component comp in SpriteLightFlash4.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType() != typeof(ParticleSystem) || comp.GetType() != typeof(ParticleSystemRenderer) || comp.GetType() != typeof(Transform) || comp.GetType() != typeof(GameObject))
                {
                    Destroy(comp);
                }
            }
            Destroy(SpriteLightFlash4.GetComponent<GlowingHotMetalBehaviour>());
            Destroy(SpriteLightFlash4.GetComponent<PhysicalBehaviour>());
            Destroy(SpriteLightFlash4.GetComponent<Rigidbody2D>());
            Destroy(SpriteLightFlash4.GetComponent<BoxCollider2D>());
            Destroy(SpriteLightFlash4.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash4.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash4.GetComponent<SpriteRenderer>());
            SpriteLightFlash4.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash4.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash4.transform.parent = person.Limbs[9].transform;
            SpriteLightFlash4.transform.localPosition = Vector2.zero;
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash4.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            else
            {
                SpriteLightFlash4.transform.localRotation = Quaternion.Euler(0, 0, -90);
            }
            SpriteLightFlash4.transform.localScale = new Vector3(2, 1, 1);
            SpriteLightFlash4.transform.localPosition = new Vector2(ModAPI.PixelSize * -9, ModAPI.PixelSize * -11);
        }


        public void FixedUpdate()
        {
            if (InFlight)
            {
                foreach (var limb in person.Limbs)
                {
                    if (limb.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
                    {
                        limb.GetComponent<Rigidbody2D>().angularVelocity *= 0.94f;
                        limb.GetComponent<Rigidbody2D>().velocity *= 0.94f;

                        if (limb.name.Contains("Body"))
                        {
                            float num2 = limb.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.mass / 1.5f;
                            float num3 = 10 * Mathf.Clamp(limb.gameObject.GetComponent<PhysicalBehaviour>().Charge, 1f, 5f) * num2 * num2;
                            limb.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.angularVelocity *= Mathf.Pow(0.5f, 1f);
                            limb.gameObject.GetComponent<Rigidbody2D>().AddTorque(Mathf.DeltaAngle(limb.transform.eulerAngles.z, 0f) * num3);
                        }
                    }
                }
            }
        }

        public void Use(ActivationPropagation activation)
        {
            if (!InFlight)
            {
                person.OverridePoseIndex = 8;
                InFlight = true;
                SpriteLightFlash.GetComponent<ParticleSystem>().Play();
                SpriteLightFlash2.GetComponent<ParticleSystem>().Play();
                SpriteLightFlash3.GetComponent<ParticleSystem>().Play();
                SpriteLightFlash4.GetComponent<ParticleSystem>().Play();
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = 0;
                    }
                    gravity = limb.GetComponent<PhysicalBehaviour>().InitialGravityScale;
                    limb.GetComponent<Rigidbody2D>().gravityScale = 0;
                }
            }
            else
            {
                InFlight = false;
                SpriteLightFlash.GetComponent<ParticleSystem>().Stop();
                SpriteLightFlash2.GetComponent<ParticleSystem>().Stop();
                SpriteLightFlash3.GetComponent<ParticleSystem>().Stop();
                SpriteLightFlash4.GetComponent<ParticleSystem>().Stop();
                person.OverridePoseIndex = -1;
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = ogbasestrength;
                    }

                    limb.GetComponent<Rigidbody2D>().gravityScale = gravity;
                }
            }
        }

    }

    public class ThrusterHaver : MonoBehaviour, Messages.IUse
    {
        public bool InFlight = false;
        public PersonBehaviour person;
        GameObject SpriteLightFlash;
        float gravity;
        float ogbasestrength = 8.5f;

        void OnDestroy()
        {
            Destroy(SpriteLightFlash);
        }

        public void Start()
        {
            SpriteLightFlash = Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab.gameObject);
            foreach (Component comp in SpriteLightFlash.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType() != typeof(ParticleSystem) || comp.GetType() != typeof(ParticleSystemRenderer) || comp.GetType() != typeof(Transform) || comp.GetType() != typeof(GameObject))
                {
                    Destroy(comp);
                }
            }
            Destroy(SpriteLightFlash.GetComponent<GlowingHotMetalBehaviour>());
            Destroy(SpriteLightFlash.GetComponent<PhysicalBehaviour>());
            Destroy(SpriteLightFlash.GetComponent<Rigidbody2D>());
            Destroy(SpriteLightFlash.GetComponent<BoxCollider2D>());
            Destroy(SpriteLightFlash.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash.GetComponent<SpriteRenderer>());
            SpriteLightFlash.GetComponent<ParticleSystem>().startColor = new Color(0.2064f, 0.8f, 1, 4);
            SpriteLightFlash.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = new Color(0.377f, 0.8438f, 1f, 0.08f);
            SpriteLightFlash.transform.parent = transform;
            SpriteLightFlash.transform.localPosition = Vector2.zero;
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }else
            {
                SpriteLightFlash.transform.localRotation = Quaternion.Euler(0, 0, -90);
            }
            
            SpriteLightFlash.transform.localScale = new Vector3(0.5f, 0.3f, 0.4f);
        }


        public void FixedUpdate()
        {
            if (InFlight)
            {
                foreach (var limb in person.Limbs)
                {
                    if (limb.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
                    {
                        limb.GetComponent<Rigidbody2D>().angularVelocity *= 0.94f;
                        limb.GetComponent<Rigidbody2D>().velocity *= 0.94f;

                        if (limb.name.Contains("Body"))
                        {
                            float num2 = limb.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.mass / 1.5f;
                            float num3 = 10 * Mathf.Clamp(limb.gameObject.GetComponent<PhysicalBehaviour>().Charge, 1f, 5f) * num2 * num2;
                            limb.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.angularVelocity *= Mathf.Pow(0.5f, 1f);
                            limb.gameObject.GetComponent<Rigidbody2D>().AddTorque(Mathf.DeltaAngle(limb.transform.eulerAngles.z, 0f) * num3);
                        }
                    }
                }
            }
        }

        public void StopThrusting()
        {
            InFlight = false;
            SpriteLightFlash.GetComponent<ParticleSystem>().Stop();
            person.OverridePoseIndex = -1;
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Arm"))
                {
                    limb.BaseStrength = ogbasestrength;
                }

                if (limb.GetComponent<ThrusterHaver>())
                {
                    if (limb.GetComponent<ThrusterHaver>().InFlight)
                    {
                        limb.GetComponent<ThrusterHaver>().StopThrusting();
                    }
                }
                limb.GetComponent<Rigidbody2D>().gravityScale = gravity;
            }
        }

        public void StartThrusting()
        {
            if (!InFlight)
            {
                person.OverridePoseIndex = 8;
                InFlight = true;
                SpriteLightFlash.GetComponent<ParticleSystem>().Play();
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = 0;
                    }
                    gravity = limb.GetComponent<PhysicalBehaviour>().InitialGravityScale;
                    limb.GetComponent<Rigidbody2D>().gravityScale = 0;
                }
            }
        }

        public void Use(ActivationPropagation activation)
        {
            if (!InFlight)
            {
                person.OverridePoseIndex = 8;
                InFlight = true;
                SpriteLightFlash.GetComponent<ParticleSystem>().Play();
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = 0;
                    }
                    if (limb.GetComponent<ThrusterHaver>())
                    {
                        if (!limb.GetComponent<ThrusterHaver>().InFlight)
                        {
                            limb.GetComponent<ThrusterHaver>().StartThrusting();
                        }
                    }
                    gravity = limb.GetComponent<PhysicalBehaviour>().InitialGravityScale;
                    limb.GetComponent<Rigidbody2D>().gravityScale = 0;
                }
            }else
            {
                InFlight = false;
                SpriteLightFlash.GetComponent<ParticleSystem>().Stop();
                person.OverridePoseIndex = -1;
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = ogbasestrength;
                    }

                    if (limb.GetComponent<ThrusterHaver>())
                    {
                        if (limb.GetComponent<ThrusterHaver>().InFlight)
                        {
                            limb.GetComponent<ThrusterHaver>().StopThrusting();
                        }
                    }
                    limb.GetComponent<Rigidbody2D>().gravityScale = gravity;
                }
            }
        }

    }

    public class Mark42 : MonoBehaviour, Messages.IUse
    {
        public string LimbName;
        public bool ThrusterOne = false;
        public GameObject target;
        public PersonBehaviour TargetPerson;
        public bool HasGun = false;
        public bool ChestBeam = false;
        public bool isFloating = false;
        public float floatDamping = 0.95f;
        public float moveSpeed = 2f;
        public float disableDistance = 0.5f;
        GameObject SpriteLightFlash;
        private Rigidbody2D rb;
        public Collider2D objectCollider;
        public bool afterFlight = false;
        private HashSet<Collider2D> ignoredColliders = new HashSet<Collider2D>();

        public void Use(ActivationPropagation activation)
        {
            isFloating = true;
            StartCoroutine(afterFlightDoer());
        }

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            SpriteLightFlash = Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab.gameObject);
            foreach (Component comp in SpriteLightFlash.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType() != typeof(ParticleSystem) && comp.GetType() != typeof(PhysicalBehaviour) && comp.GetType() != typeof(ParticleSystemRenderer) && comp.GetType() != typeof(Transform) && comp.GetType() != typeof(GameObject))
                {
                    Destroy(comp);
                }
            }
            Destroy(SpriteLightFlash.GetComponent<GlowingHotMetalBehaviour>());
            Destroy(SpriteLightFlash.GetComponent<PhysicalBehaviour>());
            Destroy(SpriteLightFlash.GetComponent<Rigidbody2D>());
            Destroy(SpriteLightFlash.GetComponent<BoxCollider2D>());
            Destroy(SpriteLightFlash.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash.GetComponent<SpriteRenderer>());
            SpriteLightFlash.transform.parent = transform;
            SpriteLightFlash.transform.localPosition = Vector2.zero;
            SpriteLightFlash.transform.localRotation = Quaternion.identity;
            SpriteLightFlash.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
        }

        void FixedUpdate()
        {
            if (isFloating)
            {
                if (!SpriteLightFlash.GetComponent<ParticleSystem>().isPlaying)
                {
                    SpriteLightFlash.GetComponent<ParticleSystem>().Play();
                }
                if (rb.bodyType != RigidbodyType2D.Static)
                {
                    rb.velocity *= floatDamping;

                    if (rb.velocity.magnitude > 0.1f)
                    {
                        float angle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg;
                        rb.MoveRotation(angle + 180);
                    }
                }
            }
            else if (afterFlight)
            {
                if (!SpriteLightFlash.GetComponent<ParticleSystem>().isPlaying)
                {
                    SpriteLightFlash.GetComponent<ParticleSystem>().Play();
                }
                if (rb.bodyType != RigidbodyType2D.Static)
                {
                    Vector2 targetVelocity = target.GetComponent<Rigidbody2D>().velocity;

                    Vector2 predictedTargetPosition = (Vector2)target.transform.position + targetVelocity * Time.fixedDeltaTime;

                    Vector2 directionToTarget = (predictedTargetPosition - rb.position).normalized;

                    float adjustedMoveSpeed = moveSpeed;
                    if (targetVelocity.magnitude > moveSpeed)
                    {
                        adjustedMoveSpeed = targetVelocity.magnitude + 1f;
                    }

                    rb.AddForce(directionToTarget * adjustedMoveSpeed);

                    float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
                    float currentAngle = rb.rotation;

                    float angleDifference = Mathf.DeltaAngle(currentAngle, targetAngle);

                    rb.angularVelocity = angleDifference * 10f;

                    if (Vector2.Distance(rb.position, target.transform.position) <= disableDistance)
                    {
                        AttachToTarget();
                    }
                }
            }
            else if (!afterFlight && !isFloating)
            {
                if (SpriteLightFlash.GetComponent<ParticleSystem>().isPlaying)
                {
                    SpriteLightFlash.GetComponent<ParticleSystem>().Stop();
                }
            }
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (afterFlight && !ignoredColliders.Contains(collision.collider))
            {
                if (collision.gameObject.layer == 9)
                {
                    Physics2D.IgnoreCollision(objectCollider, collision.collider);
                    ignoredColliders.Add(collision.collider);
                }
            }
        }

        public IEnumerator afterFlightDoer()
        {
            yield return new WaitForSeconds(0.5f);
            AfterFlight();
        }

        void AfterFlight()
        {
            isFloating = false;
            afterFlight = true;
            rb.velocity = Vector2.zero;
        }

        private void AttachToTarget()
        {
            foreach (SpriteRenderer child in target.GetComponentsInChildren<SpriteRenderer>())
            {
                if (child.name.Contains("Reactor"))
                {
                    child.gameObject.SetActive(false);
                }
            }
            GameObject armor = new GameObject("ArmorPiece");
            armor.transform.parent = target.transform;
            armor.AddComponent<SpriteRenderer>().sprite = GetComponent<SpriteRenderer>().sprite;
            armor.transform.localRotation = Quaternion.identity;
            armor.transform.localScale = Vector3.one;
            armor.transform.localPosition = Vector2.zero;
            armor.GetComponent<SpriteRenderer>().sortingLayerName = target.GetComponent<SpriteRenderer>().sortingLayerName;
            armor.GetComponent<SpriteRenderer>().sortingOrder = target.GetComponent<SpriteRenderer>().sortingOrder + 1;
            target.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
            target.GetComponent<PhysicalBehaviour>().Properties = GetComponent<PhysicalBehaviour>().Properties;
            target.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = true;
            target.GetComponent<LimbBehaviour>().ImmuneToDamage = true;
            if (ThrusterOne)
            {
                target.AddComponent<ThrusterHaver>().person = target.GetComponent<LimbBehaviour>().Person;
            }
            if (HasGun)
            {
                var blaster = target.AddComponent<BlasterBehaviour>();
                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                if (ChestBeam)
                {
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                    else
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                }
                else
                {
                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                }
                var audiosource = target.AddComponent<AudioSource>();
                audiosource.volume = 0.5f;
                audiosource.spatialBlend = 1;
                if (!target.GetComponent<AudioDistortionFilter>())
                {
                    target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                }
                else
                {
                    Destroy(target.GetComponent<AudioDistortionFilter>());
                    target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                }

                if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                {
                    target.AddComponent<AudioSourceTimeScaleBehaviour>();
                }
                else
                {
                    Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                    target.AddComponent<AudioSourceTimeScaleBehaviour>();
                }
                blaster.blasterSoundSource = audiosource;
                blaster.Recoil = 1;
                if (ChestBeam)
                {
                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                    Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);
                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = target.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    muzzleflash.transform.localPosition = new Vector2(0.01f, 0f);
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
                }
                else
                {
                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = target.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0, -0.3f);
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
                }

                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                List<AudioClip> clips = new List<AudioClip>();
                if (ChestBeam)
                {
                    clips.Add(Mod.ArcBlast2);
                }
                else
                {
                    clips.Add(Mod.ArcBlast);
                }
                blaster.Clips = clips.ToArray();
            }
            gameObject.SetActive(false);
        }
    }

    public class SpriteMergerAnimator : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private Texture2D baseTexture;
        private Texture2D overlayTexture;
        private List<Vector2Int> remainingPixels;
        private Material material;

        private Texture2D centeredFleshTex;
        private Texture2D centeredBoneTex;
        private Texture2D centeredDamageTex;

        private Rect finalRect;
        private bool removeExcessTransparent;


        public void Initialize(Sprite baseSprite, Sprite overlaySprite, Material material, bool removeExcessTransparent = false, float Speedd = 0.00001f)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            this.material = material;
            this.removeExcessTransparent = removeExcessTransparent;

            int finalWidth = Mathf.Max((int)baseSprite.rect.width, (int)overlaySprite.rect.width);
            int finalHeight = Mathf.Max((int)baseSprite.rect.height, (int)overlaySprite.rect.height);
            finalRect = new Rect(0, 0, finalWidth, finalHeight);

            baseTexture = CreateTextureFromSprite(baseSprite, finalRect);
            overlayTexture = CreateTextureFromSprite(overlaySprite, finalRect);

            centeredFleshTex = CreateCenteredTexture(material.GetTexture("_FleshTex") as Texture2D, baseSprite.rect, finalRect);
            centeredBoneTex = CreateCenteredTexture(material.GetTexture("_BoneTex") as Texture2D, baseSprite.rect, finalRect);
            centeredDamageTex = CreateCenteredDamageTexture(Mod.DamageTexture, finalRect);

            remainingPixels = new List<Vector2Int>();
            for (int y = 0; y < overlayTexture.height; y++)
            {
                for (int x = 0; x < overlayTexture.width; x++)
                {
                    Color overlayPixel = overlayTexture.GetPixel(x, y);
                    Color basePixel = baseTexture.GetPixel(x, y);

                    if (overlayPixel.a > 0 || (removeExcessTransparent && basePixel.a > 0))
                    {
                        remainingPixels.Add(new Vector2Int(x, y));
                    }
                }
            }

            StartCoroutine(MergeSpritesOverTime(Speedd));
        }

        private IEnumerator MergeSpritesOverTime(float Speed)
        {
            while (remainingPixels.Count > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, remainingPixels.Count);
                Vector2Int pixelPos = remainingPixels[randomIndex];
                remainingPixels.RemoveAt(randomIndex);

                Color overlayColor = overlayTexture.GetPixel(pixelPos.x, pixelPos.y);
                Color baseColor = baseTexture.GetPixel(pixelPos.x, pixelPos.y);

                if (overlayColor.a > 0)
                {
                    baseTexture.SetPixel(pixelPos.x, pixelPos.y, overlayColor);
                }
                else if (removeExcessTransparent && baseColor.a > 0)
                {
                    baseTexture.SetPixel(pixelPos.x, pixelPos.y, new Color(0, 0, 0, 0)); 
                }

                UpdateShaderTextures(pixelPos);
                baseTexture.Apply();
                spriteRenderer.sprite = Sprite.Create(baseTexture, finalRect, new Vector2(0.5f, 0.5f), spriteRenderer.sprite.pixelsPerUnit);

                yield return new WaitForFixedUpdate();
            }
            gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();

            Destroy(this);
        }

        private void UpdateShaderTextures(Vector2Int pixelPos)
        {
            int xOffset = (baseTexture.width - centeredFleshTex.width) / 2;
            int yOffset = (baseTexture.height - centeredFleshTex.height) / 2;

            if (pixelPos.x - xOffset >= 0 && pixelPos.x - xOffset < centeredFleshTex.width &&
                pixelPos.y - yOffset >= 0 && pixelPos.y - yOffset < centeredFleshTex.height)
            {
                Color fleshColor = centeredFleshTex.GetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset);
                centeredFleshTex.SetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset, fleshColor);

                Color boneColor = centeredBoneTex.GetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset);
                centeredBoneTex.SetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset, boneColor);

                Color damageColor = centeredDamageTex.GetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset);
                centeredDamageTex.SetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset, damageColor);
            }

            centeredFleshTex.Apply();
            centeredBoneTex.Apply();
            centeredDamageTex.Apply();

            material.SetTexture("_FleshTex", centeredFleshTex);
            material.SetTexture("_BoneTex", centeredBoneTex);
            material.SetTexture("_DamageTex", centeredDamageTex);
        }

        private Texture2D CreateTextureFromSprite(Sprite sprite, Rect targetRect)
        {
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    texture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - (int)sprite.rect.width) / 2;
            int yOffset = (height - (int)sprite.rect.height) / 2;

            for (int y = 0; y < (int)sprite.rect.height; y++)
            {
                for (int x = 0; x < (int)sprite.rect.width; x++)
                {
                    Color color = sprite.texture.GetPixel((int)sprite.rect.x + x, (int)sprite.rect.y + y);
                    texture.SetPixel(x + xOffset, y + yOffset, color);
                }
            }

            texture.Apply();
            return texture;
        }

        private Texture2D CreateCenteredTexture(Texture2D originalTexture, Rect originalRect, Rect targetRect)
        {
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D newTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            newTexture.filterMode = FilterMode.Point;
            newTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    newTexture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - (int)originalRect.width) / 2;
            int yOffset = (height - (int)originalRect.height) / 2;

            for (int y = 0; y < (int)originalRect.height; y++)
            {
                for (int x = 0; x < (int)originalRect.width; x++)
                {
                    Color color = originalTexture.GetPixel((int)originalRect.x + x, (int)originalRect.y + y);
                    newTexture.SetPixel(x + xOffset, y + yOffset, color);
                }
            }

            newTexture.Apply();
            return newTexture;
        }

        private Texture2D CreateCenteredDamageTexture(Texture2D damageTexture, Rect targetRect)
        {
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D newTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            newTexture.filterMode = FilterMode.Point;
            newTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    newTexture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - damageTexture.width) / 2;
            int yOffset = (height - damageTexture.height) / 2;

            for (int y = 0; y < damageTexture.height; y++)
            {
                for (int x = 0; x < damageTexture.width; x++)
                {
                    if (x + xOffset >= 0 && x + xOffset < width && y + yOffset >= 0 && y + yOffset < height)
                    {
                        Color color = damageTexture.GetPixel(x, y);
                        newTexture.SetPixel(x + xOffset, y + yOffset, color);
                    }
                }
            }

            newTexture.Apply();
            return newTexture;
        }
    }

    public static class Timtam
    {

        public static Sprite MergeSpritesWithShaderHandling(Sprite baseSprite, Sprite overlaySprite, Material material)
        {
            if (baseSprite == null || overlaySprite == null || material == null)
                return baseSprite;

            Sprite mergedSprite = MergeSprites(baseSprite, overlaySprite);

            Texture2D fleshTex = material.GetTexture("_FleshTex") as Texture2D;
            Texture2D boneTex = material.GetTexture("_BoneTex") as Texture2D;

            Texture2D centeredFleshTex = CreateCenteredTexture(fleshTex, baseSprite.rect, mergedSprite.rect);
            Texture2D centeredBoneTex = CreateCenteredTexture(boneTex, baseSprite.rect, mergedSprite.rect);

            material.SetTexture("_FleshTex", centeredFleshTex);
            material.SetTexture("_BoneTex", centeredBoneTex);

            Texture2D damageTex = Mod.DamageTexture as Texture2D;
            Texture2D centeredDamageTex = CreateCenteredDamageTexture(damageTex, mergedSprite.rect);

            material.SetTexture("_DamageTex", centeredDamageTex);

            return mergedSprite;
        }

        private static Texture2D CreateCenteredTexture(Texture2D originalTexture, Rect originalRect, Rect targetRect)
        {
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D newTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            newTexture.filterMode = FilterMode.Point;
            newTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    newTexture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - (int)originalRect.width) / 2;
            int yOffset = (height - (int)originalRect.height) / 2;

            for (int y = 0; y < (int)originalRect.height; y++)
            {
                for (int x = 0; x < (int)originalRect.width; x++)
                {
                    Color color = originalTexture.GetPixel((int)originalRect.x + x, (int)originalRect.y + y);
                    newTexture.SetPixel(x + xOffset, y + yOffset, color);
                }
            }

            newTexture.Apply();
            return newTexture;
        }

        private static Texture2D CreateCenteredDamageTexture(Texture2D damageTexture, Rect targetRect)
        {
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D newTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            newTexture.filterMode = FilterMode.Point;
            newTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    newTexture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - damageTexture.width) / 2;
            int yOffset = (height - damageTexture.height) / 2;

            for (int y = 0; y < damageTexture.height; y++)
            {
                for (int x = 0; x < damageTexture.width; x++)
                {
                    if (x + xOffset >= 0 && x + xOffset < width && y + yOffset >= 0 && y + yOffset < height)
                    {
                        Color color = damageTexture.GetPixel(x, y);
                        newTexture.SetPixel(x + xOffset, y + yOffset, color);
                    }
                }
            }

            newTexture.Apply();
            return newTexture;
        }

        public static Sprite MergeSprites(Sprite baseSprite, Sprite overlaySprite)
        {
            if (baseSprite == null || overlaySprite == null)
                return baseSprite;

            Texture2D baseTexture = baseSprite.texture;
            Texture2D overlayTexture = overlaySprite.texture;

            Rect baseRect = baseSprite.rect;
            Rect overlayRect = overlaySprite.rect;

            int width = Mathf.Max((int)baseRect.width, (int)overlayRect.width);
            int height = Mathf.Max((int)baseRect.height, (int)overlayRect.height);

            Texture2D mergedTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            mergedTexture.filterMode = FilterMode.Point;
            mergedTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    mergedTexture.SetPixel(x, y, clearColor);
                }
            }

            int baseXOffset = (width - (int)baseRect.width) / 2;
            int baseYOffset = (height - (int)baseRect.height) / 2;

            for (int y = 0; y < (int)baseRect.height; y++)
            {
                for (int x = 0; x < (int)baseRect.width; x++)
                {
                    Color baseColor = baseTexture.GetPixel((int)baseRect.x + x, (int)baseRect.y + y);
                    mergedTexture.SetPixel(baseXOffset + x, baseYOffset + y, baseColor);
                }
            }

            int overlayXOffset = (width - (int)overlayRect.width) / 2;
            int overlayYOffset = (height - (int)overlayRect.height) / 2;

            for (int y = 0; y < (int)overlayRect.height; y++)
            {
                for (int x = 0; x < (int)overlayRect.width; x++)
                {
                    Color overlayColor = overlayTexture.GetPixel((int)overlayRect.x + x, (int)overlayRect.y + y);
                    if (overlayColor.a > 0)
                    {
                        mergedTexture.SetPixel(overlayXOffset + x, overlayYOffset + y, overlayColor);
                    }
                }
            }

            mergedTexture.Apply();

            Sprite mergedSprite = Sprite.Create(mergedTexture,
                new Rect(0, 0, mergedTexture.width, mergedTexture.height),
                new Vector2(0.5f, 0.5f),
                baseSprite.pixelsPerUnit);

            return mergedSprite;
        }

        public static void MakeCustomHead(GameObject Head, Sprite HeadSprite)
        {
            Head.GetComponent<SpriteRenderer>().sprite = HeadSprite;

            Head.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", Mod.HeadFlesh);
            Head.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", Mod.HeadBone);
            Head.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", Mod.HeadDamage);

            Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
        }

        public static void MakeCustomSkin(PersonBehaviour person, Sprite HeadSprite, Sprite UpperBodySprite, Sprite MiddleBodySprite, Sprite LowerBodySprite, Sprite UpperArmSprite, Sprite LowerArmSprite, Sprite UpperLegSprite, Sprite LowerLegSprite, Sprite FootSprite)
        {
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Head"))
                {
                    if (HeadSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = HeadSprite;

                        Head.material.SetTexture("_FleshTex", Mod.HeadFlesh);
                        Head.material.SetTexture("_BoneTex", Mod.HeadBone);
                        Head.material.SetTexture("_DamageTex", Mod.HeadDamage);

                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("UpperBody"))
                {
                    if (UpperBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = UpperBodySprite;

                        Head.material.SetTexture("_FleshTex", Mod.UpperBodyFlesh);
                        Head.material.SetTexture("_BoneTex", Mod.UpperBodyBone);
                        Head.material.SetTexture("_DamageTex", Mod.UpperBodyDamage);

                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("MiddleBody"))
                {
                    if (MiddleBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = MiddleBodySprite;

                        Head.material.SetTexture("_FleshTex", Mod.MiddleBodyFlesh);
                        Head.material.SetTexture("_BoneTex", Mod.MiddleBodyBone);
                        Head.material.SetTexture("_DamageTex", Mod.MiddleBodyDamage);

                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("LowerBody"))
                {
                    if (LowerBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = LowerBodySprite;

                        Head.material.SetTexture("_FleshTex", Mod.LowerBodyFlesh);
                        Head.material.SetTexture("_BoneTex", Mod.LowerBodyBone);
                        Head.material.SetTexture("_DamageTex", Mod.LowerBodyDamage);

                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("UpperArm"))
                {
                    if (UpperArmSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = UpperArmSprite;

                        Head.material.SetTexture("_FleshTex", Mod.UpperArmFlesh);
                        Head.material.SetTexture("_BoneTex", Mod.UpperArmBone);
                        Head.material.SetTexture("_DamageTex", Mod.UpperArmDamage);

                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("LowerArm"))
                {
                    if (LowerArmSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = LowerArmSprite;

                        Head.material.SetTexture("_FleshTex", Mod.LowerArmFlesh);
                        Head.material.SetTexture("_BoneTex", Mod.LowerArmBone);
                        Head.material.SetTexture("_DamageTex", Mod.LowerArmDamage);

                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("UpperLeg"))
                {
                    if (UpperLegSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = UpperLegSprite;

                        Head.material.SetTexture("_FleshTex", Mod.UpperLegFlesh);
                        Head.material.SetTexture("_BoneTex", Mod.UpperLegBone);
                        Head.material.SetTexture("_DamageTex", Mod.UpperLegDamage);

                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("LowerLeg"))
                {
                    if (LowerLegSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = LowerLegSprite;

                        Head.material.SetTexture("_FleshTex", Mod.LowerLegFlesh);
                        Head.material.SetTexture("_BoneTex", Mod.LowerLegBone);
                        Head.material.SetTexture("_DamageTex", Mod.LowerLegDamage);

                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                if (limb.name.Contains("Foot"))
                {
                    if (FootSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = FootSprite;

                        Head.material.SetTexture("_FleshTex", Mod.FootFlesh);
                        Head.material.SetTexture("_BoneTex", Mod.FootBone);
                        Head.material.SetTexture("_DamageTex", Mod.FootDamage);

                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
            }

        }

        public static void MakeCustomHead(GameObject Head, Sprite HeadSprite, Texture Flesh, Texture Bone, Texture Damage)
        {
            Head.GetComponent<SpriteRenderer>().sprite = HeadSprite;

            Head.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", Flesh);
            Head.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", Bone);
            Head.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", Damage);

            Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
        }
    }

}
