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
        public static string CategoryName = "Nova's Dr. Doom Mod";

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
        public static Sprite DoomForcefieldSprite = ModAPI.LoadSprite("Art/Objects/Forcefield2.png");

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
        public static AudioClip Cloth = ModAPI.LoadSound("Sounds/Cloth.wav");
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

            public interface IUse2Continuous
            {
                void Use2ContinuousStart();

                void Use2Continuous();

                void Use2ContinuousEnd();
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

            public static void PlayClip(AudioClip SoundToPlay, Vector2 position)
            {
                var sound = new GameObject();
                sound.name = "SFX";
                sound.transform.position = position;
                sound.AddComponent<AudioSource>();
                sound.GetComponent<AudioSource>().playOnAwake = false;
                sound.GetComponent<AudioSource>().clip = SoundToPlay;
                sound.GetComponent<AudioSource>().loop = false;
                sound.GetComponent<AudioSource>().spatialBlend = 1;
                sound.GetComponent<AudioSource>().volume = 2f;
                sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                sound.AddComponent<AudioSourceTimeScaleBehaviour>();
                sound.GetComponent<AudioSource>().Play();

                sound.AddComponent<DeleteAfterTime>().Life = SoundToPlay.length + 0.1f;
            }

            public static GameObject CreateChildObject(Sprite sprite, Transform parent, Vector2 localPos = new Vector2())
            {
                var obj = new GameObject();
                obj.transform.parent = parent;
                obj.transform.localPosition = localPos;
                obj.transform.localRotation = Quaternion.identity;
                obj.transform.localScale = Vector3.one;
                obj.AddComponent<SpriteRenderer>().sprite = sprite;
                obj.GetComponent<SpriteRenderer>().sortingLayerName = parent.GetComponent<SpriteRenderer>().sortingLayerName;
                obj.GetComponent<SpriteRenderer>().sortingOrder = parent.GetComponent<SpriteRenderer>().sortingOrder + 2;
                obj.layer = 10;
                return obj;
            }

        }
        #endregion
        
        public static void OnLoad()
        {
            ModAPI.RegisterInput("Nova's Custom Input Key", "NovaKeyActivation", KeyCode.H);
            ModAPI.RegisterInput("Nova's Power Swap Key", "NovaSwapActivation", KeyCode.J);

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
            TextureMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Skin Menu");
            InternalPowerMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "InternalAbilityMenu");
            PowerMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Ability Menu");
            AbilityMenus.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Ability Menus");
            TextureMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/spidermenu"), "Skin Menu");
            FakeNotifDissapearer.Start = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/hovername"), "HoverName");

            Mod.VenomTenticle = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/symiotes"), "VenomTenticles");
            Mod.CarnageTenticle = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/symiotes"), "CarnageTenticles");
            Mod.VenomBlast = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/symiotes"), "VenomTenticleBlast");
            Mod.CarnageBlast = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/symiotes"), "CarnageTenticleBlast");

            Mod.SandImpact = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/pfx"), "SandImpact");
            Mod.SandWhirlwind = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/pfx"), "WindSand");
            #endregion
        }

        public static void Main()
        {

            ModAPI.RegisterCategory(CategoryName, "Category for Dr Doom", ModAPI.LoadSprite("icon.png"));

            #region Characters

            ModAPIPlus.CreateHuman("Doom", "", "Doom", "Doom", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.6f, false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Teleport.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Teleport.png"));
                Phase.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Phase.png"));
                DoomForcefield.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Forcefield.png"));
                var a = ModAPI.LoadSprite("Art/Skins/Doom/Cape.png").texture;
                var b = ModAPI.LoadSprite("Art/Skins/Doom/Capething.png");
                var a2 = ModAPI.LoadSprite("Art/Objects/Mask.png");
                var b2 = ModAPI.FindPhysicalProperties("Metal");
                var c = ModAPI.LoadSprite("Art/Objects/Hood.png");
                Clone.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Minion.png"), "BigZap", new List<List<Sprite>>()
                {
                    ModAPIPlus.LimbSprites("Art/Skins/Doom/")
                }, (Instance2) =>
                {
                    var personn = Instance2.GetComponent<PersonBehaviour>();

                    HatBehaviour.CreateHat(personn.Limbs[0], a2, b2).GetComponent<Collider2D>().enabled = false;
                    Cape.CreateCapeForPerson(personn, a, b);

                    var hoodd = ModAPIPlus.CreateChildObject(c, personn.Limbs[0].transform);

                    personn.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Event.AddListener(new UnityAction(() =>
                    {
                        hoodd.SetActive(!hoodd.activeSelf);
                        ModAPIPlus.PlayClip(Cloth, personn.Limbs[0].transform.position);
                    }));
                }).EnablePower();

                foreach (var limb in person.Limbs)
                {
                    limb.PhysicalBehaviour.Properties = Instantiate(ModAPI.FindPhysicalProperties("Incredible"));
                    limb.PhysicalBehaviour.Properties.ShotImpact = ModAPI.FindPhysicalProperties("Metal").ShotImpact;
                    limb.InitialHealth *= 2;
                    limb.Health = limb.InitialHealth;
                    limb.ShotDamageMultiplier = 0f;
                    limb.ImpactDamageMultiplier = 0f;
                    limb.CirculationBehaviour.ImmuneToDamage = true;

                    if (limb.gameObject.name.Contains("LowerArm"))
                    {
                        ElectricTelekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/ElectricTelekinesis.png"), Color.green).EnablePower();
                        Telekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Telekinesis.png"));
                        CosmicBeam.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Blast.png"), Color.green);
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"));
                        HealPower.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                        KillPower.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Kill.png"));
                        Absorb.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Absorb.png"));
                        HandPhase.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Phase.png"));
                        limb.gameObject.AddComponent<AbilityCycler>().targetPowers = limb.gameObject.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
                    }
                }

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

                person.Limbs[0].ImmuneToDamage = true;

                person.Limbs[1].gameObject.AddComponent<AbilityCycler>().targetPowers = TargettedLimb.Body;

                var hood = ModAPIPlus.CreateChildObject(ModAPI.LoadSprite("Art/Objects/Hood.png"), person.Limbs[0].transform);

                person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Event.AddListener(new UnityAction(() =>
                {
                    hood.SetActive(!hood.activeSelf);
                    ModAPIPlus.PlayClip(Cloth, person.Limbs[0].transform.position);
                }));

                HatBehaviour.CreateHat(person.Limbs[0], ModAPI.LoadSprite("Art/Objects/Mask.png"), ModAPI.FindPhysicalProperties("Metal"));

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Battle Damaged", ModAPI.LoadSprite("Art/Thumbnails/Doom Damaged.png"), ModAPIPlus.LimbSprites("Art/Alt Skins/Doom Damaged/"), null, null, ModAPI.LoadSprite("Art/Alt Skins/Doom Damaged/Cape.png"), ModAPI.LoadSprite("Art/Alt Skins/Doom Damaged/Capething.png"));
                menu.AddButton("Sorcerer's Cape", ModAPI.LoadSprite("Art/Thumbnails/Strange Cape.png"), ModAPIPlus.LimbSprites("Art/Alt Skins/Strange Cape/"), null, null, ModAPI.LoadSprite("Art/Alt Skins/Strange Cape/Cape.png"), ModAPI.LoadSprite("Art/Alt Skins/Strange Cape/Capething.png"));
            }, "a");

            ModAPIPlus.CreateHuman("God Emperor Doom", "", "Emperor Doom", "Emperor Doom", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.6f, false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Teleport.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Teleport.png"));
                DoomForcefield.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Forcefield.png"));
                Phase.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Phase.png"));
                var a = ModAPI.LoadSprite("Art/Skins/Emperor Doom/Cape.png").texture;
                var b = ModAPI.LoadSprite("Art/Skins/Emperor Doom/Capething.png");
                var a2 = ModAPI.LoadSprite("Art/Objects/Mask.png");
                var b2 = ModAPI.FindPhysicalProperties("Metal");
                var c = ModAPI.LoadSprite("Art/Objects/Emperor Hood.png");
                Clone.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Minion.png"), "BigZap", new List<List<Sprite>>()
                {
                    ModAPIPlus.LimbSprites("Art/Skins/Emperor Doom/")
                }, (Instance2) =>
                {
                    var personn = Instance2.GetComponent<PersonBehaviour>();

                    HatBehaviour.CreateHat(personn.Limbs[0], a2, b2).GetComponent<Collider2D>().enabled = false;
                    Cape.CreateCapeForPerson(personn, a, b);
                    
                    var hoodd = ModAPIPlus.CreateChildObject(c, personn.Limbs[0].transform);

                    personn.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Event.AddListener(new UnityAction(() =>
                    {
                        hoodd.SetActive(!hoodd.activeSelf);
                        ModAPIPlus.PlayClip(Cloth, personn.Limbs[0].transform.position);
                    }));
                }).EnablePower();

                foreach (var limb in person.Limbs)
                {
                    limb.PhysicalBehaviour.Properties = Instantiate(ModAPI.FindPhysicalProperties("Incredible"));
                    limb.PhysicalBehaviour.Properties.ShotImpact = ModAPI.FindPhysicalProperties("Metal").ShotImpact;
                    limb.InitialHealth *= 2;
                    limb.Health = limb.InitialHealth;
                    limb.ShotDamageMultiplier = 0f;
                    limb.ImpactDamageMultiplier = 0f;
                    limb.CirculationBehaviour.ImmuneToDamage = true;
                    limb.ImmuneToDamage = true;
                    if (limb.gameObject.name.Contains("LowerArm"))
                    {
                        ElectricTelekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/ElectricTelekinesis.png"), Color.white).EnablePower();
                        Telekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Telekinesis.png"));
                        CosmicBeam.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Blast.png"), Color.white);
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"));
                        HealPower.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                        KillPower.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Kill.png"));
                        Absorb.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Absorb.png"));
                        HandPhase.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Phase.png"));
                        limb.gameObject.AddComponent<AbilityCycler>().targetPowers = limb.gameObject.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
                    }
                    var menu = Instance.GetComponent<TextureMenu>();
                    menu.AddButton("Battle Damaged", ModAPI.LoadSprite("Art/Thumbnails/Emperor Doom Damaged.png"), ModAPIPlus.LimbSprites("Art/Alt Skins/Emperor Doom Damaged/"), null, null, ModAPI.LoadSprite("Art/Alt Skins/Emperor Doom Damaged/Cape.png"), ModAPI.LoadSprite("Art/Alt Skins/Emperor Doom Damaged/Capething.png"));
                }

                foreach (var Limbs in person.Limbs)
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

                person.Limbs[1].gameObject.AddComponent<AbilityCycler>().targetPowers = TargettedLimb.Body;

                var hood = ModAPIPlus.CreateChildObject(ModAPI.LoadSprite("Art/Objects/Emperor Hood.png"), person.Limbs[0].transform);

                person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Event.AddListener(new UnityAction(() =>
                {
                    hood.SetActive(!hood.activeSelf);
                    ModAPIPlus.PlayClip(Cloth, person.Limbs[0].transform.position);
                }));

                HatBehaviour.CreateHat(person.Limbs[0], ModAPI.LoadSprite("Art/Objects/Mask.png"), ModAPI.FindPhysicalProperties("Metal"));
            }, "a");

            ModAPIPlus.CreateHuman("Doom 2099", "", "Doom 2099", "Doom 2099", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.6f, false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Teleport.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Teleport.png"));
                DoomForcefield.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Forcefield.png"));
                Phase.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Phase.png"));
                var a = ModAPI.LoadSprite("Art/Skins/Doom 2099/Cape.png").texture;
                var b = ModAPI.LoadSprite("Art/Skins/Doom 2099/Capething.png");
                var a2 = ModAPI.LoadSprite("Art/Objects/2099 Mask.png");
                var b2 = ModAPI.FindPhysicalProperties("Metal");
                var c = ModAPI.LoadSprite("Art/Objects/2099 Hood.png");
                Clone.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Minion.png"), "BigZap", new List<List<Sprite>>()
                {
                    ModAPIPlus.LimbSprites("Art/Skins/Doom 2099/")
                }, (Instance2) =>
                {
                    var personn = Instance2.GetComponent<PersonBehaviour>();

                    HatBehaviour.CreateHat(personn.Limbs[0], a2, b2).GetComponent<Collider2D>().enabled = false;
                    Cape.CreateCapeForPerson(personn, a, b);

                    var hoodd = ModAPIPlus.CreateChildObject(c, personn.Limbs[0].transform);

                    personn.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Event.AddListener(new UnityAction(() =>
                    {
                        hoodd.SetActive(!hoodd.activeSelf);
                        ModAPIPlus.PlayClip(Cloth, personn.Limbs[0].transform.position);
                    }));
                }).EnablePower();

                foreach (var limb in person.Limbs)
                {
                    limb.PhysicalBehaviour.Properties = Instantiate(ModAPI.FindPhysicalProperties("Incredible"));
                    limb.PhysicalBehaviour.Properties.ShotImpact = ModAPI.FindPhysicalProperties("Metal").ShotImpact;
                    limb.InitialHealth *= 2;
                    limb.Health = limb.InitialHealth;
                    limb.ShotDamageMultiplier = 0f;
                    limb.ImpactDamageMultiplier = 0f;
                    limb.CirculationBehaviour.ImmuneToDamage = true;

                    if (limb.gameObject.name.Contains("LowerArm"))
                    {
                        ElectricTelekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/ElectricTelekinesis.png"), Color.blue).EnablePower();
                        Telekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Telekinesis.png"));
                        CosmicBeam.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Blast.png"), Color.blue);
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"));
                        HealPower.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"));
                        KillPower.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"));
                        Absorb.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Absorb.png"));
                        HandPhase.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Phase.png"));
                        limb.gameObject.AddComponent<AbilityCycler>().targetPowers = limb.gameObject.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
                    }
                }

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

                person.Limbs[0].ImmuneToDamage = true;

                person.Limbs[1].gameObject.AddComponent<AbilityCycler>().targetPowers = TargettedLimb.Body;

                var hood = ModAPIPlus.CreateChildObject(ModAPI.LoadSprite("Art/Objects/2099 Hood.png"), person.Limbs[0].transform);

                person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Event.AddListener(new UnityAction(() =>
                {
                    hood.SetActive(!hood.activeSelf);
                    ModAPIPlus.PlayClip(Cloth, person.Limbs[0].transform.position);
                }));

                HatBehaviour.CreateHat(person.Limbs[0], ModAPI.LoadSprite("Art/Objects/2099 Mask.png"), ModAPI.FindPhysicalProperties("Metal"));
            }, "a");

            ModAPIPlus.CreateHuman("Iron Man Doom", "", "Tony Doom", "Tony Doom", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.6f, false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Teleport.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Teleport.png"));
                DoomForcefield.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Forcefield.png"));
                Phase.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Phase.png"));
                var a = ModAPI.LoadSprite("Art/Skins/Tony Doom/Cape.png").texture;
                var b = ModAPI.LoadSprite("Art/Skins/Tony Doom/Capething.png");
                var a2 = ModAPI.LoadSprite("Art/Objects/Mask Iron.png");
                var b2 = ModAPI.FindPhysicalProperties("Metal");
                var c = ModAPI.LoadSprite("Art/Objects/Hood Iron.png");
                Clone.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Minion.png"), "BigZap", new List<List<Sprite>>()
                {
                    ModAPIPlus.LimbSprites("Art/Skins/Tony Doom/")
                }, (Instance2) =>
                {
                    var personn = Instance2.GetComponent<PersonBehaviour>();

                    HatBehaviour.CreateHat(personn.Limbs[0], a2, b2).GetComponent<Collider2D>().enabled = false;
                    Cape.CreateCapeForPerson(personn, a, b);

                    var hoodd = ModAPIPlus.CreateChildObject(c, personn.Limbs[0].transform);

                    personn.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Event.AddListener(new UnityAction(() =>
                    {
                        hoodd.SetActive(!hoodd.activeSelf);
                        ModAPIPlus.PlayClip(Cloth, personn.Limbs[0].transform.position);
                    }));
                }).EnablePower();

                foreach (var limb in person.Limbs)
                {
                    limb.PhysicalBehaviour.Properties = Instantiate(ModAPI.FindPhysicalProperties("Incredible"));
                    limb.PhysicalBehaviour.Properties.ShotImpact = ModAPI.FindPhysicalProperties("Metal").ShotImpact;
                    limb.InitialHealth *= 2;
                    limb.Health = limb.InitialHealth;
                    limb.ShotDamageMultiplier = 0f;
                    limb.ImpactDamageMultiplier = 0f;
                    limb.CirculationBehaviour.ImmuneToDamage = true;

                    if (limb.gameObject.name.Contains("LowerArm"))
                    {
                        ElectricTelekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/ElectricTelekinesis.png"), Color.yellow).EnablePower();
                        Telekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Telekinesis.png"));
                        CosmicBeam.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Blast.png"), Color.yellow);
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"));
                        HealPower.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"));
                        KillPower.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"));
                        Absorb.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Absorb.png"));
                        HandPhase.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Phase.png"));
                        limb.gameObject.AddComponent<AbilityCycler>().targetPowers = limb.gameObject.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
                    }
                }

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

                person.Limbs[0].ImmuneToDamage = true;

                person.Limbs[1].gameObject.AddComponent<AbilityCycler>().targetPowers = TargettedLimb.Body;

                var hood = ModAPIPlus.CreateChildObject(ModAPI.LoadSprite("Art/Objects/Hood Iron.png"), person.Limbs[0].transform);

                person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Event.AddListener(new UnityAction(() =>
                {
                    hood.SetActive(!hood.activeSelf);
                    ModAPIPlus.PlayClip(Cloth, person.Limbs[0].transform.position);
                }));

                HatBehaviour.CreateHat(person.Limbs[0], ModAPI.LoadSprite("Art/Objects/Mask Iron.png"), ModAPI.FindPhysicalProperties("Metal"));
            }, "a");

            #region skins
            ModAPIPlus.AddMoreSkinsToIconChanger("Doom", "Doom Damaged");
            ModAPIPlus.AddMoreSkinsToIconChanger("Doom", "Strange Cape");
            ModAPIPlus.AddMoreSkinsToIconChanger("God Emperor Doom", "Emperor Doom Damaged");
            #endregion

            #endregion

            ModAPI.Register<AlternateMouseActivator>();
            ModAPI.Register<CategoryButtonEditor>();
            ModAPI.OnItemSpawned += AddLimbLogger;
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

    public class HandPhase : Power, Messages.IUse
    {
        public bool Vibrating = false;
        public PersonBehaviour person;
        public float vibrationDistance = 0.021f;
        public float vibrationSpeed = 34f;

        private List<GameObject[]> vibrationClones = new List<GameObject[]>();

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<HandPhase>();
            power.person = Person;
            power.icon = icon;
            power.Name = "Hand Phase";
            power.Description = "Causes the hand to vibrate at an extremely high frequency, allowing it to pass through solid objects and deal damage to anything it touches.";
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
            if (Vibrating)
            {
                Use(new ActivationPropagation());
            }
            base.DisablePower();
        }

        public override void Start()
        {
            var leftClone = CreateVibrationClone(this.gameObject);
            var rightClone = CreateVibrationClone(this.gameObject);

            vibrationClones.Add(new GameObject[] { leftClone, rightClone });

            base.Start();
        }

        private GameObject CreateVibrationClone(GameObject limb)
        {
            GameObject clone = new GameObject("VibrationClone");
            clone.transform.SetParent(limb.transform);
            clone.transform.localPosition = Vector3.zero;
            clone.transform.localRotation = Quaternion.identity;
            clone.transform.localScale = Vector3.one * 0.95f;
            var spriteRenderer = clone.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = limb.GetComponent<SpriteRenderer>().sprite;
            spriteRenderer.color = new Color(1, 1, 1, 0.5f);
            spriteRenderer.sortingLayerID = limb.GetComponent<SpriteRenderer>().sortingLayerID;
            spriteRenderer.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

            clone.SetActive(false);

            return clone;
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled == false)
            {
                return;
            }

            Vibrating = !Vibrating;

            gameObject.layer = Vibrating ? 10 : 9;
            GetComponent<SpriteRenderer>().color = Vibrating ? new Color(1, 1, 1, 0.3f) : Color.white;

            foreach (var clones in vibrationClones)
            {
                foreach (var clone in clones)
                {
                    clone.SetActive(Vibrating);
                }
            }
        }

        public void FixedUpdate()
        {
            foreach (var clone in vibrationClones)
            {
                if (clone[0].GetComponent<SpriteRenderer>().sprite != clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite)
                {
                    clone[0].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                    clone[1].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                }
            }

            if (Vibrating)
            {
                Collider2D[] SuperNearObjects = Physics2D.OverlapBoxAll(transform.position, GetComponent<BoxCollider2D>().size, transform.rotation.z);

                foreach (var col in SuperNearObjects)
                {
                    if (col.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        if (limb.Person != person)
                        {
                            limb.Health -= 0.05f;
                            limb.SkinMaterialHandler.AddDamagePoint(DamageType.Blunt, (transform.position + limb.transform.position) / 2, 7);
                        }
                    }
                }
            }

        }

        private void Update()
        {
            if (Vibrating)
            {

                float vibrationOffset = Mathf.Sin(Time.time * vibrationSpeed) * vibrationDistance;

                foreach (var clones in vibrationClones)
                {
                    clones[0].transform.localPosition = new Vector3(-vibrationOffset, 0, 0);
                    clones[1].transform.localPosition = new Vector3(vibrationOffset, 0, 0);
                }
            }
        }
    }

    public class CosmicBeam : Power, Messages.IUse
    {
        public PersonBehaviour person;

        AudioSource Source;
        bool cooldown;
        bool doingTransition;
        bool Lasering;
        public Color color;
        RaycastHit2D hit;
        LineRenderer line;
        GameObject RaycastPoint;
        public float blastRadius = 20f;
        public float maxForce = 5f;
        public float crushRadius = 5f;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, Color color = new Color())
        {
            var power = Limb.gameObject.AddComponent<CosmicBeam>();
            power.Name = "Beam Blast";
            power.Description = "A powerful beam of cosmic energy that can blast through enemies and objects.";
            power.icon = icon;
            power.color = color == new Color() ? new Color(0.1f, 0.1f, 0.1f, 0.1f) : color * new Color(0.1f, 0.1f, 0.1f, 0.1f);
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
            line.startColor = color;
            line.endColor = color;
            line.startWidth = 0.15f;
            line.endWidth = 0.15f;
            line.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));

            line.material.SetFloat("_GlowIntensity", 0.1f);

            line.material.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            line.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            line.sortingLayerName = "Bottom";
            line.numCapVertices = 5;
            line.positionCount = 2;
            line.enabled = false;
            Source = gameObject.AddComponent<AudioSource>();
            Source.loop = true;
            Source.clip = Mod.Laser;
            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            RaycastPoint = new GameObject("RaycastPoint");
            RaycastPoint.transform.parent = transform;
            RaycastPoint.transform.localPosition = new Vector2(0f, -0.25f);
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
                        particlesystem.startColor = color;

                    if (hit.collider.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        if (limb.Person != GetComponent<LimbBehaviour>().Person)
                        {
                            foreach (var limbb in limb.Person.Limbs)
                                limbb.Crush();
                        }
                    }
                    else
                    {
                        if (hit.collider.TryGetComponent<Rigidbody2D>(out var rb) && hit.collider.GetComponent<SpriteRenderer>())
                        {
                            Vector2 direction = (hit.point - (Vector2)transform.position).normalized;
                            rb.AddForce(direction * 3, ForceMode2D.Impulse);

                            if (hit.collider.TryGetComponent<DestroyableBehaviour>(out var de))
                            {
                                de.Break();
                            }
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

    public class Absorb : Power, Mod.ModAPIPlus.IUse2
    {
        bool absorbing = false;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (!Enabled || !absorbing)
                return;

            if (!col.transform.root.GetComponent<BeenAbsorbed>())
            {
                foreach (var component in col.transform.root.GetComponentsInChildren<Component>())
                {
                    Type compType = component.GetType();
                    bool isPowerType = false;

                    while (compType != null)
                    {
                        if (compType.Name == "Power")
                        {
                            isPowerType = true;
                            break;
                        }
                        compType = compType.BaseType;
                    }

                    if (isPowerType)
                    {
                        var disablePowerMethod = component.GetType().GetMethod("DisablePower", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                        if (disablePowerMethod != null && disablePowerMethod.GetParameters().Length == 0)
                        {
                            disablePowerMethod.Invoke(component, null);
                        }
                    }
                }
            }
        }

        public static Absorb SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Absorb>();
            power.Name = "Absorbing Touch";
            power.Description = "Allows the user to deactivate the powers of anyone touched (works on any character from any of our mods (anything made by Nova Interactive)) \n<color=\"yellow\">Use alternate activation key (typically H) to toggle active state.";
            power.icon = icon;
            power.targetLimb = power.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
            return power;
        }

        public void FixedUpdate()
        {
            if (absorbing)
                ModAPI.CreateParticleEffect("Vapor", transform.position).GetComponent<ParticleSystem>().startColor = Color.magenta;
        }

        public void Use2()
        {
            if (Enabled)
                absorbing = !absorbing;
        }

        public override void DisablePower()
        {
            base.DisablePower();

            absorbing = false;
        }

        public class BeenAbsorbed : MonoBehaviour
        {
        }
    }

    public class DoomForcefield : Power, Messages.IUse
    {
        public GameObject ForcefieldOBJ = null;
        public bool CanSwitch = true;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<DoomForcefield>();
            power.Name = "Forcefield";
            power.icon = icon;
            power.Description = "Allows the user to create a forcefield when their upper body is activated";
            power.targetLimb = TargettedLimb.Body;

            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled)
            {
                if (this.ForcefieldOBJ == null)
                {
                    ForcefieldOBJ = new GameObject("Forcefield");
                    ForcefieldOBJ.transform.parent = transform;
                    ForcefieldOBJ.AddComponent<SpriteRenderer>().sprite = Mod.DoomForcefieldSprite;
                    ForcefieldOBJ.AddComponent<CircleCollider2D>();
                    ForcefieldOBJ.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                    ForcefieldOBJ.layer = 9;
                    Collider2D[] cols = Physics2D.OverlapCircleAll(ForcefieldOBJ.transform.position, ForcefieldOBJ.GetComponent<CircleCollider2D>().radius);
                    StartCoroutine(ColorOverTime(ForcefieldOBJ, Color.white, new Color(1, 1, 1, 0)));
                    foreach (var col in cols)
                    {
                        foreach (var collider in col.transform.root.gameObject.GetComponentsInChildren<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(collider, ForcefieldOBJ.GetComponent<CircleCollider2D>());
                        }
                    }
                    ForcefieldOBJ.transform.localRotation = Quaternion.identity;
                    ForcefieldOBJ.transform.localPosition = Vector2.zero;
                }
                else
                {
                    StartCoroutine(DestroyForcefield());
                }
            }
        }

        public IEnumerator DestroyForcefield()
        {
            ForcefieldOBJ.GetComponent<CircleCollider2D>().radius = 0;
            StartCoroutine(ColorOverTime(ForcefieldOBJ, new Color(1, 1, 1, 0), Color.white));
            yield return new WaitForSeconds(1);
            Destroy(ForcefieldOBJ);
        }

        public override void DisablePower()
        {
            if (this.ForcefieldOBJ != null)
            {
                Destroy(ForcefieldOBJ);
            }
            base.DisablePower();
        }

        public void OnDestroy()
        {
            if (this.ForcefieldOBJ != null)
            {
                Destroy(ForcefieldOBJ);
            }
        }

        IEnumerator ColorOverTime(GameObject AffectedObject, Color newColor, Color OriginalColor)
        {
            CanSwitch = false;
            var duration = 1f;
            float elapsedTime = 0;

            while (elapsedTime < duration)
            {
                AffectedObject.GetComponent<SpriteRenderer>().color = Color.Lerp(OriginalColor, newColor, (elapsedTime / duration));
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            AffectedObject.GetComponent<SpriteRenderer>().color = newColor;
            CanSwitch = true;
        }
    }

    public class KillPower : Power, Mod.ModAPIPlus.IUse2
    {
        bool killing = false;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (killing)
                if (col.transform.TryGetComponent<LimbBehaviour>(out var limb) && limb.Person.IsAlive())
                {
                    limb.Person.Braindead = true;
                    limb.Person.Heartbeat = 0;
                    foreach (var limbs in limb.Person.Limbs)
                        limbs.Health = 0;

                    var holleManPrefab = Timtam.GetInternalField<GameObject>("HolleManPrefab", Global.main);

                    if (holleManPrefab != null)
                    {
                        UnityEngine.Object.Instantiate(holleManPrefab, limb.transform.position, Quaternion.identity);
                    }
                }   
        }

        public static KillPower SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<KillPower>();
            power.Name = "Killing Touch";
            power.Description = "Allows the user to kill anyone they touch in a single blow while active. \n<color=\"yellow\">Use alternate activation key (typically H) to toggle active state.";
            power.icon = icon; 
            power.targetLimb = power.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
            return power;
        }

        public void FixedUpdate()
        {
            if (killing)
                ModAPI.CreateParticleEffect("Vapor", transform.position).GetComponent<ParticleSystem>().startColor = Color.red;
        }

        public void Use2()
        {
            if (Enabled)
                killing = !killing;
        }

        public override void DisablePower()
        {
            base.DisablePower();

            killing = false;
        }
    }

    public class HealPower : Power, Mod.ModAPIPlus.IUse2
    {
        bool healing = false;

        public void OnCollisionStay2D(Collision2D col)
        {
            if (healing)
                if (col.transform.TryGetComponent<LimbBehaviour>(out var limb))
                    limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.1f);
        }

        public static HealPower SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<HealPower>();
            power.Name = "Healing Touch";
            power.Description = "Allows the user to heal anyone they touch while active. \n<color=\"yellow\">Use alternate activation key (typically H) to toggle active state.";
            power.icon = icon;
            power.targetLimb = power.name.Contains("Front") ? TargettedLimb.FrontArm : TargettedLimb.BackArm;
            return power;
        }

        public void FixedUpdate()
        {
            if(healing)
                ModAPI.CreateParticleEffect("Vapor", transform.position).GetComponent<ParticleSystem>().startColor = Color.green;
        }

        public void Use2()
        {
            if (Enabled)
                healing = !healing;
        }

        public override void DisablePower()
        {
            base.DisablePower();

            healing = false;
        }
    }

    public class HatBehaviour : MonoBehaviour, Messages.IOnGripped, Messages.IOnDrop
    {
        public FixedJoint2D joint;
        public bool canWear = false;
        public Sprite WearSprite;
        public Sprite UnwearSprite;
        public string OriginalObjectName;

        public static HatBehaviour CreateHat(LimbBehaviour targetLimb, Sprite sprite, PhysicalProperties properties)
        {
            var Hat = ModAPI.CreatePhysicalObject("Hat", sprite);
            Hat.GetComponent<PhysicalBehaviour>().Properties = properties;
            var hatbeh = HatBehaviour.AddHatStuff(targetLimb, Hat);
            Destroy(Hat.GetComponent<BoxCollider2D>());
            Timtam.CreateCollider(Hat.GetComponent<SpriteRenderer>());
            return hatbeh;
        }

        public static HatBehaviour AddHatStuff(LimbBehaviour limb, GameObject hat, Sprite unweared = null)
        {
            var hatBehaviour = hat.AddComponent<HatBehaviour>();

            hatBehaviour.joint = hat.gameObject.AddComponent<FixedJoint2D>();
            hat.transform.localScale = limb.Person.transform.localScale;
            hat.transform.position = limb.transform.position;
            hat.transform.rotation = limb.transform.rotation;
            hat.gameObject.layer = 10;
            hatBehaviour.joint.connectedBody = limb.GetComponent<Rigidbody2D>();
            hatBehaviour.joint.autoConfigureConnectedAnchor = false;
            hatBehaviour.GetComponent<Rigidbody2D>().mass = 0.01f;
            hat.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[1];
            hat.GetComponent<PhysicalBehaviour>().HoldingPositions[0] = new Vector3(0, 0, 0);
            hat.GetComponent<SpriteRenderer>().sortingLayerName = limb.GetComponent<SpriteRenderer>().sortingLayerName;
            hat.GetComponent<SpriteRenderer>().sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;
            hatBehaviour.OriginalObjectName = limb.Person.name;
            hatBehaviour.WearSprite = limb.GetComponent<SpriteRenderer>().sprite;
            hatBehaviour.UnwearSprite = unweared;
            limb.GetComponent<SpriteRenderer>().sprite = hatBehaviour.WearSprite;
            hat.GetComponent<PhysicalBehaviour>().colliders = hat.GetComponents<Collider2D>();
            hat.AddComponent<Undraggable>();
            foreach (var limbb in limb.Person.Limbs)
            {
                Physics2D.IgnoreCollision(limbb.GetComponent<Collider2D>(), hat.GetComponent<Collider2D>(), true);
            }

            return hatBehaviour;
        }

        public void Update()
        {
            if (joint && Time.timeScale < 0.1f)
            {
                transform.position = joint.connectedBody.transform.position;

                transform.rotation = joint.connectedBody.transform.rotation;
            }
        }

        public void FixedUpdate()
        {
            if (joint && joint.connectedBody == null)
                Destroy(gameObject);

            if (joint && joint.connectedBody != null)
            {
                if (!joint.connectedBody.gameObject.activeInHierarchy)
                {
                    Destroy(joint);
                    canWear = true;
                }
            }

            if (joint)
            {
                foreach (var limbb in joint.connectedBody.GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    Physics2D.IgnoreCollision(limbb.GetComponent<Collider2D>(), GetComponent<Collider2D>(), true);
                }
            }

            if (canWear == false)
            {
                GetComponent<Rigidbody2D>().mass = 0.01f;
            }
            else
            {
                GetComponent<Rigidbody2D>().mass = 0.1f;
            }
        }

        public void OnGripped(GripBehaviour gripper)
        {
            Destroy(GetComponent<Undraggable>());
            if (joint.connectedBody.gameObject.GetComponent<LimbBehaviour>().Person.name == OriginalObjectName && UnwearSprite != null)
                joint.connectedBody.gameObject.GetComponent<SpriteRenderer>().sprite = UnwearSprite;
            GetComponent<PhysicalBehaviour>().Selectable = true;
            if (joint)
            {
                transform.position = joint.connectedBody.transform.position;
                transform.rotation = joint.connectedBody.transform.rotation;
            }
            Destroy(joint.GetComponent<HasHat>()?joint.GetComponent<HasHat>():null);
            Destroy(joint);
        }

        public void OnDrop(GripBehaviour gripper)
        {
            canWear = true;
            Collider2D[] collider2Ds = new Collider2D[10];
            Physics2D.OverlapCollider(GetComponent<Collider2D>(), new ContactFilter2D() { useTriggers = false, useLayerMask = false }, collider2Ds);
            foreach (var hit in collider2Ds)
                if (hit.name.Contains("Head") && hit.TryGetComponent<LimbBehaviour>(out var limb))
                    StartCoroutine(Wear(limb));
            transform.localScale = joint.connectedBody.transform.root.localScale;
            transform.position = joint.connectedBody.transform.position;
            transform.rotation = joint.connectedBody.transform.rotation;
        }

        public IEnumerator ReenableCollision(List<LimbBehaviour> limbs)
        {
            yield return new WaitForSeconds(1f);
            foreach (var limb in limbs)
            {
                Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), GetComponent<Collider2D>(), false);
            }
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb) && canWear == true && joint == null)
                if (limb.name == "Head")
                    StartCoroutine(Wear(limb));

            if (col.gameObject.GetComponent<HatBehaviour>())
                Physics2D.IgnoreCollision(col.collider, GetComponent<Collider2D>());
        }

        public IEnumerator Wear(LimbBehaviour limb)
        {
            yield return new WaitForEndOfFrame();
            foreach (var limbb in limb.Person.Limbs)
            {
                Physics2D.IgnoreCollision(limbb.GetComponent<Collider2D>(), GetComponent<Collider2D>(), true);
            }
            if (limb.Person.name == OriginalObjectName && WearSprite != null)
                limb.GetComponent<SpriteRenderer>().sprite = WearSprite;
            yield return null;
            transform.localScale = limb.Person.transform.localScale;
            transform.position = limb.transform.position;
            transform.rotation = limb.transform.rotation;
            joint = gameObject.AddComponent<FixedJoint2D>();
            joint.connectedBody = limb.GetComponent<Rigidbody2D>();
            gameObject.AddComponent<Undraggable>();
            GetComponent<PhysicalBehaviour>().Selectable = false;
            GetComponent<Rigidbody2D>().mass = 0.001f;
            GetComponent<SpriteRenderer>().sortingLayerName = limb.GetComponent<SpriteRenderer>().sortingLayerName;
            GetComponent<SpriteRenderer>().sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;
            limb.gameObject.AddComponent<HasHat>().hat = this;
            canWear = false;
        }

        [SkipSerialisation]
        public class HasHat : MonoBehaviour
        {
            public HatBehaviour hat;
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
                    foreach (var limb in clonPerson.GetComponentsInChildren<Collider2D>())
                        if (limb != null && limb != null)
                            foreach (var clone2 in clones)
                                if (clone2 != null)
                                {


                                    var clone2Person = clone2.GetComponent<PersonBehaviour>();
                                    if (clone2Person != null && clone2Person.Limbs != null)
                                        foreach (var limb2 in clone2.GetComponentsInChildren<Collider2D>())
                                            if (limb2 != null && limb2 != null)
                                                Physics2D.IgnoreCollision(limb, limb2, true);
                                }

                foreach (var hat in copyPerson.gameObject.GetComponentsInChildren<HatBehaviour.HasHat>())
                {
                    foreach (var clone2 in clones)
                    {
                        foreach (var hat2 in clone2.gameObject.GetComponentsInChildren<HatBehaviour.HasHat>())
                            Physics2D.IgnoreCollision(hat.hat.GetComponent<Collider2D>(), hat2.hat.GetComponent<Collider2D>(), true);

                        foreach (var col in clone2.gameObject.GetComponentsInChildren<Collider2D>())
                            Physics2D.IgnoreCollision(hat.hat.GetComponent<Collider2D>(), col.GetComponent<Collider2D>(), true);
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
            power.targetLimb = TargettedLimb.Body;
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

            float impactStrength = relativeVelocity.magnitude * 4;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 3)
            {
                Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - collision.rigidbody.position).normalized;

                float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                if (dotProduct > 0)
                {
                    collision.gameObject.GetComponent<Rigidbody2D>().velocity += -relativeVelocity.normalized * impactStrength;
                    CameraShakeBehaviour.main.Shake(6, base.transform.position);

                    ModAPI.CreateParticleEffect("Vapor", collision.contacts[0].point).transform.localScale = Vector2.one * 3;
                }

            }
        }
    }

    public class Telekinesis : Power, Mod.ModAPIPlus.IUse2Continuous
    {
        public float rayDistance = 10f;
        public float forceMagnitude = 10f;
        public LayerMask layerMask;
        public float holdDistance = 4f;
        public float closeDistanceThreshold = 0.1f;
        bool doing;
        private LimbBehaviour limb;
        GameObject target;

        public static Telekinesis SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Telekinesis>();
            power.Name = "Telekinesis";
            power.Description = "Hold the activation key to make any object in from of the user's arm float\n<color =\"yellow\">This power also suffocates any object held with telekinesis";
            power.icon = icon;

            power.targetLimb = power.name.Contains("Front")?TargettedLimb.FrontArm:TargettedLimb.BackArm;
            
            power.limb = Limb;
            return power;
        }

        public void Use2ContinuousStart()
        {
            if (!Enabled)
                return;
            doing = true;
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

        public void Use2Continuous()
        {
            if (!Enabled)
                return;

            if (target != null)
            {
                Rigidbody2D rb = target.GetComponent<Rigidbody2D>();

                if (rb != null && rb.bodyType != RigidbodyType2D.Static)
                {
                    Vector2 targetPosition = (Vector3)transform.position + (-transform.up * holdDistance);
                    Vector2 direction = targetPosition - rb.position;
                    float distance = direction.magnitude;

                    float adjustedForceMagnitude = Mathf.Lerp(0, (target.GetComponent<Rigidbody2D>().mass) + forceMagnitude, distance / closeDistanceThreshold);
                    adjustedForceMagnitude = Mathf.Clamp(adjustedForceMagnitude, 0, (target.GetComponent<Rigidbody2D>().mass) + forceMagnitude);

                    if (target.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        rb.velocity = direction.normalized * adjustedForceMagnitude * 4;

                        limb.Person.OxygenLevel -= 0.1f;
                    }
                    else
                    {
                        rb.velocity = direction.normalized * adjustedForceMagnitude;
                    }
                }
            }
            else
            {
                layerMask = LayerMask.GetMask("Objects");
                RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, -transform.up, rayDistance, layerMask);
                foreach (var hit in hits)
                {
                    if (hit.collider.transform.root != transform.root && hit.collider.gameObject.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static && !hit.collider.GetComponent<HatBehaviour>())
                    {
                        if (hit.collider.GetComponent<LimbBehaviour>())
                        {
                            if (hit.collider.name.Contains("Body"))
                                this.target = hit.collider.gameObject;
                        }
                        else
                        {
                            this.target = hit.collider.gameObject;
                        }
                        return;
                    }
                }
            }
        }

        public void Use2ContinuousEnd()
        {
            target = null;
            doing = false;
        }

        public void FixedUpdate()
        {
            if (doing)
            {
                if (!SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()))
                    Use2ContinuousEnd();
            }
        }
    }

    public class ElectricTelekinesis : Power, Mod.ModAPIPlus.IUse2Continuous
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
        public Color color;
        private GameObject target;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, Color color)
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
            power.color = color;
            power.limb = Limb;
            return power;
        }

        public override void DisablePower()
        {
            lightning?.ParticleSystem.Stop();
            lightning?.LoopSource.Stop();
            lightning?.LoopSource.PlayOneShot(lightning.End);
            base.DisablePower();
        }

        public void Use2ContinuousStart()
        {
            if (!Enabled)
                return;

            lightning.ParticleSystem.Play();
            lightning.LoopSource.Play();
            lightning.LoopSource.PlayOneShot(lightning.Start);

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

        public void Use2Continuous()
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

                    if (target.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        rb.velocity = direction.normalized * adjustedForceMagnitude * 4;

                        limb.Person.OxygenLevel -=0.1f;
                    }
                    else
                    {
                        rb.velocity = direction.normalized * adjustedForceMagnitude;
                    }

                    if (rb.TryGetComponent<PhysicalBehaviour>(out var ph))
                    {
                        ph.Charge += 1;
                    }

                }
            }
            else
            {
                lightning.TargetPosition.position = transform.position;
                layerMask = LayerMask.GetMask("Objects");
                RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, -transform.up, rayDistance, layerMask);
                foreach (var hit in hits)
                {
                    if (hit.collider.transform.root != transform.root && hit.collider.gameObject.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static && !hit.collider.GetComponent<HatBehaviour>())
                    {
                        if (hit.collider.GetComponent<LimbBehaviour>())
                        {
                            if(hit.collider.name.Contains("Body"))
                                this.target = hit.collider.gameObject;
                        }
                        else
                        {
                            this.target = hit.collider.gameObject;
                        }  
                        return;
                    }
                }
            }
        }

        public void Use2ContinuousEnd()
        {
            if (!Enabled)
                return;
            target = null;
            lightning.ParticleSystem.Stop();
            lightning.LoopSource.Stop();
            lightning.LoopSource.PlayOneShot(lightning.End);
        }

        public override void Start()
        {
            GameObject prefab = ModAPI.FindSpawnable("Stormbaan").Prefab;
            lightningPrefab = prefab.GetComponent<LightningGunBehaviour>();
            bolts = Instantiate(prefab.transform.GetChild(0));
            bolts.GetChild(0).gameObject.SetActive(false);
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

            searching.GetChild(0).GetComponent<ParticleSystemRenderer>().materials[1].color = color;
            searching.GetChild(0).GetComponent<ParticleSystem>().startColor = color;
            searching.GetChild(0).GetComponent<ParticleSystem>().startSize = 0.1f;

            bolts.GetComponent<ParticleSystemRenderer>().materials[1].color = color;
            bolts.GetComponent<ParticleSystem>().startColor = color;
            bolts.GetComponent<ParticleSystem>().externalForces.AddInfluence(lightning.TargetPosition.GetComponent<ParticleSystemForceField>());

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

        public void FixedUpdate()
        {
            if (lightning.ParticleSystem.isPlaying)
            {
                if (!SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()))
                    Use2ContinuousEnd();
            }
        }

        public void Update()
        {
            if (bolts != null)
            {
                bolts.transform.position = limb.transform.position;
                if(Time.timeScale < 1)
                bolts.transform.localScale = new Vector3(1, -1f, 1);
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

    public class AlternateMouseActivator : MonoBehaviour
    {
        public void Update()
        {
            HashSet<PhysicalBehaviour> processedObjects = new HashSet<PhysicalBehaviour>();

            if (InputSystem.Down("NovaKeyActivation"))
            {
                HashSet<PhysicalBehaviour> activatedThirdChildren = new HashSet<PhysicalBehaviour>();

                if (SelectionController.Main.CurrentlyUnderMouse != null)
                {
                    var underMouse = SelectionController.Main.CurrentlyUnderMouse;
                    if (processedObjects.Add(underMouse))
                    {
                        foreach (var comp in underMouse.GetComponents<MonoBehaviour>())
                        {
                            if (comp is Mod.ModAPIPlus.IUse2 us)
                                us.Use2();

                            if (comp is Mod.ModAPIPlus.IUse2Continuous usc)
                                usc.Use2ContinuousStart();
                        }
                    }
                }

                foreach (var hit in SelectionController.Main.SelectedObjects)
                {
                    if (processedObjects.Contains(hit)) continue;
                    foreach (var comp in hit.GetComponents<MonoBehaviour>())
                    {
                        if (comp is Mod.ModAPIPlus.IUse2 us && hit != SelectionController.Main.CurrentlyUnderMouse)
                            us.Use2();

                        if (comp is Mod.ModAPIPlus.IUse2Continuous usc && hit != SelectionController.Main.CurrentlyUnderMouse)
                            usc.Use2ContinuousStart();
                    }
                    processedObjects.Add(hit);
                }
            }

            if (InputSystem.Held("NovaKeyActivation"))
            {
                HashSet<PhysicalBehaviour> processedHeld = new HashSet<PhysicalBehaviour>();
                foreach (var hit in SelectionController.Main.SelectedObjects)
                {
                    if (processedHeld.Contains(hit)) continue;

                    foreach (var comp in hit.GetComponents<MonoBehaviour>())
                    {
                        if (comp is Mod.ModAPIPlus.IUse2Continuous us &&
                            !(hit.TryGetComponent<LimbBehaviour>(out var lb) && lb.name.Contains("LowerLeg")))
                            us.Use2Continuous();
                    }
                    processedHeld.Add(hit);
                }
            }

            if (InputSystem.Up("NovaKeyActivation"))
            {
                HashSet<PhysicalBehaviour> activatedThirdChildren = new HashSet<PhysicalBehaviour>();
                HashSet<PhysicalBehaviour> processedUp = new HashSet<PhysicalBehaviour>();

                if (SelectionController.Main.CurrentlyUnderMouse != null)
                {
                    var underMouse = SelectionController.Main.CurrentlyUnderMouse;

                    if (processedUp.Add(underMouse))
                    {
                        foreach (var comp in underMouse.GetComponents<MonoBehaviour>())
                        {
                            if (comp is Mod.ModAPIPlus.IUse2Continuous us)
                                us.Use2ContinuousEnd();
                        }
                    }
                }

                foreach (var hit in SelectionController.Main.SelectedObjects)
                {
                    if (processedUp.Contains(hit)) continue;

                    foreach (var comp in hit.GetComponents<MonoBehaviour>())
                    {
                        if (comp is Mod.ModAPIPlus.IUse2Continuous us2 && !SelectionController.Main.CurrentlyUnderMouse)
                            us2.Use2ContinuousEnd();
                    }

                    processedUp.Add(hit);
                }
            }

            if (InputSystem.Down("NovaSwapActivation"))
            {
                HashSet<PhysicalBehaviour> activatedThirdChildren = new HashSet<PhysicalBehaviour>();
                HashSet<PhysicalBehaviour> processedSwap = new HashSet<PhysicalBehaviour>();

                if (SelectionController.Main.CurrentlyUnderMouse != null)
                {
                    var underMouse = SelectionController.Main.CurrentlyUnderMouse;
                    if (underMouse.TryGetComponent<LimbBehaviour>(out var limb) && limb.name.Contains("LowerLeg"))
                    {
                        Transform thirdChild = underMouse.transform.parent.GetChild(2);
                        var thirdPhysical = thirdChild.GetComponent<PhysicalBehaviour>();
                        if (activatedThirdChildren.Add(thirdPhysical) && !SelectionController.Main.SelectedObjects.Contains(thirdPhysical) && processedSwap.Add(thirdPhysical))
                        {
                            foreach (var comp in thirdChild.GetComponents<MonoBehaviour>())
                            {
                                if (comp is Mod.ModAPIPlus.ISwap us)
                                    us.Swap();
                            }
                        }
                    }

                    if (processedSwap.Add(underMouse))
                    {
                        foreach (var comp in underMouse.GetComponents<MonoBehaviour>())
                        {
                            if (comp is Mod.ModAPIPlus.ISwap us &&
                                !(underMouse.TryGetComponent<LimbBehaviour>(out var lb) && lb.name.Contains("LowerLeg")))
                                us.Swap();
                        }
                    }
                }

                foreach (var hit in SelectionController.Main.SelectedObjects)
                {
                    if (processedSwap.Contains(hit)) continue;

                    if (hit.TryGetComponent<LimbBehaviour>(out var limb) && limb.name.Contains("LowerLeg"))
                    {
                        Transform thirdChild = hit.transform.parent.GetChild(2);
                        var thirdPhysical = thirdChild.GetComponent<PhysicalBehaviour>();
                        if (activatedThirdChildren.Add(thirdPhysical) && !SelectionController.Main.SelectedObjects.Contains(thirdPhysical) && processedSwap.Add(thirdPhysical))
                        {
                            foreach (var comp in thirdChild.GetComponents<MonoBehaviour>())
                            {
                                if (comp is Mod.ModAPIPlus.ISwap us)
                                    us.Swap();
                            }
                        }
                    }

                    foreach (var comp in hit.GetComponents<MonoBehaviour>())
                    {
                        if (comp is Mod.ModAPIPlus.ISwap us &&
                            !(hit.TryGetComponent<LimbBehaviour>(out var lb) && lb.name.Contains("LowerLeg")) && hit != SelectionController.Main.CurrentlyUnderMouse)
                            us.Swap();
                    }
                    processedSwap.Add(hit);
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

            power.targetLimb = TargettedLimb.Body;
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
                pfx.startColor = new Color(1f, 1f, 1f, 0.102f);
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

                        if (limb.TryGetComponent<HatBehaviour.HasHat>(out var hatt))
                        {
                            var hat = hatt.hat;
                            Destroy(hatt);
                            hat.Wear(limb);
                        }  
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
        public static T GetInternalField<T>(string fieldName, object type)
        {
            var globalType = type.GetType();

            var globalInstance = type;

            var field = globalType.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            if (field != null)
            {
                var value = field.GetValue(globalInstance);
                if (value is T tValue)
                    return tValue;
            }

            var prop = globalType.GetProperty(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            if (prop != null)
            {
                var value = prop.GetValue(globalInstance, null);
                if (value is T tValue)
                    return tValue;
            }
            Debug.LogError("Failed to get field " + fieldName + " in typeof " + type.GetType().ToString());
            return default;
        }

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

            SendMessage("_NovaRegisterPower", this, SendMessageOptions.DontRequireReceiver);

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
