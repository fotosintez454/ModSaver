using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Messages;
using static Mod.Mod;

#pragma warning disable CS0618


namespace Mod
{
    public class Mod : MonoBehaviour
    {
        public static string CategoryName = "Nova's Batman Mod";


        public static Texture2D DamageTexture = ModAPI.LoadSprite("Art/TempForScripts/DamageTexture.png").texture;

        public static Sprite NoPowerSprite = ModAPI.LoadSprite("Art/UI/Icons/None.png");
        public static Sprite streng = ModAPI.LoadSprite("Art/UI/Icons/Strength.png");
        public static Sprite hea = ModAPI.LoadSprite("Art/UI/Icons/Heal.png");

        public static Sprite Background = ModAPI.LoadSprite("Art/UI/background.png");
        public static Sprite PBackground = ModAPI.LoadSprite("Art/UI/pbackground.png");
        public static Sprite closeSpriteButton = ModAPI.LoadSprite("Art/UI/x.png");
        public static Sprite buttonSprite = ModAPI.LoadSprite("Art/UI/button.png");
        public static Sprite ToggledSprite = ModAPI.LoadSprite("Art/UI/off.png");
        public static Sprite Ice = ModAPI.LoadSprite("Art/Objects/Ice.png");
        public static Sprite IceFull = ModAPI.LoadSprite("Art/Objects/IceFull.png");
        public static Sprite Explosive = ModAPI.LoadSprite("Art/Objects/Explosive.png");
        public static Sprite Pixel = ModAPI.LoadSprite("Art/Objects/RedPixel.png");
        public static Sprite ShockGauntletSprite = ModAPI.LoadSprite("Art/Objects/ShockGauntlet.png");
        public static AudioClip BatarangCharge = ModAPI.LoadSound("Sounds/BatarangCharge.wav");
        public static AudioClip Click = ModAPI.LoadSound("Sounds/Click.wav");
        public static AudioClip Grapple = ModAPI.LoadSound("Sounds/Grapple.wav");
        public static AudioClip Ungrapple = ModAPI.LoadSound("Sounds/Ungrapple.wav");

        public static List<Sprite> Clay;
        public static List<Sprite> ClayFaceHuman;

        public struct ColorPlus
        {
            public static Color32 Teal = new Color32(0, 153, 255, 255);
            public static Color32 Brown = new Color32(139, 69, 19, 255);
            public static Color32 Tan = new Color32(210, 180, 140, 255);
            public static Color32 Orange = new Color32(255, 165, 0, 255);
            public static Color32 LightPink = new Color32(255, 182, 193, 255);
            public static Color32 Olive = new Color32(128, 128, 0, 255);
            public static Color32 Navy = new Color32(0, 0, 128, 255);
            public static Color32 Coral = new Color32(255, 127, 80, 255);
            public static Color32 Salmon = new Color32(250, 128, 114, 255);
            public static Color32 Mint = new Color32(189, 252, 201, 255);
            public static Color32 Lavender = new Color32(230, 230, 250, 255);
            public static Color32 Gold = new Color32(255, 215, 0, 255);
        }

        public struct ModAPIPlus
        {
            public static List<Sprite> LimbSprites(string FilePath)
            {
                List<Sprite> limbSprites = new List<Sprite>();

                string[] spriteNames = { "Head", "UpperBody", "MiddleBody", "LowerBody", "UpperArmFront", "LowerArmFront", "UpperArm", "LowerArm", "UpperLegFront", "LowerLegFront", "FootFront", "UpperLeg", "LowerLeg", "Foot" };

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
                    }
                }

                return limbSprites;
            }

            public static void CreateHuman(string name, string description, string FileName, string Thumbname, Action<GameObject> AfterSpawn = null, string OrderOverride = null)
            {
                ModAPI.Register(
                    new Modification()
                    {
                        OriginalItem = ModAPI.FindSpawnable("Human"),
                        NameOverride = "[" + CategoryName + "] " + name,
                        NameToOrderByOverride = OrderOverride,
                        DescriptionOverride = description,
                        CategoryOverride = ModAPI.FindCategory(CategoryName),
                        ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/" + Thumbname + ".png"),
                        AfterSpawn = (Instance) =>
                        {
                            var person = Instance.GetComponent<PersonBehaviour>();
                            var skin = ModAPI.LoadTexture("Art/Skins/" + FileName + "/Skin.png");
                            person.SetBodyTextures(skin);

                            Timtam.MakeCustomSkin(person, ModAPIPlus.LimbSprites("Art/Skins/" + FileName + "/"), false, true);
                        }
                        + AfterSpawn
                    }
                );
            }

