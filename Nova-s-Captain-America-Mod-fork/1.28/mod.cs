using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#pragma warning disable CS0618


namespace Mod
{
    public class Mod : MonoBehaviour
    {

        public static Texture2D DamageTexture = ModAPI.LoadSprite("Art/TempForScripts/DamageTexture.png").texture;

        public static Sprite NoPowerSprite = ModAPI.LoadSprite("Art/UI/Icons/None.png");
        public static Sprite streng = ModAPI.LoadSprite("Art/UI/Icons/Strength.png");
        public static Sprite hea = ModAPI.LoadSprite("Art/UI/Icons/Heal.png");
        public static AudioClip Electricity = ModAPI.LoadSound("Sounds/Electricity.wav");
        public static AudioClip Thunder = ModAPI.LoadSound("Sounds/Thunder.wav");
        public static AudioClip Wind = ModAPI.LoadSound("Sounds/Wind.wav");
        public static AudioClip Winder = ModAPI.LoadSound("Sounds/Winder.wav");
        public static AudioClip Vibrate = ModAPI.LoadSound("Sounds/Vibrate.wav");
        public static AudioClip HandVibrate = ModAPI.LoadSound("Sounds/HandVibrate.wav");
        public static string CategoryName = "Nova's Captain America Mod";

        public static Sprite Background = ModAPI.LoadSprite("Art/UI/background.png");
        public static Sprite PBackground = ModAPI.LoadSprite("Art/UI/pbackground.png");
        public static Sprite closeSpriteButton = ModAPI.LoadSprite("Art/UI/x.png");
        public static Sprite buttonSprite = ModAPI.LoadSprite("Art/UI/button.png");
        public static Sprite ToggledSprite = ModAPI.LoadSprite("Art/UI/off.png");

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

                string[] spriteNames = { "Head", "UpperBody", "MiddleBody", "LowerBody", "UpperArm", "LowerArm", "UpperLeg", "LowerLeg", "Foot" };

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
        }

        public static void Main()
        {
            ModAPI.RegisterLiquid(SuperSerumLiquid.ID, new SuperSerumLiquid());

            ModAPI.RegisterCategory(CategoryName, "Category for Nova's Captain America Mod", ModAPI.LoadSprite("icon.png"));

            ModAPIPlus.CreateHuman("Steve Rogers | Captain America", "I can do this all day..", "Captain America", "Captain America", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Captain America.png"), ModAPIPlus.LimbSprites("Art/Skins/Captain America/"));
                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/CapNM.png"), ModAPIPlus.LimbSprites("Art/AltSkins/CapNM/"));
                menu.AddButton("Infinity War", ModAPI.LoadSprite("Art/Thumbnails/CapIW.png"), ModAPIPlus.LimbSprites("Art/AltSkins/CapIW/"));
                menu.AddButton("Winter Soldier", ModAPI.LoadSprite("Art/Thumbnails/CapWS.png"), ModAPIPlus.LimbSprites("Art/AltSkins/CapWS/"));
                menu.AddButton("The Avengers", ModAPI.LoadSprite("Art/Thumbnails/CapA.png"), ModAPIPlus.LimbSprites("Art/AltSkins/CapA/"));
                menu.AddButton("First Avenger", ModAPI.LoadSprite("Art/Thumbnails/CapF.png"), ModAPIPlus.LimbSprites("Art/AltSkins/CapF/"));
                menu.AddButton("First Suit", ModAPI.LoadSprite("Art/Thumbnails/CapFA.png"), ModAPIPlus.LimbSprites("Art/AltSkins/CapFA/"));
                menu.AddButton("Pre-Syrum", ModAPI.LoadSprite("Art/Thumbnails/CapS.png"), ModAPIPlus.LimbSprites("Art/AltSkins/CapS/"));
                menu.AddButton("Steve Rogers", ModAPI.LoadSprite("Art/Thumbnails/Steve.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Steve/"));
                menu.AddButton("Old Steve Rogers", ModAPI.LoadSprite("Art/Thumbnails/CapO.png"), ModAPIPlus.LimbSprites("Art/AltSkins/CapO/"));
            }, "a");

