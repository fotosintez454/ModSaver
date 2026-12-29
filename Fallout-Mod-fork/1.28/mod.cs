using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI.Extensions;

namespace Mod
{
    public class Mod : MonoBehaviour
    {
        public static AudioClip PAOpen = ModAPI.LoadSound("PAOpen.wav");

        public static AudioClip PAClose = ModAPI.LoadSound("PAClose.wav");

        public static AudioClip NateAudio = ModAPI.LoadSound("WarDoesntChange.wav");

        public static AudioClip SmoothSkin = ModAPI.LoadSound("OhWellWouldYouLookAtThat.wav");

        public static AudioClip ToolboxOpenClose = ModAPI.LoadSound("ToolboxOpenClose.wav");

        public static AudioClip Fist = ModAPI.LoadSound("PowerFist.wav");

        public static AudioClip FistOn = ModAPI.LoadSound("PowerFistOn.wav");

        public static Sprite Core = ModAPI.LoadSprite("CoreInserted.png");

        public static Sprite Toolbox = ModAPI.LoadSprite("Toolbox.png");
        public static Sprite ToolboxOpened = ModAPI.LoadSprite("ToolboxOpen.png");

        public static Sprite Wrench = ModAPI.LoadSprite("Wrench.png");

        public static Sprite Minigun = ModAPI.LoadSprite("LightMachineGun.png");

        public static Sprite Pipboy = ModAPI.LoadSprite("Pipboy.png");

        public static Sprite Ghoul = ModAPI.LoadSprite("Ghoul.png");

        public static Sprite PFist = ModAPI.LoadSprite("PowerFist.png");