            public static void CreateObject(string originalObject, string name, string description, string FileName, string Thumbname, Action<GameObject> AfterSpawn = null, string OrderOverride = null, bool ChangeColsAndMass = true)
            {
                ModAPI.Register(
                    new Modification()
                    {
                        OriginalItem = ModAPI.FindSpawnable(originalObject),
                        NameOverride = "["+ CategoryName +"] " + name,
                        NameToOrderByOverride = OrderOverride,
                        DescriptionOverride = description,
                        CategoryOverride = ModAPI.FindCategory(CategoryName),
                        ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/" + Thumbname + ".png"),
                        AfterSpawn = (Instance) =>
                        {
                            if (Instance.GetComponent<RandomSpriteBehaviour>())
                            {
                                Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                            }

                            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/" + FileName + ".png");
                            Instance.GetComponent<PhysicalBehaviour>().RefreshOutline();
                            if (ChangeColsAndMass)
                            {
                                Instance.FixColliders();
                                Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                            }

                        }
                        + AfterSpawn
                    }
                );
            }

        }

        public static void Main()
        {
            Clay = ModAPIPlus.LimbSprites("Art/Skins/Clay/");
            ClayFaceHuman = ModAPIPlus.LimbSprites("Art/Skins/Clayface Human/");
            ModAPI.RegisterCategory(CategoryName, "Category for Nova's Batman Mod", ModAPI.LoadSprite("icon.png"));

            ModAPIPlus.CreateHuman("Batman", "I Am Vengeance. I Am The Night. I Am Batman!", "Batman", "Batman", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                person.GetComponent<Fighter>().EnablePower();
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();
                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                foreach (var limb in person.Limbs)
                {

                    limb.PhysicalBehaviour.Properties = newprops;
                    if (limb.name.Contains("Head") || limb.name.Contains("Body"))
                    {
                        limb.PhysicalBehaviour.BulletPenetration = false;
                    }
                }

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Batman.png"), ModAPIPlus.LimbSprites("Art/Skins/Batman/"), null, null, ModAPI.LoadSprite("Art/Skins/Batman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Batman/CapeThing.png"));
                menu.AddButton("Bruce Wayne", ModAPI.LoadSprite("Art/Thumbnails/Bruce Wayne.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Bruce Wayne/"), null, null, null, null);
                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Batman Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Batman Unmasked/"), null, null, ModAPI.LoadSprite("Art/Skins/Batman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Batman/CapeThing.png"));
                menu.AddButton("Batman Year One", ModAPI.LoadSprite("Art/Thumbnails/Comic Batman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Comic Batman/"), null, null, ModAPI.LoadSprite("Art/Skins/Batman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Batman/CapeThing.png"));
                menu.AddButton("Blue and Grey Suit", ModAPI.LoadSprite("Art/Thumbnails/Blue and Grey.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Blue and Grey/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Blue and Grey/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Blue and Grey/CapeThing.png"));
                menu.AddButton("Dark Knight Returns Armor", ModAPI.LoadSprite("Art/Thumbnails/Dark Knight Returns.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Dark Knight Returns/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Dark Knight Returns/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Dark Knight Returns/CapeThing.png"));
                menu.AddButton("The Batman", ModAPI.LoadSprite("Art/Thumbnails/The Batman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/The Batman/"), null, null, ModAPI.LoadSprite("Art/Skins/Batman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Batman/CapeThing.png"));
                menu.AddButton("Absolute Batman", ModAPI.LoadSprite("Art/Thumbnails/Absolute Batman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Absolute Batman/"), null, null, ModAPI.LoadSprite("Art/Skins/Batman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Batman/CapeThing.png"));
                menu.AddButton("Batman Arkham Knight", ModAPI.LoadSprite("Art/Thumbnails/Batman Arkham Knight.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Batman Arkham Knight/"), null, null, ModAPI.LoadSprite("Art/Skins/Batman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Batman/CapeThing.png"));
                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Batman/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Batman/CapeThing.png"));

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    }

                    if (Limbs.name.Contains("LowerBody"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingOrder += 4;
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Nightwing", "Don't Ever Let Me Forget The Golden Rule, Alfie. The Show Must Go On.", "Nightwing", "Nightwing", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                person.GetComponent<Fighter>().EnablePower();
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Nightwing.png"), ModAPIPlus.LimbSprites("Art/Skins/Nightwing/"));
                menu.AddButton("Dick Grayson", ModAPI.LoadSprite("Art/Thumbnails/Dick Grayson.png"), ModAPIPlus.LimbSprites("Art/Altskins/Dick Grayson/"));
                menu.AddButton("Robin", ModAPI.LoadSprite("Art/Thumbnails/Robin (Grayson).png"), ModAPIPlus.LimbSprites("Art/Altskins/Robin (Grayson)/"), null, null, ModAPI.LoadSprite("Art/Altskins/Robin (Grayson)/Cape.png"), ModAPI.LoadSprite("Art/Altskins/Robin (Grayson)/CapeThing.png"));
                menu.AddButton("Disco Suit", ModAPI.LoadSprite("Art/Thumbnails/Disco Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Disco Suit/"));
                menu.AddButton("Judas Contract", ModAPI.LoadSprite("Art/Thumbnails/Judas Contract.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Judas Contract/"));

        }, "a");

            ModAPIPlus.CreateHuman("Red Hood", "I thought killing me--that I'd be the last person you'd ever let him hurt.", "Red Hood", "Red Hood", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                person.GetComponent<Fighter>().EnablePower();
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Red Hood.png"), ModAPIPlus.LimbSprites("Art/Skins/Red Hood/"));
                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Red Hood Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Red Hood Unmasked/"));
                menu.AddButton("Jason Todd", ModAPI.LoadSprite("Art/Thumbnails/Jason Todd.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Jason Todd/"));
                menu.AddButton("Robin", ModAPI.LoadSprite("Art/Thumbnails/Robin (Jason).png"), ModAPIPlus.LimbSprites("Art/Altskins/Robin (Jason)/"), null, null, ModAPI.LoadSprite("Art/Skins/Batman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Batman/CapeThing.png"));
                menu.AddButton("No Jacket", ModAPI.LoadSprite("Art/Thumbnails/Red Hood No Jacket.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Red Hood No Jacket/"));
                menu.AddButton("Arkham Knight", ModAPI.LoadSprite("Art/Thumbnails/Arkham Red Hood.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Arkham Red Hood/"));

            }, "a");

            ModAPIPlus.CreateHuman("Tim Drake", "I'm not Batman. I have friends.", "Tim Drake", "Tim Drake", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                person.GetComponent<Fighter>().EnablePower();
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Tim Drake.png"), ModAPIPlus.LimbSprites("Art/Skins/Tim Drake/"), null, null, ModAPI.LoadSprite("Art/Skins/Tim Drake/Cape.png"), ModAPI.LoadSprite("Art/Skins/Tim Drake/CapeThing.png"));
                menu.AddButton("Tim Drake", ModAPI.LoadSprite("Art/Thumbnails/Tim Drake Civillian.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Tim Drake Civillian/"), null, null, null, null);
                menu.AddButton("Masked", ModAPI.LoadSprite("Art/Thumbnails/Red Robin.png"), ModAPIPlus.LimbSprites("Art/Altskins/Red Robin/"), null, null, ModAPI.LoadSprite("Art/Skins/Tim Drake/Cape.png"), ModAPI.LoadSprite("Art/Skins/Tim Drake/CapeThing.png"));
                menu.AddButton("Robin", ModAPI.LoadSprite("Art/Thumbnails/Robin (Tim).png"), ModAPIPlus.LimbSprites("Art/Altskins/Robin (Tim)/"), null, null, ModAPI.LoadSprite("Art/Skins/Batgirl/Cape.png"), ModAPI.LoadSprite("Art/Skins/Batgirl/CapeThing.png"));

                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Tim Drake/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Tim Drake/CapeThing.png"));

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    }

                    if (Limbs.name.Contains("LowerBody"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingOrder += 4;
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Damian Wayne", "I'm sure you didn't leave your hole tonight thinking you'd get your ass kicked by a ten-year-old!", "Damian Wayne", "Damian Wayne", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(.98f, .98f, .98f);
                }
                else
                {
                    Instance.transform.localScale = new Vector3(-.98f, .98f, .98f);
                }

                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                person.GetComponent<Fighter>().EnablePower();
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Damian Wayne.png"), ModAPIPlus.LimbSprites("Art/Skins/Damian Wayne/"), null, null, ModAPI.LoadSprite("Art/Skins/Damian Wayne/Cape.png"), ModAPI.LoadSprite("Art/Skins/Damian Wayne/CapeThing.png"));
                menu.AddButton("Damian Wayne Civillian", ModAPI.LoadSprite("Art/Thumbnails/Damian Wayne Civillian.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Damian Wayne Civillian/"), null, null, null, null);

                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Damian Wayne/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Damian Wayne/CapeThing.png"));

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    }

                    if (Limbs.name.Contains("LowerBody"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingOrder += 4;
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("James Gordon", "He's the hero Gotham deserves, but not the one it needs right now.", "James Gordon", "James Gordon", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/James Gordon.png"), ModAPIPlus.LimbSprites("Art/Skins/James Gordon/"));


                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    }

                    if (Limbs.name.Contains("LowerBody"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingOrder += 4;
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Alfred Pennyworth", "Endure, Master Wayne. Take it. They'll hate you for it, but that's the point of Batman, he can be the outcast.", "Alfred", "Alfred", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Alfred.png"), ModAPIPlus.LimbSprites("Art/Skins/Alfred/"));
            }, "a");


            ModAPIPlus.CreateHuman("Batgirl", "I'm a punch first, ask questions later kinda girl.", "Batgirl", "Batgirl", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                person.GetComponent<Fighter>().EnablePower();
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Batgirl.png"), ModAPIPlus.LimbSprites("Art/Skins/Batgirl/"), null, null, ModAPI.LoadSprite("Art/Skins/Batgirl/Cape.png"), ModAPI.LoadSprite("Art/Skins/Batgirl/CapeThing.png"));
                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Batgirl Unmasked.png"), ModAPIPlus.LimbSprites("Art/Altskins/Batgirl Unmasked/"), null, null, ModAPI.LoadSprite("Art/Skins/Batgirl/Cape.png"), ModAPI.LoadSprite("Art/Skins/Batgirl/CapeThing.png"));
                menu.AddButton("Barbra Gordon", ModAPI.LoadSprite("Art/Thumbnails/Barbra Civillian.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Barbra Civillian/"), null, null, null, null);

                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Batgirl/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Batgirl/CapeThing.png"));

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    }

                    if (Limbs.name.Contains("LowerBody"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingOrder += 4;
                    }
                }
            }, "a");


            ModAPIPlus.CreateHuman("Joker", "Why so serious?", "Joker", "Joker", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Joker.png"), ModAPIPlus.LimbSprites("Art/Skins/Joker/"));
                menu.AddButton("Heath Ledger", ModAPI.LoadSprite("Art/Thumbnails/Heath Ledger.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Heath Ledger/"));

            }, "a");

            ModAPIPlus.CreateHuman("Harley Quinn", "Stupid Bats, You're Ruining Date Night!", "Harley Quinn", "Harley Quinn", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Harley Quinn.png"), ModAPIPlus.LimbSprites("Art/Skins/Harley Quinn/"));
                menu.AddButton("Classic Harley", ModAPI.LoadSprite("Art/Thumbnails/Comic Harley.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Comic Harley/"));

            }, "a");

            ModAPIPlus.CreateHuman("Two Face", "You Either Die A Hero Or You Live Long Enough To See Yourself Become The Villain.", "Two Face", "Two Face", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Two Face.png"), ModAPIPlus.LimbSprites("Art/Skins/Two Face/"));
                menu.AddButton("Harvey Dent", ModAPI.LoadSprite("Art/Thumbnails/Harvey Dent.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Harvey Dent/"));

            }, "a");

            ModAPIPlus.CreateHuman("Riddler", "It Can Be Cruel, Poetic Or Blind. But When It's Denied, It's Violence You May Find.", "Riddler", "Riddler", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Riddler.png"), ModAPIPlus.LimbSprites("Art/Skins/Riddler/"));

            }, "a");

            ModAPIPlus.CreateHuman("Ra's Al Ghul", "Death does not wait for you to be ready! Death is not considerate or fair! And make no mistake. Here, you face death.", "Ra's Al Ghul", "Ra's Al Ghul", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                person.GetComponent<Fighter>().EnablePower();
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Ra's Al Ghul.png"), ModAPIPlus.LimbSprites("Art/Skins/Ra's Al Ghul/"), null, null, ModAPI.LoadSprite("Art/Skins/Ra's Al Ghul/Cape.png"), ModAPI.LoadSprite("Art/Skins/Ra's Al Ghul/CapeThing.png"));

                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Ra's Al Ghul/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Ra's Al Ghul/CapeThing.png"));

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    }

                    if (Limbs.name.Contains("LowerBody"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingOrder += 4;
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Scarecrow", "There's nothing to fear but fear itself.", "Scarecrow", "Scarecrow", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                FearToxinArm.SetPower(person, person.Limbs[11], ModAPI.LoadSprite("Art/UI/Icons/Fear.png"));
                person.Limbs[11].GetComponent<FearToxinArm>().EnablePower();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Scarecrow.png"), ModAPIPlus.LimbSprites("Art/Skins/Scarecrow/"));
            }, "b");

            ModAPIPlus.CreateHuman("Bane", "I could kill you... Instead, I will simply break you.", "Bane", "Bane", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(1.25f, 1.25f, 1.25f);
                }
                else
                {
                    Instance.transform.localScale = new Vector3(-1.25f, 1.25f, 1.25f);
                }

                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();


                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"), 1, true);
                person.GetComponent<Fighter>().EnablePower();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Bane.png"), ModAPIPlus.LimbSprites("Art/Skins/Bane/"));

            }, "a");

            ModAPIPlus.CreateHuman("Solomon Grundy", "I know who you are. You can't kill me, I am", "Solomon Grundy", "Solomon Grundy", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(1.25f, 1.25f, 1.25f);
                }
                else
                {
                    Instance.transform.localScale = new Vector3(-1.25f, 1.25f, 1.25f);
                }

                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"), 1, true);
                person.GetComponent<Fighter>().EnablePower();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Solomon Grundy.png"), ModAPIPlus.LimbSprites("Art/Skins/Solomon Grundy/"));

            }, "a");

            ModAPIPlus.CreateHuman("Deathstroke", "There's nothing like killing someone to make you feel alive.", "Deathstroke", "Deathstroke", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Deathstroke.png"), ModAPIPlus.LimbSprites("Art/Skins/Deathstroke/"));
                menu.AddButton("Side 2", ModAPI.LoadSprite("Art/Thumbnails/Deathstroke Side 2.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Deathstroke Side 2/"));

            }, "a");

            ModAPIPlus.CreateHuman("Cat Woman", "Don't worry, honey. I got nine of 'em", "Cat Woman", "Cat Woman", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Cat Woman.png"), ModAPIPlus.LimbSprites("Art/Skins/Cat Woman/"));

            }, "a");

            ModAPIPlus.CreateHuman("Poison Ivy", "I am Nature's arm. Her spirit. Her will.", "Poison Ivy", "Poison Ivy", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Poison Ivy.png"), ModAPIPlus.LimbSprites("Art/Skins/Poison Ivy/"));

            }, "a");

            ModAPIPlus.CreateHuman("Thug", "It's the Bats!", "Thug", "Thug", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Thug.png"), ModAPIPlus.LimbSprites("Art/Skins/Thug/"));

            }, "a");

            ModAPIPlus.CreateHuman("Court of Owls Member", "Beware The Court of Owls, that watches all the time, ruling Gotham from a shadowed perch.", "Court of Owls Member", "Court of Owls Member", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Court of Owls Member.png"), ModAPIPlus.LimbSprites("Art/Skins/Court of Owls Member/"));

            }, "a");

            ModAPIPlus.CreateHuman("Black Mask", "I'll need some guys. Not these guys, because, well, they're kind of dead.", "Black Mask", "Black Mask", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Black Mask.png"), ModAPIPlus.LimbSprites("Art/Skins/Black Mask/"));

            }, "a");

            ModAPIPlus.CreateHuman("The Penguin", "You're gonna do everything I say. Or else I'll murder you and, uh... anyone you care about. You got it?", "The Penguin", "The Penguin", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(.995f, .995f, .995f);
                }
                else
                {
                    Instance.transform.localScale = new Vector3(-.995f, .995f, .995f);
                }

                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/The Penguin.png"), ModAPIPlus.LimbSprites("Art/Skins/The Penguin/"));

            }, "a");

            ModAPIPlus.CreateHuman("Mr Freeze", "Humanity. Compassion. Charity. Where were those pretty words when she needed to hear them?", "Mr Freeze", "Mr Freeze", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Mr Freeze.png"), ModAPIPlus.LimbSprites("Art/Skins/Mr Freeze/"));

            }, "a");

            ModAPIPlus.CreateHuman("Talon", "Immortality. But only 24 hours at a time,", "Talon", "Talon", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Talon.png"), ModAPIPlus.LimbSprites("Art/Skins/Talon/"));

            }, "a");

            ModAPIPlus.CreateHuman("Firefly", "Gothem needs to burn, Batman. You of all people should know that,", "Firefly", "Firefly", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Firefly.png"), ModAPIPlus.LimbSprites("Art/Skins/Firefly/"));
                var newp = Instantiate(person.Limbs[0].PhysicalBehaviour.Properties);
                newp.Flammability = 0;
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        FlameArm.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/FlameArm.png"));
                        limb.GetComponent<FlameArm>().EnablePower();
                        limb.PhysicalBehaviour.Properties = newp;
                    }
                }

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("UpperBody"))
                    {
                        limb.gameObject.AddComponent<ThrusterHaver>().person = person;
                        limb.gameObject.GetComponent<ThrusterHaver>().ThrustColor = new Color(0.8f, 0.8f, 0.4f, 4);
                        limb.gameObject.GetComponent<ThrusterHaver>().ThrustColor2 = new Color(0.8f, 0.8f, 0.4f, 2);
                    }
                }

            }, "a");

            ModAPIPlus.CreateHuman("Hush", "How can you...ever hope to protect Gotham's future... when you're so naive of its past?", "Hush", "Hush", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Hush.png"), ModAPIPlus.LimbSprites("Art/Skins/Hush/"));

                var Coat = new GameObject("Coat");
                Coat.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                Coat.transform.localPosition = new Vector2(0.0143f, -0.51f);
                Coat.transform.localScale = new Vector2(1f, 1f);
                var CoatSprite = Coat.AddComponent<SpriteRenderer>();
                CoatSprite.sprite = ModAPI.LoadSprite("Art/Skins/Hush/Coat.png");
                Coat.GetComponent<SpriteRenderer>().sortingLayerName = "Top";

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    }

                    if (Limbs.name.Contains("LowerBody"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingOrder += 4;
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Clay-Face Human Form", "He is cool and I forgot to makea  description for him so heres this fun one by Timtam", "Clayface Human", "Clayface Human", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                ClayFaceTransform.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Clayface.png"), false);
                person.Limbs[1].GetComponent<ClayFaceTransform>().EnablePower();
                ClayFaceShapeShift.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Clayface.png"));
                person.Limbs[0].GetComponent<ClayFaceShapeShift>().EnablePower();
                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Clayface Human.png"), ModAPIPlus.LimbSprites("Art/Skins/Clayface Human/"));
            }, "4");

            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "[Nova's Batman Mod] Clay-Face",
                DescriptionOverride = "The clayest of faces he has",
                CategoryOverride = ModAPI.FindCategory("Nova's Batman Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Clay-Face.png"),
                NameToOrderByOverride = "3",
                AfterSpawn = (Instance) =>
                {
                    #region shit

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
                    Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin1.png");
                    Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh1.png").texture);
                    Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone1.png").texture);
                    Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage1.png").texture);
                    Limb1.transform.localPosition = new Vector3(-0.01428571f, 1.014286f, 0f);
                    Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                    Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    Limb1.GetComponent<SpriteRenderer>().sortingOrder = 3;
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
                    GameObject Limb2 = person.Limbs[1].gameObject;
                    Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin2.png");
                    Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh2.png").texture);
                    Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone2.png").texture);
                    Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage2.png").texture);
                    Limb2.transform.localPosition = new Vector3(-0.02857143f, 0.5f, 0f);
                    Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                    Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    Limb2.GetComponent<SpriteRenderer>().sortingOrder = 2;
                    Limb2.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 1.2f;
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
                    Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin3.png");
                    Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh3.png").texture);
                    Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone3.png").texture);
                    Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage3.png").texture);
                    Limb3.transform.localPosition = new Vector3(0f, -0.02857143f, 0f);
                    Limb3.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb3.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                    Limb3.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    Limb3.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    Limb3.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 1.2f;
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
                    Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin4.png");
                    Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh4.png").texture);
                    Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone4.png").texture);
                    Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage4.png").texture);
                    Limb4.transform.localPosition = new Vector3(0f, -0.4714286f, 0f);
                    Limb4.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                    Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                    Limb4.GetComponent<SpriteRenderer>().sortingOrder = 0;
                    Limb4.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 1.2f;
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
                    Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin5.png");
                    Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh5.png").texture);
                    Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone5.png").texture);
                    Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage5.png").texture);
                    Limb5.transform.localPosition = new Vector3(0f, -0.6142857f, -0.1f);
                    Limb5.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb5.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                    Limb5.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                    Limb5.GetComponent<SpriteRenderer>().sortingOrder = 2;
                    Limb5.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 1.2f;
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
                    Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin6.png");
                    Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh6.png").texture);
                    Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone6.png").texture);
                    Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage6.png").texture);
                    Limb6.transform.localPosition = new Vector3(0f, -0.9714286f, -0.1f);
                    Limb6.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                    Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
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
                    Limb7.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin7.png");
                    Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh7.png").texture);
                    Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone7.png").texture);
                    Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage7.png").texture);
                    Limb7.transform.localPosition = new Vector3(0.01428571f, -1.242857f, -0.1f);
                    Limb7.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb7.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                    Limb7.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                    Limb7.GetComponent<SpriteRenderer>().sortingOrder = 1;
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
                    Limb8.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin8.png");
                    Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh8.png").texture);
                    Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone8.png").texture);
                    Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage8.png").texture);
                    Limb8.transform.localPosition = new Vector3(0f, -0.6142857f, 0.1f);
                    Limb8.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb8.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                    Limb8.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                    Limb8.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    Limb8.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 1.2f;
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
                    Limb9.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin9.png");
                    Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh9.png").texture);
                    Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone9.png").texture);
                    Limb9.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage9.png").texture);
                    Limb9.transform.localPosition = new Vector3(0f, -0.9571429f, 0.1f);
                    Limb9.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb9.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                    Limb9.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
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
                    Limb10.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin10.png");
                    Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh10.png").texture);
                    Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone10.png").texture);
                    Limb10.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage10.png").texture);
                    Limb10.transform.localPosition = new Vector3(0.01428571f, -1.242857f, 0.1f);
                    Limb10.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb10.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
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
                    Limb11.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin11.png");
                    Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh11.png").texture);
                    Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone11.png").texture);
                    Limb11.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage11.png").texture);
                    Limb11.transform.localPosition = new Vector3(-0.1428571f, 0.3285714f, -0.1f);
                    Limb11.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb11.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                    Limb11.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                    Limb11.GetComponent<SpriteRenderer>().sortingOrder = 5;
                    Limb11.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 0.1f;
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
                    Limb12.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin12.png");
                    Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh12.png").texture);
                    Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone12.png").texture);
                    Limb12.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage12.png").texture);
                    Limb12.transform.localPosition = new Vector3(-0.1428571f, -0.3142857f, -0.1f);
                    Limb12.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb12.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                    Limb12.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                    Limb12.GetComponent<SpriteRenderer>().sortingOrder = 3;
                    Limb12.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 0.4f;
                    Limb12.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                    Limb12.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                    Limb12.GetComponent<LimbBehaviour>().Health = 50f;
                    Limb12.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                    Limb12.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                    Limb12.GetComponent<LimbBehaviour>().Vitality = 2f;
                    Limb12.GetComponent<LimbBehaviour>().VitalParts = null;
                    Limb12.GetComponent<CirculationBehaviour>().IsPump = false;
                    Limb12.GetComponent<LimbBehaviour>().HasLungs = false;
                    Limb12.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                    Limb12.GetComponent<LimbBehaviour>().HasBrain = false;
                    GameObject Limb13 = person.Limbs[12].gameObject;
                    Limb13.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin13.png");
                    Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh13.png").texture);
                    Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone13.png").texture);
                    Limb13.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage13.png").texture);
                    Limb13.transform.localPosition = new Vector3(-0.1428571f, 0.3285714f, 0.1f);
                    Limb13.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb13.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                    Limb13.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                    Limb13.GetComponent<SpriteRenderer>().sortingOrder = 4;
                    Limb13.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 0.1f; ;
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
                    Limb14.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin14.png");
                    Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh14.png").texture);
                    Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone14.png").texture);
                    Limb14.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage14.png").texture);
                    Limb14.transform.localPosition = new Vector3(-0.1428571f, -0.3142857f, 0.1f);
                    Limb14.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb14.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                    Limb14.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                    Limb14.GetComponent<SpriteRenderer>().sortingOrder = 3;
                    Limb14.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 0.4f;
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
                    Limb15.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin15.png");
                    Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh15.png").texture);
                    Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone15.png").texture);
                    Limb15.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage15.png").texture);
                    Limb15.transform.localPosition = new Vector3(-0.1428571f, -0.9714286f, -0.1f);
                    Limb15.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb15.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                    Limb15.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                    Limb15.GetComponent<SpriteRenderer>().sortingOrder = 4;
                    Limb15.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 0.4f;
                    Limb15.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                    Limb15.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                    Limb15.GetComponent<LimbBehaviour>().Health = 50f;
                    Limb15.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                    Limb15.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                    Limb15.GetComponent<LimbBehaviour>().Vitality = 2f;
                    Limb15.GetComponent<LimbBehaviour>().VitalParts = null;
                    Limb15.GetComponent<CirculationBehaviour>().IsPump = false;
                    Limb15.GetComponent<LimbBehaviour>().HasLungs = false;
                    Limb15.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                    Limb15.GetComponent<LimbBehaviour>().HasBrain = false;
                    GameObject Limb16 = Instantiate<GameObject>(person.Limbs[13].gameObject, person.Limbs[13].transform.parent);
                    var limbos16 = person.Limbs.ToList();
                    limbos16.Add(Limb16.GetComponent<LimbBehaviour>());
                    person.Limbs = limbos16.ToArray();
                    GameObject.Destroy(Limb16.GetComponent<HingeJoint2D>());
                    Limb16.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteSkin16.png");
                    Limb16.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteFlesh16.png").texture);
                    Limb16.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteBone16.png").texture);
                    Limb16.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Clay-Face/LimbSpriteDamage16.png").texture);
                    Limb16.transform.localPosition = new Vector3(-0.1428571f, -0.9714286f, 0.1f);
                    Limb16.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                    Limb16.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                    Limb16.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                    Limb16.GetComponent<SpriteRenderer>().sortingOrder = 5;
                    Limb16.GetComponent<LimbBehaviour>().BaseStrength = 8.5f * 0.4f;
                    Limb16.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                    Limb16.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                    Limb16.GetComponent<LimbBehaviour>().Health = 50f;
                    Limb16.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                    Limb16.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                    Limb16.GetComponent<LimbBehaviour>().Vitality = 2f;
                    Limb16.GetComponent<LimbBehaviour>().VitalParts = null;
                    Limb16.GetComponent<CirculationBehaviour>().IsPump = false;
                    Limb16.GetComponent<LimbBehaviour>().HasLungs = false;
                    Limb16.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                    Limb16.GetComponent<LimbBehaviour>().HasBrain = false;
                    int limbCount = 16;

                    Limb1.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                    var Limb1Joint = Limb1.GetComponent<LimbBehaviour>().Joint;
                    Limb1Joint.anchor = new Vector2(-0.1433777f, -0.2303208f);
                    Limb1Joint.autoConfigureConnectedAnchor = true; Limb1Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                    var lim1 = Limb1Joint.limits;
                    lim1.min = -58.33016f;
                    lim1.max = 25.2684f;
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
                    Limb2Joint.anchor = new Vector2(0.04329247f, -0.2600864f);
                    Limb2Joint.autoConfigureConnectedAnchor = true; Limb2Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                    var lim2 = Limb2Joint.limits;
                    lim2.min = -45f;
                    lim2.max = 45f;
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
                    Limb4.GetComponent<GoreStringBehaviour>().Other = Limb3.GetComponent<Rigidbody2D>();
                    var Limb4Joint = Limb4.GetComponent<LimbBehaviour>().Joint;
                    Limb4Joint.anchor = new Vector2(-0.01458479f, 0.1686856f);
                    Limb4Joint.autoConfigureConnectedAnchor = true; Limb4Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                    var lim4 = Limb4Joint.limits;
                    lim4.min = -45f;
                    lim4.max = 45f;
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
                    Limb5Joint.anchor = new Vector2(-0.001844347f, 0.0265497f);
                    Limb5Joint.autoConfigureConnectedAnchor = true; Limb5Joint.connectedBody = Limb4.GetComponent<Rigidbody2D>();
                    var lim5 = Limb5Joint.limits;
                    lim5.min = -90f;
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
                    Limb6Joint.anchor = new Vector2(-0.0003749728f, 0.1855637f);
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
                    Limb7Joint.anchor = new Vector2(-0.03070545f, 0.08602834f);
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
                    Limb8Joint.anchor = new Vector2(-0.0008550286f, 0.02549458f);
                    Limb8Joint.autoConfigureConnectedAnchor = true; Limb8Joint.connectedBody = Limb4.GetComponent<Rigidbody2D>();
                    var lim8 = Limb8Joint.limits;
                    lim8.min = -90f;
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
                    Limb9Joint.anchor = new Vector2(-0.001242161f, 0.1806746f);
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
                    Limb10Joint.anchor = new Vector2(-0.03158748f, 0.08988893f);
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
                    Limb11Joint.anchor = new Vector2(0.0006803274f, -0.0005685091f);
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
                    Limb12Joint.anchor = new Vector2(-0.02986062f, 0.3578157f);
                    Limb12Joint.autoConfigureConnectedAnchor = true; Limb12Joint.connectedBody = Limb11.GetComponent<Rigidbody2D>();
                    var lim12 = Limb12Joint.limits;
                    lim12.min = -135f;
                    lim12.max = 0f;
                    Limb12Joint.limits = lim12;
                    Limb12.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb15.GetComponent<ConnectedNodeBehaviour>(),
       Limb11.GetComponent<ConnectedNodeBehaviour>(),
   };
                    Limb12.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb15.GetComponent<CirculationBehaviour>(),
       Limb11.GetComponent<CirculationBehaviour>(),
   };
                    Limb12.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb15.GetComponent<LimbBehaviour>(),
       Limb11.GetComponent<LimbBehaviour>(),
   };
                    Limb12.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb15.GetComponent<SkinMaterialHandler>(),
       Limb11.GetComponent<SkinMaterialHandler>(),
   };
                    Limb12Joint.useLimits = true;
                    Limb13.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                    var Limb13Joint = Limb13.GetComponent<LimbBehaviour>().Joint;
                    Limb13Joint.anchor = new Vector2(-0.003741622f, 0.002924144f);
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
                    Limb14Joint.anchor = new Vector2(-0.02767205f, 0.3578908f);
                    Limb14Joint.autoConfigureConnectedAnchor = true; Limb14Joint.connectedBody = Limb13.GetComponent<Rigidbody2D>();
                    var lim14 = Limb14Joint.limits;
                    lim14.min = -135f;
                    lim14.max = 0f;
                    Limb14Joint.limits = lim14;
                    Limb14.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb16.GetComponent<ConnectedNodeBehaviour>(),
       Limb13.GetComponent<ConnectedNodeBehaviour>(),
   };
                    Limb14.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb16.GetComponent<CirculationBehaviour>(),
       Limb13.GetComponent<CirculationBehaviour>(),
   };
                    Limb14.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb16.GetComponent<LimbBehaviour>(),
       Limb13.GetComponent<LimbBehaviour>(),
   };
                    Limb14.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb16.GetComponent<SkinMaterialHandler>(),
       Limb13.GetComponent<SkinMaterialHandler>(),
   };
                    Limb14Joint.useLimits = true;
                    Limb15.GetComponent<LimbBehaviour>().Joint = Limb15.AddComponent<HingeJoint2D>();
                    Limb15.GetComponent<LimbBehaviour>().HasJoint = true;
                    Limb15.GetComponent<GoreStringBehaviour>().Other = Limb12.GetComponent<Rigidbody2D>();
                    var Limb15Joint = Limb15.GetComponent<LimbBehaviour>().Joint;
                    Limb15Joint.anchor = new Vector2(-0.01921773f, 0.2809603f);
                    Limb15Joint.autoConfigureConnectedAnchor = true; Limb15Joint.connectedBody = Limb12.GetComponent<Rigidbody2D>();
                    var lim15 = Limb15Joint.limits;
                    lim15.min = -45f;
                    lim15.max = 45f;
                    Limb15Joint.limits = lim15;
                    Limb15.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb12.GetComponent<ConnectedNodeBehaviour>(),
   };
                    Limb15.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb12.GetComponent<CirculationBehaviour>(),
   };
                    Limb15.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb12.GetComponent<LimbBehaviour>(),
   };
                    Limb15.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb12.GetComponent<SkinMaterialHandler>(),
   };
                    Limb15Joint.useLimits = true;
                    Limb16.GetComponent<LimbBehaviour>().Joint = Limb16.AddComponent<HingeJoint2D>();
                    Limb16.GetComponent<LimbBehaviour>().HasJoint = true;
                    Limb16.GetComponent<GoreStringBehaviour>().Other = Limb14.GetComponent<Rigidbody2D>();
                    var Limb16Joint = Limb16.GetComponent<LimbBehaviour>().Joint;
                    Limb16Joint.anchor = new Vector2(-0.0185914f, 0.2919749f);
                    Limb16Joint.autoConfigureConnectedAnchor = true; Limb16Joint.connectedBody = Limb14.GetComponent<Rigidbody2D>();
                    var lim16 = Limb16Joint.limits;
                    lim16.min = -45f;
                    lim16.max = 45f;
                    Limb16Joint.limits = lim16;
                    Limb16.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb14.GetComponent<ConnectedNodeBehaviour>(),
   };
                    Limb16.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb14.GetComponent<CirculationBehaviour>(),
   };
                    Limb16.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb14.GetComponent<LimbBehaviour>(),
   };
                    Limb16.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb14.GetComponent<SkinMaterialHandler>(),
   };
                    Limb16Joint.useLimits = true;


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

                    #endregion

                    Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"), 1.2f, true);
                    person.GetComponent<Fighter>().EnablePower();

                    if (person.transform.localScale.x > 0)
                    {
                        person.transform.localScale = Vector3.one;
                        person.transform.localScale *= 1.5f;
                    }
                    else
                    {
                        person.transform.localScale = new Vector3(-1, 1, 1);
                        person.transform.localScale *= 1.5f;
                    }

                    SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                    SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                    ClayFaceTransform.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Clayface.png"), true);
                    person.GetComponent<SpeedHealing>().EnablePower();
                    person.Limbs[1].GetComponent<ClayFaceTransform>().EnablePower();
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.ImmuneToDamage = true;
                        if (!limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                        }

                        if (!limb.GetComponent<AudioDistortionFilter>())
                        {
                            limb.gameObject.AddComponent<AudioDistortionFilter>();
                        }
                    }
                }
            });


            ModAPIPlus.CreateObject("Rod", "Nightwing's Escrima Sticks", "description", "Escrima Sticks", "Escrima Sticks", (Instance) =>
            {
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1;
                Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                Instance.AddComponent<ShieldBounce>();
            }, "2");

            ModAPIPlus.CreateObject("Freezeray", "Mr. Freeze's Freeze Gun", "The Freeze Gun used by Mr. Freeze. It freezes people.", "Freeze Gun", "Freeze Gun", (Instance) =>
            {
                Destroy(Instance.transform.FindChild("lichtjes").gameObject);
                var glow = new GameObject("Glow");
                glow.transform.parent = Instance.transform;
                glow.transform.position = Instance.transform.position;
                glow.transform.localRotation = Quaternion.identity;
                glow.transform.localScale = Vector2.one;
                glow.AddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Freeze Gun Glow.png");
                glow.layer = 10;
                glow.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                Destroy(Instance.GetComponent<DamagableMachineryBehaviour>());
                Instance.AddComponent<FreezeRay>().barrel = Instance.transform.FindChild("Barrel");
            }, "2", false);

            ModAPIPlus.CreateObject("Handcannon", "Batman's Pistol", "First appeared in Detective Comics #32, it is probably one of the least used gadgets by batman.", "Pistol", "Pistol", (Instance) =>
            {

            }, "2", false);

            ModAPIPlus.CreateObject("Rod", "Riddlers Cane", "The Infamous Question mark Cane of the Riddler.", "Riddlers Cane", "Riddlers Cane", (Instance) =>
            {
            }, "2");

            ModAPIPlus.CreateObject("Rod", "Harley's Hammer", "Harley's Cartoonishly Big Hammer", "Harleys Hammer", "Harleys Hammer", (Instance) =>
            {
            }, "2");

            ModAPIPlus.CreateObject("Sword", "Slades Sword", "The Sword of the infamous assassin Deathstroke", "Slades Sword", "Slades Sword", (Instance) =>
            {
            }, "2");

            ModAPIPlus.CreateObject("Brick", "Tibetan Monk Scroll", "Allowing someone to read the scroll will give them <b>fighting abilities.</b>", "Scroll", "Scroll", (Instance) =>
            {
                Instance.AddComponent<TibetanMonkScroll>().Icon = ModAPI.LoadSprite("Art/UI/Icons/Fight.png");
            }, "2");

            ModAPIPlus.CreateObject("Brick", "Batarang", "The iconic gadget used by batman!", "Batarang1", "Batarang", (Instance) =>
            {
                Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Weapon");
                Instance.GetComponent<BoxCollider2D>().size = new Vector2(0.1f, 0.1f);
                Instance.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                {
                   ModAPI.LoadSprite("Art/Objects/Batarang1.png"),
                   ModAPI.LoadSprite("Art/Objects/Batarang2.png"),
                   ModAPI.LoadSprite("Art/Objects/Batarang3.png"),
                   ModAPI.LoadSprite("Art/Objects/Batarang4.png"),
                   ModAPI.LoadSprite("Art/Objects/Batarang5.png")
                };

                Instance.AddComponent<Batarang>();
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            }, "2", false);

            ModAPIPlus.CreateObject("Brick", "Explosive Batarang", "The iconic explosive gadget used by batman!", "Batarang1", "Explosive Batarang", (Instance) =>
            {
                Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Weapon");
                Instance.GetComponent<BoxCollider2D>().size = new Vector2(0.1f, 0.1f);
                Instance.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                {
                   ModAPI.LoadSprite("Art/Objects/Batarang1.png"),
                   ModAPI.LoadSprite("Art/Objects/Batarang2.png"),
                   ModAPI.LoadSprite("Art/Objects/Batarang3.png"),
                   ModAPI.LoadSprite("Art/Objects/Batarang4.png"),
                   ModAPI.LoadSprite("Art/Objects/Batarang5.png")
                };

                Instance.AddComponent<ExplosiveBatarang>();
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            }, "2", false);

            ModAPIPlus.CreateObject("Brick", "Shock Gauntlent", "The Shock Gauntlent used by Batman.", "ShockGauntlet", "ShockGauntlet", (Instance) =>
            {
                Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Weapon");
                Instance.AddComponent<ShockGauntletGiver>().Icon = ModAPI.LoadSprite("Art/UI/Icons/ShockGauntlet.png");
            }, "2");

            ModAPIPlus.CreateObject("Brick", "Grappling Hook", "The grappling hook used by Batman.", "GrappleGun", "GrappleGun", (Instance) =>
            {
                Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Weapon");
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.2f;
                Instance.GetComponent<PhysicalBehaviour>().HoldingPositions[0] = new Vector2(-0.3f, -0.1f);

                var gr = Instance.AddComponent<GrapplingHook>();

                gr.grapple = ModAPI.LoadSprite("Art/Objects/GrappleGun.png");
                gr.empty = ModAPI.LoadSprite("Art/Objects/GrappleGunEmpty.png");
                gr.hook = ModAPI.LoadSprite("Art/Objects/Hook.png");
            }, "2");
        }
    }

    public class ThrusterHaver : MonoBehaviour, Messages.IUse
    {
        public bool InFlight = false;

        public PersonBehaviour person;

        GameObject SpriteLightFlash;
        public Sprite wings;
        float gravity;
        float ogbasestrength = 8.5f;
        public Color ThrustColor = new Color(0.2064f, 0.8f, 1, 4);
        public Color ThrustColor2 = new Color(0.377f, 0.8438f, 1f, 0.08f);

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
            SpriteLightFlash.GetComponent<ParticleSystem>().startColor = ThrustColor;
            SpriteLightFlash.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = ThrustColor2;
            SpriteLightFlash.transform.parent = transform;
            SpriteLightFlash.transform.localPosition = new Vector2(-0.1f, 0);
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash.transform.localRotation = Quaternion.Euler(0, 0, 70);
            }
            else
            {
                SpriteLightFlash.transform.localRotation = Quaternion.Euler(0, 0, 250);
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
                        limb.GetComponent<Rigidbody2D>().angularVelocity *= 0.98f;
                        limb.GetComponent<Rigidbody2D>().velocity *= 0.98f;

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
            }
            else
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

    public class FlameArm : Power, Messages.IUseContinuous
    {
        public FlamethrowerBehaviour flame;
        public Transform pos;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<FlameArm>();
            power.Name = "Flame Arm";
            power.icon = icon;

            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }

            power.flame = Limb.gameObject.AddComponent<FlamethrowerBehaviour>();
            GameObject flamethrowerPrefab = ModAPI.FindSpawnable("Flamethrower").Prefab;
            FlamethrowerBehaviour prefabFlame = flamethrowerPrefab.GetComponent<FlamethrowerBehaviour>();

            power.flame.particlePrefab = prefabFlame.particlePrefab;
            power.flame.Effect = FlamethrowerBehaviour.SprayEffect.Ignite;
            power.flame.Point = Limb.transform.position;
            power.flame.Range = prefabFlame.Range;
            power.flame.Angle = 0;
            power.flame.RayCount = prefabFlame.RayCount;
            power.flame.LayerMask = prefabFlame.LayerMask;
            power.flame.IgnitionSound = prefabFlame.IgnitionSound;
            var sound = Limb.gameObject.AddComponent<AudioSource>();
            sound.spatialBlend = 1;
            sound.volume = 2f;
            sound.loop = true;
            Limb.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            power.flame.IgnitionSource = sound;
            Limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            GameObject muzzle = new GameObject("Muzzle");
            muzzle.transform.parent = Limb.transform;
            muzzle.transform.position = Limb.transform.position + -Limb.transform.up * 0.3f;
            if (Limb.Person.transform.localScale.x > 0)
            {
                muzzle.transform.localRotation = Quaternion.Euler(0, 0, -90);
            }
            else
            {
                muzzle.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }

            power.flame.Muzzle = muzzle.transform;

            return power;
        }

        public void UseContinuous(ActivationPropagation activation)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up, 5);

            if (hit.collider.GetComponent<PhysicalBehaviour>())
            {
                hit.collider.GetComponent<PhysicalBehaviour>().Ignite();
            }
        }
    }

    public class ILikeToTouchPeople : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var person))
            {
                GetComponent<LimbBehaviour>().Person.Limbs[0].GetComponent<ClayFaceShapeShift>().LastHit = person.Person;
            }
        }
    }

    public class ClayFaceShapeShift : Power, Messages.IUse
    {
        bool transformed = false;
        bool transforming = false;
        public PersonBehaviour LastHit;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<ClayFaceShapeShift>();
            power.Name = "Clay Shapeshifting";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;

            foreach (var limb in Person.Limbs)
            {
                limb.gameObject.AddComponent<ILikeToTouchPeople>();
            }

            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                if (limb.GetComponent<SpriteMergerAnimator>())
                    return;
            if (transforming)
                return;

            if (GetComponent<LimbBehaviour>().Person.IsAlive() && LastHit != null && transformed != true)
            {
                transformed = true;
                Timtam.MakeCustomSkinAnimated(GetComponent<LimbBehaviour>().Person, Mod.Clay, false, true);
                StartCoroutine(Waitabitforthething());
            } else if (GetComponent<LimbBehaviour>().Person.IsAlive() && transformed == true)
            {
                transformed = false;
                transforming = true;
                Timtam.MakeCustomSkinAnimated(GetComponent<LimbBehaviour>().Person, Mod.Clay, false, true);
                StartCoroutine(Waitabit());
            }
        }

        public IEnumerator Waitabit()
        {
            yield return new WaitForSeconds(3);
            Timtam.MakeCustomSkinAnimated(GetComponent<LimbBehaviour>().Person, Mod.ClayFaceHuman, false, true);
            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.TryGetComponent<Cape>(out var cape))
                {
                    Destroy(cape.lineRenderer);
                    Destroy(cape.CapeCollarOBJ);
                    foreach (var point in cape.capePoints)
                    {
                        Destroy(point);
                    }
                    Destroy(cape);
                }
            }
            transforming = false;
        }

        public IEnumerator Waitabitforthething()
        {
            yield return new WaitForSeconds(3);
            if (LastHit != null)
            {
                foreach (var lim in LastHit.Limbs)
                {
                    foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                    {
                        if (limb.name == lim.name && !limb.GetComponent<SpriteMergerAnimator>())
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, lim.SkinMaterialHandler.renderer.sprite, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                            if (lim.gameObject.TryGetComponent<Cape>(out var cape))
                            {
                                Cape.CreateCapeForPerson(limb.Person, cape.capeTexture, cape.CapeCollar);
                            }
                        }
                    }
                }
            }
            else
            {
                Timtam.MakeCustomSkinAnimated(GetComponent<LimbBehaviour>().Person, ModAPIPlus.LimbSprites("Art/Skins/Clayface Human/"), false, true);
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    if (limb.TryGetComponent<Cape>(out var cape))
                    {
                        Destroy(cape.lineRenderer);
                        Destroy(cape.CapeCollarOBJ);
                        foreach (var point in cape.capePoints)
                        {
                            Destroy(point);
                        }
                        Destroy(cape);
                    }
                }
            }
        }
    }

    public class ClayFaceTransform : Power, Messages.IUse
    {
        bool IsBigGuy;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon,bool isbigguy)
        {
            var power = Limb.gameObject.AddComponent<ClayFaceTransform>();
            power.Name = "Clay Transformation";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Body;
            power.IsBigGuy = isbigguy;
            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (!IsBigGuy)
            {
                var neaw = Instantiate(ModAPI.FindSpawnable("[Nova's Batman Mod] Clay-Face").Prefab);
                CatalogBehaviour.PerformMod("[Nova's Batman Mod] Clay-Face", neaw);
                neaw.transform.position = GetComponent<LimbBehaviour>().Person.Limbs[2].transform.position;
                if (GetComponent<LimbBehaviour>().Person.transform.localScale.x > 0)
                {
                    neaw.transform.localScale = new Vector3(1.5f, 1.5f, 1);
                }
                else
                {
                    neaw.transform.localScale = new Vector3(-1.5f, 1.5f, 1);
                }
                neaw.transform.rotation = GetComponent<LimbBehaviour>().Person.Limbs[2].transform.rotation;
                Destroy(GetComponent<LimbBehaviour>().Person.gameObject);
            }
            else if (IsBigGuy && GetComponent<LimbBehaviour>().Person.IsAlive())
            {
                var neaw = Instantiate(ModAPI.FindSpawnable("[Nova's Batman Mod] Clay-Face Human Form").Prefab);
                CatalogBehaviour.PerformMod("[Nova's Batman Mod] Clay-Face Human Form", neaw);
                neaw.transform.position = GetComponent<LimbBehaviour>().Person.Limbs[2].transform.position;
                if (GetComponent<LimbBehaviour>().Person.transform.localScale.x > 0)
                {
                    neaw.transform.localScale = Vector3.one;
                }
                else
                {
                    neaw.transform.localScale = new Vector3(-1, 1, 1);
                }
                neaw.transform.rotation = GetComponent<LimbBehaviour>().Person.Limbs[2].transform.rotation;
                neaw.GetComponent<PersonBehaviour>().Consciousness = GetComponent<LimbBehaviour>().Person.Consciousness;
                neaw.GetComponent<PersonBehaviour>().AdrenalineLevel = GetComponent<LimbBehaviour>().Person.AdrenalineLevel;
                neaw.GetComponent<PersonBehaviour>().BrainDamaged = GetComponent<LimbBehaviour>().Person.BrainDamaged;
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    foreach (var otherlimb in neaw.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (limb.name == otherlimb.name)
                        {
                            otherlimb.Health = limb.Health;
                            if (limb.Broken)
                            {
                                otherlimb.BreakBone();
                            }
                            otherlimb.Numbness = limb.Numbness;
                        }
                    }
                }
                Destroy(GetComponent<LimbBehaviour>().Person.gameObject);
            }
        }
    }

    public class GrapplingHook : MonoBehaviour, Messages.IUse
    {
        public Sprite grapple;
        public Sprite empty;
        public Sprite hook;

        private DistanceJoint2D grappleJoint;
        private Rigidbody2D rb;
        private LineRenderer grappleLine;
        private Vector2 anchorPoint;

        public GameObject Hook;
        private float lastDistance;

        public void OnDestroy()
        {
            Destroy(Hook);
            Destroy(grappleJoint);
        }

        public void Awake()
        {
            rb = GetComponent<Rigidbody2D>();

            grappleLine = gameObject.AddComponent<LineRenderer>();
            grappleLine.startWidth = 0.02f;
            grappleLine.endWidth = 0.02f;
            grappleLine.material = ModAPI.FindMaterial("Sprites-Default");
            grappleLine.startColor = Color.black;
            grappleLine.endColor = Color.black;
            grappleLine.positionCount = 0;
        }

        public void OnJointBreak2D(Joint2D brokenJoint)
        {
            Destroy(Hook);
        }

        public void Update()
        {
            if (grappleJoint != null)
            {
                if (GetComponent<SpriteRenderer>().sprite != empty)
                {
                    GetComponent<SpriteRenderer>().sprite = empty;
                    GetComponent<PhysicalBehaviour>().RefreshOutline();
                }
                grappleLine.positionCount = 2;
                grappleLine.SetPosition(0, transform.position);
                grappleLine.SetPosition(1, grappleJoint.connectedBody.transform.TransformPoint(grappleJoint.connectedAnchor));

                float currentDistance = Vector2.Distance(transform.position, grappleJoint.connectedBody.transform.TransformPoint(grappleJoint.connectedAnchor));
                if (grappleJoint.distance > currentDistance * 0.95f)
                {
                    grappleJoint.distance = currentDistance;

                    if (Mathf.Abs(lastDistance - currentDistance) >= 0.1f)
                    {
                        StartCoroutine(PlaySound(Mod.Click));
                        lastDistance = currentDistance;
                    }
                }
            }
            else
            {
                if (GetComponent<SpriteRenderer>().sprite != grapple)
                {
                    GetComponent<SpriteRenderer>().sprite = grapple;
                    GetComponent<PhysicalBehaviour>().RefreshOutline();
                }
                grappleLine.positionCount = 0;
            }
        }

        public void Use(ActivationPropagation activation)
        {
            if (grappleJoint != null)
            {
                Destroy(grappleJoint);
                Destroy(Hook);
                grappleLine.positionCount = 0;
                StartCoroutine(PlaySound(Mod.Ungrapple));
            }
            else
            {
                Vector2 origin = transform.position;
                Vector2 direction = transform.right;
                if (transform.localScale.x < 0)
                {
                    direction = -transform.right;
                }
                float maxDistance = 100f;

                RaycastHit2D hit = Physics2D.Raycast(origin, direction, maxDistance);

                if (hit.collider != null && hit.rigidbody != null && !hit.collider.name.Contains("Cape"))
                {
                    StartCoroutine(PlaySound(Mod.Grapple));

                    var hooko = new GameObject("Hook");
                    hooko.transform.localScale = transform.localScale;
                    if (hit.rigidbody.bodyType != RigidbodyType2D.Static)
                    {
                        hooko.transform.parent = hit.transform;
                    }
                    hooko.transform.position = hit.point;
                    hooko.transform.rotation = transform.rotation;
                    var sr = hooko.AddComponent<SpriteRenderer>();
                    sr.sprite = hook;
                    sr.sortingLayerName = hit.collider.GetComponent<SpriteRenderer>().sortingLayerName;
                    sr.sortingOrder = hit.collider.GetComponent<SpriteRenderer>().sortingOrder + 1;
                    Hook = hooko;
                    grappleJoint = gameObject.AddComponent<DistanceJoint2D>();
                    grappleJoint.connectedBody = hit.rigidbody;
                    grappleJoint.maxDistanceOnly = true;
                    grappleJoint.enableCollision = true;
                    grappleJoint.breakForce = 2500;
                    grappleJoint.autoConfigureDistance = false;
                    grappleJoint.distance = Vector2.Distance(transform.position, hit.point);

                    anchorPoint = hit.point;
                    grappleJoint.connectedAnchor = hit.transform.InverseTransformPoint(hit.point);

                    grappleLine.positionCount = 2;
                    grappleLine.SetPosition(0, transform.position);
                    grappleLine.SetPosition(1, anchorPoint);

                    lastDistance = grappleJoint.distance;
                }
            }
        }

        private IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 5f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }
    }

    public class TibetanMonkScroll : MonoBehaviour
    {
        public Sprite Icon;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb))
            {
                if (!limb.Person.GetComponent<Fighter>())
                {
                    Fighter.SetPower(limb.Person, Icon);
                    limb.Person.GetComponent<Fighter>().EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class ShockGauntletGiver : MonoBehaviour
    {
        public Sprite Icon;

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb) && col.collider.name.Contains("LowerArm"))
            {
                if (!limb.GetComponent<ShockGauntlet>())
                {
                    ShockGauntlet.SetPower(limb.Person, limb, Icon);
                    limb.GetComponent<ShockGauntlet>().EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class OGSprite : MonoBehaviour
    {
        public Sprite OGsprite;

        public void Start()
        {
            if (OGsprite != null)
                return;

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                Texture2D originalTexture = spriteRenderer.sprite.texture;
                Texture2D textureCopy = new Texture2D(originalTexture.width, originalTexture.height, originalTexture.format, originalTexture.mipmapCount > 1);
                textureCopy.SetPixels(originalTexture.GetPixels());
                textureCopy.Apply();

                OGsprite = Sprite.Create(textureCopy, spriteRenderer.sprite.rect, spriteRenderer.sprite.pivot, spriteRenderer.sprite.pixelsPerUnit);
            }
        }
    }

    public class ShockGauntlet : Power
    {
        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<ShockGauntlet>();
            power.Name = "Shock Gauntlent";
            power.icon = icon;
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }

            return power;
        }

        IEnumerator WaitAndEnableElectrifiability()
        {
            yield return new WaitForSeconds(2);

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                limb.PhysicalBehaviour.ForceNoCharge = false;
            }
        }

        public override void EnablePower()
        {
            base.EnablePower();

            if (!GetComponent<OGSprite>())
            {
                gameObject.AddComponent<OGSprite>();
                SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer != null && spriteRenderer.sprite != null)
                {
                    Texture2D originalTexture = spriteRenderer.sprite.texture;
                    Texture2D textureCopy = new Texture2D(originalTexture.width, originalTexture.height, originalTexture.format, originalTexture.mipmapCount > 1);
                    textureCopy.SetPixels(originalTexture.GetPixels());
                    textureCopy.Apply();

                    GetComponent<OGSprite>().OGsprite = Sprite.Create(textureCopy, spriteRenderer.sprite.rect, spriteRenderer.sprite.pivot, spriteRenderer.sprite.pixelsPerUnit);
                }
            }
            GetComponent<SpriteRenderer>().sprite = GetComponent<OGSprite>().OGsprite;

            GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(GetComponent<SpriteRenderer>().sprite, Mod.ShockGauntletSprite, GetComponent<SpriteRenderer>().material, false, false);
        }

        public override void DisablePower()
        {
            var Limb = GetComponent<LimbBehaviour>();
            Limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Limb.GetComponent<SpriteRenderer>().sprite, GetComponent<OGSprite>().OGsprite, Limb.GetComponent<SpriteRenderer>().material, false, false);
            base.DisablePower();
        }

        public void OnDestroy()
        {
            var Limb = GetComponent<LimbBehaviour>();

            Limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Limb.GetComponent<SpriteRenderer>().sprite, GetComponent<OGSprite>().OGsprite, Limb.GetComponent<SpriteRenderer>().material, false, false);
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            if (!Enabled)
                return;

            Vector2 relativeVelocity = collision.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * 3;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 6)
            {
                Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - collision.rigidbody.position).normalized;

                float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                if (dotProduct > 0)
                {
                    collision.gameObject.GetComponent<Rigidbody2D>().velocity = -relativeVelocity.normalized * impactStrength;

                    CameraShakeBehaviour.main.Shake(2, base.transform.position);

                    if (collision.gameObject.GetComponent<PhysicalBehaviour>())
                    {
                        foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            limb.PhysicalBehaviour.ForceNoCharge = true;
                        }
                        StartCoroutine(WaitAndEnableElectrifiability());
                        collision.gameObject.GetComponent<PhysicalBehaviour>().charge += 5;
                        ModAPI.CreateParticleEffect("HugeZap", collision.contacts[0].point);
                    }
                }

            }
        }
    }

    public class ExplosiveBatarang : MonoBehaviour, Messages.IUse
    {
        private Rigidbody2D rigidbody;
        private float additionalForce = 25f;
        bool canUse = true;
        bool Explosive = false;
        FixedJoint2D Joint;
        GripBehaviour holder;
        GameObject ExplosiveActive;
        bool activated;

        public IEnumerator WaitForASec()
        {
            canUse = false;
            yield return new WaitForSeconds(0.3f);
            canUse = true;
        }

        public void Use(ActivationPropagation activation)
        {
            Explosive = !Explosive;

            if (Explosive == true)
            {
                ExplosiveActive.SetActive(true);
            }
            else
            {
                ExplosiveActive.SetActive(false);
            }
        }

        public IEnumerator ToggleSpriteRenderer(GameObject obj)
        {
            var spriteRenderer = obj.GetComponent<SpriteRenderer>();
            while (true)
            {
                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = !spriteRenderer.enabled;
                }
                yield return new WaitForSeconds(0.3f);
            }
        }

        public void Start()
        {
            var thing = new GameObject("ExplosionThingy");
            thing.transform.parent = transform;
            thing.transform.localPosition = Vector3.zero;
            thing.transform.localScale = Vector3.one;
            thing.transform.localRotation = Quaternion.identity;
            var sr = thing.AddComponent<SpriteRenderer>();
            sr.sprite = Mod.Explosive;

            sr.sortingLayerName = GetComponent<SpriteRenderer>().sortingLayerName;
            sr.sortingOrder = GetComponent<SpriteRenderer>().sortingOrder + 1;

            var thing2 = new GameObject("ExplosionLight");
            thing2.transform.parent = transform;
            thing2.transform.localPosition = Vector3.zero;
            thing2.transform.localScale = Vector3.one;
            thing2.transform.localRotation = Quaternion.identity;
            
            var sr2 = thing2.AddComponent<SpriteRenderer>();
            sr2.sprite = Mod.Pixel;
            sr2.sortingLayerName = GetComponent<SpriteRenderer>().sortingLayerName;
            sr2.sortingOrder = thing.GetComponent<SpriteRenderer>().sortingOrder + 1;
            sr2.material = ModAPI.FindMaterial("VeryBright");

            thing2.SetActive(false);

            ExplosiveActive = thing2;
            StartCoroutine(ToggleSpriteRenderer(ExplosiveActive));
            rigidbody = gameObject.GetComponent<Rigidbody2D>();
            rigidbody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            var phys = gameObject.GetComponent<PhysicalBehaviour>();
            phys.ForceContinuous = true;
        }

        public void FixedUpdate()
        {
            if (rigidbody != null)
            {
                float velocityMagnitude = rigidbody.velocity.magnitude;
                float angularVelocityIncrease = velocityMagnitude * 10f;

                rigidbody.angularVelocity += angularVelocityIncrease;
            }
        }

        public void Throw(Vector2 direction)
        {
            var mass = rigidbody.mass;
            var force = direction.normalized * mass * additionalForce;

            var rotation = Quaternion.LookRotation(Vector3.forward, direction);
            transform.rotation = rotation;
            rigidbody.AddForce(force, ForceMode2D.Impulse);
        }

        public void OnDrop(GripBehaviour Gripper)
        {
            StartCoroutine(WaitForASec());
            holder = null;
            Throw(-Gripper.transform.up);
        }

        public void OnGripped(GripBehaviour formerGripper)
        {
            Explosive = true;
            
            ExplosiveActive.SetActive(true);
            
            if (Joint != null)
            {
                Destroy(Joint);
            }
            canUse = false;
            holder = formerGripper;
            rigidbody.velocity = Vector3.zero;
        }

        public void OnJointBreak2D(Joint2D brokenJoint)
        {
            if (brokenJoint.connectedBody.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
            {
                foreach (var limbs in limb.Person.Limbs)
                {
                    if (holder.GetComponent<LimbBehaviour>().Person != limb.Person)
                        Physics2D.IgnoreCollision(limbs.GetComponent<Collider2D>(), gameObject.GetComponent<Collider2D>(), false);
                }
            }

            Joint = null;
        }

        public IEnumerator ChangeBreakForce()
        {
            yield return new WaitForSeconds(0.2f);
            Joint.breakForce = 150;
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.relativeVelocity.magnitude > 6 && Joint == null)
            {
                Joint = gameObject.AddComponent<FixedJoint2D>();
                Joint.connectedBody = collision.rigidbody;
                StartCoroutine(ChangeBreakForce());
                GetComponent<Rigidbody2D>().velocity = collision.otherRigidbody.velocity;
                if (Explosive && activated == false)
                {
                    activated = true;
                    StartCoroutine(Explode());
                }
                if (collision.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    limb.SkinMaterialHandler.AddDamagePoint(DamageType.Stab, Vector2.Lerp(collision.collider.transform.position, gameObject.transform.position, 0.5f), collision.relativeVelocity.magnitude);
                    limb.Damage(collision.relativeVelocity.magnitude);
                    ModAPI.CreateParticleEffect("BloodExplosion", collision.contacts[0].point).GetComponent<ParticleSystem>().startColor = limb.CirculationBehaviour.GetComputedColor();
                    foreach (var limbs in limb.Person.Limbs)
                    {
                        if(limb.GetComponent<Collider2D>())
                            Physics2D.IgnoreCollision(limbs.GetComponent<Collider2D>(), gameObject.GetComponent<Collider2D>(), true);
                    }
                }
            }
        }

        public IEnumerator Explode()
        {
            ExplosiveActive.SetActive(true);
            ExplosiveActive.GetComponent<SpriteRenderer>().enabled = true;

            StartCoroutine(PlaySound(Mod.BatarangCharge));

            yield return new WaitForSeconds(2f);

            ExplosionCreator.Explode(transform.position, 5);

            Destroy(gameObject);
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 5f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }
    }

    public class Batarang : MonoBehaviour, Messages.IOnDrop, Messages.IOnGripped
    {
        private Rigidbody2D rigidbody;
        private float additionalForce = 25f;
        bool canUse = true;
        FixedJoint2D Joint;
        GripBehaviour holder;

        public IEnumerator WaitForASec()
        {
            canUse = false;
            yield return new WaitForSeconds(0.3f);
            canUse = true;
        }

        public void Start()
        {
            rigidbody = gameObject.GetComponent<Rigidbody2D>();
            rigidbody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            var phys = gameObject.GetComponent<PhysicalBehaviour>();
            phys.ForceContinuous = true;
        }

        public void FixedUpdate()
        {
            if (rigidbody != null)
            { 
                float velocityMagnitude = rigidbody.velocity.magnitude;
                float angularVelocityIncrease = velocityMagnitude * 10f;

                rigidbody.angularVelocity += angularVelocityIncrease;
            }
        }

        public void Throw(Vector2 direction)
        {
            var mass = rigidbody.mass;
            var force = direction.normalized * mass * additionalForce;

            var rotation = Quaternion.LookRotation(Vector3.forward, direction);
            transform.rotation = rotation;
            rigidbody.AddForce(force, ForceMode2D.Impulse);
        }

        public void OnDrop(GripBehaviour Gripper)
        {
            StartCoroutine(WaitForASec());
            holder = null;
            Throw(-Gripper.transform.up);
        }

        public void OnGripped(GripBehaviour formerGripper)
        {
            if (Joint != null)
            {
                Destroy(Joint);
            }
            canUse = false;
            holder = formerGripper;
            rigidbody.velocity = Vector3.zero;
        }

        public void OnJointBreak2D(Joint2D brokenJoint)
        {
            if (brokenJoint.connectedBody.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
            {
                foreach (var limbs in limb.Person.Limbs)
                {
                    if(holder.GetComponent<LimbBehaviour>().Person != limb.Person)
                        Physics2D.IgnoreCollision(limbs.GetComponent<Collider2D>(), gameObject.GetComponent<Collider2D>(), false);
                }
            }

            Joint = null;
        }

        public IEnumerator ChangeBreakForce()
        {
            yield return new WaitForSeconds(0.2f);
            Joint.breakForce = 150;
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.relativeVelocity.magnitude > 6 && Joint == null)
            {
                Joint = gameObject.AddComponent<FixedJoint2D>();
                Joint.connectedBody = collision.rigidbody;
                StartCoroutine(ChangeBreakForce());
                GetComponent<Rigidbody2D>().velocity = collision.otherRigidbody.velocity;
                if (collision.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    limb.SkinMaterialHandler.AddDamagePoint(DamageType.Stab, Vector2.Lerp(collision.collider.transform.position, gameObject.transform.position, 0.5f), collision.relativeVelocity.magnitude);
                    limb.Damage(collision.relativeVelocity.magnitude);
                    ModAPI.CreateParticleEffect("BloodExplosion", collision.contacts[0].point).GetComponent<ParticleSystem>().startColor = limb.CirculationBehaviour.GetComputedColor();
                    foreach (var limbs in limb.Person.Limbs)
                    {
                        Physics2D.IgnoreCollision(limbs.GetComponent<Collider2D>(), gameObject.GetComponent<Collider2D>(), true);
                    }
                }
            }
        }
    }

    public class TheActualIceCube : MonoBehaviour
    {
        public PersonBehaviour Person;
    }

    public class IceCube : MonoBehaviour
    {
        public float Size = 0.1f;
        GameObject Icecube;

        public void Start()
        {
            Icecube = ModAPI.CreatePhysicalObject("IceCube", Mod.IceFull);
            Icecube.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Ice");
            Icecube.GetComponent<PhysicalBehaviour>().Deletable = false;
            var sr = Icecube.GetComponent<SpriteRenderer>();
            Icecube.AddComponent<TheActualIceCube>().Person = GetComponent<LimbBehaviour>().Person;
            sr.sprite = Mod.Ice;
            sr.sortingLayerName = "Top";
            sr.sortingOrder = 1000;
            Icecube.layer = 9;
            Icecube.transform.position = transform.position;
            Icecube.transform.rotation = transform.rotation;
            Icecube.transform.localScale = Vector3.one * Size;

            Icecube.AddComponent<FixedJoint2D>().connectedBody = GetComponent<Rigidbody2D>();
            Icecube.GetComponent<FixedJoint2D>().autoConfigureConnectedAnchor = false;

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                Physics2D.IgnoreCollision(Icecube.GetComponent<Collider2D>(), limb.GetComponent<Collider2D>(), true);

                if (limb.TryGetComponent<HingeJoint2D>(out var joint))
                {
                    var originalLimits = joint.limits;
                    bool originalUseLimits = joint.useLimits;

                    var currentAngle = joint.jointAngle;
                    joint.useLimits = true;
                    joint.limits = new JointAngleLimits2D { min = currentAngle, max = currentAngle };

                    limb.gameObject.AddComponent<JointLocker>().Initialize(joint, originalLimits, originalUseLimits, new JointAngleLimits2D { min = currentAngle, max = currentAngle }, limb.BaseStrength);
                }
            }
        }

        public void OnDestroy()
        {
            Destroy(Icecube);

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.TryGetComponent<HingeJoint2D>(out var joint))
                {
                    limb.gameObject.GetComponent<JointLocker>().UnlockJoint();
                }
            }
        }

        public void FixedUpdate()
        {
            Icecube.transform.localScale = Vector3.one * Size;
            Icecube.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
            GetComponent<LimbBehaviour>().Person.ShockLevel = -1;
            GetComponent<LimbBehaviour>().Person.Consciousness = -1;
            if ((Time.fixedDeltaTime * 0.01f * GetComponent<PhysicalBehaviour>().Temperature / 6) >= 0)
                Size -= Time.fixedDeltaTime * 0.01f * GetComponent<PhysicalBehaviour>().Temperature / 6;
        }

        public void Update()
        {
            if (Size <= 0)
            {
                Destroy(GetComponent<IceCube>());
            }
        }
    }

    public class JointLocker : MonoBehaviour
    {
        private HingeJoint2D joint;
        private JointAngleLimits2D originalLimits;
        private bool originalUseLimits;
        private JointAngleLimits2D limits;
        bool dchange = true;
        float baseStrength;

        public void Initialize(HingeJoint2D joint, JointAngleLimits2D limits, bool useLimits, JointAngleLimits2D locklimits, float baseStrength)
        {
            this.joint = joint;
            this.originalLimits = limits;
            this.originalUseLimits = useLimits;
            this.limits = locklimits;
            this.baseStrength = baseStrength;
        }

        public void Update()
        {
            GetComponent<LimbBehaviour>().enabled = false;
            if (dchange)
            {
                GetComponent<LimbBehaviour>().BaseStrength = 0;
                joint.limits = limits;
                joint.useLimits = true;
            }

        }

        public void UnlockJoint()
        {
            dchange = false;
            GetComponent<LimbBehaviour>().enabled = true;
            GetComponent<LimbBehaviour>().BaseStrength = baseStrength;
            if (joint != null)
            {
                joint.useLimits = originalUseLimits;
                joint.limits = originalLimits;
            }
            if (name.Contains("UpperArm"))
            {

            }
            Destroy(this);
        }
    }
    
    public class FreezeRay : MonoBehaviour
    {
        public Transform barrel;

        public void FixedUpdate()
        {
            var phys = GetComponent<PhysicalBehaviour>();
            if (phys.IsBeingUsedContinuously())
            {
                RaycastHit2D hit = Physics2D.Raycast(barrel.transform.position, barrel.transform.right);

                if (transform.localScale.x > 0)
                {
                    hit = Physics2D.Raycast(barrel.transform.position, barrel.transform.right);
                }
                else
                {
                    hit = Physics2D.Raycast(barrel.transform.position, -barrel.transform.right);
                }
                    

                if (hit.collider.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (limb.Person.Limbs[2].TryGetComponent<IceCube>(out var ic))
                    {
                        ic.Size += Time.fixedDeltaTime * 0.3f;
                    }else
                    {
                        limb.Person.Limbs[2].gameObject.AddComponent<IceCube>();
                    }
                }else if (hit.collider.TryGetComponent<TheActualIceCube>(out var ice))
                {
                    ice.Person.Limbs[2].gameObject.GetComponent<IceCube>().Size += Time.fixedDeltaTime * 0.3f;
                    ice.Person.Limbs[2].gameObject.GetComponent<PhysicalBehaviour>().Temperature -= 10f;
                }
            }
        }

    }

    public class FearToxinArm : Power
    {
        List<PersonBehaviour> affected = new List<PersonBehaviour>();
        public static Power SetPower(PersonBehaviour person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<FearToxinArm>();
            power.icon = icon;
            power.Name = "Fear Toxin Arm";
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }
            var ogcol = TargetLimb.gameObject.GetComponent<BoxCollider2D>();
            var col = TargetLimb.gameObject.AddComponent<BoxCollider2D>();
            col.size = col.size = ogcol.size * Vector2.one * 0.9f;
            col.offset = new Vector2(0, -0.1f);
            col.isTrigger = true;
            return power;
        }

        public void OnTriggerEnter2D(Collider2D col)
        {
            if (Enabled)
            {
                if (col.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    var thisVelocity = GetComponent<Rigidbody2D>().velocity;
                    var otherVelocity = col.attachedRigidbody.velocity;

                    var averageMagnitude = (thisVelocity.magnitude + otherVelocity.magnitude) / 2;

                    if (averageMagnitude > 3)
                    {
                        if (limb.Person == GetComponent<LimbBehaviour>().Person)
                        {
                            return;
                        }

                        var splat = ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position);
                        foreach (ParticleSystem sys in splat.GetComponentsInChildren<ParticleSystem>())
                        {
                            sys.startColor = ColorPlus.Orange;
                        }

                        if (!affected.Contains(limb.Person))
                        {
                            affected.Add(limb.Person);
                            StartCoroutine(Fear(limb.Person));
                        }
                    }
                }
            }
        }

        public IEnumerator Fear(PersonBehaviour person)
        {
            person.OverridePoseIndex = 5;
            person.ActivePose.AnimationSpeedMultiplier = 3;
            person.ActivePose.ShouldStandUpright = true;
            yield return new WaitForSeconds(5);

            person.ActivePose.AnimationSpeedMultiplier = 1;
            person.OverridePoseIndex = -1;
            affected.Remove(person);
        }
    }

    public class ShieldModeSwitch2 : MonoBehaviour, Messages.IOnDrop, Messages.IOnGripped, Messages.IUse
    {
        public Sprite SideView;
        public Sprite FrontView;

        GripBehaviour gripBehaviour;

        public void Use(ActivationPropagation activation)
        {
            if (GetComponent<SpriteRenderer>().sprite == FrontView)
            {
                GetComponent<SpriteRenderer>().sprite = SideView;
                GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                GetComponent<PhysicalBehaviour>().RefreshOutline();
                Destroy(GetComponent<Collider2D>());
                gameObject.FixColliders();
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = FrontView;
                GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                GetComponent<PhysicalBehaviour>().RefreshOutline();
                Destroy(GetComponent<Collider2D>());
                gameObject.FixColliders();
            }
        }

        public void OnDrop(GripBehaviour gripper)
        {
            gripBehaviour = null;
        }

        public void OnGripped(GripBehaviour gripper)
        {
            gripBehaviour = gripper;
        }

        public void FixedUpdate()
        {
            if (gripBehaviour != null)
            {
                foreach (var col in GetComponents<Collider2D>())
                {
                    foreach (var limb in gripBehaviour.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (limb.GetComponent<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(col, limb.GetComponent<Collider2D>(), true);
                        }
                    }
                }
            }

        }
    }

    public class ShieldModeSwitch : MonoBehaviour, Messages.IOnDrop, Messages.IOnGripped, Messages.IUse
    {
        public Sprite SideView;
        public Sprite FrontView;

        GripBehaviour gripBehaviour;

        public void Use(ActivationPropagation activation)
        {
            if (GetComponent<SpriteRenderer>().sprite == SideView)
            {
                GetComponent<SpriteRenderer>().sprite = FrontView;
                GetComponent<PhysicalBehaviour>().RefreshOutline();
                Destroy(GetComponent<Collider2D>());
                gameObject.AddComponent<CircleCollider2D>();
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = SideView;
                GetComponent<PhysicalBehaviour>().RefreshOutline();
                Destroy(GetComponent<Collider2D>());
                gameObject.AddComponent<PolygonCollider2D>();
            }
        }

        public void OnDrop(GripBehaviour gripper)
        {
            gripBehaviour = null;
        }

        public void OnGripped(GripBehaviour gripper)
        {
            gripBehaviour = gripper;
        }

        public void FixedUpdate()
        {
            if (gripBehaviour != null)
            {
                foreach (var col in GetComponents<Collider2D>())
                {
                    foreach (var limb in gripBehaviour.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (limb.GetComponent<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(col, limb.GetComponent<Collider2D>(), true);
                        }
                    }
                }
            }

        }
    }

    public class ShieldBounce : MonoBehaviour, Messages.IOnDrop, Messages.IOnGripped
    {
        private Rigidbody2D rigidbody;
        private float additionalForce = 35f;
        private GripBehaviour targetGrip;
        private int remainingHits = 3;
        private float activationDistance = 2f;
        Vector2 directionToGrip;
        bool canBounce = true;
        bool canUse = true;
        bool canRicochet = true;

        public IEnumerator WaitForASec()
        {
            canUse = false;
            yield return new WaitForSeconds(0.3f);
            canUse = true;
        }

        public IEnumerator WaitForASecRicochet()
        {
            canRicochet = false;
            yield return new WaitForSeconds(0.3f);
            canRicochet = true;
        }

        public void Start()
        {
            rigidbody = gameObject.GetComponent<Rigidbody2D>();
            rigidbody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            var phys = gameObject.GetComponent<PhysicalBehaviour>();
            phys.ForceContinuous = true;
        }

        public void Throw(Vector2 direction)
        {
            var mass = rigidbody.mass;
            var force = direction.normalized * mass * additionalForce;

            var rotation = Quaternion.LookRotation(Vector3.forward, direction);
            transform.rotation = rotation;
            rigidbody.AddForce(force, ForceMode2D.Impulse);
        }

        public void OnDrop(GripBehaviour Gripper)
        {
            StartCoroutine(WaitForASec());
            targetGrip = Gripper;

            canBounce = true;

            Throw(-Gripper.transform.up);
        }

        public void OnGripped(GripBehaviour formerGripper)
        {
            canUse = false;
            targetGrip = formerGripper;

            remainingHits = 4;
            rigidbody.velocity = Vector3.zero;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (canBounce == false || canRicochet == false)
                return;

            if (remainingHits > 0)
            {
                remainingHits -= 1;
            }
            
            directionToGrip = (targetGrip.transform.position - transform.position).normalized;

            if (remainingHits > 0 && targetGrip != null && !targetGrip.isHolding)
            {
                RedirectToGrip();
            }
        }
        
        private void RedirectToGrip()
        {

            directionToGrip = (targetGrip.transform.position - transform.position).normalized;
            rigidbody.velocity = directionToGrip * rigidbody.velocity.magnitude * 2;
            StartCoroutine(WaitForASecRicochet());
        }

        private void Update()
        {
            if (targetGrip != null)
            {
                directionToGrip = (targetGrip.transform.position - transform.position).normalized;
            }
            if (remainingHits == 0)
            {
                targetGrip = null;
            }
            if (targetGrip != null && remainingHits > 0 && canBounce && canUse)
            {
                if (Vector2.Distance(transform.position, targetGrip.transform.position) <= activationDistance)
                {
                    transform.position = targetGrip.transform.position;
                    targetGrip.Use(new ActivationPropagation());
                    remainingHits = 4;
                    canBounce = false;
                    StartCoroutine(WaitForASec());
                }
            }
        }
    }

    public class PowerMenuChecker : MonoBehaviour
    {
        public DialogBox CheckAndDisplayPowerMenus()
        {
            var root = transform.root;

            var powerMenus = root.GetComponentsInChildren<PowerMenu>();
            DialogBox dialogBox = DialogBoxManager.Dialog("<b>Power Menus</b>", buttons());
            dialogBox.DialogButtonPrefab.GetComponentInChildren<TextMeshProUGUI>().autoSizeTextContainer = true;
            var delt = dialogBox.DialogButtonPrefab.GetComponentInChildren<TextMeshProUGUI>().gameObject.GetComponent<RectTransform>().sizeDelta;
            dialogBox.DialogButtonPrefab.GetComponentInChildren<TextMeshProUGUI>().gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(delt.x *= 0.8f, delt.y *= 0.9f);
            return dialogBox;
        }

        public DialogButton[] buttons()
        {
            List<DialogButton> buttons = new List<DialogButton>();

            var root = transform.root;

            var powerMenus = root.GetComponentsInChildren<PowerMenu>();

            if (powerMenus.Length > 0)
            {
                foreach (var powerMenu in powerMenus)
                {
                    string objectName = powerMenu.gameObject.name;

                    if (objectName == "LowerArmFront")
                    {
                        buttons.Add(new DialogButton($"<b><size=25>Front Arm</b>", true, new UnityAction[1]
                        {
                            () => powerMenu.ui.SetActive(true)
                        }));
                    }
                    else if (objectName == "LowerArm")
                    {
                        buttons.Add(new DialogButton($"<b><size=25>Back Arm</b>", true, new UnityAction[1]
                        {
                            () => powerMenu.ui.SetActive(true)
                        }));
                    }
                    else if (objectName == "UpperBody")
                    {
                        buttons.Add(new DialogButton($"<b><size=25>Body</b>", true, new UnityAction[1]
                        {
                            () => powerMenu.ui.SetActive(true)
                        }));
                    }else
                    {
                        buttons.Add(new DialogButton($"<b><size=25>{objectName}</b>", true, new UnityAction[1]
                        {
                            () => powerMenu.ui.SetActive(true)
                        }));
                    }
                }
            }
            var internalmenu = root.GetComponent<InternalPowerMenu>();
            if (internalmenu != null)
            {
                buttons.Add(new DialogButton($"<b><size=23>Internal</b>", true, new UnityAction[1]
                {
                    () => internalmenu.ui.SetActive(true)
                }));
            }

            buttons.Add(new DialogButton($"<b><size=25>Cancel</b>", true, new UnityAction[1]
            {
                () => Debug.Log("closed")
            }));

            return buttons.ToArray();
        }
    }

    public class FighterLimb : MonoBehaviour
    {
        public bool CanFight = false;
        public float strength = 1;
        public bool Shake = false;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (CanFight)
            {
                if (col.relativeVelocity.magnitude > 2)
                {
                    if (Shake)
                    {
                        CameraShakeBehaviour.main.Shake(col.relativeVelocity.magnitude * 0.1f, col.contacts[0].point, 1);
                        ModAPI.CreateParticleEffect("Vapor", col.contacts[0].point);
                    }

                    if (col.collider.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        limb.Damage(col.relativeVelocity.magnitude * strength);
                        if (col.relativeVelocity.magnitude > 10 / strength)
                        {
                            ModAPI.CreateParticleEffect("BloodExplosion", col.contacts[0].point).GetComponent<ParticleSystem>().startColor = limb.CirculationBehaviour.GetComputedColor();
                        }
                    }
                }
            }
        }
    }

    public class Fighter : Power
    {
        public static Power SetPower(PersonBehaviour Person, Sprite icon, float strength = 0.5f, bool shake = false)
        {
            var power = Person.gameObject.AddComponent<Fighter>();
            power.Name = "Ability to fight";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Internal;
            foreach (var limb in Person.Limbs)
            {
                if (limb.name.Contains("LowerArm") || limb.name.Contains("Foot"))
                {
                    limb.gameObject.AddComponent<FighterLimb>().strength = strength;
                    limb.gameObject.GetComponent<FighterLimb>().Shake = shake;
                }
            }

            return power;
        }

        public override void EnablePower()
        {
            base.EnablePower();
            foreach (var f in GetComponentsInChildren<FighterLimb>())
            {
                f.CanFight = true;
            }
        }

        public void OnEnable()
        {
            foreach (var f in GetComponentsInChildren<FighterLimb>())
            {
                f.CanFight = true;
            }
        }

        public void OnDisable()
        {
            foreach (var f in GetComponentsInChildren<FighterLimb>())
            {
                f.CanFight = false;
            }
        }

        public override void DisablePower()
        {
            base.DisablePower();
            foreach (var f in GetComponentsInChildren<FighterLimb>())
            {
                f.CanFight = false;
            }
        }
    }

    public class SpeedHealing : Power
    {
        public bool CanRegen = true;
        public bool onCooldown = false;
        public PersonBehaviour person;

        public void OnEnable()
        {
            onCooldown = false;
        }

        public override void EnablePower()
        {
            onCooldown = false;
            base.EnablePower();
        }

        public static Power SetPower(PersonBehaviour Personb, Sprite icon)
        {
            var power = Personb.gameObject.AddComponent<SpeedHealing>();
            power.person = Personb;
            power.icon = icon;
            power.Name = "Speed Healing";
            power.targetLimb = TargettedLimb.Internal;
            return power;
        }

        public override void Start()
        {
            person = GetComponent<PersonBehaviour>();
            foreach (var limb in person.Limbs)
            {
                limb.BreakingThreshold = Mathf.Infinity;
                if (limb.HasJoint)
                {
                    limb.Joint.breakForce = Mathf.Infinity;
                }
            }
            base.Start();
        }

        public void FixedUpdate()
        {
            if (!person.IsAlive() || Enabled == false)
            {
                return;
            }
            person.Consciousness = 100;
            person.PainLevel = 0;
            person.AdrenalineLevel = 100;
            person.Braindead = false;
            person.BrainDamagedTime = 0;
            person.BrainDamaged = false;
            person.Heartbeat = 666;
            foreach (var limb in person.Limbs)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("BLOOD"), 1);
                limb.Numbness = 0;
                limb.CirculationBehaviour.BleedingRate *= 0.9f;
                limb.CirculationBehaviour.InternalBleedingIntensity = 0;
                limb.Health = Mathf.Lerp(limb.Health, limb.InitialHealth, 0.0005f);
            }
            if (!onCooldown)
            {
                foreach (var limb in person.Limbs)
                {
                    limb.LungsPunctured = false;
                    limb.Person.Heartbeat = 100;
                    limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                    limb.CirculationBehaviour.BloodFlow = 1f;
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
                StartCoroutine(CoolingDown(0.03f));
            }
        }

        public IEnumerator CoolingDown(float time)
        {
            onCooldown = true;
            yield return new WaitForSeconds(time);
            onCooldown = false;
        }

    }

    public class Limbs
    {
        public LimbBehaviour limb;
        public float originalMass;

        public Limbs(LimbBehaviour limbb, float mass)
        {
            limb = limbb;
            originalMass = mass;
        }
    }

    public class SuperMass : Power
    {
        public List<Limbs> limbs = new List<Limbs>();
        bool firstStart = true;

        public static Power SetPower(PersonBehaviour Person, Sprite icon)
        {
            var power = Person.gameObject.AddComponent<SuperMass>();
            power.Name = "Strength";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Internal;

            return power;
        }

        public override void DisablePower()
        {
            base.DisablePower();

            foreach (var limb in limbs)
            {
                foreach (var limbb in GetComponent<PersonBehaviour>().Limbs)
                {
                    if (limb.limb = limbb)
                    {
                        if(limbb.GetComponent<Rigidbody2D>())
                            limbb.GetComponent<Rigidbody2D>().mass = limb.originalMass;
                    }
                }
            }
        }

        public override void EnablePower()
        {
            base.EnablePower();

            if (Enabled == false)
            {
                return;
            }

            if (firstStart)
            {
                firstStart = false;
                foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
                {
                    if (limb.GetComponent<Rigidbody2D>())
                    {
                        limbs.Add(new Limbs(limb, limb.GetComponent<Rigidbody2D>().mass));
                    }
                }
            }

            foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
            {
                if(limb.GetComponent<Rigidbody2D>())
                    limb.GetComponent<Rigidbody2D>().mass = 0.5f;
            }
        }

    }

    public class Cape : MonoBehaviour
    {
        public int numberOfPoints = 20;
        public float pointSpacing = 0.085f;
        public Vector3 offset = new Vector3(-0.13f, 0.12f, 0);
        public float sizeMultiplier = 1.0f;
        public LineRenderer lineRenderer;
        public GameObject[] capePoints;
        private Vector3[] positions;
        public Texture2D capeTexture;
        public Sprite CapeCollar;
        public GameObject CapeCollarOBJ;

        public static void CreateCapeForPerson(PersonBehaviour person, Texture2D Cape, Sprite capeCollar)
        {
            var cape = person.Limbs[1].gameObject.AddComponent<Cape>();
            cape.capeTexture = Cape;
            cape.CapeCollar = capeCollar;
            cape.CapeCollarOBJ = new GameObject("CapeCollar");
            cape.CapeCollarOBJ.transform.parent = person.Limbs[1].transform;
            cape.CapeCollarOBJ.transform.localPosition = Vector3.zero;
            cape.CapeCollarOBJ.transform.localRotation = Quaternion.identity;
            cape.CapeCollarOBJ.transform.localScale = Vector3.one;
            cape.CapeCollarOBJ.AddComponent<SpriteRenderer>().sprite = capeCollar;
            cape.CapeCollarOBJ.GetComponent<SpriteRenderer>().sortingLayerID = person.Limbs[1].GetComponent<SpriteRenderer>().sortingLayerID;
            cape.CapeCollarOBJ.GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[1].GetComponent<SpriteRenderer>().sortingOrder + 1;
            cape.lineRenderer = cape.gameObject.AddComponent<LineRenderer>();
            cape.lineRenderer.positionCount = cape.numberOfPoints;
            cape.lineRenderer.startWidth = 0.175f * cape.sizeMultiplier;
            cape.lineRenderer.endWidth = 0.175f * cape.sizeMultiplier;

            if (cape.capeTexture != null)
            {
                Material material = new Material(Shader.Find("Sprites/Default"));
                material.mainTexture = cape.capeTexture;
                cape.lineRenderer.material = material;
                cape.lineRenderer.startColor = Color.white;
                cape.lineRenderer.endColor = Color.white;
            }
            else
            {
                cape.lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
                cape.lineRenderer.startColor = Color.red;
                cape.lineRenderer.endColor = Color.red;
            }

            cape.lineRenderer.useWorldSpace = false;
            cape.lineRenderer.alignment = LineAlignment.View;

            cape.capePoints = new GameObject[cape.numberOfPoints];
            cape.positions = new Vector3[cape.numberOfPoints];

            for (int i = 0; i < cape.numberOfPoints; i++)
            {
                GameObject point = new GameObject("CapePoint" + i);
                point.transform.parent = cape.transform;
                if (i == 0)
                {
                    point.transform.localPosition = cape.offset;
                }
                else
                {
                    point.transform.localPosition = cape.offset + new Vector3(0, -i * cape.pointSpacing * cape.sizeMultiplier, 0);
                }

                Rigidbody2D rb = point.AddComponent<Rigidbody2D>();
                rb.gravityScale = 1f;
                rb.mass = 0.001f;
                rb.drag = 1.2f;
                CircleCollider2D collider = point.AddComponent<CircleCollider2D>();
                collider.radius = 0.05f * cape.sizeMultiplier;

                cape.capePoints[i] = point;
                cape.positions[i] = point.transform.localPosition;
            }

            FixedJoint2D firstJoint = cape.capePoints[0].AddComponent<FixedJoint2D>();
            firstJoint.connectedBody = cape.GetComponent<Rigidbody2D>();

            for (int i = 0; i < cape.numberOfPoints - 1; i++)
            {
                DistanceJoint2D joint = cape.capePoints[i].AddComponent<DistanceJoint2D>();
                joint.connectedBody = cape.capePoints[i + 1].GetComponent<Rigidbody2D>();
                cape.capePoints[i + 1].GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
                joint.autoConfigureDistance = false;
                joint.distance = cape.pointSpacing * cape.sizeMultiplier;
            }
        }

        public void Update()
        {
            CapeCollarOBJ.GetComponent<SpriteRenderer>().sprite = CapeCollar;
            lineRenderer.material.mainTexture = capeTexture;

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

        public void Initialize(Sprite baseSprite, Sprite overlaySprite, Material material, bool removeExcessTransparent = true, float Speedd = 0.00001f)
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

                yield return new WaitForSeconds(0.01f);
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

    public class NoCollidea : MonoBehaviour
    {
        public GameObject other;
        public Collider2D col;

        public void FixedUpdate()
        {
            if (other.GetComponent<Collider2D>() != col)
            {
                col = other.GetComponent<Collider2D>();
                foreach (Collider2D collider in GetComponents<Collider2D>())
                {
                    foreach (var collider2 in other.GetComponents<Collider2D>())
                    {
                        Physics2D.IgnoreCollision(collider, collider2, true);
                    }
                }

            }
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

        public static Sprite MergeSpritesWithShaderHandling(Sprite baseSprite, Sprite overlaySprite, Material material, bool preserveBaseTransparency, bool IgnoreTransparentOnOverlay = false)
        {
            if (baseSprite == null || overlaySprite == null || material == null)
                return baseSprite;

            Sprite mergedSprite;
            if (IgnoreTransparentOnOverlay)
            {
                mergedSprite = MergeSpritesWithTransparency(baseSprite, overlaySprite, preserveBaseTransparency);
            }
            else
            {
                mergedSprite = MergeSprites(baseSprite, overlaySprite, preserveBaseTransparency);
            }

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

        public static Sprite MergeSprites(Sprite baseSprite, Sprite overlaySprite, bool preserveBaseTransparency)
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
                    Color baseColor = mergedTexture.GetPixel(overlayXOffset + x, overlayYOffset + y);

                    if (overlayColor.a > 0)
                    {
                        if (baseColor.a > 0 || !preserveBaseTransparency)
                        {
                            float finalAlpha = overlayColor.a + baseColor.a * (1 - overlayColor.a);
                            Color blendedColor = (overlayColor * overlayColor.a + baseColor * baseColor.a * (1 - overlayColor.a)) / finalAlpha;
                            blendedColor.a = finalAlpha;
                            mergedTexture.SetPixel(overlayXOffset + x, overlayYOffset + y, blendedColor);
                        }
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

        public static Sprite MergeSpritesWithTransparency(Sprite baseSprite, Sprite overlaySprite, bool preserveBaseTransparency = false, bool setBaseToOverlayTransparency = false)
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
                    Color baseColor = mergedTexture.GetPixel(overlayXOffset + x, overlayYOffset + y);

                    if (overlayColor.a > 0)
                    {
                        if (baseColor.a > 0 || !preserveBaseTransparency)
                        {
                            float finalAlpha = overlayColor.a + baseColor.a * (1 - overlayColor.a);
                            Color blendedColor = (overlayColor * overlayColor.a + baseColor * baseColor.a * (1 - overlayColor.a)) / finalAlpha;
                            blendedColor.a = finalAlpha;
                            mergedTexture.SetPixel(overlayXOffset + x, overlayYOffset + y, blendedColor);
                        }
                    }
                    else
                    {
                        mergedTexture.SetPixel(overlayXOffset + x, overlayYOffset + y, clearColor);
                    }
                }
            }

            for (int y = 0; y < (int)baseRect.height; y++)
            {
                for (int x = 0; x < (int)baseRect.width; x++)
                {
                    if (x + baseXOffset < overlayXOffset || x + baseXOffset >= overlayXOffset + (int)overlayRect.width ||
                        y + baseYOffset < overlayYOffset || y + baseYOffset >= overlayYOffset + (int)overlayRect.height)
                    {
                        mergedTexture.SetPixel(baseXOffset + x, baseYOffset + y, clearColor);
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

        public static void MakeCustomSkin(PersonBehaviour person, Sprite HeadSprite, Sprite UpperBodySprite, Sprite MiddleBodySprite, Sprite LowerBodySprite, Sprite UpperArmSprite, Sprite LowerArmSprite, Sprite UpperLegSprite, Sprite LowerLegSprite, Sprite FootSprite, bool WrapOverBasically = false)
        {
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Head"))
                {
                    if (HeadSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, HeadSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("UpperBody"))
                {
                    if (UpperBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, UpperBodySprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("MiddleBody"))
                {
                    if (MiddleBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, MiddleBodySprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("LowerBody"))
                {
                    if (LowerBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, LowerBodySprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("UpperArm"))
                {
                    if (UpperArmSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, UpperArmSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("LowerArm"))
                {
                    if (LowerArmSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, LowerArmSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("UpperLeg"))
                {
                    if (UpperLegSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, UpperLegSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("LowerLeg"))
                {
                    if (LowerLegSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, LowerLegSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                if (limb.name.Contains("Foot"))
                {
                    if (FootSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, FootSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
            }

        }

        public static void MakeCustomSkin(PersonBehaviour person, List<Sprite> sprites, bool WrapOverBasically = false)
        {
            foreach (var limb in person.Limbs)
            {
                foreach (var sprite in sprites)
                {
                    if (limb.name.Contains("Head") && sprite.name == "Head")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("UpperBody") && sprite.name == "UpperBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("MiddleBody") && sprite.name == "MiddleBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("LowerBody") && sprite.name == "LowerBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("UpperArm") && sprite.name == "UpperArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("LowerArm") && sprite.name == "LowerArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("UpperLeg") && sprite.name == "UpperLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("LowerLeg") && sprite.name == "LowerLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    if (limb.name.Contains("Foot") && sprite.name == "Foot")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
            }

        }

        public static void MakeCustomSkin(PersonBehaviour person, List<Sprite> sprites, bool WrapOverBasically = false, bool OverlayOnly = false)
        {
            foreach (var limb in person.Limbs)
            {
                foreach (var sprite in sprites)
                {
                    if (limb.name.Contains("Head") && sprite.name == "Head")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("UpperBody") && sprite.name == "UpperBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("MiddleBody") && sprite.name == "MiddleBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("LowerBody") && sprite.name == "LowerBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name == "UpperArm" && sprite.name == "UpperArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name == "LowerArm" && sprite.name == "LowerArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name == "UpperLeg" && sprite.name == "UpperLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name == "LowerLeg" && sprite.name == "LowerLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name == "Foot" && sprite.name == "Foot")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("Front"))
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        var matchingSprite = sprites.FirstOrDefault(s => s.name == limb.name);
                        if (matchingSprite != null)
                        {
                            Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, matchingSprite, Head.material, WrapOverBasically, OverlayOnly);
                        }
                        else
                        {
                            var nonFrontSprite = sprites.FirstOrDefault(s => s.name == limb.name.Replace("Front", ""));
                            if (nonFrontSprite != null)
                            {
                                Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, nonFrontSprite, Head.material, WrapOverBasically, OverlayOnly);
                            }
                        }
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
            }
            person.SetBruiseColor(130, 10, 10);
            person.SetSecondBruiseColor(180, 20, 20);
            person.SetThirdBruiseColor(139, 10, 10);
            person.SetRottenColour(139, 0, 10);
            person.SetBloodColour(139, 0, 10);
        }

        public static void MakeCustomSkinAnimated(PersonBehaviour person, List<Sprite> sprites, bool WrapOverBasically = false, bool OverlayOnly = false)
        {
            foreach (var limb in person.Limbs)
            {
                foreach (var sprite in sprites)
                {
                    if (limb.name.Contains("Head") && sprite.name == "Head")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, sprite, Head.material, true);
                    }
                    else if (limb.name.Contains("UpperBody") && sprite.name == "UpperBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, sprite, Head.material, true);
                    }
                    else if (limb.name.Contains("MiddleBody") && sprite.name == "MiddleBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, sprite, Head.material, true);
                    }
                    else if (limb.name.Contains("LowerBody") && sprite.name == "LowerBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, sprite, Head.material, true);
                    }
                    else if (limb.name == "UpperArm" && sprite.name == "UpperArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, sprite, Head.material, true);
                    }
                    else if (limb.name == "LowerArm" && sprite.name == "LowerArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, sprite, Head.material, true);
                    }
                    else if (limb.name == "UpperLeg" && sprite.name == "UpperLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, sprite, Head.material, true);
                    }
                    else if (limb.name == "LowerLeg" && sprite.name == "LowerLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, sprite, Head.material, true);
                    }
                    else if (limb.name == "Foot" && sprite.name == "Foot")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, sprite, Head.material, true);
                    }

                    if (limb.name.Contains("Front"))
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        var matchingSprite = sprites.FirstOrDefault(s => s.name == limb.name);
                        if (matchingSprite != null)
                        {
                            Head.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, sprite, Head.material, true);
                        }
                        else
                        {
                            var nonFrontSprite = sprites.FirstOrDefault(s => s.name == limb.name.Replace("Front", ""));
                            if (nonFrontSprite != null)
                            {
                                Head.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(Head.sprite, nonFrontSprite, Head.material, true);
                            }
                        }
                    }
                }
            }
            person.SetBruiseColor(130, 10, 10);
            person.SetSecondBruiseColor(180, 20, 20);
            person.SetThirdBruiseColor(139, 10, 10);
            person.SetRottenColour(139, 0, 10);
            person.SetBloodColour(139, 0, 10);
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

    public class NoPower : Power
    {
        public override void Start()
        {
            AttemptAddingToList = false;
            base.Start();
        }

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb)
        {
            var power = TargetLimb.gameObject.AddComponent<NoPower>();
            return power;
        }

        public static Power SetPower(PersonBehaviour Person)
        {
            var power = Person.gameObject.AddComponent<NoPower>();
            return power;
        }
    }

    public enum TargettedLimb
    {
        Head,
        Body,
        FrontArm,
        BackArm,
        Internal
    }

    public class Power : MonoBehaviour
    {
        public bool Enabled = false;
        public GameObject button = null;
        public TargettedLimb targetLimb;
        public Sprite icon;
        public string Name;
        public bool AttemptAddingToList = true;

        public virtual void Start()
        {
            if (AttemptAddingToList == false)
            {
                return;
            }
            if (targetLimb == TargettedLimb.Head)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.Limbs[0].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[0].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[0].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[0].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[0].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[0].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.Body)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.Limbs[1].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[1].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[1].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[1].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[1].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[1].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.FrontArm)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.Limbs[11].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[11].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[11].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[11].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[11].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[11].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.BackArm)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.Limbs[13].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[13].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[13].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.GetComponent<InternalPowerMenu>())
                    {
                        var pmenu = person.gameObject.AddComponent<InternalPowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = person.gameObject.GetComponent<InternalPowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.Internal)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.GetComponent<InternalPowerMenu>())
                    {
                        var pmenu = limb.Person.gameObject.AddComponent<InternalPowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.gameObject.GetComponent<InternalPowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.GetComponent<InternalPowerMenu>())
                    {
                        var pmenu = person.gameObject.AddComponent<InternalPowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = person.gameObject.GetComponent<InternalPowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
            }
        }

        public virtual void EnablePower()
        {
            Enabled = true;
            button?.transform.GetChild(0)?.gameObject.SetActive(false);
        }

        public virtual void DisablePower()
        {
            Enabled = false;
            button?.transform.GetChild(0)?.gameObject.SetActive(true);
        }
    }

    public class InternalPowerMenu : MonoBehaviour
    {
        public static Sprite Background = Mod.PBackground;
        public static Sprite closeSpriteButton = Mod.closeSpriteButton;
        public static Sprite ToggledSprite = Mod.ToggledSprite;
        public GameObject ui;
        private int buttonCount = 0;
        private List<GameObject> Buttons = new List<GameObject>();
        public static Sprite buttonSprite = Mod.buttonSprite;
        public TMPro.TextMeshProUGUI Selnametext;
        public Power CurrentPower;
        public GameObject currentButton;

        public void Start()
        {
            CreateUI();
            foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
            {
                limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Internal Power Menu", "Internal Power Menu", "Internal Power Menu", () =>
                {
                    ui.SetActive(true);
                }));
            }

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].transform.SetParent(ui.transform);
                int row = i / 5;
                int col = i % 5;

                RectTransform buttonTransform = Buttons[i].GetComponent<RectTransform>();
                buttonTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
                buttonTransform.anchorMin = new Vector2(0, 1);
                buttonTransform.anchorMax = new Vector2(0, 1);
                buttonTransform.pivot = new Vector2(0.5f, 0.5f);

                float buttonSpacing = ui.GetComponent<RectTransform>().rect.width / 5;
                float buttonWidth = buttonTransform.rect.width;
                float buttonHeight = buttonTransform.rect.height;

                float xPosition = col * buttonSpacing + buttonSpacing / 2;
                float yPosition = -row * buttonSpacing - buttonSpacing / 2 - 70;
                GameObject offThing = new GameObject("OffThing");
                offThing.transform.parent = buttonTransform.transform;
                offThing.AddComponent<Image>().sprite = ToggledSprite;
                offThing.GetComponent<RectTransform>().localScale = Vector3.one;
                offThing.GetComponent<RectTransform>().localPosition = Vector3.zero;
                offThing.SetActive(false);
                buttonTransform.anchoredPosition = new Vector2(xPosition, yPosition);
            }
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }

            GameObject canvas = GameObject.Find("Canvas");
            ui = new GameObject("InternalPowerChangeUI");
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            Image backgroundImage = ui.AddComponent<Image>();
            backgroundImage.sprite = Background;
            RectTransform uiTransform = ui.GetComponent<RectTransform>();
            uiTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
            uiTransform.sizeDelta = new Vector2(720, 870f);
            uiTransform.anchoredPosition = Vector2.zero;


            GameObject selectedTextureButtonObject = new GameObject("SelectedTextureButton");
            selectedTextureButtonObject.transform.SetParent(ui.transform);
            var sl = selectedTextureButtonObject.AddComponent<Image>();
            sl.sprite = buttonSprite;

            Button acceptUIButton = selectedTextureButtonObject.AddComponent<Button>();
            acceptUIButton.onClick.AddListener(() => ChangePower(CurrentPower));

            RectTransform selectedTextureButtonTransform = selectedTextureButtonObject.GetComponent<RectTransform>();
            selectedTextureButtonTransform.localScale = new Vector3(1f, 1f, 1f);
            selectedTextureButtonTransform.sizeDelta = new Vector2(320, 85);
            selectedTextureButtonTransform.anchorMin = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchorMax = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.pivot = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchoredPosition = new Vector2(0, 10);

            GameObject AcceptButton = new GameObject("ApplyText");
            AcceptButton.transform.SetParent(selectedTextureButtonObject.transform);

            var AcceptButtonText = AcceptButton.AddComponent<TMPro.TextMeshProUGUI>();
            AcceptButtonText.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            AcceptButtonText.fontSize = 50;
            AcceptButtonText.color = Color.white;
            AcceptButtonText.text = "Toggle";

            RectTransform AceptButtonRect = AcceptButton.GetComponent<RectTransform>();
            AceptButtonRect.sizeDelta = new Vector2(100, 85);
            AceptButtonRect.localScale = new Vector3(1f, 1f, 1f);
            AceptButtonRect.anchorMin = new Vector2(0.75f, 0f);
            AceptButtonRect.anchorMax = new Vector2(1f, -0.25f);
            AceptButtonRect.pivot = new Vector2(0.5f, 0.5f);
            AceptButtonRect.anchoredPosition = new Vector2(-90, 50);

            GameObject WindowName = new GameObject("CanvasNameThing");
            WindowName.transform.SetParent(ui.transform);

            var textt = WindowName.AddComponent<TMPro.TextMeshProUGUI>();
            textt.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            textt.fontSize = 35;
            textt.color = Color.white;
            textt.text = "Set Power";

            RectTransform sntf2 = WindowName.GetComponent<RectTransform>();
            sntf2.sizeDelta = new Vector2(320, 25);
            sntf2.localScale = new Vector3(1f, 1f, 1f);
            sntf2.anchorMin = new Vector2(0.65f, 0);
            sntf2.anchorMax = new Vector2(0.65f, 0);
            sntf2.pivot = new Vector2(0.5f, 0);
            textt.transform.localPosition = new Vector3(0, 390f, 0);
            sntf2.anchoredPosition = new Vector2(-20, 830);

            GameObject Selname = new GameObject("SelectedTextureName");
            Selname.transform.SetParent(ui.transform);

            Selnametext = Selname.AddComponent<TMPro.TextMeshProUGUI>();
            Selnametext.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            Selnametext.fontSize = 30;
            Selnametext.color = Color.white;
            Selnametext.text = "<align=center>Select a power</align>";

            RectTransform sntf = Selname.GetComponent<RectTransform>();
            sntf.sizeDelta = new Vector2(320, 25);
            sntf.localScale = new Vector3(1f, 1f, 1f);
            sntf.anchorMin = new Vector2(0.65f, 0);
            sntf.anchorMax = new Vector2(0.65f, 0);
            sntf.pivot = new Vector2(0.5f, 0);
            sntf.anchoredPosition = new Vector2(0, 50);
            Selnametext.transform.localPosition = new Vector3(0, -309f, 0);

            GameObject button = new GameObject("Button");
            button.transform.SetParent(ui.transform);
            Image buttonImage = button.AddComponent<Image>();
            buttonImage.sprite = closeSpriteButton;

            RectTransform buttonTransform = button.GetComponent<RectTransform>();
            buttonTransform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
            buttonTransform.anchorMin = new Vector2(1, 1);
            buttonTransform.anchorMax = new Vector2(1, 1);
            buttonTransform.pivot = new Vector2(1, 1);
            buttonTransform.anchoredPosition = new Vector2(-5, -5);

            Button uiButton = button.AddComponent<Button>();
            uiButton.onClick.AddListener(() => ui.SetActive(false));
            ui.SetActive(false);
        }

        public void AddButton(string name, Sprite sprite, Power power)
        {
            if (ui != null)
            {
                GameObject canvas = GameObject.Find("Canvas");
                GameObject button = new GameObject(name);
                Image buttonImage = button.AddComponent<Image>();
                buttonImage.sprite = sprite;

                RectTransform buttonTransform = button.GetComponent<RectTransform>();

                Button uiButton = button.AddComponent<Button>();
                uiButton.onClick.AddListener(() =>
                {
                    CurrentPower = power;
                    currentButton = button;
                    Selnametext.text = "<align=center>" + name + "</align>";
                });
                power.button = button;
                Buttons.Add(button);
                buttonCount++;
            }
        }

        void ChangePower(Power power)
        {
            if (!power.Enabled)
            {
                power.EnablePower();
                currentButton.transform.GetChild(0).gameObject.SetActive(false);
            }else
            {
                power.DisablePower();
                currentButton.transform.GetChild(0).gameObject.SetActive(true);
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

    public class PowerMenu : MonoBehaviour
    {
        public static Sprite Background = Mod.PBackground;
        public static Sprite closeSpriteButton = Mod.closeSpriteButton;
        public GameObject ui;
        private int buttonCount = 0;
        private List<GameObject> Buttons = new List<GameObject>();
        public static Sprite buttonSprite = Mod.buttonSprite;
        public TMPro.TextMeshProUGUI Selnametext;
        public Power CurrentPower;

        public void Start()
        {
            CreateUI();

            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Power Menu", "Power Menu", "Power Menu", () =>
            {
                ui.SetActive(true);
            }));

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].transform.SetParent(ui.transform);
                int row = i / 5;
                int col = i % 5;

                RectTransform buttonTransform = Buttons[i].GetComponent<RectTransform>();
                buttonTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
                buttonTransform.anchorMin = new Vector2(0, 1);
                buttonTransform.anchorMax = new Vector2(0, 1);
                buttonTransform.pivot = new Vector2(0.5f, 0.5f);

                float buttonSpacing = ui.GetComponent<RectTransform>().rect.width / 5;
                float buttonWidth = buttonTransform.rect.width;
                float buttonHeight = buttonTransform.rect.height;

                float xPosition = col * buttonSpacing + buttonSpacing / 2;
                float yPosition = -row * buttonSpacing - buttonSpacing / 2 - 70;

                buttonTransform.anchoredPosition = new Vector2(xPosition, yPosition);

            }
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }

            GameObject canvas = GameObject.Find("Canvas");
            ui = new GameObject("PowerChangeUI");
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            Image backgroundImage = ui.AddComponent<Image>();
            backgroundImage.sprite = Background;
            RectTransform uiTransform = ui.GetComponent<RectTransform>();
            uiTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
            uiTransform.sizeDelta = new Vector2(720, 870f);
            uiTransform.anchoredPosition = Vector2.zero;

            GameObject selectedTextureButtonObject = new GameObject("SelectedTextureButton");
            selectedTextureButtonObject.transform.SetParent(ui.transform);
            var sl = selectedTextureButtonObject.AddComponent<Image>();
            sl.sprite = buttonSprite;

            Button acceptUIButton = selectedTextureButtonObject.AddComponent<Button>();
            acceptUIButton.onClick.AddListener(() => ChangePower(CurrentPower));

            RectTransform selectedTextureButtonTransform = selectedTextureButtonObject.GetComponent<RectTransform>();
            selectedTextureButtonTransform.localScale = new Vector3(1f, 1f, 1f);
            selectedTextureButtonTransform.sizeDelta = new Vector2(320, 85);
            selectedTextureButtonTransform.anchorMin = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchorMax = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.pivot = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchoredPosition = new Vector2(0, 15);

            GameObject AcceptButton = new GameObject("ApplyText");
            AcceptButton.transform.SetParent(selectedTextureButtonObject.transform);

            var AcceptButtonText = AcceptButton.AddComponent<TMPro.TextMeshProUGUI>();
            AcceptButtonText.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            AcceptButtonText.fontSize = 50;
            AcceptButtonText.color = Color.white;
            AcceptButtonText.text = "Apply";

            RectTransform AceptButtonRect = AcceptButton.GetComponent<RectTransform>();
            AceptButtonRect.sizeDelta = new Vector2(100, 85);
            AceptButtonRect.localScale = new Vector3(1f, 1f, 1f);
            AceptButtonRect.anchorMin = new Vector2(0.75f, 0f);
            AceptButtonRect.anchorMax = new Vector2(1f, -0.25f);
            AceptButtonRect.pivot = new Vector2(0.5f, 0.5f);
            AceptButtonRect.anchoredPosition = new Vector2(-90, 50);

            GameObject WindowName = new GameObject("CanvasNameThing");
            WindowName.transform.SetParent(ui.transform);

            var textt = WindowName.AddComponent<TMPro.TextMeshProUGUI>();
            textt.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            textt.fontSize = 35;
            textt.color = Color.white;
            textt.text = "Set Power";

            RectTransform sntf2 = WindowName.GetComponent<RectTransform>();
            sntf2.sizeDelta = new Vector2(320, 25);
            sntf2.localScale = new Vector3(1f, 1f, 1f);
            sntf2.anchorMin = new Vector2(0.65f, 0);
            sntf2.anchorMax = new Vector2(0.65f, 0);
            sntf2.pivot = new Vector2(0.5f, 0);
            textt.transform.localPosition = new Vector3(0, 390f, 0);
            sntf2.anchoredPosition = new Vector2(-20, 830);

            GameObject Selname = new GameObject("SelectedTextureName");
            Selname.transform.SetParent(ui.transform);

            Selnametext = Selname.AddComponent<TMPro.TextMeshProUGUI>();
            Selnametext.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            Selnametext.fontSize = 30;
            Selnametext.color = Color.white;
            Selnametext.text = "<align=center>Select a power</align>";

            RectTransform sntf = Selname.GetComponent<RectTransform>();
            sntf.sizeDelta = new Vector2(320, 25);
            sntf.localScale = new Vector3(1f, 1f, 1f);
            sntf.anchorMin = new Vector2(0.65f, 0);
            sntf.anchorMax = new Vector2(0.65f, 0);
            sntf.pivot = new Vector2(0.5f, 0);
            sntf.anchoredPosition = new Vector2(0, 50);
            Selnametext.transform.localPosition = new Vector3(0, -309f, 0);

            GameObject button = new GameObject("Button");
            button.transform.SetParent(ui.transform);
            Image buttonImage = button.AddComponent<Image>();
            buttonImage.sprite = closeSpriteButton;

            RectTransform buttonTransform = button.GetComponent<RectTransform>();
            buttonTransform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
            buttonTransform.anchorMin = new Vector2(1, 1);
            buttonTransform.anchorMax = new Vector2(1, 1);
            buttonTransform.pivot = new Vector2(1, 1);
            buttonTransform.anchoredPosition = new Vector2(-5, -5);

            Button uiButton = button.AddComponent<Button>();
            uiButton.onClick.AddListener(() => ui.SetActive(false));
            ui.SetActive(false);

            if (!GetComponent<NoPower>())
                AddButton(" No Power", Mod.NoPowerSprite, NoPower.SetPower(gameObject.GetComponent<LimbBehaviour>().Person, gameObject.GetComponent<LimbBehaviour>()));
        }

        public void AddButton(string name, Sprite sprite, Power power)
        {
            if (ui != null)
            {
                GameObject canvas = GameObject.Find("Canvas");
                GameObject button = new GameObject(name);
                Image buttonImage = button.AddComponent<Image>();
                buttonImage.sprite = sprite;

                RectTransform buttonTransform = button.GetComponent<RectTransform>();

                Button uiButton = button.AddComponent<Button>();
                uiButton.onClick.AddListener(() =>
                {
                    CurrentPower = power;
                    Selnametext.text = "<align=center>" + name + "</align>";
                });

                Buttons.Add(button);
                buttonCount++;
            }
        }

        void ChangePower(Power power)
        {
            foreach (Power power2 in GetComponents<Power>())
            {
                if (power2 != power)
                    power2.DisablePower();
            }

            if (!power.Enabled)
            {
                power.EnablePower();
            }

            if (ui != null)
            {
                ui.SetActive(false);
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

    public class TextureMenu : MonoBehaviour
    {
        public static Sprite Background = Mod.Background;
        public static Sprite closeSpriteButton = Mod.closeSpriteButton;
        public GameObject ui;
        private int buttonCount = 0;
        private List<GameObject> Buttons = new List<GameObject>();
        public static Sprite buttonSprite = Mod.buttonSprite;
        public TMPro.TextMeshProUGUI Selnametext;
        public List<Sprite> SelectedSkin;

        public UnityEvent SelectedEvent;
        public UnityEvent DeselectedEvent;
        public Sprite SelectedCapeCollar;
        public Sprite SelectedCape;

        public void Start()
        {
            CreateUI();
            foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
            {
                limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Change Skin", "Change Skin", "Change Skin", () =>
                {
                    ui.SetActive(true);
                }));
            }

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].transform.SetParent(ui.transform);
                int row = i / 4;
                int col = i % 4;

                RectTransform buttonTransform = Buttons[i].GetComponent<RectTransform>();
                buttonTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
                buttonTransform.anchorMin = new Vector2(0, 1);
                buttonTransform.anchorMax = new Vector2(0, 1);
                buttonTransform.pivot = new Vector2(0.5f, 0.5f);

                float buttonSpacing = ui.GetComponent<RectTransform>().rect.width / 4;
                float buttonWidth = buttonTransform.rect.width;
                float buttonHeight = buttonTransform.rect.height;

                float xPosition = col * buttonSpacing + buttonSpacing / 2;
                float yPosition = -row * buttonSpacing - buttonSpacing / 2 - 70;

                buttonTransform.anchoredPosition = new Vector2(xPosition, yPosition);

            }
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }

            GameObject canvas = GameObject.Find("Canvas");
            ui = new GameObject("SkinChangeUI");
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            Image backgroundImage = ui.AddComponent<Image>();
            backgroundImage.sprite = Background;
            RectTransform uiTransform = ui.GetComponent<RectTransform>();
            uiTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
            uiTransform.sizeDelta = new Vector2(600, 870f);
            uiTransform.anchoredPosition = Vector2.zero;


            GameObject selectedTextureButtonObject = new GameObject("SelectedTextureButton");
            selectedTextureButtonObject.transform.SetParent(ui.transform);
            var sl = selectedTextureButtonObject.AddComponent<Image>();
            sl.sprite = buttonSprite;

            Button acceptUIButton = selectedTextureButtonObject.AddComponent<Button>();
            acceptUIButton.onClick.AddListener(() => ChangeTexture(SelectedSkin));

            RectTransform selectedTextureButtonTransform = selectedTextureButtonObject.GetComponent<RectTransform>();
            selectedTextureButtonTransform.localScale = new Vector3(1f, 1f, 1f);
            selectedTextureButtonTransform.sizeDelta = new Vector2(320, 85);
            selectedTextureButtonTransform.anchorMin = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchorMax = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.pivot = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchoredPosition = new Vector2(0, 10);

            GameObject AcceptButton = new GameObject("ApplyText");
            AcceptButton.transform.SetParent(selectedTextureButtonObject.transform);

            var AcceptButtonText = AcceptButton.AddComponent<TMPro.TextMeshProUGUI>();
            AcceptButtonText.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            AcceptButtonText.fontSize = 50;
            AcceptButtonText.color = Color.white;
            AcceptButtonText.text = "Apply";

            RectTransform AceptButtonRect = AcceptButton.GetComponent<RectTransform>();
            AceptButtonRect.sizeDelta = new Vector2(100, 85);
            AceptButtonRect.localScale = new Vector3(1f, 1f, 1f);
            AceptButtonRect.anchorMin = new Vector2(0.75f, 0f);
            AceptButtonRect.anchorMax = new Vector2(1f, -0.25f);
            AceptButtonRect.pivot = new Vector2(0.5f, 0.5f);
            AceptButtonRect.anchoredPosition = new Vector2(-90, 50);

            GameObject WindowName = new GameObject("CanvasNameThing");
            WindowName.transform.SetParent(ui.transform);

            var textt = WindowName.AddComponent<TMPro.TextMeshProUGUI>();
            textt.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            textt.fontSize = 35;
            textt.color = Color.white;
            textt.text = "Change Skin";

            RectTransform sntf2 = WindowName.GetComponent<RectTransform>();
            sntf2.sizeDelta = new Vector2(320, 25);
            sntf2.localScale = new Vector3(1f, 1f, 1f);
            sntf2.anchorMin = new Vector2(0.65f, 0);
            sntf2.anchorMax = new Vector2(0.65f, 0);
            sntf2.pivot = new Vector2(0.5f, 0);
            textt.transform.localPosition = new Vector3(0, 390f, 0);
            sntf2.anchoredPosition = new Vector2(-20, 830);

            GameObject Selname = new GameObject("SelectedTextureName");
            Selname.transform.SetParent(ui.transform);

            Selnametext = Selname.AddComponent<TMPro.TextMeshProUGUI>();
            Selnametext.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            Selnametext.fontSize = 30;
            Selnametext.color = Color.white;


            RectTransform sntf = Selname.GetComponent<RectTransform>();
            sntf.sizeDelta = new Vector2(320, 25);
            sntf.localScale = new Vector3(1f, 1f, 1f);
            sntf.anchorMin = new Vector2(0.65f, 0);
            sntf.anchorMax = new Vector2(0.65f, 0);
            sntf.pivot = new Vector2(0.5f, 0);
            sntf.anchoredPosition = new Vector2(0, 50);
            Selnametext.transform.localPosition = new Vector3(0, -330f, 0);

            GameObject button = new GameObject("Button");
            button.transform.SetParent(ui.transform);
            Image buttonImage = button.AddComponent<Image>();
            buttonImage.sprite = closeSpriteButton;

            RectTransform buttonTransform = button.GetComponent<RectTransform>();
            buttonTransform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
            buttonTransform.anchorMin = new Vector2(1, 1);
            buttonTransform.anchorMax = new Vector2(1, 1);
            buttonTransform.pivot = new Vector2(1, 1);
            buttonTransform.anchoredPosition = new Vector2(-5, -5);

            Button uiButton = button.AddComponent<Button>();
            uiButton.onClick.AddListener(() => ui.SetActive(false));
            ui.SetActive(false);
        }

        public void AddButton(string name, Sprite sprite, List<Sprite> limbs, UnityEvent OnAddEvent = null, UnityEvent OnRemoveEvent = null, Sprite Cape = null, Sprite CapeCollar = null)
        {
            if (ui != null)
            {
                GameObject canvas = GameObject.Find("Canvas");
                GameObject button = new GameObject(name);
                Image buttonImage = button.AddComponent<Image>();
                buttonImage.sprite = sprite;

                RectTransform buttonTransform = button.GetComponent<RectTransform>();

                Button uiButton = button.AddComponent<Button>();
                uiButton.onClick.AddListener(() =>
                {
                    SelectedSkin = limbs;
                    SelectedCape = Cape;
                    SelectedCapeCollar = CapeCollar;
                    SelectedEvent = OnAddEvent;
                    DeselectedEvent = OnRemoveEvent;
                    Selnametext.text = "<align=center>" + name + "</align>";
                });

                Buttons.Add(button);
                buttonCount++;
            }
        }

        void ChangeTexture(List<Sprite> Skin)
        {
            DeselectedEvent?.Invoke();
            SelectedEvent?.Invoke();
            Timtam.MakeCustomSkin(GetComponent<PersonBehaviour>(), Skin, false, true);
            if (GetComponent<PersonBehaviour>().Limbs[1].GetComponent<Cape>())
            {
                GetComponent<PersonBehaviour>().Limbs[1].GetComponent<Cape>().lineRenderer.SetColors(Color.white, Color.white);
                if (SelectedCape == null)
                {
                    GetComponent<PersonBehaviour>().Limbs[1].GetComponent<Cape>().capeTexture = null;
                    GetComponent<PersonBehaviour>().Limbs[1].GetComponent<Cape>().lineRenderer.SetColors(new Color(0, 0, 0, 0), new Color(0, 0, 0, 0));
                    GetComponent<PersonBehaviour>().Limbs[1].GetComponent<Cape>().CapeCollar = null;
                }
                else
                {
                    GetComponent<PersonBehaviour>().Limbs[1].GetComponent<Cape>().capeTexture = SelectedCape.texture;
                    GetComponent<PersonBehaviour>().Limbs[1].GetComponent<Cape>().CapeCollar = SelectedCapeCollar;
                }

            }
            else
            {
                if (SelectedCape != null || SelectedCapeCollar != null)
                {
                    Cape.CreateCapeForPerson(GetComponent<PersonBehaviour>(), SelectedCape.texture, SelectedCapeCollar);
                }
            }
            if (ui != null)
            {
                ui.SetActive(false);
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
}