            ModAPIPlus.CreateHuman("Bucky Barnes | The Winter Soldier", "Hydra Assassin", "Bucky", "Bucky", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                UnityEvent BaseSelectEvent = new UnityEvent();
                var uparmaltn = ModAPI.LoadSprite("Art/Skins/Bucky/UpperArmAlt.png");
                var loarmaltn = ModAPI.LoadSprite("Art/Skins/Bucky/LowerArmAlt.png");
                BaseSelectEvent.AddListener(() =>
                {
                    if (!person.gameObject.GetComponent<BuckyArmShit>())
                        person.gameObject.AddComponent<BuckyArmShit>();
                    var gogog = Timtam.MergeSpritesWithShaderHandling(person.Limbs[12].GetComponent<SpriteRenderer>().sprite, uparmaltn, person.Limbs[12].GetComponent<SpriteRenderer>().material, false, true);
                    var bobobo = Timtam.MergeSpritesWithShaderHandling(person.Limbs[13].GetComponent<SpriteRenderer>().sprite, loarmaltn, person.Limbs[13].GetComponent<SpriteRenderer>().material, false, true);
                    person.gameObject.GetComponent<BuckyArmShit>().UpperArm = gogog;
                    person.gameObject.GetComponent<BuckyArmShit>().LowerArm = bobobo;
                    person.gameObject.GetComponent<BuckyArmShit>().StartCoroutine(person.gameObject.GetComponent<BuckyArmShit>().Pausething());
                });

                UnityEvent WinterSoldierEvent = new UnityEvent();

                var uparmaltw = ModAPI.LoadSprite("Art/AltSkins/Bucky2/UpperArmAlt.png");
                var loarmaltw = ModAPI.LoadSprite("Art/AltSkins/Bucky2/LowerArmAlt.png");

                var uparmaltc = ModAPI.LoadSprite("Art/AltSkins/BuckyNC/UpperArmAlt.png");
                var loarmaltc = ModAPI.LoadSprite("Art/AltSkins/BuckyNC/LowerArmAlt.png");

                WinterSoldierEvent.AddListener(() =>
                {
                    if (!person.gameObject.GetComponent<BuckyArmShit>())
                        person.gameObject.AddComponent<BuckyArmShit>();
                    var gdsd = Timtam.MergeSpritesWithShaderHandling(person.Limbs[12].GetComponent<SpriteRenderer>().sprite, uparmaltw, person.Limbs[12].GetComponent<SpriteRenderer>().material, false, true);
                    var gds = Timtam.MergeSpritesWithShaderHandling(person.Limbs[13].GetComponent<SpriteRenderer>().sprite, loarmaltw, person.Limbs[13].GetComponent<SpriteRenderer>().material, false, true);
                    person.gameObject.GetComponent<BuckyArmShit>().UpperArm = gdsd;
                    person.gameObject.GetComponent<BuckyArmShit>().LowerArm = gds;
                    person.gameObject.GetComponent<BuckyArmShit>().StartCoroutine(person.gameObject.GetComponent<BuckyArmShit>().Pausething());
                });

                UnityEvent NewComicsEvent = new UnityEvent();

                NewComicsEvent.AddListener(() =>
                {
                    if (!person.gameObject.GetComponent<BuckyArmShit>())
                        person.gameObject.AddComponent<BuckyArmShit>();
                    var artmthing = Timtam.MergeSpritesWithShaderHandling(person.Limbs[12].GetComponent<SpriteRenderer>().sprite, uparmaltc, person.Limbs[12].GetComponent<SpriteRenderer>().material, false, true);
                    var artmthing2 = Timtam.MergeSpritesWithShaderHandling(person.Limbs[13].GetComponent<SpriteRenderer>().sprite, loarmaltc, person.Limbs[13].GetComponent<SpriteRenderer>().material, false, true);
                    person.gameObject.GetComponent<BuckyArmShit>().UpperArm = artmthing;
                    person.gameObject.GetComponent<BuckyArmShit>().LowerArm = artmthing2;
                    person.gameObject.GetComponent<BuckyArmShit>().StartCoroutine(person.gameObject.GetComponent<BuckyArmShit>().Pausething());
                });

                UnityEvent comicevent = new UnityEvent();

                comicevent.AddListener(() =>
                {
                    Destroy(person.gameObject.GetComponent<BuckyArmShit>());
                    foreach (var limb in person.Limbs)
                    {
                        if (limb.name.Contains("ArmFront"))
                        {
                            limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                            limb.CirculationBehaviour.ImmuneToDamage = false;
                        }
                    }
                });

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Bucky.png"), ModAPIPlus.LimbSprites("Art/Skins/Bucky/"), BaseSelectEvent);
                menu.AddButton("Masked", ModAPI.LoadSprite("Art/Thumbnails/BuckyM.png"), ModAPIPlus.LimbSprites("Art/AltSkins/BuckyM/"), BaseSelectEvent);
                menu.AddButton("Falcon & Winter Soldier", ModAPI.LoadSprite("Art/Thumbnails/Bucky2.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Bucky2/"), WinterSoldierEvent);
                menu.AddButton("Comics", ModAPI.LoadSprite("Art/Thumbnails/BuckyC.png"), ModAPIPlus.LimbSprites("Art/AltSkins/BuckyC/"), comicevent);
                menu.AddButton("No Suit", ModAPI.LoadSprite("Art/Thumbnails/BuckyN.png"), ModAPIPlus.LimbSprites("Art/AltSkins/BuckyN/"), comicevent);
                menu.AddButton("Other Comic Suit", ModAPI.LoadSprite("Art/Thumbnails/BuckyNC.png"), ModAPIPlus.LimbSprites("Art/AltSkins/BuckyNC/"), NewComicsEvent);
                var iggi = ModAPI.LoadSprite("Art/Skins/Bucky/UpperArmAlt.png");
                var boboboblobo = ModAPI.LoadSprite("Art/Skins/Bucky/LowerArmAlt.png");
                person.gameObject.AddComponent<BuckyArmShit>().UpperArm = iggi;
                person.gameObject.GetComponent<BuckyArmShit>().LowerArm = boboboblobo;
            }, "b");

            ModAPIPlus.CreateHuman("Sam Wilson | The Falcon", "On your left", "Falcon", "Falcon", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                UnityEvent comicevent = new UnityEvent();
                var wing = ModAPI.LoadSprite("Art/Skins/Falcon/Wings.png");
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("UpperBody"))
                    {
                        limb.gameObject.AddComponent<ThrusterHaver>().person = person;
                        limb.gameObject.GetComponent<ThrusterHaver>().ThrustColor = new Color(0.8f, 0.8f, 0.8f, 4);
                        limb.gameObject.GetComponent<ThrusterHaver>().ThrustColor2 = new Color(0.8f, 0.8f, 0.8f, 2);
                        limb.GetComponent<ThrusterHaver>().wings = wing;
                    }
                }
                var wingcomic = ModAPI.LoadSprite("Art/AltSkins/FalconC/Wings.png");
                var captainwing = ModAPI.LoadSprite("Art/AltSkins/FalconA/Wings.png");
                comicevent.AddListener(() =>
                {
                    foreach (var limb in person.Limbs)
                    {
                        if (limb.name.Contains("UpperBody"))
                        {
                            limb.GetComponent<ThrusterHaver>().wingss.GetComponent<SpriteRenderer>().sprite = wingcomic;
                        }
                    }
                });
                UnityEvent removeevent = new UnityEvent();

                removeevent.AddListener(() =>
                {
                    foreach (var limb in person.Limbs)
                    {
                        if (limb.name.Contains("UpperBody"))
                        {
                            limb.GetComponent<ThrusterHaver>().wingss.GetComponent<SpriteRenderer>().sprite = wing;
                        }
                    }
                });

                UnityEvent captainevent = new UnityEvent();

                removeevent.AddListener(() =>
                {
                    foreach (var limb in person.Limbs)
                    {
                        if (limb.name.Contains("UpperBody"))
                        {
                            limb.GetComponent<ThrusterHaver>().wingss.GetComponent<SpriteRenderer>().sprite = captainwing;
                        }
                    }
                });

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Falcon.png"), ModAPIPlus.LimbSprites("Art/Skins/Falcon/"), removeevent);
                menu.AddButton("Falcon & Winter Soldier", ModAPI.LoadSprite("Art/Thumbnails/FalconWS.png"), ModAPIPlus.LimbSprites("Art/AltSkins/FalconWS/"), removeevent);
                menu.AddButton("Sam Wilson", ModAPI.LoadSprite("Art/Thumbnails/Sam.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Sam/"));
                menu.AddButton("Captain America", ModAPI.LoadSprite("Art/Thumbnails/FalconA.png"), ModAPIPlus.LimbSprites("Art/AltSkins/FalconA/"), captainevent, removeevent);
                menu.AddButton("Comics", ModAPI.LoadSprite("Art/Thumbnails/FalconC.png"), ModAPIPlus.LimbSprites("Art/AltSkins/FalconC/"), comicevent, comicevent);
            }, "c");

            ModAPIPlus.CreateHuman("John Walker | U.S. Agent", "Mercy bears richer fruit than strict justice.", "John Walker", "John Walker", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/John Walker.png"), ModAPIPlus.LimbSprites("Art/Skins/John Walker/"));
                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/JohnM.png"), ModAPIPlus.LimbSprites("Art/AltSkins/JohnM/"));
                menu.AddButton("Captain America", ModAPI.LoadSprite("Art/Thumbnails/JohnCap.png"), ModAPIPlus.LimbSprites("Art/AltSkins/JohnCap/"));
            }, "d");

            ModAPIPlus.CreateHuman("Baron Helmut J. Zemo | Zemo", "I have no intention to leave my work unfinished.", "Zemo", "Zemo", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();

                menu.CreateUI();

                UnityEvent startevent = new UnityEvent();

                startevent.AddListener(() =>
                {
                    var personn = Instance.GetComponent<PersonBehaviour>();
                    foreach(var limb in personn.Limbs)
                    {
                        if (limb.name.Contains("LegFront") || limb.name.Contains("FootFront"))
                        {
                            limb.SkinMaterialHandler.renderer.sortingLayerName = "Default";
                        }
                    }
                });

                UnityEvent endevent = new UnityEvent();

                endevent.AddListener(() =>
                {
                    var personn = Instance.GetComponent<PersonBehaviour>();
                    foreach (var limb in personn.Limbs)
                    {
                        if (limb.name.Contains("LegFront") || limb.name.Contains("FootFront"))
                        {
                            limb.SkinMaterialHandler.renderer.sortingLayerName = "Foreground";
                        }
                    }
                });
                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Zemo.png"), ModAPIPlus.LimbSprites("Art/Skins/Zemo/"),startevent, endevent);
                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/ZemoM.png"), ModAPIPlus.LimbSprites("Art/AltSkins/ZemoM/"));
                menu.AddButton("Comics", ModAPI.LoadSprite("Art/Thumbnails/ZemoC.png"), ModAPIPlus.LimbSprites("Art/AltSkins/ZemoC/"));
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LegFront") || limb.name.Contains("FootFront"))
                    {
                        limb.SkinMaterialHandler.renderer.sortingLayerName = "Default";
                    }
                }
            }, "d");

            ModAPIPlus.CreateHuman("Johann Schmidt | Red Skull", "A lifetime ago, I, too, sought the Stones... I even held one in my hand. But it cast me out, banished me here, guiding others to a treasure I cannot possess.", "Red Skull", "Red Skull", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();

                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Red Skull.png"), ModAPIPlus.LimbSprites("Art/Skins/Red Skull/"));
                menu.AddButton("Masked", ModAPI.LoadSprite("Art/Thumbnails/Johann.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Johann/"));

            }, "d");

            ModAPIPlus.CreateHuman("Peggy Carter", "The world has changed, and none of us can go back. All we can do is our best. And sometimes... the best that we can do is to start over.", "Peggy", "Peggy", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                person.GetComponent<SpeedHealing>().DisablePower();
                person.GetComponent<SuperMass>().DisablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();

                menu.CreateUI();

                UnityEvent startevent = new UnityEvent();

                startevent.AddListener(() =>
                {
                    var personn = Instance.GetComponent<PersonBehaviour>();
                    personn.GetComponent<SpeedHealing>().EnablePower();
                    personn.GetComponent<SuperMass>().EnablePower();
                });

                UnityEvent endevent = new UnityEvent();

                endevent.AddListener(() =>
                {
                    var personn = Instance.GetComponent<PersonBehaviour>();
                    personn.GetComponent<SpeedHealing>().DisablePower();
                    personn.GetComponent<SuperMass>().DisablePower();
                });

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Peggy.png"), ModAPIPlus.LimbSprites("Art/Skins/Peggy/"), endevent);
                menu.AddButton("Captain Britain", ModAPI.LoadSprite("Art/Thumbnails/Britain.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Britain/"), startevent, endevent);

            }, "d");

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Captain America Mod] The Tessaract",
                    NameToOrderByOverride = "!0",
                    DescriptionOverride = "A powerful containment vessel for the Space Stone, one of the six Infinity Stones, granting its wielder control over space and the ability to create wormholes",
                    CategoryOverride = ModAPI.FindCategory("Nova's Captain America Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Tesseract.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Tesseract.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Glass");
                        ModAPI.CreateLight(Instance.transform, Color.cyan, 3f, 1f);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Captain America Mod] Captain America's Shield",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "Captain America's Shield is a vibranium shield that was extensively used by Steve Rogers. After the original shield was destroyed by Thanos during the Battle of Earth, Rogers traveled to an alternate timeline and acquired another shield, bestowing it to Sam Wilson.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Captain America Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Shield.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Shield.png");
                        Destroy(Instance.GetComponent<Collider2D>());
                        Instance.AddComponent<CircleCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1;
                        Instance.GetComponent<SpriteRenderer>().sortingOrder += 10;
                        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Instance.AddComponent<ShieldBounce>();
                        Instance.AddComponent<ShieldModeSwitch>();

                        Instance.GetComponent<ShieldModeSwitch>().FrontView = ModAPI.LoadSprite("Art/Objects/Shield.png");
                        Instance.GetComponent<ShieldModeSwitch>().SideView = ModAPI.LoadSprite("Art/Objects/ShieldSide.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Captain America Mod] Wakandian Shield",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "Used by Captain America during the Battle of Wakanda.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Captain America Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/WakandaShield.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/WakandaShield.png");
                        Destroy(Instance.GetComponent<Collider2D>());
                        Instance.AddComponent<CircleCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1;
                        Instance.GetComponent<SpriteRenderer>().sortingOrder += 10;
                        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Instance.AddComponent<ShieldModeSwitch2>();

                        Instance.GetComponent<ShieldModeSwitch2>().FrontView = ModAPI.LoadSprite("Art/Objects/WakandaShield.png");
                        Instance.GetComponent<ShieldModeSwitch2>().SideView = ModAPI.LoadSprite("Art/Objects/WakandaShieldBack.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Captain America Mod] Origins Shield",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "secret item",
                    CategoryOverride = ModAPI.FindCategory("879F89786Y897798GFFDSGF6767G"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Objects/OriginsShield.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/OriginsWakandaShield.png");
                        Destroy(Instance.GetComponent<Collider2D>());
                        Instance.AddComponent<CircleCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1;
                        Instance.GetComponent<SpriteRenderer>().sortingOrder += 10;
                        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Instance.AddComponent<ShieldModeSwitch2>();
                        Instance.transform.localScale *= 2; 
                        Instance.GetComponent<ShieldModeSwitch2>().FrontView = ModAPI.LoadSprite("Art/Objects/OriginsWakandaShield.png");
                        Instance.GetComponent<ShieldModeSwitch2>().SideView = ModAPI.LoadSprite("Art/Objects/OriginsShield.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Captain America Mod] First Avenger Shield",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "Used by Captain America before he aquired the adamantium shield.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Captain America Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/FAShield.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/FAShield.png");
                        Destroy(Instance.GetComponent<Collider2D>());
                        Instance.AddComponent<CircleCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1;
                        Instance.GetComponent<SpriteRenderer>().sortingOrder += 10;
                        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Instance.AddComponent<ShieldModeSwitch2>();

                        Instance.GetComponent<ShieldModeSwitch2>().FrontView = ModAPI.LoadSprite("Art/Objects/FAShield.png");
                        Instance.GetComponent<ShieldModeSwitch2>().SideView = ModAPI.LoadSprite("Art/Objects/FAShieldSide.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Captain America Mod] Captain America's Stealth Shield",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "Captain America's Stealth Shield is a vibranium shield that was used by Steve Rogers during stealth missions.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Captain America Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/StealthShield.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/StealthShield.png");
                        Destroy(Instance.GetComponent<Collider2D>());
                        Instance.AddComponent<CircleCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1;
                        Instance.GetComponent<SpriteRenderer>().sortingOrder += 10;
                        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Instance.AddComponent<ShieldBounce>();
                        Instance.AddComponent<ShieldModeSwitch>();

                        Instance.GetComponent<ShieldModeSwitch>().FrontView = ModAPI.LoadSprite("Art/Objects/StealthShield.png");
                        Instance.GetComponent<ShieldModeSwitch>().SideView = ModAPI.LoadSprite("Art/Objects/StealthShieldSide.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Captain America Mod] Captain Britain's Shield",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "Captain Britain's Shield is a vibranium shield that was used extensively by Peggie Carter.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Captain America Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/BritainShield.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/BritainShield.png");
                        Destroy(Instance.GetComponent<Collider2D>());
                        Instance.AddComponent<CircleCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1;
                        Instance.GetComponent<SpriteRenderer>().sortingOrder += 10;
                        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Instance.AddComponent<ShieldBounce>();
                        Instance.AddComponent<ShieldModeSwitch>();

                        Instance.GetComponent<ShieldModeSwitch>().FrontView = ModAPI.LoadSprite("Art/Objects/BritainShield.png");
                        Instance.GetComponent<ShieldModeSwitch>().SideView = ModAPI.LoadSprite("Art/Objects/BritainShieldSide.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Captain America Mod] US Agent's Shield Shield",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "US Agent's Shield Shield is a shield that was used by US Agent after the role of Captain America was taken from him.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Captain America Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/USAgentShield.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/USAgentShield.png");
                        Destroy(Instance.GetComponent<Collider2D>());
                        Instance.AddComponent<CircleCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1;
                        Instance.GetComponent<SpriteRenderer>().sortingOrder += 10;
                        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Instance.AddComponent<ShieldBounce>();
                        Instance.AddComponent<ShieldModeSwitch>();

                        Instance.GetComponent<ShieldModeSwitch>().FrontView = ModAPI.LoadSprite("Art/Objects/USAgentShield.png");
                        Instance.GetComponent<ShieldModeSwitch>().SideView = ModAPI.LoadSprite("Art/Objects/USAgentShieldSide.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Captain America Mod] Prototype Shield",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "The original shield used by Captain America before it was completed.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Captain America Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/PrototypeShield.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/PrototypeShield.png");
                        Destroy(Instance.GetComponent<Collider2D>());
                        Instance.AddComponent<CircleCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1;
                        Instance.GetComponent<SpriteRenderer>().sortingOrder += 10;
                        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Instance.AddComponent<ShieldBounce>();
                        Instance.AddComponent<ShieldModeSwitch>();

                        Instance.GetComponent<ShieldModeSwitch>().FrontView = ModAPI.LoadSprite("Art/Objects/PrototypeShield.png");
                        Instance.GetComponent<ShieldModeSwitch>().SideView = ModAPI.LoadSprite("Art/Objects/PrototypeShieldSide.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Acid Syringe"),
                    NameOverride = "Super Soldier Syrum Syringe",
                    DescriptionOverride = "Gives the user the powers of Captain America!",
                    NameToOrderByOverride = "!",
                    CategoryOverride = ModAPI.FindCategory("Nova's Captain America Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Syringe.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Syringe.png");

                        UnityEngine.Object.Destroy(Instance.GetComponent<SyringeBehaviour>());

                        Instance.GetOrAddComponent<SuperSerumSyringe>();
                    }
                }
            );
        }
    }

    public class SuperSerumSyringe : SyringeBehaviour
    {
        public override string GetLiquidID() => SuperSerumLiquid.ID;
    }

    public class SuperSerumLiquid : Liquid
    {
        public const string ID = "Power Armor Poison";

        public override string GetDisplayName() => "Power Armor Poison";

        public SuperSerumLiquid()
        {
            Color = new UnityEngine.Color32(255, 255, 255, 255);

        }

        public override void OnEnterContainer(BloodContainer container)
        {

        }

        public override void OnEnterLimb(LimbBehaviour limb)
        {
            if (!limb.Person.GetComponent<SpeedHealing>() && !limb.Person.GetComponent<SuperMass>())
            {
                var person = limb.Person;
                SpeedHealing.SetPower(person, Mod.hea);
                SuperMass.SetPower(person, Mod.streng);

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();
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

        public System.Collections.IEnumerator WaitForASec()
        {
            canUse = false;
            yield return new WaitForSeconds(0.3f);
            canUse = true;
        }

        public System.Collections.IEnumerator WaitForASecRicochet()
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

    public class ThrusterHaver : MonoBehaviour, Messages.IUse
    {
        public bool InFlight = false;

        public PersonBehaviour person;

        GameObject SpriteLightFlash;
        public Sprite wings;
        float gravity;
        float ogbasestrength = 8.5f;
        public GameObject wingss;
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

            if (wings != null)
            {
                wingss = new GameObject("Wings");
                wingss.transform.parent = transform;
                wingss.transform.localPosition = Vector3.zero;
                wingss.transform.localRotation = Quaternion.identity;
                wingss.transform.localScale = Vector3.one;
                wingss.AddComponent<SpriteRenderer>().sprite = wings;
                wingss.GetComponent<SpriteRenderer>().sortingLayerName = GetComponent<SpriteRenderer>().sortingLayerName;
                wingss.GetComponent<SpriteRenderer>().sortingOrder = GetComponent<SpriteRenderer>().sortingOrder - 1;
                wingss.SetActive(false);
            }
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
                wingss.SetActive(true);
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
                wingss.SetActive(false);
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

    public class BuckyArmShit : MonoBehaviour
    {
        public Sprite UpperArm;
        public Sprite LowerArm;
        bool UpdatingSprite = true;
        public void Start()
        {
            StartCoroutine(Pausething());
            var person = GetComponent<PersonBehaviour>();
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("ArmFront"))
                {
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Metal");
                    limb.CirculationBehaviour.ImmuneToDamage = true;
                }
            }
        }

        public System.Collections.IEnumerator Pausething()
        {
            UpdatingSprite = true;
            yield return new WaitForSecondsRealtime(0.01f);
            UpdatingSprite = false;
        }

        public void Update()
        {
            var person = GetComponent<PersonBehaviour>();
            if (person.Limbs[12].GetComponent<SpriteRenderer>().sprite == UpperArm || UpdatingSprite == false)
                return;
            foreach (var limb in person.Limbs)
            {
                if (limb.name == "UpperArm")
                {
                    var Limb = limb.GetComponent<SpriteRenderer>();
                    Limb.sprite = Timtam.MergeSpritesWithShaderHandling(Limb.sprite, UpperArm, Limb.material, false);
                    Limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                }
                else if (limb.name == "LowerArm")
                {
                    var Limb = limb.GetComponent<SpriteRenderer>();
                    Limb.sprite = Timtam.MergeSpritesWithShaderHandling(Limb.sprite, LowerArm, Limb.material, false);
                    Limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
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

        public System.Collections.IEnumerator CoolingDown(float time)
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
            power.Name = "Super Soldier Syrum";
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

        private System.Collections.IEnumerator MergeSpritesOverTime(float Speed)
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

    public class NoCollide : MonoBehaviour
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
                    else if (limb.name.Contains("UpperArm") && sprite.name == "UpperArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("LowerArm") && sprite.name == "LowerArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("UpperLeg") && sprite.name == "UpperLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("LowerLeg") && sprite.name == "LowerLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    if (limb.name.Contains("Foot") && sprite.name == "Foot")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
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

        public void AddButton(string name, Sprite sprite, List<Sprite> limbs, UnityEvent OnAddEvent = null, UnityEvent OnRemoveEvent = null)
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
