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
            ModAPI.RegisterCategory("King Shark", "contains the king shark!", ModAPI.LoadSprite("icon.png"));

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "King Shark",
                    DescriptionOverride = "Nom nom?",
                    CategoryOverride = ModAPI.FindCategory("King Shark"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Shark.png"),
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
                        person.gameObject.AddComponent<RegenBehaviour>().person = person;
                        person.CountDeathAsStat = false;
                        GameObject Limb1 = person.Limbs[0].gameObject;
                        Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin1.png");
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage1.png").texture);
                        Limb1.transform.localPosition = new Vector3(0.3142857f, 0.7714286f, 0f);
                        Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                        Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb1.GetComponent<SpriteRenderer>().sortingOrder = 4;
                        Limb1.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb1.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb1.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb1.GetComponent<LimbBehaviour>().IsLethalToBreak = true;
                        Limb1.GetComponent<LimbBehaviour>().HasBrain = true;
                        Limb1.AddComponent<Crusher>().CrushHumans = true;
                        GameObject Limb2 = person.Limbs[1].gameObject;
                        Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin2.png");
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage2.png").texture);
                        Limb2.transform.localPosition = new Vector3(-0.1f, 0.4142857f, 0f);
                        Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb2.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb2.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb2.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb2.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb2.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb2.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb3 = person.Limbs[2].gameObject;
                        Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin3.png");
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage3.png").texture);
                        Limb3.transform.localPosition = new Vector3(-0.02857143f, -0.01428571f, 0f);
                        Limb3.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb3.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb3.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb3.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb3.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb3.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb3.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb3.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb3.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb4 = person.Limbs[3].gameObject;
                        Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin4.png");
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage4.png").texture);
                        Limb4.transform.localPosition = new Vector3(-0.01428571f, -0.2428571f, 0f);
                        Limb4.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb4.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb4.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb4.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb4.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb4.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb4.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb5 = person.Limbs[4].gameObject;
                        Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin5.png");
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage5.png").texture);
                        Limb5.transform.localPosition = new Vector3(-0.05714286f, -0.4857143f, -0.1f);
                        Limb5.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb5.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb5.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb5.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb5.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb5.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb5.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb5.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb5.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb6 = person.Limbs[5].gameObject;
                        Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin6.png");
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage6.png").texture);
                        Limb6.transform.localPosition = new Vector3(-0.08571429f, -0.9428571f, -0.1f);
                        Limb6.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb6.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb6.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb6.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb6.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb6.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb6.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb7 = person.Limbs[6].gameObject;
                        Limb7.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin7.png");
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage7.png").texture);
                        Limb7.transform.localPosition = new Vector3(0f, -1.242857f, -0.1f);
                        Limb7.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb7.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb7.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb7.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        GameObject Limb8 = person.Limbs[7].gameObject;
                        Limb8.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin8.png");
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage8.png").texture);
                        Limb8.transform.localPosition = new Vector3(-0.05714286f, -0.4857143f, 0.1f);
                        Limb8.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb8.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb8.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb8.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb8.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb8.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb8.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb8.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb8.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb9 = person.Limbs[8].gameObject;
                        Limb9.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin9.png");
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh9.png").texture);
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone9.png").texture);
                        Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage9.png").texture);
                        Limb9.transform.localPosition = new Vector3(-0.08571429f, -0.9428571f, 0.1f);
                        Limb9.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb9.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb9.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb9.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        GameObject Limb10 = person.Limbs[9].gameObject;
                        Limb10.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin10.png");
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh10.png").texture);
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone10.png").texture);
                        Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage10.png").texture);
                        Limb10.transform.localPosition = new Vector3(0f, -1.242857f, 0.1f);
                        Limb10.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb10.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb10.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb10.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb10.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb10.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb10.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb10.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb10.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb11 = person.Limbs[10].gameObject;
                        Limb11.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin11.png");
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh11.png").texture);
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone11.png").texture);
                        Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage11.png").texture);
                        Limb11.transform.localPosition = new Vector3(-0.1142857f, 0.2285714f, -0.1f);
                        Limb11.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb11.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb11.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb11.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb11.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb11.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb11.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb11.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb11.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb12 = person.Limbs[11].gameObject;
                        Limb12.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin12.png");
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh12.png").texture);
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone12.png").texture);
                        Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage12.png").texture);
                        Limb12.transform.localPosition = new Vector3(-0.04285714f, -0.2857143f, 0.1f);
                        Limb12.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb12.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb12.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb12.GetComponent<SpriteRenderer>().sortingOrder = -2;
                        Limb12.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb12.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb12.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb12.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb12.GetComponent<LimbBehaviour>().HasBrain = false;
                        Limb12.AddComponent<GripBehaviour>();
                        Limb12.AddComponent<Crusher>();
                        GameObject Limb13 = person.Limbs[12].gameObject;
                        Limb13.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin13.png");
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh13.png").texture);
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone13.png").texture);
                        Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage13.png").texture);
                        Limb13.transform.localPosition = new Vector3(-0.1142857f, 0.2285714f, 0.1f);
                        Limb13.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb13.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb13.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb13.GetComponent<SpriteRenderer>().sortingOrder = -1;
                        Limb13.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb13.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb13.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb13.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb13.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb14 = person.Limbs[13].gameObject;
                        Limb14.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin14.png");
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh14.png").texture);
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone14.png").texture);
                        Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage14.png").texture);
                        Limb14.transform.localPosition = new Vector3(-0.04285714f, -0.2857143f, -0.1f);
                        Limb14.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb14.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb14.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb14.GetComponent<SpriteRenderer>().sortingOrder = 3;
                        Limb14.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb14.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb14.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb14.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb14.GetComponent<LimbBehaviour>().HasBrain = false;
                        Limb14.AddComponent<GripBehaviour>();
                        Limb14.AddComponent<Crusher>();
                        GameObject Limb15 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                        var limbos15 = person.Limbs.ToList();
                        limbos15.Add(Limb15.GetComponent<LimbBehaviour>());
                        person.Limbs = limbos15.ToArray();
                        GameObject.Destroy(Limb15.GetComponent<HingeJoint2D>());
                        Limb15.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteSkin15.png");
                        Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteFlesh15.png").texture);
                        Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteBone15.png").texture);
                        Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/KingSharkCreatureSprites/LimbSpriteDamage15.png").texture);
                        Limb15.transform.localPosition = new Vector3(0.4f, 0.5857143f, 0f);
                        Limb15.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb15.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb15.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb15.GetComponent<SpriteRenderer>().sortingOrder = 3;
                        Limb15.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb15.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb15.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb15.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb15.GetComponent<LimbBehaviour>().HasBrain = false;
                        Limb15.AddComponent<Crusher>().CrushHumans = true;
                        int limbCount = 15;

                        GameObject.Destroy(Limb1.GetComponent<LimbBehaviour>().Joint);
                        Limb1.GetComponent<LimbBehaviour>().HasJoint = false;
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
                        Limb2.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb2Joint = Limb2.GetComponent<LimbBehaviour>().Joint;
                        Limb2Joint.anchor = new Vector2(0.1727606f, 0.238354f);
                        Limb2Joint.autoConfigureConnectedAnchor = true; Limb2Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim2 = Limb2Joint.limits;
                        lim2.min = -45f;
                        lim2.max = 59.74358f;
                        Limb2Joint.limits = lim2;
                        Limb2.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
                   Limb3.GetComponent<ConnectedNodeBehaviour>(),
                   Limb11.GetComponent<ConnectedNodeBehaviour>(),
                   Limb13.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb2.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
                   Limb3.GetComponent<CirculationBehaviour>(),
                   Limb11.GetComponent<CirculationBehaviour>(),
                   Limb13.GetComponent<CirculationBehaviour>(),
               };
                        Limb2.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
                   Limb3.GetComponent<LimbBehaviour>(),
                   Limb11.GetComponent<LimbBehaviour>(),
                   Limb13.GetComponent<LimbBehaviour>(),
               };
                        Limb2.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
                   Limb3.GetComponent<SkinMaterialHandler>(),
                   Limb11.GetComponent<SkinMaterialHandler>(),
                   Limb13.GetComponent<SkinMaterialHandler>(),
               };
                        Limb2Joint.useLimits = true;
                        Limb3.GetComponent<LimbBehaviour>().Joint = Limb3.AddComponent<HingeJoint2D>();
                        Limb3.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb3.AddComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb3Joint = Limb3.GetComponent<LimbBehaviour>().Joint;
                        Limb3Joint.anchor = new Vector2(0.0004757214f, 0.2325799f);
                        Limb3Joint.autoConfigureConnectedAnchor = true; Limb3Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim3 = Limb3Joint.limits;
                        lim3.min = -45f;
                        lim3.max = 50.84938f;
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
                        Limb4Joint.anchor = new Vector2(-0.01213598f, 0.07869321f);
                        Limb4Joint.autoConfigureConnectedAnchor = true; Limb4Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                        var lim4 = Limb4Joint.limits;
                        lim4.min = -46.9363f;
                        lim4.max = 43.36343f;
                        Limb4Joint.limits = lim4;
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
                        Limb4Joint.useLimits = true;
                        Limb5.GetComponent<GoreStringBehaviour>().Other = Limb4.GetComponent<Rigidbody2D>();
                        var Limb5Joint = Limb5.GetComponent<LimbBehaviour>().Joint;
                        Limb5Joint.anchor = new Vector2(-0.01669168f, 0.195282f);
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
                        Limb6.GetComponent<GoreStringBehaviour>().Other = Limb5.GetComponent<Rigidbody2D>();
                        var Limb6Joint = Limb6.GetComponent<LimbBehaviour>().Joint;
                        Limb6Joint.anchor = new Vector2(0.01513052f, 0.2155169f);
                        Limb6Joint.autoConfigureConnectedAnchor = true; Limb6Joint.connectedBody = Limb5.GetComponent<Rigidbody2D>();
                        var lim6 = Limb6Joint.limits;
                        lim6.min = 0f;
                        lim6.max = 119.7447f;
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
                        Limb7Joint.anchor = new Vector2(-0.06725371f, 0.09722733f);
                        Limb7Joint.autoConfigureConnectedAnchor = true; Limb7Joint.connectedBody = Limb6.GetComponent<Rigidbody2D>();
                        var lim7 = Limb7Joint.limits;
                        lim7.min = 0f;
                        lim7.max = 90f;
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
                        Limb8Joint.anchor = new Vector2(-0.0156706f, 0.1677307f);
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
                        Limb9.GetComponent<GoreStringBehaviour>().Other = Limb8.GetComponent<Rigidbody2D>();
                        var Limb9Joint = Limb9.GetComponent<LimbBehaviour>().Joint;
                        Limb9Joint.anchor = new Vector2(0.01709476f, 0.2183353f);
                        Limb9Joint.autoConfigureConnectedAnchor = true; Limb9Joint.connectedBody = Limb8.GetComponent<Rigidbody2D>();
                        var lim9 = Limb9Joint.limits;
                        lim9.min = 0f;
                        lim9.max = 117.5973f;
                        Limb9Joint.limits = lim9;
                        Limb9.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb8.GetComponent<ConnectedNodeBehaviour>(),
                   Limb10.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb9.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb8.GetComponent<CirculationBehaviour>(),
                   Limb10.GetComponent<CirculationBehaviour>(),
               };
                        Limb9.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb8.GetComponent<LimbBehaviour>(),
                   Limb10.GetComponent<LimbBehaviour>(),
               };
                        Limb9.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb8.GetComponent<SkinMaterialHandler>(),
                   Limb10.GetComponent<SkinMaterialHandler>(),
               };
                        Limb9Joint.useLimits = true;
                        Limb10.GetComponent<GoreStringBehaviour>().Other = Limb9.GetComponent<Rigidbody2D>();
                        var Limb10Joint = Limb10.GetComponent<LimbBehaviour>().Joint;
                        Limb10Joint.anchor = new Vector2(-0.0532257f, 0.08113217f);
                        Limb10Joint.autoConfigureConnectedAnchor = true; Limb10Joint.connectedBody = Limb9.GetComponent<Rigidbody2D>();
                        var lim10 = Limb10Joint.limits;
                        lim10.min = 0f;
                        lim10.max = 90f;
                        Limb10Joint.limits = lim10;
                        Limb10.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                            Limb9.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb10.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                            Limb9.GetComponent<CirculationBehaviour>(),
               };
                        Limb10.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>()
                        {
                            Limb9.GetComponent<LimbBehaviour>(),
                        };
                        Limb10.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                            Limb9.GetComponent<SkinMaterialHandler>(),
               };
                        Limb10Joint.useLimits = true;
                        Limb11.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb11Joint = Limb11.GetComponent<LimbBehaviour>().Joint;
                        Limb11Joint.anchor = new Vector2(0.0005313158f, 0.1768366f);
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
                        Limb12.GetComponent<GoreStringBehaviour>().Other = Limb13.GetComponent<Rigidbody2D>();
                        var Limb12Joint = Limb12.GetComponent<LimbBehaviour>().Joint;
                        Limb12Joint.anchor = new Vector2(-0.08454478f, 0.2678832f);
                        Limb12Joint.autoConfigureConnectedAnchor = true; Limb12Joint.connectedBody = Limb13.GetComponent<Rigidbody2D>();
                        var lim12 = Limb12Joint.limits;
                        lim12.min = -117.585f;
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
                        Limb13.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb13Joint = Limb13.GetComponent<LimbBehaviour>().Joint;
                        Limb13Joint.anchor = new Vector2(-0.008434534f, 0.1647545f);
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
                        Limb14.GetComponent<GoreStringBehaviour>().Other = Limb11.GetComponent<Rigidbody2D>();
                        var Limb14Joint = Limb14.GetComponent<LimbBehaviour>().Joint;
                        Limb14Joint.anchor = new Vector2(-0.0892911f, 0.2369589f);
                        Limb14Joint.autoConfigureConnectedAnchor = true; Limb14Joint.connectedBody = Limb11.GetComponent<Rigidbody2D>();
                        var lim14 = Limb14Joint.limits;
                        lim14.min = -113.6295f;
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
                        Limb15.GetComponent<LimbBehaviour>().Joint = Limb15.AddComponent<HingeJoint2D>();
                        Limb15.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb15.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb15Joint = Limb15.GetComponent<LimbBehaviour>().Joint;
                        Limb15Joint.anchor = new Vector2(-0.1367124f, 0.01237094f);
                        Limb15Joint.autoConfigureConnectedAnchor = true; Limb15Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim15 = Limb15Joint.limits;
                        lim15.min = -19.70796f;
                        lim15.max = 90f;
                        Limb15Joint.limits = lim15;
                        Limb15.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb15.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb15.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb15.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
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
                            if (limb != null && !limb.PhysicalBehaviour.isDisintegrated && limb.HasJoint)
                            {
                                person.LinkedPoses[PoseState.Rest].Angles.Add(new RagdollPose.LimbPose(limb, limb.Joint.jointAngle + (limb.transform.eulerAngles.z - limb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)));
                            }
                        }
                        person.LinkedPoses[PoseState.Rest].ConstructDictionary();

                        person.LinkedPoses[PoseState.Protective].Angles = new List<RagdollPose.LimbPose>();
                        foreach (var limb in person.Limbs)
                        {
                            limb.BreakingThreshold = Mathf.Infinity;
                            limb.ImpactDamageMultiplier = 0.01f;
                            limb.GetComponent<Rigidbody2D>().mass += 1.3f;
                            limb.BaseStrength += 10;
                            
                            if (limb.name.Contains("Arm"))
                            {
                                limb.BaseStrength = 6;
                                limb.GetComponent<Rigidbody2D>().mass -= 1;

                            }
                            limb.ShotDamageMultiplier = 0.01f;
                            if (limb.name.Contains("Head"))
                            {
                                limb.ShotDamageMultiplier = 0;
                                limb.ImmuneToDamage = true;
                            }
                            limb.CirculationBehaviour.ImmuneToDamage = true;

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

        }
    }

    public class Crusher : MonoBehaviour
    {
        public bool CrushHumans = false;

        public void Start()
        {
            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if(limb.GetComponent<Rigidbody2D>().mass < 1)
                    limb.GetComponent<Rigidbody2D>().mass += 1f;
            }
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.relativeVelocity.magnitude > 2)
            {
                if (col.gameObject.TryGetComponent<DestroyableBehaviour>(out var des))
                {
                    des.Break();
                }

                if (CrushHumans == true)
                {
                    if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                            limb.Crush();
                    }
                }
                else if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    limb.BreakingThreshold = 0;
                }
            }
        }
    }

    public class RegenBehaviour : MonoBehaviour
    {

        public bool onCooldown = false;
        public PersonBehaviour person;



        public void FixedUpdate()
        {
            if (!onCooldown && person.IsAlive())
            {
                foreach (var limb in person.Limbs)
                {
                    limb.LungsPunctured = false;
                    limb.Person.Heartbeat = 100;
                    limb.CirculationBehaviour.BleedingRate *= 0.9f;
                    limb.Health = Mathf.Lerp(limb.Health, limb.InitialHealth, 0.0005f);
                    float factor = Mathf.Pow(0.5f, Time.deltaTime);
                    limb.HealBone();
                    limb.Numbness = 0f;
                    person.Consciousness = 1;
                    person.OxygenLevel = 1;
                    limb.PhysicalBehaviour.BurnProgress -= Time.deltaTime * 0.16f;
                    limb.SkinMaterialHandler.AcidProgress -= Time.deltaTime * 0.8f;
                    limb.SkinMaterialHandler.RottenProgress -= Time.deltaTime * 0.8f;
                    for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                    {
                        limb.SkinMaterialHandler.damagePoints[i].z *= factor;
                    }

                    limb.SkinMaterialHandler.Sync();
                }
                StartCoroutine(CoolingDown(0.01f));
            }
        }

        public IEnumerator CoolingDown(float time)
        {
            onCooldown = true;
            yield return new WaitForSeconds(time);
            onCooldown = false;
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
