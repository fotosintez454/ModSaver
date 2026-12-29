using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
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

        public static AudioClip Charge = ModAPI.LoadSound("Sounds/Charge.wav");
        public static AudioClip Laser = ModAPI.LoadSound("Sounds/LaserLoop.wav");
        public static AudioClip Roar = ModAPI.LoadSound("Sounds/Roar.wav");

        public static void Main()
        {
            ModAPI.RegisterCategory("Godzilla", "Includes godzilla", ModAPI.LoadSprite("icon.png"));

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Godzilla",
                    DescriptionOverride = "King of the monsters! \n Activate head for beam. \n Activate jaw for roaring.",
                    CategoryOverride = ModAPI.FindCategory("Godzilla"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Godzilla.png"),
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
                        Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin1.png");
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage1.png").texture);
                        Limb1.transform.localPosition = new Vector3(4.8f, 3.828572f, 0f);
                        Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                        Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb1.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb1.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb1.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb1.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb1.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb1.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb1.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb1.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb1.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb1.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb1.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb1.GetComponent<LimbBehaviour>().IsLethalToBreak = true;
                        Limb1.GetComponent<LimbBehaviour>().HasBrain = true;

                        var chargeBeam = Limb1.AddComponent<ChargeBeam>();
                        chargeBeam.person = person;
                        chargeBeam.Head = Limb1;
                        chargeBeam.HeadGlow = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/GlowHead.png");

                        GameObject Limb2 = person.Limbs[1].gameObject;
                        Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin2.png");
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage2.png").texture);
                        Limb2.transform.localPosition = new Vector3(1.985714f, 1.457143f, 0f);
                        Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb2.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb2.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb2.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb2.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb2.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb2.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb2.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb2.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb2.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb2.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb2.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb2.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb2.GetComponent<LimbBehaviour>().HasBrain = false;

                        chargeBeam.UpperBod = Limb2;
                        chargeBeam.UpperBodGlow = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/GlowUpperBody.png");

                        GameObject Limb3 = person.Limbs[2].gameObject;
                        Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin3.png");
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage3.png").texture);
                        Limb3.transform.localPosition = new Vector3(-0.2571429f, -0.6857143f, 0f);
                        Limb3.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb3.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb3.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb3.GetComponent<SpriteRenderer>().sortingOrder = -1;
                        Limb3.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb3.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb3.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb3.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb3.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb3.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb3.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb3.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb3.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb3.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb3.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb3.GetComponent<LimbBehaviour>().HasBrain = false;

                        chargeBeam.MiddleBod = Limb3;
                        chargeBeam.MiddleBodGlow = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/GlowMiddleBody.png");

                        GameObject Limb4 = person.Limbs[3].gameObject;
                        Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin4.png");
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage4.png").texture);
                        Limb4.transform.localPosition = new Vector3(-0.9f, -2.9f, 0f);
                        Limb4.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb4.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb4.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb4.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb4.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb4.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb4.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb4.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb4.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb4.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb4.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb4.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb4.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb4.GetComponent<LimbBehaviour>().HasBrain = false;

                        chargeBeam.LowerBod = Limb4;
                        chargeBeam.LowerBodGlow = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/GlowLowerBody.png");

                        GameObject Limb5 = person.Limbs[4].gameObject;
                        Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin5.png");
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage5.png").texture);
                        Limb5.transform.localPosition = new Vector3(0.6857143f, -4.6f, -0.1f);
                        Limb5.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb5.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb5.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb5.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb5.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb5.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb5.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb5.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb5.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb5.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb5.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb5.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb5.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb5.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb5.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb5.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb6 = person.Limbs[5].gameObject;
                        Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin6.png");
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage6.png").texture);
                        Limb6.transform.localPosition = new Vector3(0.5f, -6.985714f, -0.1f);
                        Limb6.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb6.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb6.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb6.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb6.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb6.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb6.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb6.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb6.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb6.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb6.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb6.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb6.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb6.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb7 = person.Limbs[6].gameObject;
                        Limb7.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin7.png");
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage7.png").texture);
                        Limb7.transform.localPosition = new Vector3(0.5714286f, -8.857142f, -0.1f);
                        Limb7.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb7.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb7.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb7.GetComponent<SpriteRenderer>().sortingOrder = -1;
                        Limb7.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb7.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb7.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb7.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb7.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb7.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb7.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb7.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb7.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb7.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb7.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb7.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb8 = person.Limbs[7].gameObject;
                        Limb8.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin8.png");
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage8.png").texture);
                        Limb8.transform.localPosition = new Vector3(0.6857143f, -4.6f, 0.1f);
                        Limb8.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb8.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb8.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb8.GetComponent<SpriteRenderer>().sortingOrder = 3;
                        Limb8.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb8.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb8.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb8.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb8.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb8.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb8.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb8.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb8.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb8.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb8.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb8.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb9 = person.Limbs[8].gameObject;
                        Limb9.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin9.png");
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh9.png").texture);
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone9.png").texture);
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage9.png").texture);
                        Limb9.transform.localPosition = new Vector3(0.5f, -6.985714f, 0.1f);
                        Limb9.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb9.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb9.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb9.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb9.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb9.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb9.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb9.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb9.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb9.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb9.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb9.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb9.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb9.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb9.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb9.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb10 = person.Limbs[9].gameObject;
                        Limb10.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin10.png");
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh10.png").texture);
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone10.png").texture);
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage10.png").texture);
                        Limb10.transform.localPosition = new Vector3(0.5714286f, -8.857142f, 0.1f);
                        Limb10.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb10.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb10.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb10.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb10.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb10.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb10.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb10.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb10.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb10.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb10.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb10.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb10.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb10.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb10.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb10.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb11 = person.Limbs[10].gameObject;
                        Limb11.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin11.png");
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh11.png").texture);
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone11.png").texture);
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage11.png").texture);
                        Limb11.transform.localPosition = new Vector3(2.971429f, 0.4285714f, -0.1f);
                        Limb11.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb11.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb11.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb11.GetComponent<SpriteRenderer>().sortingOrder = 4;
                        Limb11.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb11.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb11.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb11.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb11.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb11.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb11.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb11.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb11.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb11.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb11.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb11.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb12 = person.Limbs[11].gameObject;
                        Limb12.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin12.png");
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh12.png").texture);
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone12.png").texture);
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage12.png").texture);
                        Limb12.transform.localPosition = new Vector3(3.314286f, -1.157143f, -0.1f);
                        Limb12.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb12.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb12.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb12.GetComponent<SpriteRenderer>().sortingOrder = 3;
                        Limb12.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb12.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb12.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb12.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb12.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb12.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb12.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb12.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb12.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb12.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb12.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb12.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb13 = person.Limbs[12].gameObject;
                        Limb13.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin13.png");
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh13.png").texture);
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone13.png").texture);
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage13.png").texture);
                        Limb13.transform.localPosition = new Vector3(2.971429f, 0.4285714f, 0.1f);
                        Limb13.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb13.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb13.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb13.GetComponent<SpriteRenderer>().sortingOrder = -1;
                        Limb13.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb13.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb13.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb13.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb13.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb13.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb13.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb13.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb13.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb13.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb13.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb13.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb14 = person.Limbs[13].gameObject;
                        Limb14.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin14.png");
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh14.png").texture);
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone14.png").texture);
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage14.png").texture);
                        Limb14.transform.localPosition = new Vector3(3.314286f, -1.157143f, 0.1f);
                        Limb14.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb14.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb14.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb14.GetComponent<SpriteRenderer>().sortingOrder = -2;
                        Limb14.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb14.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb14.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb14.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb14.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb14.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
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
                        Limb15.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin15.png");
                        Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh15.png").texture);
                        Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone15.png").texture);
                        Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage15.png").texture);
                        Limb15.transform.localPosition = new Vector3(5.071429f, 3.057143f, 0f);
                        Limb15.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb15.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb15.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb15.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb15.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb15.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb15.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb15.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb15.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb15.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb15.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb15.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb15.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb15.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb15.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb15.GetComponent<LimbBehaviour>().HasBrain = false;
                        Limb15.gameObject.name = "Jaw";
                        Limb15.AddComponent<Roar>().RoarClip = Mod.Roar;
                        GameObject Limb16 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                        var limbos16 = person.Limbs.ToList();
                        limbos16.Add(Limb16.GetComponent<LimbBehaviour>());
                        person.Limbs = limbos16.ToArray();
                        GameObject.Destroy(Limb16.GetComponent<HingeJoint2D>());
                        Limb16.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin16.png");
                        Limb16.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh16.png").texture);
                        Limb16.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone16.png").texture);
                        Limb16.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage16.png").texture);
                        Limb16.transform.localPosition = new Vector3(4.171429f, -2.642857f, -0.1f);
                        Limb16.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb16.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb16.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb16.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb16.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb16.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb16.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb16.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb16.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb16.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb16.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb16.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb16.AddComponent<GripBehaviour>().GripPosition = new Vector3(0f, 0f, ModAPI.PixelSize * 6f);
                        Limb16.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb16.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb16.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb16.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb17 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                        var limbos17 = person.Limbs.ToList();
                        limbos17.Add(Limb17.GetComponent<LimbBehaviour>());
                        person.Limbs = limbos17.ToArray();
                        GameObject.Destroy(Limb17.GetComponent<HingeJoint2D>());
                        Limb17.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin17.png");
                        Limb17.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh17.png").texture);
                        Limb17.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone17.png").texture);
                        Limb17.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage17.png").texture);
                        Limb17.transform.localPosition = new Vector3(4.171429f, -2.642857f, 0.1f);
                        Limb17.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb17.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb17.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb17.GetComponent<SpriteRenderer>().sortingOrder = -3;
                        Limb17.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb17.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb17.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb17.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb17.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb17.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb17.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb17.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb17.AddComponent<GripBehaviour>().GripPosition = new Vector3(0f, 0f, ModAPI.PixelSize * 6f);
                        Limb17.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb17.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb17.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb17.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb18 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                        var limbos18 = person.Limbs.ToList();
                        limbos18.Add(Limb18.GetComponent<LimbBehaviour>());
                        person.Limbs = limbos18.ToArray();
                        GameObject.Destroy(Limb18.GetComponent<HingeJoint2D>());
                        Limb18.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin18.png");
                        Limb18.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh18.png").texture);
                        Limb18.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone18.png").texture);
                        Limb18.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage18.png").texture);
                        Limb18.transform.localPosition = new Vector3(-3.728571f, -5.071429f, 0f);
                        Limb18.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb18.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb18.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb18.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb18.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb18.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb18.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb18.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb18.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb18.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb18.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb18.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb18.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb18.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb18.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb18.GetComponent<LimbBehaviour>().HasBrain = false;

                        chargeBeam.UpperTail = Limb18;
                        chargeBeam.UpperTailGlow = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/GlowUpperTail.png");

                        GameObject Limb19 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                        var limbos19 = person.Limbs.ToList();
                        limbos19.Add(Limb19.GetComponent<LimbBehaviour>());
                        person.Limbs = limbos19.ToArray();
                        GameObject.Destroy(Limb19.GetComponent<HingeJoint2D>());
                        Limb19.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin19.png");
                        Limb19.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh19.png").texture);
                        Limb19.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone19.png").texture);
                        Limb19.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage19.png").texture);
                        Limb19.transform.localPosition = new Vector3(-7.314286f, -7.114286f, 0f);
                        Limb19.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb19.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb19.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb19.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb19.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb19.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb19.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb19.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb19.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb19.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb19.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb19.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb19.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb19.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb19.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb19.GetComponent<LimbBehaviour>().HasBrain = false;

                        chargeBeam.MiddleUpperTail = Limb19;
                        chargeBeam.MiddleUpperTailGlow = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/GlowMiddleUpperTail.png");

                        GameObject Limb20 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                        var limbos20 = person.Limbs.ToList();
                        limbos20.Add(Limb20.GetComponent<LimbBehaviour>());
                        person.Limbs = limbos20.ToArray();
                        GameObject.Destroy(Limb20.GetComponent<HingeJoint2D>());
                        Limb20.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin20.png");
                        Limb20.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh20.png").texture);
                        Limb20.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone20.png").texture);
                        Limb20.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage20.png").texture);
                        Limb20.transform.localPosition = new Vector3(-10.08571f, -7.585714f, 0f);
                        Limb20.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb20.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb20.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb20.GetComponent<SpriteRenderer>().sortingOrder = 3;
                        Limb20.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb20.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb20.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb20.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb20.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb20.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb20.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb20.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb20.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb20.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb20.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb20.GetComponent<LimbBehaviour>().HasBrain = false;

                        chargeBeam.MiddleTail = Limb20;
                        chargeBeam.MiddleTailGlow = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/GlowMiddleTail.png");

                        GameObject Limb21 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                        var limbos21 = person.Limbs.ToList();
                        limbos21.Add(Limb21.GetComponent<LimbBehaviour>());
                        person.Limbs = limbos21.ToArray();
                        GameObject.Destroy(Limb21.GetComponent<HingeJoint2D>());
                        Limb21.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin21.png");
                        Limb21.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh21.png").texture);
                        Limb21.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone21.png").texture);
                        Limb21.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage21.png").texture);
                        Limb21.transform.localPosition = new Vector3(-14.58571f, -7.557143f, 0f);
                        Limb21.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb21.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb21.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb21.GetComponent<SpriteRenderer>().sortingOrder = 4;
                        Limb21.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb21.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb21.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb21.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb21.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb21.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb21.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb21.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb21.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb21.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb21.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb21.GetComponent<LimbBehaviour>().HasBrain = false;

                        chargeBeam.MiddleLowerTail = Limb21;
                        chargeBeam.MiddleLowerTailGlow = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/GlowMiddleLowerTail.png");

                        GameObject Limb22 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                        var limbos22 = person.Limbs.ToList();
                        limbos22.Add(Limb22.GetComponent<LimbBehaviour>());
                        person.Limbs = limbos22.ToArray();
                        GameObject.Destroy(Limb22.GetComponent<HingeJoint2D>());
                        Limb22.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin22.png");
                        Limb22.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh22.png").texture);
                        Limb22.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone22.png").texture);
                        Limb22.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage22.png").texture);
                        Limb22.transform.localPosition = new Vector3(-19.48571f, -5.685714f, 0f);
                        Limb22.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb22.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb22.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb22.GetComponent<SpriteRenderer>().sortingOrder = 5;
                        Limb22.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb22.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb22.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb22.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb22.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb22.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb22.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb22.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb22.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb22.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb22.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb22.GetComponent<LimbBehaviour>().HasBrain = false;

                        chargeBeam.LowerTail = Limb22;
                        chargeBeam.LowerTailGlow = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/GlowLowerTail.png");

                        GameObject Limb23 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                        var limbos23 = person.Limbs.ToList();
                        limbos23.Add(Limb23.GetComponent<LimbBehaviour>());
                        person.Limbs = limbos23.ToArray();
                        GameObject.Destroy(Limb23.GetComponent<HingeJoint2D>());
                        Limb23.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteSkin23.png");
                        Limb23.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteFlesh23.png").texture);
                        Limb23.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteBone23.png").texture);
                        Limb23.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/GodzillaCreatureSprites/LimbSpriteDamage23.png").texture);
                        Limb23.transform.localPosition = new Vector3(5.214286f, 3.242857f, 0f);
                        Limb23.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb23.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb23.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb23.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb23.GetComponent<LimbBehaviour>().BaseStrength = 20f;
                        Limb23.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb23.GetComponent<LimbBehaviour>().InitialHealth = 5000f;
                        Limb23.GetComponent<LimbBehaviour>().Health = 5000f;
                        Limb23.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb23.GetComponent<LimbBehaviour>().BreakingThreshold = Mathf.Infinity;
                        Limb23.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb23.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb23.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb23.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb23.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb23.GetComponent<LimbBehaviour>().HasBrain = false;
                        int limbCount = 23;
                        Limb23.name = "Tongue";
                        Limb1.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb1Joint = Limb1.GetComponent<LimbBehaviour>().Joint;
                        Limb1Joint.anchor = new Vector2(-0.7583776f, -0.1486111f);
                        Limb1Joint.autoConfigureConnectedAnchor = true; Limb1Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim1 = Limb1Joint.limits;
                        lim1.min = -45f;
                        lim1.max = 45f;
                        Limb1Joint.limits = lim1;
                        Limb1.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb15.GetComponent<ConnectedNodeBehaviour>(),
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb1.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb15.GetComponent<CirculationBehaviour>(),
                   Limb2.GetComponent<CirculationBehaviour>(),
               };
                        Limb1.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb15.GetComponent<LimbBehaviour>(),
                   Limb2.GetComponent<LimbBehaviour>(),
               };
                        Limb1.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb15.GetComponent<SkinMaterialHandler>(),
                   Limb2.GetComponent<SkinMaterialHandler>(),
               };
                        Limb1Joint.useLimits = true;
                        GameObject.Destroy(Limb2.GetComponent<LimbBehaviour>().Joint);
                        Limb2.GetComponent<LimbBehaviour>().HasJoint = false;
                        Limb2.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb11.GetComponent<ConnectedNodeBehaviour>(),
                   Limb13.GetComponent<ConnectedNodeBehaviour>(),
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
                   Limb3.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb2.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb11.GetComponent<CirculationBehaviour>(),
                   Limb13.GetComponent<CirculationBehaviour>(),
                   Limb1.GetComponent<CirculationBehaviour>(),
                   Limb3.GetComponent<CirculationBehaviour>(),
               };
                        Limb2.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb11.GetComponent<LimbBehaviour>(),
                   Limb13.GetComponent<LimbBehaviour>(),
                   Limb1.GetComponent<LimbBehaviour>(),
                   Limb3.GetComponent<LimbBehaviour>(),
               };
                        Limb2.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb11.GetComponent<SkinMaterialHandler>(),
                   Limb13.GetComponent<SkinMaterialHandler>(),
                   Limb1.GetComponent<SkinMaterialHandler>(),
                   Limb3.GetComponent<SkinMaterialHandler>(),
               };
                        Limb3.GetComponent<LimbBehaviour>().Joint = Limb3.AddComponent<HingeJoint2D>();
                        Limb3.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb3.AddComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb3Joint = Limb3.GetComponent<LimbBehaviour>().Joint;
                        Limb3Joint.anchor = new Vector2(1.312733f, 0.9592851f);
                        Limb3Joint.autoConfigureConnectedAnchor = true; Limb3Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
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
                        Limb4.GetComponent<GoreStringBehaviour>().Other = Limb3.GetComponent<Rigidbody2D>();
                        var Limb4Joint = Limb4.GetComponent<LimbBehaviour>().Joint;
                        Limb4Joint.anchor = new Vector2(0.4936624f, 0.825665f);
                        Limb4Joint.autoConfigureConnectedAnchor = true; Limb4Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                        var lim4 = Limb4Joint.limits;
                        lim4.min = -45f;
                        lim4.max = 45f;
                        Limb4Joint.limits = lim4;
                        Limb4.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb18.GetComponent<ConnectedNodeBehaviour>(),
                   Limb5.GetComponent<ConnectedNodeBehaviour>(),
                   Limb8.GetComponent<ConnectedNodeBehaviour>(),
                   Limb3.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb4.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb18.GetComponent<CirculationBehaviour>(),
                   Limb5.GetComponent<CirculationBehaviour>(),
                   Limb8.GetComponent<CirculationBehaviour>(),
                   Limb3.GetComponent<CirculationBehaviour>(),
               };
                        Limb4.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb18.GetComponent<LimbBehaviour>(),
                   Limb5.GetComponent<LimbBehaviour>(),
                   Limb8.GetComponent<LimbBehaviour>(),
                   Limb3.GetComponent<LimbBehaviour>(),
               };
                        Limb4.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb18.GetComponent<SkinMaterialHandler>(),
                   Limb5.GetComponent<SkinMaterialHandler>(),
                   Limb8.GetComponent<SkinMaterialHandler>(),
                   Limb3.GetComponent<SkinMaterialHandler>(),
               };
                        Limb4Joint.useLimits = true;
                        Limb5.GetComponent<GoreStringBehaviour>().Other = Limb4.GetComponent<Rigidbody2D>();
                        var Limb5Joint = Limb5.GetComponent<LimbBehaviour>().Joint;
                        Limb5Joint.anchor = new Vector2(-0.1358103f, 0.2940779f);
                        Limb5Joint.autoConfigureConnectedAnchor = true; Limb5Joint.connectedBody = Limb4.GetComponent<Rigidbody2D>();
                        var lim5 = Limb5Joint.limits;
                        lim5.min = -90f;
                        lim5.max = 45f;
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
                        Limb6Joint.anchor = new Vector2(0.2469845f, 1.790284f);
                        Limb6Joint.autoConfigureConnectedAnchor = true; Limb6Joint.connectedBody = Limb5.GetComponent<Rigidbody2D>();
                        var lim6 = Limb6Joint.limits;
                        lim6.min = 0f;
                        lim6.max = 135f;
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
                        Limb7.GetComponent<GoreStringBehaviour>().Other = Limb6.GetComponent<Rigidbody2D>();
                        var Limb7Joint = Limb7.GetComponent<LimbBehaviour>().Joint;
                        Limb7Joint.anchor = new Vector2(-0.341327f, -0.1016474f);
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
                        Limb8.GetComponent<GoreStringBehaviour>().Other = Limb4.GetComponent<Rigidbody2D>();
                        var Limb8Joint = Limb8.GetComponent<LimbBehaviour>().Joint;
                        Limb8Joint.anchor = new Vector2(-0.143106f, 0.2956972f);
                        Limb8Joint.autoConfigureConnectedAnchor = true; Limb8Joint.connectedBody = Limb4.GetComponent<Rigidbody2D>();
                        var lim8 = Limb8Joint.limits;
                        lim8.min = -90f;
                        lim8.max = 45f;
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
                        Limb9.GetComponent<GoreStringBehaviour>().Other = Limb8.GetComponent<Rigidbody2D>();
                        var Limb9Joint = Limb9.GetComponent<LimbBehaviour>().Joint;
                        Limb9Joint.anchor = new Vector2(0.2358446f, 1.795521f);
                        Limb9Joint.autoConfigureConnectedAnchor = true; Limb9Joint.connectedBody = Limb8.GetComponent<Rigidbody2D>();
                        var lim9 = Limb9Joint.limits;
                        lim9.min = 0f;
                        lim9.max = 135f;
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
                        Limb10.GetComponent<GoreStringBehaviour>().Other = Limb9.GetComponent<Rigidbody2D>();
                        var Limb10Joint = Limb10.GetComponent<LimbBehaviour>().Joint;
                        Limb10Joint.anchor = new Vector2(-0.3414569f, -0.1033268f);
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
                        Limb11.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb11Joint = Limb11.GetComponent<LimbBehaviour>().Joint;
                        Limb11Joint.anchor = new Vector2(-0.0395298f, 0.5304464f);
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
                        Limb12.GetComponent<GoreStringBehaviour>().Other = Limb11.GetComponent<Rigidbody2D>();
                        var Limb12Joint = Limb12.GetComponent<LimbBehaviour>().Joint;
                        Limb12Joint.anchor = new Vector2(-0.4813881f, 0.7680748f);
                        Limb12Joint.autoConfigureConnectedAnchor = true; Limb12Joint.connectedBody = Limb11.GetComponent<Rigidbody2D>();
                        var lim12 = Limb12Joint.limits;
                        lim12.min = -90f;
                        lim12.max = 0f;
                        Limb12Joint.limits = lim12;
                        Limb12.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb16.GetComponent<ConnectedNodeBehaviour>(),
                   Limb11.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb12.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb16.GetComponent<CirculationBehaviour>(),
                   Limb11.GetComponent<CirculationBehaviour>(),
               };
                        Limb12.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb16.GetComponent<LimbBehaviour>(),
                   Limb11.GetComponent<LimbBehaviour>(),
               };
                        Limb12.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb16.GetComponent<SkinMaterialHandler>(),
                   Limb11.GetComponent<SkinMaterialHandler>(),
               };
                        Limb12Joint.useLimits = true;
                        Limb13.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb13Joint = Limb13.GetComponent<LimbBehaviour>().Joint;
                        Limb13Joint.anchor = new Vector2(-0.0337472f, 0.5203805f);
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
                        Limb14Joint.anchor = new Vector2(-0.4823542f, 0.7687764f);
                        Limb14Joint.autoConfigureConnectedAnchor = true; Limb14Joint.connectedBody = Limb13.GetComponent<Rigidbody2D>();
                        var lim14 = Limb14Joint.limits;
                        lim14.min = -90f;
                        lim14.max = 0f;
                        Limb14Joint.limits = lim14;
                        Limb14.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb17.GetComponent<ConnectedNodeBehaviour>(),
                   Limb13.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb14.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb17.GetComponent<CirculationBehaviour>(),
                   Limb13.GetComponent<CirculationBehaviour>(),
               };
                        Limb14.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb17.GetComponent<LimbBehaviour>(),
                   Limb13.GetComponent<LimbBehaviour>(),
               };
                        Limb14.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb17.GetComponent<SkinMaterialHandler>(),
                   Limb13.GetComponent<SkinMaterialHandler>(),
               };
                        Limb14Joint.useLimits = true;
                        Limb15.GetComponent<LimbBehaviour>().Joint = Limb15.AddComponent<HingeJoint2D>();
                        Limb15.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb15.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb15Joint = Limb15.GetComponent<LimbBehaviour>().Joint;
                        Limb15Joint.anchor = new Vector2(-0.201128f, 0.429183f);
                        Limb15Joint.autoConfigureConnectedAnchor = true; Limb15Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim15 = Limb15Joint.limits;
                        lim15.min = -33.68994f;
                        lim15.max = 45f;
                        Limb15Joint.limits = lim15;
                        Limb15.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb23.GetComponent<ConnectedNodeBehaviour>(),
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb15.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb23.GetComponent<CirculationBehaviour>(),
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb15.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb23.GetComponent<LimbBehaviour>(),
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb15.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb23.GetComponent<SkinMaterialHandler>(),
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb15Joint.useLimits = true;
                        Limb16.GetComponent<LimbBehaviour>().Joint = Limb16.AddComponent<HingeJoint2D>();
                        Limb16.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb16.GetComponent<GoreStringBehaviour>().Other = Limb12.GetComponent<Rigidbody2D>();
                        var Limb16Joint = Limb16.GetComponent<LimbBehaviour>().Joint;
                        Limb16Joint.anchor = new Vector2(-0.1873946f, 0.5514731f);
                        Limb16Joint.autoConfigureConnectedAnchor = true; Limb16Joint.connectedBody = Limb12.GetComponent<Rigidbody2D>();
                        var lim16 = Limb16Joint.limits;
                        lim16.min = -45f;
                        lim16.max = 45f;
                        Limb16Joint.limits = lim16;
                        Limb16.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb12.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb16.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb12.GetComponent<CirculationBehaviour>(),
               };
                        Limb16.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb12.GetComponent<LimbBehaviour>(),
               };
                        Limb16.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb12.GetComponent<SkinMaterialHandler>(),
               };
                        Limb16Joint.useLimits = true;
                        Limb17.GetComponent<LimbBehaviour>().Joint = Limb17.AddComponent<HingeJoint2D>();
                        Limb17.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb17.GetComponent<GoreStringBehaviour>().Other = Limb14.GetComponent<Rigidbody2D>();
                        var Limb17Joint = Limb17.GetComponent<LimbBehaviour>().Joint;
                        Limb17Joint.anchor = new Vector2(-0.18396f, 0.5568461f);
                        Limb17Joint.autoConfigureConnectedAnchor = true; Limb17Joint.connectedBody = Limb14.GetComponent<Rigidbody2D>();
                        var lim17 = Limb17Joint.limits;
                        lim17.min = -45f;
                        lim17.max = 45f;
                        Limb17Joint.limits = lim17;
                        Limb17.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb14.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb17.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb14.GetComponent<CirculationBehaviour>(),
               };
                        Limb17.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb14.GetComponent<LimbBehaviour>(),
               };
                        Limb17.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb14.GetComponent<SkinMaterialHandler>(),
               };
                        Limb17Joint.useLimits = true;
                        Limb18.GetComponent<LimbBehaviour>().Joint = Limb18.AddComponent<HingeJoint2D>();
                        Limb18.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb18.GetComponent<GoreStringBehaviour>().Other = Limb4.GetComponent<Rigidbody2D>();
                        var Limb18Joint = Limb18.GetComponent<LimbBehaviour>().Joint;
                        Limb18Joint.anchor = new Vector2(1.856785f, 1.670557f);
                        Limb18Joint.autoConfigureConnectedAnchor = true; Limb18Joint.connectedBody = Limb4.GetComponent<Rigidbody2D>();
                        var lim18 = Limb18Joint.limits;
                        lim18.min = -45f;
                        lim18.max = 68.74965f;
                        Limb18Joint.limits = lim18;
                        Limb18.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb19.GetComponent<ConnectedNodeBehaviour>(),
                   Limb4.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb18.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb19.GetComponent<CirculationBehaviour>(),
                   Limb4.GetComponent<CirculationBehaviour>(),
               };
                        Limb18.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb19.GetComponent<LimbBehaviour>(),
                   Limb4.GetComponent<LimbBehaviour>(),
               };
                        Limb18.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb19.GetComponent<SkinMaterialHandler>(),
                   Limb4.GetComponent<SkinMaterialHandler>(),
               };
                        Limb18Joint.useLimits = true;
                        Limb19.GetComponent<LimbBehaviour>().Joint = Limb19.AddComponent<HingeJoint2D>();
                        Limb19.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb19.GetComponent<GoreStringBehaviour>().Other = Limb18.GetComponent<Rigidbody2D>();
                        var Limb19Joint = Limb19.GetComponent<LimbBehaviour>().Joint;
                        Limb19Joint.anchor = new Vector2(1.502989f, 0.4857416f);
                        Limb19Joint.autoConfigureConnectedAnchor = true; Limb19Joint.connectedBody = Limb18.GetComponent<Rigidbody2D>();
                        var lim19 = Limb19Joint.limits;
                        lim19.min = -45f;
                        lim19.max = 90f;
                        Limb19Joint.limits = lim19;
                        Limb19.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb20.GetComponent<ConnectedNodeBehaviour>(),
                   Limb18.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb19.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb20.GetComponent<CirculationBehaviour>(),
                   Limb18.GetComponent<CirculationBehaviour>(),
               };
                        Limb19.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb20.GetComponent<LimbBehaviour>(),
                   Limb18.GetComponent<LimbBehaviour>(),
               };
                        Limb19.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb20.GetComponent<SkinMaterialHandler>(),
                   Limb18.GetComponent<SkinMaterialHandler>(),
               };
                        Limb19Joint.useLimits = true;
                        Limb20.GetComponent<LimbBehaviour>().Joint = Limb20.AddComponent<HingeJoint2D>();
                        Limb20.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb20.GetComponent<GoreStringBehaviour>().Other = Limb19.GetComponent<Rigidbody2D>();
                        var Limb20Joint = Limb20.GetComponent<LimbBehaviour>().Joint;
                        Limb20Joint.anchor = new Vector2(1.610077f, 0.1508284f);
                        Limb20Joint.autoConfigureConnectedAnchor = true; Limb20Joint.connectedBody = Limb19.GetComponent<Rigidbody2D>();
                        var lim20 = Limb20Joint.limits;
                        lim20.min = -45f;
                        lim20.max = 90f;
                        Limb20Joint.limits = lim20;
                        Limb20.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb21.GetComponent<ConnectedNodeBehaviour>(),
                   Limb19.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb20.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb21.GetComponent<CirculationBehaviour>(),
                   Limb19.GetComponent<CirculationBehaviour>(),
               };
                        Limb20.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb21.GetComponent<LimbBehaviour>(),
                   Limb19.GetComponent<LimbBehaviour>(),
               };
                        Limb20.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb21.GetComponent<SkinMaterialHandler>(),
                   Limb19.GetComponent<SkinMaterialHandler>(),
               };
                        Limb20Joint.useLimits = true;
                        Limb21.GetComponent<LimbBehaviour>().Joint = Limb21.AddComponent<HingeJoint2D>();
                        Limb21.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb21.GetComponent<GoreStringBehaviour>().Other = Limb20.GetComponent<Rigidbody2D>();
                        var Limb21Joint = Limb21.GetComponent<LimbBehaviour>().Joint;
                        Limb21Joint.anchor = new Vector2(2.511971f, -0.1838961f);
                        Limb21Joint.autoConfigureConnectedAnchor = true; Limb21Joint.connectedBody = Limb20.GetComponent<Rigidbody2D>();
                        var lim21 = Limb21Joint.limits;
                        lim21.min = -45f;
                        lim21.max = 73.54626f;
                        Limb21Joint.limits = lim21;
                        Limb21.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb22.GetComponent<ConnectedNodeBehaviour>(),
                   Limb20.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb21.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb22.GetComponent<CirculationBehaviour>(),
                   Limb20.GetComponent<CirculationBehaviour>(),
               };
                        Limb21.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb22.GetComponent<LimbBehaviour>(),
                   Limb20.GetComponent<LimbBehaviour>(),
               };
                        Limb21.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb22.GetComponent<SkinMaterialHandler>(),
                   Limb20.GetComponent<SkinMaterialHandler>(),
               };
                        Limb21Joint.useLimits = true;
                        Limb22.GetComponent<LimbBehaviour>().Joint = Limb22.AddComponent<HingeJoint2D>();
                        Limb22.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb22.GetComponent<GoreStringBehaviour>().Other = Limb21.GetComponent<Rigidbody2D>();
                        var Limb22Joint = Limb22.GetComponent<LimbBehaviour>().Joint;
                        Limb22Joint.anchor = new Vector2(2.057575f, -1.200775f);
                        Limb22Joint.autoConfigureConnectedAnchor = true; Limb22Joint.connectedBody = Limb21.GetComponent<Rigidbody2D>();
                        var lim22 = Limb22Joint.limits;
                        lim22.min = -45f;
                        lim22.max = 74.47527f;
                        Limb22Joint.limits = lim22;
                        Limb22.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb21.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb22.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb21.GetComponent<CirculationBehaviour>(),
               };
                        Limb22.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb21.GetComponent<LimbBehaviour>(),
               };
                        Limb22.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb21.GetComponent<SkinMaterialHandler>(),
               };
                        Limb22Joint.useLimits = true;
                        Limb23.GetComponent<LimbBehaviour>().Joint = Limb23.AddComponent<HingeJoint2D>();
                        Limb23.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb23.GetComponent<GoreStringBehaviour>().Other = Limb15.GetComponent<Rigidbody2D>();
                        var Limb23Joint = Limb23.GetComponent<LimbBehaviour>().Joint;
                        Limb23Joint.anchor = new Vector2(-0.1430922f, 0.1907592f);
                        Limb23Joint.autoConfigureConnectedAnchor = true; Limb23Joint.connectedBody = Limb15.GetComponent<Rigidbody2D>();
                        var lim23 = Limb23Joint.limits;
                        lim23.min = -45f;
                        lim23.max = 0f;
                        Limb23Joint.limits = lim23;
                        Limb23.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb15.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb23.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb15.GetComponent<CirculationBehaviour>(),
               };
                        Limb23.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb15.GetComponent<LimbBehaviour>(),
               };
                        Limb23.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb15.GetComponent<SkinMaterialHandler>(),
               };
                        Limb23Joint.useLimits = true;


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
                            limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                            limb.PhysicalBehaviour.TrueInitialMass *= 2;
                            limb.gameObject.AddComponent<Crusher>();
                            limb.ImmuneToDamage = true;
                            
                            if (limb.name.Contains("Head") && limb.HasBrain || limb.name.Contains("Jaw"))
                            {
                                limb.GetComponent<Crusher>().CrushHumans = true;
                            }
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
                        if (person.transform.localScale.x > 0f)
                        {
                            person.transform.localScale = new Vector2(1.2f, 1.2f);
                        }else
                        {
                            person.transform.localScale = new Vector2(-1.2f, 1.2f);
                        }
                    }
                }
            );

        }
    }

    public class ChargeBeam : MonoBehaviour, Messages.IUse
    {
        public PersonBehaviour person;

        AudioSource Source;
        bool cooldown;
        bool doingTransition;
        bool Lasering;
        public Sprite HeadGlow;
        public Sprite UpperBodGlow;
        public Sprite MiddleBodGlow;
        public Sprite LowerBodGlow;
        public Sprite UpperTailGlow;
        public Sprite MiddleUpperTailGlow;
        public Sprite MiddleTailGlow;
        public Sprite MiddleLowerTailGlow;
        public Sprite LowerTailGlow;

        public GameObject Head;
        public GameObject UpperBod;
        public GameObject MiddleBod;
        public GameObject LowerBod;
        public GameObject UpperTail;
        public GameObject MiddleUpperTail;
        public GameObject MiddleTail;
        public GameObject MiddleLowerTail;
        public GameObject LowerTail;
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
            line.startColor = Color.cyan;
            line.endColor = Color.cyan;
            line.startWidth = 1f;
            line.endWidth = 1f;
            line.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));
            line.material.SetFloat("_GlowIntensity", 3f);
            line.material.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            line.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 10;
            line.sortingLayerID = gameObject.GetComponent<SpriteRenderer>().sortingLayerID;
            line.positionCount = 2;
            line.enabled = false;
            Source = gameObject.AddComponent<AudioSource>();
            Source.loop = true;
            Source.clip = Mod.Laser;
            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            AddGlow(Head, HeadGlow);
            AddGlow(UpperBod, UpperBodGlow);
            AddGlow(MiddleBod, MiddleBodGlow);
            AddGlow(LowerBod, LowerBodGlow);
            AddGlow(UpperTail, UpperTailGlow);
            AddGlow(MiddleUpperTail, MiddleUpperTailGlow);
            AddGlow(MiddleTail, MiddleTailGlow);
            AddGlow(MiddleLowerTail, MiddleLowerTailGlow);
            AddGlow(LowerTail, LowerTailGlow);
            RaycastPoint = new GameObject("RaycastPoint");
            RaycastPoint.transform.parent = transform;
            RaycastPoint.transform.localPosition = new Vector2(0, -0.3f);
            RaycastPoint.transform.localRotation = Quaternion.Euler(0, 0, 330);
            RaycastPoint2 = new GameObject("RaycastPoint2");
            RaycastPoint2.transform.parent = transform;
            RaycastPoint2.transform.localPosition = new Vector2(1, -1.3f);
            RaycastPoint2.transform.localRotation = Quaternion.Euler(0, 0, 330);
        }

        public void Use(ActivationPropagation activation)
        {
            float ogstrjaw = 20;
            float ogstrtongue = 20;
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Jaw"))
                {
                    limb.BaseStrength = 0;
                }
                else if (limb.name.Contains("Tongue"))
                {
                    limb.BaseStrength = 0;
                }
            }
           
            if (!person.Braindead)
            {
                if (!doingTransition && !Lasering)
                {
                    StartCoroutine(Transition());
                }
                else if (!doingTransition)
                {
                    Source.Stop();
                    DoneTransition();
                    foreach (var limb in person.Limbs)
                    {
                        if (limb.name.Contains("Jaw"))
                        {
                            limb.BaseStrength = ogstrjaw;
                        }
                        else if (limb.name == "Tongue")
                        {
                            limb.BaseStrength = ogstrtongue;
                        }
                    }
                }
            }
        }

        public void Update()
        {
            person.Consciousness = 100;
            person.AdrenalineLevel = 100;
            foreach (var limb in person.Limbs)
            {
                limb.CirculationBehaviour.BleedingRate *= 0.9f;
                limb.Health = Mathf.Lerp(limb.Health, limb.InitialHealth, 0.0005f);
            }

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

        IEnumerator Cooldowner()
        {
            cooldown = true;
            yield return new WaitForSeconds(0.1f);
            cooldown = false;
        }

        public void FixedUpdate()
        {
            Vector2 hitPoint = hit.point;

            if (Lasering)
            {
                if (hit.collider != null)
                {
                    if (cooldown == false)
                    {
                        var pink = ModAPI.CreateParticleEffect("PinkExplosion", hit.point);
                        pink.GetComponent<ParticleSystem>().startColor = Color.cyan;
                        foreach (var pink2 in pink.GetComponentsInChildren<ParticleSystem>())
                        {
                            pink2.GetComponent<ParticleSystem>().startColor = Color.cyan;
                        }
                        StartCoroutine(Cooldowner());
                    }

                    Collider2D[] colliders = Physics2D.OverlapCircleAll(hitPoint, blastRadius);
                    foreach (Collider2D collider in colliders)
                    {
                        Rigidbody2D rb = collider.attachedRigidbody;
                        if (rb != null)
                        {
                            float distance = Vector2.Distance(hitPoint, rb.position);
                            float forceMultiplier = Mathf.Clamp01(1 - (distance / blastRadius));

                            if (rb.TryGetComponent<LimbBehaviour>(out var lim))
                            {
                                if (lim.Person = person)
                                {
                                    Vector2 forceDirection = (rb.position - hitPoint).normalized;
                                    rb.AddForce(forceDirection * maxForce * forceMultiplier, ForceMode2D.Impulse);
                                }

                            }
                            else
                            {
                                Vector2 forceDirection = (rb.position - hitPoint).normalized;
                                rb.AddForce(forceDirection * maxForce * forceMultiplier, ForceMode2D.Impulse);
                            }


                            DestroyableBehaviour destroyable = collider.GetComponent<DestroyableBehaviour>();
                            if (destroyable != null && distance <= blastRadius)
                            {
                                destroyable.Break();
                            }

                            LimbBehaviour limb = collider.GetComponent<LimbBehaviour>();
                            if (limb != null && distance <= crushRadius)
                            {
                                if (limb.Person != person)
                                {
                                    limb.Crush();
                                }
                            }
                        }
                    }

                }
                CameraShakeBehaviour.main.Shake(1, transform.position);
            }
        }

        public void DoneTransition()
        {
            doingTransition = true;

            StartCoroutine(ColorOverTime(LowerTail.transform.FindChild("Glow").gameObject, new Color(0, 1, 1, 0), Color.cyan));

            StartCoroutine(ColorOverTime(MiddleLowerTail.transform.FindChild("Glow").gameObject, new Color(0, 1, 1, 0), Color.cyan));

            StartCoroutine(ColorOverTime(MiddleTail.transform.FindChild("Glow").gameObject, new Color(0, 1, 1, 0), Color.cyan));

            StartCoroutine(ColorOverTime(MiddleUpperTail.transform.FindChild("Glow").gameObject, new Color(0, 1, 1, 0), Color.cyan));

            StartCoroutine(ColorOverTime(UpperTail.transform.FindChild("Glow").gameObject, new Color(0, 1, 1, 0), Color.cyan));

            StartCoroutine(ColorOverTime(LowerBod.transform.FindChild("Glow").gameObject, new Color(0, 1, 1, 0), Color.cyan));

            StartCoroutine(ColorOverTime(MiddleBod.transform.FindChild("Glow").gameObject, new Color(0, 1, 1, 0), Color.cyan));

            StartCoroutine(ColorOverTime(UpperBod.transform.FindChild("Glow").gameObject, new Color(0, 1, 1, 0), Color.cyan));

            StartCoroutine(ColorOverTime(Head.transform.FindChild("Glow").gameObject, new Color(0, 1, 1, 0), Color.cyan));
            Source.Stop();
            line.enabled = false;
            Lasering = false;
            doingTransition = false;
        }

        public IEnumerator Transition()
        {
            doingTransition = true;

            StartCoroutine(PlaySound(Mod.Charge));

            StartCoroutine(ColorOverTime(LowerTail.transform.FindChild("Glow").gameObject, Color.cyan, new Color(0, 1, 1, 0)));

            yield return new WaitForSeconds(1.1f);

            StartCoroutine(ColorOverTime(MiddleLowerTail.transform.FindChild("Glow").gameObject, Color.cyan, new Color(0, 1, 1, 0)));

            yield return new WaitForSeconds(1.1f);

            StartCoroutine(ColorOverTime(MiddleTail.transform.FindChild("Glow").gameObject, Color.cyan, new Color(0, 1, 1, 0)));

            yield return new WaitForSeconds(1.1f);

            StartCoroutine(ColorOverTime(MiddleUpperTail.transform.FindChild("Glow").gameObject, Color.cyan, new Color(0, 1, 1, 0)));

            yield return new WaitForSeconds(1f);

            StartCoroutine(ColorOverTime(UpperTail.transform.FindChild("Glow").gameObject, Color.cyan, new Color(0, 1, 1, 0)));

            yield return new WaitForSeconds(1f);

            StartCoroutine(ColorOverTime(LowerBod.transform.FindChild("Glow").gameObject, Color.cyan, new Color(0, 1, 1, 0)));

            yield return new WaitForSeconds(1f);

            StartCoroutine(ColorOverTime(MiddleBod.transform.FindChild("Glow").gameObject, Color.cyan, new Color(0, 1, 1, 0)));

            yield return new WaitForSeconds(1f);

            StartCoroutine(ColorOverTime(UpperBod.transform.FindChild("Glow").gameObject, Color.cyan, new Color(0, 1, 1, 0)));

            yield return new WaitForSeconds(1f);

            StartCoroutine(ColorOverTime(Head.transform.FindChild("Glow").gameObject, Color.cyan, new Color(0, 1, 1, 0)));
            line.enabled = true;
            Source.Play();
            Lasering = true;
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

        private void AddGlow(GameObject bodyPart, Sprite glowSprite)
        {
            GameObject glowObject = new GameObject("Glow");
            var glowRenderer = glowObject.AddComponent<SpriteRenderer>();
            glowRenderer.sprite = glowSprite;
            glowRenderer.material = ModAPI.FindMaterial("VeryBright");
            line.material.SetFloat("_GlowIntensity", 0.3f);
            glowRenderer.color = new Color(0, 0, 1, 0);
            glowRenderer.sortingLayerName = bodyPart.GetComponent<SpriteRenderer>().sortingLayerName;
            glowRenderer.sortingOrder = bodyPart.GetComponent<SpriteRenderer>().sortingOrder + 1;
            glowObject.transform.parent = bodyPart.transform;
            glowObject.transform.localPosition = Vector2.zero;
            glowObject.transform.localRotation = Quaternion.identity;
            glowObject.transform.localScale = Vector2.one;
        }

        IEnumerator ColorOverTime(GameObject AffectedObject, Color newColor, Color OriginalColor)
        {
            var duration = 2f;
            float elapsedTime = 0;

            while (elapsedTime < duration)
            {
                AffectedObject.GetComponent<SpriteRenderer>().color = Color.Lerp(OriginalColor, newColor, (elapsedTime / duration));
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            AffectedObject.GetComponent<SpriteRenderer>().color = newColor;
        }
    }

    public class Roar : MonoBehaviour, Messages.IUse
    {
        public AudioClip RoarClip;
        bool roaring;
        public void Use(ActivationPropagation activation)
        {
            StartCoroutine(PlaySound(RoarClip));
        }

        public void FixedUpdate()
        {
            if(roaring)
                CameraShakeBehaviour.main.Shake(1, transform.position);
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            float ogstr = GetComponent<LimbBehaviour>().BaseStrength;
            float ogstrtongue = 30;
            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.name == "Tongue")
                {
                    ogstrtongue = limb.BaseStrength;
                    limb.BaseStrength = 0;
                }
            }
            GetComponent<LimbBehaviour>().BaseStrength = 0;
            roaring = true;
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
            GetComponent<LimbBehaviour>().BaseStrength = ogstr;
            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.name == "Tongue")
                {
                    limb.BaseStrength = ogstrtongue;
                }
            }
            roaring = false;
        }

    }

    public class Crusher : MonoBehaviour
    {
        public bool CrushHumans = false;

        public void Start()
        {
            GetComponent<Rigidbody2D>().mass = 4f;
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent<DestroyableBehaviour>(out var des))
            {
                des.Break();
            }
            if (CrushHumans)
            {
                if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if(!limb.Person.name.Contains("Human"))
                        limb.Crush();
                }
            }
        }
    }

    public static class Timtam
    {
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
