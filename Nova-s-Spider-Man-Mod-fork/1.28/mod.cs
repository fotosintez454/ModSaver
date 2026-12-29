using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Profiling.Memory.Experimental;
using UnityEngine.UI;

#pragma warning disable CS0618


namespace Mod
{
    #region shit
    public static class StaticValues
    {
        public static string ModLocation = ModAPI.Metadata.MetaLocation;
    }

    public static class ABloader
    {
        private static Type _ABType;
        private static MethodInfo _loadFromFile;
        private static MethodInfo _loadFromBundle;
        private static MethodInfo _unloadBundle;
        private static MethodInfo _GetAllLoadedAssetBundles;
        public static T LoadFromAB<T>(object AB, string name)
        {
            return (T)_loadFromBundle.Invoke(AB, new object[] { name, typeof(T) });
        }

        public static object LoadFromFile(string patch)
        {
            object bundle = null;
            foreach (object i in ABloader.GetAllLoadedAssetBundles())
            {
                if (i.GetPropertyRef<string>("name") == Path.GetFileName(patch))
                {
                    bundle = i;
                    break;
                }
            }
            if (bundle == null) bundle = _loadFromFile.Invoke(null, new object[] { Path.Combine(StaticValues.ModLocation, patch) });
            return bundle;
        }

        public static void UnloadAB(object AB)
        {
            _unloadBundle.Invoke(AB, new object[] { false });
        }

        public static Assembly DllActivator(string path)
        {
            var Loaderbytes = File.ReadAllBytes(path);
            return Assembly.Load(Loaderbytes);
        }

        public static T GetPropertyRef<T>(this object obj, string nameField)
        {
            return (T)obj.GetType().GetProperty(nameField, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).GetValue(obj);
        }

        public static object[] GetAllLoadedAssetBundles() => (object[])_GetAllLoadedAssetBundles.Invoke(null, null);

        static ABloader()
        {
            _ABType = Type.GetType("UnityEngine.AssetBundle, UnityEngine.AssetBundleModule");

            _loadFromFile = _ABType.GetMethod("LoadFromFile", new[] { typeof(string) });
            _loadFromBundle = _ABType.GetMethod("LoadAsset", new[] { typeof(string), typeof(Type) });
            _unloadBundle = _ABType.GetMethod("Unload");
            _GetAllLoadedAssetBundles = _ABType.GetMethod("GetAllLoadedAssetBundles");
        }
    }
    #endregion

    public class Mod : MonoBehaviour
    {
        public static string CategoryName = "Nova's Spider-Man Mod";

        #region loadSprites
        public static Texture2D DamageTexture = ModAPI.LoadSprite("Art/TempForScripts/DamageTexture.png").texture;

        public static Sprite VenomWrap = ModAPI.LoadSprite("Art/TempForScripts/VenomWrap.png");
        public static Sprite CarnageWrap = ModAPI.LoadSprite("Art/TempForScripts/CarnageWrap.png");
        public static Sprite SandWrap = ModAPI.LoadSprite("Art/TempForScripts/SandWrap.png");
        public static Sprite Fuckunity = ModAPI.LoadSprite("Art/TempForScripts/FuckUnity.png");

        public static Sprite NoPowerSprite = ModAPI.LoadSprite("Art/UI/Icons/None.png");
        public static Sprite Dot = ModAPI.LoadSprite("Art/TempForScripts/Dot.png");
        public static Sprite streng = ModAPI.LoadSprite("Art/UI/Icons/Strength.png");
        public static Sprite hea = ModAPI.LoadSprite("Art/UI/Icons/Heal.png");
        public static Sprite WebIcon = ModAPI.LoadSprite("Art/UI/Icons/Web.png");
        public static Sprite ArmTransform = ModAPI.LoadSprite("Art/UI/Icons/ArmTransform.png");
        public static Sprite Background = ModAPI.LoadSprite("Art/UI/background.png");
        public static Sprite PBackground = ModAPI.LoadSprite("Art/UI/pbackground.png");
        public static Sprite closeSpriteButton = ModAPI.LoadSprite("Art/UI/x.png");
        public static Sprite buttonSprite = ModAPI.LoadSprite("Art/UI/button.png");
        public static Sprite AI = ModAPI.LoadSprite("Art/UI/AI.png");
        public static Sprite Manual = ModAPI.LoadSprite("Art/UI/Manual.png");
        public static Sprite Locked = ModAPI.LoadSprite("Art/UI/Locked.png");
        public static Sprite On = ModAPI.LoadSprite("Art/UI/On.png");
        public static Sprite Off = ModAPI.LoadSprite("Art/UI/Of.png");
        public static Sprite Unlocked = ModAPI.LoadSprite("Art/UI/Unlocked.png");
        public static Sprite Normal = ModAPI.LoadSprite("Art/UI/Normal.png");
        public static Sprite Connector = ModAPI.LoadSprite("Art/UI/Connector.png");
        public static Sprite Grapple = ModAPI.LoadSprite("Art/UI/Grapple.png");
        public static Sprite Electric = ModAPI.LoadSprite("Art/UI/Electric.png");
        public static Sprite Webshot = ModAPI.LoadSprite("Art/UI/Webshot.png");
        public static Sprite None = ModAPI.LoadSprite("Art/UI/None.png");
        public static Sprite ToggledSprite = ModAPI.LoadSprite("Art/UI/off.png");

        public static Sprite Venomth = ModAPI.LoadSprite("Art/Thumbnails/Venom.png");
        public static Sprite Raimivenom = ModAPI.LoadSprite("Art/Thumbnails/Raimi Symbiote.png");
        public static Sprite Symbiote = ModAPI.LoadSprite("Art/Thumbnails/Symbiote Spider-Man.png");
        public static Sprite SymbiotePurple = ModAPI.LoadSprite("Art/Thumbnails/Symbiote Suit Purple.png");
        public static Sprite AntiVenom = ModAPI.LoadSprite("Art/Thumbnails/Anti-Venom Suit.png");
        public static Sprite AgentVenom = ModAPI.LoadSprite("Art/Thumbnails/Agent Venom.png");

        public static Sprite venomIcon = ModAPI.LoadSprite("Art/UI/Icons/Venom.png");
        public static Sprite Ice = ModAPI.LoadSprite("Art/Objects/Ice.png");
        public static Sprite IceFull = ModAPI.LoadSprite("Art/Objects/IceFull.png");
        public static Sprite Explosive = ModAPI.LoadSprite("Art/Objects/Explosive.png");
        public static Sprite Pixel = ModAPI.LoadSprite("Art/Objects/RedPixel.png");
        public static Sprite ShockGauntletSprite = ModAPI.LoadSprite("Art/Objects/ShockGauntlet.png");
        public static AudioClip BatarangCharge = ModAPI.LoadSound("Sounds/BatarangCharge.wav");
        public static AudioClip Click = ModAPI.LoadSound("Sounds/Click.wav");
        public static Sprite web = ModAPI.LoadSprite("Art/Objects/Web.png");
        public static Sprite electricWeb = ModAPI.LoadSprite("Art/Objects/ElectricWeb.png");
        public static Sprite WebShot = ModAPI.LoadSprite("Art/Objects/WebShot.png");
        public static Sprite TailEnd = ModAPI.LoadSprite("Art/Skins/Scorpion/TailEnd.png");
        public static Sprite Gripper = ModAPI.LoadSprite("Art/Skins/Doc-Ock/Gripper.png");
        public static Sprite GripperOpen = ModAPI.LoadSprite("Art/Skins/Doc-Ock/GripperOpen.png");
        public static Sprite WebAnchor = ModAPI.LoadSprite("Art/Objects/WebAnchor.png");
        public static Sprite Claw = ModAPI.LoadSprite("Art/Objects/Claw.png");
        public static Sprite antivenom = ModAPI.LoadSprite("Art/Thumbnails/Anti-Venom.png");
        public static Sprite carnageth = ModAPI.LoadSprite("Art/Thumbnails/Carnage.png");

        public static List<Sprite> Raimi = ModAPIPlus.LimbSprites("Art/AltSkins/Raimi Symbiote/");
        public static List<Sprite> SymbioteSpiderMan = ModAPIPlus.LimbSprites("Art/AltSkins/Symbiote Spider-Man/");
        public static List<Sprite> SymbiotePurpleSpiderMan = ModAPIPlus.LimbSprites("Art/AltSkins/Symbiote Suit Purple/");
        public static List<Sprite> AntiVenomSpiderMan = ModAPIPlus.LimbSprites("Art/AltSkins/Anti-Venom Suit/");
        public static List<Sprite> AgentVenomFlash = ModAPIPlus.LimbSprites("Art/AltSkins/Agent Venom/");
        public static List<Sprite> lizardSkin = ModAPIPlus.LimbSprites("Art/Skins/The Lizard/");
        public static List<Sprite> SandmanSkin = ModAPIPlus.LimbSprites("Art/AltSkins/Sandminion/");
        public static List<Sprite> SandmanOGSkin = ModAPIPlus.LimbSprites("Art/Skins/Sandman/");
        public static List<Sprite> MonsterVenom = ModAPIPlus.LimbSprites("Art/Skins/Monster Venom/");
        public static List<Sprite> MonsterVenomFlesh = ModAPIPlus.LimbSprites("Art/Skins/Monster VenomFlesh/");
        public static List<Sprite> MonsterCarnage = ModAPIPlus.LimbSprites("Art/Skins/Monster Carnage/");
        public static List<Sprite> MonsterCarnageFlesh = ModAPIPlus.LimbSprites("Art/Skins/Monster Carnage Flesh/");
        public static List<Sprite> venomsprite = ModAPIPlus.LimbSprites("Art/Skins/Venom/");
        public static List<Sprite> venomfleshsprite = ModAPIPlus.LimbSprites("Art/Skins/VenomFlesh/");
        public static List<Sprite> carnagesprite = ModAPIPlus.LimbSprites("Art/Skins/Carnage/");
        public static List<Sprite> antivenomsprite = ModAPIPlus.LimbSprites("Art/AltSkins/Anti-Venom/");
        public static List<Sprite> MonsterLizardsprite = ModAPIPlus.LimbSprites("Art/Skins/Monster Lizard/");

        public static Sprite Closed = ModAPI.LoadSprite("Art/Objects/Shut.png");
        public static Sprite ClosedHand = ModAPI.LoadSprite("Art/Objects/ShutHand.png");
        public static Sprite Opened = ModAPI.LoadSprite("Art/Objects/Open.png");
        public static Sprite OpenedHand = ModAPI.LoadSprite("Art/Objects/OpenHand.png");

        public static Sprite carnageBlade1 = ModAPI.LoadSprite("Art/Skins/Monster Carnage/Blade1.png");
        public static Sprite carnageBlade2 = ModAPI.LoadSprite("Art/Skins/Monster Carnage/Blade2.png");
        public static Sprite carnageBlade3 = ModAPI.LoadSprite("Art/Skins/Monster Carnage/Blade3.png");
        public static Sprite carnageBlade4 = ModAPI.LoadSprite("Art/Skins/Monster Carnage/Blade4.png");
        public static Sprite CarnageOpened = ModAPI.LoadSprite("Art/Skins/Monster Carnage/Open.png");
        public static Sprite CarnageClosed = ModAPI.LoadSprite("Art/Skins/Monster Carnage/Close.png");

        public static Sprite carnageTail = ModAPI.LoadSprite("Art/Skins/Monster Carnage/Tail.png");
        public static Sprite carnageTailEnd = ModAPI.LoadSprite("Art/Skins/Monster Carnage/TailEnd.png");

        #endregion

        #region LoadSounds
        public static AudioClip OctopusWav = ModAPI.LoadSound("Sounds/OctopusWav.wav");
        public static AudioClip WebStretch = ModAPI.LoadSound("Sounds/WebStretch.wav");
        public static AudioClip ClawSound = ModAPI.LoadSound("Sounds/Claw.wav");
        public static AudioClip Winder = ModAPI.LoadSound("Sounds/Sand.wav");
        public static AudioClip TransformationSound = ModAPI.LoadSound("Sounds/Transform.wav");
        public static AudioClip Electricity = ModAPI.LoadSound("Sounds/Electricity.wav");
        public static AudioClip Thunder = ModAPI.LoadSound("Sounds/Thunder.wav");
        public static AudioClip Laser = ModAPI.LoadSound("Sounds/Laser.wav");
        public static AudioClip[] OctopusStomp = new AudioClip[]{
            ModAPI.LoadSound("Sounds/OctopusStomp1.wav"),
            ModAPI.LoadSound("Sounds/OctopusStomp3.wav")
        };
        public static AudioClip[] WebSFX =
        {
            ModAPI.LoadSound("Sounds/Web1.wav"),
            ModAPI.LoadSound("Sounds/Web2.wav"),
            ModAPI.LoadSound("Sounds/Web3.wav"),
            ModAPI.LoadSound("Sounds/Web4.wav"),
            ModAPI.LoadSound("Sounds/Web5.wav"),
            ModAPI.LoadSound("Sounds/Web6.wav")
        };
        public static Sprite[] SandBlood =
{
            ModAPI.LoadSprite("Art/TempForScripts/Sand1.png"),
            ModAPI.LoadSprite("Art/TempForScripts/Sand2.png"),
            ModAPI.LoadSprite("Art/TempForScripts/Sand3.png"),
            ModAPI.LoadSprite("Art/TempForScripts/Sand4.png")
        };
        public static Sprite sanddrip = ModAPI.LoadSprite("Art/TempForScripts/invis.png");
        #endregion

        #region LoadOther
        public static GameObject SandImpact;
        public static GameObject SandWhirlwind;

        public static GameObject VenomTenticle;
        public static GameObject CarnageTenticle;

        public static GameObject VenomBlast;
        public static GameObject CarnageBlast;

        public static List<SkinsDictionary> skinsIcons = new List<SkinsDictionary>();
        public static string ModLocation = ModAPI.Metadata.MetaLocation;

        #endregion

        #region Structs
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
            public interface IUse2
            {
                void Use2();
            }

            public interface ISwap
            {
                void Swap();
            }

            public static List<Sprite> LimbSprites(string FilePath)
            {
                List<Sprite> limbSprites = new List<Sprite>();

                string[] spriteNames = { "Head", "UpperBody", "MiddleBody", "LowerBody", "UpperArmFront", "LowerArmFront", "UpperArm", "LowerArm", "UpperLegFront", "LowerLegFront", "FootFront", "UpperLeg", "LowerLeg", "Foot" };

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
                    }
                }

                return limbSprites;
            }

            public static void AddMoreSkinsToIconChanger(string CharacterName, string icon)
            {
                var realCharacterName = "[" + CategoryName + "] " + CharacterName;
                bool found = true;
                foreach (var skinthing in Mod.skinsIcons)
                {
                    if (skinthing.characterName == realCharacterName)
                    {
                        skinthing.icons.Add(ModAPI.LoadSprite("Art/Thumbnails/" + icon + ".png"));
                        found = false;
                    }
                }

                if (found)
                {
                    var bob = new SkinsDictionary()
                    {
                        characterName = "[" + CategoryName + "] " + CharacterName
                    };
                    bob.icons.Add(ModAPI.LoadSprite("Art/Thumbnails/" + icon + ".png"));
                    Mod.skinsIcons.Add(bob);
                }
            }

            public static ItemButtonBehaviour GetIcon(string spawnableAsset)
            {
                foreach (ItemButtonBehaviour item in GameObject.FindObjectsOfType<ItemButtonBehaviour>(true)) { if (item.Item != null) if (item.Item.name == spawnableAsset) return item; }
                return null;
            }

            public static void CreateHuman(string name, string description, string FileName, string Thumbname, Action<GameObject> AfterSpawn = null, string OrderOverride = null, Sprite Flesh = null, Sprite Bone = null)
            {
                var bob = new SkinsDictionary()
                {
                    characterName = "[" + CategoryName + "] " + name
                };
                bob.icons.Add(ModAPI.LoadSprite("Art/Thumbnails/" + Thumbname + ".png"));
                Mod.skinsIcons.Add(bob);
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
                            var flesh = Flesh?.texture;
                            var bone = Bone?.texture;

                            if (skin != null && flesh != null && bone != null)
                                person.SetBodyTextures(skin, flesh, bone);
                            else if (skin != null && flesh != null)
                                person.SetBodyTextures(skin, flesh);
                            else if (skin != null)
                                person.SetBodyTextures(skin);

                            var menu = Instance.AddComponent<TextureMenu>();
                            menu.CreateUI();
                            menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/" + Thumbname + ".png"), ModAPIPlus.LimbSprites("Art/Skins/" + FileName + "/"), null, null, ModAPI.LoadSprite("Art/Skins/" + FileName + "/Cape.png"), ModAPI.LoadSprite("Art/Skins/" + FileName + "/CapeThing.png"));

                            Timtam.MakeCustomSkin(person, ModAPIPlus.LimbSprites("Art/Skins/" + FileName + "/"), false, true);
                        }
                        + AfterSpawn
                        + new Action<GameObject>((Instance) =>
                        {
                            var menu = Instance.GetComponent<TextureMenu>();
                            var spawnIconButton = ModAPIPlus.GetIcon("[" + CategoryName + "] " + name);
                            foreach (var button in menu.Buttons)
                            {
                                if (button.GetComponent<Image>().sprite == spawnIconButton.GetComponent<Image>().sprite)
                                {
                                    button.GetComponent<Button>().onClick.Invoke();
                                    menu.ChangeTexture(menu.SelectedSkin);
                                }
                            }
                            var person = Instance.GetComponent<PersonBehaviour>();
                            foreach (var limb in person.Limbs)
                            {
                                int index = person.Limbs.ToList().IndexOf(limb);
                                if (index >= 4 && index <= 9)
                                {
                                    limb.transform.position += Vector3.right * Mathf.Sign(person.gameObject.transform.localScale.x) * ModAPI.PixelSize;
                                }
                            }
                        })
                    }
                );
            }

            public static void CreateObject(string originalObject, string name, string description, string FileName, string Thumbname, Action<GameObject> AfterSpawn = null, string OrderOverride = null, bool ChangeColsAndMass = true)
            {
                ModAPI.Register(
                    new Modification()
                    {
                        OriginalItem = ModAPI.FindSpawnable(originalObject),
                        NameOverride = "[" + CategoryName + "] " + name,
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
        #endregion
        
        public static void OnLoad()
        {
            ModAPI.RegisterInput("Nova's Custom Input Key", "NovaKeyActivation", KeyCode.H);
            ModAPI.RegisterInput("Nova's Power Swap Key", "NovaSwapActivation", KeyCode.J);

            if (GameObject.Find("Canvas").transform.FindChild("Mods"))
            {
                foreach (var text in GameObject.Find("Canvas").transform.FindChild("Mods").GetComponentsInChildren<TextMeshProUGUI>())
                {
                    TextMeshProUGUI tex = null;

                    try
                    {
                        tex = text.transform.parent.parent.FindChild("enabled").GetChild(0).GetComponent<TextMeshProUGUI>();
                        
                    }
                    catch
                    {
                        tex = null;
                    }

                    if (tex == null)
                        continue;

                    if (text.text.Contains("Floating Bug Fix") && tex.transform.parent.gameObject.activeInHierarchy)
                    {
                        UISoundBehaviour.Main.Error();
                        DialogButton button1 =
                            new DialogButton("Disable", true, () =>
                            {
                                text.transform.parent.parent.FindChild("toggle button").GetComponent<Button>().onClick.Invoke();
                            });

                        DialogButton button2 =
                            new DialogButton("Ignore", true);

                        DialogBoxManager.Dialog("Floating Bug Fix creates errors with " + CategoryName + ", do you want to disable this mod?", button1, button2).transform.localPosition += new Vector3(0, 300);
                    }
                }
            }

            if (UserPreferenceManager.Current.GorelessMode == true || UserPreferenceManager.Current.GoreMode == GoreShaderMode.Legacy)
            {
                UISoundBehaviour.Main.Error();

                bool isGoreless = false;
                bool isLegacy = false;
                if (UserPreferenceManager.Current.GorelessMode == true)
                {
                    isGoreless = true;
                }

                if (UserPreferenceManager.Current.GoreMode == GoreShaderMode.Legacy)
                {
                    isLegacy = true;
                }

                DialogButton button1 =
                    new DialogButton("Fix", true, () =>
                    {
                        UserPreferenceManager.Current.GoreMode = GoreShaderMode.Default;
                        UserPreferenceManager.Current.GorelessMode = false;
                        UserPreferenceManager.Save();
                    });

                DialogButton button2 =
                    new DialogButton("Ignore", true);

                DialogBoxManager.Dialog(
                    "<color=\"red\">" +
                    (isGoreless ? "Goreless Mode is enabled," : "") +
                    (isGoreless && isLegacy ? " and " : "") +
                    (isLegacy ? "Legacy gore shader is enabled," : "") +
                    CategoryName + " will not work as intended.",
                    new DialogButton[] { button1, button2 }
                );
            }

            #region Settings
            Settings.main = new Settings();
            Settings.main.AddSetting("UI Size", "Adjust the UI scale if it is incorrect", "UISize", 0.9f, typeof(float), 0.5f, 1.5f);
            Settings.main.AddSetting("Stronger healing", "Automatically enables the Speed Healing power on entities using the slower varient.", "SpeedHeal", false, typeof(bool));
            Settings.main.AddSetting("Durability", "Changes the damage dampening on speed healing and super strength, divides impact damage variable by whatever is inputted in this setting, and stacks if it has both strength and healing.", "DamDamp", 10, typeof(int), 1, 40);
            Settings.main.AddSetting("Default Web Type", "(1 = normal, 2 = connector, 3 = grapple, 4 = electric, 5 = webshot, 6 = none)", "DefaultWeb", 1, typeof(int), 1, 6);
            Settings.main.AddSetting("Synced Web Type", "When enabled, it will make all limbs with the web ability use the same web type when one is changed", "SyncedWeb", false, typeof(bool));
            Settings.main.AddSetting("Rigid Webs", "Will change the joint type of the webs from being springy to stiff.", "RigidWebs", false, typeof(bool));
            Settings.main.AddSetting("Rigid Web Strength", "Adjusts the strength a rigid joint can take before breaking.", "RigidWebStrength", 5000, typeof(int));
            Settings.main.AddSetting("Web Length", "Adjust the length a web can shoot from.", "WebLength", 25f, typeof(float));
            Settings.main.AddSetting("Webshot force", "Adjust the force a webshot is shot at.", "WebshotForce", 10f, typeof(float));
            Settings.main.AddSetting("Wall Climbing Force", "Adjust the strength that characters stick to walls.", "WallClimbForce", 500, typeof(int));
            Settings.main.AddSetting("Venom Aggrevation", "Toggles whether venom is effected by metal objects or not", "VenomAggrevation", true, typeof(bool));
            Settings.main.AddSetting("Default Symbiote Skin", "Set the default skin used by the venom symbiote (Case Sensitive)", "DefaultVenom", "Venom", typeof(string));
            Settings.main.LoadAll();
            #endregion

            #region Assetbundles
            SettingsMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Settings Menu");
            SettingsMenu.StringSetting = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "String");
            SettingsMenu.FloatSetting = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Float");
            SettingsMenu.IntSetting = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Int");
            SettingsMenu.BoolSetting = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Bool");
            MrNegative.DevilEffect = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/devileffect"), "Devil Effect");
            MrNegative.DevilAura = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/devileffect"), "Devil Aura");
            MrNegative.EnergyBlast = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/devileffect"), "Energy Blast");
            MrNegative.DevilExplosion = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/devileffect"), "Devil Explosion");
            MrNegative.EnergyCharge = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/devileffect"), "Energy Charge");
            TextureMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Skin Menu");
            InternalPowerMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "InternalAbilityMenu");
            PowerMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Ability Menu");
            AbilityMenus.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Ability Menus");
            TextureMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Skin Menu");
            Sandman.sand = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/pfx"), "Sand");
            FakeNotifDissapearer.Start = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/hovername"), "HoverName");

            Mod.VenomTenticle = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/symiotes"), "VenomTenticles");
            Mod.CarnageTenticle = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/symiotes"), "CarnageTenticles");
            Mod.VenomBlast = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/symiotes"), "VenomTenticleBlast");
            Mod.CarnageBlast = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/symiotes"), "CarnageTenticleBlast");

            Mod.SandImpact = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/pfx"), "SandImpact");
            Mod.SandWhirlwind = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/pfx"), "WindSand");
            #endregion

            MrNegative.DarknessPrefab = ModAPI.FindSpawnable("Decimator").Prefab.GetComponent<DecimatorBehaviour>().BlackHole.transform.Find("darkness").gameObject;
        }

        public static void Main()
        {

            ModAPI.RegisterCategory(CategoryName, "Category for Nova's Spider-Man Mod", ModAPI.LoadSprite("icon.png"));

            List<AudioClip> tracks = ModAPI.FindSpawnable("Jukebox").Prefab.GetComponent<JukeboxBehaviour>().tracks.ToList();

            tracks.Add(ModAPI.LoadSound("Sounds/spiderman-60s.wav"));

            ModAPI.FindSpawnable("Jukebox").Prefab.GetComponent<JukeboxBehaviour>().tracks = tracks.ToArray();

            #region Characters

            ModAPIPlus.CreateHuman("Peter Parker (Spider-Man)", "With Great Power... Comes Great Responsibility. <color=\"yellow\">\n \n- Activate arm to shoot webs \n- Activate with custom activator (typically H) to change web type (Normal, Connector, Grapple, Electric, Webshot, None)\nActivate feet to climb walls", "Peter Parker", "Peter Parker", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                WallClimbing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/WallClimb.png")).EnablePower();

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                UnityEvent SkinLayerAddEvent = new UnityEvent();

                SkinLayerAddEvent.AddListener(new UnityAction(() =>
                {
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
                }));

                UnityEvent SkinLayerRemoveEvent = new UnityEvent();

                SkinLayerRemoveEvent.AddListener(new UnityAction(() =>
                {
                    foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (Limbs.gameObject.name.Contains("ArmFront"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        }

                        if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        }

                        if (Limbs.name.Contains("LowerBody"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingOrder -= 4;
                        }
                    }
                }));

                var gooner = new UnityEvent();
                var gooner2 = new UnityEvent();

                var goon = new UnityAction(() =>
                {
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                        limb.PhysicalBehaviour.BulletPenetration = false;
                    }
                });

                var goon2 = new UnityAction(() =>
                {
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                    }
                });

                gooner.AddListener(goon);
                gooner2.AddListener(goon2);

                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Peter Parker Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter Unmasked/"));
                menu.AddButton("Mask Up", ModAPI.LoadSprite("Art/Thumbnails/Peter Mask Up.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter Mask Up/"));
                menu.AddButton("Civillian", ModAPI.LoadSprite("Art/Thumbnails/Peter Parker Civillian.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter Parker Civillian/"));
                menu.AddButton("Battle Damaged", ModAPI.LoadSprite("Art/Thumbnails/Battle Damaged Peter.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Battle Damaged Peter/"));
                menu.AddButton("Superior Suit", ModAPI.LoadSprite("Art/Thumbnails/Superior Spider-Man.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Superior Spider-Man/"));
                menu.AddButton("Spider-Man Blue", ModAPI.LoadSprite("Art/Thumbnails/Spider-Man Blue.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Spider-Man Blue/"));
                menu.AddButton("Bombastic Bagman", ModAPI.LoadSprite("Art/Thumbnails/Bombastic Bagman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Bombastic Bagman/"));
                menu.AddButton("Future Foundation", ModAPI.LoadSprite("Art/Thumbnails/Future Foundation.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Future Foundation/"));
                menu.AddButton("Big Time Suit", ModAPI.LoadSprite("Art/Thumbnails/Big Time.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Big Time/"));
                menu.AddButton("MK 1", ModAPI.LoadSprite("Art/Thumbnails/MK 1.png"), ModAPIPlus.LimbSprites("Art/AltSkins/MK 1/"), gooner, gooner2);
                menu.AddButton("Homemade Wrestler Suit", ModAPI.LoadSprite("Art/Thumbnails/Homemade Wrestler Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Homemade Wrestler Suit/"));
                menu.AddButton("Wrestler Suit", ModAPI.LoadSprite("Art/Thumbnails/Wrestler Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Wrestler Suit/"));
                menu.AddButton("Underwear Suit", ModAPI.LoadSprite("Art/Thumbnails/Underwear Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Underwear Suit/"));
                menu.AddButton("Web-Man", ModAPI.LoadSprite("Art/Thumbnails/Web-Man.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Web-Man/"));
                menu.AddButton("Arach-Knight", ModAPI.LoadSprite("Art/Thumbnails/Arach-Knight.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Arach-Knight/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Arach-Knight/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Arach-Knight/CapeThing.png"));
                menu.AddButton("X-Spider", ModAPI.LoadSprite("Art/Thumbnails/X-Spider.png"), ModAPIPlus.LimbSprites("Art/AltSkins/X-Spider/"));
                menu.AddButton("X-Spider No Jacket", ModAPI.LoadSprite("Art/Thumbnails/X-Spider No Jacket.png"), ModAPIPlus.LimbSprites("Art/AltSkins/X-Spider No Jacket/"));
                menu.AddButton("Earth 6160 (New Ultimate)", ModAPI.LoadSprite("Art/Thumbnails/Earth 6160.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Earth 6160/"));
                menu.AddButton("Earth 6160 Peter (New Ultimate)", ModAPI.LoadSprite("Art/Thumbnails/Peter Earth 6160.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter Earth 6160/"), SkinLayerAddEvent, SkinLayerRemoveEvent);
                menu.AddButton("Earth 6160 Unmasked (New Ultimate)", ModAPI.LoadSprite("Art/Thumbnails/Earth 6160 Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Earth 6160 Unmasked/"));
                menu.AddButton("Last Stand", ModAPI.LoadSprite("Art/Thumbnails/Last Stand.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Last Stand/"));
                menu.AddButton("Ben Riley", ModAPI.LoadSprite("Art/Thumbnails/Ben Riley.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Ben Riley/"));
                menu.AddButton("Ben Riley Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Ben Riley Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Ben Riley Unmasked/"));
                menu.AddButton("Kaine", ModAPI.LoadSprite("Art/Thumbnails/Kaine.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Kaine/"));
                menu.AddButton("Japanese Spider-Man", ModAPI.LoadSprite("Art/Thumbnails/Japanese Spider-Man.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Japanese Spider-Man/"));
                menu.AddButton("Insomniac Suit", ModAPI.LoadSprite("Art/Thumbnails/Insomniac Peter.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Insomniac Peter/"));
                menu.AddButton("Anti-Ock Suit", ModAPI.LoadSprite("Art/Thumbnails/Anti-Ock.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Anti-Ock/"));
                menu.AddButton("Electro-Proof Suit", ModAPI.LoadSprite("Art/Thumbnails/Electro-Proof.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Electro-Proof/"));
                menu.AddButton("Peter B. Parker", ModAPI.LoadSprite("Art/Thumbnails/Peter B. Parker.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter B. Parker/"));
                menu.AddButton("Spider-Noir", ModAPI.LoadSprite("Art/Thumbnails/Spider-Noir.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Spider-Noir/"), SkinLayerAddEvent, SkinLayerRemoveEvent);
                menu.AddButton("Spider-Punk", ModAPI.LoadSprite("Art/Thumbnails/Spider-Punk.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Spider-Punk/"));
                menu.AddButton("Spider-Man India", ModAPI.LoadSprite("Art/Thumbnails/Spider-Man India.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Spider-Man India/"), SkinLayerAddEvent, SkinLayerRemoveEvent);
                menu.AddButton("Spider-Clan", ModAPI.LoadSprite("Art/Thumbnails/Spider-Clan.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Spider-Clan/"));
                menu.AddButton("Spider-Wolf", ModAPI.LoadSprite("Art/Thumbnails/Spider-Wolf.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Spider-Wolf/"));
                menu.AddButton("Spectacular Spider-Man", ModAPI.LoadSprite("Art/Thumbnails/Spectacular.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Spectacular/"));
                menu.AddButton("Homecoming Homemade Suit", ModAPI.LoadSprite("Art/Thumbnails/Holland Homemade Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Holland Homemade Suit/"));
                menu.AddButton("Homecoming Suit", ModAPI.LoadSprite("Art/Thumbnails/Homecoming.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Homecoming/"));
                menu.AddButton("Far From Home Suit", ModAPI.LoadSprite("Art/Thumbnails/FFH.png"), ModAPIPlus.LimbSprites("Art/AltSkins/FFH/"));
                menu.AddButton("TASM 1 Suit", ModAPI.LoadSprite("Art/Thumbnails/TASM 1.png"), ModAPIPlus.LimbSprites("Art/AltSkins/TASM 1/"));
                menu.AddButton("TASM 2 Suit", ModAPI.LoadSprite("Art/Thumbnails/TASM 2.png"), ModAPIPlus.LimbSprites("Art/AltSkins/TASM 2/"));
                menu.AddButton("Raimi Suit", ModAPI.LoadSprite("Art/Thumbnails/Raimi.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Raimi/"));
                menu.AddButton("Peter 1", ModAPI.LoadSprite("Art/Thumbnails/Peter 1.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter 1/"));
                menu.AddButton("Peter 1 Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Peter 1 Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter 1 Unmasked/"));
                menu.AddButton("Peter 2", ModAPI.LoadSprite("Art/Thumbnails/Peter 2.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter 2/"));
                menu.AddButton("Peter 2 Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Peter 2 Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter 2 Unmasked/"));
                menu.AddButton("Peter 3", ModAPI.LoadSprite("Art/Thumbnails/Peter 3.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter 3/"));
                menu.AddButton("Peter 3 Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Peter 3 Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Peter 3 Unmasked/"));
                menu.AddButton("Bully Maguire", ModAPI.LoadSprite("Art/Thumbnails/Bully Maguire.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Bully Maguire/"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.gameObject.name.Contains("LowerArm"))
                    {
                        WebSlinging.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Web.png"));
                        limb.GetComponent<WebSlinging>().EnablePower();
                    }
                }

            }, "a");

            #region spiderskins
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter Parker Unmasked");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter Mask Up");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter Parker Civillian");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Battle Damaged Peter");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Superior Spider-Man");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Spider-Man Blue");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Future Foundation");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Bombastic Bagman");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Big Time");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Homemade Wrestler Suit");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Wrestler Suit");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Underwear Suit");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Web-Man");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Arach-Knight");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "X-Spider");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "X-Spider No Jacket");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Earth 6160");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter Earth 6160");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Earth 6160 Unmasked");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Last Stand");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Ben Riley");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Ben Riley Unmasked");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Kaine");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Japanese Spider-Man");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Insomniac Peter");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Anti-Ock");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Electro-Proof");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter B. Parker");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Spider-Noir");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Spider-Punk");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Spider-Man India");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Spider-Clan");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Spider-Wolf");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Spectacular");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Holland Homemade Suit");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Homecoming");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "FFH");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "TASM 1");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "TASM 2");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Raimi");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter 1");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter 1 Unmasked");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter 2");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter 2 Unmasked");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter 3");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Peter 3 Unmasked");
            ModAPIPlus.AddMoreSkinsToIconChanger("Peter Parker", "Bully Maguire");
            #endregion

            ModAPIPlus.CreateHuman("Miles Morales (Spider-Man)", "Everyone keeps telling me how my story is supposed to go. Nah, I'm-a do my own thing. <color=\"yellow\">\n \n- Activate arm to shoot webs \n- Activate with custom activator (typically H) to change web type (Normal, Connector, Grapple, Electric, Webshot, None)\nActivate feet to climb walls", "Miles Morales", "Miles Morales", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                WallClimbing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/WallClimb.png")).EnablePower();
                Phase.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Invisible.png")).EnablePower();

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Miles Morales Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Miles Morales Unmasked/"));
                menu.AddButton("Mask Up", ModAPI.LoadSprite("Art/Thumbnails/Miles Mask Up.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Miles Mask Up/"));
                menu.AddButton("Civillian", ModAPI.LoadSprite("Art/Thumbnails/Miles Morales Civillian.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Miles Morales Civillian/"));
                menu.AddButton("Battle Damaged", ModAPI.LoadSprite("Art/Thumbnails/Battle Damaged Miles.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Battle Damaged Miles/"));
                menu.AddButton("Homemade Suit", ModAPI.LoadSprite("Art/Thumbnails/Homemade Suit Miles.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Homemade Suit Miles/"));
                menu.AddButton("20th Anniversery", ModAPI.LoadSprite("Art/Thumbnails/20th Anniversery.png"), ModAPIPlus.LimbSprites("Art/AltSkins/20th Anniversery/"));
                menu.AddButton("Into the Spider-Verse", ModAPI.LoadSprite("Art/Thumbnails/Miles Spider-Verse.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Miles Spider-Verse/"));
                menu.AddButton("Leap of Faith Suit", ModAPI.LoadSprite("Art/Thumbnails/Leap of Faith Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Leap of Faith Suit/"));
                menu.AddButton("Leap of Faith Suit Hood Down", ModAPI.LoadSprite("Art/Thumbnails/Leap of Faith Hood Down.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Leap of Faith Hood Down/"));
                menu.AddButton("Across the the Spider-Verse", ModAPI.LoadSprite("Art/Thumbnails/Across the Spider-Verse.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Across the Spider-Verse/"));
                menu.AddButton("Training Suit", ModAPI.LoadSprite("Art/Thumbnails/Miles Training Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Miles Training Suit/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Miles Training Suit/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Miles Training Suit/CapeThing.png"));
                menu.AddButton("Miles G. Morales", ModAPI.LoadSprite("Art/Thumbnails/Miles G. Morales.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Miles G. Morales/"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.gameObject.name.Contains("LowerArm"))
                    {
                        WebSlinging.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Web.png"));
                        limb.GetComponent<WebSlinging>().EnablePower();
                        ShockerArms.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Miles.png"));
                        limb.gameObject.AddComponent<AbilityCycler>().targetPowers = limb.gameObject.name.Contains("Front")?TargettedLimb.FrontArm:TargettedLimb.BackArm;
                    }
                }
            }, "a");

            #region mileskins
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Miles Morales Unmasked");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Miles Mask Up");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Miles Morales Civillian");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "20th Anniversery");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Homemade Suit Miles");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Miles Spider-Verse");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Leap of Faith Suit");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Leap of Faith Hood Down");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Miles Morales Civillian");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Across the Spider-Verse");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Miles Training Suit");
            ModAPIPlus.AddMoreSkinsToIconChanger("Miles Morales", "Miles G. Morales");
            #endregion

            ModAPIPlus.CreateHuman("Aunt May", "You remind me of your uncle. Brave, stubborn, and always late for supper.", "Aunt May", "Aunt May", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                

                var menu = Instance.GetComponent<TextureMenu>();

                DynamicCape.CreateCapeForPerson(person, person.Limbs[3], ModAPI.LoadSprite("Art/Skins/Aunt May/Cloak.png").texture, new Vector2(ModAPI.PixelSize * -2.5f, ModAPI.PixelSize));

            }, "a");

            ModAPIPlus.CreateHuman("Uncle Ben", "With great power comes great responsibility!!", "Uncle Ben", "Uncle Ben", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Jefferson Davis", "You don't need powers to stand tall. You just need a spine and a reason.", "Jefferson Davis", "Jefferson Davis", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Ganke Lee", "I told you, you don't know the full extent of your powers yet.", "Ganke Lee", "Ganke Lee", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Ned Leeds", "I'm Spider-Man's Best Friend!", "Ned Leeds", "Ned Leeds", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                foreach (var limb in person.Limbs)
                {
                    int index = person.Limbs.ToList().IndexOf(limb);
                    if (index >= 4 && index <= 9)
                    {
                        limb.transform.position -= Vector3.right * Mathf.Sign(person.gameObject.transform.localScale.x) * ModAPI.PixelSize;
                    }
                }

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Mary Jane Watson", "Face it, Tiger... you just hit the jackpot!", "Mary Jane Watson", "Mary Jane Watson", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Gwen Stacy", "In every universe Gwen Stacy falls for Spider-Man and in every universe, it doesn't end well...<color=\"yellow\">\n \n- Activate arm to shoot webs \n- Activate with custom activator (typically H) to change web type (Normal, Connector, Grapple, Electric, Webshot, None)\nActivate feet to climb walls", "Gwen Stacy", "Gwen Stacy", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                WallClimbing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/WallClimb.png")).EnablePower();

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();

                menu.AddButton("Spider-Man Blue", ModAPI.LoadSprite("Art/Thumbnails/Gwen Blue.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Gwen Blue/"));
                menu.AddButton("Ghost-Spider", ModAPI.LoadSprite("Art/Thumbnails/Ghost-Spider.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Ghost-Spider/"));

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("LowerArm"))
                    {
                        WebSlinging.SetPower(person, Limbs, ModAPI.LoadSprite("Art/UI/Icons/Web.png"));
                        Limbs.GetComponent<WebSlinging>().EnablePower();
                    }

                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.name.Contains("UpperBody"))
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
            ModAPIPlus.AddMoreSkinsToIconChanger("Gwen Stacy", "Gwen Blue");
            ModAPIPlus.AddMoreSkinsToIconChanger("Gwen Stacy", "Ghost-Spider");

            ModAPIPlus.CreateHuman("Harry Osborn", "One day Spider-Man will pay. I swear on my father's grave Spider-Man will pay.", "Harry Osborn", "Harry Osborn", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.5f);
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));

                var menu = Instance.GetComponent<TextureMenu>();

                menu.AddButton("Raimi Harry", ModAPI.LoadSprite("Art/Thumbnails/Harry Raimi.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Harry Raimi/"));
                menu.AddButton("Raimi New Goblin", ModAPI.LoadSprite("Art/Thumbnails/Harry New Goblin.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Harry New Goblin/"));
                menu.AddButton("Harry Goblin", ModAPI.LoadSprite("Art/Thumbnails/Harry Goblin.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Harry Goblin/"));
                menu.AddButton("Earth 6160 Green Goblin", ModAPI.LoadSprite("Art/Thumbnails/Ultimate Harry.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Ultimate Harry/"));

            }, "a");

            ModAPIPlus.CreateHuman("Flash Thompson", "My fist breaking your teeth, that's the accident.", "Flash Thompson", "Flash Thompson", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();


                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("J. Jonah Jameson", "Spider-Man? More like Spider-Menace!", "J. Jonah Jameson", "J. Jonah Jameson", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();


                var menu = Instance.GetComponent<TextureMenu>();

                menu.AddButton("Spider-Suit", ModAPI.LoadSprite("Art/Thumbnails/Spider-Suit Jameson.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Spider-Suit Jameson/"));

            }, "a");
            ModAPIPlus.AddMoreSkinsToIconChanger("J. Jonah Jameson", "Spider-Suit Jameson");

            ModAPIPlus.CreateHuman("Spider-Man 2099", "I'm this dimension's one and only Spider-Man, But I'm not like the others. I don't always like what I have to do. But I know I have to be the one to do it. I've given up too much to stop now.<color=\"yellow\">\n \n- Activate arm to shoot webs \n- Activate with custom activator (typically H) to change web type (Normal, Connector, Grapple, Electric, Webshot, None)\nActivate feet to climb walls\nAlso has claws", "Spider-Man 2099", "Spider-Man 2099", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                WallClimbing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/WallClimb.png"));

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/2099 Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/2099 Unmasked/"), null, null, ModAPI.LoadSprite("Art/AltSkins/2099 White/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/2099 White/CapeThing.png"));
                menu.AddButton("White Suit", ModAPI.LoadSprite("Art/Thumbnails/2099 White.png"), ModAPIPlus.LimbSprites("Art/AltSkins/2099 White/"), null, null, ModAPI.LoadSprite("Art/AltSkins/2099 White/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/2099 White/CapeThing.png"));
                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Spider-Man 2099/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Spider-Man 2099/CapeThing.png"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.gameObject.name.Contains("LowerArm"))
                    {
                        Claws.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Claws.png"), ModAPI.LoadSprite("Art/Objects/migclaws.png")).EnablePower();
                        WebSlinging.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Web.png")).webColor = Color.red;
                        limb.gameObject.AddComponent<AbilityCycler>().targetPowers = limb.gameObject.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Jessica Drew (Spider-Woman)", "Helping the innocent by hospitalizing the guilty. That's my kind of normal. <color=\"yellow\">\n \n- Activate arm to shoot webs \n- Activate with custom activator (typically H) to change web type (Normal, Connector, Grapple, Electric, Webshot, None)\nActivate feet to climb walls", "Jessica Drew", "Jessica Drew", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                WallClimbing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/WallClimb.png"));

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                UnityEvent SkinLayerAddEvent = new UnityEvent();

                SkinLayerAddEvent.AddListener(new UnityAction(() =>
                {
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
                }));

                UnityEvent SkinLayerRemoveEvent = new UnityEvent();

                SkinLayerRemoveEvent.AddListener(new UnityAction(() =>
                {
                    foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (Limbs.gameObject.name.Contains("ArmFront"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        }

                        if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        }

                        if (Limbs.name.Contains("LowerBody"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingOrder -= 4;
                        }
                    }
                }));

                var gooner = new UnityEvent();
                var gooner2 = new UnityEvent();

                var goon = new UnityAction(() =>
                {
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Incredible");
                    }
                });

                var goon2 = new UnityAction(() =>
                {
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                    }
                });

                gooner.AddListener(goon);
                gooner2.AddListener(goon2);

                foreach (var limb in person.Limbs)
                {
                    if (limb.gameObject.name.Contains("LowerArm"))
                    {
                        WebSlinging.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Web.png"));
                        limb.GetComponent<WebSlinging>().EnablePower();
                    }
                }

            }, "a");

            ModAPIPlus.CreateHuman("Cindy Moon (Silk)", "I may not be at my best. All right, I'm nowhere close to my best. But it doesn't matter. I have to try or else innocent people pay the price. <color=\"yellow\">\n \n- Activate arm to shoot webs \n- Activate with custom activator (typically H) to change web type (Normal, Connector, Grapple, Electric, Webshot, None)\nActivate feet to climb walls", "Silk", "Silk", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                WallClimbing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/WallClimb.png"));

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                UnityEvent SkinLayerAddEvent = new UnityEvent();

                SkinLayerAddEvent.AddListener(new UnityAction(() =>
                {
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
                }));

                UnityEvent SkinLayerRemoveEvent = new UnityEvent();

                SkinLayerRemoveEvent.AddListener(new UnityAction(() =>
                {
                    foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (Limbs.gameObject.name.Contains("ArmFront"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        }

                        if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        }

                        if (Limbs.name.Contains("LowerBody"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingOrder -= 4;
                        }
                    }
                }));

                var gooner = new UnityEvent();
                var gooner2 = new UnityEvent();

                var goon = new UnityAction(() =>
                {
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Incredible");
                    }
                });

                var goon2 = new UnityAction(() =>
                {
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                    }
                });

                gooner.AddListener(goon);
                gooner2.AddListener(goon2);

                foreach (var limb in person.Limbs)
                {
                    if (limb.gameObject.name.Contains("LowerArm"))
                    {
                        WebSlinging.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Web.png"));
                        limb.GetComponent<WebSlinging>().EnablePower();
                    }
                }

            }, "a");

            ModAPIPlus.CreateHuman("Green Goblin", "Spider-Man is all but invincible; but Parker, we can destroy him", "Green Goblin", "Green Goblin", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Norman Osborn", ModAPI.LoadSprite("Art/Thumbnails/Norman Osborn.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Norman Osborn/"));
                menu.AddButton("Battle Damaged", ModAPI.LoadSprite("Art/Thumbnails/Green Goblin Battle Damaged.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Green Goblin Battle Damaged/"));
                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Green Goblin Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Green Goblin Unmasked/"));
                menu.AddButton("Raimi Suit", ModAPI.LoadSprite("Art/Thumbnails/Raimi Goblin.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Raimi Goblin/"));
                menu.AddButton("Battle Damaged Raimi Suit", ModAPI.LoadSprite("Art/Thumbnails/Battle Damaged Raimi Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Battle Damaged Raimi Goblin/"));

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.name.Contains("UpperBody"))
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

            ModAPIPlus.AddMoreSkinsToIconChanger("Green Goblin", "Norman Osborn");
            ModAPIPlus.AddMoreSkinsToIconChanger("Green Goblin", "Green Goblin Battle Damaged");
            ModAPIPlus.AddMoreSkinsToIconChanger("Green Goblin", "Green Goblin Unmasked");
            ModAPIPlus.AddMoreSkinsToIconChanger("Green Goblin", "Raimi Goblin");
            ModAPIPlus.AddMoreSkinsToIconChanger("Green Goblin", "Battle Damaged Raimi Suit");

            ModAPIPlus.CreateHuman("Doc-Ock", "The power of the sun, in the palm of my hand!<color=\"yellow\"> \n \nMove the lower body to move all octo-arms\nActivate individual octo-arms to toggle grip\nActivate individual octo-arms with custom activator (typically H) to toggle lock (don't move when moving lower body)\nActivate lower body with custom activator (typically H) to toggle AI", "Doc-Ock", "Doc-Ock", (Instance) =>
            {
                if (UserPreferenceManager.Current.PhysicsIterations < 128)
                {
                    var a = DialogBoxManager.Notification("<size=150%><color=\"red\"><u>WARNING</u>\n<color=\"yellow\"><size=100%>\nPlease set your physics iteration count to <u>at least 128</u> to use this character. \n You can find this in the General tab of the settings. \n\n <color=\"green\">Higher physics iteration count = better playability");
                    Destroy(Instance);
                    return;
                }
                var person = Instance.GetComponent<PersonBehaviour>();
               
                UnityEvent SkinLayerAddEvent = new UnityEvent();
                SkinLayerAddEvent.AddListener(new UnityAction(() =>
                {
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
                }));

                UnityEvent SkinLayerRemoveEvent = new UnityEvent();

                SkinLayerRemoveEvent.AddListener(new UnityAction(() =>
                {
                    foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (Limbs.gameObject.name.Contains("ArmFront"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        }

                        if (Limbs.gameObject.name.Contains("LegFront") || Limbs.gameObject.name.Contains("FootFront"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        }

                        if (Limbs.name.Contains("LowerBody"))
                        {
                            Limbs.GetComponent<SpriteRenderer>().sortingOrder -= 4;
                        }
                    }
                }));

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Insomniac", ModAPI.LoadSprite("Art/Thumbnails/Insomniac Doc-Ock.png"), ModAPIPlus.LimbSprites("Art/Altskins/Insomniac Doc-Ock/"));
                menu.AddButton("Raimi", ModAPI.LoadSprite("Art/Thumbnails/Raimi Ock.png"), ModAPIPlus.LimbSprites("Art/Altskins/Raimi Ock/"), SkinLayerAddEvent, SkinLayerRemoveEvent);

                DocOckArms.CreateArmsForPerson(person, ModAPI.LoadTexture("Art/Skins/Doc-Ock/Tail.png"));

            }, "a");

            #region doc-ockskins
            ModAPIPlus.AddMoreSkinsToIconChanger("Doc-Ock", "Insomniac Doc-Ock"); 
            ModAPIPlus.AddMoreSkinsToIconChanger("Doc-Ock", "Raimi Ock");
            #endregion

            ModAPIPlus.CreateHuman("Eddie Brock", "We are Venom!<color=\"yellow\">\n\nActivate head with custom activation key (typically H) to transform into monster venom", "Eddie Brock", "Eddie Brock", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                MonsterTransformationBase.SetPower<MonsterVenomTransform>(person, person.Limbs[0], Mod.venomIcon).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Venom", ModAPI.LoadSprite("Art/Thumbnails/Venom.png"), ModAPIPlus.LimbSprites("Art/Skins/Venom/"));
            }, "a");

            ModAPIPlus.CreateHuman("Cletus Kasaday", "I'm done playing with the small fry. I need a bite at something bigger! I need to spread this thing far and wide! I need to spread real carnage!<color=\"yellow\">\n\nActivate head with custom activation key (typically H) to transform into carnage!", "Cletus Kasaday", "Cletus Kasaday", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                MonsterTransformationBase.SetPower<MonsterCarnageTransform>(person, person.Limbs[0], Mod.venomIcon).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Curt Connors", "All these souls... lost and alone. I can save them. I can cure them..<color=\"yellow\">\n\nActivate head with custom activation key (typically H) to transform the user into the lizard!", "Curt Connors", "Curt Connors", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).AttemptAddingToList = false;
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).AttemptAddingToList = false;

                MonsterTransformationBase.SetPower<MonsterLizard>(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Lizard.png"), new List<CustomLimb> 
                { 
                    new CustomLimb(ModAPI.LoadSprite("Art/Skins/Monster Lizard/Tail.png"), "Tail", new Vector2(0.65f, -0.19f), new Vector2(-0.8f, 0.26f), LimbBehaviour.BodyPart.Arms, "LowerBody", LayerType.Under),
                    new CustomLimb(ModAPI.LoadSprite("Art/Skins/Monster Lizard/TailEnd.png"), "TailEnd", new Vector2(0.83f, -0.07f), new Vector2(-0.67f, 0.25f), LimbBehaviour.BodyPart.Arms,"Tail", LayerType.Under)
                }).EnablePower();
                
                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("LowerArmFront"))
                    {
                        Limbs.Collider.enabled = false;
                    }
                }


            }, "a");

            ModAPIPlus.CreateHuman("Kraven", "Spider-Man is all but invincible; but Parker, we can destroy him", "Kraven", "Kraven", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), true).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.7f).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
            }, "a");

            ModAPIPlus.CreateHuman("Chameleon", "Who are you? You got powers too? You one of the special people? You a mutant?<color=\"yellow\">\n\nActivate head after touching someone to turn into them!", "Chameleon", "Chameleon", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();

                Transformation.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Transformation.png")).EnablePower();

            }, "a");

            ModAPIPlus.CreateHuman("Mr Negative", "Life is but a moment, a meaningless grain of sand.<color=\"yellow\">\n\n Activate head with custom activator key (typically H) to shift to negative mode\n Activate lower arms with custom activators to enable negative corruption, if a person is hit with this they will become the negative version of themselves.", "Mr Negative", "Mr Negative", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                MrNegative.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/NegativeTransform.png")).EnablePower();

                Clone.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Minion.png"), "Disintegration", new List<List<Sprite>>()
                {
                    ModAPIPlus.LimbSprites("Art/Skins/Inner Demon 1/"),
                    ModAPIPlus.LimbSprites("Art/Skins/Inner Demon 2/"),
                    ModAPIPlus.LimbSprites("Art/Skins/Inner Demon 3/")
                }).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Insomniac Martin Li", ModAPI.LoadSprite("Art/Thumbnails/Insomniac Martin Li.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Insomniac Martin Li/"));
                menu.AddButton("Mr Negative Alt", ModAPI.LoadSprite("Art/Thumbnails/Mr Negative Beta.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Mr Negative Beta/"));
                foreach (var limb in person.Limbs)
                {
                    if (limb.gameObject.name.Contains("LowerArm"))
                    {
                        MrNegative.Corrupt.SetPower(limb, ModAPI.LoadSprite("Art/UI/Icons/Corrupt.png")).EnablePower();
                        MrNegative.EnergyBlastPow.SetPower(limb, ModAPI.LoadSprite("Art/UI/Icons/Web.png"));
                        limb.gameObject.AddComponent<AbilityCycler>().targetPowers = limb.gameObject.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
                    }
                }
            }, "a");
            
            #region mrnegativeskins
            ModAPIPlus.AddMoreSkinsToIconChanger("Mr Negative", "Insomniac Martin Li");
            ModAPIPlus.AddMoreSkinsToIconChanger("Mr Negative", "Mr Negative Beta");
            #endregion

            ModAPIPlus.CreateHuman("Sandman", "I didn't choose to be this. The only thing left of me now... is my daughter.<color=\"yellow\">\nActivate any limb to grow with sand (grows all attached limbs, aka, activating upper arm also activates lower arm)", "Sandman", "Sandman", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                Clone.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Minion.png"), Mod.SandImpact, new List<List<Sprite>>()
                {
                    ModAPIPlus.LimbSprites("Art/Skins/Sand Minion/")
                }, (itnance) =>
                {
                    var persnon = itnance.GetComponent<PersonBehaviour>();
                    persnon.SetBloodColour(244, 233, 164);
                    persnon.SetRottenColour(244, 233, 164);
                    persnon.SetBruiseColor(244, 233, 164);
                    persnon.SetSecondBruiseColor(244, 233, 164);
                    persnon.SetThirdBruiseColor(244, 233, 164);
                    foreach (var limb in persnon.Limbs)
                    {
                        limb.BloodLiquidType = SMLiquid.ID;
                        limb.CirculationBehaviour.ClearLiquid();
                        limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid(SMLiquid.ID), 1f);
                        PhysicalProperties sand = Instantiate(ModAPI.FindPhysicalProperties("Rock"));
                        limb.PhysicalBehaviour.Properties = sand;
                        limb.CirculationBehaviour.ImmuneToDamage = true;
                        limb.BloodDecal = Instantiate(limb.BloodDecal);
                        limb.BloodDecal.name = "Sandman Blood Decal";
                        limb.BloodDecal.Sprites = Mod.SandBlood;
                    }

                }, true).EnablePower();

                foreach (var limb in person.Limbs)
                {
                    limb.gameObject.AddComponent<LimbReattacher>();

                    if (limb.name.Contains("LowerArm"))
                    {
                        GrabberPower.SetPower(person, limb, Mod.ArmTransform, ModAPI.LoadSprite("Art/Objects/ClosedSand.png"), ModAPI.LoadSprite("Art/Objects/OpenSand.png"), limb.PhysicalBehaviour.spriteRenderer.sprite).EnablePower();
                        HammerHand.SetPower(person, limb, Mod.ArmTransform, ModAPI.LoadSprite("Art/Objects/Hammer.png"), limb.PhysicalBehaviour.spriteRenderer.sprite);
                        limb.gameObject.AddComponent<AbilityCycler>().targetPowers = limb.gameObject.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
                    }
                }

                Sandman.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Sandman.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).AttemptAddingToList = false;
                person.GetComponent<SlowHealing>().EnablePower();
                person.GetComponent<SlowHealing>().immortal = true;

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Sandform", ModAPI.LoadSprite("Art/Thumbnails/Sandminion.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Sandminion/"));

            }, "a", ModAPI.LoadSprite("Art/Skins/Sandman/Flesh.png"));
            
            ModAPIPlus.AddMoreSkinsToIconChanger("Sandman", "Sandminion");

            ModAPIPlus.CreateHuman("Electro", "Jewels! Money! No matter how much I take, I want more -- much more! And with my great power, nothing can stop me from getting it! <color=\"yellow\">\n\n Activate head for electric aura\n Activate arms for electric telekinesis (alt power - shoot thunderbolts from lower arms)\n Activate feet for flight", "Electro", "Electro", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                ElectricAura.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/ElectricAura.png"));
                person.Limbs[0].GetComponent<ElectricAura>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("TASM2", ModAPI.LoadSprite("Art/Thumbnails/TASM2 Electro.png"), ModAPIPlus.LimbSprites("Art/AltSkins/TASM2 Electro/"));
                menu.AddButton("NWH", ModAPI.LoadSprite("Art/Thumbnails/NWH Electro.png"), ModAPIPlus.LimbSprites("Art/AltSkins/NWH Electro/"));
                menu.AddButton("Insomniac", ModAPI.LoadSprite("Art/Thumbnails/Insomniac Electro.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Insomniac Electro/"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Foot"))
                        ElectricFlight.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/ElectricFlight.png")).EnablePower();
                    else if (limb.name.Contains("LowerArm"))
                    {
                        ElectricTelekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/ElectricTelekinesis.png")).EnablePower();
                        ThunderBolt.SetPower(person, limb, Color.yellow, ModAPI.LoadSprite("Art/UI/Icons/Thunderbolt.png"));
                        limb.gameObject.AddComponent<AbilityCycler>().targetPowers = limb.gameObject.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
                    }
                }
            }, "a");

            #region electroskins
            ModAPIPlus.AddMoreSkinsToIconChanger("Electro", "NWH Electro");
            ModAPIPlus.AddMoreSkinsToIconChanger("Electro", "TASM2 Electro");
            ModAPIPlus.AddMoreSkinsToIconChanger("Electro", "Insomniac Electro");
            #endregion

            ModAPIPlus.CreateHuman("Shocker", "couldn't find a good shocker quote sorry guys", "Shocker", "Shocker", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Insomniac", ModAPI.LoadSprite("Art/Thumbnails/Insomniac Shocker.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Insomniac Shocker/"));

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();

                foreach (var limb in person.Limbs)
                    if (limb.name.Contains("LowerArm"))
                        ShockerArms.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Shocker.png")).EnablePower();
            }, "a");

            #region shockerskins
            ModAPIPlus.AddMoreSkinsToIconChanger("Shocker", "Insomniac Shocker");
            #endregion

            ModAPIPlus.CreateHuman("Vulture", "The rich and the powerful, like Stark, they don't care about us.", "Vulture", "Vulture", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Classic", ModAPI.LoadSprite("Art/Thumbnails/Vulture Og.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Vulture Og/"));
                menu.AddButton("Homecoming", ModAPI.LoadSprite("Art/Thumbnails/Vulture HC.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Vulture HC/"));
                menu.AddButton("Keaton Head", ModAPI.LoadSprite("Art/Thumbnails/Keaton Vulture.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Keaton Vulture/"));

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png")).EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Foot"))
                    {
                        var gra = limb.gameObject.AddComponent<Grabber>();
                        gra.og = null;
                        gra.gripper = null;
                    }
                }

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();
            }, "a");
            
            #region vultureskins
            ModAPIPlus.AddMoreSkinsToIconChanger("Vulture", "Vulture Og");
            ModAPIPlus.AddMoreSkinsToIconChanger("Vulture", "Vulture HC");
            ModAPIPlus.AddMoreSkinsToIconChanger("Vulture", "Keaton Vulture");
            #endregion

            ModAPIPlus.CreateHuman("Rhino", "Nobody ever accused The Rhino of good manners.", "Rhino", "Rhino", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(1.6f, 1.6f, 1.6f);
                }
                else
                {
                    Instance.transform.localScale = new Vector3(-1.6f, 1.6f, 1.6f);
                }

                var person = Instance.GetComponent<PersonBehaviour>();

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), true).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Insomniac", ModAPI.LoadSprite("Art/Thumbnails/Insomniac Rhino.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Insomniac Rhino/"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                    }
                }
            }, "a");

            ModAPIPlus.AddMoreSkinsToIconChanger("Rhino", "Insomniac Rhino");

            ModAPIPlus.CreateHuman("Mysterio", "You'll see, Peter. People... need to believe. And nowadays... they'll believe anything.<color=\"yellow\">\n\n Activate head to teleport\n Activate lower arms for laser blast\n Activate feet to fly", "Mysterio", "Mysterio", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                Teleport.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Teleport.png")).EnablePower();
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                var a = Resources.Load<GameObject>("Prefabs/SyringeExplosion");

                a.GetComponent<SyringeExplosionBehaviour>().Colour = new Color(0, 0.28f, 0, 0.102f);

                var aa = ModAPI.LoadSprite("Art/Skins/Mysterio/Cape.png").texture;
                var aaa = ModAPI.LoadSprite("Art/Skins/Mysterio/CapeThing.png");

                Clone.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Minion.png"), a, new List<List<Sprite>>()
                {
                    ModAPIPlus.LimbSprites("Art/Skins/Mysterio/")
                }, 
                (Instanc) => 
                {
                    Cape.CreateCapeForPerson(Instanc.GetComponent<PersonBehaviour>(), aa, aaa);

                }, true).EnablePower();

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("MCU Suit", ModAPI.LoadSprite("Art/Thumbnails/FFH Mysterio.png"), ModAPIPlus.LimbSprites("Art/AltSkins/FFH Mysterio/"), null, null, ModAPI.LoadSprite("Art/AltSkins/FFH Mysterio/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/FFH Mysterio/CapeThing.png"));
                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Mysterio/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Mysterio/CapeThing.png"));

                foreach (var Limbs in person.Limbs)
                {
                    if (Limbs.name.Contains("Foot"))
                        SmokeFlight.SetPower(person, Limbs, ModAPI.LoadSprite("Art/UI/Icons/SmokeFlight.png")).EnablePower();

                    if (Limbs.name.Contains("LowerArm"))
                        CosmicBeam.SetPower(person, Limbs, ModAPI.LoadSprite("Art/UI/Icons/CosmicBeam.png")).EnablePower();

                    if (Limbs.gameObject.name.Contains("ArmFront"))
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";

                    if (Limbs.gameObject.name.Contains("ArmFront"))
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";

                    if (Limbs.name.Contains("UpperBody"))
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                }
            }, "a");

            ModAPIPlus.AddMoreSkinsToIconChanger("Mysterio", "FFH Mysterio");

            ModAPIPlus.CreateHuman("Scorpion", "This is Spider-Man's last stand, right? I wouldn't have missed that for the world.", "Scorpion", "Scorpion", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();


                Tail.CreateTailForPerson(person, ModAPI.LoadTexture("Art/Skins/Scorpion/Tail.png"), Mod.TailEnd);
            }, "a");

            ModAPIPlus.CreateHuman("Tombstone", "Don't move. Just listen. And I'll teach you the facts of life.", "Tombstone", "Tombstone", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                if (Settings.main.Get<bool>("SpeedHeal"))
                    person.GetComponent<SpeedHealing>().EnablePower();
                else
                    person.GetComponent<SlowHealing>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.name.Contains("UpperBody"))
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

            ModAPIPlus.CreateHuman("Black Cat", "Remember this, Clown Shoes! When they ask you who beat you this time -- tell 'em it was the Black Cat and her boys!", "Black Cat", "Black Cat", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Hob-Goblin", "Pumpkins, paranoia, and profit, the three Ps of a perfect crime.", "Hob-Goblin", "Hob-Goblin", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Norman Osborn", ModAPI.LoadSprite("Art/Thumbnails/Norman Osborn.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Norman Osborn/"));

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.name.Contains("UpperBody"))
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

            ModAPIPlus.CreateHuman("Morbius", "It's morbin time<color=\"yellow\">\n\nActivate upper body to fly\n Activate arms with custom activator key (typically H) to toggle claws", "Morbius", "Morbius", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.name.Contains("LowerArm"))
                        Claws.SetPower(person, Limbs, ModAPI.LoadSprite("Art/UI/Icons/Claws.png"), ModAPI.LoadSprite("Art/Objects/Claws.png")).EnablePower();

                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.name.Contains("UpperBody"))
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

            ModAPIPlus.CreateHuman("Prowler", "Tomorrow find that girl walk up to her and be like... \"hey\".<color=\"yellow\">\n\n Activate arms with custom activator key (typically H) to toggle claws\nActivate feet to climb walls", "Prowler", "Prowler", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                WallClimbing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/WallClimb.png")).EnablePower();

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.name.Contains("LowerArm"))
                        Claws.SetPower(person, Limbs, ModAPI.LoadSprite("Art/UI/Icons/Claws.png"), ModAPI.LoadSprite("Art/Objects/Claws.png")).EnablePower();

                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.name.Contains("UpperBody"))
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
                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Unmasked", ModAPI.LoadSprite("Art/Thumbnails/Prowler Unmasked.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Prowler Unmasked/"), null, null, ModAPI.LoadSprite("Art/Skins/Prowler/Cape.png"), ModAPI.LoadSprite("Art/Skins/Prowler/CapeThing.png"));

                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Prowler/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Prowler/CapeThing.png"));

            }, "a");
            
            ModAPIPlus.AddMoreSkinsToIconChanger("Prowler", "Prowler Unmasked");

            #endregion

            #region Objects

            ModAPIPlus.CreateObject("Rod", "Goblin Glider", "Green Goblin's Glider.<color=\"yellow\"> \n \n- Activate with custom activator (typically H) to shoot pumpkin bombs\n- Activate to fly \n- If a human stands on it while it is flying they will be able to ride the glider (Turn off glider to remove them)", "Goblin Glider", "Goblin Glider", (Instance) =>
            {
                Instance.AddComponent<Glider>();
                var pumlaunch = Instance.AddComponent<PumpkinLauncher>();
                pumlaunch.barrelPosition = new Vector2(0.9f, -0.15f);
                pumlaunch.barrelDirection = Instance.transform.right;
            }, "2");

            ModAPIPlus.CreateObject("Sticky Grenade", "Pumpkin Bomb", "boom", "Pumpkin Bomb", "Pumpkin Bomb", (Instance) =>
            {
                Instance.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Light.png");
                Instance.transform.GetChild(0).localPosition = Vector3.zero;
                Instance.transform.GetChild(0).localScale = Vector3.one;

                var throwable = Instance.AddComponent<Throwable>();
                throwable.OnThrow = new UnityEvent();
                throwable.OnThrow.AddListener(Instance.GetComponent<StickyGrenadeBehaviour>().Explosive.Activate);
                Instance.GetComponent<StickyGrenadeBehaviour>().Explosive.DismemberChance = 0;
                Instance.GetComponent<StickyGrenadeBehaviour>().Explosive.ShotExplodeChance = 0.001f;
                Instance.GetComponent<StickyGrenadeBehaviour>().Explosive.ImpactForceThreshold = 5;

                Destroy(Instance.GetComponent<Collider2D>());
                Instance.AddComponent<CircleCollider2D>().radius = 0.2f;
                Instance.GetComponent<CircleCollider2D>().offset = new Vector2(-0.02f, 0);

                Instance.GetComponent<Rigidbody2D>().angularDrag = 0.1f;

                if (Instance.transform.localScale.x > 0)
                    Instance.transform.localScale = Vector3.one * 0.5f;
                else
                    Instance.transform.localScale = new Vector3(-0.5f, 0.5f, 0.5f);

            }, "2", false);

            ModAPIPlus.CreateObject("Blood Flask", "Venom Symbiote Vial", "A vial containing the venom symbiote.", "Vial", "VenomVial", (Instance) =>
            {
                Instance.GetComponent<FlaskBehaviour>().StartLiquid = new BloodContainer.SerialisableDistribution()
                {
                    LiquidID = VenomLiquid.ID,
                    Amount = 1f
                };

                var liquid = Instance.transform.FindChild("liquid");
                liquid.transform.localPosition = new Vector3(0, -0.0145f, 0);
                liquid.GetComponent<LiquidContainerController>().Container.extents = new Vector3(0.065f, 0.335f, 0);
                liquid.GetComponent<LiquidContainerController>().ParticleRadius = 0.8f;
                Instance.AddComponent<VenomSkin>();
                Instance.AddComponent<BreakableGlass>();
            }, "2");            
            
            ModAPIPlus.CreateObject("Blood Flask", "Carnage Symbiote Vial", "A vial containing the carnage symbiote.", "Vial", "CarnageVial", (Instance) =>
            {
                Instance.GetComponent<FlaskBehaviour>().StartLiquid = new BloodContainer.SerialisableDistribution()
                {
                    LiquidID = CarnageLiquid.ID,
                    Amount = 1f
                };

                var liquid = Instance.transform.FindChild("liquid");
                liquid.transform.localPosition = new Vector3(0, -0.0145f, 0);
                liquid.GetComponent<LiquidContainerController>().Container.extents = new Vector3(0.065f, 0.335f, 0);
                liquid.GetComponent<LiquidContainerController>().ParticleRadius = 0.8f;
                Instance.AddComponent<VenomSkin>().carnage = true;
                Instance.AddComponent<BreakableGlass>();
            }, "2");

            ModAPIPlus.CreateObject("Rod", "Web Shooter", "Allows the user to shoot webs from their lower arms! (read ability description in ability menu in context menu after given to a person)", "Webshooter", "Webshooter", (Instance) =>
            {
                Instance.AddComponent<Webgiver>();
            }, "3");


            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[" + CategoryName + "]<color=\"yellow\"> Spooderman",
                    DescriptionOverride = "someone told me to add it so I added it the day before the mod releasedd",
                    CategoryOverride = ModAPI.FindCategory("this category does not exist!!!!"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Spooderman.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();

                        Timtam.MakeCustomSkin(person, ModAPIPlus.LimbSprites("Art/Skins/Spooderman/"), false, true);

                        SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                        SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                        SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                        Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                        WallClimbing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/WallClimb.png"));

                        if (Settings.main.Get<bool>("SpeedHeal"))
                            person.GetComponent<SpeedHealing>().EnablePower();
                        else
                            person.GetComponent<SlowHealing>().EnablePower();

                        var menu = Instance.GetComponent<TextureMenu>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.gameObject.name.Contains("LowerArm"))
                            {
                                WebSlinging.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Web.png"));
                                limb.GetComponent<WebSlinging>().EnablePower();
                            }
                        }
                    }
                }
            );

            #endregion

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Brick"),
                    NameOverride = "[" + CategoryName + "]<color=\"yellow\"> Mod Settings",
                    DescriptionOverride = "Opens the settings menu for the mod",
                    CategoryOverride = ModAPI.FindCategory(CategoryName),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Settings.png"),
                    AfterSpawn = (Instance) =>
                    {
                        if (!Settings.SettingsMenuCurrentUI)
                        {
                            new GameObject(CategoryName + "SettingsMenu").AddComponent<SettingsMenu>();
                        }

                        Destroy(Instance);
                    }
                }
            );

            ModAPI.Register<AlternateMouseActivator>();
            ModAPI.Register<CategoryButtonEditor>();
            ModAPI.OnItemSpawned += AddLimbLogger;
            ModAPI.RegisterLiquid(SMLiquid.ID, new SMLiquid());
            ModAPI.RegisterLiquid(VenomLiquid.ID, new VenomLiquid());
            ModAPI.RegisterLiquid(CarnageLiquid.ID, new CarnageLiquid());
        }

        private static void AddLimbLogger(object sender, UserSpawnEventArgs args)
        {
            foreach (PersonBehaviour i in args.Instance.GetComponents<PersonBehaviour>())
            {
                foreach (LimbBehaviour i2 in i.Limbs)
                {
                    i2.gameObject.AddComponent<LimbLoggerBehaviour>();
                }
            }
        }

        [SkipSerialisation]
        public class LimbLoggerBehaviour : MonoBehaviour
        {
            private LimbBehaviour limb;
            public Vector2 Anchor { get; private set; }
            public Vector2 ConnectedAnchor { get; private set; }
            public Rigidbody2D ConnectedBody { get; private set; }
            public float BreakingThreshold { get; private set; }
            public bool UseLimits { get; private set; }
            public Vector3 Offset { get; private set; }
            public float BaseStrength { get; private set; }

            private void Start()
            {
                if (TryGetComponent(out limb) && limb.Joint)
                {
                    Anchor = limb.Joint.anchor;
                    ConnectedAnchor = limb.Joint.connectedAnchor;
                    ConnectedBody = limb.Joint.connectedBody;
                    BreakingThreshold = limb.BreakingThreshold;
                    UseLimits = limb.Joint.useLimits;
                    if (limb.transform.rotation.eulerAngles.z == 0f)
                    {
                        Offset = ModUtils.DivideVector3(limb.transform.position - limb.Joint.connectedBody.transform.position, limb.transform.root.localScale);
                    }
                    else
                    {
                        Offset = Vector3.zero;
                    }
                    BaseStrength = limb.BaseStrength;
                }
                else
                {
                    Destroy(this);
                }
            }
        }

    }

    public class BigClaw : Power, Mod.ModAPIPlus.IUse2
    {
        public Collider2D triggerCol;

        public bool Slices;
        bool OnCooldown;
        public Sprite Closed;
        public Sprite Opened;
        FixedJoint2D joint;
        GameObject Claw;

        public static BigClaw SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, Sprite Claws, Sprite Closed)
        {
            var power = Limb.gameObject.AddComponent<BigClaw>();
            power.Name = "Claws";
            power.Description = "A pair of sharp claws that can slice through flesh and bone.\n<color=\"yellow\">Use alternate activation key (typically H) on Lower Arm to toggle claws";
            power.icon = icon;
            power.AttemptAddingToList = false;

            power.Opened = Claws;
            power.Closed = Closed;

            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }

            var claw = new GameObject("Claw");
            claw.layer = 9;
            claw.transform.SetParent(Limb.transform);
            claw.transform.localPosition = Vector3.zero;
            claw.transform.localScale = Vector3.one;
            claw.transform.localRotation = Quaternion.identity;
            claw.AddComponent<SpriteRenderer>().sprite = Claws;
            claw.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0f);
            claw.AddComponent<PolygonCollider2D>().isTrigger = true;
            Timtam.CreateCollider(claw.GetComponent<SpriteRenderer>());
            claw.AddComponent<Slicer>().bigClaw = power;

            foreach(var col1 in Person.GetComponentsInChildren<Collider2D>(true))
                foreach (var col2 in Person.GetComponentsInChildren<Collider2D>(true))
                    Physics2D.IgnoreCollision(col1, col2, true);

            power.Claw = claw;
            claw.SetActive(false);

            return power;
        }

        public override void DisablePower()
        {
            base.DisablePower();
            if (Slices)
            {
                StartCoroutine(PlaySound(Mod.ClawSound));

                GetComponent<SpriteRenderer>().sprite = Closed;

                Slices = false;
            }

            if (joint != null)
            {
                Destroy(joint);
            }

            Claw.SetActive(false);
        }

        public override void EnablePower()
        {
            base.EnablePower();
            Claw.SetActive(true);
            foreach (var col1 in transform.root.GetComponentsInChildren<Collider2D>(true))
                foreach (var col2 in transform.root.GetComponentsInChildren<Collider2D>(true))
                    Physics2D.IgnoreCollision(col1, col2, true);
        }

        public override void Start()
        {
            if (Closed != null)
            {
                if (Slices)
                {
                    GetComponent<SpriteRenderer>().sprite = Opened;
                }
                else
                {
                    GetComponent<SpriteRenderer>().sprite = Closed;
                }
            }

            GetComponent<PhysicalBehaviour>().RefreshOutline();

            base.Start();
        }

        public void Use2()
        {
            if (!Enabled)
                return;

            StartCoroutine(PlaySound(Mod.ClawSound));

            if (Slices)
            {
                GetComponent<SpriteRenderer>().sprite = Closed;

                Slices = false;
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = Opened;

                Slices = true;
            }

            GetComponent<PhysicalBehaviour>().RefreshOutline();
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX";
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

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

        void TriggerEnter(Collider2D col)
        {
            if(!OnCooldown && Slices && joint == null)
                if (col.gameObject.GetComponent<LimbBehaviour>())
                {
                    if (GetComponent<LimbBehaviour>().Person != col.GetComponent<LimbBehaviour>().Person)
                    {
                        if (col.GetComponent<LimbBehaviour>().IsAndroid == false)
                            ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        else
                            ModAPI.CreateParticleEffect("Zap", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        col.GetComponent<LimbBehaviour>().Damage(20);
                    }
                }
        }

        void TriggerExit(Collider2D col)
        {
            if(!OnCooldown && Slices && joint == null)
                if (col.gameObject.GetComponent<LimbBehaviour>())
                {
                    if (GetComponent<LimbBehaviour>().Person != col.GetComponent<LimbBehaviour>().Person)
                    {
                        if (col.GetComponent<LimbBehaviour>().IsAndroid == false)
                            ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        else
                            ModAPI.CreateParticleEffect("Zap", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        col.GetComponent<LimbBehaviour>().Damage(20);
                    }
                }
        }

        void TriggerStay(Collider2D col)
        {
            if (Slices && joint == null)
            {
                if (TryGetComponent<LimbBehaviour>(out var lim) && !OnCooldown)
                {

                    if (lim.Person != col.GetComponent<LimbBehaviour>().Person)
                    {
                        if (joint == null && col.GetComponent<Rigidbody2D>())
                        {
                            joint = gameObject.AddComponent<FixedJoint2D>();
                            joint.connectedBody = col.GetComponent<Rigidbody2D>();
                            joint.breakForce = 35;
                            joint.breakTorque = 35;
                            joint.enableCollision = true;
                        }
                        GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                        GetComponent<Rigidbody2D>().angularVelocity = 0f;

                        lim.SkinMaterialHandler.AddDamagePoint(DamageType.Stab, transform.position, 8);
                        lim.CirculationBehaviour.CreateBleedingParticle(transform.position, Vector2.zero, 0.4f, true);
                        StartCoroutine(Cooldown());

                        if (col.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 25 || gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 25 || gameObject.GetComponent<Rigidbody2D>().angularVelocity >= 50)
                        {
                            if (!lim.IsDismembered && col.gameObject.GetComponent<LimbBehaviour>().HasJoint)
                            {
                                lim.Joint.breakTorque = 0.01f;
                                col.gameObject.GetComponent<Rigidbody2D>().angularVelocity = 90;
                            }
                        }

                        StartCoroutine(Cooldown());
                    }
                }
                else if (!OnCooldown)
                {
                    if (joint == null && col.GetComponent<Rigidbody2D>())
                    {
                        if (col.GetComponent<Rigidbody2D>().freezeRotation)
                        {
                            joint = gameObject.AddComponent<FixedJoint2D>();
                            joint.connectedBody = col.GetComponent<Rigidbody2D>();
                            joint.breakForce = 35;
                            joint.breakTorque = 35;
                            joint.enableCollision = true;
                        }
                    }
                    GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                    GetComponent<Rigidbody2D>().angularVelocity = 0f;
                }
            }
        }

        public IEnumerator Cooldown()
        {
            OnCooldown = true;
            yield return new WaitForSeconds(0.15f);
            OnCooldown = false;
        }

        public class Slicer : MonoBehaviour
        {
            public BigClaw bigClaw;

            public void OnTriggerEnter2D(Collider2D col)
            {
                bigClaw.TriggerEnter(col);
            }

            public void OnTriggerExit2D(Collider2D col)
            {
                bigClaw.TriggerExit(col);
            }

            public void OnTriggerStay2D(Collider2D col)
            {
                bigClaw.TriggerStay(col);
            }
        }
    }

    public class HammerHand : Power, Mod.ModAPIPlus.IUse2
    {
        public bool Slices;
        bool OnCooldown;
        public Sprite Closed;
        public Sprite Opened;

        public static HammerHand SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, Sprite Claws, Sprite Closed)
        {
            var power = Limb.gameObject.AddComponent<HammerHand>();
            power.Name = "Hammer Hand";
            power.Description = "A hammer that materializes out of sand on the user's hand, executes a large amount of force when hit at something.";
            power.icon = icon;
            power.AttemptAddingToList = false;

            power.Opened = Claws;
            power.Closed = Closed;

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

        public override void DisablePower()
        {
            base.DisablePower();
            if (Slices)
            {

                GetComponent<SpriteRenderer>().sprite = Closed;

                Timtam.CreateCollider(GetComponent<SpriteRenderer>());

                foreach (var col1 in transform.root.GetComponentsInChildren<Collider2D>(true))
                    foreach (var col2 in transform.root.GetComponentsInChildren<Collider2D>(true))
                        Physics2D.IgnoreCollision(col1, col2, true);

                Slices = false;
            }
        }

        public override void EnablePower()
        {
            base.EnablePower();

            foreach (var col1 in transform.root.GetComponentsInChildren<Collider2D>(true))
                foreach (var col2 in transform.root.GetComponentsInChildren<Collider2D>(true))
                    Physics2D.IgnoreCollision(col1, col2, true);
        }

        public override void Start()
        {
            if (Closed != null)
            {
                if (Slices)
                {
                    GetComponent<SpriteRenderer>().sprite = Opened;
                }
                else
                {
                    GetComponent<SpriteRenderer>().sprite = Closed;
                }
            }

            GetComponent<PhysicalBehaviour>().RefreshOutline();
            Destroy(GetComponent<Collider2D>());
            gameObject.AddComponent<PolygonCollider2D>();

            Timtam.CreateCollider(GetComponent<SpriteRenderer>());

            foreach (var col1 in transform.root.GetComponentsInChildren<Collider2D>(true))
                foreach (var col2 in transform.root.GetComponentsInChildren<Collider2D>(true))
                    Physics2D.IgnoreCollision(col1, col2, true);

            base.Start();
        }

        public void Use2()
        {
            if (!Enabled)
                return;

            if (Slices)
            {
                GetComponent<SpriteRenderer>().sprite = Closed;

                Slices = false;
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = Opened;

                Slices = true;
            }

            GetComponent<PhysicalBehaviour>().RefreshOutline();
            Timtam.CreateCollider(GetComponent<SpriteRenderer>());

            foreach (var col1 in transform.root.GetComponentsInChildren<Collider2D>(true))
                foreach (var col2 in transform.root.GetComponentsInChildren<Collider2D>(true))
                    Physics2D.IgnoreCollision(col1, col2, true);
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX";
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

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

        void OnCollisionEnter2D(Collision2D col)
        {
            if (!Enabled || !Slices)
                return;

            Vector2 relativeVelocity = col.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * 2;

            if (col.gameObject.GetComponent<Rigidbody2D>() && col.relativeVelocity.magnitude > 3)
            {
                Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - col.rigidbody.position).normalized;

                float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                if (dotProduct > 0)
                {
                    col.gameObject.GetComponent<Rigidbody2D>().velocity += -relativeVelocity.normalized * impactStrength;
                    CameraShakeBehaviour.main.Shake(5, base.transform.position);
                }

            }
        }
    }

    public class Tenticle : Power, Messages.IUse
    {
        public PersonBehaviour person;
        bool Tenticled = false;
        public List<Tail> tails = new List<Tail>();

        public static Tenticle SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Tenticle>();
            power.Name = "Tenticles";
            power.Description = "Allows the user to create tenticles which extend out of their back.";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Body;
            power.person = Person;

            return power;
        }

        public override void DisablePower()
        {
            if(Tenticled)
                foreach (var tail in tails)
                {
                    if (tail != null)
                    {
                        Destroy(tail);
                    }
                }
            tails.Clear();

            base.DisablePower();
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled)
            {
                if (Tenticled)
                {
                    foreach (var tail in tails)
                    {
                        if (tail != null)
                        {
                            Destroy(tail);
                        }
                    }
                    tails.Clear();
                    Tenticled = false;
                } else
                {
                    tails.Add(Tail.CreateTailForPerson(person, Mod.carnageTail.texture, Mod.carnageTailEnd, person.Limbs[1], 0.15f));
                    tails.Add(Tail.CreateTailForPerson(person, Mod.carnageTail.texture, Mod.carnageTailEnd, person.Limbs[2], 0.15f));
                    tails.Add(Tail.CreateTailForPerson(person, Mod.carnageTail.texture, Mod.carnageTailEnd, person.Limbs[3], 0.15f));
                    Tenticled = true;
                }
            }
        }
    }

    public class AbilityCycler : MonoBehaviour, Mod.ModAPIPlus.ISwap
    {
        public TargettedLimb targetPowers;
        public List<Power> powers = new List<Power>();

        public void Swap()
        {
            foreach (var power in transform.root.GetComponentsInChildren<Power>())
            {
                if (power.targetLimb == targetPowers)
                    if (!powers.Contains(power))
                        powers.Add(power);
            }

            try
            {
                powers.First(a => a.Name == "No Power");
            }
            catch
            {
                var noPower = transform.root.GetComponentsInChildren<Power>().FirstOrDefault(a => a.Name == "No Power");
                if (noPower != null)
                {
                    powers.Add(noPower);
                }
            }

            if (powers.Count > 0)
            {
                int currentIndex = powers.FindIndex(p => p.Enabled);

                foreach (var power in powers)
                {
                    power.DisablePower();
                }

                if (currentIndex != -1)
                {
                    int nextIndex = (currentIndex + 1) % powers.Count;
                    powers[nextIndex].EnablePower();
                    FakeNotifDissapearer.CreateNotification(powers[nextIndex].Name, transform.position);

                    Debug.Log(powers[nextIndex].Name);
                }
                else
                {
                    powers[0].EnablePower();
                    Debug.Log(powers[0].Name);
                    FakeNotifDissapearer.CreateNotification(powers[0].Name, transform.position);
                }
            }
        }
    }

    public class TenticleBlast : Power, Messages.IUse
    {
        public PersonBehaviour person;
        public GameObject prefab;
        public ParticleSystem pfx;

        public static TenticleBlast SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, GameObject prefab)
        {
            var power = Limb.gameObject.AddComponent<TenticleBlast>();
            power.Name = "Symbiote Blast";
            power.Description = "Allows the user to create an explosion from symbiote tenticles.";
            power.icon = icon;
            power.prefab = prefab;
            power.targetLimb = TargettedLimb.Body;
            power.person = Person;

            power.pfx = Instantiate(prefab, Limb.transform).GetComponent<ParticleSystem>();

            power.pfx.transform.localPosition = Vector3.zero;
            power.pfx.transform.localScale = Vector3.one * 2f;

            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled && person != null && person.IsAlive())
            {
                CameraShakeBehaviour.main.Shake(3, transform.position, 1);

                pfx.Stop();
                pfx.Play();

                var colliders = Physics2D.OverlapCircleAll(transform.position, 15f);

                foreach (var collider in colliders)
                {
                    if(!collider.attachedRigidbody)
                        continue;

                    if (collider.TryGetComponent<LimbBehaviour>(out var limb) && limb.Person != person)
                    {
                        limb.Damage(15 / Vector2.Distance(limb.transform.position, transform.position));

                        collider.attachedRigidbody?.AddForce((collider.transform.position - transform.position).normalized * 35f / Mathf.Clamp(Vector2.Distance(transform.position, transform.position), 0.1f, 100));
                    }
                    else if (collider.TryGetComponent<DestroyableBehaviour>(out var dest))
                    {
                        float rand = UnityEngine.Random.Range(0, 10 * Vector2.Distance(collider.transform.position, transform.position));
                        Debug.Log(rand);
                        if (rand <= 2f)
                        {
                            dest.Break();
                        }

                        collider.attachedRigidbody?.AddForce((collider.transform.position - transform.position).normalized * 35f / Mathf.Clamp(Vector2.Distance(transform.position, transform.position), 0.1f, 100));

                    }else if (limb == null)
                    {
                        collider.attachedRigidbody?.AddForce((collider.transform.position - transform.position).normalized * 35f / Mathf.Clamp(Vector2.Distance(transform.position, transform.position), 0.1f, 100));
                    }

                }
            }
        }
    }

    public class Webgiver : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.name.Contains("LowerArm"))
            {
                if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb) && !col.gameObject.GetComponent<WebSlinging>())
                {
                    WebSlinging.SetPower(limb.Person, limb, Mod.WebIcon).EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class Clone : Power, Mod.ModAPIPlus.IUse2
    {
        public PersonBehaviour person;
        public GameObject prefab;
        public string pfxname;
        public List<List<Sprite>> cloneSprite;
        public List<GameObject> clones = new List<GameObject>();
        public Action<GameObject> edit;
        bool weak;

        public static Clone SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, GameObject prefab, List<List<Sprite>> cloneSprite, Action<GameObject> edit = null, bool weak = false)
        {
            var power = Limb.gameObject.AddComponent<Clone>();
            power.Name = "Minions";
            power.Description = "Allows the user to create minions by pressing H on their upper body!";
            power.icon = icon;
            power.prefab = prefab;
            power.pfxname = null;
            power.targetLimb = TargettedLimb.Body;
            power.cloneSprite = cloneSprite;
            power.person = Person;
            power.weak = weak;
            power.edit = edit;
            return power;
        }

        public static Clone SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, string prefabname, List<List<Sprite>> cloneSprite, Action<GameObject> edit = null, bool weak = false)
        {
            var power = Limb.gameObject.AddComponent<Clone>();
            power.Name = "Minions";
            power.Description = "Allows the user to create minions by pressing H on their upper body!";
            power.icon = icon;
            power.pfxname = prefabname;
            power.prefab = null;
            power.targetLimb = TargettedLimb.Body;
            power.cloneSprite = cloneSprite;
            power.person = Person;
            power.weak = weak;
            power.edit = edit;
            return power;
        }

        public void Use2()
        {
            if (Enabled && person != null && person.IsAlive())
            {
                Debug.Log(1);
                var spawnable = ModAPI.FindSpawnable(person.name);
                if (spawnable == null || spawnable.Prefab == null || person.Limbs == null || person.Limbs.Length <= 2)
                    return;

                var copy = GameObject.Instantiate(spawnable.Prefab, person.Limbs[2].transform.position, Quaternion.identity);
                if (copy == null || copy.transform == null || transform == null || transform.root == null)
                    return;
                Debug.Log(2);
                copy.transform.root.transform.localScale = transform.root.transform.localScale;
                if (clones == null)
                    clones = new List<GameObject>();
                clones.Add(copy);
                Debug.Log(3);
                var cloneComponent = copy.GetComponentInChildren<Clone>();
                if (cloneComponent != null)
                    Destroy(cloneComponent);
                Debug.Log(4);
                var clon = copy.gameObject.AddComponent<ClonedPerson>();
                clon.PersonBehaviour = copy.GetComponent<PersonBehaviour>();
                clon.clone = this;
                clon.ParticlePrefab = !prefab ? null : prefab;
                clon.pfxname = pfxname;
                clon.weak = weak;

                edit?.Invoke(copy);

                Debug.Log(5);
                Timtam.MakeCustomSkin(copy.GetComponent<PersonBehaviour>(), cloneSprite[UnityEngine.Random.Range(0, cloneSprite.Count)], false, true);
                Debug.Log(6);

                var copyPerson = copy.GetComponent<PersonBehaviour>();
                if (copyPerson != null && copyPerson.Limbs != null && person.Limbs != null)
                {
                    foreach (var limb in copyPerson.Limbs)
                    {
                        foreach (var limbb in person.Limbs)
                        {
                            if (limb != null && limbb != null && limb.name == limbb.name)
                            {
                                if (person.GetComponent<Sandman>() == null)
                                {
                                    limb.transform.position = limbb.transform.position;
                                    limb.transform.rotation = limbb.transform.rotation;
                                }
                            }

                            if (limb != null && limbb != null && limb.Collider != null && limbb.Collider != null)
                                Physics2D.IgnoreCollision(limb.Collider, limbb.Collider, true);
                        }

                        GameObject effect = null;
                        if (prefab != null)
                        {
                            effect = Instantiate(prefab);
                        }
                        else if (!string.IsNullOrEmpty(pfxname))
                        {
                            effect = ModAPI.CreateParticleEffect(pfxname, limb.transform.position);
                        }

                        if (effect != null)
                        {
                            effect.transform.position = limb.transform.position;
                            var ps = effect.GetComponent<ParticleSystem>();
                            if (ps != null) ps.Play();
                            var audio = effect.GetComponent<AudioSource>();
                            if (audio != null) Destroy(audio);
                            var lightFlash = effect.transform.Find("SpriteLightFlash");
                            if (lightFlash != null) Destroy(lightFlash.gameObject);
                        }
                    }
                    Debug.Log(7);
                }

                var clonPerson = clon.GetComponent<PersonBehaviour>();
                if (clonPerson != null && clonPerson.Limbs != null && clones != null)
                {
                    foreach (var limb in clonPerson.Limbs)
                        if (limb != null && limb.Collider != null)
                            foreach (var clone2 in clones)
                                if (clone2 != null)
                                {
                                    var clone2Person = clone2.GetComponent<PersonBehaviour>();
                                    if (clone2Person != null && clone2Person.Limbs != null)
                                        foreach (var limb2 in clone2Person.Limbs)
                                            if (limb2 != null && limb2.Collider != null)
                                                Physics2D.IgnoreCollision(limb.Collider, limb2.Collider, true);
                                }
                }
            }
        }

        public class ClonedPerson : MonoBehaviour
        {
            public Clone clone;
            public PersonBehaviour PersonBehaviour;
            public GameObject ParticlePrefab;
            public string pfxname;
            public bool weak;

            public void FixedUpdate()
            {
                if (PersonBehaviour == null || clone == null || clone.person == null)
                    return;

                if (PersonBehaviour.Consciousness == 0 || !PersonBehaviour.IsAlive() ||
                    clone.person.Consciousness == 0 || !clone.person.IsAlive() ||
                    (weak && clone.person.PainLevel > 0))
                {
                    if (PersonBehaviour.Limbs != null)
                    {
                        foreach (var limb in PersonBehaviour.Limbs)
                        {
                            if (limb == null) continue;
                            GameObject effect = null;
                            if (ParticlePrefab != null)
                            {
                                effect = Instantiate(ParticlePrefab);
                            }
                            else if (!string.IsNullOrEmpty(pfxname))
                            {
                                effect = ModAPI.CreateParticleEffect(pfxname, limb.transform.position);
                            }
                            if (effect != null)
                            {
                                effect.transform.position = limb.transform.position;
                                var ps = effect.GetComponent<ParticleSystem>();
                                if (ps != null) ps.Play();
                                var audio = effect.GetComponent<AudioSource>();
                                if (audio != null) Destroy(audio);
                                var lightFlash = effect.transform.Find("SpriteLightFlash");
                                if (lightFlash != null) Destroy(lightFlash.gameObject);
                            }
                        }
                    }
                    if (clone.clones != null)
                    {
                        clone.clones.Remove(gameObject);
                    }
                    Destroy(gameObject);
                }
            }
        }
    }

    public class VenomSkin : MonoBehaviour
    {
        public List<Sprite> selectedSkin = Mod.venomsprite;

        public GameObject ui;
        private int buttonCount = 0;
        public List<GameObject> Buttons = new List<GameObject>();
        public TMPro.TextMeshProUGUI Selnametext;
        public List<Sprite> SelectedSkin;
        public GameObject PreviewHuman;
        public GameObject contextMenu;
        
        public bool carnage = false;

        public void OnDestroy()
        {
            if (ui != null)
            {
                Destroy(ui);
            }

            if (contextMenu)
                if (contextMenu.activeInHierarchy)
                    foreach (var text in contextMenu.transform.GetChild(0).GetChild(0).GetComponentsInChildren<TextMeshProUGUI>())
                        if (text.text == "Change Symbiote Skin")
                            Destroy(text.transform.parent.gameObject);
        }

        public void Update()
        {
            if (!contextMenu)
                contextMenu = GameObject.Find("Scrolling context menu");

            if (contextMenu)
                if (contextMenu.activeInHierarchy)
                    foreach (var text in contextMenu.transform.GetChild(0).GetChild(0).GetComponentsInChildren<TextMeshProUGUI>())
                        if (text.text == "Change Symbiote Skin")
                            text.transform.parent.SetSiblingIndex(0);
        }

        public void Start()
        {
            selectedSkin = carnage?Mod.carnagesprite : Mod.venomsprite;
            SelectedSkin = selectedSkin;

            CreateUI();
            contextMenu = GameObject.Find("Scrolling context menu");
            foreach (var phys in GetComponentsInChildren<PhysicalBehaviour>())
            {
                phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("Change Symbiote Skin", "Change Symbiote Skin", "Change Symbiote Skin", () =>
                {
                    ui.SetActive(true);
                }));

                var contextMenu = phys.ContextMenuOptions;
                int changeSkinIndex = contextMenu.Buttons.FindIndex(b => b.Identity == "Change Symbiote Skin");
                if (changeSkinIndex > 0)
                {
                    var changeSkinButton = contextMenu.Buttons[changeSkinIndex];
                    contextMenu.Buttons.RemoveAt(changeSkinIndex);
                    contextMenu.Buttons.Insert(0, changeSkinButton);
                }
            }

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].transform.SetParent(ui.transform.GetChild(0).FindChild("Scroll View").FindChild("Viewport").FindChild("Content"));
                Buttons[i].transform.localScale = Vector3.one;
            }
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }
            GameObject canvas = GameObject.Find("Canvas");
            ui = Instantiate(TextureMenu.MenuPrefab);
            ui.gameObject.AddComponent<UIScaler>();
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            ui.transform.localScale = Vector3.one * 1.3f;
            ui.GetComponent<RectTransform>().sizeDelta = new Vector2(1220, 870f);
            ui.GetComponent<RectTransform>().localPosition = Vector2.zero;
            var ui2 = ui.transform.GetChild(0);
            PreviewHuman = ui.transform.GetChild(1).GetChild(1).gameObject;
            GameObject selectedTextureButtonObject = ui2.FindChild("SelectedTextureButton").gameObject;
            ui2.FindChild("CanvasNameThing").GetComponent<TextMeshProUGUI>().text = "Symbiote Skin";
            GameObject Selname = ui2.FindChild("SelectedTextureName").gameObject;

            Selnametext = Selname.GetComponent<TMPro.TextMeshProUGUI>();

            Button acceptUIButton = selectedTextureButtonObject.GetComponent<Button>();
            acceptUIButton.onClick.AddListener(() => ChangeTexture(SelectedSkin));

            GameObject button = ui2.FindChild("Button").gameObject;

            ScrollRect scrollview = ui2.FindChild("Scroll View").GetComponent<ScrollRect>();

            Button uiButton = button.GetComponent<Button>();
            uiButton.onClick.AddListener(() => ui.SetActive(false));
            ui.SetActive(false);

            if (carnage)
            {
                AddButton("Carnage", Mod.carnageth, Mod.carnagesprite);
            }
            else
            {
                AddButton("Venom", Mod.Venomth, Mod.venomsprite);
                AddButton("Raimi Symbiote Suit", Mod.Raimivenom, Mod.Raimi);
                AddButton("Symbiote Suit", Mod.Symbiote, Mod.SymbioteSpiderMan);
                AddButton("Symbiote Suit Purple", Mod.SymbiotePurple, Mod.SymbiotePurpleSpiderMan);
                AddButton("Anti-Venom Suit", Mod.AntiVenom, Mod.AntiVenomSpiderMan);
                AddButton("Agent Venom", Mod.AgentVenom, Mod.AgentVenomFlash);
                AddButton("Anti-Venom", Mod.antivenom, Mod.antivenomsprite);
            }
            
            string st = "asagdrsgaresgfdxzgresagfdsbres";

            try 
            { 
                st = Settings.main.Get<string>("DefaultVenom");

                if (!carnage && st != null)
                {
                    if (Buttons.First(s => s.transform.name == st) != null)
                    {
                        Buttons.First(s => s.transform.name == (st)).transform.GetComponentInChildren<Button>().onClick.Invoke();
                        selectedSkin = SelectedSkin;
                    }
                }
            }
            catch { }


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
                    Selnametext.text = name;

                    foreach (var ci in PreviewHuman.GetComponentsInChildren<Image>())
                    {
                        ci.sprite = null;
                        ci.color = new Color(0, 0, 0, 0);

                        foreach (var limb in SelectedSkin)
                        {
                            if (ci.name.Contains(limb.name))
                                ci.sprite = limb;
                        }

                        ci.SetNativeSize();
                        if (ci.GetComponent<Image>().sprite != null)
                            ci.GetComponent<Image>().color = Color.white;
                    }

                    PreviewHuman.transform.GetChild(1).GetChild(0).GetComponent<Image>().sprite = CapeCollar;
                    PreviewHuman.transform.GetChild(1).GetChild(0).GetComponent<Image>().SetNativeSize();
                    PreviewHuman.transform.GetChild(1).GetChild(1).GetComponent<Image>().sprite = Cape;
                    PreviewHuman.transform.GetChild(1).GetChild(0).GetComponent<Image>().SetNativeSize();
                    PreviewHuman.transform.GetChild(1).GetChild(0).GetComponent<Image>().color = CapeCollar ? Color.white : new Color(0, 0, 0, 0);
                    PreviewHuman.transform.GetChild(1).GetChild(1).GetComponent<Image>().color = Cape ? Color.white : new Color(0, 0, 0, 0);
                });

                Buttons.Add(button);
                buttonCount++;
            }
        }

        public void ChangeTexture(List<Sprite> Skin)
        {
            selectedSkin = Skin;

            if (GetComponentInChildren<VenomTransform>())
            {
                var vt = GetComponentInChildren<VenomTransform>();
                if (vt.transformed && !GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                {
                    Timtam.MakeCustomSkinAnimated(vt.Person, selectedSkin, false, true, 1, AnimationType.CircleOut, true, selectedSkin);
                }
            }

            if (ui != null)
            {
                ui.SetActive(false);
            }
        }
    }

    public class JointData
    {
        public Vector2 Anchor;
        public Vector2 ConnectedAnchor;
    }

    public class CarnageLiquid : Liquid
    {
        public const string ID = "CARNAGELIQUID";

        public override string GetDisplayName() => "Carnage Symbiote";

        public CarnageLiquid()
        {
            Color = new Color32(100, 15, 15, 255);

        }

        public override void OnEnterContainer(BloodContainer container)
        {

        }

        public override void OnEnterLimb(LimbBehaviour limb)
        {
            if (!limb.transform.root.TryGetComponent(out PersonBehaviour Person) || Person.Limbs[0].gameObject.HasComponent<VenomTransform>()) return;
            VenomTransform tbt = VenomTransform.SetPower(Person, Person.Limbs[0], Mod.venomIcon, true);
            tbt.Venom1 = Mod.carnagesprite;
            tbt.EnablePower();
            tbt.Transform(Array.IndexOf(Person.Limbs, limb));
        }

        public override void OnUpdate(BloodContainer c)
        {
            base.OnUpdate(c);
            if (c is CirculationBehaviour circ)
            {
                var limb = circ.Limb;

                if (limb.SpeciesIdentity == Species.Android)
                    return;

                limb.CirculationBehaviour.HealBleeding();
            }
        }

        public override void OnExitContainer(BloodContainer container)
        {

        }
    }

    public class VenomLiquid : Liquid
    {
        public const string ID = "VENOMLIQUID";

        public override string GetDisplayName() => "Venom Symbiote";

        public VenomLiquid()
        {
            Color = new Color32(15, 15, 15, 255);

        }

        public override void OnEnterContainer(BloodContainer container)
        {

        }

        public override void OnEnterLimb(LimbBehaviour limb)
        {
            if (!limb.transform.root.TryGetComponent(out PersonBehaviour Person) || Person.Limbs[0].gameObject.HasComponent<VenomTransform>()) return;
            VenomTransform tbt = VenomTransform.SetPower(Person, Person.Limbs[0], Mod.venomIcon);
            tbt.EnablePower();
            tbt.Transform(Array.IndexOf(Person.Limbs, limb));
        }

        public override void OnUpdate(BloodContainer c)
        {
            base.OnUpdate(c);
            if (c is CirculationBehaviour circ)
            {
                var limb = circ.Limb;

                if (limb.SpeciesIdentity == Species.Android)
                    return;

                limb.CirculationBehaviour.HealBleeding();
            }
        }

        public override void OnExitContainer(BloodContainer container)
        {

        }
    }

    public class VenomTransform : Power, Mod.ModAPIPlus.IUse2
    {
        public PersonBehaviour Person;
        public AudioClip TransformationSound = Mod.TransformationSound;
        bool hadHealing;
        bool hadWeb;
        bool hadStrength;
        public bool transformed = false;
        Color originalweb;
        public List<Sprite> Sprites = new List<Sprite>();
        public List<Sprite> Venom1 = Mod.venomsprite;
        bool isCarnage = false;
        public int Aggrevation = 0;
        public List<ParticleSystem> tenticles = new List<ParticleSystem>();
        bool cooldown;
        public Settings.Setting doesAggrevate;

        public static VenomTransform SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, bool isCarnage = false)
        {
            var power = Limb.gameObject.AddComponent<VenomTransform>();
            power.Name = "Venom";
            power.Description = "The venom symbiote\n<color=\"yellow\">Activate head with custom activation key (typically H) to transform the user";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;
            power.Person = Limb.Person;
            power.isCarnage = isCarnage;

            TenticleBlast.SetPower(Person, Person.Limbs[1], Mod.venomIcon, isCarnage ? Mod.CarnageBlast : Mod.VenomBlast).EnablePower();

            foreach (var limb in Person.Limbs)
            {
                limb.gameObject.GetOrAddComponent<LimbReattacher>();
                limb.gameObject.GetOrAddComponent<VenomLimb>().venom = power;

                var tentic = Instantiate(isCarnage ? Mod.CarnageTenticle : Mod.VenomTenticle, limb.transform);
                tentic.transform.localPosition = Vector3.zero;
                tentic.transform.localScale = Vector3.one;
                power.tenticles.Add(tentic.GetComponent<ParticleSystem>());
                tentic.GetComponent<ParticleSystem>().Stop();
                tentic.GetComponent<ParticleSystem>().playOnAwake = false;

                Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                clonedSprite.name = limb.name;
                power.Sprites.Add(clonedSprite);

                try
                {
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.First(a => a.Identity.Contains("Toggle symbiote on limb"));
                }
                catch
                {
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Toggle symbiote on limb", "Toggle symbiote on limb", "Toggle symbiote on limb", () =>
                    {

                        Sprite sprit = null;

                        if (limb.GetComponent<VenomLimb>().IsVenom)
                        {
                            sprit = Timtam.GetLimbSprite(power.Sprites, limb);
                        }
                        else
                        {
                            sprit = Timtam.GetLimbSprite(power.Venom1, limb);
                        }

                        List<Sprite> a = new List<Sprite> { sprit, sprit };
                        limb.GetComponent<VenomLimb>().IsVenom = !limb.GetComponent<VenomLimb>().IsVenom;
                        limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>().Initialize(limb.PhysicalBehaviour.spriteRenderer.sprite, a, limb.PhysicalBehaviour.spriteRenderer.material, true, 1, AnimationType.CircleOut, true);
                    }));
                }

                if (limb.name.Contains("Head"))
                {
                    try
                    {
                        limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.First(a => a.Identity.Contains("Remove symbiote"));
                    }
                    catch
                    {
                        limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Remove symbiote", "Remove symbiote", "Remove symbiote", () =>
                        {
                            power.RemoveSymbiote();
                        }));
                    }
                }
            }

            return power;
        }

        public void OnDestroy()
        {
            Destroy(button);
        }

        public void FixedUpdate()
        {
            if (doesAggrevate == null)
                doesAggrevate = Settings.main.settings.First(s => s.Key == "VenomAggrevation").Value;
            else if (cooldown == false)
                if ((bool)doesAggrevate.GetValue() == false)
                 return;

            if (Aggrevation >= 100)
                if (transformed)
                    TransformBack();

            if(cooldown == false)
                foreach (var limb in Person.Limbs)
                    if (limb.PhysicalBehaviour.OnFire)
                        Aggrevation += 1;

            if (cooldown == false && Aggrevation > 0)
            {
                Aggrevation -= 1;

                if (Aggrevation > 40)
                    Person.SeizureTime += 0.1f;


                StartCoroutine(Cooldown());
            }

            if (Aggrevation > 15)
            {


                if (Aggrevation > 65 && transformed)
                {
                    TransformBack();
                }
                foreach (var pfx in tenticles)
                {
                    if (!pfx.isPlaying)
                    {
                        pfx.Play();
                    }

                    pfx.transform.localScale = Vector3.one * Mathf.Clamp((Aggrevation / 150f), 0, 2f);
                }
            } else
            {
                if (tenticles[0].isPlaying)
                    foreach (var pfx in tenticles)
                        pfx.Stop();

            }

            if (Aggrevation > 93 && transformed == false && !Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
            {
                RemoveSymbiote();
            }
        }

        public void RemoveSymbiote()
        {
            if (transformed)
            {
                if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                    return;

                transformed = false;

                Person.Limbs[0].ImmuneToDamage = false;
                Person.Limbs[2].PhysicalBehaviour.PlayClipOnce(TransformationSound);
                foreach (var limb in GetDeepestPushedToLimbs(Person.Limbs[1]))
                {
                    limb.GetComponent<VenomLimb>().IsVenom = false;
                    Timtam.MakeCustomSkinSpread(limb, Sprites, false, true, 1, true, Sprites, 1, true);

                    if (limb.GetComponent<LineRenderer>())
                    {
                        limb.GetComponent<LineRenderer>().startColor = Color.white;
                        limb.GetComponent<LineRenderer>().endColor = Color.white;
                    }

                }

                foreach (var limb in Person.Limbs)
                    if (limb.name.Contains("LowerArm"))
                    {

                        if (originalweb == null)
                            originalweb = Color.white;
                        limb.GetComponent<WebSlinging>().webColor = originalweb;
                        if (!hadWeb)
                            limb.GetComponent<WebSlinging>().DisablePower();
                    }

                if (!hadHealing)
                    Person.GetComponent<SpeedHealing>().DisablePower();

                if (!hadStrength)
                    Person.GetComponent<SuperMass>().DisablePower();


            }

            if (!isCarnage)
            {
                var venom = ModAPI.CreatePhysicalObject("VenomSymbiote", Mod.Dot);
                venom.transform.position = Person.Limbs[1].transform.position;
                var thing = Instantiate(Mod.VenomTenticle, venom.transform);
                thing.transform.localPosition = Vector3.zero;
                Destroy(venom.GetComponent<BoxCollider2D>() ?? null);
                venom.gameObject.AddComponent<CircleCollider2D>().radius = 0.1f;
                venom.gameObject.GetComponent<Rigidbody2D>().angularDrag = 1f;
                venom.gameObject.GetComponent<Rigidbody2D>().velocity = GetComponent<Rigidbody2D>().velocity;
                foreach (var libm in Person.Limbs)
                {
                    Physics2D.IgnoreCollision(venom.GetComponent<Collider2D>(), libm.GetComponent<Collider2D>(), true);
                }
                venom.gameObject.AddComponent<Symbiote>().fromPerson = Person;
                venom.gameObject.GetComponent<Symbiote>().SymbioteLiquid = Liquid.GetLiquid("VENOMLIQUID");
                venom.gameObject.GetComponent<Symbiote>().StartCoroutine(venom.gameObject.GetComponent<Symbiote>().EnableCol(Person.transform));
                venom.AddComponent<VenomSkin>().carnage = false;
            }
            else
            {
                var venom = ModAPI.CreatePhysicalObject("CarnageSymbiote", Mod.Dot);
                venom.transform.position = Person.Limbs[1].transform.position;
                var thing = Instantiate(Mod.CarnageTenticle, venom.transform);
                thing.transform.localPosition = Vector3.zero;
                Destroy(venom.GetComponent<BoxCollider2D>() ?? null);
                venom.gameObject.AddComponent<CircleCollider2D>().radius = 0.1f;
                venom.gameObject.GetComponent<Rigidbody2D>().angularDrag = 1f;
                venom.gameObject.GetComponent<Rigidbody2D>().velocity = GetComponent<Rigidbody2D>().velocity;
                foreach (var libm in Person.Limbs)
                {
                    Physics2D.IgnoreCollision(venom.GetComponent<Collider2D>(), libm.GetComponent<Collider2D>(), true);
                }
                venom.gameObject.AddComponent<Symbiote>().fromPerson = Person;
                venom.gameObject.GetComponent<Symbiote>().SymbioteLiquid = Liquid.GetLiquid("CARNAGELIQUID");
                venom.gameObject.GetComponent<Symbiote>().StartCoroutine(venom.gameObject.GetComponent<Symbiote>().EnableCol(Person.transform));
                venom.AddComponent<VenomSkin>().carnage = true;
            }
            Destroy(Person.GetComponent<VenomSkin>());
            foreach (var tent in tenticles)
                Destroy(tent.gameObject);
            foreach (var limb in Person.Limbs)
            {
                if (limb.TryGetComponent<VenomLimb>(out var vel))
                    Destroy(vel);
                limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("VENOMLIQUID"), Mathf.Infinity);
                limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("CARNAGELIQUID"), Mathf.Infinity);
            }

            Destroy(this);
        }

        public IEnumerator Cooldown()
        {
            cooldown = true;
            yield return new WaitForSeconds(0.5f);
            cooldown = false;
        }

        public void Use2()
        {
            if(transformed)
                TransformBack();
            else if(Enabled)
                Transform();
        }

        public void Transform(int startlimb = 1)
        {
            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>() || !Enabled)
                return;

            transformed = true;

            Person.Limbs[0].ImmuneToDamage = true;

            Sprites.Clear();
            foreach (var limb in Person.Limbs)
            {
                limb.GetComponent<VenomLimb>().IsVenom = true;
                Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                clonedSprite.name = limb.name;
                Sprites.Add(clonedSprite);

                if (limb.GetComponent<LineRenderer>())
                {
                    limb.GetComponent<LineRenderer>().startColor = new Color(0, 0, 0, 0);
                    limb.GetComponent<LineRenderer>().endColor = new Color(0, 0, 0, 0);
                } 
            }

            if(transform.root.TryGetComponent<VenomSkin>(out var ski))
                Venom1 = ski.selectedSkin;

            if (Venom1[0] == Mod.venomsprite[0])
                Timtam.MakeCustomSkinSpread(Person.Limbs[startlimb], Venom1, false, true, 1, true, Mod.venomfleshsprite, 1);
            else
                Timtam.MakeCustomSkinSpread(Person.Limbs[startlimb], Venom1, false, true, 1, true, Venom1, 1);

            foreach (var limb in Person.Limbs)
            {
                if (limb.name.Contains("LowerArm"))
                {
                    if (limb.TryGetComponent<WebSlinging>(out var sling))
                    {
                        hadWeb = sling.Enabled;
                        originalweb = sling.webColor;
                        sling.webColor = isCarnage ? new Color(0.1f, 0.05f, 0.05f, 1f) : new Color(0.05f, 0.05f, 0.05f, 1f);
                            sling.EnablePower();
                    }
                    else
                    {
                        var web = WebSlinging.SetPower(Person, limb, null);
                        web.webColor = isCarnage ? new Color(0.1f, 0.05f, 0.05f, 1f) : new Color(0.05f, 0.05f, 0.05f, 1f);
                        originalweb = web.webColor;
                            web.EnablePower();
                    }

                }
            }

            if (Person.TryGetComponent<SpeedHealing>(out var heal))
            {
                if (heal.Enabled)
                    hadHealing = true;
                else
                {
                    hadHealing = false;
                    heal.EnablePower();
                }
            }
            else
            {
                hadHealing = false;
                SpeedHealing.SetPower(Person, null).EnablePower();
            }

            if (Person.TryGetComponent<SuperMass>(out var mass))
            {
                if (mass.Enabled)
                    hadStrength = true;
                else
                {
                    hadStrength = false;
                    mass.EnablePower();
                }
            }
            else
            {
                hadStrength = false;
                SuperMass.SetPower(Person, null).EnablePower();
            }

            Person.Limbs[2].PhysicalBehaviour.PlayClipOnce(TransformationSound);
        }

        public void TransformBack()
        {
            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                return;

            transformed = false;
            
            Person.Limbs[0].ImmuneToDamage = false;
            Person.Limbs[2].PhysicalBehaviour.PlayClipOnce(TransformationSound);
            foreach (var limb in GetDeepestPushedToLimbs(Person.Limbs[1]))
            {
                limb.GetComponent<VenomLimb>().IsVenom = false;
                Timtam.MakeCustomSkinSpread(limb, Sprites, false, true, 1, true, Sprites, 1, true);

                if (limb.GetComponent<LineRenderer>())
                {
                    limb.GetComponent<LineRenderer>().startColor = Color.white;
                    limb.GetComponent<LineRenderer>().endColor = Color.white;
                }

            }

            foreach (var limb in Person.Limbs)
                if (limb.name.Contains("LowerArm"))
                {

                    if (originalweb == null)
                        originalweb = Color.white;
                    limb.GetComponent<WebSlinging>().webColor = originalweb;
                    if (!hadWeb)
                        limb.GetComponent<WebSlinging>().DisablePower();
                }

            if (!hadHealing)
                Person.GetComponent<SpeedHealing>().DisablePower();

            if(!hadStrength)
                Person.GetComponent<SuperMass>().DisablePower();
            

        }

        public static List<LimbBehaviour> GetDeepestPushedToLimbs(LimbBehaviour rootLimb)
        {
            var result = new List<LimbBehaviour>();
            var visited = new HashSet<CirculationBehaviour>();

            void Traverse(CirculationBehaviour cb)
            {
                if (cb == null || visited.Contains(cb))
                    return;

                visited.Add(cb);

                if (cb.PushesTo == null || cb.PushesTo.Count() == 0)
                {
                    if (cb.Limb != null)
                        result.Add(cb.Limb);
                    return;
                }

                foreach (var nextCb in cb.PushesTo)
                {
                    Traverse(nextCb);
                }
            }

            if (rootLimb?.CirculationBehaviour != null)
                Traverse(rootLimb.CirculationBehaviour);

            return result;
        }

        [SkipSerialisation]
        public class VenomLimb : MonoBehaviour
        {
            public VenomTransform venom;
            public bool IsVenom = false;

            public void OnCollisionEnter2D(Collision2D col)
            {
                if (col.relativeVelocity.magnitude < 3)
                    return;

                if (col.gameObject.TryGetComponent<PhysicalBehaviour>(out var phys))
                {
                    if (phys.Properties.MagneticAttractionIntensity > 0.1f && phys.Properties.Conducting == true)
                    {
                        venom.Aggrevation += 5;
                    }
                }
            }
        }
    }

    public class VenomArmTransform : Power, Mod.ModAPIPlus.IUse2
    {
        public LimbBehaviour Limb;
        private SpawnableAsset TargetSpawnable;
        private GameObject Target;
        private Vector3 Offset = new Vector3(0f, 0f);
        private Vector3 RotationOffset = new Vector3(0f, 0f, 180f);
        private bool Transformed = false;
        private Texture2D Tex;
        public Sprite Wrap;

        public static VenomArmTransform SetPower(LimbBehaviour Limb, Sprite icon, Sprite wrap)
        {
            var power = Limb.gameObject.AddComponent<VenomArmTransform>();
            power.Name = "Venom Arm Morph";
            power.Description = "Transform symbiote arm into any items.\n<color=\"yellow\">Activate hand with custom activation key (typically H) to transform the arm \nRight click lower arm to choose spawnable (case sensitive)";
            power.icon = icon;
            power.targetLimb = Limb.gameObject.name.Contains("Front")?TargettedLimb.FrontArm:TargettedLimb.BackArm;
            power.Limb = Limb;
            power.Wrap = wrap;
            return power;
        }

        public override void Start()
        {
            base.Start();
            Limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("choose spawnable venom", "Choose Transform Item", "Choose Transform Item", ()=>{
                Utils.OpenTextInputDialog(TargetSpawnable==null?"None":TargetSpawnable.name, this, (_, name)=>{
                    Utils.OpenTextInputDialog($"{Offset.x} {Offset.y}", this, (_b, split2)=>{
                        Utils.OpenTextInputDialog($"{RotationOffset.z}", this, (_a, split)=>{
                            TargetSpawnable = ModAPI.FindSpawnable(name);
                            SpriteRenderer SR = TargetSpawnable.Prefab.GetComponent<SpriteRenderer>();
                            Tex = Functions.Clone(SR.sprite.texture);
                            Rect rect = SR.sprite.textureRect;

                            var tsprite = Sprite.Create(Tex, new Rect(0, 0, Tex.width, Tex.height), new Vector2(.5f, .5f), 35);

                            Sprite product = Timtam.MergeSpritesWithTransparency(tsprite, Wrap, true, false);

                            Tex = product.texture;
                            Tex = ShadeTexture(Tex);
                            Tex.Apply();
                            try
                            {
                                RotationOffset = new Vector3(0, 0, float.Parse(split));
                            }catch{}
                        }, "Set Rotation Offset (In Angles)", "Angles");
                    }, "Set Position Offset (In Pixels)\n<b>Leave blank if auto</b>", "x y");
                }, "Choose Transform Item", "Anything");
            }));
        }

        public static Texture2D ShadeTexture(Texture2D input, float outlineDarkness = 0.25f, float innerLayerDarkness = 0.1f)
        {
            int w = input.width;
            int h = input.height;
            Texture2D shaded = new Texture2D(w, h, input.format, false);
            Color[] pixels = input.GetPixels();
            Color[] result = new Color[pixels.Length];

            bool IsTransparent(int x, int y)
            {
                if (x < 0 || y < 0 || x >= w || y >= h) return true;
                return pixels[y * w + x].a < 0.1f;
            }

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = y * w + x;
                    Color c = pixels[idx];
                    if (c.a < 0.1f)
                    {
                        result[idx] = c;
                        continue;
                    }

                    bool isOutline = IsTransparent(x - 1, y) || IsTransparent(x + 1, y) ||
                                     IsTransparent(x, y - 1) || IsTransparent(x, y + 1);

                    bool isInner = false;
                    if (!isOutline)
                    {
                        for (int dy = -2; dy <= 2; dy++)
                        {
                            for (int dx = -2; dx <= 2; dx++)
                            {
                                if (Math.Abs(dx) + Math.Abs(dy) != 2) continue;
                                if (IsTransparent(x + dx, y + dy))
                                {
                                    isInner = true;
                                    break;
                                }
                            }
                            if (isInner) break;
                        }
                    }

                    if (isOutline)
                    {
                        result[idx] = Color.Lerp(c, Color.black, outlineDarkness);
                    }
                    else if (isInner)
                    {
                        result[idx] = Color.Lerp(c, Color.black, innerLayerDarkness);
                    }
                    else
                    {
                        result[idx] = c;
                    }
                }
            }

            shaded.SetPixels(result);
            shaded.Apply();
            shaded.filterMode = FilterMode.Point;
            return shaded;
        }


        public static float GrayStrength = .9f;
        public static float Darkness = .2f;
        public static void VenomFilter(ref Color clr, int x, int y){
            float gray = (clr.r + clr.g + clr.b) / 3f;
            clr = Color.Lerp(clr, new Color(gray,gray,gray), GrayStrength);

            clr = Color.Lerp(clr, Color.black, Darkness);
        }
        public void Use2(){
            if (!Enabled) return;

            if (TargetSpawnable == null){
                UISoundBehaviour.Main.Error();
                ModAPI.Notify("<color=red>NO SPAWNABLE CHOSEN");
                return;
            }
            
            Transformed = !Transformed;
            if (Transformed){
                Target = Instantiate(TargetSpawnable.Prefab);
                SpriteRenderer SR = Target.GetComponent<SpriteRenderer>();

                Target.transform.position = transform.TransformPoint(Offset*1/SR.sprite.pixelsPerUnit);
                Target.transform.rotation = Quaternion.Euler(transform.eulerAngles + RotationOffset);

                SR.sprite = Functions.Clone(SR.sprite, Tex);
                Rect rect = SR.sprite.textureRect;
                SR.sortingLayerName = Limb.SkinMaterialHandler.renderer.sortingLayerName;
                SR.sortingOrder = Limb.SkinMaterialHandler.renderer.sortingOrder;
                Target.AddComponent<Use2EventTrigger>().Action = Use2;

                FixedJoint2D joint = Target.AddComponent<FixedJoint2D>();
                joint.breakForce = float.PositiveInfinity;
                joint.breakTorque = float.PositiveInfinity;
                joint.connectedBody = Limb.PhysicalBehaviour.rigidbody;
                joint.autoConfigureConnectedAnchor = false;
                foreach (Collider2D coll1 in Target.GetComponentsInChildren<Collider2D>()){
                    foreach (LimbBehaviour limb1 in Limb.Person.Limbs){
                        IgnoreCollisionStackController.IgnoreCollisionSubstituteMethod(coll1, limb1.Collider);
                    }
                }
                gameObject.GetComponent<Collider2D>().isTrigger = true;
                Limb.SkinMaterialHandler.renderer.enabled = false;
                Limb.PhysicalBehaviour.HasOutline = false;
            }else{
                Destroy(Target);
                gameObject.GetComponent<Collider2D>().isTrigger = false;
                Limb.SkinMaterialHandler.renderer.enabled = true;
                Limb.PhysicalBehaviour.HasOutline = true;
            }
        }
    }

    public class Use2EventTrigger : MonoBehaviour, Mod.ModAPIPlus.IUse2{
        public Action Action;
        public void Use2() => Action.Invoke();
    }

    public abstract class MonsterTransformationBase : Power, Mod.ModAPIPlus.IUse2
    {
        public PersonBehaviour Person;
        protected bool hadHealing;
        protected bool hadWeb;
        protected bool hadStrength;
        protected bool transformed = false;
        protected Color originalweb;
        public List<Sprite> Sprites = new List<Sprite>();
        protected bool ChangedCols;

        public Dictionary<GameObject, JointData> jointDatas = new Dictionary<GameObject, JointData>();
        public Dictionary<string, JointData> dict = new Dictionary<string, JointData>();

        public List<CustomLimb> customLimbs = new List<CustomLimb>();
        public List<LimbBehaviour> createdLimbs = new List<LimbBehaviour>();

        protected abstract List<Sprite> TransformationSprites { get; }
        protected abstract List<Sprite> FleshSprites { get; }

        protected abstract void OnTransformTo();
        protected abstract void OnTransformBack();

        public static T SetPower<T>(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, List<CustomLimb> custom = null)
            where T : MonsterTransformationBase
        {
            var power = Limb.gameObject.AddComponent<T>();
            power.Name = power.GetTransformationName();
            power.Description = power.GetTransformationDescription();
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;
            power.Person = Person;
            if (custom != null)
                power.customLimbs = custom;

            foreach (var limb in Person.Limbs)
            {
                Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                clonedSprite.name = limb.name;
                power.Sprites.Add(clonedSprite);

                Destroy(limb.GetComponent<Collider2D>());
                limb.gameObject.AddComponent<PolygonCollider2D>();
                Timtam.CreateFastCollider(limb.PhysicalBehaviour.spriteRenderer);

                if (limb.Joint)
                {
                    limb.Joint.autoConfigureConnectedAnchor = false;
                    if (!power.jointDatas.ContainsKey(limb.gameObject))
                        power.jointDatas.Add(limb.gameObject, new JointData { Anchor = limb.Joint.anchor, ConnectedAnchor = limb.Joint.connectedAnchor });
                }
            }

            foreach (var limb in Person.Limbs)
            {
                foreach (var limb2 in Person.Limbs)
                {
                    Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), limb2.GetComponent<Collider2D>(), true);
                    limb2.gameObject.AddComponent<NoCollidea>().other = limb.gameObject;
                }
            }

            return power;
        }

        public void Use2()
        {
            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                return;
            if (transformed)
                TransformBack();
            else
                TransformTo();
        }

        public void TransformBack()
        {
            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                return;

            transformed = false;
            OnTransformBack();

            ChangedCols = false;

            foreach (var limb in Person.Limbs)
                foreach (var dic in jointDatas)
                    if (limb.gameObject == dic.Key)
                    {
                        var joint = limb.Joint;
                        if (joint != null)
                        {
                            Vector2 startAnchor = joint.anchor;
                            Vector2 startConnectedAnchor = joint.connectedAnchor;
                            Vector2 targetAnchor = dic.Value.Anchor;
                            Vector2 targetConnectedAnchor = dic.Value.ConnectedAnchor;

                            StartCoroutine(lerpJoint(joint, startAnchor, startConnectedAnchor, targetAnchor, targetConnectedAnchor));
                        }
                    }
        }

        public void TransformTo()
        {
            if (!Enabled || Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                return;

            Sprites.Clear();

            foreach (var limb in Person.Limbs)
            {
                Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                clonedSprite.name = limb.name;
                Sprites.Add(clonedSprite);
            }

            ChangedCols = false;
            transformed = true;

            OnTransformTo();

            foreach (var limb in Person.Limbs)
                foreach (var dic in dict)
                    if (limb.gameObject.name.Contains(dic.Key))
                    {
                        var joint = limb.Joint;
                        if (joint != null)
                        {
                            Vector2 startAnchor = joint.anchor;
                            Vector2 startConnectedAnchor = joint.connectedAnchor;
                            Vector2 targetAnchor = dic.Value.Anchor;
                            Vector2 targetConnectedAnchor = dic.Value.ConnectedAnchor;

                            StartCoroutine(lerpJoint(joint, startAnchor, startConnectedAnchor, targetAnchor, targetConnectedAnchor));
                        }
                    }
        }

        public IEnumerator lerpJoint(HingeJoint2D joint, Vector2 startAnchor, Vector2 startConnectedAnchor, Vector2 targetAnchor, Vector2 targetConnectedAnchor)
        {
            float duration = 0.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                joint.anchor = Vector2.Lerp(startAnchor, targetAnchor, t);
                joint.connectedAnchor = Vector2.Lerp(startConnectedAnchor, targetConnectedAnchor, t);
                elapsed += Time.deltaTime * 0.5f;
                yield return null;
            }

            joint.anchor = targetAnchor;
            joint.connectedAnchor = targetConnectedAnchor;
        }

        public static List<LimbBehaviour> GetDeepestPushedToLimbs(LimbBehaviour rootLimb)
        {
            var result = new List<LimbBehaviour>();
            var visited = new HashSet<CirculationBehaviour>();

            void Traverse(CirculationBehaviour cb)
            {
                if (cb == null || visited.Contains(cb))
                    return;

                visited.Add(cb);

                if (cb.PushesTo == null || cb.PushesTo.Count() == 0)
                {
                    if (cb.Limb != null)
                        result.Add(cb.Limb);
                    return;
                }

                foreach (var nextCb in cb.PushesTo)
                {
                    Traverse(nextCb);
                }
            }

            if (rootLimb?.CirculationBehaviour != null)
                Traverse(rootLimb.CirculationBehaviour);

            return result;
        }

        public virtual void FixedUpdate()
        {
            if (!ChangedCols)
                if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                {
                    foreach (var limb in Person.Limbs)
                        Timtam.CreateFastCollider(limb.PhysicalBehaviour.spriteRenderer);
                }
                else
                {
                    ChangedCols = true;
                }
        }

        protected abstract string GetTransformationName();
        protected abstract string GetTransformationDescription();
    }

    public class MonsterCarnageTransform : MonsterTransformationBase
    {
        protected override List<Sprite> TransformationSprites => Mod.MonsterCarnage;
        protected override List<Sprite> FleshSprites => Mod.MonsterCarnageFlesh;

        public MonsterCarnageTransform()
        {
            dict = new Dictionary<string, JointData>
            {
                { "Head", new JointData { Anchor = new Vector2(-0.09f, -0.09f), ConnectedAnchor = new Vector2(0.081f, 0.337f) } },
                { "UpperBody", new JointData { Anchor = new Vector2(0f, -0.37f), ConnectedAnchor = new Vector2(0f, 0.116f) } },
                { "LowerBody", new JointData { Anchor = new Vector2(0f, 0.199f), ConnectedAnchor = new Vector2(-0.029f, -0.129f) } },
                { "UpperLeg", new JointData { Anchor = new Vector2(-0.05f, 0.49f), ConnectedAnchor = new Vector2(0.0357f, -0.081f) } },
                { "LowerLeg", new JointData { Anchor = new Vector2(0.06f, 0.38f), ConnectedAnchor = new Vector2(0.0746f, -0.5056f) } },
                { "Foot", new JointData { Anchor = new Vector2(-0.16f, 0.09f), ConnectedAnchor = new Vector2(-0.06f, -0.367f) } },
                { "UpperArm", new JointData { Anchor = new Vector2(0f, 0.27f), ConnectedAnchor = new Vector2(-0.114f, 0.013f) } },
                { "LowerArm", new JointData { Anchor = new Vector2(-0.28f, 0.73f), ConnectedAnchor = new Vector2(0.034f, -0.326f) } }
            };
        }

        protected override void OnTransformTo()
        {
            Timtam.MakeCustomSkinAnimated(Person, TransformationSprites, false, true, 2, AnimationType.CircleOut, true, FleshSprites);

            if (!Person.Limbs[1].GetComponent<Tenticle>())
                Tenticle.SetPower(Person, Person.Limbs[1], null).AttemptAddingToList = false;

            if (!Person.Limbs[1].GetComponent<TenticleBlast>())
                TenticleBlast.SetPower(Person, Person.Limbs[1], null, Mod.CarnageBlast).AttemptAddingToList = false;

            Person.Limbs[1].gameObject.GetOrAddComponent<AbilityCycler>().targetPowers = TargettedLimb.Body;
            Person.Limbs[1].GetComponent<AbilityCycler>().enabled = true;

            Person.Limbs[1].GetComponent<Power>().EnablePower();

            foreach (var limb in Person.Limbs)
            {
                if (limb.name.Contains("LowerArm"))
                {
                    if (limb.TryGetComponent<WebSlinging>(out var sling))
                    {
                        hadWeb = sling.Enabled;
                        originalweb = sling.webColor;
                        sling.webColor = new Color(0.05f, 0.05f, 0.05f, 05f);
                        sling.DisablePower();
                    }
                    else
                    {
                        var web = WebSlinging.SetPower(Person, limb, null);
                        web.webColor = new Color(0.1f, 0.05f, 0.05f, 05f);
                    }

                    if (!limb.GetComponent<BigClaw>())
                    {
                        limb.gameObject.GetOrAddComponent<Grabber>().gripper = Mod.CarnageClosed;
                        limb.gameObject.GetComponent<Grabber>().og = Mod.CarnageOpened;
                        limb.GetComponent<Grabber>();
                        BigClaw.SetPower(Person, limb, null, Mod.carnageBlade1, Mod.CarnageOpened).Name = "Axe";
                        BigClaw.SetPower(Person, limb, null, Mod.carnageBlade2, Mod.CarnageOpened).Name = "Curved Blade";
                        BigClaw.SetPower(Person, limb, null, Mod.carnageBlade3, Mod.CarnageOpened).Name = "Blade";
                        BigClaw.SetPower(Person, limb, null, Mod.carnageBlade4, Mod.CarnageOpened).Name = "Arm Blade";
                    }

                    limb.gameObject.GetOrAddComponent<AbilityCycler>().targetPowers = limb.name.Contains("Front")?TargettedLimb.FrontArm:TargettedLimb.BackArm;
                    limb.gameObject.GetComponent<AbilityCycler>().enabled = true;

                    limb.GetComponent<Power>().EnablePower();
                }
            }

            if (Person.TryGetComponent<SpeedHealing>(out var heal))
            {
                if (heal.Enabled)
                {
                    heal.immortal = true;
                    hadHealing = true;
                }
                else
                {
                    hadHealing = false;
                    heal.immortal = true;
                    heal.EnablePower();
                }
            }
            else
            {
                hadHealing = false;
                SpeedHealing.SetPower(Person, null).EnablePower();
                Person.GetComponent<SpeedHealing>().immortal = true;
            }

            if (Person.TryGetComponent<SuperMass>(out var mass))
            {
                if (mass.Enabled)
                    hadStrength = true;
                else
                {
                    hadStrength = false;
                    mass.NewMass = 1;
                    mass.EnablePower();
                }
            }
            else
            {
                hadStrength = false;
                SuperMass.SetPower(Person, null, 1).EnablePower();
            }
        }

        protected override void OnTransformBack()
        {
            foreach (var limb in GetDeepestPushedToLimbs(Person.Limbs[1]))
            {
                Timtam.MakeCustomSkinSpread(limb, Sprites, false, true, 1, true, Sprites, 1, true);
                if(limb.GetComponent<Tail>())
                    Destroy(limb.GetComponent<Tail>());
            }

            Person.Limbs[1].GetComponent<Tenticle>().DisablePower();
            Person.Limbs[1].GetComponent<TenticleBlast>().DisablePower();
            Person.Limbs[1].GetComponent<AbilityCycler>().enabled = false;

            foreach (var limb in Person.Limbs)
                if (limb.name.Contains("LowerArm"))
                {
                    foreach (var power in limb.GetComponents<Power>())
                        power.DisablePower();

                    limb.GetComponent<Grabber>().Detach();
                    limb.GetComponent<Grabber>().CanGrab = false;

                    limb.GetComponent<AbilityCycler>().enabled = false;

                    if (originalweb == null)
                        originalweb = new Color(1f, 1f, 1f, 1f);
                    limb.GetComponent<WebSlinging>().webColor = originalweb;
                    if (!hadWeb)
                        limb.GetComponent<WebSlinging>().DisablePower();
                }

            if (!hadHealing)
                Person.GetComponent<SpeedHealing>().DisablePower();

            if (!hadStrength)
                Person.GetComponent<SuperMass>().DisablePower();
        }

        protected override string GetTransformationName() => "Monster Carnage";
        protected override string GetTransformationDescription() => "The carnage symbiote at full power! \n<color=\"yellow\">Activate head with custom activation key (typically H) to transform the user";
    }

    public class MonsterVenomTransform : MonsterTransformationBase
    {
        protected override List<Sprite> TransformationSprites => Mod.MonsterVenom;
        protected override List<Sprite> FleshSprites => Mod.MonsterVenomFlesh;

        public MonsterVenomTransform()
        {
            dict = new Dictionary<string, JointData>
            {
                { "Head", new JointData { Anchor = new Vector2(-0.21f, 0.03f), ConnectedAnchor = new Vector2(0.47f, 0.1f) } },
                { "UpperBody", new JointData { Anchor = new Vector2(-0.09f, -0.17f), ConnectedAnchor = new Vector2(0.05f, 0.17f) } },
                { "LowerBody", new JointData { Anchor = new Vector2(0.07f, 0.19f), ConnectedAnchor = new Vector2(-0.159f, -0.452f) } },
                { "UpperLeg", new JointData { Anchor = new Vector2(-0.06f, 0.21f), ConnectedAnchor = new Vector2(0.18f, -0.39f) } },
                { "LowerLeg", new JointData { Anchor = new Vector2(0.28f, 0.48f), ConnectedAnchor = new Vector2(0.352f, -0.463f) } },
                { "Foot", new JointData { Anchor = new Vector2(-0.07f, 0.13f), ConnectedAnchor = new Vector2(-0.17f, -0.427f) } },
                { "UpperArm", new JointData { Anchor = new Vector2(0.06f, 0.45f), ConnectedAnchor = new Vector2(0.06f, 0.036f) } },
                { "LowerArm", new JointData { Anchor = new Vector2(-0.12f, 0.64f), ConnectedAnchor = new Vector2(0.024f, -0.472f) } }
            };
        }

        protected override void OnTransformTo()
        {
            Timtam.MakeCustomSkinAnimated(Person, TransformationSprites, false, true, 2, AnimationType.CircleOut, true, FleshSprites);

            if (!Person.Limbs[1].GetComponent<TenticleBlast>())
                TenticleBlast.SetPower(Person, Person.Limbs[1], null, Mod.VenomBlast).EnablePower();

            foreach (var limb in Person.Limbs)
            {
                if (limb.name.Contains("LowerArm"))
                {
                    if (limb.TryGetComponent<WebSlinging>(out var sling))
                    {
                        hadWeb = sling.Enabled;
                        originalweb = sling.webColor;
                        sling.webColor = new Color(0.05f, 0.05f, 0.05f, 05f);
                        sling.EnablePower();
                    }
                    else
                    {
                        var web = WebSlinging.SetPower(Person, limb, null);
                        web.webColor = new Color(0.05f, 0.05f, 0.05f, 05f);
                        web.EnablePower();
                    }
                }
            }

            if (Person.TryGetComponent<SpeedHealing>(out var heal))
            {
                if (heal.Enabled)
                {
                    heal.immortal = true;
                    hadHealing = true;
                }
                else
                {
                    hadHealing = false;
                    heal.immortal = true;
                    heal.EnablePower();
                }
            }
            else
            {
                hadHealing = false;
                SpeedHealing.SetPower(Person, null).EnablePower();
                Person.GetComponent<SpeedHealing>().immortal = true;
            }

            if (Person.TryGetComponent<SuperMass>(out var mass))
            {
                if (mass.Enabled)
                    hadStrength = true;
                else
                {
                    hadStrength = false;
                    mass.NewMass = 1;
                    mass.EnablePower();
                }
            }
            else
            {
                hadStrength = false;
                SuperMass.SetPower(Person, null, 1).EnablePower();
            }
        }

        protected override void OnTransformBack()
        {
            foreach (var limb in GetDeepestPushedToLimbs(Person.Limbs[1]))
            {
                Timtam.MakeCustomSkinSpread(limb, Sprites, false, true, 1, true, Sprites, 1, true);
            }

            Person.Limbs[1].GetComponent<TenticleBlast>().DisablePower();

            foreach (var limb in Person.Limbs)
                if (limb.name.Contains("LowerArm"))
                {
                    if (originalweb == null)
                        originalweb = new Color(1f, 1f, 1f, 1f);
                    limb.GetComponent<WebSlinging>().webColor = originalweb;
                    if (!hadWeb)
                        limb.GetComponent<WebSlinging>().DisablePower();
                }

            if (!hadHealing)
                Person.GetComponent<SpeedHealing>().DisablePower();

            if (!hadStrength)
                Person.GetComponent<SuperMass>().DisablePower();
        }

        protected override string GetTransformationName() => "Monster Venom";
        protected override string GetTransformationDescription() => "The venom symbiote at full power! \n<color=\"yellow\">Activate head with custom activation key (typically H) to transform the user";
    }

    public class MonsterLizard : MonsterTransformationBase
    {
        protected override List<Sprite> TransformationSprites => Lizard;
        protected override List<Sprite> FleshSprites => Sprites;
        public List<Sprite> Lizard = Mod.MonsterLizardsprite;

        public MonsterLizard()
        {
            dict = new Dictionary<string, JointData>
            {
                { "Head", new JointData { Anchor = new Vector2(-0.33f, 0.13f), ConnectedAnchor = new Vector2(0.541f, -0.125f) } },
                { "UpperBody", new JointData { Anchor = new Vector2(-0.49f, -0.18f), ConnectedAnchor = new Vector2(0.054f, 0.52f) } },
                { "LowerBody", new JointData { Anchor = new Vector2(0.585f, 0.556f), ConnectedAnchor = new Vector2(0f, -0.129f) } },
                { "UpperLeg", new JointData { Anchor = new Vector2(-0.1f, 0.24f), ConnectedAnchor = new Vector2(0.6424f, 0.01f) } },
                { "LowerLeg", new JointData { Anchor = new Vector2(0.33f, 0.37f), ConnectedAnchor = new Vector2(0.11f, -0.23f) } },
                { "Foot", new JointData { Anchor = new Vector2(-0.27f, 0.22f), ConnectedAnchor = new Vector2(-0.425f, -0.32f) } },
                { "UpperArm", new JointData { Anchor = new Vector2(0.34f, 0.19f), ConnectedAnchor = new Vector2(-0.03f, 0.117f) } },
                { "LowerArm", new JointData { Anchor = new Vector2(0.04f, 0.61f), ConnectedAnchor = new Vector2(-0.589f, -0.462f) } }
            };
        }

        protected override void OnTransformTo()
        {
            foreach (var limb in Person.Limbs)
            {
                if (limb.name.Contains("Head") || limb.name.Contains("LowerArm"))
                {
                    var gra = limb.gameObject.GetOrAddComponent<Grabber>();
                    gra.CanGrab = true;
                    if (limb.name == "Head")
                    {
                        gra.gripper = Mod.Closed;
                        gra.og = Mod.Opened;
                    }
                    else
                    {
                        gra.gripper = Mod.ClosedHand;
                        gra.og = Mod.OpenedHand;
                    }
                }
            }

            List<Sprite> newLizard = new List<Sprite>();
            foreach (var sp in Lizard)
            {
                Sprite clonedSprite = Functions.Clone(sp);
                clonedSprite.name = sp.name;
                newLizard.Add(clonedSprite);
            }
            Lizard = newLizard;

            if (Person.TryGetComponent<SpeedHealing>(out var heal))
            {
                if (heal.Enabled)
                {
                    heal.immortal = true;
                    hadHealing = true;
                }
                else
                {
                    hadHealing = false;
                    heal.immortal = true;
                    heal.EnablePower();
                }
            }
            else
            {
                hadHealing = false;
                SpeedHealing.SetPower(Person, null).EnablePower();
                Person.GetComponent<SpeedHealing>().immortal = true;
            }

            if (Person.TryGetComponent<SuperMass>(out var mass))
            {
                if (mass.Enabled)
                    hadStrength = true;
                else
                {
                    hadStrength = false;
                    mass.NewMass = 1;
                    mass.EnablePower();
                }
            }
            else
            {
                hadStrength = false;
                SuperMass.SetPower(Person, null, 1).EnablePower();
            }

            foreach (var custom in customLimbs)
            {
                var connected = Person.Limbs.FirstOrDefault(l => l.name.Contains(custom.AttachedLimb));
                if (connected == null)
                    continue;

                var limb = Instantiate(connected);
                createdLimbs.Remove(limb);
                createdLimbs.Insert(0, limb);
                limb.name = custom.limbName;

                limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                limb.transform.parent = connected.transform.parent;
                limb.transform.localScale = connected.transform.localScale;

                var connectedBody = connected.PhysicalBehaviour.rigidbody;
                var anchorWorld = connected.transform.TransformPoint(custom.Anchor);
                var connectedAnchorWorld = connectedBody.transform.TransformPoint(custom.ConnectedAnchor);

                limb.transform.position = (Vector2)anchorWorld - (limb.Joint.anchor - custom.Anchor);

                limb.transform.rotation = connected.transform.rotation;

                limb.Joint.connectedBody = connectedBody;
                limb.Joint.autoConfigureConnectedAnchor = false;
                limb.Joint.anchor = custom.Anchor;
                limb.Joint.connectedAnchor = custom.ConnectedAnchor;

                limb.PhysicalBehaviour.spriteRenderer.sortingOrder = connected.PhysicalBehaviour.spriteRenderer.sortingOrder +
                    (custom.layerType == LayerType.Under ? -1 : custom.layerType == LayerType.Over ? 1 : 0);
                limb.PhysicalBehaviour.spriteRenderer.sprite = Mod.Dot;
                limb.ConnectedLimbs = new List<LimbBehaviour> { connected };
                limb.SkinMaterialHandler.adjacentLimbs = new List<SkinMaterialHandler> { connected.SkinMaterialHandler }.ToArray();
                limb.NodeBehaviour.Connections = new List<ConnectedNodeBehaviour> { connected.NodeBehaviour }.ToArray();
                connected.ConnectedLimbs = connected.ConnectedLimbs.Append(limb).ToList();
                connected.SkinMaterialHandler.adjacentLimbs = connected.SkinMaterialHandler.adjacentLimbs.Append(limb.SkinMaterialHandler).ToArray();
                connected.NodeBehaviour.Connections = connected.NodeBehaviour.Connections.Append(limb.NodeBehaviour).ToArray();
                limb.RoughClassification = custom.bodyPart;
                var person = Person;
                var limblist = person.Limbs.ToList();
                limblist.Add(limb);
                limb.Person = person;
                person.Limbs = limblist.ToArray();

                var originalRestPose = new List<RagdollPose.LimbPose>(person.LinkedPoses[PoseState.Rest].Angles);
                var originalProtectivePose = new List<RagdollPose.LimbPose>(person.LinkedPoses[PoseState.Protective].Angles);

                var restPoseLimbs = new HashSet<LimbBehaviour>(originalRestPose.Select(lp => lp.Limb));
                var protectivePoseLimbs = new HashSet<LimbBehaviour>(originalProtectivePose.Select(lp => lp.Limb));

                foreach (var limbb in person.Limbs)
                {
                    if (limbb != null && !limbb.PhysicalBehaviour.isDisintegrated && limbb.HasJoint)
                    {
                        if (!restPoseLimbs.Contains(limbb))
                        {
                            originalRestPose.Add(new RagdollPose.LimbPose(
                                limbb,
                                limbb.Joint.jointAngle + (limbb.transform.eulerAngles.z - limbb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)
                            ));
                        }
                    }
                }
                person.LinkedPoses[PoseState.Rest].Angles = originalRestPose;
                person.LinkedPoses[PoseState.Rest].ConstructDictionary();

                foreach (var limbb in person.Limbs)
                {
                    if (limbb != null && !limbb.PhysicalBehaviour.isDisintegrated && limbb.HasJoint)
                    {
                        if (!protectivePoseLimbs.Contains(limbb))
                        {
                            originalProtectivePose.Add(new RagdollPose.LimbPose(
                                limbb,
                                limbb.Joint.jointAngle + (limbb.transform.eulerAngles.z - limbb.Joint.connectedBody.transform.eulerAngles.z) * Mathf.Sign(person.transform.localScale.x)
                            ));
                        }
                    }
                }
                person.LinkedPoses[PoseState.Protective].Angles = originalProtectivePose;
                person.LinkedPoses[PoseState.Protective].ConstructDictionary();

                person.GetComponent<DisintegrationCounterBehaviour>().RegisterPseudoChild(limb.PhysicalBehaviour);
                LimbBehaviourManager.Limbs.Add(limb);
                limb.gameObject.GetOrAddComponent<SpriteMergerAnimatorAdvanced>().Initialize(Mod.Dot, new List<Sprite> { custom.limbSprite, custom.limbSprite }, limb.PhysicalBehaviour.spriteRenderer.material, true, 1f, AnimationType.CircleOut, true);
                foreach (var col in GameObject.Find("WORLD").GetComponentsInChildren<Collider2D>())
                {
                    Physics2D.IgnoreCollision(col, limb.GetComponent<Collider2D>(), true);
                }
            }

            foreach (var limb in Person.gameObject.GetComponentsInChildren<Collider2D>())
                foreach (var limb2 in Person.gameObject.GetComponentsInChildren<Collider2D>())
                    Physics2D.IgnoreCollision(limb, limb2, true);

            Timtam.MakeCustomSkinAnimated(Person, Lizard, false, true, 2f, AnimationType.CircleOut, true, Lizard);
        }

        protected override void OnTransformBack()
        {
            foreach (var limb in Person.Limbs)
            {
                if (limb.TryGetComponent<Grabber>(out var grab))
                {
                    if (grab.joint != null)
                        grab.Detach();
                    Destroy(grab);
                }
            }

            foreach (var limb in createdLimbs)
            {
                foreach (var connected in limb.ConnectedLimbs)
                {
                    connected.ConnectedLimbs.Remove(limb);
                    connected.SkinMaterialHandler.adjacentLimbs = connected.SkinMaterialHandler.adjacentLimbs.Where(x => x != limb.SkinMaterialHandler).ToArray();
                    connected.NodeBehaviour.Connections = connected.NodeBehaviour.Connections.Where(x => x.GetComponent<LimbBehaviour>() != limb).ToArray();
                    connected.CirculationBehaviour.PushesTo = connected.CirculationBehaviour.PushesTo.Where(x => x.Limb != limb).ToArray();
                }
                limb.Person.Limbs = limb.Person.Limbs.Where(x => x != limb).ToArray();
                LimbBehaviourManager.Limbs.Remove(limb);
                limb.gameObject.GetOrAddComponent<SpriteMergerAnimatorAdvanced>().Initialize(limb.PhysicalBehaviour.spriteRenderer.sprite, new List<Sprite> { Mod.Dot, Mod.Dot }, limb.PhysicalBehaviour.spriteRenderer.material, true, 2, AnimationType.CircleIn, true);
                limb.gameObject.GetOrAddComponent<SpriteMergerAnimatorAdvanced>().OnAnimationComplete = new UnityEvent();
                limb.gameObject.GetOrAddComponent<SpriteMergerAnimatorAdvanced>().OnAnimationComplete.AddListener(() => Destroy(limb.gameObject));
            }
            createdLimbs.Clear();

            Timtam.MakeCustomSkinAnimated(Person, Sprites, false, true, 2, AnimationType.CircleIn, true, Sprites);

            if (!hadHealing)
                Person.GetComponent<SpeedHealing>().DisablePower();

            if (!hadStrength)
                Person.GetComponent<SuperMass>().DisablePower();
        }

        protected override string GetTransformationName() => "Monster Lizard";
        protected override string GetTransformationDescription() => "An extremely powerful lizard varient! \n<color=\"yellow\">Activate head with custom activation key (typically H) to transform the user";

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Person.PainLevel = 0;
            foreach (var limb in Person.Limbs)
            {
                limb.ImpactPainMultiplier = 0;
            }
        }

        public void Update()
        {
            Person.PainLevel = 0.0f;
            Person.ShockLevel = 0.0f;
        }

        public void OnDestroy()
        {
            foreach (var limb in createdLimbs)
            {
                LimbBehaviourManager.Limbs.Remove(limb);
            }
        }
    }
   
    public enum LayerType
    {
        Over,
        Under,
        Same
    }

    public class CustomLimb : MonoBehaviour
    {
        public Sprite limbSprite;

        public string limbName;

        public Vector2 Anchor = new Vector2();

        public Vector2 ConnectedAnchor = new Vector2();

        public string AttachedLimb;

        public LayerType layerType = LayerType.Same;

        public LimbBehaviour.BodyPart bodyPart = LimbBehaviour.BodyPart.Torso;

        public CustomLimb(Sprite sprite, string name, Vector2 anchor, Vector2 connectedAnchor, LimbBehaviour.BodyPart part, string attachedLimb, LayerType type = LayerType.Same)
        {
            limbSprite = sprite;
            limbName = name;
            Anchor = anchor;
            AttachedLimb = attachedLimb;
            ConnectedAnchor = connectedAnchor;
            bodyPart = part;
            layerType = type;
        }
    }

    public class BreakableGlass : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.relativeVelocity.magnitude < UnityEngine.Random.Range(5, 10))
                return;

            if (col.gameObject.TryGetComponent<BloodContainer>(out var cont) && TryGetComponent<BloodContainer>(out var broken))
            {
                if (transform.root.TryGetComponent<VenomSkin>(out var van) && !cont.transform.root.gameObject.GetComponent<VenomSkin>())
                {
                    var skin = cont.transform.root.gameObject.AddComponent<VenomSkin>().carnage = van.carnage;
                    cont.transform.root.gameObject.GetComponent<VenomSkin>().selectedSkin = van.selectedSkin;
                    cont.transform.root.gameObject.GetComponent<VenomSkin>().SelectedSkin = van.SelectedSkin;
                }

                broken.TransferTo(broken.TotalLiquidAmount, cont);
            }else if(TryGetComponent<BloodContainer>(out var broke2n))
            {
                if (broke2n.LiquidDistribution.ContainsKey(Liquid.GetLiquid("VENOMLIQUID")))
                {
                    var venom = ModAPI.CreatePhysicalObject("VenomSymbiote", Mod.Dot);
                    venom.transform.position = transform.position;
                    var thing = Instantiate(Mod.VenomTenticle, venom.transform);
                    thing.transform.localPosition = Vector3.zero;
                    Destroy(venom.GetComponent<BoxCollider2D>());
                    venom.gameObject.AddComponent<CircleCollider2D>().radius = 0.1f;
                    venom.gameObject.GetComponent<Rigidbody2D>().angularDrag = 1f;
                    venom.gameObject.GetComponent<Rigidbody2D>().velocity = GetComponent<Rigidbody2D>().velocity;
                    venom.gameObject.AddComponent<Symbiote>().SymbioteLiquid = Liquid.GetLiquid("VENOMLIQUID");
                    venom.AddComponent<VenomSkin>().carnage = false;
                }
                else if (broke2n.LiquidDistribution.ContainsKey(Liquid.GetLiquid("CARNAGELIQUID")))
                {
                    var venom = ModAPI.CreatePhysicalObject("CarnageSymbiote",Mod.Dot);
                    venom.transform.position = transform.position;
                    var thing = Instantiate(Mod.CarnageTenticle, venom.transform);
                    thing.transform.localPosition = Vector3.zero;
                    Destroy(venom.GetComponent<BoxCollider2D>());
                    venom.gameObject.AddComponent<CircleCollider2D>().radius = 0.1f;
                    venom.gameObject.GetComponent<Rigidbody2D>().angularDrag = 1f;
                    venom.gameObject.GetComponent<Rigidbody2D>().velocity = GetComponent<Rigidbody2D>().velocity;
                    venom.gameObject.AddComponent<Symbiote>().SymbioteLiquid = Liquid.GetLiquid("CARNAGELIQUID");
                    venom.AddComponent<VenomSkin>().carnage = true;
                }
            }

            var bloog = Instantiate(ModAPI.FindSpawnable("Glass Pane").Prefab.gameObject.GetComponent<DestroyableBehaviour>().DebrisPrefab);
            bloog.transform.position = transform.position;
            bloog.transform.GetChild(1).gameObject.SetActive(false);
            bloog.transform.GetChild(2).gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }

    public class BigSymbiote : MonoBehaviour
    {
        public ParticleSystem symb;
        public Rigidbody2D rb;
        public Type symbioteType;

        public void Update()
        {
            symb.transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        public void FixedUpdate()
        {
            var main = symb.main;
            main.simulationSpeed = rb.velocity.magnitude / 2;
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.GetComponent<BloodContainer>() && col.relativeVelocity.magnitude >= 3 && col.transform.root.TryGetComponent<PersonBehaviour>(out var person) && !col.transform.root.GetComponentInChildren<MonsterTransformationBase>())
            {
                if (col.transform.root.GetComponentInChildren<VenomTransform>())
                    if (col.transform.root.GetComponentInChildren<VenomTransform>().transformed)
                        return;

                if (symbioteType == typeof(MonsterCarnageTransform))
                {
                    MonsterTransformationBase.SetPower<MonsterCarnageTransform>(person, person.Limbs[0], Mod.venomIcon).EnablePower();
                    person.Limbs[0].GetComponent<MonsterCarnageTransform>().TransformTo();
                }
                else
                {
                    MonsterTransformationBase.SetPower<MonsterVenomTransform>(person, person.Limbs[0], Mod.venomIcon).EnablePower();
                    person.Limbs[0].GetComponent<MonsterVenomTransform>().TransformTo();
                }

                Destroy(gameObject);
            }
        }
    }

    public class Symbiote : MonoBehaviour
    {
        public ParticleSystem symb;
        public Rigidbody2D rb;
        public Liquid SymbioteLiquid;
        public PersonBehaviour fromPerson;

        public void Start()
        {
            GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
            GetComponent<PhysicalBehaviour>().PlaySliderSound = false;
            symb = GetComponentInChildren<ParticleSystem>();
            rb = GetComponent<Rigidbody2D>();
            rb.angularDrag = 2;
            rb.drag = 0.5f;
            symb.Play();
        }

        public void Update()
        {
            symb.transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        public void FixedUpdate()
        {
            var main = symb.main;
            main.simulationSpeed = rb.velocity.magnitude / 2;
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.GetComponent<BloodContainer>() && col.relativeVelocity.magnitude >= 3 && col.transform.root.TryGetComponent<PersonBehaviour>(out var person) && !col.gameObject.GetComponent<VenomTransform.VenomLimb>())
            {
                if (person == fromPerson)
                    return;

                col.gameObject.GetComponent<BloodContainer>().AddLiquid(SymbioteLiquid, 1f);

                if (transform.root.TryGetComponent<VenomSkin>(out var van) && !col.transform.root.gameObject.GetComponent<VenomSkin>())
                {
                    var skin = col.transform.root.gameObject.AddComponent<VenomSkin>();
                    skin.carnage = van.carnage;
                    skin.selectedSkin = van.selectedSkin;
                }

                Destroy(gameObject);
            }
            else if (col.gameObject.TryGetComponent<Symbiote>(out var sym))
            {
                if (sym.SymbioteLiquid != SymbioteLiquid || col.rigidbody.velocity.magnitude < 5 && rb.velocity.magnitude > col.rigidbody.velocity.magnitude)
                    return;

                Destroy(sym);

                var big = col.gameObject.AddComponent<BigSymbiote>();
                big.symbioteType = SymbioteLiquid.GetType() == typeof(CarnageLiquid) ? typeof(MonsterCarnageTransform) : typeof(MonsterVenomTransform);

                big.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
                big.GetComponent<PhysicalBehaviour>().PlaySliderSound = false;
                big.symb = big.GetComponentInChildren<ParticleSystem>();
                big.rb = big.GetComponent<Rigidbody2D>();
                big.rb.angularDrag = 2;
                big.rb.drag = 0.5f;
                big.symb.Play();
                big.symb.emissionRate *= 4;
                big.symb.transform.localScale *= 2;
                big.symb.startColor = SymbioteLiquid.GetType() == typeof(CarnageLiquid) ? new Color(big.symb.startColor.r * 2, big.symb.startColor.g * 2, big.symb.startColor.b * 2, big.symb.startColor.a) : new Color(big.symb.startColor.r / 2, big.symb.startColor.g / 2, big.symb.startColor.b / 2, big.symb.startColor.a);
                Destroy(gameObject);
            }
        }

        public IEnumerator EnableCol(Transform host)
        {
            yield return new WaitForSeconds(1);

            GetComponent<Collider2D>().isTrigger = false;

            yield return new WaitForSeconds(3);

            foreach (var col in host.GetComponentsInChildren<Collider2D>())
            {
                Physics2D.IgnoreCollision(col, GetComponent<Collider2D>(), false);
            }

            fromPerson = null;
        }
    }

    public class CosmicBeam : Power, Messages.IUse
    {
        public PersonBehaviour person;

        AudioSource Source;
        bool cooldown;
        bool doingTransition;
        bool Lasering;

        RaycastHit2D hit;
        LineRenderer line;
        GameObject RaycastPoint;
        public float blastRadius = 20f;
        public float maxForce = 5f;
        public float crushRadius = 5f;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<CosmicBeam>();
            power.Name = "Beam Blast";
            power.Description = "A powerful beam of cosmic energy that can blast through enemies and objects.";
            power.icon = icon;

            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }

            power.person = Person;

            return power;
        }

        public override void Start()
        {
            line = gameObject.AddComponent<LineRenderer>();
            line.startColor = new Color(0, 0.28f, 0, 0.102f);
            line.endColor = new Color(0, 0.28f, 0, 0.102f);
            line.startWidth = 0.15f;
            line.endWidth = 0.15f;
            line.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));

            line.material.SetFloat("_GlowIntensity", 0.1f);

            line.material.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            line.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            line.sortingLayerID = gameObject.GetComponent<SpriteRenderer>().sortingLayerID;
            line.positionCount = 2;
            line.enabled = false;
            Source = gameObject.AddComponent<AudioSource>();
            Source.loop = true;
            Source.clip = Mod.Laser;
            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            RaycastPoint = new GameObject("RaycastPoint");
            RaycastPoint.transform.parent = transform;
            RaycastPoint.transform.localPosition = new Vector2(0f, -0.1f);
            RaycastPoint.transform.localRotation = Quaternion.Euler(0, 0, -90);
            base.Start();
        }

        public void Use(ActivationPropagation activation)
        {

            if (!person.Braindead)
            {
                if (!doingTransition && !Lasering && Enabled)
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
                hit = Physics2D.Raycast(RaycastPoint.transform.position, RaycastPoint.transform.right, 200000, LayerMask.GetMask(new string[] { "Objects", "Bounds" }));

            }
            else
            {
                hit = Physics2D.Raycast(RaycastPoint.transform.position, -RaycastPoint.transform.right, 200000, LayerMask.GetMask(new string[] { "Objects", "Bounds" }));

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
                    var effect = ModAPI.CreateParticleEffect("BigZap", hit.point);

                    foreach (var particlesystem in effect.GetComponentsInChildren<ParticleSystem>())
                        particlesystem.startColor = new Color(0, 0.28f, 0, 0.102f);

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


    public class SMLiquid : Liquid
    {
        public const string ID = "SANDMANLIQUID";
        public override string GetDisplayName() => "Sand";

        public SMLiquid()
        {
            Color = new UnityEngine.Color32(244, 233, 164, 255);

        }

        public override void OnEnterContainer(BloodContainer container)
        {

        }

        public override void OnEnterLimb(LimbBehaviour limb)
        {

        }

        public override void OnUpdate(BloodContainer c)
        {
            base.OnUpdate(c);
            if (c is CirculationBehaviour circ)
            {
                var limb = circ.Limb;

                if (limb.SpeciesIdentity == Species.Android)
                    return;

                limb.CirculationBehaviour.HealBleeding();
            }
        }

        public override void OnExitContainer(BloodContainer container)
        {

        }
    }

    public class DestroyAfterTime : MonoBehaviour
    {
        public float time = 1f;
        private void Start()
        {
            Destroy(gameObject, time);
        }
    }

    public class Claws : Power, Mod.ModAPIPlus.IUse2
    {
        public Collider2D triggerCol;

        public bool Slices;
        public bool Untrigger;
        bool SwitchTextures;
        bool OnCooldown;
        public Sprite Claw;
        public Sprite Slice;
        public Sprite Closed;
        FixedJoint2D joint;
        public List<Transform> stabPoints = new List<Transform>();
        bool limb = false;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, Sprite Claws)
        {
            var power = Limb.gameObject.AddComponent<Claws>();
            power.Name = "Claws";
            power.Description = "A pair of sharp claws that can slice through flesh and bone.\n<color=\"yellow\">Use alternate activation key (typically H) on Lower Arm to toggle claws";
            power.icon = icon;
            power.AttemptAddingToList = false;
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }

            var limb = Limb.gameObject.GetComponent<LimbBehaviour>();
            var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

            newCol.size = new Vector2(0.142849f, 0.2273769f);
            newCol.offset = new Vector2(0, -0.3408651f);

            limb.GetComponent<GripBehaviour>().enabled = false;
            var slicer = power;
            slicer.Claw = Claws;
            slicer.Slice = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, Claws, limb.GetComponent<SpriteRenderer>().material);
            slicer.Closed = Timtam.MergeSpritesWithShaderHandling(Claws, limb.GetComponent<SpriteRenderer>().sprite, limb.GetComponent<SpriteRenderer>().material, false, true);
            slicer.triggerCol = newCol;
            slicer.Untrigger = true;
            var stabber1 = new GameObject("StabPoint1");

            stabber1.transform.parent = limb.transform;
            stabber1.transform.localPosition = new Vector2(0, -0.267f);

            var stabber2 = new GameObject("StabPoint2");

            stabber2.transform.parent = limb.transform;
            stabber2.transform.localPosition = new Vector2(0, -0.42f);

            var stabber3 = new GameObject("StabPoint3");

            stabber3.transform.parent = limb.transform;
            stabber3.transform.localPosition = new Vector2(-0.056f, -0.313f);

            var stabber4 = new GameObject("StabPoint4");

            stabber4.transform.parent = limb.transform;
            stabber4.transform.localPosition = new Vector2(0.056f, -0.313f);

            slicer.stabPoints.Add(stabber1.transform);
            slicer.stabPoints.Add(stabber2.transform);
            slicer.stabPoints.Add(stabber3.transform);
            slicer.stabPoints.Add(stabber4.transform);

            return power;
        }

        public override void DisablePower()
        {
            base.DisablePower();
            if (Slices)
            {
                StartCoroutine(PlaySound(Mod.ClawSound));
                if (!Untrigger)
                    triggerCol.isTrigger = false;

                if (SwitchTextures)
                {
                    GetComponent<SpriteRenderer>().sprite = Closed;
                }
                Slices = false;
            }

            if (joint != null)
            {
                Destroy(joint);
            }
        }

        public override void EnablePower()
        {
            base.EnablePower();
        }

        public override void Start()
        {
            if (Slice != null && Closed != null)
            {
                SwitchTextures = true;

                if (Slices)
                {
                    GetComponent<SpriteRenderer>().sprite = Slice;
                    GetComponent<PhysicalBehaviour>().RefreshOutline();
                }
                else
                {
                    GetComponent<SpriteRenderer>().sprite = Closed;
                    GetComponent<PhysicalBehaviour>().RefreshOutline();
                }
            }

            if (this.GetComponent<LimbBehaviour>())
            {
                limb = true;
            }

            if (Slices)
            {
                triggerCol.isTrigger = true;
            }
            else
            {
                triggerCol.isTrigger = false;
            }

            if (Untrigger)
            {
                triggerCol.isTrigger = true;
            }

            base.Start();
        }

        public void Use2()
        {
            if (!Enabled)
                return;

            StartCoroutine(PlaySound(Mod.ClawSound));

            if (Slices)
            {
                if (!Untrigger)
                    triggerCol.isTrigger = false;

                if (SwitchTextures)
                {
                    GetComponent<SpriteRenderer>().sprite = Closed;
                }
                Slices = false;
            }
            else
            {

                triggerCol.isTrigger = true;

                if (SwitchTextures)
                {
                    GetComponent<SpriteRenderer>().sprite = Slice;
                }
                Slices = true;
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX";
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

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.gameObject.GetComponent<LimbBehaviour>() && !OnCooldown && Slices)
            {
                if (limb)
                {
                    if (GetComponent<LimbBehaviour>().Person != col.GetComponent<LimbBehaviour>().Person)
                    {
                        if (col.GetComponent<LimbBehaviour>().IsAndroid == false)
                            ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        else
                            ModAPI.CreateParticleEffect("Zap", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        col.GetComponent<LimbBehaviour>().Damage(20);
                    }
                }
                else
                {
                    if (col.GetComponent<LimbBehaviour>().IsAndroid == false)
                        ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    else
                        ModAPI.CreateParticleEffect("Zap", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    col.GetComponent<LimbBehaviour>().Damage(20);
                }

            }
        }

        void OnTriggerExit2D(Collider2D col)
        {
            if (col.gameObject.GetComponent<LimbBehaviour>() && !OnCooldown && Slices)
            {
                if (limb)
                {
                    if (GetComponent<LimbBehaviour>().Person != col.GetComponent<LimbBehaviour>().Person)
                    {
                        if (col.GetComponent<LimbBehaviour>().IsAndroid == false)
                            ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        else
                            ModAPI.CreateParticleEffect("Zap", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        col.GetComponent<LimbBehaviour>().Damage(20);
                    }
                }
                else
                {
                    if (col.GetComponent<LimbBehaviour>().IsAndroid == false)
                        ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    else
                        ModAPI.CreateParticleEffect("Zap", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    col.GetComponent<LimbBehaviour>().Damage(20);
                }

            }
        }

        void OnTriggerStay2D(Collider2D col)
        {
            if (Slices)
            {
                if (col.GetComponent<LimbBehaviour>() && !OnCooldown)
                {
                    if (limb)
                    {
                        if (GetComponent<LimbBehaviour>().Person != col.GetComponent<LimbBehaviour>().Person)
                        {
                            if (joint == null && col.GetComponent<Rigidbody2D>())
                            {
                                joint = gameObject.AddComponent<FixedJoint2D>();
                                joint.connectedBody = col.GetComponent<Rigidbody2D>();
                                joint.breakForce = 35;
                                joint.breakTorque = 35;
                                joint.enableCollision = true;
                            }
                            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                            GetComponent<Rigidbody2D>().angularVelocity = 0f;

                            if (stabPoints.Count > 0)
                            {
                                foreach (var stabbah in stabPoints)
                                {
                                    col.GetComponent<LimbBehaviour>().SkinMaterialHandler.AddDamagePoint(DamageType.Stab, stabbah.transform.position, 8);
                                    col.GetComponent<LimbBehaviour>().CirculationBehaviour.CreateBleedingParticle(transform.position, Vector2.zero, 0.4f, true);
                                    StartCoroutine(Cooldown());
                                }
                            }
                            else
                            {
                                col.GetComponent<LimbBehaviour>().SkinMaterialHandler.AddDamagePoint(DamageType.Stab, transform.position, 8);
                                col.GetComponent<LimbBehaviour>().CirculationBehaviour.CreateBleedingParticle(transform.position, Vector2.zero, 0.4f, true);
                                StartCoroutine(Cooldown());
                            }

                            if (col.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 25 || gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 25 || gameObject.GetComponent<Rigidbody2D>().angularVelocity >= 50)
                            {
                                if (!col.gameObject.GetComponent<LimbBehaviour>().IsDismembered && col.gameObject.GetComponent<LimbBehaviour>().HasJoint)
                                {
                                    col.gameObject.GetComponent<LimbBehaviour>().Joint.breakTorque = 0.01f;
                                    col.gameObject.GetComponent<Rigidbody2D>().angularVelocity = 90;
                                }
                            }

                            StartCoroutine(Cooldown());
                        }
                    }
                    else
                    {
                        if (joint == null && col.GetComponent<Rigidbody2D>())
                        {
                            joint = gameObject.AddComponent<FixedJoint2D>();
                            joint.connectedBody = col.GetComponent<Rigidbody2D>();
                            joint.breakForce = 35;
                            joint.breakTorque = 35;
                            joint.enableCollision = true;
                        }
                        if (stabPoints.Count > 0)
                        {
                            foreach (var stabbah in stabPoints)
                            {
                                col.GetComponent<LimbBehaviour>().SkinMaterialHandler.AddDamagePoint(DamageType.Stab, stabbah.position, 8);
                                col.GetComponent<LimbBehaviour>().CirculationBehaviour.CreateBleedingParticle(stabbah.position, Vector2.zero, 0.4f, true);
                                StartCoroutine(Cooldown());
                            }
                        }
                        else
                        {
                            col.GetComponent<LimbBehaviour>().SkinMaterialHandler.AddDamagePoint(DamageType.Stab, transform.position, 8);
                            col.GetComponent<LimbBehaviour>().CirculationBehaviour.CreateBleedingParticle(transform.position, Vector2.zero, 0.4f, true);
                            StartCoroutine(Cooldown());
                        }

                        if (col.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 25 || gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 25)
                        {
                            if (!col.gameObject.GetComponent<LimbBehaviour>().IsDismembered && col.gameObject.GetComponent<LimbBehaviour>().HasJoint)
                            {
                                col.gameObject.GetComponent<LimbBehaviour>().Joint.breakTorque = 0.01f;
                                col.gameObject.GetComponent<Rigidbody2D>().angularVelocity = 90;
                            }
                        }
                        StartCoroutine(Cooldown());
                    }
                }
                else if (!OnCooldown)
                {
                    if (joint == null && col.GetComponent<Rigidbody2D>())
                    {
                        if (col.GetComponent<Rigidbody2D>().freezeRotation)
                        {
                            joint = gameObject.AddComponent<FixedJoint2D>();
                            joint.connectedBody = col.GetComponent<Rigidbody2D>();
                            joint.breakForce = 35;
                            joint.breakTorque = 35;
                            joint.enableCollision = true;
                        }
                    }
                    GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                    GetComponent<Rigidbody2D>().angularVelocity = 0f;
                }
            }
        }

        public IEnumerator Cooldown()
        {
            OnCooldown = true;
            yield return new WaitForSeconds(0.15f);
            OnCooldown = false;
        }


    }

    public class Sandman : Power
    {
        public List<Sprite> sandsprites = Mod.SandmanSkin;
        public List<Sprite> original = Mod.SandmanOGSkin;
        public static GameObject sand;

        public static Sandman SetPower(PersonBehaviour Person, Sprite icon)
        {
            var power = Person.gameObject.AddComponent<Sandman>();
            power.Name = "Sand morph";
            power.Description = "Allows the user to morph their body with sand, allowing them to exponentially increase their strength while gaining size.";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Internal;

            foreach (var limb in Person.Limbs)
            {
                var san = limb.gameObject.AddComponent<Sandlimb>();
                san.man = power;
                san.SandPFX = Instantiate(sand).GetComponent<ParticleSystem>();
                san.SandPFX.transform.SetParent(limb.transform);
                san.SandPFX.transform.localPosition = Vector3.zero;
                san.SandPFX.transform.localScale = Vector3.one * 0.25f;
                san.SandPFX.transform.localRotation = Quaternion.identity;

                if (limb.Joint)
                    limb.Joint.autoConfigureConnectedAnchor = false;
            }
            return power;
        }

        public class Sandlimb : MonoBehaviour
        {
            public Sandman man;
            public ParticleSystem SandPFX;
            public float sandScale = 0f;
            public float baseMass;
            public bool changeSprite = true;
            PhysicalBehaviour phys;
            LimbBehaviour limb;

            public void Start()
            {
                baseMass = GetComponent<Rigidbody2D>().mass;
                phys = GetComponent<PhysicalBehaviour>();
                limb = GetComponent<LimbBehaviour>();
                limb.Person.SetBloodColour(244, 233, 164);
                limb.Person.SetRottenColour(244, 233, 164);
                limb.Person.SetBruiseColor(244, 233, 164);
                limb.Person.SetSecondBruiseColor(244, 233, 164);
                limb.Person.SetThirdBruiseColor(244, 233, 164);
                limb.ImmuneToDamage = true;
                limb.BloodLiquidType = SMLiquid.ID;
                limb.CirculationBehaviour.ClearLiquid();
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid(SMLiquid.ID), 1f);
                PhysicalProperties sand = Instantiate(ModAPI.FindPhysicalProperties("Rock"));
                limb.PhysicalBehaviour.Properties = sand;
                limb.CirculationBehaviour.ImmuneToDamage = true;
                limb.BloodDecal = Instantiate(limb.BloodDecal);
                limb.BloodDecal.name = "Sandman Blood Decal";
                limb.BloodDecal.Sprites = Mod.SandBlood;
            }

            private void CollectAllPushesTo(CirculationBehaviour root, HashSet<CirculationBehaviour> visited)
            {
                if (root == null || visited.Contains(root))
                    return;

                visited.Add(root);

                foreach (var child in root.PushesTo)
                {
                    CollectAllPushesTo(child, visited);
                }
            }

            public void FixedUpdate()
            {
                if (limb.Broken)
                    limb.HealBone();

                if (phys.IsBeingUsedContinuously() && man.Enabled)
                {
                    if (!SandPFX.isPlaying)
                        SandPFX.Play();

                    StartCoroutine(DelayedSandEffect(limb, man));
                }
                else
                {
                    SandPFX.Stop();
                }
            }

            private IEnumerator DelayedSandEffect(LimbBehaviour limb, Sandman man)
            {
                yield return new WaitForSeconds(1f);

                var allPushesTo = new HashSet<CirculationBehaviour>();
                foreach (var circ in limb.CirculationBehaviour.PushesTo)
                {
                    CollectAllPushesTo(circ, allPushesTo);
                }
                allPushesTo.Add(limb.CirculationBehaviour);

                foreach (var circ in allPushesTo)
                {
                    foreach (var sprite in man.sandsprites)
                        if (circ.gameObject.name.Contains(sprite.name) && changeSprite)
                            circ.gameObject.GetComponent<SpriteRenderer>().sprite = sprite;

                    circ.transform.localScale += new Vector3(0.01f, 0.01f, 0);
                    circ.GetComponent<Sandlimb>().sandScale = circ.transform.localScale.x - 1;
                }
            }

            public void OnCollisionEnter2D(Collision2D collision)
            {
                if (collision.relativeVelocity.magnitude > 4 && sandScale > 0)
                {
                    var sandimp = Instantiate(Mod.SandImpact);
                    sandimp.transform.SetPositionAndRotation(collision.contacts[0].point, Quaternion.identity);
                    sandimp.transform.localScale = Vector3.one * 0.3f;
                    sandimp.AddComponent<DestroyAfterTime>().time = 2f;
                    sandimp.GetComponent<ParticleSystem>().Play();

                    sandScale -= (collision.relativeVelocity.magnitude * 0.05f);

                    if (sandScale < 0)
                        sandScale = 0;
                    foreach (var sprite in man.original)
                        if (gameObject.name.Contains(sprite.name) && sandScale < 0.01f)
                            limb.SkinMaterialHandler.renderer.sprite = sprite;

                    transform.localScale = new Vector3(1 + sandScale, 1 + sandScale, 0);

                    float impactStrength = collision.relativeVelocity.magnitude * 2 + sandScale * 10;

                    Vector2 relativeVelocity = collision.relativeVelocity;

                    if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 3)
                    {
                        Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - collision.rigidbody.position).normalized;

                        float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                        if (dotProduct > 0)
                        {
                            collision.gameObject.GetComponent<Rigidbody2D>().velocity += -relativeVelocity.normalized * impactStrength;
                            CameraShakeBehaviour.main.Shake(sandScale * 10, base.transform.position);
                        }

                    }
                }
            }
        }
    }

    public class Lizard : Power, Mod.ModAPIPlus.IUse2
    {
        bool transformed = false;
        bool transforming = false;
        public List<Sprite> OGSkin = new List<Sprite>();
        private const float LerpDuration = 3f;
        private const float LizardScale = 1.15f;
        private const float NormalScale = 1f;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Lizard>();
            power.Name = "Lizard";
            power.Description = "Allows the user to transform into a lizard";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;
            power.OGSkin = new List<Sprite>();
            foreach (var limb in Person.Limbs)
            {
                Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                clonedSprite.name = limb.name;
                power.OGSkin.Add(clonedSprite);

                if (limb.Joint)
                    limb.Joint.autoConfigureConnectedAnchor = false;

                Destroy(limb.Collider);
                limb.Collider = limb.gameObject.AddComponent<PolygonCollider2D>();

                foreach (var limb2 in Person.Limbs)
                {
                    Physics2D.IgnoreCollision(limb.Collider, limb2.Collider, true);
                }


                Timtam.CreateCollider(limb.SkinMaterialHandler.renderer);

                if (limb.name.Contains("LowerArm"))
                {
                    LizardClaws.SetPower(Person, limb, null, Mod.Claw);
                }
            }

            return power;
        }

        public void Use2()
        {
            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                if (limb.GetComponent<SpriteMergerAnimator>())
                    return;
            if (transforming || !Enabled)
                return;

            if (GetComponent<LimbBehaviour>().Person.IsAlive() && transformed != true)
            {
                transformed = true;
                OGSkin = new List<Sprite>();
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                    clonedSprite.name = limb.name;
                    OGSkin.Add(clonedSprite);
                }

                Timtam.MakeCustomSkinAnimated(GetComponent<LimbBehaviour>().Person, Mod.lizardSkin, false, true, 2, AnimationType.CircleOut, true, Mod.lizardSkin);
                GetComponent<LimbBehaviour>().Person.GetComponent<SpeedHealing>().EnablePower();
                GetComponent<LimbBehaviour>().Person.GetComponent<SuperMass>().EnablePower();
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                    if (limb.name.Contains("LowerArm"))
                    {
                        if (limb.name.Contains("Front"))
                            limb.Collider.enabled = true;
                        limb.GetComponent<LizardClaws>().EnablePower();
                    }

                PersonBehaviour person = GetComponent<LimbBehaviour>().Person;
                float targetScale = transformed ? LizardScale : NormalScale;
                person.StartCoroutine(LerpAllLimbScales(person, targetScale, LerpDuration));
            }
            else if (GetComponent<LimbBehaviour>().Person.IsAlive() && transformed == true)
            {
                transformed = false;
                transforming = true;
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                    if (limb.name.Contains("LowerArm"))
                    {
                        if (limb.name.Contains("Front"))
                            limb.Collider.enabled = false;
                        limb.GetComponent<LizardClaws>().DisablePower();
                    }

                GetComponent<LimbBehaviour>().Person.GetComponent<SpeedHealing>().DisablePower();
                GetComponent<LimbBehaviour>().Person.GetComponent<SuperMass>().DisablePower();
                Timtam.MakeCustomSkinAnimated(GetComponent<LimbBehaviour>().Person, OGSkin, false, true);

                PersonBehaviour person = GetComponent<LimbBehaviour>().Person;
                float targetScale = transformed ? LizardScale : NormalScale;
                person.StartCoroutine(LerpAllLimbScales(person, targetScale, LerpDuration));
            }
        }

        private IEnumerator LerpAllLimbScales(PersonBehaviour person, float targetScale, float duration)
        {
            var limbs = person.Limbs;
            Vector3[] startScales = new Vector3[limbs.ToList().Count];
            Vector3 targetVec = new Vector3(targetScale, targetScale, 1f);
            for (int i = 0; i < limbs.ToList().Count; i++)
            {
                startScales[i] = limbs[i].transform.localScale;
            }
            float elapsed = 0f;
            while (elapsed < duration)
            {
                float t = elapsed / duration;
                for (int i = 0; i < limbs.ToList().Count; i++)
                {
                    limbs[i].transform.localScale = Vector3.Lerp(startScales[i], targetVec, t);
                }
                elapsed += Time.deltaTime;
                yield return null;
            }
            for (int i = 0; i < limbs.ToList().Count; i++)
            {
                limbs[i].transform.localScale = targetVec;
            }
            transforming = false;

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                Timtam.CreateCollider(limb.SkinMaterialHandler.renderer);
            }
        }
    }

    public class LizardClaws : Power, Mod.ModAPIPlus.IUse2
    {
        public Collider2D triggerCol;

        public bool Slices;
        public bool Untrigger;
        bool SwitchTextures;
        bool OnCooldown;
        public Sprite Claw;
        public Sprite Slice;
        public Sprite Closed;
        FixedJoint2D joint;
        public List<Transform> stabPoints = new List<Transform>();
        bool limb = false;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, Sprite Claws)
        {
            var power = Limb.gameObject.AddComponent<LizardClaws>();
            power.Name = "Claws";
            power.Description = "A pair of sharp claws that can slice through flesh and bone.\n<color=\"yellow\">Use alternate activation key (typically H) on Lower Arm to toggle claws";
            power.icon = icon;
            power.AttemptAddingToList = false;
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }

            var limb = Limb.gameObject.GetComponent<LimbBehaviour>();
            var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

            newCol.size = new Vector2(0.142849f, 0.2273769f);
            newCol.offset = new Vector2(0, -0.3408651f);

            limb.GetComponent<GripBehaviour>().enabled = false;
            var slicer = power;
            slicer.Claw = Claws;
            slicer.Slice = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, Claws, limb.GetComponent<SpriteRenderer>().material);
            slicer.Closed = Timtam.MergeSpritesWithShaderHandling(Claws, limb.GetComponent<SpriteRenderer>().sprite, limb.GetComponent<SpriteRenderer>().material, false, true);
            slicer.triggerCol = newCol;
            slicer.Untrigger = true;
            var stabber1 = new GameObject("StabPoint1");

            stabber1.transform.parent = limb.transform;
            stabber1.transform.localPosition = new Vector2(0, -0.267f);

            var stabber2 = new GameObject("StabPoint2");

            stabber2.transform.parent = limb.transform;
            stabber2.transform.localPosition = new Vector2(0, -0.42f);

            var stabber3 = new GameObject("StabPoint3");

            stabber3.transform.parent = limb.transform;
            stabber3.transform.localPosition = new Vector2(-0.056f, -0.313f);

            var stabber4 = new GameObject("StabPoint4");

            stabber4.transform.parent = limb.transform;
            stabber4.transform.localPosition = new Vector2(0.056f, -0.313f);

            slicer.stabPoints.Add(stabber1.transform);
            slicer.stabPoints.Add(stabber2.transform);
            slicer.stabPoints.Add(stabber3.transform);
            slicer.stabPoints.Add(stabber4.transform);

            return power;
        }

        public override void DisablePower()
        {
            base.DisablePower();
            if (Slices)
            {
                StartCoroutine(PlaySound(Mod.ClawSound));
                if (!Untrigger)
                    triggerCol.isTrigger = false;

                if (SwitchTextures)
                {
                    GetComponent<SpriteRenderer>().sprite = Closed;
                }
                Slices = false;
            }

            if (joint != null)
            {
                Destroy(joint);
            }
        }

        public override void EnablePower()
        {
            base.EnablePower();
        }

        public override void Start()
        {
            if (Slice != null && Closed != null)
            {
                SwitchTextures = true;

                if (Slices)
                {
                    GetComponent<SpriteRenderer>().sprite = Slice;
                    GetComponent<PhysicalBehaviour>().RefreshOutline();
                }
                else
                {
                    GetComponent<SpriteRenderer>().sprite = Closed;
                    GetComponent<PhysicalBehaviour>().RefreshOutline();
                }
            }

            if (this.GetComponent<LimbBehaviour>())
            {
                limb = true;
            }

            if (Slices)
            {
                triggerCol.isTrigger = true;
            }
            else
            {
                triggerCol.isTrigger = false;
            }

            if (Untrigger)
            {
                triggerCol.isTrigger = true;
            }

            base.Start();
        }

        public void Use2()
        {
            if (!Enabled)
                return;

            StartCoroutine(PlaySound(Mod.ClawSound));

            if (Slices)
            {
                if (!Untrigger)
                    triggerCol.isTrigger = false;

                if (SwitchTextures)
                {
                    GetComponent<SpriteRenderer>().sprite = Closed;
                }
                Slices = false;
            }
            else
            {

                triggerCol.isTrigger = true;
                Closed = Timtam.MergeSpritesWithShaderHandling(Claw, GetComponent<SpriteRenderer>().sprite, GetComponent<SpriteRenderer>().material, false, true);
                if (SwitchTextures)
                {
                    GetComponent<SpriteRenderer>().sprite = Slice;
                }
                Slices = true;
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX";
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

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.gameObject.GetComponent<LimbBehaviour>() && !OnCooldown && Slices)
            {
                if (limb)
                {
                    if (GetComponent<LimbBehaviour>().Person != col.GetComponent<LimbBehaviour>().Person)
                    {
                        if (col.GetComponent<LimbBehaviour>().IsAndroid == false)
                            ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        else
                            ModAPI.CreateParticleEffect("Zap", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        col.GetComponent<LimbBehaviour>().Damage(20);
                    }
                }
                else
                {
                    if (col.GetComponent<LimbBehaviour>().IsAndroid == false)
                        ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    else
                        ModAPI.CreateParticleEffect("Zap", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    col.GetComponent<LimbBehaviour>().Damage(20);
                }

            }
        }

        void OnTriggerExit2D(Collider2D col)
        {
            if (col.gameObject.GetComponent<LimbBehaviour>() && !OnCooldown && Slices)
            {
                if (limb)
                {
                    if (GetComponent<LimbBehaviour>().Person != col.GetComponent<LimbBehaviour>().Person)
                    {
                        if (col.GetComponent<LimbBehaviour>().IsAndroid == false)
                            ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        else
                            ModAPI.CreateParticleEffect("Zap", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        col.GetComponent<LimbBehaviour>().Damage(20);
                    }
                }
                else
                {
                    if (col.GetComponent<LimbBehaviour>().IsAndroid == false)
                        ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    else
                        ModAPI.CreateParticleEffect("Zap", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    col.GetComponent<LimbBehaviour>().Damage(20);
                }

            }
        }

        void OnTriggerStay2D(Collider2D col)
        {
            if (Slices)
            {
                if (col.GetComponent<LimbBehaviour>() && !OnCooldown)
                {
                    if (limb)
                    {
                        if (GetComponent<LimbBehaviour>().Person != col.GetComponent<LimbBehaviour>().Person)
                        {
                            if (joint == null && col.GetComponent<Rigidbody2D>())
                            {
                                joint = gameObject.AddComponent<FixedJoint2D>();
                                joint.connectedBody = col.GetComponent<Rigidbody2D>();
                                joint.breakForce = 35;
                                joint.breakTorque = 35;
                                joint.enableCollision = true;
                            }
                            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                            GetComponent<Rigidbody2D>().angularVelocity = 0f;

                            if (stabPoints.Count > 0)
                            {
                                foreach (var stabbah in stabPoints)
                                {
                                    col.GetComponent<LimbBehaviour>().SkinMaterialHandler.AddDamagePoint(DamageType.Stab, stabbah.transform.position, 8);
                                    col.GetComponent<LimbBehaviour>().CirculationBehaviour.CreateBleedingParticle(transform.position, Vector2.zero, 0.4f, true);
                                    StartCoroutine(Cooldown());
                                }
                            }
                            else
                            {
                                col.GetComponent<LimbBehaviour>().SkinMaterialHandler.AddDamagePoint(DamageType.Stab, transform.position, 8);
                                col.GetComponent<LimbBehaviour>().CirculationBehaviour.CreateBleedingParticle(transform.position, Vector2.zero, 0.4f, true);
                                StartCoroutine(Cooldown());
                            }

                            if (col.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 25 || gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 25 || gameObject.GetComponent<Rigidbody2D>().angularVelocity >= 50)
                            {
                                if (!col.gameObject.GetComponent<LimbBehaviour>().IsDismembered && col.gameObject.GetComponent<LimbBehaviour>().HasJoint)
                                {
                                    col.gameObject.GetComponent<LimbBehaviour>().Joint.breakTorque = 0.01f;
                                    col.gameObject.GetComponent<Rigidbody2D>().angularVelocity = 90;
                                }
                            }

                            StartCoroutine(Cooldown());
                        }
                    }
                    else
                    {
                        if (joint == null && col.GetComponent<Rigidbody2D>())
                        {
                            joint = gameObject.AddComponent<FixedJoint2D>();
                            joint.connectedBody = col.GetComponent<Rigidbody2D>();
                            joint.breakForce = 35;
                            joint.breakTorque = 35;
                            joint.enableCollision = true;
                        }
                        if (stabPoints.Count > 0)
                        {
                            foreach (var stabbah in stabPoints)
                            {
                                col.GetComponent<LimbBehaviour>().SkinMaterialHandler.AddDamagePoint(DamageType.Stab, stabbah.position, 8);
                                col.GetComponent<LimbBehaviour>().CirculationBehaviour.CreateBleedingParticle(stabbah.position, Vector2.zero, 0.4f, true);
                                StartCoroutine(Cooldown());
                            }
                        }
                        else
                        {
                            col.GetComponent<LimbBehaviour>().SkinMaterialHandler.AddDamagePoint(DamageType.Stab, transform.position, 8);
                            col.GetComponent<LimbBehaviour>().CirculationBehaviour.CreateBleedingParticle(transform.position, Vector2.zero, 0.4f, true);
                            StartCoroutine(Cooldown());
                        }

                        if (col.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 25 || gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 25)
                        {
                            if (!col.gameObject.GetComponent<LimbBehaviour>().IsDismembered && col.gameObject.GetComponent<LimbBehaviour>().HasJoint)
                            {
                                col.gameObject.GetComponent<LimbBehaviour>().Joint.breakTorque = 0.01f;
                                col.gameObject.GetComponent<Rigidbody2D>().angularVelocity = 90;
                            }
                        }
                        StartCoroutine(Cooldown());
                    }
                }
                else if (!OnCooldown)
                {
                    if (joint == null && col.GetComponent<Rigidbody2D>())
                    {
                        if (col.GetComponent<Rigidbody2D>().freezeRotation)
                        {
                            joint = gameObject.AddComponent<FixedJoint2D>();
                            joint.connectedBody = col.GetComponent<Rigidbody2D>();
                            joint.breakForce = 35;
                            joint.breakTorque = 35;
                            joint.enableCollision = true;
                        }
                    }
                    GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                    GetComponent<Rigidbody2D>().angularVelocity = 0f;
                }
            }
        }

        public IEnumerator Cooldown()
        {
            OnCooldown = true;
            yield return new WaitForSeconds(0.15f);
            OnCooldown = false;
        }


    }

    public class Phase : Power, Messages.IUse
    {
        public bool Vibrating = false;
        public PersonBehaviour person;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<Phase>();
            power.person = Person;
            power.Name = "Invisibility";
            power.Description = "Allows the user to become invisible\n<color=\"yellow\">Disabling the power will revert the user back to their original form, but they can also be reverted by activating the head again";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;
            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled == false)
            {
                return;
            }

            Vibrating = !Vibrating;
            foreach (var limb in person.Limbs)
            {
                limb.GetComponent<SpriteRenderer>().color = Vibrating ? new Color(1, 1, 1, 0.1f) : Color.white;
            }
        }
    }

    public class Transformation : Power, Messages.IUse
    {
        bool transformed = false;
        bool transforming = false;
        public PersonBehaviour LastHit;
        public List<Sprite> OGSkin = new List<Sprite>();

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Transformation>();
            power.Name = "Transformation";
            power.Description = "Allows the user to transform into the last person they last touched\n<color=\"yellow\">Disabling the power will revert the user back to their original form, but they can also be reverted by activating the head again.";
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
            if (transforming || !Enabled)
                return;

            if (GetComponent<LimbBehaviour>().Person.IsAlive() && LastHit != null && transformed != true)
            {
                OGSkin = new List<Sprite>();
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                    clonedSprite.name = limb.name;
                    OGSkin.Add(clonedSprite);
                }
                transformed = true;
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
            }
            else if (GetComponent<LimbBehaviour>().Person.IsAlive() && transformed == true)
            {
                transformed = false;
                transforming = true;
                Timtam.MakeCustomSkinAnimated(GetComponent<LimbBehaviour>().Person, OGSkin, false, true);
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
        }

        public class ILikeToTouchPeople : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D col)
            {
                if (col.gameObject.TryGetComponent<LimbBehaviour>(out var person))
                {
                    GetComponent<LimbBehaviour>().Person.Limbs[0].GetComponent<Transformation>().LastHit = person.Person;
                }
            }
        }
    }

    public class WallClimbing : Power
    {
        public bool Climbing = false;

        public static Power SetPower(PersonBehaviour Person, Sprite icon)
        {
            var power = Person.gameObject.AddComponent<WallClimbing>();
            power.Name = "Wall Climbing";
            power.Description = "Allows the user to climb walls and ceilings by attaching to them with their hands and feet\n<color=\"yellow\">Toggle by pressing the custom activator key (typically H) on Lower Legs/ Feet \nDisabling the power will detach the user from the wall or ceiling, but they can also be removed with slight force";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Internal;

            foreach (var limb in Person.Limbs)
            {
                if (limb.name.Contains("LowerArm"))
                    limb.gameObject.AddComponent<WallClimbLimb>();

                if (limb.name.Contains("Foot"))
                {
                    limb.gameObject.AddComponent<WallClimbLimb>();
                    limb.gameObject.AddComponent<WallClimbActivator>();
                }
                    
            }

            return power;
        }

        public override void DisablePower()
        {
            base.DisablePower();
            foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
            {
                if (limb.GetComponent<WallClimbLimb>())
                {
                    Destroy(limb.GetComponent<WallClimbLimb>().HingeJoint);
                }
            }
        }

        public class WallClimbLimb : MonoBehaviour
        {
            public HingeJoint2D HingeJoint;

            public void OnCollisionEnter2D(Collision2D col)
            {
                if (!HingeJoint && col.relativeVelocity.magnitude > 2 && !col.gameObject.GetComponent<LimbBehaviour>() && transform.root.GetComponent<WallClimbing>().Enabled && transform.root.GetComponent<WallClimbing>().Climbing)
                {
                    HingeJoint = gameObject.AddComponent<HingeJoint2D>();
                    HingeJoint.connectedBody = col.rigidbody;
                    HingeJoint.anchor = Vector2.zero;
                    HingeJoint.connectedAnchor = Vector2.zero;
                    HingeJoint.autoConfigureConnectedAnchor = false;
                    HingeJoint.useLimits = false;
                    HingeJoint.breakForce = Settings.main.Get<int>("WallClimbForce");
                }
            }
        }

        public class WallClimbActivator : MonoBehaviour, Mod.ModAPIPlus.IUse2
        {
            public void Use2()
            {
                transform.root.GetComponent<WallClimbing>().Climbing = !transform.root.GetComponent<WallClimbing>().Climbing;

                if (!transform.root.GetComponent<WallClimbing>().Enabled)
                    return;

                var text = new GameObject("ClimbText");
                var sr = text.AddComponent<SpriteRenderer>();
                sr.sortingLayerName = "Top";
                sr.sortingOrder = 1000;
                text.transform.position = transform.position;
                text.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                text.AddComponent<FakeNotifDissapearer>();
                if (transform.root.GetComponent<WallClimbing>().Climbing)
                    sr.sprite = Mod.On;
                else
                    sr.sprite = Mod.Off;
            }
        }
    }

    public class ThunderBolt : Power
    {
        Sprite HandSprite;
        GameObject ZapThing;
        float Charge;
        public PhysicalBehaviour PhysicalBehaviour;
        public ParticleSystem ChargeUpParticleSystem;
        private Vector3 lastPosition;
        private AudioSource Sound;
        public Color LightningColor = Color.yellow;

        public void OnDisable()
        {
            ZapThing.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
            ChargeUpParticleSystem.Stop();
            Sound.Stop();
        }

        public override void DisablePower()
        {
            ZapThing.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
            ChargeUpParticleSystem.Stop();
            Sound.Stop();
            base.DisablePower();
        }

        public static Power SetPower(PersonBehaviour person, LimbBehaviour TargetLimb, Color lightningColor, Sprite icon)
        {
            var bolt2 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.FindChild("bolts").gameObject);
            bolt2.transform.parent = TargetLimb.transform;
            bolt2.name = "notbolt";
            bolt2.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = (Color)lightningColor;
            bolt2.transform.GetChild(1).gameObject.GetComponent<ParticleSystem>().startColor = (Color)lightningColor;
            var boltmain2 = bolt2.GetComponent<ParticleSystem>().main;
            boltmain2.startColor = (Color)lightningColor;
            bolt2.transform.localPosition = Vector2.zero;
            bolt2.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            var power = TargetLimb.gameObject.AddComponent<ThunderBolt>();
            power.LightningColor = lightningColor;
            power.ChargeUpParticleSystem = bolt2.GetComponent<ParticleSystem>();
            power.icon = icon;
            power.Name = "Electric Orb";
            power.Description = "Allows the user to shoot an orb of lightning out of their lower arm\n<color=\"yellow\">The power of the orb depends on how long the activation key is held\nThe arm will glow when it has reached it's full power";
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

        public override void Start()
        {
            PhysicalBehaviour = GetComponent<PhysicalBehaviour>();
            HandSprite = GetComponent<SpriteRenderer>().sprite;

            Sound = gameObject.AddComponent<AudioSource>();
            Sound.GetComponent<AudioSource>().playOnAwake = false;
            Sound.GetComponent<AudioSource>().clip = Mod.Electricity;
            Sound.GetComponent<AudioSource>().spatialBlend = 1;
            Sound.GetComponent<AudioSource>().volume = 1f;
            if (!gameObject.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            }
            ZapThing = new GameObject("ZapCharge");
            ZapThing.transform.parent = transform;
            ZapThing.transform.localPosition = Vector3.zero;
            ZapThing.transform.localRotation = Quaternion.identity;
            ZapThing.transform.localScale = Vector3.one * 1.03f;
            ZapThing.AddComponent<SpriteRenderer>().sprite = HandSprite;
            ZapThing.GetComponent<SpriteRenderer>().sortingLayerName = GetComponent<SpriteRenderer>().sortingLayerName;
            ZapThing.GetComponent<SpriteRenderer>().sortingOrder = GetComponent<SpriteRenderer>().sortingOrder - 1;
            ZapThing.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
            ZapThing.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);

            lastPosition = transform.position;
            base.Start();
        }

        private void Update()
        {
            if (Enabled == false)
            {
                return;
            }

            if (PhysicalBehaviour.StartedBeingUsedContinuously())
            {
                Sound.loop = false;
                Sound.PlayOneShot(Mod.Electricity);
                ChargeUpParticleSystem.Play();
                ChargeUpParticleSystem.transform.localScale = Vector3.zero;
                ZapThing.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
            }

            if (PhysicalBehaviour.IsBeingUsedContinuously())
            {
                float distanceMoved = Vector3.Distance(transform.position, lastPosition);
                Charge += (Time.deltaTime / 10) + distanceMoved * 0.1f;
                if (!ChargeUpParticleSystem.isPlaying)
                {
                    ChargeUpParticleSystem.Play();
                }
                float num = Time.smoothDeltaTime / 3;

                if (Charge >= 0.9f)
                {
                    ZapThing.GetComponent<SpriteRenderer>().material.SetFloat("_GlowIntensity", 4);
                    ZapThing.GetComponent<SpriteRenderer>().color = LightningColor;
                    ChargeUpParticleSystem.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                }
                else
                {
                    ChargeUpParticleSystem.transform.localScale += (new Vector3(num, num, num) / 3);
                }



                lastPosition = transform.position;
            }

            if (PhysicalBehaviour.StoppedBeingUsedContinuously())
            {
                ChargeUpParticleSystem.transform.localScale = Vector3.zero;
                ChargeUpParticleSystem.Stop();
                Sound.Stop();
                StartCoroutine(PlaySound(Mod.Thunder));
                if (Charge >= 0.9f)
                {
                    ShootFullPower();
                }
                else if (Charge >= 0f)
                {
                    ShootLowPower(Charge * 100);
                }

                Charge = 0f;
                ZapThing.GetComponent<SpriteRenderer>().material.SetFloat("_GlowIntensity", 0);
                ZapThing.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
            }
            Charge = Mathf.Clamp01(Charge);
        }

        public void ShootLowPower(float power)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up);
            GameObject purple;
            purple = Instantiate(ModAPI.FindSpawnable("Accelerator").Prefab.gameObject.GetComponent<AcceleratorGunBehaviour>().ProjectilePrefab.gameObject);
            purple.GetComponent<AcceleratorBoltBehaviour>().enabled = false;
            foreach (ParticleSystem par in purple.GetComponentsInChildren<ParticleSystem>())
                par.startColor = LightningColor;
            purple.transform.position = transform.position;
            var bolt3 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.FindChild("bolts").gameObject);
            bolt3.transform.parent = purple.transform;
            bolt3.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            bolt3.transform.GetChild(1).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            var bolt3main2 = bolt3.GetComponent<ParticleSystem>().main;
            bolt3main2.startColor = LightningColor;
            bolt3.transform.localPosition = Vector2.zero;
            bolt3.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            bolt3.GetComponent<ParticleSystem>().Play();
            Vector2 moveDirection = -transform.up;

            StartCoroutine(ShootProjectile(purple, moveDirection, power));
        }

        public void ShootFullPower()
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up);
            GameObject purple;
            purple = Instantiate(ModAPI.FindSpawnable("Accelerator").Prefab.gameObject.GetComponent<AcceleratorGunBehaviour>().ProjectilePrefab.gameObject);
            purple.GetComponent<AcceleratorBoltBehaviour>().enabled = false;
            foreach (ParticleSystem par in purple.GetComponentsInChildren<ParticleSystem>())
                par.startColor = LightningColor;
            purple.transform.position = transform.position;
            var bolt2 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.FindChild("bolts").gameObject);
            bolt2.transform.parent = purple.transform;
            bolt2.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            bolt2.transform.GetChild(1).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            var boltmain2 = bolt2.GetComponent<ParticleSystem>().main;
            boltmain2.startColor = LightningColor;
            bolt2.GetComponent<ParticleSystem>().emissionRate *= 50;
            bolt2.transform.localPosition = Vector2.zero;
            bolt2.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            bolt2.GetComponent<ParticleSystem>().Play();
            var bolt3 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.FindChild("bolts").gameObject);
            bolt3.transform.parent = purple.transform;
            bolt3.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            bolt3.transform.GetChild(1).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            var bolt3main2 = bolt3.GetComponent<ParticleSystem>().main;
            bolt3main2.startColor = LightningColor;
            bolt3.transform.localPosition = Vector2.zero;
            bolt3.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            bolt3.GetComponent<ParticleSystem>().Play();
            Vector2 moveDirection = -transform.up;

            StartCoroutine(ShootProjectile(purple, moveDirection, 100));
        }

        private IEnumerator ShootProjectile(GameObject projectile, Vector2 direction, float power)
        {
            float elapsedTime = 0f;
            float shootDuration = 120;
            float moveSpeed = 75;

            while (elapsedTime < shootDuration)
            {

                projectile.transform.Translate(direction * moveSpeed * Time.deltaTime);

                Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(projectile.transform.position, 5);

                Collider2D[] SuperNearObjects = Physics2D.OverlapCircleAll(projectile.transform.position, 0.5f);

                foreach (var obj in SuperNearObjects)
                {
                    Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();

                    if (rb != null)
                    {
                        if (obj.GetComponent<LimbBehaviour>())
                        {
                            if (obj.GetComponent<LimbBehaviour>().Person != GetComponent<LimbBehaviour>().Person)
                            {

                                var emp = Instantiate(ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect);
                                emp.transform.position = projectile.transform.position;
                                var main = emp.GetComponent<ParticleSystem>().main;
                                main.startColor = LightningColor;
                                emp.transform.GetChild(0).GetComponent<ParticleSystem>().startColor = LightningColor;

                                Collider2D[] nearbyObjects2 = Physics2D.OverlapCircleAll(projectile.transform.position, 25);

                                foreach (var obj2 in nearbyObjects2)
                                {
                                    if (obj2.GetComponent<LimbBehaviour>())
                                    {
                                        if (obj2.GetComponent<LimbBehaviour>().Person != GetComponent<LimbBehaviour>().Person)
                                        {
                                            obj2.GetComponent<PhysicalBehaviour>().charge += power / 20;
                                        }
                                    }
                                    else if (obj2.GetComponent<PhysicalBehaviour>())
                                    {
                                        obj2.GetComponent<PhysicalBehaviour>().charge += power / 20;
                                    }
                                }

                                if (power > 90)
                                {
                                    ExplosionCreator.Explode(projectile.transform.position, power / 15);
                                }
                                else
                                {
                                    ExplosionCreator.CreatePulseExplosion(projectile.transform.position, 2, 15, false, false);
                                    var pf = ModAPI.CreateParticleEffect("IonExplosion", projectile.transform.position).GetComponent<ParticleSystem>();
                                    var mainn = pf.main;
                                    pf.transform.GetChild(1).GetComponent<ParticleSystem>().startColor = LightningColor;
                                    mainn.startColor = LightningColor;
                                }

                                StartCoroutine(PlaySound(Mod.Thunder));
                                Destroy(projectile);
                                yield break;
                            }
                        }
                        else
                        {

                            var emp = Instantiate(ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect);
                            emp.transform.position = projectile.transform.position;
                            var main = emp.GetComponent<ParticleSystem>().main;
                            main.startColor = LightningColor;
                            emp.transform.GetChild(0).GetComponent<ParticleSystem>().startColor = LightningColor;

                            Collider2D[] nearbyObjects2 = Physics2D.OverlapCircleAll(projectile.transform.position, 25);

                            foreach (var obj2 in nearbyObjects2)
                            {
                                if (obj2.GetComponent<LimbBehaviour>())
                                {
                                    if (obj2.GetComponent<LimbBehaviour>().Person != GetComponent<LimbBehaviour>().Person)
                                    {
                                        obj2.GetComponent<PhysicalBehaviour>().charge += .01f;
                                    }
                                }
                                else if (obj2.GetComponent<PhysicalBehaviour>())
                                {
                                    obj2.GetComponent<PhysicalBehaviour>().charge += .01f;
                                }
                            }

                            if (power > 90)
                            {
                                ExplosionCreator.Explode(projectile.transform.position, power / 15);
                            }
                            else
                            {
                                ExplosionCreator.CreatePulseExplosion(projectile.transform.position, 2, 15, false, false);
                                var pf = ModAPI.CreateParticleEffect("IonExplosion", projectile.transform.position).GetComponent<ParticleSystem>();
                                var mainn = pf.main;
                                pf.transform.GetChild(1).GetComponent<ParticleSystem>().startColor = LightningColor;
                                mainn.startColor = LightningColor;
                            }

                            StartCoroutine(PlaySound(Mod.Thunder));
                            Destroy(projectile);
                            yield break;
                        }
                    }
                }

                foreach (var obj in nearbyObjects)
                {
                    Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
                    if (rb != null && !obj.GetComponent<LimbBehaviour>() && !obj.GetComponent<DestroyableBehaviour>() && obj.gameObject.layer == 9)
                    {
                    }
                    else if (rb != null && obj.gameObject.layer == 9)
                    {
                        if (obj.TryGetComponent<PhysicalBehaviour>(out var phys))
                        {
                            if (obj.TryGetComponent<LimbBehaviour>(out var limb))
                            {
                                if (limb.Person != GetComponent<LimbBehaviour>().Person)
                                {
                                    limb.PhysicalBehaviour.charge += .1f;
                                }
                            }
                            else
                            {
                                phys.charge += .1f;
                            }
                        }
                    }
                }

                float shrinkAmount = 1f - (elapsedTime / shootDuration);
                projectile.transform.localScale = new Vector3(shrinkAmount, shrinkAmount, shrinkAmount);

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            Destroy(projectile);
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
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

    }

    public class ShockerArms : Power
    {
        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<ShockerArms>();
            power.Name = "Shocker Arms";
            power.Description = "Allows the user to shoot a shockwave out of their arms on impact with any object\n<color=\"yellow\">The shockwave will knock back any object in front of the user, and charge them briefly";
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

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (!Enabled)
                return;

            Vector2 relativeVelocity = collision.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * 2;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 3)
            {
                Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - collision.rigidbody.position).normalized;

                float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                if (dotProduct > 0)
                {
                    collision.gameObject.GetComponent<Rigidbody2D>().velocity += -relativeVelocity.normalized * impactStrength;
                    CameraShakeBehaviour.main.Shake(7, base.transform.position);
                    if (collision.gameObject.GetComponent<PhysicalBehaviour>())
                        collision.gameObject.GetComponent<PhysicalBehaviour>().charge += impactStrength / 10;
                    ModAPI.CreateParticleEffect("HugeZap", base.transform.position);
                }

            }
        }
    }

    public class SuperPunch : Power
    {
        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<SuperPunch>();
            power.Name = "Super Punch";
            power.Description = "A punch that can send people flying.";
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

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (!Enabled)
                return;

            Vector2 relativeVelocity = collision.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * 2;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 3)
            {
                Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - collision.rigidbody.position).normalized;

                float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                if (dotProduct > 0)
                {
                    collision.gameObject.GetComponent<Rigidbody2D>().velocity += -relativeVelocity.normalized * impactStrength;
                    CameraShakeBehaviour.main.Shake(5, base.transform.position);
                }

            }
        }
    }

    public class SmokeFlight : Power, Messages.IUse
    {
        public bool InFlight = false;
        public PersonBehaviour person;
        GameObject Smoke;
        float gravity;
        const float ogbasestrength = 8.5f;

        public static Power SetPower(PersonBehaviour person, LimbBehaviour limb, Sprite icon)
        {
            var power = limb.gameObject.AddComponent<SmokeFlight>();
            power.person = person;
            power.Name = "Smoke Flight";
            power.Description = "Activate to fly with smoke. \n<color=\"yellow\">Activate to start flying \nActivate again to stop flying";
            power.icon = icon;
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontLeg;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackLeg;
            }
            return power;
        }

        void OnDestroy()
        {
            if (Smoke) Destroy(Smoke);
        }

        public override void Start()
        {
            base.Start();

            Smoke = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.GetChild(0).gameObject);
            var pfx = Smoke.GetComponent<ParticleSystem>();
            pfx.playOnAwake = false;
            pfx.Stop();
            pfx.gravityModifier = 0;
            pfx.startSpeed = 0;
            pfx.startColor = new Color(0, 0.28f, 0, 0.102f);
            Smoke.transform.parent = transform;
            Smoke.transform.localPosition = Vector3.zero;
            Smoke.transform.localRotation = Quaternion.identity;
        }

        public override void DisablePower()
        {
            base.DisablePower();
            if (InFlight) StopThrusting();
        }

        public void FixedUpdate()
        {
            if (!person.IsAlive() && InFlight)
                StopThrusting();

            if (!InFlight) return;
            foreach (var limb in person.Limbs)
            {
                if (!Smoke.GetComponent<ParticleSystem>().isPlaying)
                    Smoke.GetComponent<ParticleSystem>().Play();
                var rb2d = limb.GetComponent<Rigidbody2D>();
                if (rb2d.bodyType == RigidbodyType2D.Static) continue;
                rb2d.angularVelocity *= 0.94f;
                rb2d.velocity *= 0.94f;
                if (limb.name.Contains("Body"))
                {
                    var phys = limb.GetComponent<PhysicalBehaviour>();
                    float mass = phys.rigidbody.mass / 1.5f;
                    float torque = 10 * Mathf.Clamp(phys.Charge, 1f, 5f) * mass * mass;
                    phys.rigidbody.angularVelocity *= 0.5f;
                    rb2d.AddTorque(Mathf.DeltaAngle(limb.transform.eulerAngles.z, 0f) * torque);
                }
            }
        }

        public void StopThrusting()
        {
            InFlight = false;
            if (Smoke) Smoke.GetComponent<ParticleSystem>().Stop();
            person.OverridePoseIndex = -1;
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Arm")) limb.BaseStrength = ogbasestrength;
                var lf = limb.GetComponent<SmokeFlight>();
                if (lf && lf.InFlight) lf.StopThrusting();
                limb.GetComponent<Rigidbody2D>().gravityScale = gravity;
            }
        }

        public void StartThrusting()
        {
            if (InFlight) return;
            person.OverridePoseIndex = 8;
            InFlight = true;
            if (Smoke) Smoke.GetComponent<ParticleSystem>().Play();
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Arm")) limb.BaseStrength = 0;
                gravity = limb.GetComponent<PhysicalBehaviour>().InitialGravityScale;
                limb.GetComponent<Rigidbody2D>().gravityScale = 0;
            }
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled) return;
            if (!InFlight)
            {
                StartThrusting();
                foreach (var limb in person.Limbs)
                {
                    var lf = limb.GetComponent<SmokeFlight>();
                    if (lf && !lf.InFlight) lf.StartThrusting();
                }
            }
            else
            {
                StopThrusting();
                foreach (var limb in person.Limbs)
                {
                    var lf = limb.GetComponent<SmokeFlight>();
                    if (lf && lf.InFlight) lf.StopThrusting();
                }
            }
        }
    }

    public class ElectricTelekinesis : Power, Messages.IUseContinuous, Messages.IUse
    {
        public float rayDistance = 10f;
        public float forceMagnitude = 10f;
        public LayerMask layerMask;
        public float holdDistance = 4f;
        public float closeDistanceThreshold = 0.1f;

        private LimbBehaviour limb;
        private AudioSource audioSource;
        private LightningGunBehaviour lightningPrefab;
        private LightningGunBehaviour lightning;
        private Transform bolts;
        private Transform searching;

        private GameObject target;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<ElectricTelekinesis>();
            power.Name = "Electric Telekinesis";
            power.Description = "Hold the activation key to make any object in from of the user's arm float\n<color =\"yellow\">This power also charges any object held with telekinesis";
            power.icon = icon;

            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }
            power.limb = Limb;
            return power;
        }

        public override void DisablePower()
        {
            lightning.ParticleSystem.Stop();
            lightning.LoopSource.Stop();
            lightning.LoopSource.PlayOneShot(lightning.End);
            base.DisablePower();
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled)
                return;

            layerMask = LayerMask.GetMask("Objects");
            RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up, rayDistance, layerMask);

            if (hit.collider != null)
            {
                if (target != hit.collider.gameObject && hit.collider.gameObject.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
                {
                    target = hit.collider.gameObject;
                }
            }
            else
            {
                target = null;
            }
        }

        public override void Start()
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
            lightning.enabled = false;

            lightning.TargetPosition = Instantiate(ModAPI.FindSpawnable("Stormbaan").Prefab.transform.FindChild("target"));

            audioSource = limb.gameObject.AddComponent<AudioSource>();
            audioSource.loop = true;
            limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();

            searching.GetChild(0).GetComponent<ParticleSystemRenderer>().materials[1].color = Color.yellow;
            searching.GetChild(0).GetComponent<ParticleSystem>().startColor = Color.yellow;
            searching.GetChild(0).GetComponent<ParticleSystem>().startSize = 0.1f;

            bolts.GetComponent<ParticleSystemRenderer>().materials[1].color = Color.yellow;
            bolts.GetComponent<ParticleSystem>().startColor = Color.yellow;
            bolts.GetComponent<ParticleSystem>().startSize = 0.05f;
            bolts.GetComponent<ParticleSystem>().maxParticles = 25;
            bolts.GetComponent<ParticleSystem>().emissionRate = 10;
            bolts.GetComponent<ParticleSystem>().startLifetime = 1f;
            bolts.GetComponent<ParticleSystem>().startSpeed = 7f;

            lightning.Range = lightningPrefab.Range;
            lightning.Radius = lightningPrefab.Radius;
            lightning.ChargeOnHit = 0f;
            lightning.PushForce = 5f;
            lightning.VibrateIntensity = 0f;
            lightning.CameraShakeIntensity = 0f;
            lightning.IgnitionChance = -1f;
            lightning.PriorityLayer = lightningPrefab.PriorityLayer;
            lightning.Layers = lightningPrefab.Layers;
            lightning.Phys = limb.GetComponent<PhysicalBehaviour>();
            lightning.LoopSource = audioSource;
            lightning.ParticleSystem = bolts.GetComponent<ParticleSystem>();

            base.Start();
        }

        public void Update()
        {
            if (bolts != null)
            {
                bolts.transform.position = limb.transform.position;
                bolts.transform.rotation = limb.transform.rotation;
                bolts.transform.localScale = new Vector3(1, -1f, 1);
            }

            if (Enabled)
            {
                if (lightning.Phys.StartedBeingUsedContinuously())
                {
                    lightning.ParticleSystem.Play();
                    lightning.LoopSource.Play();
                    lightning.LoopSource.PlayOneShot(lightning.Start);
                }

                if (lightning.Phys.StoppedBeingUsedContinuously())
                {
                    lightning.ParticleSystem.Stop();
                    lightning.LoopSource.Stop();
                    lightning.LoopSource.PlayOneShot(lightning.End);
                }
            }
        }

        public void UseContinuous(ActivationPropagation activation)
        {
            if (!Enabled)
                return;

            if (target != null)
            {
                Rigidbody2D rb = target.GetComponent<Rigidbody2D>();



                if (rb != null && rb.bodyType != RigidbodyType2D.Static)
                {
                    lightning.TargetPosition.position = target.transform.position;

                    Vector2 targetPosition = (Vector3)transform.position + (-transform.up * holdDistance);
                    Vector2 direction = targetPosition - rb.position;
                    float distance = direction.magnitude;

                    float adjustedForceMagnitude = Mathf.Lerp(0, (target.GetComponent<Rigidbody2D>().mass) + forceMagnitude, distance / closeDistanceThreshold);
                    adjustedForceMagnitude = Mathf.Clamp(adjustedForceMagnitude, 0, (target.GetComponent<Rigidbody2D>().mass) + forceMagnitude);

                    if (target.GetComponent<LimbBehaviour>())
                    {
                        rb.velocity = direction.normalized * adjustedForceMagnitude * 4;
                    }
                    else
                    {
                        rb.velocity = direction.normalized * adjustedForceMagnitude;
                    }

                    if (rb.TryGetComponent<PhysicalBehaviour>(out var ph))
                    {
                        ph.Charge = 3;
                    }
                }
            }
            else
            {
                layerMask = LayerMask.GetMask("Objects");
                RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, -transform.up, rayDistance, layerMask);
                foreach (var hit in hits)
                {
                    if (hit.collider.GetComponent<LimbBehaviour>())
                    {
                        if (hit.collider.GetComponent<LimbBehaviour>().Person != this.GetComponent<LimbBehaviour>().Person && hit.collider.gameObject.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
                        {
                            this.target = hit.collider.gameObject;
                        }

                    }
                    else if (hit.collider.gameObject.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
                    {
                        this.target = hit.collider.gameObject;
                    }
                }
            }
        }
    }

    public class ElectricFlight : Power, Messages.IUse
    {
        public bool InFlight = false;
        public PersonBehaviour person;
        GameObject Lightning;
        float gravity;
        const float ogbasestrength = 8.5f;

        public static Power SetPower(PersonBehaviour person, LimbBehaviour limb, Sprite icon)
        {
            var power = limb.gameObject.AddComponent<ElectricFlight>();
            power.person = person;
            power.Name = "Electric Flight";
            power.Description = "Activate to fly with lightning bolts. \n<color=\"yellow\">Activate to start flying \nActivate again to stop flying";
            power.icon = icon;
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontLeg;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackLeg;
            }
            return power;
        }

        void OnDestroy()
        {
            if (Lightning) Destroy(Lightning);
        }

        public override void Start()
        {
            base.Start();

            Lightning = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("bolts").gameObject, transform);
            var mainPS = Lightning.GetComponent<ParticleSystem>();
            mainPS.startColor = Color.yellow;
            mainPS.emissionRate = 50;
            var childPS = Lightning.transform.childCount > 0 ? Lightning.transform.GetChild(0).GetComponent<ParticleSystem>() : null;
            if (childPS) childPS.startColor = Color.yellow;
            Lightning.transform.localPosition = Vector2.zero;
            Lightning.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        }

        public override void DisablePower()
        {
            base.DisablePower();
            if (InFlight) StopThrusting();
        }

        public void FixedUpdate()
        {
            if (!person.IsAlive() && InFlight)
                StopThrusting();

            if (!InFlight) return;
            foreach (var limb in person.Limbs)
            {
                if (!Lightning.GetComponent<ParticleSystem>().isPlaying)
                    Lightning.GetComponent<ParticleSystem>().Play();
                var rb2d = limb.GetComponent<Rigidbody2D>();
                if (rb2d.bodyType == RigidbodyType2D.Static) continue;
                rb2d.angularVelocity *= 0.94f;
                rb2d.velocity *= 0.94f;
                if (limb.name.Contains("Body"))
                {
                    var phys = limb.GetComponent<PhysicalBehaviour>();
                    float mass = phys.rigidbody.mass / 1.5f;
                    float torque = 10 * Mathf.Clamp(phys.Charge, 1f, 5f) * mass * mass;
                    phys.rigidbody.angularVelocity *= 0.5f;
                    rb2d.AddTorque(Mathf.DeltaAngle(limb.transform.eulerAngles.z, 0f) * torque);
                }
            }
        }

        public void StopThrusting()
        {
            InFlight = false;
            if (Lightning) Lightning.GetComponent<ParticleSystem>().Stop();
            person.OverridePoseIndex = -1;
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Arm")) limb.BaseStrength = ogbasestrength;
                var lf = limb.GetComponent<ElectricFlight>();
                if (lf && lf.InFlight) lf.StopThrusting();
                limb.GetComponent<Rigidbody2D>().gravityScale = gravity;
            }
        }

        public void StartThrusting()
        {
            if (InFlight) return;
            person.OverridePoseIndex = 8;
            InFlight = true;
            if (Lightning) Lightning.GetComponent<ParticleSystem>().Play();
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Arm")) limb.BaseStrength = 0;
                gravity = limb.GetComponent<PhysicalBehaviour>().InitialGravityScale;
                limb.GetComponent<Rigidbody2D>().gravityScale = 0;
            }
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled) return;
            if (!InFlight)
            {
                StartThrusting();
                foreach (var limb in person.Limbs)
                {
                    var lf = limb.GetComponent<ElectricFlight>();
                    if (lf && !lf.InFlight) lf.StartThrusting();
                }
            }
            else
            {
                StopThrusting();
                foreach (var limb in person.Limbs)
                {
                    var lf = limb.GetComponent<ElectricFlight>();
                    if (lf && lf.InFlight) lf.StopThrusting();
                }
            }
        }
    }

    public class Flight : Power, Messages.IUse
    {
        public bool InFlight = false;

        public PersonBehaviour person;
        float gravity;
        float ogbasestrength = 8.5f;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<Flight>();
            power.person = Person;
            power.Name = "Flight";
            power.Description = "Allows the user to fly through the air when activating their upper body!";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Body;
            return power;
        }

        public void FixedUpdate()
        {
            if (!person.IsAlive() && InFlight)
                StopFlying();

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

        public override void DisablePower()
        {
            if (InFlight == true)
                StopFlying();

            base.DisablePower();
        }

        public void StopFlying()
        {
            InFlight = false;
            person.OverridePoseIndex = -1;
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Arm"))
                {
                    limb.BaseStrength = ogbasestrength;
                }

                if (limb.GetComponent<Flight>())
                {
                    if (limb.GetComponent<Flight>().InFlight)
                    {
                        limb.GetComponent<Flight>().StopFlying();
                    }
                }
                limb.GetComponent<Rigidbody2D>().gravityScale = gravity;
            }
        }

        public void StartFlying()
        {
            if (!InFlight)
            {
                person.OverridePoseIndex = 8;
                InFlight = true;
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
            if (!Enabled)
                return;

            if (!InFlight)
            {
                person.OverridePoseIndex = 8;
                InFlight = true;
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = 0;
                    }
                    if (limb.GetComponent<Flight>())
                    {
                        if (!limb.GetComponent<Flight>().InFlight)
                        {
                            limb.GetComponent<Flight>().StartFlying();
                        }
                    }
                    gravity = limb.GetComponent<PhysicalBehaviour>().InitialGravityScale;
                    limb.GetComponent<Rigidbody2D>().gravityScale = 0;
                }
            }
            else
            {
                InFlight = false;
                person.OverridePoseIndex = -1;
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = ogbasestrength;
                    }

                    if (limb.GetComponent<Flight>())
                    {
                        if (limb.GetComponent<Flight>().InFlight)
                        {
                            limb.GetComponent<Flight>().StopFlying();
                        }
                    }
                    limb.GetComponent<Rigidbody2D>().gravityScale = gravity;
                }
            }
        }

    }

    public class ElectricAura : Power, Messages.IUse
    {
        public bool FlameIsOn = false;
        public List<GameObject> GlowObjects = new List<GameObject>();
        bool CanSwitch = true;
        public Color32 color;

        public float outlineOffset = 0.01f;

        Vector2[] offsets = new Vector2[]
        {
        new Vector2(-1, 0),
        new Vector2(1, 0),
        new Vector2(0, -1),
        new Vector2(0, 1),
        new Vector2(-1, -1),
        new Vector2(-1, 1),
        new Vector2(1, -1),
        new Vector2(1, 1)
        };

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<ElectricAura>();
            power.Name = "Electric Aura";
            power.Description = "When the head is activated the user will become enveloped in an electrical yellow aura<color=\"yellow\">\nThis power also makes the user impervious to electricity, and charges anything touching it.";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;

            foreach (var limb in Person.Limbs)
            {
                var newprops = GameObject.Instantiate(limb.PhysicalBehaviour.Properties);
                newprops.Conducting = false;
                limb.PhysicalBehaviour.Properties = newprops;
                power.color = Color.yellow;
                power.CreateOutlineGlow(limb.gameObject, limb.GetComponent<SpriteRenderer>().sprite, limb.GetComponent<SpriteRenderer>().sortingLayerName, limb.GetComponent<SpriteRenderer>().sortingOrder - 2, new Color(1f, 47f / 51f, 0.0156862754f, 0f), "TenShroud");
            }

            foreach (var limb in Person.Limbs)
            {
                limb.PhysicalBehaviour.ForceNoCharge = true;

                foreach (var limbb in Person.Limbs)
                {
                    var newprops = GameObject.Instantiate(limb.PhysicalBehaviour.Properties);
                    newprops.Conducting = false;
                    limb.PhysicalBehaviour.Properties = newprops;
                    power.color = Color.yellow;
                }

                var bolt = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.FindChild("bolts").gameObject);
                bolt.transform.parent = limb.transform;
                bolt.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
                bolt.transform.GetChild(1).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
                var boltmain = bolt.GetComponent<ParticleSystem>().main;
                boltmain.startColor = Color.yellow;
                bolt.transform.localPosition = Vector2.zero;
                bolt.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            }

            return power;
        }

        void CreateOutlineGlow(GameObject limb, Sprite sprite, string sortingLayer, int sortingOrder, Color color, string name)
        {
            foreach (var off in offsets)
            {
                Vector3 localPos = new Vector3(off.x * outlineOffset, off.y * outlineOffset, 0f);

                GameObject glow = new GameObject(name);
                glow.transform.SetParent(limb.transform);
                glow.transform.localPosition = localPos;
                glow.transform.localRotation = Quaternion.identity;
                glow.transform.localScale = Vector3.one;

                SpriteRenderer sr = glow.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingLayerName = sortingLayer;
                sr.sortingOrder = sortingOrder;
                sr.material = ModAPI.FindMaterial("VeryBright");
                sr.color = color;

                GlowObjects.Add(glow);
            }
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<PhysicalBehaviour>(out var phys) && col.relativeVelocity.magnitude > 3 && FlameIsOn)
            {
                phys.charge += 10;
            }
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled && CanSwitch)
            {
                foreach (var flame in GlowObjects)
                {
                    Destroy(flame);
                }
                GlowObjects.Clear();

                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    CreateOutlineGlow(limb.gameObject, limb.GetComponent<SpriteRenderer>().sprite, limb.GetComponent<SpriteRenderer>().sortingLayerName, limb.GetComponent<SpriteRenderer>().sortingOrder - 1, new Color32(color.r, color.g, color.b, 0), "GlowFlame");
                }

                if (FlameIsOn)
                {
                    foreach (var bolt in GetComponent<LimbBehaviour>().Person.transform.GetComponentsInChildren<ParticleSystem>())
                    {
                        if (bolt.name == "bolts(Clone)")
                        {
                            bolt.Stop();
                        }
                    }
                    foreach (var glow in GlowObjects)
                    {
                        StartCoroutine(ColorOverTime(glow, new Color32(color.r, color.g, color.b, 0), new Color32(color.r, color.g, color.b, 15)));
                    }
                    FlameIsOn = false;
                }
                else
                {
                    foreach (var bolt in GetComponent<LimbBehaviour>().Person.transform.GetComponentsInChildren<ParticleSystem>())
                    {
                        if (bolt.name == "bolts(Clone)")
                        {
                            bolt.Play();
                        }
                    }
                    foreach (var glow in GlowObjects)
                    {
                        StartCoroutine(ColorOverTime(glow, new Color32(color.r, color.g, color.b, 15), new Color32(color.r, color.g, color.b, 0)));
                    }
                    FlameIsOn = true;
                }
            }
        }

        public override void DisablePower()
        {
            if (FlameIsOn)
            {
                foreach (var bolt in GetComponent<LimbBehaviour>().Person.transform.GetComponentsInChildren<ParticleSystem>())
                {
                    if (bolt.name == "bolts(Clone)")
                    {
                        bolt.Stop();
                    }
                }
                foreach (var glow in GlowObjects)
                {
                    StartCoroutine(ColorOverTime(glow, new Color32(color.r, color.g, color.b, 0), new Color32(color.r, color.g, color.b, 15)));
                }
            }

            base.DisablePower();
        }

        public void OnDestroy()
        {
            foreach (var bolt in GetComponent<LimbBehaviour>().Person.transform.GetComponentsInChildren<ParticleSystem>())
            {
                if (bolt.name == "bolts(Clone)")
                {
                    bolt.Stop();
                }
            }
            foreach (var glow in GlowObjects)
            {
                Destroy(glow);
            }
        }

        IEnumerator ColorOverTime(GameObject AffectedObject, Color newColor, Color OriginalColor)
        {
            CanSwitch = false;
            var duration = 1f;
            float elapsedTime = 0;

            SpriteRenderer sr = AffectedObject.GetComponent<SpriteRenderer>();
            while (elapsedTime < duration)
            {
                sr.color = Color.Lerp(OriginalColor, newColor, (elapsedTime / duration));
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            sr.color = newColor;
            CanSwitch = true;
        }
    }

    public class GrabberPower : Power, Mod.ModAPIPlus.IUse2
    {
        public bool CanGrab;
        public Rigidbody2D Overlapping;
        public FixedJoint2D joint;
        public Sprite gripper = Mod.Gripper;
        public Sprite ungripped = Mod.GripperOpen;
        public Sprite og;

        private SpriteRenderer _spriteRenderer;
        private PhysicalBehaviour _physicalBehaviour;
        private Collider2D _collider;
        private PersonBehaviour _person;
        private List<LimbBehaviour> _limbs;

        public static GrabberPower SetPower(PersonBehaviour person, LimbBehaviour limb, Sprite icon, Sprite grip = null, Sprite ungripped = null, Sprite og = null)
        {
            var power = limb.gameObject.AddComponent<GrabberPower>();
            power._person = person;
            power.Name = "Grabbing";
            power.Description = "Activate to grab whatever item the user is touching. \n<color=\"yellow\">Activate with custom activation key (typically H) to toggle grab state!";
            power.icon = icon;
            power.gripper = grip == null?power.gripper:grip;
            power.ungripped = ungripped == null?power.ungripped:ungripped;
            power.og = og == null ? power.og : og;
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

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _physicalBehaviour = GetComponent<PhysicalBehaviour>();
            _collider = GetComponent<Collider2D>();
            _person = transform.root.GetComponent<PersonBehaviour>();
            _limbs = _person.Limbs.ToList();
        }

        public void Use2()
        {
            if (!Enabled)
                return;

            if (joint != null)
            {
                Detach();
                return;
            }

            if (CanGrab && Overlapping) Grab();
        }

        public void Detach()
        {
            if (_spriteRenderer != null)
                _spriteRenderer.sprite = og ? og : _spriteRenderer.sprite;
            _physicalBehaviour?.RefreshOutline();
            if (joint != null)
                Destroy(joint);
            if (TryGetComponent<Sandman.Sandlimb>(out var sand))
                sand.changeSprite = true;
            IgnoreAllLimbCollisions(true);
        }

        public void Grab()
        {
            if (_spriteRenderer != null)
                _spriteRenderer.sprite = gripper ? gripper : _spriteRenderer.sprite;
            _physicalBehaviour?.RefreshOutline();
            Timtam.CreateCollider(_spriteRenderer);
            if (TryGetComponent<Sandman.Sandlimb>(out var sand))
                sand.changeSprite = false;
            joint = gameObject.AddComponent<FixedJoint2D>();
            joint.connectedBody = Overlapping;
            joint.enableCollision = false;
            joint.breakForce = 70000 * Overlapping.mass;

            IgnoreAllLimbCollisions(true);
        }

        private void IgnoreAllLimbCollisions(bool ignore)
        {
            if (_limbs == null || _collider == null) return;
            foreach (var limb in _limbs)
            {
                var limbCol = limb.GetComponent<Collider2D>();
                if (limbCol != null)
                    Physics2D.IgnoreCollision(limbCol, _collider, ignore);
            }
        }

        public void OnCollisionStay2D(Collision2D col)
        {
            if (joint == null && col.transform.root != transform.root)
            {
                Overlapping = col.rigidbody;
                CanGrab = true;
            }
        }

        public void OnCollisionExit2D(Collision2D col)
        {
            CanGrab = false;
        }

        public override void EnablePower()
        {
            base.EnablePower();

            if (TryGetComponent<Sandman.Sandlimb>(out var snad))
                snad.changeSprite = false;
        }

        public override void DisablePower()
        {
            base.DisablePower();

            if(joint)
                Detach();

            if (TryGetComponent<Sandman.Sandlimb>(out var snad))
                snad.changeSprite = true;

            GetComponent<SpriteRenderer>().sprite = og ? og : GetComponent<SpriteRenderer>().sprite;
        }
    }

    public class Grabber : MonoBehaviour, Messages.IUse
    {
        public bool CanGrab;
        public Rigidbody2D Overlapping;
        public FixedJoint2D joint;
        public Sprite gripper = Mod.Gripper;
        public Sprite og = Mod.GripperOpen;

        private SpriteRenderer _spriteRenderer;
        private PhysicalBehaviour _physicalBehaviour;
        private Collider2D _collider;
        private PersonBehaviour _person;
        private List<LimbBehaviour> _limbs;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _physicalBehaviour = GetComponent<PhysicalBehaviour>();
            _collider = GetComponent<Collider2D>();
            _person = transform.root.GetComponent<PersonBehaviour>();
            _limbs = _person.Limbs.ToList();
        }

        public void Use(ActivationPropagation activation)
        {
            if (joint != null)
            {
                Detach();
                return;
            }

            if (CanGrab && Overlapping) Grab();
        }

        public void Detach()
        {
            if (_spriteRenderer != null)
                _spriteRenderer.sprite = og ? og : _spriteRenderer.sprite;
            _physicalBehaviour?.RefreshOutline();
            if (joint != null)
                Destroy(joint);
            if (TryGetComponent<Sandman.Sandlimb>(out var sand))
                sand.changeSprite = true;
            IgnoreAllLimbCollisions(true);
        }

        public void Grab()
        {
            if (_spriteRenderer != null)
                _spriteRenderer.sprite = gripper ? gripper : _spriteRenderer.sprite;
            _physicalBehaviour?.RefreshOutline();
            Timtam.CreateCollider(_spriteRenderer);
            if(TryGetComponent<Sandman.Sandlimb>(out var sand))
                sand.changeSprite = false;
            joint = gameObject.AddComponent<FixedJoint2D>();
            joint.connectedBody = Overlapping;
            joint.enableCollision = false;
            joint.breakForce = 70000 * Overlapping.mass;

            IgnoreAllLimbCollisions(true);
        }

        private void IgnoreAllLimbCollisions(bool ignore)
        {
            if (_limbs == null || _collider == null) return;
            foreach (var limb in _limbs)
            {
                var limbCol = limb.GetComponent<Collider2D>();
                if (limbCol != null)
                    Physics2D.IgnoreCollision(limbCol, _collider, ignore);
            }
        }

        public void OnCollisionStay2D(Collision2D col)
        {
            if (joint == null && col.transform.root != transform.root)
            {
                Overlapping = col.rigidbody;
                CanGrab = true;
            }
        }

        public void OnCollisionExit2D(Collision2D col)
        {
            CanGrab = false;
        }
    }

    public class PoisonGiver : MonoBehaviour
    {
        List<PersonBehaviour> affected = new List<PersonBehaviour>();
        public FixedJoint2D joint;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
            {

                if (col.relativeVelocity.magnitude > 2)
                {
                    bool washealing = false;
                    if (limb.Person.TryGetComponent<SpeedHealing>(out var sped))
                    {
                        if (sped.Enabled)
                        {
                            washealing = true;
                            sped.DisablePower();
                        }
                    }


                    var splat = ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position);
                    if (joint == null)
                    {
                        joint = gameObject.AddComponent<FixedJoint2D>();
                        joint.connectedBody = col.gameObject.GetComponent<Rigidbody2D>();
                        joint.breakForce = 75;
                        joint.breakTorque = 75;
                        joint.enableCollision = true;
                    }
                    foreach (ParticleSystem sys in splat.GetComponentsInChildren<ParticleSystem>())
                    {
                        sys.startColor = new Color(0.1f, 0.5f, 0.1f, 0.5f);
                    }
                    splat.transform.localScale = Vector3.one * 0.5f;
                    if (!affected.Contains(limb.Person))
                    {
                        affected.Add(limb.Person);
                        limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("ACID"), 0.5f);
                        StartCoroutine(Fear(limb.Person, washealing));
                    }
                }
            }
        }

        public void FixedUpdate()
        {
            if (joint != null)
            {
                joint.connectedBody.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("ACID"), 0.001f);
            }
        }

        public IEnumerator Fear(PersonBehaviour person, bool wasHealing)
        {
            person.OverridePoseIndex = 5;
            person.ActivePose.AnimationSpeedMultiplier = 3;
            person.ActivePose.ShouldStandUpright = true;
            yield return new WaitForSeconds(5);

            person.ActivePose.AnimationSpeedMultiplier = 1;
            person.OverridePoseIndex = -1;

            if (wasHealing)
            {
                yield return new WaitForSeconds(20);

                person.GetComponent<SpeedHealing>().EnablePower();
            }

            affected.Remove(person);
        }
    }

    public class TailMover : MonoBehaviour
    {
        public List<GameObject> tailParts;
        public GameObject body;
        bool done;
        public void Start()
        {

            foreach (var limb in body.GetComponent<LimbBehaviour>().Person.Limbs)
            {
                foreach (var col in GetComponents<Collider2D>())
                {
                    Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), col, true);
                }
            }
        }

        public void Update()
        {
            if (SelectionController.Main.SelectedObjects.Count == 1 && SelectionController.Main.SelectedObjects[0] == GetComponent<PhysicalBehaviour>() && Input.GetMouseButton(0))
                foreach (var tailpart in tailParts)
                {
                    done = false;
                    if (tailpart.GetComponent<PoisonGiver>() || tailpart.GetComponent<Grabber>())
                    {
                        if (tailpart.TryGetComponent<FixedJoint2D>(out var fix))
                            if (tailpart.TryGetComponent<PoisonGiver>(out var po))
                            {
                                if (fix != po.joint)
                                    Destroy(fix);
                            }
                            else
                            {
                                if (fix != tailpart.GetComponent<Grabber>().joint)
                                    Destroy(fix);
                            }
                    }
                    else
                    {
                        if (!tailpart.GetComponent<Rigidbody2D>().simulated)
                            if (tailpart.TryGetComponent<DistanceJoint2D>(out var dis))
                            {
                                dis.distance = 0.085f;
                            }
                    }
                }
            else if (!done)
            {
                if (!tailParts[1].GetComponent<FixedJoint>())
                {
                    done = true;
                    StartCoroutine(enumerator());
                }
            }

        }

        public IEnumerator enumerator()
        {
            yield return new WaitForSeconds(0.1f);
            foreach (var tailpart in tailParts)
            {
                if (tailpart.TryGetComponent<Rigidbody2D>(out var dis) && !tailpart.GetComponent<PoisonGiver>() && !tailpart.GetComponent<Grabber>())
                {
                }
                else
                {
                    dis.gameObject.AddComponent<FixedJoint2D>().connectedBody = body.GetComponent<Rigidbody2D>();
                }
            }
        }
    }

    public class ArmMover : MonoBehaviour, Mod.ModAPIPlus.IUse2
    {
        public List<GameObject> tailParts;
        public GameObject body;
        public List<Arm> EndParts;
        public EndPartsBehaviour[] EPBs;
        public int Order = 0;
        public bool AI = true;
        public Rigidbody2D rb;

        public void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            StartCoroutine(InitializeArmMover());
        }
        public void Use2()
        {
            AI = !AI;
            var text = new GameObject("TentaclesModeText");
            var sr = text.AddComponent<SpriteRenderer>();
            sr.sortingLayerName = "Top";
            sr.sortingOrder = 1000;
            text.transform.position = transform.position;
            text.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
            text.AddComponent<FakeNotifDissapearer>();
            if (AI) sr.sprite = Mod.AI;
            else sr.sprite = Mod.Manual;
        }
        private IEnumerator InitializeArmMover()
        {
            var allColliders = GetComponentsInChildren<Collider2D>();
            var limbs = body.GetComponent<LimbBehaviour>().Person.Limbs;

            foreach (var limb in limbs)
            {
                var limbCol = limb.GetComponent<Collider2D>();
                foreach (var col in allColliders)
                {
                    Physics2D.IgnoreCollision(limbCol, col, true);
                }
            }

            for (int i = 0; i < allColliders.Length; i++)
            {
                for (int j = i + 1; j < allColliders.Length; j++)
                {
                    Physics2D.IgnoreCollision(allColliders[i], allColliders[j], true);
                }
            }

            yield return null;

            EndParts = new List<Arm>();
            tailParts = new List<GameObject>();
            var allRigidbodies = GetComponentsInChildren<Rigidbody2D>();

            foreach (var rb in allRigidbodies)
            {
                if (rb.GetComponent<Grabber>())
                    EndParts.Add(Arm.InitializeArm(rb.gameObject));
                if (rb.name.Contains("CapePoint"))
                    tailParts.Add(rb.gameObject);
            }

            EPBs = new EndPartsBehaviour[EndParts.Count];

            for (int i = 0; i < EndParts.Count; ++i)
            {
                EndPartsBehaviour EPB = EndParts[i].arm.gameObject.AddComponent<EndPartsBehaviour>();
                EPB.endpart = EndParts[i];
                EPB.Root = this;
                EPB.index = i;
                EPBs[i] = EPB;
            }
        }

        public void FixedUpdate()
        {
            if (SelectionController.Main.SelectedObjects.Count == 1 && SelectionController.Main.SelectedObjects[0] == GetComponent<PhysicalBehaviour>() && Input.GetMouseButton(0))
            {
                for (int i = 0; i < EPBs.Length; ++i)
                {
                    EPBs[i].grabbing = true;
                }
            }
            else
            {
                for (int i = 0; i < EPBs.Length; ++i)
                {
                    EPBs[i].grabbing = false;
                    if (!EPBs[i].endpart.done)
                    {
                        EPBs[i].endpart.done = true;
                        StartCoroutine(Enumerator(EPBs[i].endpart.arm));
                    }
                }
            }
            if (AI)
            {
                for (int i = 0; i < EndParts.Count; ++i)
                {
                    EPBs[i].SearchForObjects();
                }
            }
        }
        public class EndPartsBehaviour : MonoBehaviour, Mod.ModAPIPlus.IUse2
        {
            public static float Force = 80f;
            public static int DirDiv = 36;
            public static float DistanceBetweenArms = 1f;
            public Arm endpart;
            public ArmMover Root;
            public bool grabbing = false;
            public int index;
            private bool free = false;
            private float Range;
            private bool launching = false;
            private PhysicalBehaviour PB;
            private Grabber grab;
            private PersonBehaviour Person;
            private bool selected = false;
            private bool Locked = false;
            public void Use2()
            {
                Locked = !Locked;
                var text = new GameObject("EPModeText");
                var sr = text.AddComponent<SpriteRenderer>();
                sr.sortingLayerName = "Top";
                sr.sortingOrder = 1000;
                text.transform.position = transform.position;
                text.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                text.AddComponent<FakeNotifDissapearer>();
                if (Locked) sr.sprite = Mod.Locked;
                else sr.sprite = Mod.Unlocked;
            }
            private GameObject Target;
            public void Start()
            {
                PB = GetComponent<PhysicalBehaviour>();
                grab = GetComponent<Grabber>();
                Person = transform.root.GetComponent<PersonBehaviour>();

                Range = transform.parent.GetComponent<Tail>().numberOfPoints / 10f;

                PB.SoundVolumeBoost = 0f;

                ClickAS = gameObject.AddComponent<AudioSource>();
                ClickAS.outputAudioMixerGroup = Global.main.SoundEffects;
                Global.main.AddAudioSource(ClickAS, false);
                ClickAS.clip = Mod.OctopusWav;
                ClickAS.playOnAwake = false;
                ClickAS.loop = true;

                StompAS = gameObject.AddComponent<AudioSource>();
                StompAS.outputAudioMixerGroup = Global.main.SoundEffects;
                Global.main.AddAudioSource(StompAS, false);
                StompAS.playOnAwake = false;
                StompAS.loop = false;

                PB.ContextMenuOptions.Buttons.Add(new ContextMenuButton("ottoselecttarget", "Select Target", "Select Target", () => {
                    DialogBoxManager.Dialog("Target Type", new DialogButton[]{
                        new DialogButton("Everything", true, ()=>Target=null),
                        new DialogButton("Pick One", true, ()=>Functions.CreatePicker<PhysicalBehaviour>(i=>Target=i.gameObject))
                    });
                }));
            }
            private AudioSource StompAS;
            private AudioSource ClickAS;
            public void FixedUpdate()
            {
                selected = SelectionController.Main.SelectedObjects.Count == 1 && SelectionController.Main.SelectedObjects[0] == PB && Input.GetMouseButton(0);
                if (((selected || free || grabbing) && !Locked) || (selected && Locked))
                {
                    if (!ClickAS.isPlaying) ClickAS.Play();
                    endpart.done = false;
                    foreach (var fix in endpart.arm.GetComponents<FixedJoint2D>())
                        if (fix != endpart.arm.GetComponent<Grabber>().joint)
                            Destroy(fix);
                }
                else if (!endpart.done)
                {
                    ClickAS.Stop();
                    endpart.done = true;
                    StartCoroutine(Root.Enumerator(endpart.arm));
                }
                else ClickAS.Stop();

                if (Root.AI && !selected && !Locked)
                {
                    if (Vector3.Distance(transform.position, Person.Limbs[3].transform.position) > Range && grab.joint)
                    {
                        grab.Detach();
                        Reset();
                    }
                }
            }
            public void SearchForObjects()
            {
                if (grab.joint || selected || Locked) return;
                Vector3 BestDir = Vector3.zero;
                float MinD = float.PositiveInfinity;
                for (float i = 0; i < 360; i += 360f / DirDiv)
                {
                    Vector3 Dir = DegToVec(i);
                    IEnumerable<RaycastHit2D> Hit = Physics2D.RaycastAll(transform.position, Dir, Range * 4f).Where(a => a.transform.root != transform.root && (Target == null? !a.rigidbody.GetComponent<LimbBehaviour>() : Target.transform == a.transform) && Vector3.Distance(a.point, Root.transform.position) <= Range && (Target == null || a.transform == Target.transform));
                    if (Hit.Count() == 0) continue;
                    bool yas = true;
                    for (int j = 0; j < Root.EPBs.Length; ++j)
                    {
                        if (Root.EPBs[j] == this || Root.EPBs[j].grab.joint == null) continue;
                        if (Vector3.Distance(Root.EPBs[j].transform.position, Hit.First().point) < DistanceBetweenArms) yas = false;
                    }
                    if (!yas) continue;
                    if (Hit.First().distance < MinD)
                    {
                        MinD = Hit.First().distance;
                        BestDir = Dir;
                    }
                }
                if (!float.IsPositiveInfinity(MinD))
                {
                    ClickAS.Play();
                    launching = true;
                    free = true;
                    PB.rigidbody.AddForce(BestDir * Force);
                }
            }
            public static Vector3 DegToVec(float Deg)
            {
                float radian = Deg * Mathf.Deg2Rad;
                return new Vector3(Mathf.Cos(radian), Mathf.Sin(radian), 0f);
            }
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (launching)
                {
                    grab.Overlapping = other.rigidbody;
                    grab.Grab();
                    if (ClickAS.isPlaying) ClickAS.Stop();
                    if (StompAS.isPlaying) StompAS.Stop();
                    StompAS.clip = Mod.OctopusStomp.PickRandom();
                    StompAS.pitch = UnityEngine.Random.Range(.8f, 1.2f);
                    StompAS.Play();
                    CameraShakeBehaviour.main.Shake(3f, transform.position, 10f);
                    Reset();
                }
            }
            public void Reset()
            {
                launching = false;
                free = false;
                endpart.done = true;
                StartCoroutine(Root.Enumerator(endpart.arm));
            }
        }

        public class Arm
        {
            public GameObject arm;
            public bool done;

            public static Arm InitializeArm(GameObject aarm)
            {
                var arm = new Arm();
                arm.arm = aarm;
                arm.done = false;
                return arm;
            }
        }

        public IEnumerator Enumerator(GameObject tailpart)
        {
            yield return new WaitForSeconds(0.05f);
            if (GetComponent<FixedJoint2D>())
            {
                foreach (var fix in tailpart.GetComponents<FixedJoint2D>())
                    if (fix != tailpart.GetComponent<Grabber>().joint)
                        tailpart.gameObject.AddComponent<FixedJoint2D>().connectedBody = body.GetComponent<Rigidbody2D>();
            }
            else
            {
                tailpart.gameObject.AddComponent<FixedJoint2D>().connectedBody = body.GetComponent<Rigidbody2D>();
            }
        }
    }

    public class DocOckArms
    {
        public static void CreateArmsForPerson(PersonBehaviour person, Texture2D capeTexture)
        {
            const int tailsCount = 4;
            var allColliders = new List<Collider2D>();

            Vector3 baseOffset = new Vector3(0.12f, 0, 0);
            int numberOfPoints = 50;
            float pointSpacing = 0.1f;
            float sizeMultiplier = 1.0f;

            for (int i = 0; i < tailsCount; i++)
            {
                float angle = 360f / tailsCount * i;

                GameObject tailRoot = new GameObject($"Tail_{i}");
                tailRoot.transform.parent = person.Limbs[3].transform;
                tailRoot.transform.localPosition = Vector3.zero;
                tailRoot.transform.localRotation = Quaternion.identity;

                Tail tail = tailRoot.AddComponent<Tail>();
                tail.numberOfPoints = numberOfPoints;
                tail.pointSpacing = pointSpacing;
                tail.sizeMultiplier = sizeMultiplier;
                tail.offset = Vector3.zero;
                tail.capeTexture = capeTexture;

                InitializeTail(tail, person);

                foreach (var point in tail.capePoints)
                {
                    var coll = point.GetComponent<Collider2D>();
                    if (coll != null)
                        allColliders.Add(coll);
                }

                tailRoot.transform.localScale = new Vector3(1, 1, 1);
            }

            var armmover = person.Limbs[3].gameObject.AddComponent<ArmMover>();
            armmover.body = person.Limbs[3].gameObject;

            for (int a = 0; a < allColliders.Count; a++)
            {
                for (int b = a + 1; b < allColliders.Count; b++)
                {
                    Physics2D.IgnoreCollision(allColliders[a], allColliders[b], true);
                }
            }
        }

        private static void InitializeTail(Tail cape, PersonBehaviour person)
        {
            var lr = cape.gameObject.AddComponent<LineRenderer>();
            cape.lineRenderer = lr;
            lr.positionCount = cape.numberOfPoints;
            lr.startWidth = 0.175f * cape.sizeMultiplier;
            lr.endWidth = 0.175f * cape.sizeMultiplier;
            lr.useWorldSpace = false;
            lr.alignment = LineAlignment.View;

            Material material = new Material(Shader.Find("Sprites/Default"));
            material.mainTexture = cape.capeTexture;
            lr.material = material;
            lr.startColor = Color.white;
            lr.endColor = Color.white;

            cape.capePoints = new GameObject[cape.numberOfPoints];
            cape.positions = new Vector3[cape.numberOfPoints];

            for (int j = 0; j < cape.numberOfPoints; j++)
            {
                GameObject point = new GameObject("CapePoint" + j);
                point.transform.parent = cape.transform;
                point.transform.localPosition = (j == 0)
                    ? cape.offset
                    : cape.offset + new Vector3(-j * cape.pointSpacing * cape.sizeMultiplier, 0, 0);

                var rb = point.AddComponent<Rigidbody2D>();
                rb.gravityScale = -1f;
                rb.mass = (j == cape.numberOfPoints - 1) ? 0.03f : 0.005f;
                rb.drag = 2f;
                rb.angularDrag = 0f;

                CircleCollider2D collider = point.AddComponent<CircleCollider2D>();
                collider.radius = 0.1f * cape.sizeMultiplier;

                if (j == cape.numberOfPoints - 1)
                {
                    point.layer = 9;
                    var sr = point.AddComponent<SpriteRenderer>();
                    sr.sprite = Mod.GripperOpen;
                    sr.sortingOrder = 5;
                    point.transform.localScale = new Vector3(-1, 1, 1);
                    var pb = point.AddComponent<PhysicalBehaviour>();
                    pb.Properties = ModAPI.FindPhysicalProperties("Weapon");
                    pb.OverrideShotSounds = Array.Empty<AudioClip>();
                    pb.OverrideImpactSounds = Array.Empty<AudioClip>();
                    pb.SpawnSpawnParticles = false;
                    point.AddComponent<AudioSourceTimeScaleBehaviour>();
                    point.AddComponent<Grabber>();
                    point.GetComponent<Rigidbody2D>().gravityScale = 10f;
                    Timtam.CreateCollider(point.GetComponent<SpriteRenderer>());
                    CircleCollider2D.Destroy(collider);
                    point.transform.localPosition += new Vector3(1f, 0, 0);
                }

                cape.capePoints[j] = point;
                cape.positions[j] = point.transform.localPosition;
            }

            for (int j = 0; j < cape.numberOfPoints - 1; j++)
            {
                var dj = cape.capePoints[j].AddComponent<DistanceJoint2D>();
                dj.connectedBody = cape.capePoints[j + 1].GetComponent<Rigidbody2D>();
                dj.autoConfigureDistance = false;
                dj.maxDistanceOnly = true;
                dj.distance = cape.pointSpacing * cape.sizeMultiplier;
                cape.capePoints[j + 1].GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
                var a = cape.capePoints[j].gameObject;
            }

            if (cape.GetComponent<Rigidbody2D>() == null)
                cape.gameObject.AddComponent<Rigidbody2D>().simulated = false;
            var firstJoint = cape.capePoints[0].AddComponent<FixedJoint2D>();
            firstJoint.connectedBody = cape.transform.parent.GetComponent<Rigidbody2D>();
        }
    }

    public class Tail : MonoBehaviour
    {
        public int numberOfPoints = 20;
        public float pointSpacing = 0.085f;
        public Vector3 offset = new Vector3(-0.13f, 0.12f, 0);
        public float sizeMultiplier = 1.0f;
        public LineRenderer lineRenderer;
        public GameObject[] capePoints;
        public Vector3[] positions;
        public Texture2D capeTexture;

        public static Tail CreateTailForPerson(PersonBehaviour person, Texture2D Cape, Sprite TailEnd, LimbBehaviour limb = null, float sizeMult = 0.085f)
        {
            var cape = limb?limb.gameObject.AddComponent<Tail>():person.Limbs[3].gameObject.AddComponent<Tail>();
            cape.pointSpacing = sizeMult;
            cape.capeTexture = Cape;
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
                    point.transform.localPosition = cape.offset + new Vector3(-i * cape.pointSpacing * cape.sizeMultiplier, 0, 0);
                }


                Rigidbody2D rb = point.AddComponent<Rigidbody2D>();
                rb.gravityScale = 1f;
                rb.mass = 0.005f;
                rb.drag = 2f;
                rb.angularDrag = 0;
                CircleCollider2D collider = point.AddComponent<CircleCollider2D>();
                collider.radius = 0.1f * cape.sizeMultiplier;

                cape.capePoints[i] = point;
                cape.positions[i] = point.transform.localPosition;
            }
            FixedJoint2D firstJoint = cape.capePoints[0].AddComponent<FixedJoint2D>();
            firstJoint.connectedBody = cape.GetComponent<Rigidbody2D>();
            cape.capePoints[19].layer = 9;
            cape.capePoints[19].AddComponent<SpriteRenderer>().sprite = TailEnd;
            cape.capePoints[19].GetComponent<SpriteRenderer>().sortingOrder = 5;
            cape.capePoints[19].transform.localScale = new Vector3(-1, 1, 1);
            var physicalBehaviour = cape.capePoints[19].AddComponent<PhysicalBehaviour>();
            physicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Weapon");
            physicalBehaviour.SpawnSpawnParticles = false;
            physicalBehaviour.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            physicalBehaviour.OverrideShotSounds = Array.Empty<AudioClip>();
            physicalBehaviour.OverrideImpactSounds = Array.Empty<AudioClip>();
            cape.capePoints[19].GetComponent<Rigidbody2D>().mass = 0.03f;
            cape.capePoints[19].AddComponent<TailMover>().tailParts = new List<GameObject>();
            cape.capePoints[19].AddComponent<PoisonGiver>();
            cape.capePoints[19].GetComponent<TailMover>().body = person.Limbs[3].gameObject;
            cape.capePoints[19].AddComponent<PolygonCollider2D>();
            Destroy(cape.capePoints[19].GetComponent<CircleCollider2D>());

            foreach (var point in cape.capePoints)
            {
                if (point.GetComponent<TailMover>())
                {
                    foreach (var point2 in cape.capePoints)
                    {
                        point.GetComponent<TailMover>().tailParts.Add(point2);
                    }
                }
            }
            for (int i = 0; i < cape.numberOfPoints - 1; i++)
            {
                DistanceJoint2D joint = cape.capePoints[i].AddComponent<DistanceJoint2D>();
                joint.connectedBody = cape.capePoints[i + 1].GetComponent<Rigidbody2D>();
                cape.capePoints[i + 1].GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
                joint.autoConfigureDistance = false;
                joint.maxDistanceOnly = true;
                joint.distance = cape.pointSpacing * cape.sizeMultiplier;
            }

            return cape;
        }

        public void Update()
        {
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

        public void OnDestroy()
        {
            Destroy(lineRenderer);

            foreach (var points in capePoints)
            {
                Destroy(points);
            }
        }
    }

    public class PumpkinLauncher : MonoBehaviour, Mod.ModAPIPlus.IUse2
    {
        public Vector2 barrelPosition;

        public Vector2 barrelDirection;

        private Rigidbody2D rb;

        private PhysicalBehaviour phys;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            phys = GetComponent<PhysicalBehaviour>();
        }

        public void Use2()
        {
            if (base.enabled)
            {
                Launch();
            }
        }

        public void Launch()
        {
            StartCoroutine(LaunchRoutine());
        }

        private IEnumerator LaunchRoutine()
        {
            yield return new WaitForFixedUpdate();
            Quaternion rotation = ((base.transform.lossyScale.x < 0f) ? (Quaternion.Euler(0f, 0f, 180f) * base.transform.rotation) : base.transform.rotation);
            GameObject gameObject;
            PhysicalBehaviour component;
            gameObject = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("[Nova's Spider-Man Mod] Pumpkin Bomb").Prefab, GetBarrelPosition(), rotation);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("[Nova's Spider-Man Mod] Pumpkin Bomb"), gameObject);

            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), GetComponent<Collider2D>(), true);

            gameObject.GetComponent<StickyGrenadeBehaviour>().Explosive.Activate();
            component = gameObject.GetComponent<PhysicalBehaviour>();

            if ((bool)component)
            {
                if (component.SimulateTemperature && (bool)phys && phys.SimulateTemperature)
                {
                    component.Temperature = phys.Temperature;
                }

                component.rigidbody.AddForce(GetBarrelDirection() * 0.3f, ForceMode2D.Impulse);
            }
        }

        public Vector2 GetBarrelPosition()
        {
            return base.transform.TransformPoint(barrelPosition);
        }

        public Vector2 GetBarrelDirection()
        {
            return base.transform.TransformDirection(barrelDirection) * base.transform.localScale.x;
        }
    }

    public class Glider : MonoBehaviour, Messages.IUse
    {
        public bool InFlight = false;

        public PersonBehaviour person;
        float ogbasestrength = 8.5f;
        public DistanceJoint2D springJoint;
        public DistanceJoint2D springJoint2;
        GameObject SpriteLightFlash;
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
            SpriteLightFlash.transform.parent = transform;
            SpriteLightFlash.transform.localPosition = new Vector3(-0.5f, 0.08f, 0);

            SpriteLightFlash.transform.localScale = SpriteLightFlash.transform.localScale.x < 0 ? new Vector3(-0.5f, 0.3f, 0.4f) : new Vector3(0.5f, 0.3f, 0.4f);

        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (person == null && InFlight)
            {
                if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb) && col.gameObject.name.Contains("Foot"))
                {
                    person = limb.Person;
                    springJoint = person.Limbs[6].gameObject.AddComponent<DistanceJoint2D>();
                    springJoint.connectedBody = gameObject.GetComponent<Rigidbody2D>();
                    springJoint.autoConfigureConnectedAnchor = false;
                    springJoint.autoConfigureDistance = false;
                    springJoint.distance = 0;
                    springJoint.connectedAnchor = new Vector2(0.3f, 0.2f);

                    springJoint2 = person.Limbs[9].gameObject.AddComponent<DistanceJoint2D>();
                    springJoint2.connectedBody = gameObject.GetComponent<Rigidbody2D>();
                    springJoint2.autoConfigureConnectedAnchor = false;
                    springJoint2.autoConfigureDistance = false;
                    springJoint2.distance = 0;
                    springJoint2.connectedAnchor = new Vector2(-0.3f, 0.2f);

                }
            }
        }

        public void FixedUpdate()
        {
            if (InFlight)
            {
                if (person != null)
                {
                    if (!person.IsAlive())
                        StopFlying();
                }

                GetComponent<Rigidbody2D>().mass = 1.5f;
                GetComponent<Rigidbody2D>().gravityScale = 0;
                GetComponent<Rigidbody2D>().angularVelocity *= 0.98f;
                GetComponent<Rigidbody2D>().velocity *= 0.95f;
                float num4 = gameObject.GetComponent<PhysicalBehaviour>().rigidbody.mass / 1.5f;
                float num5 = 3 * Mathf.Clamp(gameObject.GetComponent<PhysicalBehaviour>().Charge, 1f, 5f) * num4 * num4;
                gameObject.GetComponent<PhysicalBehaviour>().rigidbody.angularVelocity *= Mathf.Pow(0.5f, 1f);
                gameObject.GetComponent<Rigidbody2D>().AddTorque(Mathf.DeltaAngle(transform.eulerAngles.z, 0f) * num5);
                if (person != null)
                {
                    person.OverridePoseIndex = 8;
                    if (person.TryGetComponent<SuperMass>(out var mass))
                        mass.DisablePower();
                    foreach (var limb in person.Limbs)
                    {
                        Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), GetComponent<Collider2D>(), true);
                        if (limb.name.Contains("Arm") || limb.name.Contains("Leg") || limb.name.Contains("Foot"))
                        {
                            limb.BaseStrength = 0;
                        }
                        limb.GetComponent<Rigidbody2D>().gravityScale = 0;

                        if (limb.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
                        {
                            limb.GetComponent<Rigidbody2D>().angularVelocity *= 0.98f;
                            limb.GetComponent<Rigidbody2D>().velocity *= 0.93f;
                            if (limb.name.Contains("Body") || limb.name.Contains("Foot"))
                            {
                                float num2 = limb.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.mass / 1.5f;
                                float num3 = 15 * Mathf.Clamp(limb.gameObject.GetComponent<PhysicalBehaviour>().Charge, 1f, 5f) * num2 * num2;
                                limb.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.angularVelocity *= Mathf.Pow(0.5f, 1f);
                                limb.gameObject.GetComponent<Rigidbody2D>().AddTorque(Mathf.DeltaAngle(limb.transform.eulerAngles.z, 0f) * num3);
                            }
                        }
                    }
                }
            }
        }

        public void StopFlying()
        {
            InFlight = false;
            SpriteLightFlash.GetComponent<ParticleSystem>().Stop();
            GetComponent<Rigidbody2D>().gravityScale = GetComponent<PhysicalBehaviour>().InitialGravityScale;
            if (person != null)
            {
                person.OverridePoseIndex = -1;
                if (person.TryGetComponent<SuperMass>(out var mass))
                    mass.EnablePower();
                foreach (var limb in person.Limbs)
                {
                    Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), GetComponent<Collider2D>(), false);
                    if (limb.name.Contains("Arm") || limb.name.Contains("Leg") || limb.name.Contains("Foot"))
                    {
                        limb.BaseStrength = ogbasestrength;
                    }
                    limb.GetComponent<Rigidbody2D>().gravityScale = limb.PhysicalBehaviour.InitialGravityScale;
                }


                person = null;
                Destroy(springJoint);
                Destroy(springJoint2);
            }
        }

        public void StartFlying()
        {
            if (!InFlight)
            {
                SpriteLightFlash.GetComponent<ParticleSystem>().Play();
                InFlight = true;
                if (person != null)
                {
                    person.OverridePoseIndex = 8;
                    if (person.TryGetComponent<SuperMass>(out var mass))
                        mass.DisablePower();
                    foreach (var limb in person.Limbs)
                    {
                        if (limb.name.Contains("Arm") || limb.name.Contains("Leg") || limb.name.Contains("Foot"))
                        {
                            limb.BaseStrength = 0;
                        }
                        limb.GetComponent<Rigidbody2D>().gravityScale = 0;
                    }
                }
            }
        }

        public void Use(ActivationPropagation activation)
        {
            if (!InFlight)
            {
                StartFlying();
            }
            else
            {
                StopFlying();
            }
        }

    }


    public class AlternateMouseActivator : MonoBehaviour
    {
        public void Update()
        {
            if (InputSystem.Down("NovaKeyActivation"))
            {
                HashSet<GameObject> activatedThirdChildren = new HashSet<GameObject>();

                if (SelectionController.Main.CurrentlyUnderMouse != null)
                {
                    var underMouse = SelectionController.Main.CurrentlyUnderMouse;
                    if (underMouse.TryGetComponent<LimbBehaviour>(out var limb) && limb.name.Contains("LowerLeg"))
                    {
                        Transform thirdChild = underMouse.transform.parent.GetChild(2);
                        if (activatedThirdChildren.Add(thirdChild.gameObject) && !SelectionController.Main.SelectedObjects.Contains(thirdChild.GetComponent<PhysicalBehaviour>()))
                        {
                            foreach (var comp in thirdChild.GetComponents<MonoBehaviour>())
                            {
                                if (comp is Mod.ModAPIPlus.IUse2 us)
                                {
                                    us.Use2();
                                }
                            }
                        }
                    }

                    foreach (var comp in underMouse.GetComponents<MonoBehaviour>())
                    {
                        if (comp is Mod.ModAPIPlus.IUse2 us &&
                            !(underMouse.TryGetComponent<LimbBehaviour>(out var lb) && lb.name.Contains("LowerLeg")))
                        {
                            us.Use2();
                        }
                    }
                }

                foreach (var hit in SelectionController.Main.SelectedObjects)
                {
                    if (hit.TryGetComponent<LimbBehaviour>(out var limb) && limb.name.Contains("LowerLeg"))
                    {
                        Transform thirdChild = hit.transform.parent.GetChild(2);
                        if (activatedThirdChildren.Add(thirdChild.gameObject) && !SelectionController.Main.SelectedObjects.Contains(thirdChild.GetComponent<PhysicalBehaviour>()))
                        {
                            foreach (var comp in thirdChild.GetComponents<MonoBehaviour>())
                            {
                                if (comp is Mod.ModAPIPlus.IUse2 us)
                                {
                                    us.Use2();
                                }
                            }
                        }
                    }

                    foreach (var comp in hit.GetComponents<MonoBehaviour>())
                    {
                        if (comp is Mod.ModAPIPlus.IUse2 us &&
                            !(hit.TryGetComponent<LimbBehaviour>(out var lb) && lb.name.Contains("LowerLeg")) && hit != SelectionController.Main.CurrentlyUnderMouse)
                        {
                            us.Use2();
                        }
                    }
                }
            }

            if (InputSystem.Down("NovaSwapActivation"))
            {
                HashSet<GameObject> activatedThirdChildren = new HashSet<GameObject>();

                if (SelectionController.Main.CurrentlyUnderMouse != null)
                {
                    var underMouse = SelectionController.Main.CurrentlyUnderMouse;
                    if (underMouse.TryGetComponent<LimbBehaviour>(out var limb) && limb.name.Contains("LowerLeg"))
                    {
                        Transform thirdChild = underMouse.transform.parent.GetChild(2);
                        if (activatedThirdChildren.Add(thirdChild.gameObject) && !SelectionController.Main.SelectedObjects.Contains(thirdChild.GetComponent<PhysicalBehaviour>()))
                        {
                            foreach (var comp in thirdChild.GetComponents<MonoBehaviour>())
                            {
                                if (comp is Mod.ModAPIPlus.ISwap us)
                                {
                                    us.Swap();
                                }
                            }
                        }
                    }

                    foreach (var comp in underMouse.GetComponents<MonoBehaviour>())
                    {
                        if (comp is Mod.ModAPIPlus.ISwap us &&
                            !(underMouse.TryGetComponent<LimbBehaviour>(out var lb) && lb.name.Contains("LowerLeg")))
                        {
                            us.Swap();
                        }
                    }
                }

                foreach (var hit in SelectionController.Main.SelectedObjects)
                {
                    if (hit.TryGetComponent<LimbBehaviour>(out var limb) && limb.name.Contains("LowerLeg"))
                    {
                        Transform thirdChild = hit.transform.parent.GetChild(2);
                        if (activatedThirdChildren.Add(thirdChild.gameObject) && !SelectionController.Main.SelectedObjects.Contains(thirdChild.GetComponent<PhysicalBehaviour>()))
                        {
                            foreach (var comp in thirdChild.GetComponents<MonoBehaviour>())
                            {
                                if (comp is Mod.ModAPIPlus.ISwap us)
                                {
                                    us.Swap();
                                }
                            }
                        }
                    }

                    foreach (var comp in hit.GetComponents<MonoBehaviour>())
                    {
                        if (comp is Mod.ModAPIPlus.ISwap us &&
                            !(hit.TryGetComponent<LimbBehaviour>(out var lb) && lb.name.Contains("LowerLeg")) && hit != SelectionController.Main.CurrentlyUnderMouse)
                        {
                            us.Swap();
                        }
                    }
                }
            }
        }
    }

    public class Teleport : Power, Messages.IUse
    {
        public Teleportation teleportation;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Teleport>();
            power.Name = "Teleportation";
            power.Description = "Activate the user's Head to allow them to teleport to the location of your mouse cursor when left click is pressed";
            power.icon = icon;

            power.targetLimb = TargettedLimb.Head;
            var teleportthing = new GameObject("teleportHandler" + UnityEngine.Random.Range(0, 200000));
            teleportthing.AddComponent<Teleportation>().person = Person;

            power.teleportation = teleportthing.GetComponent<Teleportation>();
            return power;
        }

        public override void Start()
        {
            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.HasJoint)
                {
                    limb.Joint.autoConfigureConnectedAnchor = false;
                }
            }
            base.Start();
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled)
                teleportation.Use();
        }

        public class Teleportation : MonoBehaviour
        {
            public bool teleporting;
            public PersonBehaviour person;
            public GameObject Smoke;

            public void Start()
            {
                Smoke = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.GetChild(0).gameObject);
                var pfx = Smoke.GetComponent<ParticleSystem>();
                pfx.playOnAwake = false;
                pfx.Stop();
                pfx.gravityModifier = 0;
                pfx.startSpeed = 0;
                pfx.startColor = new Color(0, 0.28f, 0, 0.102f);
            }

            public void Use()
            {
                ModAPI.CreateParticleEffect("Flash", person.Limbs[2].transform.position);
                Smoke.GetComponent<ParticleSystem>().Play();
                person.gameObject.SetActive(false);

                var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

                foreach (var status in limbStatusObjects)
                {
                    foreach (var limb in person.Limbs)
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

                teleporting = true;
            }

            public void Update()
            {
                Vector3 mouseScreenPosition = Input.mousePosition;
                Smoke.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, Camera.main.nearClipPlane));

                if (Input.GetKey(KeyCode.Mouse0) && teleporting)
                {
                    teleporting = false;
                    Smoke.GetComponent<ParticleSystem>().Stop();
                    CameraShakeBehaviour.main.Shake(1, person.Limbs[0].transform.position);
                    Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, Camera.main.nearClipPlane));

                    foreach (var limb in person.Limbs)
                    {
                        Vector3 newPosition = new Vector3(mouseWorldPosition.x, mouseWorldPosition.y, limb.transform.position.z);
                        limb.transform.position = newPosition;
                    }
                    person.gameObject.SetActive(true);
                    ModAPI.CreateParticleEffect("Flash", person.Limbs[2].transform.position).transform.localScale = new Vector3(2, 2, 2);
                    foreach (var limb in person.Limbs)
                    {
                        foreach (var limb2 in person.Limbs)
                        {
                            foreach (AudioSource aud in limb.GetComponents<AudioSource>())
                                aud.Stop();
                            Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), limb2.GetComponent<Collider2D>());
                        }
                    }

                    var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

                    foreach (var status in limbStatusObjects)
                    {
                        foreach (var limb in person.Limbs)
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
                }
            }

        }
    }

    public class WebWireFixer : MonoBehaviour
    {
        public float OGDistance;
        public float OGStrength;
        public SpringJoint2D springJoint;

        public void Start()
        {
            OGDistance = springJoint ? springJoint.distance : 0;
            OGStrength = springJoint ? springJoint.frequency : 1;
        }

        public void Update()
        {
            if (!springJoint)
                return;

            float currentDistance = Vector2.Distance(transform.position, springJoint.connectedAnchor);

            if (springJoint.connectedBody)
                currentDistance = Vector2.Distance(transform.position, springJoint.connectedBody.transform.TransformPoint(springJoint.connectedAnchor));

            if (currentDistance < OGDistance)
            {
                springJoint.frequency = 0.0001f;
            }
            else
                springJoint.frequency = OGStrength;
        }
    }

    public class FakeNotifDissapearer : MonoBehaviour
    {
        private float fadeSpeed = 0.8f;
        private float lastAlpha = 1f;
        public static GameObject Start;

        public static void CreateNotification(string text, Vector2 pos)
        {
            var notif = Instantiate(Start);
            notif.GetComponentInChildren<TextMeshProUGUI>().text = text;
            notif.AddComponent<FakeNotifDissapearer>();
            notif.transform.position = pos;
        }

        public void Update()
        {
            var sr = GetComponentInChildren<TextMeshProUGUI>();
            var sa = GetComponent<SpriteRenderer>();

            Color targetColor = new Color(1, 1, 1, 0);

            if (sr)
            {
                if (sr.color.a > 0.01f)
                {
                    sr.color = Color.Lerp(sr.color, targetColor, fadeSpeed * Time.unscaledDeltaTime * 10f);
                    lastAlpha = sr.color.a;
                }
                else
                {
                    Destroy(gameObject);
                }
            }
            else
            {
                if (sa.color.a > 0.01f)
                {
                    sa.color = Color.Lerp(sa.color, targetColor, fadeSpeed * Time.unscaledDeltaTime * 10f);
                    lastAlpha = sa.color.a;
                }
                else
                {
                    Destroy(gameObject);
                }
            }


        }
    }

    [SkipSerialisation]
    public class BreakWebDecal : MonoBehaviour
    {
        public GameObject webdecal;
        public Joint2D joint;

        public void Update()
        {
            if (joint == null)
            {
                Destroy(webdecal);
                Destroy(this);
            }
        }

        public void OnJointBreak2D(Joint2D jointt)
        {
            if (jointt == joint)
            {
                Destroy(webdecal);
                Destroy(this);
            }
        }
    }

    public class WebShot : MonoBehaviour
    {
        public PersonBehaviour person;
        private bool hasCollided = false;
        public Color color;

        public void Start()
        {
            if(TryGetComponent<SpriteRenderer>(out var sr))
                sr.color = color;
        }

        void JointCreated(SpringJoint2D joint)
        {
            var energyWire = joint.gameObject.AddComponent<WebWireBehaviour>();
            energyWire.WireColor = color;
            energyWire.WireMaterial = Instantiate(ModAPI.FindSpawnable("Brick").Prefab.GetComponent<SpriteRenderer>().material);
            energyWire.WireWidth = 0.055f;
            energyWire.typedJoint = joint;
            energyWire.WireMaterial.mainTexture = Mod.web.texture;
            energyWire.WireMaterial.mainTexture.wrapMode = TextureWrapMode.Repeat;
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            if (hasCollided) return;
            hasCollided = true;

            if (collision.gameObject.TryGetComponent<LimbBehaviour>(out var hitPerson))
            {
                if (hitPerson.Person != person)
                {
                    StartCoroutine(PlaySound(Mod.WebSFX[UnityEngine.Random.Range(0, Mod.WebSFX.Length)]));
                    var grappleJoint = collision.gameObject.AddComponent<SpringJoint2D>();
                    grappleJoint.anchor = new Vector2(UnityEngine.Random.Range(-0.1f, 0.1f), UnityEngine.Random.Range(-0.1f, 0.1f));
                    grappleJoint.autoConfigureDistance = false;
                    grappleJoint.dampingRatio = 0.9f;
                    grappleJoint.frequency = 3f;
                    grappleJoint.enableCollision = true;
                    grappleJoint.connectedAnchor = collision.contacts[0].point;
                    grappleJoint.distance = 0;
                    grappleJoint.breakForce = 1000 * collision.rigidbody.mass;
                    JointCreated(grappleJoint);

                    var webDecal = new GameObject("Web Decal");
                    webDecal.transform.position = collision.contacts[0].point;
                    webDecal.transform.rotation = Quaternion.Euler(0, 0, UnityEngine.Random.Range(0, 360));
                    webDecal.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.05f, 0.5f);
                    webDecal.AddComponent<DebrisComponent>();
                    var sr = webDecal.AddComponent<SpriteRenderer>();
                    sr.sprite = Mod.WebAnchor;
                    sr.sortingLayerName = "Bottom";
                    sr.sortingOrder = -1000;
                    sr.color = new Color(color.r, color.g, color.b, 0.4f);
                    var breakweb = collision.gameObject.AddComponent<BreakWebDecal>();
                    breakweb.webdecal = webDecal;
                    breakweb.joint = grappleJoint;
                    Destroy(gameObject);
                }
                else
                {
                    hasCollided = false;
                }
            }
            else if (!collision.gameObject.GetComponent<LimbBehaviour>() && !collision.gameObject.GetComponent<WebShot>())
            {
                if (collision.collider.gameObject.layer != 9)
                {
                    StartCoroutine(PlaySound(Mod.WebSFX[UnityEngine.Random.Range(0, Mod.WebSFX.Length)]));
                    Destroy(gameObject);
                }
                else
                {
                    StartCoroutine(PlaySound(Mod.WebSFX[UnityEngine.Random.Range(0, Mod.WebSFX.Length)]));
                    var grappleJoint = collision.gameObject.AddComponent<SpringJoint2D>();
                    grappleJoint.anchor = new Vector2(UnityEngine.Random.Range(-0.1f, 0.1f), UnityEngine.Random.Range(-0.1f, 0.1f));
                    grappleJoint.autoConfigureDistance = false;
                    grappleJoint.dampingRatio = 0.9f;
                    grappleJoint.frequency = 3f;
                    grappleJoint.enableCollision = true;
                    grappleJoint.connectedAnchor = collision.contacts[0].point;
                    grappleJoint.distance = 0;
                    grappleJoint.breakForce = 1000 * collision.rigidbody.mass;
                    JointCreated(grappleJoint);

                    var webDecal = new GameObject("Web Decal");
                    webDecal.transform.position = collision.contacts[0].point;
                    webDecal.transform.rotation = Quaternion.Euler(0, 0, UnityEngine.Random.Range(0, 360));
                    webDecal.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.05f, 0.5f);
                    webDecal.layer = 10;
                    webDecal.AddComponent<DebrisComponent>();
                    var sr = webDecal.AddComponent<SpriteRenderer>();
                    sr.sprite = Mod.WebAnchor;
                    sr.sortingLayerName = "Bottom";
                    sr.sortingOrder = -1000;
                    sr.color = new Color(color.r, color.g, color.b, 0.4f);
                    var breakweb = collision.gameObject.AddComponent<BreakWebDecal>();
                    breakweb.webdecal = webDecal;
                    breakweb.joint = grappleJoint;
                    Destroy(gameObject);
                }
            }
            else
            {
                hasCollided = false;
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
            sound.AddComponent<OBJDestroyer>();
            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }
    }

    public enum WebType
    {
        Normal,
        Connector,
        Grapple,
        Electric,
        Webshot,
        None
    }

    public class OBJDestroyer : MonoBehaviour
    {
        public void Start()
        {
            StartCoroutine(DestroyAfterTime(60f));
        }

        IEnumerator DestroyAfterTime(float time)
        {
            yield return new WaitForSeconds(time);
            Destroy(gameObject);
        }
    }

    public class WebSlinging : Power, Messages.IUse, Mod.ModAPIPlus.IUse2
    {
        public bool Rigid = false;
        private SpringJoint2D grappleJoint;
        private DistanceJoint2D rigidGrappleJoint;
        private Rigidbody2D rb;
        private Vector2 anchorPoint;
        private float OGDistance;
        public float OGStrength;
        public Color webColor = Color.white;
        WebType webType = WebType.Normal;
        RaycastHit2D hit;

        public void Use2()
        {
            if (!Enabled)
                return;

            int nextType = ((int)webType + 1) % Enum.GetValues(typeof(WebType)).Length;
            webType = (WebType)nextType;
            if(Settings.main.Get<bool>("SyncedWeb"))

            foreach (var web in transform.root.GetComponent<PersonBehaviour>().GetComponentsInChildren<WebSlinging>())
                if(web != this)
                    web.webType = webType;

            var text = new GameObject("WebTypeText");
            var sr = text.AddComponent<SpriteRenderer>();
            sr.sortingLayerName = "Top";
            sr.sortingOrder = 1000;
            text.transform.position = transform.position;
            text.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
            text.AddComponent<FakeNotifDissapearer>();
            if (webType == WebType.Normal)
                sr.sprite = Mod.Normal;
            else if (webType == WebType.Connector)
                sr.sprite = Mod.Connector;
            else if (webType == WebType.Grapple)
                sr.sprite = Mod.Grapple;
            else if (webType == WebType.Electric)
                sr.sprite = Mod.Electric;
            else if (webType == WebType.Webshot)
                sr.sprite = Mod.Webshot;
            else if (webType == WebType.None)
                sr.sprite = Mod.None;
        }

        public static WebSlinging SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<WebSlinging>();
            power.Name = "Webslinging";
            power.Description = "Allows the user to fire webs with the activation key.<color=\"yellow\">\nRight click to toggle web rigidity\nUse alternate activation key (typically H) to toggle web type\n Web Types: Normal, Connector, Grapple, Electric, Webshot, None";
            power.icon = icon;
            int webTypeIndex = Settings.main.Get<int>("DefaultWeb");
            power.webType = webTypeIndex == 2? WebType.Connector :
                            webTypeIndex == 3 ? WebType.Grapple :
                            webTypeIndex == 4 ? WebType.Electric :
                            webTypeIndex == 5 ? WebType.Webshot :
                            webTypeIndex == 6 ? WebType.None : WebType.Normal;

            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }
            Limb.PhysicalBehaviour.ForceNoCharge = true;
            Limb.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => !ColorpickerDialogBehaviour.IsOpen, "ToggleRigidity", "Toggle Web Rigidity", "Toggle Web Rigidity", delegate
            {
                power.Rigid = !power.Rigid;
            }));

            return power;
        }

        public void OnDestroy()
        {
            Destroy(grappleJoint);
            Destroy(rigidGrappleJoint);
        }

        public override void DisablePower()
        {
            base.DisablePower();

            if(GetComponent<Grabber>())
                GetComponent<Grabber>().enabled = true;
            
            foreach (var wire in GetComponents<WebWireBehaviour>())
            {
                Destroy(wire);
            }
            foreach (var wire in GetComponents<EnergyWireBehaviour>())
            {
                Destroy(wire);
            }
            Destroy(grappleJoint);
            Destroy(rigidGrappleJoint);
        }

        public override void EnablePower()
        {
            base.EnablePower();
            if (GetComponent<Grabber>())
                GetComponent<Grabber>().enabled = false;
        }

        public void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        void JointCreated(SpringJoint2D joint)
        {
            var energyWire = joint.gameObject.AddComponent<WebWireBehaviour>();
            energyWire.WireColor = webColor;
            energyWire.WireMaterial = Instantiate(ModAPI.FindSpawnable("Brick").Prefab.GetComponent<SpriteRenderer>().material);
            energyWire.WireWidth = 0.055f;
            energyWire.typedJoint = joint;
            energyWire.WireMaterial.mainTexture = webType == WebType.Electric ? Mod.electricWeb.texture : Mod.web.texture;
            energyWire.WireMaterial.mainTexture.wrapMode = TextureWrapMode.Repeat;
        }

        void JointCreated(DistanceJoint2D joint)
        {
            var energyWire = joint.gameObject.AddComponent<EnergyWireBehaviour>();
            energyWire.WireColor = webColor;
            energyWire.WireMaterial = Instantiate(ModAPI.FindSpawnable("Brick").Prefab.GetComponent<SpriteRenderer>().material);
            energyWire.WireWidth = 0.055f;
            energyWire.typedJoint = joint;
            energyWire.WireMaterial.mainTexture = webType == WebType.Electric ? Mod.electricWeb.texture : Mod.web.texture;
            energyWire.WireMaterial.mainTexture.wrapMode = TextureWrapMode.Repeat;
        }

        public void Use(ActivationPropagation activation)
        {
            Rigid = Settings.main.Get<bool>("RigidWebs");
            float weblength = Settings.main.Get<float>("WebLength");
            float webshotforce = Settings.main.Get<float>("WebshotForce");
            float webstrength = Settings.main.Get<int>("RigidWebStrength");

            if (webType == WebType.Webshot && Enabled)
            {
                var webshot = ModAPI.CreatePhysicalObject("Webshot", Mod.WebShot);
                webshot.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Soap");
                webshot.transform.position = transform.position + transform.up * -0.5f;
                webshot.GetComponent<Rigidbody2D>().velocity = transform.up * -webshotforce;
                webshot.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.Range(-25, 25);
                webshot.AddComponent<WebShot>();
                webshot.GetComponent<WebShot>().person = GetComponent<LimbBehaviour>().Person;
                webshot.GetComponent<WebShot>().color = webColor;
                Debug.Log(GetComponent<LimbBehaviour>().Person.name);
                webshot.AddComponent<TrailRenderer>().startColor = webColor;
                webshot.GetComponent<TrailRenderer>().endColor = webColor;
                webshot.GetComponent<TrailRenderer>().startWidth = 0.05f;
                webshot.GetComponent<TrailRenderer>().endWidth = 0.01f;
                webshot.GetComponent<TrailRenderer>().time = 0.2f;
                webshot.GetComponent<TrailRenderer>().material = ModAPI.FindSpawnable("Brick").Prefab.GetComponent<SpriteRenderer>().material;
            }

            if (grappleJoint != null || rigidGrappleJoint != null)
            {
                if (webType == WebType.Connector)
                {
                    Vector2 origin = transform.position + transform.up * -0.1f;
                    Vector2 direction = -transform.up;
                    float maxDistance = weblength;

                    RaycastHit2D hit = Physics2D.Raycast(origin, direction, maxDistance);
                    RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, maxDistance);
                    bool ishit = true;

                    foreach (var hitt in hits)
                    {
                        if (hitt.collider.TryGetComponent<LimbBehaviour>(out var limb))
                        {
                            if (limb.Person != GetComponent<LimbBehaviour>().Person)
                            {
                                hit = hitt; break;
                            }
                        }
                        else
                        {
                            hit = hitt; break;
                        }
                    }

                    if (hits == null)
                    {
                        ishit = false;
                    }

                    if (hit.collider != null && hit.rigidbody != null && !hit.collider.name.Contains("Point") && ishit == true)
                    {
                        StartCoroutine(PlaySound(Mod.WebSFX[UnityEngine.Random.Range(0, Mod.WebSFX.Length)]));
                        var connected = grappleJoint != null ? grappleJoint.connectedBody.gameObject : rigidGrappleJoint.connectedBody.gameObject;
                        if (Rigid)
                        {
                            var newrigidjoint = connected.AddComponent<DistanceJoint2D>();
                            newrigidjoint.anchor = grappleJoint != null ? grappleJoint.connectedAnchor : rigidGrappleJoint.connectedAnchor;
                            newrigidjoint.connectedBody = hit.rigidbody;
                            newrigidjoint.autoConfigureDistance = false;
                            newrigidjoint.enableCollision = true;
                            newrigidjoint.connectedAnchor = hit.rigidbody.transform.InverseTransformPoint(hit.point);
                            newrigidjoint.distance = Vector2.Distance(connected.transform.position, hit.point);
                            newrigidjoint.maxDistanceOnly = true;
                            newrigidjoint.breakForce = webstrength * hit.rigidbody.mass;
                            JointCreated(newrigidjoint);
                        }
                        else
                        {
                            var newjoint = connected.AddComponent<SpringJoint2D>();
                            connected.AddComponent<WebWireFixer>().springJoint = newjoint;
                            newjoint.anchor = grappleJoint != null ? grappleJoint.connectedAnchor : rigidGrappleJoint.connectedAnchor;
                            newjoint.connectedBody = hit.rigidbody;
                            newjoint.autoConfigureDistance = false;
                            newjoint.distance = Vector2.Distance(connected.transform.position, hit.point);
                            newjoint.dampingRatio = 0.9f;
                            newjoint.frequency = 4f;
                            newjoint.enableCollision = true;
                            newjoint.connectedAnchor = hit.rigidbody.transform.InverseTransformPoint(hit.point);
                            newjoint.breakForce = 2500 * hit.rigidbody.mass;
                            JointCreated(newjoint);
                        }
                    }
                }

                Destroy(grappleJoint);
                Destroy(rigidGrappleJoint);
                foreach (var wire in GetComponents<WebWireBehaviour>())
                {
                    Destroy(wire);
                }
                foreach (var wire in GetComponents<EnergyWireBehaviour>())
                {
                    Destroy(wire);
                }
                StartCoroutine(PlaySound(Mod.WebSFX[UnityEngine.Random.Range(0, Mod.WebSFX.Length)]));
            }
            else if (grappleJoint == null && rigidGrappleJoint == null && Enabled)
            {
                if (webType == WebType.None || webType == WebType.Webshot)
                    return;
                Vector2 origin = transform.position + transform.up * -0.1f;
                Vector2 direction = -transform.up;
                float maxDistance = weblength;

                RaycastHit2D hit = Physics2D.Raycast(origin, direction, maxDistance);
                RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, maxDistance);
                bool ishit = true;

                foreach (var hitt in hits)
                {
                    if (hitt.collider.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        if (limb.Person != GetComponent<LimbBehaviour>().Person)
                        {
                            hit = hitt; break;
                        }
                    }
                    else
                    {
                        if (hitt.collider.GetComponent<PhysicalBehaviour>())
                            hit = hitt; break;
                    }
                }

                if (hits == null)
                {
                    ishit = false;
                }

                if (hit.collider != null)
                {
                    if (hit.collider.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        if (limb.Person == GetComponent<LimbBehaviour>().Person)
                            ishit = false;
                    }
                }

                if (hit.collider != null && hit.rigidbody != null && ishit == true)
                {
                    if (hit.collider.TryGetComponent<LimbBehaviour>(out var lim))
                        if (lim.Person == GetComponent<LimbBehaviour>().Person)
                            return;
                    if (hit.collider.gameObject.layer != 9 && webType == WebType.Connector)
                        return;

                    StartCoroutine(PlaySound(Mod.WebSFX[UnityEngine.Random.Range(0, Mod.WebSFX.Length)]));

                    if (Rigid)
                    {
                        rigidGrappleJoint = gameObject.AddComponent<DistanceJoint2D>();
                        rigidGrappleJoint.anchor = new Vector2(0, -0.25f);
                        rigidGrappleJoint.connectedBody = hit.rigidbody;
                        rigidGrappleJoint.autoConfigureDistance = false;
                        rigidGrappleJoint.enableCollision = true;
                        rigidGrappleJoint.connectedAnchor = hit.rigidbody.transform.InverseTransformPoint(hit.point);
                        rigidGrappleJoint.distance = Vector2.Distance(transform.position, hit.point);
                        rigidGrappleJoint.maxDistanceOnly = true;
                        rigidGrappleJoint.breakForce = webstrength * hit.rigidbody.mass;
                        OGDistance = rigidGrappleJoint.distance;
                        JointCreated(rigidGrappleJoint);
                    }
                    else
                    {
                        grappleJoint = gameObject.AddComponent<SpringJoint2D>();
                        grappleJoint.anchor = new Vector2(0, -0.25f);
                        grappleJoint.connectedBody = hit.rigidbody;
                        grappleJoint.autoConfigureDistance = false;
                        grappleJoint.distance = Vector2.Distance(transform.position, hit.point);
                        grappleJoint.dampingRatio = 0.9f;
                        grappleJoint.frequency = 4f;
                        grappleJoint.enableCollision = true;
                        grappleJoint.connectedAnchor = hit.rigidbody.transform.InverseTransformPoint(hit.point);
                        grappleJoint.distance = Vector2.Distance(transform.position, hit.point);
                        OGDistance = grappleJoint.distance;
                        OGStrength = grappleJoint.frequency;
                        JointCreated(grappleJoint);
                    }
                }
                else
                {
                    if (webType == WebType.Connector)
                        return;

                    StartCoroutine(PlaySound(Mod.WebSFX[UnityEngine.Random.Range(0, Mod.WebSFX.Length)]));

                    if (Rigid)
                    {
                        rigidGrappleJoint = gameObject.AddComponent<DistanceJoint2D>();
                        rigidGrappleJoint.anchor = new Vector2(0, -0.25f);
                        rigidGrappleJoint.connectedAnchor = origin + direction * (maxDistance / 2);
                        rigidGrappleJoint.autoConfigureDistance = false;
                        rigidGrappleJoint.enableCollision = true;
                        rigidGrappleJoint.distance = Vector2.Distance(transform.position, origin + direction * (maxDistance / 2));
                        rigidGrappleJoint.maxDistanceOnly = true;
                        rigidGrappleJoint.breakForce = webstrength * 0.75f;
                        OGDistance = rigidGrappleJoint.distance;
                        JointCreated(rigidGrappleJoint);
                    }
                    else
                    {
                        grappleJoint = gameObject.AddComponent<SpringJoint2D>();
                        grappleJoint.anchor = new Vector2(0, -0.25f);
                        grappleJoint.connectedAnchor = origin + direction * (maxDistance / 2);
                        grappleJoint.autoConfigureDistance = false;
                        grappleJoint.dampingRatio = 0.9f;
                        grappleJoint.frequency = 4f;
                        grappleJoint.enableCollision = true;
                        grappleJoint.distance = Vector2.Distance(transform.position, origin + direction * (maxDistance / 2));
                        OGDistance = grappleJoint.distance;
                        OGStrength = grappleJoint.frequency;
                        JointCreated(grappleJoint);
                    }
                }
            }
        }

        bool didstretchsound = false;

        public IEnumerator stretch()
        {
            didstretchsound = true;
            yield return new WaitForSeconds(UnityEngine.Random.Range(1, 5));
            didstretchsound = false;
        }

        public void Update()
        {
            if (grappleJoint != null)
            {
                float currentDistance = Vector2.Distance(transform.position, grappleJoint.connectedAnchor);

                if (grappleJoint.connectedBody)
                    currentDistance = Vector2.Distance(transform.position, grappleJoint.connectedBody.transform.TransformPoint(grappleJoint.connectedAnchor));

                if (currentDistance < OGDistance)
                {
                    grappleJoint.frequency = 0.0001f;
                }
                else
                    grappleJoint.frequency = OGStrength;

                if (currentDistance > OGDistance * 1.5f || webType == WebType.Grapple)
                {
                    if (!didstretchsound)
                    {
                        StartCoroutine(PlaySound(Mod.WebStretch));
                        StartCoroutine(stretch());
                    }
                }
            }
        }

        public void FixedUpdate()
        {
            if (grappleJoint && webType == WebType.Electric && grappleJoint.connectedAnchor != null)
                grappleJoint.connectedBody.GetComponent<PhysicalBehaviour>().charge += 0.05f;

            if (rigidGrappleJoint && webType == WebType.Electric && grappleJoint.connectedAnchor != null)
                rigidGrappleJoint.connectedBody.GetComponent<PhysicalBehaviour>().charge += 0.05f;

            if (grappleJoint && webType == WebType.Grapple)
            {
                grappleJoint.distance = Mathf.Lerp(grappleJoint.distance, 0, 0.1f);
                OGDistance = grappleJoint.distance;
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
            sound.AddComponent<OBJDestroyer>();
            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }
    }

    public class WebWireBehaviour : SpringJointWireBehaviour
    {

        protected override void Created()
        {
            base.Created();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
        }
    }

    public abstract class SpringJointWireBehaviour : WireBehaviour
    {
        public float currentDistance;

        [SkipSerialisation]
        public SpringJoint2D typedJoint;

        protected virtual void Start()
        {
            if (!typedJoint)
            {
                typedJoint = base.gameObject.AddComponent<SpringJoint2D>();
                untypedJoint = typedJoint;
                typedJoint.autoConfigureConnectedAnchor = false;
                typedJoint.enableCollision = true;
                typedJoint.autoConfigureDistance = false;
                if ((bool)otherPhysicalBehaviour)
                {
                    typedJoint.connectedBody = otherPhysicalBehaviour.rigidbody;
                }

                if ((bool)typedJoint.connectedBody)
                {
                    typedJoint.connectedAnchor = currentConnectedAnchor;
                }
                else
                {
                    typedJoint.connectedAnchor = base.transform.root.TransformPoint(currentConnectedAnchor);
                }

                typedJoint.anchor = currentAnchor;
                typedJoint.distance = currentDistance;
                if (!float.IsInfinity(currentBreakingForce))
                {
                    typedJoint.breakForce = currentBreakingForce;
                }

                WireMaterial = Resources.Load<Material>("Materials/" + WireMaterialName);
                typedJoint.autoConfigureDistance = true;
            }
            else
            {
                untypedJoint = typedJoint;
                currentAnchor = typedJoint.anchor;
                currentDistance = typedJoint.distance;
                currentBreakingForce = typedJoint.breakForce;
                if ((bool)typedJoint.connectedBody)
                {
                    currentConnectedAnchor = typedJoint.connectedAnchor;
                }
                else
                {
                    currentConnectedAnchor = base.transform.root.InverseTransformPoint(typedJoint.connectedAnchor);
                }

                if (!WireMaterial)
                {
                    WireMaterial = Resources.Load<Material>("Materials/" + WireMaterialName);
                }

                WireMaterialName = (WireMaterial ? WireMaterial.name : WireMaterialName);
            }

            Initialise();
        }

        protected virtual void CalculateParabola(Vector3 pointA, Vector3 pointB, int vertexCount, ref Vector3[] vertices)
        {
            if (vertexCount > 1)
            {
                float num = typedJoint.distance * typedJoint.distance;
                float num2 = Mathf.Pow(1f - (pointA - pointB).sqrMagnitude / num, 0.65f) * typedJoint.distance / 2f;
                for (int i = 0; i < vertexCount; i++)
                {
                    float num3 = (float)i / (float)vertexCount;
                    Vector3 vector = Vector3.Lerp(pointA, pointB, num3);
                    if (num2 > float.Epsilon)
                    {
                        vector.y += ParabolaFunction(num3) * num2;
                    }

                    vertices[i] = vector;
                }
            }

            vertices[0] = pointA;
            vertices[vertexCount] = pointB;
        }

        protected override void Update()
        {
            base.Update();
            if (!shouldIgnoreUpdate)
            {
                Vector3 pointA = base.transform.TransformPoint(untypedJoint.anchor);
                Vector3 pointB = ((!untypedJoint.connectedBody) ? ((Vector3)untypedJoint.connectedAnchor) : untypedJoint.connectedBody.transform.TransformPoint(untypedJoint.connectedAnchor));
                CalculateParabola(pointA, pointB, GetVertexCount(), ref vertices);
                if ((bool)lineChild)
                {
                    lineRenderer.SetPositions(vertices);
                }

            }
        }

        [Obsolete]
        private void CalculateEdgeCollider()
        {
            for (int i = 0; i < vertices.Length; i++)
            {
                points2d[i] = GetComponent<Collider>().transform.InverseTransformPoint(vertices[i]);
            }

            base.EdgeCollider.points = points2d;
            base.EdgeCollider.edgeRadius = WireWidth / 1.5f;
        }

        private float ParabolaFunction(float x)
        {
            return Utils.Cosh(2f * x * 1.316958f - 1.316958f) - 2f;
        }

        public override void OnUserDelete()
        {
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

    public class Throwable : MonoBehaviour, Messages.IOnDrop
    {
        private Rigidbody2D rigidbody;
        private float additionalForce = 35f;
        public UnityEvent OnThrow;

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
            OnThrow?.Invoke();
            var rotation = Quaternion.LookRotation(Vector3.forward, direction);
            transform.rotation = rotation;
            rigidbody.AddForce(force, ForceMode2D.Impulse);
        }

        public void OnDrop(GripBehaviour Gripper)
        {
            Throw(-Gripper.transform.up);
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
                        if (CameraShakeBehaviour.main != null)
                        {
                            CameraShakeBehaviour.main.Shake(col.relativeVelocity.magnitude * 0.1f, col.contacts[0].point, 1);
                        }
                        ModAPI.CreateParticleEffect("Vapor", col.contacts[0].point);
                    }

                    if (col.collider != null && col.collider.gameObject != null && col.collider.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        limb.Damage(col.relativeVelocity.magnitude * strength);
                        if (col.relativeVelocity.magnitude > 10 / strength)
                        {
                            var effect = ModAPI.CreateParticleEffect("BloodExplosion", col.contacts[0].point);
                            var ps = effect != null ? effect.GetComponent<ParticleSystem>() : null;
                            if (ps != null && limb.CirculationBehaviour != null)
                            {
                                ps.startColor = limb.CirculationBehaviour.GetComputedColor();
                            }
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
            power.Description = "Allows the user to fight with their limbs. \n<color=\"yellow\">When the arms or feet of the user hit an object, it will be knocked back slightly and inflict damage upon it if living";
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

    public class SlowHealing : Power
    {
        public bool immortal = false;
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

        public static Power SetPower(PersonBehaviour Personb, Sprite icon, bool immortal = false)
        {
            var power = Personb.gameObject.AddComponent<SlowHealing>();
            power.person = Personb;
            power.icon = icon;
            power.Name = "Slow Healing";
            power.Description = "Allows the user to heal their wounds and restore their health at a slow rate\n<color=\"yellow\">Heals most damage slowly, heals heart attacks, brain damage, but not bone breakage, it is similar to the speed healing power but much slower and weaker.</color>";
            power.targetLimb = TargettedLimb.Internal;
            power.immortal = immortal;
            foreach (var limb in Personb.Limbs)
            {
                limb.ImpactDamageMultiplier /= 5f;
                limb.ImpactPainMultiplier /= 5f;
            }
            return power;
        }

        public void FixedUpdate()
        {
            if (!person.IsAlive() && !immortal || Enabled == false)
            {
                return;
            }
            person.AdrenalineLevel = 100;
            person.PainLevel = 0;
            person.Braindead = false;
            person.BrainDamagedTime = 0;
            person.BrainDamaged = false;
            person.Heartbeat = 100f;
            if (!onCooldown)
            {
                foreach (var limb in person.Limbs)
                {
                    if (limb.CirculationBehaviour.GetAmountOfBlood() < 1)
                        limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("BLOOD"), .001f);
                    limb.Numbness = 0;
                    limb.LungsPunctured = false;
                    limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                    limb.CirculationBehaviour.BloodFlow = 100f;
                    limb.Health = Mathf.Lerp(limb.Health, limb.InitialHealth, 0.0001f);
                    float factor = Mathf.Pow(0.8f, Time.deltaTime);
                    limb.Numbness = 0f;
                    person.Consciousness = 1;
                    person.OxygenLevel = 1;
                    limb.PhysicalBehaviour.BurnProgress -= Time.deltaTime * 0.6f;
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

    public class SpeedHealing : Power
    {
        public bool immortal = false;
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

        public static Power SetPower(PersonBehaviour Personb, Sprite icon, bool immortal = false)
        {
            var power = Personb.gameObject.AddComponent<SpeedHealing>();
            power.person = Personb;
            power.icon = icon;
            power.Name = "Speed Healing";
            power.Description = "Allows the user to heal their wounds and restore their health at an accelerated rate\n<color=\"yellow\">Heals all damage, including heart attacks, brain damage, and bone breakage, it is similar to the mending syringe but less potent</color>";
            power.targetLimb = TargettedLimb.Internal;
            power.immortal = immortal;
            foreach (var limb in Personb.Limbs)
            {
                limb.ImpactDamageMultiplier /= 15f;
                limb.ImpactPainMultiplier /= 15f;
            }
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
            if (!person.IsAlive() && !immortal || Enabled == false)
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
                if (limb.CirculationBehaviour.GetAmountOfBlood() < 1)
                    limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("BLOOD"), .01f);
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
        public float originalStrength;

        public Limbs(LimbBehaviour limbb, float mass, float stength)
        {
            limb = limbb;
            originalMass = mass;
            originalStrength = stength;
        }
    }

    public class SuperMass : Power
    {
        public List<Limbs> limbs = new List<Limbs>();
        bool firstStart = true;
        public float NewMass = 0.5f;
        bool changeMass = true;
        public IEnumerator ChangeMassAfterSeconds()
        {
            yield return new WaitForSeconds(0.1f);

            if (firstStart)
            {
                firstStart = false;
                foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
                {
                    if (limb.GetComponent<Rigidbody2D>())
                    {
                        limbs.Add(new Limbs(limb, limb.GetComponent<Rigidbody2D>().mass, limb.BaseStrength));
                    }
                }
            }

            foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
            {
                if (changeMass)
                    limb.BaseStrength *= NewMass * 0.25f;

                if (limb.GetComponent<Rigidbody2D>())
                    limb.GetComponent<Rigidbody2D>().mass = NewMass;
            }
        }

        public static Power SetPower(PersonBehaviour Person, Sprite icon, float newMass = 0.5f, bool changeMass = false)
        {
            var power = Person.gameObject.AddComponent<SuperMass>();
            power.Name = "Strength";
            power.Description = "Allows the user to become stronger, increasing the mass of their limbs and making them more powerful. \n<color=\"yellow\">This only increases mass of the human to make moving or damaging it with other objects harder, when disabled the user will return to their original mass.</color>";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Internal;
            power.NewMass = newMass;
            power.changeMass = changeMass;
            int damdamp = Settings.main.Get<int>("DamDamp");

            foreach (var limb in Person.Limbs)
            {
                limb.ImpactDamageMultiplier /= damdamp * newMass;
                limb.ImpactPainMultiplier /= damdamp * newMass;
            }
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
                        if (changeMass)
                            limb.limb.BaseStrength = limb.originalStrength;

                        if (limbb.GetComponent<Rigidbody2D>())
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
                        limbs.Add(new Limbs(limb, limb.GetComponent<Rigidbody2D>().mass, limb.BaseStrength));
                    }
                }
            }

            StartCoroutine(ChangeMassAfterSeconds());
        }

    }

    public class DynamicCape : MonoBehaviour
    {
        public Vector3 offset = Vector3.zero;

        public float sizeMultiplier = 1.0f;

        public Texture2D capeTexture;

        public float pixelsPerUnit = 100f;

        private LineRenderer _lineRenderer;
        private GameObject[] _capePoints;

        public static void CreateCapeForPerson(PersonBehaviour person, LimbBehaviour limb, Texture2D capeTex, Vector3 attachOffset, float sizeMultiplier = 1f, float ppu = 35f)
        {
            var cape = limb.gameObject.AddComponent<DynamicCape>();
            cape.capeTexture = capeTex;
            cape.offset = attachOffset;
            cape.sizeMultiplier = sizeMultiplier;
            cape.pixelsPerUnit = ppu;

            int pixelCount = capeTex != null ? capeTex.height : 20;
            cape._capePoints = new GameObject[pixelCount];

            var lr = cape.gameObject.AddComponent<LineRenderer>();
            cape._lineRenderer = lr;
            lr.useWorldSpace = false;
            lr.alignment = LineAlignment.View;
            lr.textureMode = LineTextureMode.Tile;
            lr.startWidth = 0.25f * sizeMultiplier;
            lr.endWidth = 0.25f * sizeMultiplier;
            lr.positionCount = (pixelCount - 1) * 10 + 1;
            lr.sortingLayerName = limb.GetComponent<SpriteRenderer>().sortingLayerName;
            lr.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var mat = new Material(Shader.Find("Sprites/Default"));
            if (capeTex != null)
            {
                mat.mainTexture = capeTex;

                float spacing = (1f / pixelCount) * sizeMultiplier;
                float worldLen = spacing * (pixelCount - 1);

                float texWorldH = capeTex.height / cape.pixelsPerUnit;

                float tileCountY = worldLen / texWorldH;

                mat.mainTextureScale = new Vector2(1f, tileCountY);

                lr.material = mat;
                lr.startColor = Color.white;
                lr.endColor = Color.white;
            }
            else
            {
                lr.material = mat;
                lr.startColor = lr.endColor = Color.red;
            }

            float pointSpacing = (1f / pixelCount) * sizeMultiplier;
            for (int i = 0; i < pixelCount; i++)
            {
                var go = new GameObject($"CapePoint_{i}");
                go.transform.parent = cape.transform;
                go.transform.localPosition = cape.offset + Vector3.down * pointSpacing * i;

                var rb = go.AddComponent<Rigidbody2D>();
                rb.gravityScale = 1f;
                rb.mass = 0.001f;
                rb.drag = 1.2f;
                rb.interpolation = RigidbodyInterpolation2D.Interpolate;

                var col = go.AddComponent<CircleCollider2D>();
                col.radius = 0.05f * sizeMultiplier;

                cape._capePoints[i] = go;
            }

            var rootBody = cape.GetComponent<Rigidbody2D>();
            if (rootBody != null)
            {
                var fj = cape._capePoints[0].AddComponent<FixedJoint2D>();
                fj.connectedBody = rootBody;
                fj.autoConfigureConnectedAnchor = false;
            }

            for (int i = 0; i < pixelCount - 1; i++)
            {
                var dj = cape._capePoints[i].AddComponent<DistanceJoint2D>();
                dj.connectedBody = cape._capePoints[i + 1].GetComponent<Rigidbody2D>();
                dj.autoConfigureDistance = false;
                dj.distance = pointSpacing;
            }
        }

        void Update()
        {
            if (_capePoints == null || _capePoints.Length < 2) return;

            int pts = _capePoints.Length;
            int stepsPerSeg = 10;
            int totalPos = (pts - 1) * stepsPerSeg + 1;
            Vector3[] positions = new Vector3[totalPos];

            for (int i = 0; i < pts - 1; i++)
            {
                Vector3 p0 = (i > 0) ? _capePoints[i - 1].transform.localPosition : _capePoints[i].transform.localPosition;
                Vector3 p1 = _capePoints[i].transform.localPosition;
                Vector3 p2 = _capePoints[i + 1].transform.localPosition;
                Vector3 p3 = (i < pts - 2) ? _capePoints[i + 2].transform.localPosition : _capePoints[i + 1].transform.localPosition;

                for (int j = 0; j < stepsPerSeg; j++)
                {
                    float t = j / (float)stepsPerSeg;
                    positions[i * stepsPerSeg + j] = 0.5f * (
                        (2f * p1) +
                        (-p0 + p2) * t +
                        (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t +
                        (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t
                    );
                }
            }

            positions[totalPos - 1] = _capePoints[pts - 1].transform.localPosition;

            _lineRenderer.positionCount = totalPos;
            _lineRenderer.SetPositions(positions);

            _lineRenderer.widthMultiplier = transform.root.localScale.x < 0 ? -1f : 1f;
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

    public class SkinsDictionary
    {
        public List<Sprite> icons = new List<Sprite>();
        public string characterName;
    }

    public class SubcategorySpawnableEnabler : MonoBehaviour
    {
        public bool Open = false;
        public List<GameObject> spawnables = new List<GameObject>();

        public void OnEnable()
        {
            foreach (var spawn in spawnables)
            {
                spawn.SetActive(Open);
            }
        }

        public void Update()
        {
            foreach (var spawn in spawnables)
            {
                spawn.SetActive(Open);
                spawn.SetActive(Open);
                spawn.SetActive(Open);
                spawn.SetActive(Open);
                spawn.SetActive(Open);
                spawn.SetActive(Open);
                spawn.SetActive(Open);
                spawn.SetActive(Open);
            }
        }
    }

    public class CategoryButtonEditor : MonoBehaviour
    {
        public ItemButtonBehaviour GetIcon(string spawnableAsset)
        {
            foreach (ItemButtonBehaviour item in GameObject.FindObjectsOfType<ItemButtonBehaviour>(true)) { if (item.Item != null) if (item.Item.name == spawnableAsset) return item; }
            return null;
        }

        public List<ItemButtonBehaviour> GetIconsByOrderOverride(string subcategory)
        {
            List<ItemButtonBehaviour> items = new List<ItemButtonBehaviour>();
            foreach (ItemButtonBehaviour item in GameObject.FindObjectsOfType<ItemButtonBehaviour>(true)) { if (item.Item != null) if (item.Item.NameToOrderBy.Contains(subcategory)) items.Add(item); }
            return items;
        }

        public void Start()
        {
            foreach (var name in Mod.skinsIcons)
            {
                if (GetIcon(name.characterName) != null)
                {
                    if (!GetIcon(name.characterName).GetComponent<SkinIconChanger>())
                        GetIcon(name.characterName).gameObject.AddComponent<SkinIconChanger>().icons = name.icons;
                }
            }
        }
    }

    public class SkinIconChanger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public List<Sprite> icons = new List<Sprite>();
        public Image targetImage;

        private bool hovering = false;
        private float timer = 0f;
        private int currentIndex = 0;

        public void Start()
        {
            targetImage = GetComponent<Image>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovering = true;
            timer = 0f;
        }

        public void OnPointerClick(PointerEventData eventData)
        {

        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovering = false;
            timer = 0f;
        }

        public void Update()
        {
            if (!hovering || icons.Count == 0 || targetImage == null)
                return;

            timer += Time.unscaledDeltaTime;

            if (timer >= 1f)
            {
                timer = 0f;

                currentIndex = (currentIndex + 1) % icons.Count;
                targetImage.sprite = icons[currentIndex];
            }
        }
    }

    public enum AnimationType
    {
        Random,
        CircleOut,
        CircleIn,
        TopToBottom,
        BottomToTop,
        LeftToRight,
        RightToLeft,
        HorizontalMiddle,
        VerticalMiddle
    }

    public class SpriteMergerAnimatorAdvanced : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private Texture2D baseTexture;
        private List<Texture2D> overlayTextures;
        private List<List<Vector2Int>> orderedPixelsLayers;
        private Material material;

        private Texture2D centeredFleshTex;
        private Texture2D centeredBoneTex;
        private Texture2D centeredDamageTex;

        private Rect finalRect;
        private bool removeExcessTransparent;
        private bool randomizeSpread;
        private AnimationType animationType;
        private float layerSpreadDuration;
        private int layerCount;

        public UnityEvent OnAnimationComplete = new UnityEvent();

        private Color bruiseColor;
        private Color secondBruiseColor;
        private Color thirdBruiseColor;
        private Color zombie;
        private Color glowColour;
        private Color freezeColour;
        private Color electroBoneColour;
        private Color bloodColor;

        private List<List<Vector2Int>> GroupPixelsByLayer(List<Vector2Int> pixels, AnimationType type, int width, int height)
        {
            var layers = new List<List<Vector2Int>>();
            Vector2 center = new Vector2(width / 2f, height / 2f);

            foreach (var pixel in pixels)
            {
                int layerIdx = 0;
                switch (type)
                {
                    case AnimationType.CircleOut:
                        layerIdx = Mathf.RoundToInt(Vector2.Distance(center, pixel));
                        break;
                    case AnimationType.CircleIn:
                        layerIdx = Mathf.RoundToInt(Vector2.Distance(center, pixel));
                        layerIdx = (int)center.x + (int)center.y - layerIdx;
                        break;
                    case AnimationType.TopToBottom:
                        layerIdx = pixel.y;
                        break;
                    case AnimationType.BottomToTop:
                        layerIdx = height - pixel.y - 1;
                        break;
                    case AnimationType.LeftToRight:
                        layerIdx = pixel.x;
                        break;
                    case AnimationType.RightToLeft:
                        layerIdx = width - pixel.x - 1;
                        break;
                    case AnimationType.VerticalMiddle:
                        layerIdx = Mathf.RoundToInt(Mathf.Abs(pixel.x - center.x));
                        break;
                    case AnimationType.HorizontalMiddle:
                        layerIdx = Mathf.RoundToInt(Mathf.Abs(pixel.y - center.y));
                        break;
                    case AnimationType.Random:
                    default:
                        layerIdx = 0;
                        break;
                }
                while (layers.Count <= layerIdx)
                    layers.Add(new List<Vector2Int>());
                layers[layerIdx].Add(pixel);
            }
            return layers;
        }

        private List<List<Vector2Int>> GetPixelsOrderedLayers(Texture2D overlay, Texture2D baseTex, bool removeExcessTransparent, AnimationType type, bool randomize)
        {
            int width = overlay.width;
            int height = overlay.height;
            var pixels = new List<Vector2Int>();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color overlayPixel = overlay.GetPixel(x, y);
                    Color basePixel = baseTex.GetPixel(x, y);
                    if (overlayPixel.a > 0 || (removeExcessTransparent && basePixel.a > 0))
                    {
                        pixels.Add(new Vector2Int(x, y));
                    }
                }
            }

            var layers = GroupPixelsByLayer(pixels, type, width, height);

            if (randomize)
            {
                System.Random rng = new System.Random();
                for (int i = 0; i < layers.Count; i++)
                {
                    layers[i] = layers[i].OrderBy(p => rng.Next()).ToList();
                }
            }
            return layers;
        }

        public void Initialize(
            Sprite baseSprite,
            List<Sprite> overlaySprites,
            Material material,
            bool removeExcessTransparent = true,
            float durationSeconds = 2f,
            AnimationType animationType = AnimationType.TopToBottom,
            bool randomizeSpread = true,
            int pixelLayersPerOverlay = 1
        )
        {
            Debug.Log(1);
            spriteRenderer = GetComponent<SpriteRenderer>();
            this.material = material;
            Debug.Log(2);
            this.removeExcessTransparent = removeExcessTransparent;
            this.randomizeSpread = randomizeSpread;
            Debug.Log(3);
            this.animationType = animationType;
            this.layerCount = overlaySprites.Count;
            Debug.Log(4);
            bruiseColor = material.GetColor("_BruiseColor");
            secondBruiseColor = material.GetColor("_SecondBruiseColor");
            thirdBruiseColor = material.GetColor("_ThirdBruiseColor");
            zombie = material.GetColor("_Zombie");
            glowColour = material.GetColor("_GlowColour");
            freezeColour = material.GetColor("_FreezeColour");
            electroBoneColour = material.GetColor("_ElectroBoneColour");
            bloodColor = material.GetColor("_BloodColor");
            int finalWidth = (int)baseSprite.rect.width;
            int finalHeight = (int)baseSprite.rect.height;
            Debug.Log(5);
            foreach (var spr in overlaySprites)
            {
                finalWidth = Mathf.Max(finalWidth, (int)spr.rect.width);
                finalHeight = Mathf.Max(finalHeight, (int)spr.rect.height);
            }
            finalRect = new Rect(0, 0, finalWidth, finalHeight);
            Debug.Log(6);
            baseTexture = CreateTextureFromSprite(baseSprite, finalRect);

            overlayTextures = new List<Texture2D>();
            foreach (var spr in overlaySprites)
            {
                overlayTextures.Add(CreateTextureFromSprite(spr, finalRect));
            }
            Debug.Log(7);
            centeredFleshTex = CreateCenteredTexture(material.GetTexture("_FleshTex") as Texture2D, baseSprite.rect, finalRect);
            centeredBoneTex = CreateCenteredTexture(material.GetTexture("_BoneTex") as Texture2D, baseSprite.rect, finalRect);
            centeredDamageTex = CreateCenteredDamageTexture(Mod.DamageTexture, finalRect);

            List<List<List<Vector2Int>>> overlaysLayers = new List<List<List<Vector2Int>>>();
            foreach (var overlayTex in overlayTextures)
            {
                overlaysLayers.Add(GroupPixelsByLayer(
                    GetPixelsOrderedLayers(overlayTex, baseTexture, removeExcessTransparent, animationType, randomizeSpread)
                        .SelectMany(l => l).ToList(),
                    animationType, overlayTex.width, overlayTex.height));
            }
            Debug.Log(7);
            StartCoroutine(MergeSpritesSpreadOverTimeLayers(
                durationSeconds, overlaysLayers, overlayTextures, baseTexture, finalRect, pixelLayersPerOverlay));
        }

        public void Initialize(
            Sprite baseSprite,
            Sprite overlaySprite,
            Material material,
            bool removeExcessTransparent = true,
            float durationSeconds = 8f,
            AnimationType animationType = AnimationType.TopToBottom,
            bool randomizeSpread = true)
        {
            Initialize(baseSprite, new List<Sprite> { overlaySprite }, material, removeExcessTransparent, durationSeconds, animationType, randomizeSpread, 0);
        }

        private IEnumerator MergeSpritesSpreadOverTimeLayers(
            float totalDuration,
            List<List<List<Vector2Int>>> overlaysLayers,
            List<Texture2D> overlays,
            Texture2D baseTexture,
            Rect finalRect,
            int pixelLayersBehind,
            bool randomizeAcrossLayers = true
        )
        {
            int overlaysCount = overlays.Count;
            var rng = new System.Random();

            int totalPixels = overlaysLayers.Sum(ol => ol.Sum(layer => layer.Count));
            float frames = totalDuration / Time.fixedDeltaTime;
            int pixelsPerFrame = Mathf.CeilToInt(totalPixels / frames);

            int[][] consumed = new int[overlaysCount][];
            for (int o = 0; o < overlaysCount; o++)
                consumed[o] = new int[overlaysLayers[o].Count];

            bool firstLayerCompletedInvoked = false;

            HashSet<Vector2Int>[] erasedPixels = new HashSet<Vector2Int>[overlaysCount];
            for (int o = 0; o < overlaysCount; o++)
                erasedPixels[o] = new HashSet<Vector2Int>();

            while (true)
            {
                bool allDone = true;
                int budget = pixelsPerFrame;

                for (int o = 0; o < overlaysCount && budget > 0; o++)
                {
                    var layers = overlaysLayers[o];
                    var tex = overlays[o];

                    int first = 0;
                    while (first < layers.Count && consumed[o][first] >= layers[first].Count)
                        first++;

                    if (first >= layers.Count)
                    {
                        if (o == 0 && !firstLayerCompletedInvoked)
                        {
                            firstLayerCompletedInvoked = true;
                            OnAnimationComplete?.Invoke();
                        }
                        continue;
                    }

                    if (o > 0)
                    {
                        int prevFirst = 0;
                        var prevLayers = overlaysLayers[o - 1];
                        while (prevFirst < prevLayers.Count &&
                               consumed[o - 1][prevFirst] >= prevLayers[prevFirst].Count)
                            prevFirst++;

                        if (first > prevFirst + pixelLayersBehind)
                            continue;
                    }

                    allDone = false;

                    var candidates = new List<int>();
                    var weights = new List<float>();
                    for (int L = first; L < layers.Count; L++)
                    {
                        int remain = layers[L].Count - consumed[o][L];
                        if (remain <= 0) continue;
                        candidates.Add(L);

                        if (!randomizeAcrossLayers)
                        {
                            weights.Add(1f);
                            break;
                        }
                        else
                        {
                            float dist = L - first;
                            float exponent = 4f;
                            weights.Add(1f / Mathf.Pow(dist + 1f, exponent));
                        }
                    }

                    if (candidates.Count == 0)
                        continue;

                    float totalW = weights.Sum();

                    while (budget > 0 && candidates.Count > 0)
                    {
                        float pick = (float)rng.NextDouble() * totalW;
                        float accum = 0f;
                        int chosen = candidates[0];
                        int wi = 0;
                        for (; wi < candidates.Count; wi++)
                        {
                            accum += weights[wi];
                            if (pick <= accum)
                            {
                                chosen = candidates[wi];
                                break;
                            }
                        }

                        var pList = layers[chosen];
                        int idx = consumed[o][chosen];
                        var pos = pList[idx];

                        Color cO = tex.GetPixel(pos.x, pos.y);

                        if (cO.a > 0)
                        {
                            baseTexture.SetPixel(pos.x, pos.y, cO);
                        }
                        else if (o > 0)
                        {
                            for (int lower = o - 1; lower >= 0; lower--)
                            {
                                baseTexture.SetPixel(pos.x, pos.y, new Color(0, 0, 0, 0));
                                erasedPixels[lower].Add(pos);
                            }
                        }

                        UpdateShaderTextures(pos);

                        consumed[o][chosen]++;
                        budget--;

                        if (consumed[o][chosen] >= pList.Count)
                        {
                            totalW -= weights[wi];
                            candidates.RemoveAt(wi);
                            weights.RemoveAt(wi);
                        }
                    }
                }

                baseTexture.Apply();
                spriteRenderer.sprite = Sprite.Create(
                    baseTexture, finalRect, Vector2.one * 0.5f,
                    spriteRenderer.sprite.pixelsPerUnit
                );
                if (allDone) break;
                yield return new WaitForFixedUpdate();
            }

            OnAnimationComplete?.Invoke();

            SetShaderColour(material, "_BruiseColor", bruiseColor);
            SetShaderColour(material, "_SecondBruiseColor", secondBruiseColor);
            SetShaderColour(material, "_ThirdBruiseColor", thirdBruiseColor);
            SetShaderColour(material, "_Zombie", zombie);
            SetShaderColour(material, "_GlowColour", glowColour);
            SetShaderColour(material, "_FreezeColour", freezeColour);
            SetShaderColour(material, "_ElectroBoneColour", electroBoneColour);
            SetShaderColour(material, "_BloodColor", bloodColor);

            GetComponent<PhysicalBehaviour>().RefreshOutline();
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

        private void SetShaderColour(Material mat, string id, Color color)
        {
            int nameID = ShaderProperties.Get(id);
            mat.SetColor(nameID, color);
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

    public class SliderValueDisplay : MonoBehaviour
    {
        public TextMeshProUGUI Displayer;
        public Slider value;

        public void Initialize(Slider slider, TextMeshProUGUI display)
        {
            value = slider;
            Displayer = display;
        }

        private string FormatValue(float val)
        {
            string formatted = Math.Round(val, 3).ToString("0.###");
            int decimalIndex = formatted.IndexOf('.');
            if (decimalIndex >= 0)
            {
                int decimals = formatted.Length - decimalIndex - 1;
                if (decimals == 2)
                    formatted += "0";
            }
            return formatted;
        }

        void Update()
        {
            Displayer.text = "Value: " + FormatValue(value.value);
        }
    }

    public class UIScaler : MonoBehaviour
    {
        public float scaleFactor = 0.8f;

        private Canvas canvas;
        private RectTransform rectTransform;

        void Awake()
        {
            canvas = GameObject.FindObjectOfType<Canvas>();
            rectTransform = GetComponent<RectTransform>();
        }

        public void OnEnable()
        {
            if (PlayerPrefs.GetInt("Nova_Shown_UI_Dialog") == 0)
            {
                DialogBoxManager.Notification("Change this mod's UI scale in the settings menu at the top of the category \n(this message only appears once)");
                PlayerPrefs.SetInt("Nova_Shown_UI_Dialog", 1);
            }
        }

        private void Update()
        {
            if (rectTransform == null || canvas == null)
                return;

            try
            {
                scaleFactor = Settings.main.Get<float>("UISize");
            }
            catch
            {

            }

            Vector2 screenSize = canvas.renderMode == RenderMode.ScreenSpaceOverlay || canvas.renderMode == RenderMode.ScreenSpaceCamera
                ? new Vector2(Screen.width, Screen.height)
                : rectTransform.rect.size;

            Vector2 uiSize = rectTransform.rect.size;

            float widthRatio = (screenSize.x * scaleFactor) / uiSize.x;
            float heightRatio = (screenSize.y * scaleFactor) / uiSize.y;
            float minRatio = Mathf.Min(widthRatio, heightRatio, 10f);

            transform.localScale = Vector3.one * minRatio;
        }
    }

    public static class Timtam
    {
        public static void CreateFastCollider(SpriteRenderer sr, float alphaThreshold = 0.1f)
        {
            if (sr == null || sr.sprite == null)
                return;

            var go = sr.gameObject;
            var collider = go.GetComponent<PolygonCollider2D>() ?? go.AddComponent<PolygonCollider2D>();
            collider.pathCount = 0;

            Sprite sprite = sr.sprite;
            Texture2D tex = sprite.texture;
            if (!tex.isReadable)
                return;

            Rect tRect = sprite.textureRect;
            Vector2 tOffset = sprite.textureRectOffset;
            int w = (int)tRect.width;
            int h = (int)tRect.height;

            Color[] pixels = tex.GetPixels((int)tRect.x, (int)tRect.y, w, h);
            List<Vector2> points = new List<Vector2>();
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    if (pixels[y * w + x].a >= alphaThreshold)
                        points.Add(new Vector2(x, y));

            if (points.Count < 3)
                return;

            points.Sort((a, b) => a.x == b.x ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
            List<Vector2> hull = new List<Vector2>();
            for (int i = 0; i < points.Count; i++)
            {
                while (hull.Count >= 2 && Cross(hull[hull.Count - 2], hull[hull.Count - 1], points[i]) <= 0)
                    hull.RemoveAt(hull.Count - 1);
                hull.Add(points[i]);
            }
            int t = hull.Count + 1;
            for (int i = points.Count - 2; i >= 0; i--)
            {
                while (hull.Count >= t && Cross(hull[hull.Count - 2], hull[hull.Count - 1], points[i]) <= 0)
                    hull.RemoveAt(hull.Count - 1);
                hull.Add(points[i]);
            }
            hull.RemoveAt(hull.Count - 1);

            float ppu = sprite.pixelsPerUnit;
            Vector2 pivot = sprite.pivot;
            Vector2[] path = new Vector2[hull.Count];
            for (int i = 0; i < hull.Count; i++)
            {
                Vector2 fullSpacePx = hull[i] + tOffset;
                path[i] = (fullSpacePx - pivot) / ppu;
            }
            collider.pathCount = 1;
            collider.SetPath(0, path);

            float Cross(Vector2 o, Vector2 a, Vector2 b)
            {
                return (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);
            }
        }

        public static void CreateCollider(SpriteRenderer sr, float alphaThreshold = 0.1f)
        {
            if (sr == null || sr.sprite == null)
                return;

            var go = sr.gameObject;
            var collider = go.GetComponent<PolygonCollider2D>() ?? go.AddComponent<PolygonCollider2D>();
            collider.pathCount = 0;

            Sprite sprite = sr.sprite;
            Texture2D tex = sprite.texture;
            if (!tex.isReadable)
                return;

            Rect tRect = sprite.textureRect;
            Vector2 tOffset = sprite.textureRectOffset;
            int w = (int)tRect.width;
            int h = (int)tRect.height;

            Color[] pixels = tex.GetPixels((int)tRect.x, (int)tRect.y, w, h);
            bool[,] mask = new bool[w, h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    mask[x, y] = pixels[y * w + x].a >= alphaThreshold;

            var segments = new Dictionary<Edge, int>();
            void AddSeg(int x1, int y1, int x2, int y2)
            {
                var e = new Edge(x1, y1, x2, y2);
                if (segments.ContainsKey(e)) segments[e]++;
                else segments[e] = 1;
            }

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (!mask[x, y]) continue;
                    if (y == 0 || !mask[x, y - 1]) AddSeg(x, y, x + 1, y);
                    if (y == h - 1 || !mask[x, y + 1]) AddSeg(x + 1, y + 1, x, y + 1);
                    if (x == 0 || !mask[x - 1, y]) AddSeg(x, y + 1, x, y);
                    if (x == w - 1 || !mask[x + 1, y]) AddSeg(x + 1, y, x + 1, y + 1);
                }

            var border = new List<Edge>();
            foreach (var kv in segments)
                if (kv.Value == 1)
                    border.Add(kv.Key);

            var loops = BuildLoops(border);

            float ppu = sprite.pixelsPerUnit;
            Vector2 pivot = sprite.pivot;
            collider.pathCount = loops.Count;

            for (int i = 0; i < loops.Count; i++)
            {
                var pts = loops[i];
                var path = new Vector2[pts.Count];
                for (int j = 0; j < pts.Count; j++)
                {
                    Vector2 fullSpacePx = new Vector2(pts[j].x, pts[j].y) + tOffset;
                    path[j] = (fullSpacePx - pivot) / ppu;
                }
                collider.SetPath(i, path);
            }
        }

        private struct Edge
        {
            public readonly int x1, y1, x2, y2;
            public Edge(int ax, int ay, int bx, int by)
            {
                if (ax < bx || (ax == bx && ay < by))
                {
                    x1 = ax; y1 = ay; x2 = bx; y2 = by;
                }
                else
                {
                    x1 = bx; y1 = by; x2 = ax; y2 = ay;
                }
            }
            public override bool Equals(object obj)
            {
                return obj is Edge e && e.x1 == x1 && e.y1 == y1 && e.x2 == x2 && e.y2 == y2;
            }
            public override int GetHashCode()
            {
                unchecked { return (x1 * 397 ^ y1) * 397 ^ x2 * 397 ^ y2; }
            }
        }

        private static List<List<Vector2>> BuildLoops(List<Edge> edges)
        {
            var loops = new List<List<Vector2>>();
            var edgeList = new List<Edge>(edges);

            while (edgeList.Count > 0)
            {
                var loop = new List<Vector2>();
                var e = edgeList[0]; edgeList.RemoveAt(0);
                Vector2 start = new Vector2(e.x1, e.y1);
                Vector2 curr = new Vector2(e.x2, e.y2);
                loop.Add(start);
                loop.Add(curr);

                bool closed = false;
                while (!closed)
                {
                    bool match = false;
                    for (int i = 0; i < edgeList.Count; i++)
                    {
                        var ne = edgeList[i];
                        Vector2 a = new Vector2(ne.x1, ne.y1);
                        Vector2 b = new Vector2(ne.x2, ne.y2);
                        if (a == curr || b == curr)
                        {
                            Vector2 next = (a == curr) ? b : a;
                            loop.Add(next);
                            curr = next;
                            edgeList.RemoveAt(i);
                            match = true;
                            if (curr == start) closed = true;
                            break;
                        }
                    }
                    if (!match) break;
                }

                loops.Add(loop);
            }

            return loops;
        }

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

        public static void MakeCustomSkin(PersonBehaviour person, List<Sprite> sprites, bool WrapOverBasically = false, bool OverlayOnly = false)
        {
            foreach (var limb in person.Limbs)
            {
                var sprite = GetLimbSprite(sprites, limb);

                if (sprite == null)
                {
                    continue;
                }

                var Head = limb.GetComponent<SpriteRenderer>();
                Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
            }
            person.SetBruiseColor(130, 10, 10);
            person.SetSecondBruiseColor(180, 20, 20);
            person.SetThirdBruiseColor(139, 10, 10);
            person.SetRottenColour(139, 0, 10);
            person.SetBloodColour(139, 0, 10);
        }

        public static void MakeCustomSkinAnimated(PersonBehaviour person, List<Sprite> sprites, bool WrapOverBasically = false, bool OverlayOnly = false, float duration = 2, AnimationType animtype = AnimationType.CircleOut, bool random = true, List<Sprite> other = null)
        {
            foreach (var limb in person.Limbs)
            {
                if (limb.GetComponent<SpriteMergerAnimatorAdvanced>())
                    continue;

                Sprite sprite = GetLimbSprite(sprites, limb);
                var othersprite = GetLimbSprite(other, limb);

                var sr = limb.GetComponent<SpriteRenderer>();
                if(other != null)
                    limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>().Initialize(sr.sprite, new List<Sprite> { othersprite, sprite}, sr.material, true, duration, animtype, random);
                else
                    limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>().Initialize(sr.sprite, new List<Sprite> { sprite, sprite }, sr.material, true, duration, animtype, random);
            }
            person.SetBruiseColor(130, 10, 10);
            person.SetSecondBruiseColor(180, 20, 20);
            person.SetThirdBruiseColor(139, 10, 10);
            person.SetRottenColour(139, 0, 10);
            person.SetBloodColour(139, 0, 10);
        }

        public static void MakeCustomSkinSpread(LimbBehaviour limb, List<Sprite> sprites, bool WrapOverBasically = false, bool OverlayOnly = false, float speed = 4, bool randomize = true, List<Sprite> layer2 = null, int otherspeed = 3, bool invertcircle = false)
        {
            Sprite sprite = GetLimbSprite(sprites, limb);
            Debug.Log(sprite.name);
            var sr = limb.GetComponent<SpriteRenderer>();
            var merg = limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>();

            merg.OnAnimationComplete.AddListener(() =>
            {
                SpreadSprite(limb.CirculationBehaviour, limb, sprites, layer2, speed, randomize, otherspeed);
            });

            if (layer2 != null)
            {
                Sprite sprite2 = GetLimbSprite(layer2, limb);
                List<Sprite> spritess = new List<Sprite> { sprite2, sprite, sprite };
                merg.Initialize(sr.sprite, spritess, sr.material, true, speed, invertcircle?AnimationType.CircleIn:AnimationType.CircleOut, randomize);
            }
            else
            {
                merg.Initialize(sr.sprite, sprite, sr.material, true, speed, invertcircle ? AnimationType.CircleIn : AnimationType.CircleOut, randomize);
            }
        }

        public static Sprite GetLimbSprite(List<Sprite> sprites, LimbBehaviour limb)
        {
            if (sprites == null || limb == null || string.IsNullOrEmpty(limb.name))
                return null;

            Sprite matchedd = sprites.FirstOrDefault(s => s != null && s.name == limb.name);

            if (matchedd == null)
            {
                string replacedName = limb.name.Replace("Front", "");
                matchedd = sprites.FirstOrDefault(s => s != null && s.name == replacedName);
            }

            return matchedd;
        }

        public static void SpreadSprite(CirculationBehaviour source, LimbBehaviour limb, List<Sprite> sprites1, List<Sprite> sprites2 = null, float speed = 4, bool randomized = true, int otherspeed = 3)
        {
            foreach (var connectedLimb in limb.CirculationBehaviour.PushesTo)
            {
                
                Sprite matched = GetLimbSprite(sprites1, connectedLimb.Limb);

                if (!matched)
                    return;
                
                if (!connectedLimb.Limb.GetComponent<SpriteMergerAnimatorAdvanced>() && connectedLimb != source)
                {
                    var sr = connectedLimb.Limb.GetComponent<SpriteRenderer>();
                    var merg = connectedLimb.Limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>();
                    
                    merg.OnAnimationComplete.AddListener(() =>
                    {
                        SpreadSprite(limb.CirculationBehaviour, connectedLimb.Limb, sprites1, sprites2, speed, randomized, otherspeed);
                    });
                    if (sprites2 != null)
                    {
                        Sprite sprite2 = GetLimbSprite(sprites2, connectedLimb.Limb);
                        List<Sprite> spritess = new List<Sprite> { sprite2, matched, matched };
                        merg.Initialize(sr.sprite, spritess, sr.material, true, speed, connectedLimb.name == "Head" ? AnimationType.TopToBottom : AnimationType.BottomToTop, randomized);
                        
                    }
                    else
                    {
                        merg.Initialize(sr.sprite, matched, sr.material, true, speed, AnimationType.BottomToTop, randomized);
                        
                    }
                }
            }

            if(limb.CirculationBehaviour.Source != null && limb.CirculationBehaviour.Source != source)
            {
                var connectedLimb = limb.CirculationBehaviour.Source;

                Sprite matched = GetLimbSprite(sprites1, connectedLimb.Limb);

                if (!matched)
                    return;

                if (!connectedLimb.Limb.GetComponent<SpriteMergerAnimatorAdvanced>())
                {
                    var sr = connectedLimb.Limb.GetComponent<SpriteRenderer>();
                    var merg = connectedLimb.Limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>();
                    merg.OnAnimationComplete.AddListener(() =>
                    {
                        SpreadSprite(limb.CirculationBehaviour ,connectedLimb.Limb, sprites1, sprites2, speed, randomized);
                    });
                    if (sprites2 != null)
                    {
                        Sprite sprite2 = GetLimbSprite(sprites2, connectedLimb.Limb);
                        List<Sprite> spritess = new List<Sprite> { sprite2, matched, matched };
                        merg.Initialize(sr.sprite, spritess, sr.material, true, speed, AnimationType.TopToBottom, randomized);
                    }
                    else
                    {
                        merg.Initialize(sr.sprite, matched, sr.material, true, speed, AnimationType.TopToBottom, randomized);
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
            power.Name = "No Power";
            return power;
        }

        public static Power SetPower(PersonBehaviour Person)
        {
            var power = Person.gameObject.AddComponent<NoPower>();
            power.Name = "No Power";
            return power;
        }
    }

    public enum TargettedLimb
    {
        Head,
        Body,
        FrontArm,
        BackArm,
        FrontLeg,
        BackLeg,
        Internal
    }

    public class Power : MonoBehaviour
    {
        public bool Enabled = false;
        public GameObject button = null;
        public TargettedLimb targetLimb;
        public Sprite icon;
        public string Name;
        public string Description;
        public bool AttemptAddingToList = true;

        public virtual void Start()
        {
            if (AttemptAddingToList == false)
                return;

            if (targetLimb == TargettedLimb.Head)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.Limbs[0].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[0].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[0].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[0].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[0].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[0].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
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
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[1].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[1].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[1].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[1].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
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
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[11].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[11].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[11].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[11].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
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
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[13].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[13].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[13].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[13].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.FrontLeg)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    Debug.Log("HAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
                    if (!limb.Person.Limbs[5].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[5].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[5].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[5].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[5].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[5].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.BackLeg)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    Debug.Log("HAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
                    if (!limb.Person.Limbs[8].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[8].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[8].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[8].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[8].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[8].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.Internal)
            {
                if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.GetComponent<InternalPowerMenu>())
                    {
                        var pmenu = person.gameObject.AddComponent<InternalPowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                    else
                    {
                        var pmenu = person.gameObject.GetComponent<InternalPowerMenu>();
                        pmenu.AddButton(Name, Description, icon, this);
                    }
                }
            }
        }

        public virtual void EnablePower()
        {
            Enabled = true;
            button?.transform.GetChild(0)?.gameObject.SetActive(false);

            if (targetLimb != TargettedLimb.Internal)
            {
                foreach (Power power2 in transform.root.GetComponentsInChildren<Power>())
                {
                    if (power2 != this && power2.targetLimb == targetLimb && power2.Enabled)
                        power2.DisablePower();
                }
            }
        }

        public virtual void DisablePower()
        {
            Enabled = false;
            button?.transform.GetChild(0)?.gameObject.SetActive(true);
        }
    }

    public class AbilityMenus : MonoBehaviour
    {
        public GameObject ui;
        public Transform Contents;
        public static GameObject MenuPrefab;

        public PowerMenu Head;
        public PowerMenu Body;
        public PowerMenu FrontArm;
        public PowerMenu BackArm;
        public PowerMenu FrontLeg;
        public PowerMenu BackLeg;
        public InternalPowerMenu Internal;
        public GameObject contextMenu;

        public void Update()
        {
            if (!contextMenu)
                contextMenu = GameObject.Find("Scrolling context menu");

            if (contextMenu)
                if (contextMenu.activeInHierarchy)
                    foreach (var text in contextMenu.transform.GetChild(0).GetChild(0).GetComponentsInChildren<TextMeshProUGUI>())
                        if (text.text == "Ability Menus")
                            text.transform.parent.SetSiblingIndex(0);
        }

        public void Start()
        {
            CreateUI();
            contextMenu = GameObject.Find("Scrolling context menu");
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Ability Menus", "Ability Menus", "Ability Menus", () =>
                {
                    UpdateMenu();
                    ui.SetActive(true);
                }));

                var contextMenu = limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions;
                int changeSkinIndex = contextMenu.Buttons.FindIndex(b => b.Identity == "Ability Menus");
                if (changeSkinIndex > 0)
                {
                    var changeSkinButton = contextMenu.Buttons[changeSkinIndex];
                    contextMenu.Buttons.RemoveAt(changeSkinIndex);
                    contextMenu.Buttons.Insert(0, changeSkinButton);
                }
            }
        }

        public void UpdateMenu()
        {
            var person = transform.root.GetComponent<PersonBehaviour>();

            if (person.Limbs[0].TryGetComponent<PowerMenu>(out var power))
                Head = power;
            if (person.Limbs[1].TryGetComponent<PowerMenu>(out var power2))
                Body = power2;
            if (person.Limbs[11].TryGetComponent<PowerMenu>(out var power3))
                FrontArm = power3;
            if (person.Limbs[13].TryGetComponent<PowerMenu>(out var power4))
                BackArm = power4;
            if (person.Limbs[5].TryGetComponent<PowerMenu>(out var power5))
                FrontLeg = power5;
            if (person.Limbs[8].TryGetComponent<PowerMenu>(out var power6))
                BackLeg = power6;
            if (person.TryGetComponent<InternalPowerMenu>(out var power7))
                Internal = power7;

            Contents.FindChild("Head").gameObject.SetActive(Head);
            Contents.FindChild("Body").gameObject.SetActive(Body);
            Contents.FindChild("FrontArm").gameObject.SetActive(FrontArm);
            Contents.FindChild("BackArm").gameObject.SetActive(BackArm);
            Contents.FindChild("FrontLeg").gameObject.SetActive(FrontLeg);
            Contents.FindChild("BackLeg").gameObject.SetActive(BackLeg);
            Contents.FindChild("Internal").gameObject.SetActive(Internal);
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }
            GameObject canvas = GameObject.Find("Canvas");
            ui = Instantiate(MenuPrefab);
            ui.gameObject.AddComponent<UIScaler>();
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            ui.transform.localScale = Vector3.one * 1.3f;
            ui.GetComponent<RectTransform>().sizeDelta = new Vector2(720, 870f);
            ui.GetComponent<RectTransform>().localPosition = Vector2.zero;
            Contents = ui.transform.GetChild(3).GetChild(0).GetChild(0);

            GameObject button = ui.transform.FindChild("Button").gameObject;

            Button uiButton = button.GetComponent<Button>();
            uiButton.onClick.AddListener(() => ui.SetActive(false));
            ui.SetActive(false);

            Contents.FindChild("Head").GetComponent<Button>().onClick.AddListener(() =>
            {
                if (!Head)
                    return;
                Head.ui.SetActive(true);
                ui.SetActive(false);
            });

            Contents.FindChild("Body").GetComponent<Button>().onClick.AddListener(() =>
            {
                if (!Body)
                    return;
                Body.ui.SetActive(true);
                ui.SetActive(false);
            });

            Contents.FindChild("FrontArm").GetComponent<Button>().onClick.AddListener(() =>
            {
                if (!FrontArm)
                    return;
                FrontArm.ui.SetActive(true);
                ui.SetActive(false);
            });

            Contents.FindChild("BackArm").GetComponent<Button>().onClick.AddListener(() =>
            {
                if (!BackArm)
                    return;
                BackArm.ui.SetActive(true);
                ui.SetActive(false);
            });

            Contents.FindChild("FrontLeg").GetComponent<Button>().onClick.AddListener(() =>
            {
                if (!FrontLeg)
                    return;
                FrontLeg.ui.SetActive(true);
                ui.SetActive(false);
            });

            Contents.FindChild("BackLeg").GetComponent<Button>().onClick.AddListener(() =>
            {
                if (!BackLeg)
                    return;
                BackLeg.ui.SetActive(true);
                ui.SetActive(false);
            });

            Contents.FindChild("Internal").GetComponent<Button>().onClick.AddListener(() =>
            {
                if (!Internal)
                    return;
                Internal.ui.SetActive(true);
                ui.SetActive(false);
            });

            ui.SetActive(false);
        }
    }

    public class InternalPowerMenu : MonoBehaviour
    {
        public static Sprite Background = Mod.PBackground;
        public static Sprite closeSpriteButton = Mod.closeSpriteButton;
        public static Sprite ToggledSprite = Mod.ToggledSprite;
        public GameObject ui;
        public static GameObject MenuPrefab;
        private int buttonCount = 0;
        private List<(GameObject, Power)> Buttons = new List<(GameObject, Power)>();
        public static Sprite buttonSprite = Mod.buttonSprite;
        public TMPro.TextMeshProUGUI Selnametext;
        public TMPro.TextMeshProUGUI Seldesctext;
        public Power CurrentPower;
        public GameObject currentButton;

        public void Start()
        {
            CreateUI();

            if (!transform.root.GetComponent<AbilityMenus>())
                transform.root.gameObject.AddComponent<AbilityMenus>();

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].Item1.transform.SetParent(ui.transform.FindChild("Scroll View").FindChild("Viewport").FindChild("Content"));
                Buttons[i].Item1.transform.localScale = Vector3.one;
            }
        }

        public void OnEnable()
        {
            UpdateButtons();
            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].Item1.transform.SetParent(ui.transform.FindChild("Scroll View").FindChild("Viewport").FindChild("Content"));
                Buttons[i].Item1.transform.localScale = Vector3.one;
            }
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }
            GameObject canvas = GameObject.Find("Canvas");
            ui = Instantiate(MenuPrefab);
            ui.gameObject.AddComponent<UIScaler>();
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            ui.transform.localScale = Vector3.one * 1.3f;
            ui.GetComponent<RectTransform>().sizeDelta = new Vector2(1000, 870f);
            ui.GetComponent<RectTransform>().localPosition = Vector2.zero;

            GameObject selectedTextureButtonObject = ui.transform.FindChild("Toggle").gameObject;

            Button acceptUIButton = selectedTextureButtonObject.GetComponent<Button>();
            acceptUIButton.onClick.AddListener(() => ChangePower(CurrentPower));

            GameObject Selname = ui.transform.FindChild("AbilityNameContainer").GetChild(0).gameObject;
            GameObject Seldesc = ui.transform.FindChild("DescriptionContainer").GetChild(0).gameObject;


            Selnametext = Selname.GetComponent<TMPro.TextMeshProUGUI>();
            Seldesctext = Seldesc.GetComponent<TMPro.TextMeshProUGUI>();

            GameObject button = ui.transform.FindChild("Button").gameObject;

            Button uiButton = button.GetComponent<Button>();
            uiButton.onClick.AddListener(() => ui.SetActive(false));

            GameObject back = ui.transform.FindChild("Back").gameObject;

            Button uiBack = back.GetComponent<Button>();
            uiBack.onClick.AddListener(() =>
            {
                if (!transform.root.TryGetComponent<AbilityMenus>(out var ab))
                    return;
                ab.UpdateMenu();
                ab.ui.SetActive(true);
                ui.SetActive(false);
            });

            ui.SetActive(false);
        }

        public void AddButton(string name, string description, Sprite sprite, Power power)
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
                    Seldesctext.text = description;
                });
                power.button = button;
                Buttons.Add((button, power));
                button.transform.SetParent(ui.transform.FindChild("Scroll View").FindChild("Viewport").FindChild("Content"));
                button.transform.localScale = Vector3.one;
                GameObject offThing = new GameObject("OffThing");
                offThing.transform.parent = buttonTransform.transform;
                var offRect = offThing.AddComponent<RectTransform>();
                offRect.anchorMin = Vector2.zero;
                offRect.anchorMax = Vector2.one;
                offRect.offsetMin = Vector2.zero;
                offRect.offsetMax = Vector2.zero;
                offThing.AddComponent<Image>().sprite = ToggledSprite;
                offThing.GetComponent<RectTransform>().localScale = Vector3.one;
                offThing.GetComponent<RectTransform>().localPosition = Vector3.zero;
                offThing.SetActive(false);
                buttonCount++;
            }
        }

        void UpdateButtons()
        {
            foreach (var button in Buttons)
            {
                if (button.Item2.Enabled)
                {
                    button.Item1.transform.GetChild(0).gameObject.SetActive(false);
                }
                else
                {
                    button.Item1.transform.GetChild(0).gameObject.SetActive(true);
                }
            }
        }
        
        void ChangePower(Power power)
        {
            if (!power.Enabled)
            {
                power.EnablePower();
                currentButton.transform.GetChild(0).gameObject.SetActive(false);
            }
            else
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
        public static GameObject MenuPrefab;
        private int buttonCount = 0;
        private List<GameObject> Buttons = new List<GameObject>();
        public static Sprite buttonSprite = Mod.buttonSprite;
        public TMPro.TextMeshProUGUI Selnametext;
        public TMPro.TextMeshProUGUI Seldesctext;
        public Power CurrentPower;

        public void Start()
        {
            CreateUI();

            if (!transform.root.GetComponent<AbilityMenus>())
                transform.root.gameObject.AddComponent<AbilityMenus>();

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].transform.SetParent(ui.transform.FindChild("Scroll View").FindChild("Viewport").FindChild("Content"));
                Buttons[i].transform.localScale = Vector3.one;
            }
        }

        public void OnEnable()
        {
            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].transform.SetParent(ui.transform.FindChild("Scroll View").FindChild("Viewport").FindChild("Content"));
                Buttons[i].transform.localScale = Vector3.one;
            }
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }
            GameObject canvas = GameObject.Find("Canvas");
            ui = Instantiate(MenuPrefab);
            ui.gameObject.AddComponent<UIScaler>();
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            ui.transform.localScale = Vector3.one * 1.3f;
            ui.GetComponent<RectTransform>().sizeDelta = new Vector2(1000, 870f);
            ui.GetComponent<RectTransform>().localPosition = Vector2.zero;

            GameObject selectedTextureButtonObject = ui.transform.FindChild("Apply").gameObject;

            Button acceptUIButton = selectedTextureButtonObject.GetComponent<Button>();
            acceptUIButton.onClick.AddListener(() => ChangePower(CurrentPower));

            GameObject Selname = ui.transform.FindChild("AbilityNameContainer").GetChild(0).gameObject;
            GameObject Seldesc = ui.transform.FindChild("DescriptionContainer").GetChild(0).gameObject;


            Selnametext = Selname.GetComponent<TMPro.TextMeshProUGUI>();
            Seldesctext = Seldesc.GetComponent<TMPro.TextMeshProUGUI>();

            GameObject button = ui.transform.FindChild("Button").gameObject;

            Button uiButton = button.GetComponent<Button>();
            uiButton.onClick.AddListener(() => ui.SetActive(false));
            ui.SetActive(false);

            GameObject back = ui.transform.FindChild("Back").gameObject;

            Button uiBack = back.GetComponent<Button>();
            uiBack.onClick.AddListener(() =>
            {
                if (!transform.root.TryGetComponent<AbilityMenus>(out var ab))
                    return;
                ab.UpdateMenu();
                ab.ui.SetActive(true);
                ui.SetActive(false);
            });

            ui.SetActive(false);

            if (!GetComponent<NoPower>())
                AddButton(" No Power", "Choose this option to have no power enabled on this limb.", Mod.NoPowerSprite, NoPower.SetPower(gameObject.GetComponent<LimbBehaviour>().Person, gameObject.GetComponent<LimbBehaviour>()));
        }

        public void AddButton(string name, string description, Sprite sprite, Power power)
        {
            if (ui != null)
            {
                GameObject canvas = GameObject.Find("Canvas");
                GameObject button = new GameObject(name);
                Image buttonImage = button.AddComponent<Image>();
                buttonImage.sprite = sprite;

                RectTransform buttonTransform = button.GetComponent<RectTransform>();
                power.button = button;
                Button uiButton = button.AddComponent<Button>();
                uiButton.onClick.AddListener(() =>
                {
                    CurrentPower = power;
                    Selnametext.text = "<align=center>" + name + "</align>";
                    Seldesctext.text = description;
                });

                Buttons.Add(button);
                button.transform.SetParent(ui.transform.FindChild("Scroll View").FindChild("Viewport").FindChild("Content"));
                button.transform.localScale = Vector3.one;
                GameObject offThing = new GameObject("OffThing");
                offThing.transform.parent = buttonTransform.transform;
                var offRect = offThing.AddComponent<RectTransform>();
                offRect.anchorMin = Vector2.zero;
                offRect.anchorMax = Vector2.one;
                offRect.offsetMin = Vector2.zero;
                offRect.offsetMax = Vector2.zero;
                offThing.AddComponent<Image>().sprite = InternalPowerMenu.ToggledSprite;
                offThing.GetComponent<RectTransform>().localScale = Vector3.one;
                offThing.GetComponent<RectTransform>().localPosition = Vector3.zero;
                offThing.SetActive(false);
                buttonCount++;
            }
        }

        void ChangePower(Power power)
        {
            if (!power.Enabled)
            {
                power.EnablePower();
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
        public GameObject ui;
        private int buttonCount = 0;
        public List<GameObject> Buttons = new List<GameObject>();
        public static GameObject MenuPrefab;
        public TMPro.TextMeshProUGUI Selnametext;
        public List<Sprite> SelectedSkin;
        public GameObject PreviewHuman;
        public UnityEvent SelectedEvent;
        public UnityEvent DeselectedEvent;
        public UnityEvent PreviousDeselectedEvent;
        public Sprite SelectedCapeCollar;
        public Sprite SelectedCape;
        private PersonBehaviour Person;
        public GameObject contextMenu;

        public void Update()
        {
            if (!contextMenu)
                contextMenu = GameObject.Find("Scrolling context menu");

            if (contextMenu)
                if (contextMenu.activeInHierarchy)
                    foreach (var text in contextMenu.transform.GetChild(0).GetChild(0).GetComponentsInChildren<TextMeshProUGUI>())
                        if (text.text == "Change Skin")
                            text.transform.parent.SetSiblingIndex(0);
        }

        public void Start()
        {
            Person = GetComponent<PersonBehaviour>();
            CreateUI();
            contextMenu = GameObject.Find("Scrolling context menu");
            foreach (var limb in Person.Limbs)
            {
                limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Change Skin", "Change Skin", "Change Skin", () =>
                {
                    ui.SetActive(true);
                }));

                var contextMenu = limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions;
                int changeSkinIndex = contextMenu.Buttons.FindIndex(b => b.Identity == "Change Skin");
                if (changeSkinIndex > 0)
                {
                    var changeSkinButton = contextMenu.Buttons[changeSkinIndex];
                    contextMenu.Buttons.RemoveAt(changeSkinIndex);
                    contextMenu.Buttons.Insert(0, changeSkinButton);
                }
            }

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].transform.SetParent(ui.transform.GetChild(0).FindChild("Scroll View").FindChild("Viewport").FindChild("Content"));
                Buttons[i].transform.localScale = Vector3.one;
            }
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }
            GameObject canvas = GameObject.Find("Canvas");
            ui = Instantiate(MenuPrefab);
            ui.gameObject.AddComponent<UIScaler>();
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            ui.transform.localScale = Vector3.one * 1.3f;
            ui.GetComponent<RectTransform>().sizeDelta = new Vector2(1220, 870f);
            ui.GetComponent<RectTransform>().localPosition = Vector2.zero;
            var ui2 = ui.transform.GetChild(0);
            PreviewHuman = ui.transform.GetChild(1).GetChild(1).gameObject;
            GameObject selectedTextureButtonObject = ui2.FindChild("SelectedTextureButton").gameObject;

            GameObject Selname = ui2.FindChild("SelectedTextureName").gameObject;

            Selnametext = Selname.GetComponent<TMPro.TextMeshProUGUI>();

            Button acceptUIButton = selectedTextureButtonObject.GetComponent<Button>();
            acceptUIButton.onClick.AddListener(() => ChangeTexture(SelectedSkin));

            GameObject button = ui2.FindChild("Button").gameObject;

            ScrollRect scrollview = ui2.FindChild("Scroll View").GetComponent<ScrollRect>();

            Button uiButton = button.GetComponent<Button>();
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
                    Selnametext.text = name;

                    foreach (var ci in PreviewHuman.GetComponentsInChildren<Image>())
                    {
                        ci.sprite = null;
                        ci.color = new Color(0, 0, 0, 0);

                        foreach (var limb in SelectedSkin)
                        {
                            if (ci.name.Contains(limb.name))
                                ci.sprite = limb;
                        }

                        ci.SetNativeSize();
                        if (ci.GetComponent<Image>().sprite != null)
                            ci.GetComponent<Image>().color = Color.white;
                    }

                    PreviewHuman.transform.GetChild(1).GetChild(0).GetComponent<Image>().sprite = CapeCollar;
                    PreviewHuman.transform.GetChild(1).GetChild(0).GetComponent<Image>().SetNativeSize();
                    PreviewHuman.transform.GetChild(1).GetChild(1).GetComponent<Image>().sprite = Cape;
                    PreviewHuman.transform.GetChild(1).GetChild(0).GetComponent<Image>().SetNativeSize();
                    PreviewHuman.transform.GetChild(1).GetChild(0).GetComponent<Image>().color = CapeCollar ? Color.white : new Color(0, 0, 0, 0);
                    PreviewHuman.transform.GetChild(1).GetChild(1).GetComponent<Image>().color = Cape ? Color.white : new Color(0, 0, 0, 0);
                });

                Buttons.Add(button);
                buttonCount++;
            }
        }

        public void ChangeTexture(List<Sprite> Skin)
        {
            Person = transform.root.GetComponent<PersonBehaviour>();
            Person.gameObject.SendMessage("SkinChanged");
            PreviousDeselectedEvent?.Invoke();
            SelectedEvent?.Invoke();
            PreviousDeselectedEvent = DeselectedEvent;
            Timtam.MakeCustomSkin(Person, Skin, false, true);
            if (Person.Limbs[1].GetComponent<Cape>())
            {
                Cape cape = Person.Limbs[1].GetComponent<Cape>();
                cape.lineRenderer.SetColors(Color.white, Color.white);
                if (SelectedCape == null)
                {
                    cape.capeTexture = null;
                    cape.lineRenderer.SetColors(new Color(0, 0, 0, 0), new Color(0, 0, 0, 0));
                    cape.CapeCollar = null;
                }
                else
                {
                    cape.capeTexture = SelectedCape.texture;
                    cape.CapeCollar = SelectedCapeCollar;
                }

            }
            else
            {
                if (SelectedCape != null || SelectedCapeCollar != null)
                {
                    Cape.CreateCapeForPerson(Person, SelectedCape.texture, SelectedCapeCollar);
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

    public class SettingsMenu : MonoBehaviour
    {
        public GameObject ui;
        public Transform Contents;
        public static GameObject MenuPrefab;
        public static GameObject FloatSetting;
        public static GameObject IntSetting;
        public static GameObject BoolSetting;
        public static GameObject StringSetting;

        public void Start()
        {
            if (!Settings.SettingsMenuCurrentUI)
                CreateUI();
            else
                Destroy(gameObject);
        }

        public void CreateUI()
        {
            GameObject canvas = GameObject.Find("Canvas");
            ui = Instantiate(MenuPrefab);
            Settings.SettingsMenuCurrentUI = ui;
            ui.gameObject.AddComponent<UIScaler>();
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            ui.transform.localScale = Vector3.one * 1.5f;
            ui.GetComponent<RectTransform>().sizeDelta = new Vector2(755.4285f, 782.1189f);
            ui.GetComponent<RectTransform>().localPosition = Vector2.zero;
            Contents = ui.transform.FindChild("Scroll View").GetChild(0).GetChild(0);

            GameObject button = ui.transform.FindChild("Button").gameObject;

            button.GetComponent<Button>().onClick.AddListener(() =>
            {
                Destroy(ui);
                Settings.SettingsMenuCurrentUI = null;
                Destroy(this.gameObject);
            });

            PopulateSettings();
        }

        public void PopulateSettings()
        {
            foreach (var setting in Settings.main.settings)
            {
                if (setting.Value.ValueType == typeof(float))
                {
                    InstantiateSetting(setting.Value.Min != setting.Value.Max ? FloatSetting : StringSetting, setting.Key, setting.Value);
                }
                else if (setting.Value.ValueType == typeof(int))
                {
                    InstantiateSetting(setting.Value.Min != setting.Value.Max ? FloatSetting : StringSetting, setting.Key, setting.Value);
                }
                else if (setting.Value.ValueType == typeof(bool))
                {
                    InstantiateSetting(BoolSetting, setting.Key, setting.Value);
                }
                else if (setting.Value.ValueType == typeof(string))
                {
                    InstantiateSetting(StringSetting, setting.Key, setting.Value);
                }
            }

            foreach (var button in ui.GetComponentsInChildren<Button>())
            {
                button.onClick.AddListener(() =>
                {
                    UISoundBehaviour.Main.Blip();
                });
            }

            foreach (var input in Contents.GetComponentsInChildren<TMP_InputField>(true))
            {
                input.onSelect.AddListener((text) =>
                {
                    Global.main.AddUiBlocker();
                });

                input.onDeselect.AddListener((text) =>
                {
                    Global.main.RemoveUiBlocker();
                });
            }
        }

        private void InstantiateSetting(GameObject prefab, string key, Settings.Setting setting)
        {
            GameObject settingObject = Instantiate(prefab, Contents);
            settingObject.name = setting.Name;
            settingObject.transform.localScale = Vector3.one;

            TextMeshProUGUI label = settingObject.transform.FindChild("NameDisplay").GetChild(0).GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI description = settingObject.transform.FindChild("Description").GetComponent<TextMeshProUGUI>();

            label.text = setting.Name;
            description.text = setting.Description;

            TextMeshProUGUI value = settingObject.transform.FindChild("Value")?.GetComponent<TextMeshProUGUI>();
            if (setting.ValueType == typeof(float))
            {
                Slider slider = settingObject.GetComponentInChildren<Slider>();
                TMP_InputField inputField = settingObject.GetComponentInChildren<TMP_InputField>();
                if (slider != null)
                {
                    Debug.Log(Settings.main.Get<float>(key));
                    slider.minValue = setting.Min;
                    slider.maxValue = setting.Max;
                    slider.interactable = true;
                    slider.value = Settings.main.Get<float>(key);

                    value.gameObject.AddComponent<SliderValueDisplay>().Initialize(slider, value);
                    UnityAction<float> callback = (UnityAction<float>)Delegate.CreateDelegate(typeof(UnityAction<float>), UISoundBehaviour.Main, typeof(UISoundBehaviour).GetMethod("SliderCallback", BindingFlags.Instance | BindingFlags.NonPublic));
                    slider.onValueChanged.AddListener(callback);

                    slider.onValueChanged.AddListener(newValue =>
                    {
                        Settings.main.Set<float>(key, newValue);
                    });
                }
                else
                {
                    var placeholder = inputField.placeholder as TextMeshProUGUI;
                    placeholder.text = "Original Value: " + setting.DefaultValue.ToString();
                    inputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    inputField.text = Settings.main.Get<float>(key).ToString();

                    inputField.onValueChanged.AddListener(newValue =>
                    {
                        if (float.TryParse(newValue, out float parsedValue))
                        {
                            Settings.main.Set<float>(key, parsedValue);
                        }
                    });
                }
            }
            else if (setting.ValueType == typeof(int) && setting.ValueType != typeof(float))
            {
                Slider slider = settingObject.GetComponentInChildren<Slider>();
                TMP_InputField inputField = settingObject.GetComponentInChildren<TMP_InputField>();
                if (slider != null)
                {
                    
                    slider.minValue = setting.Min;
                    slider.maxValue = setting.Max;
                    slider.interactable = true;
                    slider.wholeNumbers = true;
                    slider.value = Settings.main.Get<int>(key);

                    value.gameObject.AddComponent<SliderValueDisplay>().Initialize(slider, value);
                    UnityAction<float> callback = (UnityAction<float>)Delegate.CreateDelegate(typeof(UnityAction<float>), UISoundBehaviour.Main, typeof(UISoundBehaviour).GetMethod("SliderCallback", BindingFlags.Instance | BindingFlags.NonPublic));
                    slider.onValueChanged.AddListener(callback);

                    slider.onValueChanged.AddListener(newValue =>
                    {
                        Settings.main.Set<int>(key, Mathf.RoundToInt(newValue));
                    });
                }
                else
                {
                    var placeholder = inputField.placeholder as TextMeshProUGUI;
                    placeholder.text = "Original Value: " + setting.DefaultValue.ToString();
                    inputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                    inputField.text = Settings.main.Get<int>(key).ToString();

                    inputField.onValueChanged.AddListener(newValue =>
                    {
                        if (int.TryParse(newValue, out int parsedValue))
                        {
                            Settings.main.Set<int>(key, parsedValue);
                        }
                    });
                }
            }
            else if (setting.ValueType == typeof(bool))
            {
                GameObject toggle = settingObject.transform.GetChild(0).GetChild(0).GetChild(0).gameObject;
                var button = settingObject.GetComponentInChildren<Button>();

                toggle.SetActive(Settings.main.Get<bool>(key));

                button.onClick.AddListener(() =>
                {
                    bool currentValue2 = Settings.main.Get<bool>(key);
                    bool newValue = !currentValue2;
                    Settings.main.Set<bool>(key, newValue);
                    toggle.SetActive(newValue);
                });
            }
            else if (setting.ValueType == typeof(string) && setting.ValueType != typeof(int) && setting.ValueType != typeof(float))
            {
                TMP_InputField inputField = settingObject.GetComponentInChildren<TMP_InputField>();
                if (inputField != null)
                {
                    var placeholder = inputField.placeholder as TextMeshProUGUI;
                    placeholder.text = setting.DefaultValue.ToString();
                    inputField.contentType = TMP_InputField.ContentType.Standard;
                    inputField.text = Settings.main.Get<string>(key);

                    inputField.onValueChanged.AddListener(newValue =>
                    {
                        Settings.main.Set<string>(key, newValue);
                    });
                }
            }
        }
    }

    public class Settings
    {
        public static Settings main;

        public static GameObject SettingsMenuCurrentUI;

        public Dictionary<string, Setting> settings = new Dictionary<string, Setting>();

        public void AddSetting(string name, string description, string playerPrefKey, object defaultValue, Type valueType, float minval = 0, float maxval = 0)
        {
            settings[playerPrefKey] = new Setting(name, description, playerPrefKey, defaultValue, valueType, minval, maxval);
        }

        public T Get<T>(string key)
        {
            if (settings.TryGetValue(key, out Setting setting))
            {
                return (T)setting.GetValue();
            }
            throw new KeyNotFoundException($"Setting with key '{key}' not found.");
        }

        public void Set<T>(string key, T value)
        {
            if (settings.TryGetValue(key, out Setting setting))
            {
                setting.SetValue(value);
            }
            else
            {
                throw new KeyNotFoundException($"Setting with key '{key}' not found.");
            }
        }

        public void LoadAll()
        {
            foreach (var setting in settings.Values)
            {
                setting.GetValue();
            }
        }

        public void ResetAll()
        {
            foreach (var setting in settings.Values)
            {
                setting.SetValue(setting.DefaultValue);
            }
        }

        public class Setting
        {
            public string Name;
            public string Description;
            public string PlayerPrefKey;
            public object DefaultValue;
            public float Max;
            public float Min;
            public Type ValueType;

            public Setting(string name, string description, string playerPrefKey, object defaultValue, Type valueType, float minval = 0, float maxval = 1)
            {
                Name = name;
                Description = description;
                PlayerPrefKey = playerPrefKey;
                DefaultValue = defaultValue;
                ValueType = valueType;
                Min = minval;
                Max = maxval;
            }

            public object GetValue()
            {
                if (ValueType == typeof(bool))
                    return PlayerPrefs.GetInt(PlayerPrefKey, Convert.ToInt32(DefaultValue)) == 1;
                else if (ValueType == typeof(int))
                    return PlayerPrefs.GetInt(PlayerPrefKey, Convert.ToInt32(DefaultValue));
                else if (ValueType == typeof(float))
                    return PlayerPrefs.GetFloat(PlayerPrefKey, Convert.ToSingle(DefaultValue));
                else if (ValueType == typeof(string))
                    return PlayerPrefs.GetString(PlayerPrefKey, Convert.ToString(DefaultValue));
                return DefaultValue;
            }

            public bool GetBoolValue()
            {
                return (bool)GetValue();
            }

            public void SetValue(object value)
            {
                if (ValueType == typeof(bool))
                    PlayerPrefs.SetInt(PlayerPrefKey, (bool)value ? 1 : 0);
                else if (ValueType == typeof(int))
                    PlayerPrefs.SetInt(PlayerPrefKey, (int)value);
                else if (ValueType == typeof(float))
                    PlayerPrefs.SetFloat(PlayerPrefKey, (float)value);
                else if (ValueType == typeof(string))
                    PlayerPrefs.SetString(PlayerPrefKey, (string)value);
                PlayerPrefs.Save();
            }
        }
    }

    public static class Functions
    {
        public static void CreatePicker<T>(UnityAction<T> PickedFunction) where T : Component
        {
            GameObject Picker = new GameObject("Picker");
            Picker PickerComponent = Picker.AddComponent<Picker>();
            PickerComponent.Upds(PickedFunction);
        }

        public static Sprite CreateSprite(Rect rect, Texture2D tex)
        {
            return Sprite.Create(tex, new Rect(rect.position, rect.size), Vector2.one * .5f, 35f);
        }

        public static Sprite CreateSprite(Texture2D tex)
        {
            return Sprite.Create(tex, new Rect(0, 0, (int)tex.width, (int)tex.height), Vector2.one * .5f, 35f);
        }

        public static Texture2D Clone(Texture2D Tex)
        {
            RenderTexture rt = RenderTexture.GetTemporary(Tex.width, Tex.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.sRGB);
            Graphics.Blit(Tex, rt);
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D clone = new Texture2D(Tex.width, Tex.height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            clone.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            clone.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            return clone;
        }
        public static Texture2D Clone(Texture2D Tex, Sprite spr)
        {
            RenderTexture rt = RenderTexture.GetTemporary(Tex.width, Tex.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.sRGB);
            Graphics.Blit(Tex, rt);
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D clone = new Texture2D((int)spr.textureRect.width, (int)spr.textureRect.height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            clone.ReadPixels(spr.textureRect, 0, 0);
            clone.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            return clone;
        }
        public static Texture2D CropToContent(Texture2D tex)
        {
            int width = tex.width;
            int height = tex.height;

            int xMin = width, xMax = 0, yMin = height, yMax = 0;
            bool found = false;

            for (int y = 0; y < height; y++)
            {
            for (int x = 0; x < width; x++)
            {
                if (tex.GetPixel(x, y).a > 0f)
                {
                if (x < xMin) xMin = x;
                if (x > xMax) xMax = x;
                if (y < yMin) yMin = y;
                if (y > yMax) yMax = y;
                found = true;
                }
            }
            }

            if (!found)
            return tex;

            int contentWidth = xMax - xMin + 1;
            int contentHeight = yMax - yMin + 1;

            float origRatio = (float)width / height;
            float contentRatio = (float)contentWidth / contentHeight;

            int padLeft = 0, padRight = 0, padTop = 0, padBottom = 0;

            if (contentRatio > origRatio)
            {
            int targetHeight = Mathf.RoundToInt(contentWidth / origRatio);
            int pad = targetHeight - contentHeight;
            padTop = pad / 2;
            padBottom = pad - padTop;
            }
            else if (contentRatio < origRatio)
            {
            int targetWidth = Mathf.RoundToInt(contentHeight * origRatio);
            int pad = targetWidth - contentWidth;
            padLeft = pad / 2;
            padRight = pad - padLeft;
            }

            int newWidth = contentWidth + padLeft + padRight;
            int newHeight = contentHeight + padTop + padBottom;

            Texture2D newTex = new Texture2D(newWidth, newHeight, tex.format, false);
            newTex.filterMode = tex.filterMode;
            newTex.anisoLevel = tex.anisoLevel;

            Color clear = new Color(0, 0, 0, 0);
            for (int y = 0; y < newHeight; y++)
            for (int x = 0; x < newWidth; x++)
                newTex.SetPixel(x, y, clear);

            for (int y = 0; y < contentHeight; y++)
            {
            for (int x = 0; x < contentWidth; x++)
            {
                Color c = tex.GetPixel(xMin + x, yMin + y);
                newTex.SetPixel(x + padLeft, y + padTop, c);
            }
            }
            newTex.Apply();

            return newTex;
        }
        public static Sprite Clone(Sprite spr)
        {
            Sprite s = Sprite.Create(Clone(spr.texture), new Rect(spr.textureRect.position - spr.textureRectOffset, spr.rect.size), Vector2.one * .5f, spr.pixelsPerUnit, 0U, SpriteMeshType.FullRect, spr.border, false);
            s.name = spr.name;
            return s;
        }
        public static Sprite Clone(Sprite spr, Texture2D tex)
        {
            return Sprite.Create(tex, new Rect(spr.textureRect.position - spr.textureRectOffset, spr.rect.size), Vector2.one * .5f, spr.pixelsPerUnit, 0U, SpriteMeshType.FullRect, spr.border, false);
        }
        public static int GetArea(Texture2D Tex, Rect rect = default)
        {
            int res = 0;
            if (rect != default)
            {
                foreach (Color i in Tex.GetPixels((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height))
                {
                    if (i.a > 0) ++res;
                }
            }
            else
            {
                foreach (Color i in Tex.GetPixels())
                {
                    if (i.a > 0) ++res;
                }
            }
            return res;
        }
    }

    public class MrNegative : Power, Mod.ModAPIPlus.IUse2
    {
        public PersonBehaviour Person;
        public static float GrayStrength = .9f;
        public static int PixelPerTurn = 2;
        public static float TurnDuration = .001f;
        public static float ContrastStrength = 1.5f;
        public static float StrengthDark = 2f;
        public static float StrengthLight = 1.2f;
        public static float Midpoint = .95f;
        public static Dictionary<string, int> LimbNameIndex = new Dictionary<string, int>(){
            {"Head", 0},
            {"UpperBody",1},
            {"MiddleBody",2},
            {"LowerBody",3},
            {"UpperLegFront",4},
            {"LowerLegFront",5},
            {"FootFront",6},
            {"UpperLeg",7},
            {"LowerLeg",8},
            {"Foot",9},
            {"UpperArmFront",10},
            {"LowerArmFront",11},
            {"UpperArm",12},
            {"LowerArm",13}
        };
        public static Dictionary<int, int> Order = new Dictionary<int, int>(){
            {0,0},
            {1,1},
            {2,2},
            {3,3},
            {4,4},
            {5,5},
            {6,6},
            {7,4},
            {8,5},
            {9,6},
            {10,1},
            {11,2},
            {12,1},
            {13,2},
        };
        public static GameObject DevilEffect;
        public static GameObject DevilAura;
        public static GameObject DarknessPrefab;
        public static GameObject EnergyBlast;
        public static GameObject DevilExplosion;
        public static GameObject EnergyCharge;
        public Texture2D[] OriginalTexture = new Texture2D[14];
        private bool Transformed = false;
        private Dictionary<int, bool> CurrentOrder;
        private readonly ParticleSystem[] Auras = new ParticleSystem[14];
        private readonly GameObject[] Darknesses = new GameObject[14];
        private bool SkinChangedMid = false;
        bool inverted;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour limb, Sprite Icon)
        {
            MrNegative neg = limb.gameObject.AddComponent<MrNegative>();
            neg.Person = Person;
            Power pow = neg;
            pow.Name = "Negative Form";
            pow.Description = "Transforms the user into a negative version of themself.<color=\"yellow\">\n This power allows the user to transform their limbs into a negative state, altering their appearance and functionality. You can also revert the user to their original form by disabling the power.";
            pow.icon = Icon;
            pow.targetLimb = TargettedLimb.Internal;
            return pow;
        }

        public override void Start()
        {
            base.Start();

            for (int i = 0; i < 14; ++i)
            {
                if (!Transformed) OriginalTexture[i] = Functions.Clone(Person.Limbs[i].SkinMaterialHandler.renderer.sprite.texture);
                Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Functions.Clone(Person.Limbs[i].SkinMaterialHandler.renderer.sprite);

                ParticleSystem Aura = Instantiate(DevilAura, Person.Limbs[i].transform).GetComponent<ParticleSystem>();
                Aura.Stop();

                GameObject Darkness = Instantiate(DarknessPrefab, Person.Limbs[i].transform);
                Darkness.transform.localScale /= 30f;
                Darkness.GetComponent<SpriteRenderer>().color = new Color(1, 1, 0, .03f);

                Auras[i] = Aura;
                Darknesses[i] = Darkness;
            }
        }

        public override void EnablePower()
        {
            base.EnablePower();

        }

        public void Use2()
        {
            if (!Enabled || SkinChangedMid)
                return;

            if (inverted)
            {
                inverted = false;
                CurrentOrder = new Dictionary<int, bool>();
                for (int i = 0; i <= 7; ++i)
                {
                    CurrentOrder.Add(i, false);
                }
                CurrentOrder[0] = true;
                for (int i = 0; i < Person.Limbs.Length; ++i)
                {
                    StartCoroutine(TransformBackLimb(Person.Limbs[i].SkinMaterialHandler.renderer.sprite.texture, Person.Limbs[i], i, 6 - (i < 14 ? Order[i] : 0)));
                }
            }
            else
            {
                inverted = true;
                SkinChangedMid = false;
                CurrentOrder = new Dictionary<int, bool>();
                for (int i = 0; i <= 7; ++i)
                {
                    CurrentOrder.Add(i, false);
                }
                CurrentOrder[0] = true;
                for (int i = 0; i < Person.Limbs.Length; ++i)
                {
                    StartCoroutine(TransformFormLimb(Person.Limbs[i].SkinMaterialHandler.renderer.sprite.texture, Person.Limbs[i], i, i < 14 ? Order[i] : 0));
                }
            }
        }

        public override void DisablePower()
        {
            base.DisablePower();
            CurrentOrder = new Dictionary<int, bool>();
            for (int i = 0; i <= 7; ++i)
            {
                CurrentOrder.Add(i, false);
            }
            CurrentOrder[0] = true;
            for (int i = 0; i < Person.Limbs.Length; ++i)
            {
                StartCoroutine(TransformBackLimb(Person.Limbs[i].SkinMaterialHandler.renderer.sprite.texture, Person.Limbs[i], i, 6 - (i < 14 ? Order[i] : 0)));
            }
        }

        public void SkinChanged() => SkinChangedMid = true;

        IEnumerator TransformFormLimb(Texture2D Tex, LimbBehaviour Limb, int index, int Order, bool reversed = false)
        {
            yield return new WaitUntil(() => CurrentOrder[Order]);
            int count = 0;
            for (int y = Tex.height - 1; y >= 0; --y)
            {
                for (int x = Tex.width - 1; x >= 0; --x)
                {
                    Color clr = Tex.GetPixel(reversed ? Tex.width - 1 - x : x, reversed ? Tex.height - 1 - y : y);

                    if (clr.a == 0) continue;

                    NegativeFilter(ref clr, true);

                    if (Limb == Limb.Person.Limbs[0] && x == 25 && y == 23) clr = Color.white * .9f;

                    Tex.SetPixel(reversed ? Tex.width - 1 - x : x, reversed ? Tex.height - 1 - y : y, clr);
                    ++count;
                    if (count == PixelPerTurn)
                    {
                        Tex.Apply();
                        count = 0;
                        yield return new WaitForSeconds(TurnDuration);
                    }
                }
            }
            CurrentOrder[Order + 1] = true;
            Tex.Apply();
            Darknesses[index].SetActive(true);
            Auras[index].Play();
        }

        IEnumerator TransformBackLimb(Texture2D Tex, LimbBehaviour Limb, int index, int Order, bool reversed = true)
        {
            yield return new WaitUntil(() => CurrentOrder[Order]);
            if (SkinChangedMid)
            {
                yield return new WaitForSeconds(.5f);
            }
            else
            {
                int count = 0;
                for (int y = Tex.height - 1; y >= 0; --y)
                {
                    for (int x = Tex.width - 1; x >= 0; --x)
                    {
                        Color clr = OriginalTexture[index].GetPixel(reversed ? Tex.width - 1 - x : x, reversed ? Tex.height - 1 - y : y);

                        if (clr.a == 0) continue;

                        Tex.SetPixel(reversed ? Tex.width - 1 - x : x, reversed ? Tex.height - 1 - y : y, clr);
                        ++count;
                        if (count == PixelPerTurn)
                        {
                            Tex.Apply();
                            count = 0;
                            yield return new WaitForSeconds(TurnDuration);
                        }
                    }
                }
                Tex.Apply();
            }
            CurrentOrder[Order + 1] = true;
            Darknesses[index].SetActive(false);
            Auras[index].Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        public static void NegativeFilter(ref Color clr, bool FixShades = false, float Offset = 1f)
        {
            clr.r = 1 - clr.r;
            clr.g = 1 - clr.g;
            clr.b = 1 - clr.b;

            float gray = (clr.r + clr.g + clr.b) / 3f;
            clr.r = Mathf.Lerp(clr.r, gray, GrayStrength);
            clr.g = Mathf.Lerp(clr.g, gray, GrayStrength);
            clr.b = Mathf.Lerp(clr.b, gray, GrayStrength);

            clr.r = Mathf.Clamp01((clr.r - 0.5f) * ContrastStrength + 0.5f);
            clr.g = Mathf.Clamp01((clr.g - 0.5f) * ContrastStrength + 0.5f);
            clr.b = Mathf.Clamp01((clr.b - 0.5f) * ContrastStrength + 0.5f);

            if (gray > Offset * .7f && FixShades)
            {
                clr.r = 1 - AdjustChannel(clr.r) + .7f;
                clr.g = 1 - AdjustChannel(clr.g) + .7f;
                clr.b = 1 - AdjustChannel(clr.b) + .7f;
            }
        }

        public static float AdjustChannel(float c)
        {
            if (c < Midpoint)
            {
                return Mathf.Clamp01(Midpoint * Mathf.Pow(c / Midpoint, StrengthDark));
            }
            else
            {
                return Mathf.Clamp01(Midpoint + (1 - Midpoint) * Mathf.Pow((c - Midpoint) / (1 - Midpoint), 1 / StrengthLight));
            }
        }

        public class EnergyBlastPow : Power
        {
            public static float DamagePerSecond = 100f;
            public LimbBehaviour Limb;
            private ParticleSystem Beam;
            private bool Activated = false;
            public override void Start()
            {
                base.Start();
                Beam = Instantiate(EnergyBlast, transform).GetComponent<ParticleSystem>();
                Beam.transform.localPosition = new Vector3(0f, -.4f, 0f);
                Beam.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                Beam.gameObject.AddComponent<ParticleBehaviour>();
                Beam.Stop();
            }
            public static Power SetPower(LimbBehaviour Limb, Sprite Icon)
            {
                EnergyBlastPow cor = Limb.gameObject.AddComponent<EnergyBlastPow>();
                cor.Limb = Limb;
                Power pow = cor;
                pow.Name = "Energy Blast";
                pow.icon = Icon;
                if (Limb.name.Contains("Front")) pow.targetLimb = TargettedLimb.FrontArm;
                else pow.targetLimb = TargettedLimb.BackArm;
                return pow;
            }
            public void Use()
            {
                if (!Enabled) return;
                Activated = !Activated;
                if (Activated) Beam.Play();
                else Beam.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            public override void DisablePower()
            {
                base.DisablePower();
                if (Activated) Beam.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            public void OnDestroy()
            {
                if (Activated) Beam.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                Destroy(Beam.gameObject, Beam.main.duration + Beam.main.startLifetime.constantMax);
            }
            private class ParticleBehaviour : MonoBehaviour
            {
                public void OnParticleCollision(GameObject other)
                {
                    ParticleSystem Explosion = Instantiate(DevilExplosion, other.transform.position, Quaternion.identity).GetComponent<ParticleSystem>();
                    Explosion.transform.localScale /= 2f;
                    Explosion.transform.GetChild(0).localScale /= 2f;
                    Destroy(Explosion, Explosion.main.duration + Explosion.main.startLifetime.constantMax);
                    if (other.TryGetComponent(out LimbBehaviour Limb))
                    {
                        Limb.Damage(DamagePerSecond * Time.deltaTime);
                    }
                    other.SendMessage("Charge");
                }
            }
        }

        public class Corrupt : Power, Mod.ModAPIPlus.IUse2
        {
            public LimbBehaviour Limb;
            private GameObject Effect;
            private bool Activated = false;

            public static Power SetPower(LimbBehaviour Limb, Sprite Icon)
            {
                Corrupt cor = Limb.gameObject.AddComponent<Corrupt>();
                cor.Limb = Limb;
                Power pow = cor;
                pow.Name = "Corruption";
                pow.icon = Icon;
                if (Limb.name.Contains("Front")) pow.targetLimb = TargettedLimb.FrontArm;
                else pow.targetLimb = TargettedLimb.BackArm;
                return pow;
            }

            public void Use2()
            {
                if (!Enabled) return;
                Activated = !Activated;
                if (Activated) PlayEffect();
                else StopEffect();
            }

            private void PlayEffect()
            {
                Effect = Instantiate(DevilEffect);
                GameObject Darkness = Instantiate(DarknessPrefab, Effect.transform);
                Darkness.transform.localScale /= 20f;
                Darkness.GetComponent<SpriteRenderer>().color = new Color(1, 1, 0, .05f);

                MovementParent P = Effect.AddComponent<MovementParent>();
                P.Parent = transform;
                P.Offset = new Vector3(0f, -.2f, 0f);
            }

            private void StopEffect()
            {
                ParticleSystem PS = Effect.transform.GetChild(0).GetComponent<ParticleSystem>();
                PS.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                Destroy(Effect, PS.main.duration + PS.main.startLifetime.constantMax);
            }

            public override void DisablePower()
            {
                base.DisablePower();
                if (Effect) StopEffect();
            }

            public void OnDestroy()
            {
                if (Effect)
                {
                    StopEffect();
                }
            }

            public void OnCollisionEnter2D(Collision2D Collision)
            {

                if (!Activated) return;

                if (Collision.gameObject.TryGetComponent(out LimbBehaviour Limb))
                {
                    if (Limb.Person.gameObject.HasComponent<Corrupted>()) return;
                    Limb.Person.gameObject.AddComponent<Corrupted>().Person = Limb.Person;
                    Activated = false;

                    MovementParent MP = Effect.GetComponent<MovementParent>();
                    MP.Parent = Collision.transform;
                    MP.Offset = Collision.transform.InverseTransformPoint(Collision.contacts[0].point);
                    StopEffect();

                    Debug.Log($"Corrupted {Limb.Person.gameObject.name}.");
                }
                else if (!Collision.transform.root.gameObject.HasComponent<InvertedWeapon>() && Collision.transform.root.name != "WORLD")
                {
                    Activated = false;
                    Collision.transform.root.gameObject.AddComponent<InvertedWeapon>();
                    MovementParent MP = Effect.GetComponent<MovementParent>();
                    MP.Parent = Collision.transform;
                    MP.Offset = Collision.transform.InverseTransformPoint(Collision.contacts[0].point);
                    StopEffect();
                }
            }
            public void FixedUpdate()
            {
                if (Activated && Limb.GripBehaviour.isHolding && !Limb.GripBehaviour.CurrentlyHolding.gameObject.HasComponent<InvertedWeapon>())
                {
                    Limb.GripBehaviour.CurrentlyHolding.gameObject.AddComponent<InvertedWeapon>();
                    StartCoroutine(Utils.DelayCoroutine(1, StopEffect));
                }
            }
        }

        public class Corrupted : MonoBehaviour
        {
            public PersonBehaviour Person;
            public static int Divisor = 110;
            private Texture2D[] OriginalTexture;
            private int Count;
            private Dictionary<int, bool> CurrentOrder;
            private bool SkinChangedMid = false;
            public void SkinChanged() => SkinChangedMid = true;

            public void Start()
            {
                OriginalTexture = new Texture2D[Person.Limbs.Length];
                for (int i = 0; i < Person.Limbs.Length; ++i)
                {
                    OriginalTexture[i] = Person.Limbs[i].SkinMaterialHandler.renderer.sprite.texture;
                    Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Functions.Clone(Person.Limbs[i].SkinMaterialHandler.renderer.sprite);
                }
                CurrentOrder = new Dictionary<int, bool>();
                for (int i = 0; i <= 7; ++i)
                {
                    CurrentOrder.Add(i, false);
                }
                CurrentOrder[0] = true;
                for (int i = 0; i < Person.Limbs.Length; ++i)
                {
                    StartCoroutine(TransformFormLimb(Person.Limbs[i].SkinMaterialHandler.renderer.sprite.texture, Person.Limbs[i], i < 14 ? Order[i] : 0));
                }
            }
            public IEnumerator Destroy()
            {
                Count = 0;
                CurrentOrder = new Dictionary<int, bool>();
                for (int i = 0; i <= 7; ++i)
                {
                    CurrentOrder.Add(i, false);
                }
                CurrentOrder[0] = true;
                for (int i = 0; i < Person.Limbs.Length; ++i)
                {
                    StartCoroutine(TransformBackLimb(Person.Limbs[i].SkinMaterialHandler.renderer.sprite.texture, Person.Limbs[i], i, 6 - (i < 14 ? Order[i] : 0), true));
                }
                yield return new WaitUntil(() => Count == Person.Limbs.Length);
                Destroy(this);
            }

            IEnumerator TransformFormLimb(Texture2D Tex, LimbBehaviour Limb, int Order, bool reversed = false)
            {
                yield return new WaitUntil(() => CurrentOrder[Order]);
                foreach (SpriteRenderer SR in Limb.GetComponentsInChildren<SpriteRenderer>().Where(i => i != Limb.SkinMaterialHandler.renderer))
                {
                    if (SR.material.name.Contains("LightSprite") || SR.gameObject.HasComponent<LightSprite>()) continue;
                    StartCoroutine(TransformForm(SR));
                }
                foreach (LineRenderer LR in Limb.GetComponentsInChildren<LineRenderer>())
                {
                    StartCoroutine(TransformFormLR(LR));
                }
                int count = 0;
                Vector2 Size = Limb.SkinMaterialHandler.renderer.sprite.rect.size;
                Vector2 Point = Limb.SkinMaterialHandler.renderer.sprite.rect.position;
                float OverallSize = Functions.GetArea(Tex);
                for (int y = (int)(Point.y + Size.y - 1); y >= (int)Point.y; --y)
                {
                    for (int x = (int)(Point.x + Size.x - 1); x >= (int)Point.x; --x)
                    {
                        Color clr = Tex.GetPixel(reversed ? Tex.width - 1 - x : x, reversed ? Tex.height - 1 - y : y);

                        if (clr.a == 0) continue;

                        NegativeFilter(ref clr);

                        Tex.SetPixel(reversed ? Tex.width - 1 - x : x, reversed ? Tex.height - 1 - y : y, clr);
                        ++count;
                        if (count == (int)(PixelPerTurn * OverallSize / Divisor))
                        {
                            Tex.Apply();
                            count = 0;
                            yield return new WaitForSeconds(TurnDuration);
                        }
                    }
                }
                CurrentOrder[Order + 1] = true;
                Tex.Apply();
            }

            IEnumerator TransformForm(SpriteRenderer ChildSprite)
            {
                int count = 0;
                var cs = ChildSprite.gameObject.AddComponent<CorruptedChildSprite>();
                cs.OriginalTex = ChildSprite.sprite.texture;
                cs.SR = ChildSprite;
                Texture2D Clone = Functions.Clone(ChildSprite.sprite.texture);
                if (cs.transform.parent.TryGetComponent<Cape>(out var cape))
                    if (cape.CapeCollar = ChildSprite.sprite)
                        cape.CapeCollar = Functions.Clone(ChildSprite.sprite, Clone);
                ChildSprite.sprite = Functions.Clone(ChildSprite.sprite, Clone);
                int OverallSize = Functions.GetArea(Clone);
                for (int y = Clone.height - 1; y >= 0; --y)
                {
                    for (int x = Clone.width - 1; x >= 0; --x)
                    {
                        Color clr = Clone.GetPixel(x, y);

                        if (clr.a == 0) continue;

                        NegativeFilter(ref clr);

                        Clone.SetPixel(x, y, clr);
                        ++count;
                        if (count >= PixelPerTurn * OverallSize / Divisor)
                        {
                            Clone.Apply();
                            count = 0;
                            yield return new WaitForSeconds(TurnDuration);
                        }
                    }
                }
                Clone.Apply();
            }

            IEnumerator TransformFormLR(LineRenderer LR)
            {
                Debug.Log("hi");
                int count = 0;
                var cs = LR.gameObject.AddComponent<CorruptedChildSprite>();
                Texture2D origTex = LR.material.mainTexture as Texture2D;
                cs.OriginalTex = origTex;
                cs.LR = LR;
                if (origTex == null) yield break;
                Texture2D clone = Functions.Clone(origTex);
                LR.material.mainTexture = clone;
                if (LR.TryGetComponent<Cape>(out var cape))
                    cape.capeTexture = clone;
                if (LR.TryGetComponent<Tail>(out var cape2))
                    cape2.capeTexture = clone;
                int OverallSize = Functions.GetArea(clone);
                for (int y = clone.height - 1; y >= 0; --y)
                {
                    for (int x = clone.width - 1; x >= 0; --x)
                    {
                        Color clr = clone.GetPixel(x, y);

                        if (clr.a == 0) continue;

                        NegativeFilter(ref clr);

                        clone.SetPixel(x, y, clr);
                        ++count;
                        clone.Apply();
                        yield return null;
                        if (count >= PixelPerTurn * OverallSize / Divisor)
                        {
                            clone.Apply();
                            count = 0;
                        }
                    }
                }
                clone.Apply();
            }

            IEnumerator TransformBack(CorruptedChildSprite ChildSprite)
            {
                int count = 0;
                Texture2D Orig = ChildSprite.OriginalTex;
                if (ChildSprite.SR != null)
                {
                    Texture2D Clone = Functions.Clone(ChildSprite.SR.sprite.texture);
                    ChildSprite.SR.sprite = Functions.Clone(ChildSprite.SR.sprite, Clone);
                    int OverallSize = Functions.GetArea(Clone);
                    for (int y = Clone.height - 1; y >= 0; --y)
                    {
                        for (int x = Clone.width - 1; x >= 0; --x)
                        {
                            Color clr = Orig.GetPixel(x, y);

                            if (clr.a == 0) continue;

                            Clone.SetPixel(x, y, clr);
                            ++count;
                            if (count == PixelPerTurn * OverallSize / Divisor)
                            {
                                Clone.Apply();
                                count = 0;
                                yield return new WaitForSeconds(TurnDuration);
                            }
                        }
                    }
                    ChildSprite.SR.sprite = Functions.Clone(ChildSprite.SR.sprite, Orig);
                }
                if (ChildSprite.LR != null)
                {
                    Texture2D Clone = Functions.Clone((Texture2D)ChildSprite.LR.material.mainTexture);
                    ChildSprite.LR.material.mainTexture = Clone;
                    int OverallSize = Functions.GetArea(Clone);
                    for (int y = Clone.height - 1; y >= 0; --y)
                    {
                        for (int x = Clone.width - 1; x >= 0; --x)
                        {
                            Color clr = Orig.GetPixel(x, y);

                            if (clr.a == 0) continue;

                            Clone.SetPixel(x, y, clr);
                            ++count;
                            if (count == PixelPerTurn * OverallSize / Divisor)
                            {
                                Clone.Apply();
                                count = 0;
                                yield return new WaitForSeconds(TurnDuration);
                            }
                        }
                    }
                    ChildSprite.LR.material.mainTexture = Orig;
                }
            }

            IEnumerator TransformBackLR(CorruptedChildSprite ChildSprite)
            {
                int count = 0;
                Texture2D Orig = ChildSprite.OriginalTex;
                Texture2D Clone = Functions.Clone((Texture2D)ChildSprite.LR.material.mainTexture);
                ChildSprite.LR.material.mainTexture = Clone;
                int OverallSize = Functions.GetArea(Clone);
                for (int y = Clone.height - 1; y >= 0; --y)
                {
                    for (int x = Clone.width - 1; x >= 0; --x)
                    {
                        Color clr = Orig.GetPixel(x, y);

                        if (clr.a == 0) continue;

                        Clone.SetPixel(x, y, clr);
                        ++count;
                        if (count == PixelPerTurn * OverallSize / Divisor)
                        {
                            Clone.Apply();
                            count = 0;
                            yield return new WaitForSeconds(TurnDuration);
                        }
                    }
                }
                ChildSprite.LR.material.mainTexture = Orig;
            }

            public class CorruptedChildSprite : MonoBehaviour
            {
                public Texture2D OriginalTex;
                public SpriteRenderer SR;
                public LineRenderer LR;
            }

            IEnumerator TransformBackLimb(Texture2D Tex, LimbBehaviour Limb, int index, int Order, bool reversed = true)
            {
                yield return new WaitUntil(() => CurrentOrder[Order]);
                foreach (CorruptedChildSprite CS in Limb.GetComponentsInChildren<CorruptedChildSprite>())
                {
                    StartCoroutine(TransformBack(CS));
                }
                if (SkinChangedMid)
                {
                    yield return new WaitForSeconds(.5f);
                }
                else
                {
                    int count = 0;
                    Vector2 Size = Limb.SkinMaterialHandler.renderer.sprite.rect.size;
                    Vector2 Point = Limb.SkinMaterialHandler.renderer.sprite.rect.position;
                    float OverallSize = Functions.GetArea(Tex);
                    for (int y = (int)(Point.y + Size.y - 1); y >= (int)Point.y; --y)
                    {
                        for (int x = (int)(Point.x + Size.x - 1); x >= (int)Point.x; --x)
                        {
                            Color clr = OriginalTexture[index].GetPixel(reversed ? Tex.width - 1 - x : x, reversed ? Tex.height - 1 - y : y);

                            if (clr.a == 0) continue;

                            Tex.SetPixel(reversed ? Tex.width - 1 - x : x, reversed ? Tex.height - 1 - y : y, clr);
                            ++count;
                            if (count == PixelPerTurn * OverallSize / Divisor)
                            {
                                Tex.Apply();
                                count = 0;
                                yield return new WaitForSeconds(TurnDuration);
                            }
                        }
                    }
                    Tex.Apply();
                }
                CurrentOrder[Order + 1] = true;
                ++Count;
            }
        }

        public class InvertedWeapon : MonoBehaviour
        {
            public static float ForceMultiplier = 10f;
            private ParticleSystem[] PSArr;
            private bool Charged = false;
            public void Start()
            {
                foreach (SpriteRenderer SR in gameObject.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    if (SR.material.name.Contains("LightSprite") || SR.gameObject.HasComponent<LightSprite>()) continue;
                    SR.gameObject.AddComponent<Effect>().SR = SR;
                }
                GameObject EC = Instantiate(EnergyCharge, transform);
                PSArr = EC.GetComponentsInChildren<ParticleSystem>();
                foreach (ParticleSystem PS in PSArr)
                {
                    var Shape = PS.shape;
                    Shape.spriteRenderer = PS.transform.parent.parent.GetComponent<SpriteRenderer>();
                    var main = PS.main;
                    main.stopAction = ParticleSystemStopAction.None;
                    PS.Stop();
                }
            }
            public void Charge()
            {
                if (Charged) return;
                foreach (ParticleSystem PS in PSArr) PS.Play();
                Charged = true;
            }
            private void Stop()
            {
                foreach (ParticleSystem PS in PSArr) PS.Stop();
                Charged = false;
            }
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (!Charged) return;
                ParticleSystem Explosion = Instantiate(DevilExplosion, other.transform.position, Quaternion.identity).GetComponent<ParticleSystem>();
                Explosion.transform.localScale /= 2f;
                Explosion.transform.GetChild(0).localScale /= 2f;
                Destroy(Explosion, Explosion.main.duration + Explosion.main.startLifetime.constantMax);
                if (other.gameObject.TryGetComponent(out LimbBehaviour Limb))
                {
                    Limb.Damage(EnergyBlastPow.DamagePerSecond * Time.deltaTime);
                    Stop();
                }
                other.rigidbody.AddForceAtPosition(other.otherRigidbody.velocity.normalized * ForceMultiplier, other.contacts.PickRandom().point, ForceMode2D.Impulse);
            }
            private class Effect : MonoBehaviour
            {
                public SpriteRenderer SR;
                public void Start()
                {
                    StartCoroutine(TransformForm(SR));
                }
                IEnumerator TransformForm(SpriteRenderer ChildSprite)
                {
                    int count = 0;
                    Texture2D Clone = Functions.Clone(ChildSprite.sprite.texture);
                    Clone.name = "inverted shit";
                    Debug.Log(ChildSprite.sprite.pivot);
                    ChildSprite.sprite = Functions.Clone(ChildSprite.sprite, Clone);

                    Vector2 Size = ChildSprite.sprite.rect.size;
                    Vector2 Point = ChildSprite.sprite.textureRect.position;
                    float OverallSize = Functions.GetArea(Clone, ChildSprite.sprite.rect);
                    for (int y = (int)(Point.y + Size.y - 1); y >= (int)Point.y; --y)
                    {
                        for (int x = (int)(Point.x + Size.x - 1); x >= (int)Point.x; --x)
                        {
                            Color clr = Clone.GetPixel(x, y);

                            if (clr.a == 0) continue;

                            NegativeFilter(ref clr);

                            Clone.SetPixel(x, y, clr);
                            ++count;
                            if (count == (int)(PixelPerTurn * OverallSize / Corrupted.Divisor))
                            {
                                Clone.Apply();
                                count = 0;
                                yield return new WaitForSeconds(TurnDuration);
                            }
                        }
                    }
                    Clone.Apply();
                }
            }
        }
    }

    public class MovementParent : MonoBehaviour
    {
        public Transform Parent;
        public Vector3 Offset;
        public void Update()
        {
            if (Parent) transform.position = Parent.TransformPoint(Offset);
        }
    }

    public class Picker : MonoBehaviour
    {
        private LightSprite Light;
        public void Upds<T>(UnityAction<T> Action) where T : Component
        {
            Light = ModAPI.CreateLight(null, Color.yellow, 1, 3);
            StartCoroutine(Upd(Action));
        }
        public IEnumerator Upd<T>(UnityAction<T> Action) where T : Component
        {
            Light.transform.position = Global.main.MousePosition;
            if (Input.GetMouseButtonDown(0) && SelectionController.Main.CurrentlyUnderMouse)
            {
                Component Comp = SelectionController.Main.CurrentlyUnderMouse.gameObject.GetComponent(typeof(T));
                if (Comp)
                {
                    Action.Invoke((T)Comp);

                    Destroy(Light.gameObject);
                    Destroy(gameObject);
                }
            }
            yield return new WaitForEndOfFrame();
            StartCoroutine(Upd(Action));
        }
    }

    public class LimbReattacher : MonoBehaviour
    {
        public bool Reattaching = false;
        public LimbBehaviour target;
        public LimbBehaviour limb;

        public void Start()
        {
            limb = GetComponent<LimbBehaviour>();
        }

        public void FixedUpdate()
        {
            if (!Reattaching)
                return;

            if (!Reattaching)
                return;

            if (gameObject.name == "UpperBody")
            {
                target = limb.Person.Limbs.FirstOrDefault(x => x.name == "MiddleBody");
            }
            else
            {
                target = ModUtils.WhatToConnectTo(limb);
            }

            if (target != null && target != gameObject)
            {
                var rb = GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector2 direction = (target.transform.position - transform.position).normalized;
                    float speed = 5f;
                    rb.velocity = Vector2.Lerp(rb.velocity, rb.velocity + direction * speed, Time.fixedDeltaTime * 5f);
                }
            }

            if (Vector2.Distance(target.transform.position, transform.position) < 0.5)
            {
                Reconnect();
            }
            else if (Vector2.Distance(target.transform.position, transform.position) < 3)
            {
                if (!Reattaching)
                    return;

                if (gameObject.name == "UpperBody")
                {
                    target = limb.Person.Limbs.FirstOrDefault(x => x.name == "MiddleBody");
                }
                else
                {
                    target = ModUtils.WhatToConnectTo(limb);
                }

                if (target != null && target != gameObject)
                {
                    var rb = GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        Vector2 direction = (target.transform.position - transform.position).normalized;
                        float speed = 5f;
                        rb.velocity = Vector2.Lerp(rb.velocity, rb.velocity + direction * speed, Time.fixedDeltaTime * 5f);
                    }
                }

                if (Vector2.Distance(target.transform.position, transform.position) < 0.5)
                {
                    Reconnect();
                }
            }


        }

        public void OnJointBreak2D()
        {
            if (GetComponent<LimbBehaviour>().IsDismembered)
                StartCoroutine(ReattachCoroutine());
        }

        public IEnumerator ReattachCoroutine()
        {
            yield return new WaitForSeconds(0.5f);
            Reattaching = true;
        }

        public void Reconnect()
        {
            Reattaching = false;
            PhysicalBehaviour physical = GetComponent<PhysicalBehaviour>();
            PersonBehaviour person = physical.GetComponentInParent<PersonBehaviour>();
            Reattaching = false;
            if (!physical.isDisintegrated && person && physical.TryGetComponent(out LimbBehaviour limb) && physical.TryGetComponent(out ConnectedNodeBehaviour node) && physical.TryGetComponent(out CirculationBehaviour circulation))
            {
                ModUtils.RealignLimb(limb);
                if (limb.TryGetComponent<GoreStringBehaviour>(out var gor))
                {
                    gor.DestroyJoint();
                }

                if (limb.IsDismembered || ModUtils.IsConnectionGone(limb))
                {
                    node.IsRoot = true;
                    limb.IsDismembered = false;
                    circulation.IsDisconnected = true;
                    if (limb.name != "MiddleBody" && !limb.HasJoint && limb.TryGetComponent(out Mod.LimbLoggerBehaviour logger) && logger.ConnectedBody.TryGetComponent(out CirculationBehaviour connectedCirculation) && logger.ConnectedBody.TryGetComponent(out ConnectedNodeBehaviour connectedNode) && logger.ConnectedBody.TryGetComponent(out LimbBehaviour connectedLimb))
                    {
                        limb.Joint = limb.gameObject.AddComponent<HingeJoint2D>();
                        limb.Joint.autoConfigureConnectedAnchor = false;
                        limb.HasJoint = true;
                        limb.Joint.useMotor = true;
                        JointAngleLimits2D limits = limb.Joint.limits;
                        limits.min = limb.OriginalJointLimits.x;
                        limits.max = limb.OriginalJointLimits.y;
                        if (limb.Broken)
                        {
                            limits.max = Mathf.Lerp(limits.max, 180f, 0.5f);
                            limits.min = Mathf.Lerp(limits.min, -180f, 0.5f);
                        }
                        limb.Joint.limits = limits;
                        limb.Joint.anchor = logger.Anchor;
                        limb.Joint.connectedAnchor = logger.ConnectedAnchor;
                        limb.Joint.connectedBody = logger.ConnectedBody;
                        limb.gameObject.GetOrAddComponent<JointBreakFixerBehaviour>();
                        if (limb.CirculationBehaviour.BleedingRate == 10f)
                        {
                            limb.CirculationBehaviour.BleedingRate = 0f;
                        }
                        if (connectedCirculation.BleedingRate == 10f)
                        {
                            connectedCirculation.BleedingRate = 0f;
                        }
                        if (limb.HasBrain && connectedNode)
                        {
                            connectedNode.IsRoot = true;
                        }
                        if (circulation.WasInitiallyPumping && connectedNode && connectedCirculation)
                        {
                            connectedNode.IsRoot = true;
                            connectedLimb.IsDismembered = false;
                            connectedCirculation.IsDisconnected = true;
                            ForceCirculationBehaviour artificial = ModUtils.WhatToConnectTo(connectedLimb).gameObject.GetOrAddComponent<ForceCirculationBehaviour>();
                            if (!artificial.circulations.Contains(connectedCirculation) && artificial)
                            {
                                artificial.circulations.Add(connectedCirculation);
                            }
                        }
                        if (limb.BreakingThreshold < logger.BreakingThreshold)
                        {
                            limb.BreakingThreshold = logger.BreakingThreshold;
                        }
                        limb.Joint.useLimits = logger.UseLimits;
                    }
                }
                if (limb.name == "MiddleBody")
                {
                    if (!ModUtils.WhatToConnectTo(limb).NodeBehaviour.IsConnectedTo(node))
                    {
                        node.IsRoot = true;
                        limb.IsDismembered = false;
                        circulation.IsDisconnected = true;
                    }
                }
                if (circulation.IsDisconnected)
                {
                    ForceCirculationBehaviour artificial = ModUtils.WhatToConnectTo(limb).gameObject.GetOrAddComponent<ForceCirculationBehaviour>();
                    if (!artificial.circulations.Contains(circulation) && artificial)
                    {
                        artificial.circulations.Add(circulation);
                    }
                }
            }
        }

        private class JointBreakFixerBehaviour : MonoBehaviour
        {
            private void OnJointBreak2D(Joint2D joint)
            {
                if (TryGetComponent(out LimbBehaviour limb) && TryGetComponent(out CirculationBehaviour circulation) && TryGetComponent(out ConnectedNodeBehaviour node) && TryGetComponent(out Mod.LimbLoggerBehaviour logger) && logger.ConnectedBody.TryGetComponent(out ConnectedNodeBehaviour connectedNode) && logger.ConnectedBody.TryGetComponent(out CirculationBehaviour connectedCirculation) && !node.IsConnectedTo(connectedNode))
                {
                    if (joint != limb.Joint)
                    {
                        return;
                    }
                    if (circulation.IsDisconnected)
                    {
                        connectedCirculation.BleedingRate += 10f;
                    }
                    if (ModUtils.WhatToConnectTo(limb).TryGetComponent(out ForceCirculationBehaviour artificial))
                    {
                        if (artificial.circulations.Contains(circulation))
                        {
                            artificial.circulations.Remove(circulation);
                        }
                        if (artificial.circulations.Count <= 0)
                        {
                            Destroy(artificial);
                        }
                    }
                    else if (limb.name == "UpperBody" && limb.TryGetComponent(out artificial) && connectedCirculation)
                    {
                        if (artificial.circulations.Contains(connectedCirculation))
                        {
                            artificial.circulations.Remove(connectedCirculation);
                        }
                        if (artificial.circulations.Count <= 0)
                        {
                            Destroy(artificial);
                        }
                    }
                    if (limb.name != "Head")
                    {
                        node.IsRoot = false;
                        if (limb.name == "UpperBody")
                        {
                            connectedNode.IsRoot = false;
                        }
                    }
                    else
                    {
                        connectedNode.IsRoot = false;
                    }
                }
            }
        }
    }

    public class ForceCirculationBehaviour : MonoBehaviour
    {
        public List<CirculationBehaviour> circulations = new List<CirculationBehaviour>();
        PersonBehaviour person;
        LimbBehaviour limb;
        CirculationBehaviour circulation;

        private void Awake()
        {
            circulation = GetComponent<CirculationBehaviour>();
            person = GetComponentInParent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();
        }

        private void FixedUpdate()
        {
            if (circulation && person && limb)
            {
                float amount = Time.fixedDeltaTime;
                foreach (CirculationBehaviour i in circulations)
                {
                    if (!i.Limb.PhysicalBehaviour.isDisintegrated && i.IsDisconnected)
                    {
                        Utils.TransferEnergyFixedRate(i.Limb.PhysicalBehaviour, limb.PhysicalBehaviour);
                        Utils.AverageTemperature(i.Limb.PhysicalBehaviour, limb.PhysicalBehaviour);
                        if (i.TotalLiquidAmount < circulation.TotalLiquidAmount && circulation.TotalLiquidAmount > circulation.LowerLimit && i.TotalLiquidAmount < i.UpperLimit)
                        {
                            circulation.TransferTo(amount, i, true);
                            i.DeleteEmptyLiquidEntries();
                        }
                        if (circulation.TotalLiquidAmount < i.TotalLiquidAmount && i.TotalLiquidAmount > i.LowerLimit && circulation.TotalLiquidAmount < circulation.UpperLimit)
                        {
                            i.TransferTo(amount, circulation, true);
                            circulation.DeleteEmptyLiquidEntries();
                        }
                    }
                    if (!i.Limb.PhysicalBehaviour.isDisintegrated && i.BloodFlow < circulation.BloodFlow && i.IsDisconnected)
                    {
                        i.BloodFlow = Mathf.Lerp(i.BloodFlow, circulation.BloodFlow, 0.5f);
                    }
                }
            }
        }
    }

    public static class ModUtils
    {
        public static void RealignLimb(LimbBehaviour limb)
        {
            PersonBehaviour person = limb.GetComponentInParent<PersonBehaviour>();

            if (GetDescendantLimbs(limb) != null && person && limb)
            {
                foreach (LimbBehaviour i in GetDescendantLimbs(limb))
                {
                    if (i.TryGetComponent(out Mod.LimbLoggerBehaviour iLogger) && iLogger.ConnectedBody.TryGetComponent(out PhysicalBehaviour iConnectedPhysical))
                    {
                        if (!iConnectedPhysical.isDisintegrated)
                        {
                            i.transform.position = iLogger.ConnectedBody.transform.TransformPoint(iLogger.Offset);
                            i.transform.rotation = iLogger.ConnectedBody.transform.rotation;
                        }
                    }
                }
                foreach (LimbBehaviour i in person.Limbs)
                {
                    if (i.TryGetComponent(out Rigidbody2D rigidBody))
                    {
                        rigidBody.rotation = i.transform.eulerAngles.z;
                    }
                }
            }
        }

        public static Vector3 DivideVector3(Vector3 a, Vector3 b)
        {
            return new Vector3(!float.IsNaN(a.x / b.x) ? a.x / b.x : 0f, !float.IsNaN(a.y / b.y) ? a.y / b.y : 0f, !float.IsNaN(a.z / b.z) ? a.z / b.z : 0f);
        }

        public static LimbBehaviour[] GetDescendantLimbs(LimbBehaviour limb)
        {
            PersonBehaviour person = limb.GetComponentInParent<PersonBehaviour>();
            List<LimbBehaviour> connectedLimbs = new List<LimbBehaviour>();
            List<LimbBehaviour> limbsToAdd = new List<LimbBehaviour>();
            int previousCount = 0;

            if (person && limb)
            {
                connectedLimbs.Add(limb);
                while (connectedLimbs.Count > previousCount)
                {
                    previousCount = connectedLimbs.Count;
                    foreach (LimbBehaviour i in person.Limbs)
                    {
                        if (i.TryGetComponent(out Mod.LimbLoggerBehaviour iLogger) && !i.IsDismembered)
                        {
                            foreach (LimbBehaviour i2 in connectedLimbs)
                            {
                                if (i2.name == iLogger.ConnectedBody.name)
                                {
                                    if (!connectedLimbs.Contains(i))
                                    {
                                        limbsToAdd.Add(i);
                                    }
                                }
                            }
                        }
                    }
                    foreach (LimbBehaviour i in limbsToAdd)
                    {
                        connectedLimbs.Add(i);
                    }
                    limbsToAdd.Clear();
                }
                return connectedLimbs.ToArray();
            }
            return null;
        }

        public static LimbBehaviour WhatToConnectTo(LimbBehaviour limb, bool bypassBackupCheck = false)
        {
            PersonBehaviour person = limb.GetComponentInParent<PersonBehaviour>();
            LimbBehaviour upperBody = null;
            if (limb.name == "UpperBody" || limb.GetComponent<PhysicalBehaviour>().isDisintegrated)
            {
                return null;
            }
            foreach (LimbBehaviour i in person.Limbs)
            {
                if (i.name == "UpperBody" && !i.GetComponent<PhysicalBehaviour>().isDisintegrated)
                {
                    upperBody = i;
                }
            }
            if (upperBody)
            {
                foreach (LimbBehaviour i in person.Limbs)
                {
                    if (limb == i || i.GetComponent<PhysicalBehaviour>().isDisintegrated)
                    {
                        continue;
                    }
                    if ((limb.name == "Head" || limb.name == "MiddleBody" || limb.name == "UpperArmFront" || limb.name == "UpperArm") && i == upperBody)
                    {
                        return i;
                    }
                    if (limb.name == "LowerBody" && i.name == "MiddleBody")
                    {
                        return i;
                    }
                    if ((limb.name == "UpperLegFront" || limb.name == "UpperLeg") && i.name == "LowerBody")
                    {
                        return i;
                    }
                    if (limb.name == "LowerLegFront" && i.name == "UpperLegFront")
                    {
                        return i;
                    }
                    if (limb.name == "LowerLeg" && i.name == "UpperLeg")
                    {
                        return i;
                    }
                    if (limb.name == "FootFront" && i.name == "LowerLegFront")
                    {
                        return i;
                    }
                    if (limb.name == "Foot" && i.name == "LowerLeg")
                    {
                        return i;
                    }
                    if (limb.name == "LowerArmFront" && i.name == "UpperArmFront")
                    {
                        return i;
                    }
                    if (limb.name == "LowerArm" && i.name == "UpperArm")
                    {
                        return i;
                    }
                }
                if (!bypassBackupCheck)
                {
                    return upperBody;
                }
            }
            return null;
        }

        public static bool IsConnectionGone(LimbBehaviour limb)
        {
            PersonBehaviour person = limb.GetComponentInParent<PersonBehaviour>();
            if (limb.GetComponent<PhysicalBehaviour>().isDisintegrated)
            {
                return false;
            }
            foreach (LimbBehaviour i in person.Limbs)
            {
                if (limb == i)
                {
                    continue;
                }
                if ((limb.name == "Head" || limb.name == "MiddleBody" || limb.name == "UpperArmFront" || limb.name == "UpperArm") && i.name == "UpperBody")
                {
                    return false;
                }
                if (limb.name == "LowerBody" && i.name == "MiddleBody")
                {
                    return false;
                }
                if ((limb.name == "UpperLegFront" || limb.name == "UpperLeg") && i.name == "LowerBody")
                {
                    return false;
                }
                if (limb.name == "LowerLegFront" && i.name == "UpperLegFront")
                {
                    return false;
                }
                if (limb.name == "LowerLeg" && i.name == "UpperLeg")
                {
                    return false;
                }
                if (limb.name == "FootFront" && i.name == "LowerLegFront")
                {
                    return false;
                }
                if (limb.name == "Foot" && i.name == "LowerLeg")
                {
                    return false;
                }
                if (limb.name == "LowerArmFront" && i.name == "UpperArmFront")
                {
                    return false;
                }
                if (limb.name == "LowerArm" && i.name == "UpperArm")
                {
                    return false;
                }
            }
            return true;
        }
    }
}