        public static void Main()
        {
            ModAPI.RegisterCategory("Fallout", "War doesn't change.", ModAPI.LoadSprite("icon.png"));
            Destroy(ModAPI.FindSpawnable("9mm Pistol").Prefab.transform.GetChild(0).gameObject.GetComponent<RemoveWhenModded>());
            ModAPI.FindSpawnable("Atom Bomb").Prefab.gameObject.AddComponent<NukeGhoulifier>().spritesToMerge[1] = Mod.Ghoul; 
            ModAPI.FindSpawnable("Fusion Bomb").Prefab.gameObject.AddComponent<NukeGhoulifier>().spritesToMerge[1] = Mod.Ghoul; 

            ModAPI.RegisterLiquid(PowerArmorLiquid.ID, new PowerArmorLiquid());

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "Weathered T-60 Power Armor",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "A basic boring old power armor that has been aged in the wasteland.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("WT-60T.png"),
                    AfterSpawn = (Instance) =>
                    {
                        AudioClip[] HardImpacts = {
                            ModAPI.LoadSound("Hit1.wav"),
                            ModAPI.LoadSound("Hit2.wav"),
                            ModAPI.LoadSound("Hit3.wav"),
                            ModAPI.LoadSound("Hit4.wav"),
                            ModAPI.LoadSound("Hit5.wav"),
                            ModAPI.LoadSound("Hit6.wav"),
                            ModAPI.LoadSound("Hit7.wav"),
                            ModAPI.LoadSound("Hit8.wav")
                        };

                        AudioClip[] impacts = {
                            ModAPI.LoadSound("SmallHit1.wav"),
                            ModAPI.LoadSound("SmallHit2.wav"),
                            ModAPI.LoadSound("SmallHit3.wav"),
                            ModAPI.LoadSound("SmallHit4.wav"),
                            ModAPI.LoadSound("SmallHit5.wav"),
                            ModAPI.LoadSound("SmallHit6.wav"),
                            ModAPI.LoadSound("SmallHit7.wav"),
                            ModAPI.LoadSound("SmallHit8.wav")
                        };

                        var newProps = Instantiate(ModAPI.FindPhysicalProperties("AndroidArmour"));

                        newProps.SoftImpact = impacts;
                        newProps.HardImpact = HardImpacts;

                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            var srend = limb.GetComponent<SpriteRenderer>();
                            if (limb.name.Contains("Head"))
                            {
                                srend.sprite = ModAPI.LoadSprite("HeadSkin.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("HeadSkin5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("HeadSkin6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("HeadSkin7.png").texture);

                            }
                            else if (limb.name.Contains("UpperBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperTorso.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperTorso7.png").texture);
                            }
                            else if (limb.name.Contains("MiddleBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("MiddleTorso.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("MiddleTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("MiddleTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("MiddleTorso7.png").texture);
                            }
                            else if (limb.name.Contains("LowerBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerTorso.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerTorso7.png").texture);
                            }
                            else if (limb.name.Contains("UpperArm"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperArm.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperArm5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperArm6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperArm7.png").texture);
                            }
                            else if (limb.name.Contains("UpperLeg"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperLeg.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperLeg5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperLeg6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperLeg7.png").texture);
                            }
                            else if (limb.name.Contains("LowerArm"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerArm.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerArm5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerArm6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerArm7.png").texture);
                            }
                            else if (limb.name.Contains("LowerLeg"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerLeg.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerLeg5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerLeg6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerLeg7.png").texture);
                            }
                            else if (limb.name.Contains("Foot"))
                            {
                                srend.sprite = ModAPI.LoadSprite("Foot.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Foot5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Foot6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Foot7.png").texture);
                            }

                            limb.PhysicalBehaviour.TrueInitialMass = 1f;
                            float[] Modifiers = {
                            9
                            };
                            limb.StrengthMultipliers = Modifiers;
                            limb.BaseStrength = 10;
                            limb.FakeUprightForce = 0.007f;
                            limb.PhysicalBehaviour.Properties = newProps;
                            limb.RegenerationSpeed *= 5;
                            limb.BreakingThreshold = 600;
                        }
                        Instance.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<PowerArmor>();
                        var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");
                        foreach (var status in limbStatusObjects)
                        {
                            foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                            {
                                if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                                {
                                    status.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("HealthBar.png");
                                    status.gameObject.GetComponent<LimbStatusBehaviour>().BarSprite = ModAPI.LoadSprite("HealthBar.png");
                                    status.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color32(0, 38, 77, 255);
                                    status.gameObject.GetComponent<LimbStatusBehaviour>().DeadSprite = ModAPI.LoadSprite("Dead.png");
                                }
                            }
                        }
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "T-60 Power Armor",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "A shiney new power armor.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("T-60T.png"),
                    AfterSpawn = (Instance) =>
                    {
                        AudioClip[] HardImpacts = {
                            ModAPI.LoadSound("Hit1.wav"),
                            ModAPI.LoadSound("Hit2.wav"),
                            ModAPI.LoadSound("Hit3.wav"),
                            ModAPI.LoadSound("Hit4.wav"),
                            ModAPI.LoadSound("Hit5.wav"),
                            ModAPI.LoadSound("Hit6.wav"),
                            ModAPI.LoadSound("Hit7.wav"),
                            ModAPI.LoadSound("Hit8.wav")
                        };

                        AudioClip[] impacts = {
                            ModAPI.LoadSound("SmallHit1.wav"),
                            ModAPI.LoadSound("SmallHit2.wav"),
                            ModAPI.LoadSound("SmallHit3.wav"),
                            ModAPI.LoadSound("SmallHit4.wav"),
                            ModAPI.LoadSound("SmallHit5.wav"),
                            ModAPI.LoadSound("SmallHit6.wav"),
                            ModAPI.LoadSound("SmallHit7.wav"),
                            ModAPI.LoadSound("SmallHit8.wav")
                        };

                        var newProps = Instantiate(ModAPI.FindPhysicalProperties("AndroidArmour"));

                        newProps.SoftImpact = impacts;
                        newProps.HardImpact = HardImpacts;

                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            var srend = limb.GetComponent<SpriteRenderer>();
                            if (limb.name.Contains("Head"))
                            {
                                srend.sprite = ModAPI.LoadSprite("HeadSkin2.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("HeadSkin5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("HeadSkin6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("HeadSkin7.png").texture);
                            }
                            else if (limb.name.Contains("UpperBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperTorso2.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperTorso7.png").texture);
                            }
                            else if (limb.name.Contains("MiddleBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("MiddleTorso2.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("MiddleTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("MiddleTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("MiddleTorso7.png").texture);
                            }
                            else if (limb.name.Contains("LowerBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerTorso2.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerTorso7.png").texture);
                            }
                            else if (limb.name.Contains("UpperArm"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperArm2.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperArm5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperArm6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperArm7.png").texture);
                            }
                            else if (limb.name.Contains("UpperLeg"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperLeg2.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperLeg5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperLeg6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperLeg7.png").texture);
                            }
                            else if (limb.name.Contains("LowerArm"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerArm2.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerArm5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerArm6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerArm7.png").texture);
                            }
                            else if (limb.name.Contains("LowerLeg"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerLeg2.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerLeg5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerLeg6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerLeg7.png").texture);
                            }
                            else if (limb.name.Contains("Foot"))
                            {
                                srend.sprite = ModAPI.LoadSprite("Foot2.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Foot5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Foot6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Foot7.png").texture);
                            }
                            limb.PhysicalBehaviour.TrueInitialMass = 1f;
                            float[] Modifiers = {
                            9
                            };
                            limb.StrengthMultipliers = Modifiers;
                            limb.BaseStrength = 10;
                            limb.FakeUprightForce = 0.007f;
                            limb.PhysicalBehaviour.Properties = newProps;
                            limb.RegenerationSpeed *= 5;
                            limb.BreakingThreshold = 600;
                        }
                        Instance.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<PowerArmor>();
                        var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");
                        foreach (var status in limbStatusObjects)
                        {
                            foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                            {
                                if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                                {
                                    status.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("HealthBar.png");
                                    status.gameObject.GetComponent<LimbStatusBehaviour>().BarSprite = ModAPI.LoadSprite("HealthBar.png");
                                    status.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color32(0, 38, 77, 255);
                                    status.gameObject.GetComponent<LimbStatusBehaviour>().DeadSprite = ModAPI.LoadSprite("Dead.png");
                                }
                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "T-51 Nuka Cola Power Armor",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "This is the armor you wear to show your wealth.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("NT-51T.png"),
                    AfterSpawn = (Instance) =>
                    {
                        AudioClip[] HardImpacts = {
                            ModAPI.LoadSound("Hit1.wav"),
                            ModAPI.LoadSound("Hit2.wav"),
                            ModAPI.LoadSound("Hit3.wav"),
                            ModAPI.LoadSound("Hit4.wav"),
                            ModAPI.LoadSound("Hit5.wav"),
                            ModAPI.LoadSound("Hit6.wav"),
                            ModAPI.LoadSound("Hit7.wav"),
                            ModAPI.LoadSound("Hit8.wav")
                        };

                        AudioClip[] impacts = {
                            ModAPI.LoadSound("SmallHit1.wav"),
                            ModAPI.LoadSound("SmallHit2.wav"),
                            ModAPI.LoadSound("SmallHit3.wav"),
                            ModAPI.LoadSound("SmallHit4.wav"),
                            ModAPI.LoadSound("SmallHit5.wav"),
                            ModAPI.LoadSound("SmallHit6.wav"),
                            ModAPI.LoadSound("SmallHit7.wav"),
                            ModAPI.LoadSound("SmallHit8.wav")
                        };

                        var newProps = Instantiate(ModAPI.FindPhysicalProperties("AndroidArmour"));

                        newProps.SoftImpact = impacts;
                        newProps.HardImpact = HardImpacts;

                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            var srend = limb.GetComponent<SpriteRenderer>();
                            if (limb.name.Contains("Head"))
                            {
                                srend.sprite = ModAPI.LoadSprite("HeadSkin3.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("HeadSkin5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("HeadSkin6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("HeadSkin7.png").texture);
                            }
                            else if (limb.name.Contains("UpperBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperTorso3.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperTorso7.png").texture);
                            }
                            else if (limb.name.Contains("MiddleBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("MiddleTorso3.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("MiddleTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("MiddleTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("MiddleTorso7.png").texture);
                            }
                            else if (limb.name.Contains("LowerBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerTorso3.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerTorso7.png").texture);
                            }
                            else if (limb.name.Contains("UpperArm"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperArm3.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperArm5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperArm6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperArm7.png").texture);
                            }
                            else if (limb.name.Contains("UpperLeg"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperLeg3.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperLeg5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperLeg6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperLeg7.png").texture);
                            }
                            else if (limb.name.Contains("LowerArm"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerArm3.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerArm5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerArm6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerArm7.png").texture);
                            }
                            else if (limb.name.Contains("LowerLeg"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerLeg3.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerLeg5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerLeg6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerLeg7.png").texture);
                            }
                            else if (limb.name.Contains("Foot"))
                            {
                                srend.sprite = ModAPI.LoadSprite("Foot3.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Foot5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Foot6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Foot7.png").texture);
                            }
                            limb.PhysicalBehaviour.TrueInitialMass = 1f;
                            float[] Modifiers = {
                            9
                            };
                            limb.StrengthMultipliers = Modifiers;
                            limb.BaseStrength = 10;
                            limb.FakeUprightForce = 0.007f;
                            limb.PhysicalBehaviour.Properties = newProps;
                            limb.RegenerationSpeed *= 5;
                            limb.BreakingThreshold = 600;
                        }
                        Instance.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<PowerArmor>();
                        var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");
                        foreach (var status in limbStatusObjects)
                        {
                            foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                            {
                                if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                                {
                                    status.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("HealthBar.png");
                                    status.gameObject.GetComponent<LimbStatusBehaviour>().BarSprite = ModAPI.LoadSprite("HealthBar.png");
                                    status.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color32(0, 38, 77, 255);
                                    status.gameObject.GetComponent<LimbStatusBehaviour>().DeadSprite = ModAPI.LoadSprite("Dead.png");
                                }
                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "T-51 Power Armor",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "An older model of power armor that has cosmetic differences from the T-60 Power Armor.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("T-51T.png"),
                    AfterSpawn = (Instance) =>
                    {
                        AudioClip[] HardImpacts = {
                                        ModAPI.LoadSound("Hit1.wav"),
                                        ModAPI.LoadSound("Hit2.wav"),
                                        ModAPI.LoadSound("Hit3.wav"),
                                        ModAPI.LoadSound("Hit4.wav"),
                                        ModAPI.LoadSound("Hit5.wav"),
                                        ModAPI.LoadSound("Hit6.wav"),
                                        ModAPI.LoadSound("Hit7.wav"),
                                        ModAPI.LoadSound("Hit8.wav")
                        };

                        AudioClip[] impacts = {
                                        ModAPI.LoadSound("SmallHit1.wav"),
                                        ModAPI.LoadSound("SmallHit2.wav"),
                                        ModAPI.LoadSound("SmallHit3.wav"),
                                        ModAPI.LoadSound("SmallHit4.wav"),
                                        ModAPI.LoadSound("SmallHit5.wav"),
                                        ModAPI.LoadSound("SmallHit6.wav"),
                                        ModAPI.LoadSound("SmallHit7.wav"),
                                        ModAPI.LoadSound("SmallHit8.wav")
                        };

                        var newProps = Instantiate(ModAPI.FindPhysicalProperties("AndroidArmour"));

                        newProps.SoftImpact = impacts;
                        newProps.HardImpact = HardImpacts;

                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            var srend = limb.GetComponent<SpriteRenderer>();
                            if (limb.name.Contains("Head"))
                            {
                                srend.sprite = ModAPI.LoadSprite("HeadSkin4.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("HeadSkin5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("HeadSkin6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("HeadSkin7.png").texture);
                            }
                            else if (limb.name.Contains("UpperBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperTorso4.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperTorso7.png").texture);
                            }
                            else if (limb.name.Contains("MiddleBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("MiddleTorso4.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("MiddleTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("MiddleTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("MiddleTorso7.png").texture);
                            }
                            else if (limb.name.Contains("LowerBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerTorso4.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerTorso7.png").texture);
                            }
                            else if (limb.name.Contains("UpperArm"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperArm4.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperArm5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperArm6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperArm7.png").texture);
                            }
                            else if (limb.name.Contains("UpperLeg"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperLeg4.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperLeg5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperLeg6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperLeg7.png").texture);
                            }
                            else if (limb.name.Contains("LowerArm"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerArm4.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerArm5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerArm6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerArm7.png").texture);
                            }
                            else if (limb.name.Contains("LowerLeg"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerLeg4.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerLeg5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerLeg6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerLeg7.png").texture);
                            }
                            else if (limb.name.Contains("Foot"))
                            {
                                srend.sprite = ModAPI.LoadSprite("Foot4.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Foot5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Foot6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Foot7.png").texture);
                            }
                            limb.PhysicalBehaviour.TrueInitialMass = 1f;
                            float[] Modifiers = {
                            9
                            };
                            limb.StrengthMultipliers = Modifiers;
                            limb.BaseStrength = 10;
                            limb.FakeUprightForce = 0.007f;
                            limb.PhysicalBehaviour.Properties = newProps;
                            limb.RegenerationSpeed *= 5;
                            limb.BreakingThreshold = 600;
                        }
                        Instance.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<PowerArmor>();
                        var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");
                        foreach (var status in limbStatusObjects)
                        {
                            foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                            {
                                if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                                {
                                    status.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("HealthBar.png");
                                    status.gameObject.GetComponent<LimbStatusBehaviour>().BarSprite = ModAPI.LoadSprite("HealthBar.png");
                                    status.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color32(0, 38, 77, 255);
                                    status.gameObject.GetComponent<LimbStatusBehaviour>().DeadSprite = ModAPI.LoadSprite("Dead.png");
                                }
                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "X-01 Power Armor",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "specially engineered and employed by remnants of the U.S. military after the Great War, and offers increased protection over the older, pre-war models.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("X-01T.png"),
                    AfterSpawn = (Instance) =>
                    {
                        AudioClip[] HardImpacts = {
                            ModAPI.LoadSound("Hit1.wav"),
                            ModAPI.LoadSound("Hit2.wav"),
                            ModAPI.LoadSound("Hit3.wav"),
                            ModAPI.LoadSound("Hit4.wav"),
                            ModAPI.LoadSound("Hit5.wav"),
                            ModAPI.LoadSound("Hit6.wav"),
                            ModAPI.LoadSound("Hit7.wav"),
                            ModAPI.LoadSound("Hit8.wav")
                        };

                        AudioClip[] impacts = {
                            ModAPI.LoadSound("SmallHit1.wav"),
                            ModAPI.LoadSound("SmallHit2.wav"),
                            ModAPI.LoadSound("SmallHit3.wav"),
                            ModAPI.LoadSound("SmallHit4.wav"),
                            ModAPI.LoadSound("SmallHit5.wav"),
                            ModAPI.LoadSound("SmallHit6.wav"),
                            ModAPI.LoadSound("SmallHit7.wav"),
                            ModAPI.LoadSound("SmallHit8.wav")
                        };

                        var newProps = Instantiate(ModAPI.FindPhysicalProperties("AndroidArmour"));

                        newProps.SoftImpact = impacts;
                        newProps.HardImpact = HardImpacts;

                        foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            var srend = limb.GetComponent<SpriteRenderer>();
                            if (limb.name.Contains("Head"))
                            {
                                srend.sprite = ModAPI.LoadSprite("HeadSkin8.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("HeadSkin5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("HeadSkin6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("HeadSkin7.png").texture);
                            }
                            else if (limb.name.Contains("UpperBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperTorso8.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperTorso7.png").texture);
                            }
                            else if (limb.name.Contains("MiddleBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("MiddleTorso8.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("MiddleTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("MiddleTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("MiddleTorso7.png").texture);
                            }
                            else if (limb.name.Contains("LowerBody"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerTorso8.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerTorso5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerTorso6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerTorso7.png").texture);
                            }
                            else if (limb.name.Contains("UpperArm"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperArm8.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperArm5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperArm6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperArm7.png").texture);
                            }
                            else if (limb.name.Contains("UpperLeg"))
                            {
                                srend.sprite = ModAPI.LoadSprite("UpperLeg8.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("UpperLeg5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("UpperLeg6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("UpperLeg7.png").texture);
                            }
                            else if (limb.name.Contains("LowerArm"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerArm8.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerArm5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerArm6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerArm7.png").texture);
                            }
                            else if (limb.name.Contains("LowerLeg"))
                            {
                                srend.sprite = ModAPI.LoadSprite("LowerLeg8.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("LowerLeg5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("LowerLeg6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("LowerLeg7.png").texture);
                            }
                            else if (limb.name.Contains("Foot"))
                            {
                                srend.sprite = ModAPI.LoadSprite("Foot8.png");
                                limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Foot5.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Foot6.png").texture);
                                limb.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Foot7.png").texture);
                            }
                            limb.PhysicalBehaviour.TrueInitialMass = 1f;
                            float[] Modifiers = {
                                        9
                            };
                            limb.StrengthMultipliers = Modifiers;
                            limb.BaseStrength = 10;
                            limb.FakeUprightForce = 0.007f;
                            limb.PhysicalBehaviour.Properties = newProps;
                            limb.RegenerationSpeed *= 5;
                            limb.BreakingThreshold = 600;
                        }
                        Instance.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<PowerArmor>();
                        var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");
                        foreach (var status in limbStatusObjects)
                        {
                            foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                            {
                                if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                                {
                                    status.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("HealthBar.png");
                                    status.gameObject.GetComponent<LimbStatusBehaviour>().BarSprite = ModAPI.LoadSprite("HealthBar.png");
                                    status.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color32(0, 38, 77, 255);
                                    status.gameObject.GetComponent<LimbStatusBehaviour>().DeadSprite = ModAPI.LoadSprite("Dead.png");
                                }
                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Fusion Core",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "An older model of power armor that has cosmetic differences from the T-60 Power Armor.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("FusionCoreT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("FusionCore.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Toolbox",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "When interacted with, the toolbox will open and a wrench will come out!",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("ToolboxT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Toolbox.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        AudioClip[] HardImpacts = {
                                        ModAPI.LoadSound("Tool1.wav"),
                                        ModAPI.LoadSound("Tool2.wav"),
                                        ModAPI.LoadSound("Tool3.wav"),
                                        ModAPI.LoadSound("Tool4.wav"),
                                        ModAPI.LoadSound("Tool5.wav"),
                                        ModAPI.LoadSound("Tool6.wav"),
                                        ModAPI.LoadSound("Tool7.wav")
                        };

                        AudioClip[] impacts = {
                                        ModAPI.LoadSound("Tool1.wav"),
                                        ModAPI.LoadSound("Tool2.wav"),
                                        ModAPI.LoadSound("Tool3.wav"),
                                        ModAPI.LoadSound("Tool4.wav"),
                                        ModAPI.LoadSound("Tool5.wav"),
                                        ModAPI.LoadSound("Tool6.wav"),
                                        ModAPI.LoadSound("Tool7.wav")
                        };

                        var newProps = Instantiate(ModAPI.FindPhysicalProperties("AndroidArmour"));

                        newProps.SoftImpact = impacts;
                        newProps.HardImpact = HardImpacts;

                        Instance.GetComponent<PhysicalBehaviour>().Properties = newProps;

                        Instance.AddComponent<Toolbox>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Insulator"),
                    NameOverride = "Vault Jumpsuit",
                    NameToOrderByOverride = "4",
                    DescriptionOverride = "The Jumpsuit worn by vault dwellers in vault 111.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("SuitT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("VaultSuit.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        var merger = Instance.gameObject.AddComponent<SpriteMerger>();
                        merger.spritesToMerge[1] = ModAPI.LoadSprite("Suit.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Insulator"),
                    NameOverride = "Raider Outfit",
                    NameToOrderByOverride = "4",
                    DescriptionOverride = "The outfit worn by many people in the wasteland!",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("RaiderT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("RaiderC.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        var merger = Instance.gameObject.AddComponent<SpriteMerger>();
                        merger.spritesToMerge[1] = ModAPI.LoadSprite("Raider.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Red Barrel"),
                    NameOverride = "Radiated Barrel",
                    NameToOrderByOverride = "4",
                    DescriptionOverride = "If smashed hard enough it will turn anyone into a ghoul!",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("RadTankT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("RadTank.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        var merger = Instance.gameObject.AddComponent <Ghoulifier>();
                        merger.spritesToMerge[1] = Mod.Ghoul;
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Pipboy",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "A working Pipboy that allows people to wear and use certain aspects of the pipboy!",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("PipboyT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("PipboyC.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        Instance.AddComponent<Pipboy>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Power Fist",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "A power fist is a type of glove or armored gauntlet, with a powered ram or similar device which improves the impact of the wielder's.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("PowerFistT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("PowerFist.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        Instance.AddComponent<PowerFister>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("9mm Pistol"),
                    NameOverride = "10mm Pistol",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "The classic 10 10mm Pistol from fallout!!!",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("PistolT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Pistol.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        Destroy(Instance.transform.FindChild("Slide").gameObject.GetComponent<RemoveWhenModded>());
                        Instance.transform.FindChild("Slide").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("PistolThing.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Grenade Launcher"),
                    NameOverride = "Fat Man",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "a man-portable, shoulder-fired catapult weapon system that launches tactical nuclear weaponry, called the 'mini nuke'",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("FatmanT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Fatman.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        var gloog = Instantiate(Instance.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab);
                        gloog.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("LittleNuke.png");
                        gloog.GetComponent<ExplosiveBehaviour>().BigExplosion = true;
                        gloog.GetComponent<ExplosiveBehaviour>().SetRange(30);
                        gloog.AddComponent<TinyNuke>();
                        gloog.name = "MiniNuke";
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab = Instantiate(gloog);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Nate Sombra",
                    NameToOrderByOverride = "5",
                    DescriptionOverride = "The Soul Survivor of Vault 111, and the main protagonist of Fallout 4.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("NateT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Nate.png");
                        person.SetBodyTextures(skin);

                        person.Limbs[0].gameObject.AddComponent<NoiseOnPress>().Sound = Mod.NateAudio;
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Ghoul",
                    NameToOrderByOverride = "5",
                    DescriptionOverride = "A human who survived extreme radiation who turned into a ghoul.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("GhoulT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("GhoulSkin.png");
                        person.SetBodyTextures(skin);

                        person.Limbs[0].gameObject.AddComponent<NoiseOnPress>().Sound = Mod.SmoothSkin;
                        foreach (var limb in person.Limbs)
                        {
                            limb.RegenerationSpeed *= 5;
                            limb.BreakingThreshold = 600;
                            limb.Vitality = 20;
                        }
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Acid Syringe"),
                    NameOverride = "Power Armor Syringe",
                    DescriptionOverride = "Gives the user the ability to be a suit of power armor!",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("SyringeT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        UnityEngine.Object.Destroy(Instance.GetComponent<SyringeBehaviour>());

                        Instance.GetOrAddComponent<PowerArmorSyringe>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Light Machine Gun"),
                    NameOverride = "Fallout Light Machine Gun",
                    DescriptionOverride = "A fully automatic machinegun chambered for 5.56mm rounds with a rapid rate of fire and a high magazine size and a favorite of heavy combat units pre-War.",
                    CategoryOverride = ModAPI.FindCategory("Fallout"),
                    ThumbnailOverride = ModAPI.LoadSprite("MachineGunT.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = Mod.Minigun;
                        Instance.GetComponent<PhysicalBehaviour>().RefreshOutline();
                        Instance.transform.FindChild("belt").gameObject.SetActive(false);
                        Instance.transform.FindChild("oscillator").gameObject.SetActive(false);
                        Instance.transform.FindChild("Heat glow").gameObject.SetActive(false);
                    }
                }
            );

        }
    }

    public class PowerArmorSyringe : SyringeBehaviour
    {
        public override string GetLiquidID() => PowerArmorLiquid.ID;
    }

    public class PowerArmorLiquid : Liquid
    {
        public const string ID = "Power Armor Poison";

        public override string GetDisplayName() => "Power Armor Poison";

        public PowerArmorLiquid()
        {
            Color = new UnityEngine.Color32(150, 150, 150, 255);

        }

        public override void OnEnterContainer(BloodContainer container)
        {

        }

        public override void OnEnterLimb(LimbBehaviour limb)
        {
            if (!limb.Person.Limbs[2].GetComponent<PowerArmor>())
            {

                limb.Person.Limbs[2].gameObject.AddComponent<PowerArmor>();
                var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");
                foreach (var status in limbStatusObjects)
                {
                    foreach (var limbb in limb.Person.Limbs)
                    {
                        limbb.RegenerationSpeed *= 5;
                        limbb.BreakingThreshold = 600;
                        if (status.GetComponent<LimbStatusBehaviour>().limb == limbb)
                        {
                            status.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("HealthBar.png");
                            status.gameObject.GetComponent<LimbStatusBehaviour>().BarSprite = ModAPI.LoadSprite("HealthBar.png");
                            status.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color32(0, 38, 77, 255);
                            status.gameObject.GetComponent<LimbStatusBehaviour>().DeadSprite = ModAPI.LoadSprite("Dead.png");
                        }
                    }
                }
            }
        }
        


        public override void OnUpdate(BloodContainer c)
        {
            base.OnUpdate(c);
            if (c is CirculationBehaviour circ)
            {
                var limb = circ.Limb;

                limb.CirculationBehaviour.HealBleeding();
            }
        }

        public override void OnExitContainer(BloodContainer container)
        {

        }

    }

    public class TinyNuke : MonoBehaviour
    {
        void Update()
        {
            if (gameObject.name != "MiniNuke(Clone)" && gameObject.name != "MiniNuke")
            {
                GetComponent<ExplosiveBehaviour>().enabled = true;
                GetComponent<Rigidbody2D>().simulated = true;
                GetComponent<Collider2D>().enabled = true;
                GetComponent<PhysicalBehaviour>().enabled = true;
                Destroy(this.GetComponent<TinyNuke>());
                
            }else
            {
                GetComponent<Rigidbody2D>().simulated = false;
                GetComponent<ExplosiveBehaviour>().enabled = false;
                GetComponent<Collider2D>().enabled = false;
                GetComponent<PhysicalBehaviour>().Deletable = false;
                transform.position = new Vector3(-999999, -999999, -999999);
            }

        }
    }

    public class PowerFister : MonoBehaviour
    {
        public GameObject sound;

        void Start()
        {
            sound = new GameObject();
            sound.name = ("SFX");
            sound.transform.position = transform.position;
            sound.transform.parent = transform;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = true;
            sound.GetComponent<AudioSource>().loop = false;
            sound.GetComponent<AudioSource>().volume = 1f;
            sound.GetComponent<AudioSource>().clip = Mod.FistOn;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.GetComponent<LimbBehaviour>())
            {
                if (collision.gameObject.name.Contains("LowerArm"))
                {
                    if (!collision.gameObject.GetComponent<HeldPipboy>() && !collision.gameObject.GetComponent<PowerFist>())
                    {
                        var floog = new GameObject("PowerFist");
                        floog.AddComponent<SpriteRenderer>().sprite = Mod.PFist;
                        floog.GetComponent<SpriteRenderer>().sortingLayerName = collision.gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                        floog.GetComponent<SpriteRenderer>().sortingOrder = collision.gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        floog.transform.parent = collision.transform;
                        floog.transform.localPosition = Vector3.zero;
                        floog.transform.localRotation = Quaternion.identity;
                        floog.transform.localScale = Vector3.one;
                        collision.gameObject.AddComponent<PowerFist>();
                        sound.transform.parent = null;
                        sound.GetComponent<AudioSource>().Play();
                        Destroy(gameObject);
                    }
                }
            }
        }
    }
    [SkipSerialisation]
    public class PowerFist : MonoBehaviour
    {
        int multiplier = 5;
        public GameObject sound;

        void Start()
        {
            sound = new GameObject();
            sound.name = ("SFX");
            sound.transform.position = transform.position;
            sound.transform.parent = transform;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = true;
            sound.GetComponent<AudioSource>().loop = false;
            sound.GetComponent<AudioSource>().volume = 1f;
            sound.GetComponent<AudioSource>().clip = Mod.Fist;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();


            ContextMenuButton RemoveThing = new ContextMenuButton("Remove Power Fist", "Remove Power Fist", "Remove Power Fist", new UnityAction[1]
            {
                            (UnityAction)
                            (() =>
                                {
                                    
                                    foreach(var button in GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons)
                                    {
                                        if(button.Identity == "Remove Power Fist")
                                        {
                                            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Remove(button);
                                        }
                                    }
                                    gameObject.GetComponent<PowerFist>().enabled = false;
                                    Destroy(transform.FindChild("PowerFist").gameObject);
                                    GameObject.Destroy(gameObject.GetComponent<PowerFist>());
                                }
                            )
            });

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemoveThing);
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            Vector2 relativeVelocity = collision.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * multiplier;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 6)
            {
                Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - collision.rigidbody.position).normalized;

                float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                if (dotProduct > 0)
                {
                    collision.gameObject.GetComponent<Rigidbody2D>().velocity = -relativeVelocity.normalized * impactStrength;
                    sound.GetComponent<AudioSource>().Play();
                    CameraShakeBehaviour.main.Shake(5, base.transform.position);
                }
                
            }

        }
    }

    public class Pipboy : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.GetComponent<LimbBehaviour>() && col.gameObject.name.Contains("LowerArm") && !col.gameObject.GetComponent<HeldPipboy>() && !col.gameObject.GetComponent<PowerFist>())
            {
                var armpipboy = new GameObject("Pipboy");
                armpipboy.transform.parent = col.transform;
                armpipboy.transform.localPosition = Vector3.zero;
                armpipboy.transform.localRotation = Quaternion.identity;
                armpipboy.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Pipboy;
                armpipboy.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = col.gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                armpipboy.gameObject.GetComponent<SpriteRenderer>().sortingOrder = col.gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
                col.gameObject.AddComponent<HeldPipboy>().armpipboy = armpipboy;
                Destroy(gameObject);
            }
        }
    }

    public class NukeGhoulifierGiver : MonoBehaviour
    {
        public void FixedUpdate()
        {
            foreach (var bomb in GameObject.FindObjectsOfType<AtomBombBehaviour>())
            {
                if (!bomb.GetComponent<NukeGhoulifier>())
                {
                    bomb.gameObject.AddComponent<NukeGhoulifier>().spritesToMerge[1] = Mod.Ghoul;
                }
            }
        }
    }

    [SkipSerialisation]
    public class HeldPipboy : MonoBehaviour
    {
        public GameObject armpipboy;
        public bool healing = false;
        public bool invincible = false;

        public void Start()
        {
            ContextMenuButton healPerson = new ContextMenuButton("Heal", "Heal", "Heal", new UnityAction[1]
            {
                            (UnityAction)
                            (() =>
                                {
                                    foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                                    {
                                        limb.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.01f);
                                    }
                                }
                            )
            });

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(healPerson);

            ContextMenuButton AddStrength = new ContextMenuButton("Add Strength", "Add Strength", "Adds strength to the human", new UnityAction[1]
{
                            (UnityAction)
                            (() =>
                                {
                                    foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                                    {
                                        limb.BaseStrength += 0.5f;
                                    }
                                }
                            )
});

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(AddStrength);

            ContextMenuButton AddMass = new ContextMenuButton("Add Mass", "Add Mass", "Adds mass to the human", new UnityAction[1]
{
                            (UnityAction)
                            (() =>
                                {
                                    foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                                    {
                                        limb.PhysicalBehaviour.rigidbody.mass += 1f;
                                    }
                                }
                            )
});

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(AddMass);

            ContextMenuButton RemoveMass = new ContextMenuButton("Remove Mass", "Remove Mass", "Removes Mass to the human", new UnityAction[1]
{
                            (UnityAction)
                            (() =>
                                {
                                    foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                                    {
                                        limb.PhysicalBehaviour.rigidbody.mass -= 1f;
                                    }
                                }
                            )
});

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemoveMass);

            ContextMenuButton RemoveStrength = new ContextMenuButton("Remove Strength", "Remove Strength", "Removes strength to the human", new UnityAction[1]
{
                            (UnityAction)
                            (() =>
                                {
                                    foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                                    {
                                        limb.BaseStrength -= 0.5f;
                                    }
                                }
                            )
});

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemoveStrength);

            ContextMenuButton Invincible = new ContextMenuButton("Toggle Invincibility", "Toggle Invincibility", "Makes the user invincible (cannot remove limbs, if limb crushing is on the user cannot have any damage whatsoever, revives after entity is completely dead)", new UnityAction[1]
                        {
                            (UnityAction)
                            (() =>
                                {
                                    if(!invincible)
                                    {
                                        invincible = true;
                                        foreach(var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                                        {
                                            if(limb.Joint != null)
                                            {
                                                Debug.Log("limb should be invincible!");
                                                limb.Joint.breakForce = Mathf.Infinity;
                                                limb.Joint.breakTorque = Mathf.Infinity;
                                            }
                                            limb.BreakingThreshold = Mathf.Infinity;
                                            limb.ImmuneToDamage = true;
                                            
                                    }
                                }else
                                    {
                                        invincible = false;
                                        foreach(var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                                        {
                                            if(limb.Joint!=null)
                                            {
                                                limb.Joint.breakForce = 2090;
                                                limb.Joint.breakTorque = 4181716;
                                            }
                                            limb.BreakingThreshold = 400;
                                            limb.ImmuneToDamage = false;
                                        }
                                    }
                                }
                            )
                        });

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(Invincible);

            ContextMenuButton RemoveThing = new ContextMenuButton("Remove Pipboy", "Remove Pipboy", "Remove Pipboy", new UnityAction[1]
{
                            (UnityAction)
                            (() =>
                                {
                                    
                                    foreach(var button in GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons)
                                    {
                                        if(button.Identity == "Toggle Invincibility")
                                        {
                                            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Remove(button);
                                        }
                                        else if(button.Identity == "Remove Strength")
                                        {
                                            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Remove(button);
                                        }
                                        else if(button.Identity == "Remove Mass")
                                        {
                                            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Remove(button);
                                        }
                                        else if(button.Identity == "Add Strength")
                                        {
                                            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Remove(button);
                                        }
                                        else if(button.Identity == "Add Mass")
                                        {
                                            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Remove(button);
                                        }
                                        else if(button.Identity == "Remove Pipboy")
                                        {
                                            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Remove(button);
                                        }
                                    }
                                    Destroy(transform.FindChild("Pipboy").gameObject);
                                    gameObject.GetComponent<HeldPipboy>().enabled = false;
                                    Destroy(gameObject.GetComponent<HeldPipboy>());
                                }
                            )
});

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemoveThing);
        }

        public void Destroy()
        {
            Destroy(armpipboy);
            Destroy(gameObject.GetComponent<HeldPipboy>());
        }

        public void Update()
        {
            if (invincible && !gameObject.GetComponent<LimbBehaviour>().Person.IsAlive())
            {
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    limb.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.01f);
                }
            }
        }

    }

    public class NoiseOnPress : MonoBehaviour, Messages.IUse
    {
        public AudioClip Sound;
        private GameObject sound;

        public void Use(ActivationPropagation activation)
        {
            sound.GetComponent<AudioSource>().clip = Sound;
            sound.GetComponent<AudioSource>().Play();
        }

        void Start()
        {
            sound = new GameObject();
            sound.name = ("SFX");
            sound.transform.position = transform.position;
            sound.transform.parent = transform;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = true;
            sound.GetComponent<AudioSource>().loop = false;
            sound.GetComponent<AudioSource>().volume = 1f;
            sound.GetComponent<AudioSource>().clip = Sound;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
        }
    }

    public class Toolbox : MonoBehaviour, Messages.IUse
    {
        public bool Opened = false;

        GameObject Tool;

        GameObject Weapon;

        public void Use(ActivationPropagation activation)
        {

            if (Opened)
            {
                Destroy(Tool);
                Destroy(Weapon);
                StartCoroutine(PlaySound(Mod.ToolboxOpenClose));
                gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Toolbox;
                gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();
                Opened = false;
            }else
            {
                CreateStuff();
                StartCoroutine(PlaySound(Mod.ToolboxOpenClose));
                gameObject.GetComponent<SpriteRenderer>().sprite = Mod.ToolboxOpened;
                gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();
                Opened = true;
            }

        }

        public void CreateStuff()
        {
            Tool = Instantiate(ModAPI.FindSpawnable("Wrench").Prefab);
            Tool.GetComponent<SpriteRenderer>().sprite = Mod.Wrench;
            Tool.GetComponent<PhysicalBehaviour>().RefreshOutline();
            Tool.FixColliders();
            Tool.GetComponent<WrenchBehaviour>().HealingPower = 3;
            Tool.GetComponent<WrenchBehaviour>().DamagePointHealingPower = 3;
            Tool.GetComponent<WrenchBehaviour>().BulletHoleHealingPower = 3;
            Tool.GetComponent<WrenchBehaviour>().BurnProgressHealingPower = 3;

            Tool.transform.position = transform.position;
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

    public class PowerArmor : MonoBehaviour, Messages.IUse
    {

        public PersonBehaviour Human;
        bool Powered = false;
        bool SomeoneIsInside = false;
        GameObject CoreShower = null;
        JointMotor2D LockJoint;
        JointMotor2D LockJoint2;

        public void Start()
        {
            Update();
            LockJoint = new JointMotor2D { maxMotorTorque = 100000 };
            LockJoint2 = new JointMotor2D { maxMotorTorque = 0 };

            CoreShower = new GameObject("Core");

            CoreShower.transform.parent = transform;
            CoreShower.transform.localRotation = Quaternion.identity;
            CoreShower.transform.localPosition = Vector3.zero;
            CoreShower.transform.localScale = Vector3.one;

            CoreShower.AddComponent<SpriteRenderer>().sprite = null;

            ContextMenuButton RemovePerson = new ContextMenuButton("Exit Suit", "Exit Suit", "Exit Suit", new UnityAction[1]
                        {
                            (UnityAction)
                            (() =>
                                {
                                    gameObject.GetComponent<LimbBehaviour>().Person.Limbs[2].GetComponent<PowerArmor>().ExitSuit();
                                }
                            )
                        });

            foreach(var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

        public void Update()
        {
            if (SomeoneIsInside && Human == null)
            {
                SomeoneIsInside = false;
            }

            if (!Powered)
            {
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
            else if (SomeoneIsInside)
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
            }
        }

        public void ExitSuit()
        {
            if (SomeoneIsInside)
            {
                Human.gameObject.SetActive(true);
                foreach (var limb in Human.Limbs)
                {
                    foreach (var limb2 in Human.Limbs)
                    {
                        Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), limb2.GetComponent<Collider2D>(), true);
                        StartCoroutine(PlaySound(Mod.PAOpen));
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
                Human = null;
                SomeoneIsInside = false;
            }
            else
            {
                DialogBoxManager.Notification("Nobody in Suit");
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
                        StartCoroutine(PlaySound(Mod.PAClose));
                        collision.gameObject.GetComponent<LimbBehaviour>().Person.gameObject.SetActive(false);
                        Human = collision.gameObject.GetComponent<LimbBehaviour>().Person;
                        SomeoneIsInside = true;
                        foreach (var limb in collision.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            if (limb.HasJoint)
                            {
                                limb.Joint.autoConfigureConnectedAnchor = false;
                            }
                        }
                    }
                }
            }

            if (collision.gameObject.name.Contains("Fusion Core") && collision.relativeVelocity.magnitude >= 3 && !Powered)
            {
                CoreShower.GetComponent<SpriteRenderer>().sprite = Mod.Core;
                Powered = true;
                Destroy(collision.gameObject);
            }

        }

        public void Use(ActivationPropagation activation)
        {
            if (Powered)
            {
                CoreShower.GetComponent<SpriteRenderer>().sprite = null;
                Powered = false;
                var person = GameObject.Instantiate(ModAPI.FindSpawnable("Fusion Core").Prefab);
                CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("Fusion Core"), person);
                person.transform.position = transform.position + new Vector3(-1f, 0, 0);
                person.name = "Fusion Core";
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

    [SkipSerialisation]
    public class ClothedChecker : MonoBehaviour
    {
        
    }

    [SkipSerialisation]
    public class NukeGhoulifier : MonoBehaviour, Messages.IUse
    {
        public Sprite[] spritesToMerge = { null, null };
        public SpriteRenderer finalSpriteRenderer = null;
        public bool usesCollisions = true;
        private Texture2D NewTex;
        public bool isDisableable = true;
        GameObject coll;
        public bool mergedOnce = false;

        public void Use(ActivationPropagation activation)
        {
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, 1800);
            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.gameObject.GetComponent<LimbBehaviour>())
                {
                    var limbBehaviour = hitCollider.gameObject.GetComponent<LimbBehaviour>();
                    int bog = Random.Range(0, 50);
                    if (!limbBehaviour.Person.GetComponent<ClothedChecker>() && bog == 9)
                    {
                        var firstLimbSprite = limbBehaviour.Person.Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite.rect;
                        if (firstLimbSprite.xMin != 0 && firstLimbSprite.yMin != 0 && firstLimbSprite.xMax != 0 && firstLimbSprite.yMax != 0)
                        {
                            limbBehaviour.Person.gameObject.AddComponent<ClothedChecker>();
                            var skinTexture = limbBehaviour.Person.Limbs[0].PhysicalBehaviour.spriteRenderer.sprite.texture as Texture2D;
                            var limb = limbBehaviour;
                            limb.RegenerationSpeed *= 5;
                            limb.BreakingThreshold = 600;
                            limb.Vitality = 20;
                            Texture2D convertedTexture = new Texture2D(skinTexture.width, skinTexture.height);

                            for (int x = 0; x < skinTexture.width; x++)
                            {
                                for (int y = 0; y < skinTexture.height; y++)
                                {
                                    convertedTexture.SetPixel(x, y, skinTexture.GetPixel(x, y));
                                }
                            }
                            convertedTexture.Apply();
                            Sprite newSprite = Sprite.Create(convertedTexture, new Rect(0, 0, convertedTexture.width, convertedTexture.height), Vector2.zero);
                            spritesToMerge[0] = newSprite;
                            coll = hitCollider.gameObject;
                            Merge();
                            var finalSprite = Sprite.Create(NewTex, new Rect(0, 0, NewTex.width, NewTex.height), new Vector2(0.5f, 0.5f));
                            finalSprite.name = "New Sprite";
                            finalSprite.texture.filterMode = FilterMode.Point;
                            Texture2D finalTexture = new Texture2D(finalSprite.texture.width, finalSprite.texture.height);
                            finalTexture.SetPixels(finalSprite.texture.GetPixels());
                            finalTexture.Apply();
                            finalTexture.filterMode = FilterMode.Point;
                            limbBehaviour.Person.SetBodyTextures(finalTexture);
                            Destroy(limbBehaviour.Person.GetComponent<ClothedChecker>());
                        }
                        else
                        {
                            limbBehaviour.Person.gameObject.AddComponent<ClothedChecker>();
                        }
                    }
                }
            }
            ModAPI.CreateParticleEffect("IonExplosion", transform.position);
            ExplosionCreator.Explode(transform.position, 5);
            GameObject.Destroy(gameObject);
        }

        public void GetSkin()
        {
            if (gameObject.GetComponent<PersonBehaviour>() && mergedOnce == false)
            {
                var skinTexture = gameObject.GetComponent<PersonBehaviour>().Limbs[0].PhysicalBehaviour.spriteRenderer.sprite.texture as Texture2D;

                Texture2D convertedTexture = new Texture2D(skinTexture.width, skinTexture.height);

                for (int x = 0; x < skinTexture.width; x++)
                {
                    for (int y = 0; y < skinTexture.height; y++)
                    {
                        convertedTexture.SetPixel(x, y, skinTexture.GetPixel(x, y));
                    }
                }
                convertedTexture.Apply();
                Sprite newSprite = Sprite.Create(convertedTexture, new Rect(0, 0, convertedTexture.width, convertedTexture.height), Vector2.zero);
                spritesToMerge[0] = newSprite;
                coll = gameObject;
                Merge();
                var finalSprite = Sprite.Create(NewTex, new Rect(0, 0, NewTex.width, NewTex.height), new Vector2(0.5f, 0.5f));
                finalSprite.name = "New Sprite";
                finalSprite.texture.filterMode = FilterMode.Point;
                Texture2D finalTexture = new Texture2D(finalSprite.texture.width, finalSprite.texture.height);
                finalTexture.SetPixels(finalSprite.texture.GetPixels());
                finalTexture.Apply();
                finalTexture.filterMode = FilterMode.Point;
                coll.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(finalTexture);
                mergedOnce = true;
            }
        }

        public void Merge()
        {
            Resources.UnloadUnusedAssets();
            var newTex = new Texture2D(18, 79);

            for (int x = 0; x < newTex.width; x++)
            {
                for (int y = 0; y < newTex.height; y++)
                {
                    newTex.SetPixel(x, y, new Color(1, 1, 1, 0));
                }
            }

            for (int i = 0; i < spritesToMerge.Length; i++)
            {
                var spriteTexture = spritesToMerge[i].texture;

                for (int x = 0; x < spriteTexture.width; x++)
                {
                    for (int y = 0; y < spriteTexture.height; y++)
                    {
                        var color = spriteTexture.GetPixel(x, y);
                        var existingColor = newTex.GetPixel(x, y);

                        float alpha = color.a + (1 - color.a) * existingColor.a;
                        Color blendedColor = Color.Lerp(existingColor, color, color.a / alpha);

                        newTex.SetPixel(x, y, blendedColor);
                    }
                }
            }

            newTex.Apply();
            NewTex = newTex;
        }
    }

    public class Ghoulifier : MonoBehaviour
    {
        public Sprite[] spritesToMerge = { null, null };
        public SpriteRenderer finalSpriteRenderer = null;
        public bool usesCollisions = true;
        private Texture2D NewTex;
        public bool isDisableable = true;
        GameObject coll;
        public bool mergedOnce = false;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (usesCollisions)
            {
                if (col.relativeVelocity.magnitude > 50)
                {
                    Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, 5);
                    foreach (var hitCollider in hitColliders)
                    {
                        if (hitCollider.gameObject.GetComponent<LimbBehaviour>())
                        {
                            var limbBehaviour = hitCollider.gameObject.GetComponent<LimbBehaviour>();
                            if (!limbBehaviour.Person.GetComponent<ClothedChecker>())
                            {
                                var firstLimbSprite = limbBehaviour.Person.Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite.rect;
                                if (firstLimbSprite.xMin != 0 && firstLimbSprite.yMin != 0 && firstLimbSprite.xMax != 0 && firstLimbSprite.yMax != 0)
                                {
                                    limbBehaviour.Person.gameObject.AddComponent<ClothedChecker>();
                                    var skinTexture = limbBehaviour.Person.Limbs[0].PhysicalBehaviour.spriteRenderer.sprite.texture as Texture2D;
                                    var limb = limbBehaviour;
                                    limb.RegenerationSpeed *= 5;
                                    limb.BreakingThreshold = 600;
                                    limb.Vitality = 20;
                                    Texture2D convertedTexture = new Texture2D(skinTexture.width, skinTexture.height);

                                    for (int x = 0; x < skinTexture.width; x++)
                                    {
                                        for (int y = 0; y < skinTexture.height; y++)
                                        {
                                            convertedTexture.SetPixel(x, y, skinTexture.GetPixel(x, y));
                                        }
                                    }
                                    convertedTexture.Apply();
                                    Sprite newSprite = Sprite.Create(convertedTexture, new Rect(0, 0, convertedTexture.width, convertedTexture.height), Vector2.zero);
                                    spritesToMerge[0] = newSprite;
                                    coll = hitCollider.gameObject;
                                    Merge();
                                    var finalSprite = Sprite.Create(NewTex, new Rect(0, 0, NewTex.width, NewTex.height), new Vector2(0.5f, 0.5f));
                                    finalSprite.name = "New Sprite";
                                    finalSprite.texture.filterMode = FilterMode.Point;
                                    Texture2D finalTexture = new Texture2D(finalSprite.texture.width, finalSprite.texture.height);
                                    finalTexture.SetPixels(finalSprite.texture.GetPixels());
                                    finalTexture.Apply();
                                    finalTexture.filterMode = FilterMode.Point;
                                    limbBehaviour.Person.SetBodyTextures(finalTexture);
                                    Destroy(limbBehaviour.Person.GetComponent<ClothedChecker>());
                                }
                                else
                                {
                                    limbBehaviour.Person.gameObject.AddComponent<ClothedChecker>();
                                }
                            }
                        }
                    }
                    ModAPI.CreateParticleEffect("IonExplosion", transform.position);
                    ExplosionCreator.Explode(transform.position, 5);
                    GameObject.Destroy(gameObject);
                }
            }
        }

        public void GetSkin()
        {
            if (gameObject.GetComponent<PersonBehaviour>() && mergedOnce == false)
            {
                var skinTexture = gameObject.GetComponent<PersonBehaviour>().Limbs[0].PhysicalBehaviour.spriteRenderer.sprite.texture as Texture2D;

                Texture2D convertedTexture = new Texture2D(skinTexture.width, skinTexture.height);

                for (int x = 0; x < skinTexture.width; x++)
                {
                    for (int y = 0; y < skinTexture.height; y++)
                    {
                        convertedTexture.SetPixel(x, y, skinTexture.GetPixel(x, y));
                    }
                }
                convertedTexture.Apply();
                Sprite newSprite = Sprite.Create(convertedTexture, new Rect(0, 0, convertedTexture.width, convertedTexture.height), Vector2.zero);
                spritesToMerge[0] = newSprite;
                coll = gameObject;
                Merge();
                var finalSprite = Sprite.Create(NewTex, new Rect(0, 0, NewTex.width, NewTex.height), new Vector2(0.5f, 0.5f));
                finalSprite.name = "New Sprite";
                finalSprite.texture.filterMode = FilterMode.Point;
                Texture2D finalTexture = new Texture2D(finalSprite.texture.width, finalSprite.texture.height);
                finalTexture.SetPixels(finalSprite.texture.GetPixels());
                finalTexture.Apply();
                finalTexture.filterMode = FilterMode.Point;
                coll.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(finalTexture);
                mergedOnce = true;
            }
        }

        public void Merge()
        {
            Resources.UnloadUnusedAssets();
            var newTex = new Texture2D(18, 79);

            for (int x = 0; x < newTex.width; x++)
            {
                for (int y = 0; y < newTex.height; y++)
                {
                    newTex.SetPixel(x, y, new Color(1, 1, 1, 0));
                }
            }

            for (int i = 0; i < spritesToMerge.Length; i++)
            {
                var spriteTexture = spritesToMerge[i].texture;

                for (int x = 0; x < spriteTexture.width; x++)
                {
                    for (int y = 0; y < spriteTexture.height; y++)
                    {
                        var color = spriteTexture.GetPixel(x, y);
                        var existingColor = newTex.GetPixel(x, y);

                        float alpha = color.a + (1 - color.a) * existingColor.a;
                        Color blendedColor = Color.Lerp(existingColor, color, color.a / alpha);

                        newTex.SetPixel(x, y, blendedColor);
                    }
                }
            }

            newTex.Apply();
            NewTex = newTex;
        }
    }

    public class SpriteMerger : MonoBehaviour
    {
        public Sprite[] spritesToMerge = { null, null };
        public SpriteRenderer finalSpriteRenderer = null;
        public bool usesCollisions = true;
        private Texture2D NewTex;
        public bool isDisableable = true;
        GameObject coll;
        public bool mergedOnce = false;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (usesCollisions)
            {
                if (col.gameObject.GetComponent<LimbBehaviour>())
                {
                    if (!col.gameObject.GetComponent<LimbBehaviour>().Person.GetComponent<ClothedChecker>())
                    {
                        if (col.gameObject.GetComponent<LimbBehaviour>().Person.Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite.rect.xMin != 0 && col.gameObject.GetComponent<LimbBehaviour>().Person.Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite.rect.yMin != 0 && col.gameObject.GetComponent<LimbBehaviour>().Person.Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite.rect.xMax != 0 && col.gameObject.GetComponent<LimbBehaviour>().Person.Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite.rect.yMax != 0)
                        {
                            col.gameObject.GetComponent<LimbBehaviour>().Person.gameObject.AddComponent<ClothedChecker>();
                            var skinTexture = col.gameObject.GetComponent<LimbBehaviour>().Person.Limbs[0].PhysicalBehaviour.spriteRenderer.sprite.texture as Texture2D;
                            if (!col.gameObject.GetComponent<RevertClothing>() && isDisableable)
                            {
                                foreach (var Limb in col.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                                {
                                    Limb.gameObject.AddComponent<RevertClothing>().OriginalSkin = col.gameObject.GetComponent<LimbBehaviour>().Person.Limbs[0].PhysicalBehaviour.spriteRenderer.sprite;
                                }
                            }
                            Texture2D convertedTexture = new Texture2D(skinTexture.width, skinTexture.height);

                            for (int x = 0; x < skinTexture.width; x++)
                            {
                                for (int y = 0; y < skinTexture.height; y++)
                                {
                                    convertedTexture.SetPixel(x, y, skinTexture.GetPixel(x, y));
                                }
                            }
                            convertedTexture.Apply();
                            Sprite newSprite = Sprite.Create(convertedTexture, new Rect(0, 0, convertedTexture.width, convertedTexture.height), Vector2.zero);
                            spritesToMerge[0] = newSprite;
                            coll = col.gameObject;
                            Merge();
                            var finalSprite = Sprite.Create(NewTex, new Rect(0, 0, NewTex.width, NewTex.height), new Vector2(0.5f, 0.5f));
                            finalSprite.name = "New Sprite";
                            finalSprite.texture.filterMode = FilterMode.Point;
                            Texture2D finalTexture = new Texture2D(finalSprite.texture.width, finalSprite.texture.height);
                            finalTexture.SetPixels(finalSprite.texture.GetPixels());
                            finalTexture.Apply();
                            finalTexture.filterMode = FilterMode.Point;
                            coll.gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(finalTexture);
                            Destroy(coll.gameObject.GetComponent<LimbBehaviour>().Person.GetComponent<ClothedChecker>());
                            GameObject.Destroy(gameObject);
                        }
                        else
                        {
                            var dialog = DialogBoxManager.Notification($"Error: \nThis creature does not support this clothing");
                            col.gameObject.GetComponent<LimbBehaviour>().Person.gameObject.AddComponent<ClothedChecker>();
                        }

                    }
                }
            }
        }

        public void GetSkin()
        {
            if (gameObject.GetComponent<PersonBehaviour>() && mergedOnce == false)
            {
                var skinTexture = gameObject.GetComponent<PersonBehaviour>().Limbs[0].PhysicalBehaviour.spriteRenderer.sprite.texture as Texture2D;

                if (!gameObject.GetComponent<RevertClothing>() && isDisableable)
                {
                    foreach (var Limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                    {
                        Limb.gameObject.AddComponent<RevertClothing>().OriginalSkin = gameObject.GetComponent<LimbBehaviour>().Person.Limbs[0].PhysicalBehaviour.spriteRenderer.sprite;
                    }
                }
                Texture2D convertedTexture = new Texture2D(skinTexture.width, skinTexture.height);

                for (int x = 0; x < skinTexture.width; x++)
                {
                    for (int y = 0; y < skinTexture.height; y++)
                    {
                        convertedTexture.SetPixel(x, y, skinTexture.GetPixel(x, y));
                    }
                }
                convertedTexture.Apply();
                Sprite newSprite = Sprite.Create(convertedTexture, new Rect(0, 0, convertedTexture.width, convertedTexture.height), Vector2.zero);
                spritesToMerge[0] = newSprite;
                coll = gameObject;
                Merge();
                var finalSprite = Sprite.Create(NewTex, new Rect(0, 0, NewTex.width, NewTex.height), new Vector2(0.5f, 0.5f));
                finalSprite.name = "New Sprite";
                finalSprite.texture.filterMode = FilterMode.Point;
                Texture2D finalTexture = new Texture2D(finalSprite.texture.width, finalSprite.texture.height);
                finalTexture.SetPixels(finalSprite.texture.GetPixels());
                finalTexture.Apply();
                finalTexture.filterMode = FilterMode.Point;
                coll.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(finalTexture);
                mergedOnce = true;
            }
        }

        public void Merge()
        {
            Resources.UnloadUnusedAssets();
            var newTex = new Texture2D(18, 79);

            for (int x = 0; x < newTex.width; x++)
            {
                for (int y = 0; y < newTex.height; y++)
                {
                    newTex.SetPixel(x, y, new Color(1, 1, 1, 0));
                }
            }

            for (int i = 0; i < spritesToMerge.Length; i++)
            {
                var spriteTexture = spritesToMerge[i].texture;

                for (int x = 0; x < spriteTexture.width; x++)
                {
                    for (int y = 0; y < spriteTexture.height; y++)
                    {
                        var color = spriteTexture.GetPixel(x, y);
                        var existingColor = newTex.GetPixel(x, y);

                        float alpha = color.a + (1 - color.a) * existingColor.a;
                        Color blendedColor = Color.Lerp(existingColor, color, color.a / alpha);

                        newTex.SetPixel(x, y, blendedColor);
                    }
                }
            }

            newTex.Apply();
            NewTex = newTex;
        }
    }

    public class RevertClothing : MonoBehaviour
    {
        public Sprite OriginalSkin;
        public void Start()
        {
            ContextMenuButton ChangeClothing = new ContextMenuButton("Remove All Clothing", "Remove All Clothing", "Remove All Clothing", new UnityAction[1]
                {
                    (UnityAction)
                    (() =>
                        {
                            Destroy(gameObject.GetComponent<LimbBehaviour>().Person.GetComponent<ClothedChecker>());
                            gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(OriginalSkin.texture);
                        }
                    )
                }
            );
            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(ChangeClothing);
        }
    }
}
