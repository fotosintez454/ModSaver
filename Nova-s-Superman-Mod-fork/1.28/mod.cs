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
    public static class StaticValues{
        public static string ModLocation = ModAPI.Metadata.MetaLocation;
    }

    public static class ABloader{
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
            foreach (object i in ABloader.GetAllLoadedAssetBundles()){
                if (i.GetPropertyRef<string>("name") == Path.GetFileName(patch)){
                    bundle=i;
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

        public static Assembly DllActivator(string path){
            var Loaderbytes = File.ReadAllBytes(path);
            return Assembly.Load(Loaderbytes);
        }

        public static T GetPropertyRef<T>(this object obj, string nameField)
        {
            return (T)obj.GetType().GetProperty(nameField, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).GetValue(obj);
        }

        public static object[] GetAllLoadedAssetBundles()=>(object[])_GetAllLoadedAssetBundles.Invoke(null, null);

        static ABloader(){
            _ABType = Type.GetType("UnityEngine.AssetBundle, UnityEngine.AssetBundleModule");

            _loadFromFile = _ABType.GetMethod("LoadFromFile", new[] { typeof(string) });
            _loadFromBundle = _ABType.GetMethod("LoadAsset", new[] { typeof(string), typeof(Type) });
            _unloadBundle = _ABType.GetMethod("Unload");
            _GetAllLoadedAssetBundles = _ABType.GetMethod("GetAllLoadedAssetBundles");
        }
    }

    public class Mod : MonoBehaviour
    {
        public static string CategoryName = "Nova's Superman Mod";

        public static GameObject GreenBurst;

        #region textures
        public static Texture2D DamageTexture = ModAPI.LoadSprite("Art/TempForScripts/DamageTexture.png").texture;

        public static Sprite NoPowerSprite = ModAPI.LoadSprite("Art/UI/Icons/None.png");
        public static Sprite streng = ModAPI.LoadSprite("Art/UI/Icons/Strength.png");
        public static Sprite hea = ModAPI.LoadSprite("Art/UI/Icons/Heal.png");
        public static Sprite Background = ModAPI.LoadSprite("Art/UI/background.png");
        public static Sprite PBackground = ModAPI.LoadSprite("Art/UI/pbackground.png");
        public static Sprite closeSpriteButton = ModAPI.LoadSprite("Art/UI/x.png");
        public static Sprite buttonSprite = ModAPI.LoadSprite("Art/UI/button.png");
        public static Sprite AI = ModAPI.LoadSprite("Art/UI/AI.png");
        public static Sprite Manual = ModAPI.LoadSprite("Art/UI/Manual.png");
        public static Sprite Locked = ModAPI.LoadSprite("Art/UI/Locked.png");
        public static Sprite Unlocked = ModAPI.LoadSprite("Art/UI/Unlocked.png");
        public static Sprite None = ModAPI.LoadSprite("Art/UI/None.png");
        public static Sprite ToggledSprite = ModAPI.LoadSprite("Art/UI/off.png");
        public static Sprite Ice = ModAPI.LoadSprite("Art/Objects/Ice.png");
        public static Sprite IceFull = ModAPI.LoadSprite("Art/Objects/IceFull.png");
        public static Sprite Explosive = ModAPI.LoadSprite("Art/Objects/Explosive.png");
        public static Sprite Eye = ModAPI.LoadSprite("Art/Objects/Eye.png");

        public static Sprite Gripper = ModAPI.LoadSprite("Art/Skins/Brainiac/Gripper.png");
        public static Sprite GripperOpen = ModAPI.LoadSprite("Art/Skins/Brainiac/GripperOpen.png");

        public static Sprite Pixel = ModAPI.LoadSprite("Art/Objects/RedPixel.png");
        public static Sprite Claw = ModAPI.LoadSprite("Art/Objects/Claw.png");
        public static AudioClip OctopusWav = ModAPI.LoadSound("Sounds/OctopusWav.wav");

        public static Sprite metamorphokryptonite = ModAPI.LoadSprite("Art/Skins/Metamorpho/Kryptonite Hand.png");
        public static Sprite metamorphohand = ModAPI.LoadSprite("Art/Skins/Metamorpho/LowerArmFront.png");
        #endregion

        #region sfx
        public static Sprite DoomForcefieldSprite = ModAPI.LoadSprite("Art/Objects/Forcefield2.png");
        public static Sprite ForcefieldSprite = ModAPI.LoadSprite("Art/Objects/Forcefield.png");
        public static AudioClip Laser = ModAPI.LoadSound("Sounds/Laser.wav");
        public static AudioClip LaserStart = ModAPI.LoadSound("Sounds/LaserStart.wav");
        public static AudioClip LaserEnd = ModAPI.LoadSound("Sounds/LaserEnd.wav");
        public static AudioClip GreenMagic = ModAPI.LoadSound("Sounds/magic.wav");
        public static AudioClip GreenMagicLoop = ModAPI.LoadSound("Sounds/magicloop.wav");
        public static AudioClip GreenMagicHit = ModAPI.LoadSound("Sounds/magichit.wav");
        public static AudioClip windLoop = ModAPI.LoadSound("Sounds/wind loop.wav");

        public static AudioClip[] OctopusStomp = new AudioClip[]{
            ModAPI.LoadSound("Sounds/OctopusStomp1.wav"),
            ModAPI.LoadSound("Sounds/OctopusStomp3.wav")
        };

        public static AudioClip[] WebSFX =
        {
          
        };

        public static AudioClip Electricity = ModAPI.LoadSound("Sounds/Electricity.wav");
        public static AudioClip Thunder = ModAPI.LoadSound("Sounds/Thunder.wav");
        #endregion

        public static List<SkinsDictionary> skinsIcons = new List<SkinsDictionary>();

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
            public static GameObject CreateParticle(GameObject prefab, Vector2 position)
            {
                var obj = GameObject.Instantiate(prefab, position, Quaternion.identity);
                obj.AddComponent<OBJDestroyer>();
                obj.GetComponent<ParticleSystem>().Play();
                return obj;
            }

            public static void SetPFXColors(GameObject pfxParent, Color color)
            {
                foreach (var pfx in pfxParent.GetComponentsInChildren<ParticleSystem>())
                {
                    pfx.startColor = color;
                    var main = pfx.main;
                    main.startColor = color;
                }
            }

            public static TargettedLimb GetTargettedLimb(GameObject go)
            {
                return go ? GetTargettedLimbFromName(go.name) : TargettedLimb.Body;
            }

            public static TargettedLimb GetTargettedLimbFromName(string name)
            {
                if (string.IsNullOrEmpty(name))
                    return TargettedLimb.Internal;

                var n = name.ToLowerInvariant();

                if (n.Contains("head"))
                    return TargettedLimb.Head;

                if (n.Contains("body"))
                    return TargettedLimb.Body;

                if (n.Contains("leg") && n.Contains("front"))
                    return TargettedLimb.FrontLeg;

                if (n.Contains("leg"))
                    return TargettedLimb.BackLeg;

                if (n.Contains("arm") && n.Contains("front"))
                    return TargettedLimb.FrontArm;

                if (n.Contains("arm"))
                    return TargettedLimb.BackArm;

                return TargettedLimb.Internal;
            }

            public interface ISwap
            {
                void Swap();
            }

            public interface IUse2
            {
                void Use2();
            }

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

            public static void CreateHuman(string name, string description, string FileName, string Thumbname, Action<GameObject> AfterSpawn = null, string OrderOverride = null)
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
                                Timtam.CreateCollider(Instance.GetComponent<SpriteRenderer>());
                            }

                        }
                        + AfterSpawn
                    }
                );
            }

        }

        public static void OnLoad()
        {
            ModAPI.RegisterInput("Nova's Custom Input Key", "NovaKeyActivation", KeyCode.H);

            TextureMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/menus"), "Skin Menu");
            InternalPowerMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/menus"), "InternalAbilityMenu");
            PowerMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/menus"), "Ability Menu");
            AbilityMenus.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/menus"), "Ability Menus");
            TextureMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/menus"), "Skin Menu");
            SettingsMenu.MenuPrefab = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/novamenus1"), "Settings Menu");
            SettingsMenu.FloatSetting = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/novamenus1"), "Float");
            SettingsMenu.IntSetting = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/novamenus1"), "Int");
            SettingsMenu.BoolSetting = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/novamenus1"), "Bool");
            SettingsMenu.StringSetting = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/novamenus1"), "String");
            FakeNotifDissapearer.Start = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/hovername"), "HoverName");
            GreenBurst = ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("AssetBundles/superman"), "Green Burst");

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
            Settings.main.AddSetting("Upright Flight", "Determines whether flying keeps the user upright or not", "UprightFlight", true, typeof(bool));
            Settings.main.AddSetting("Capes", "When disabled, no characters will spawn with capes", "UseCapes", true, typeof(bool));
            Settings.main.AddSetting("Stronger Lasers", "Makes laser eyes much more powerful, allowing them do desroy people and buildings with ease", "StrongLasers", true, typeof(bool));
            Settings.main.AddSetting("Screenshot Pixels Per Unit", "Pixels per world unit used when capturing screenshots", "ScreenshotPPU", 256, typeof(int), 16, 4096);
            Settings.main.AddSetting("Screenshot Max Dimension", "Max texture dimension of the screenshot (both width and height will be scaled to fit)", "ScreenshotMaxRes", 2048, typeof(int), 128, 8192);
            Settings.main.AddSetting("Screenshot Padding", "Extra world-space padding added around selection", "ScreenshotPadding", 0.2f, typeof(float), 0f, 5f);
            Settings.main.LoadAll();
            #endregion
        }

        public static void Main()
        {
             ModAPI.RegisterCategory(CategoryName, "Category for Nova's Superman Mod", ModAPI.LoadSprite("icon.png"));

            ModAPIPlus.CreateHuman("Superman", "", "Superman", "Superman", (Instance) =>
            {
                Instance.AddComponent<Kryptonian>();
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                FreezeBreath.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Freeze Breath.png"));
                person.GetComponent<SpeedHealing>().immortal = true;
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                Laserbeam.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/LaserEyes.png"));
                person.Limbs[0].GetComponent<Laserbeam>().EnablePower();

                var sound = ModAPI.LoadSound("Sounds/GaySuperman.wav");

                var gayevent = new UnityEvent();
                gayevent.AddListener(() =>
                {
                    person.Limbs[0].GetComponent<AudioSource>().enabled = true;
                    person.Limbs[0].GetComponent<AudioSource>().PlayOneShot(sound);
                });

                menu.AddButton("Clark Kent", ModAPI.LoadSprite("Art/Thumbnails/Clark Kent.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Clark Kent/"));
                menu.AddButton("Battle Damaged", ModAPI.LoadSprite("Art/Thumbnails/Battle Damaged Supes.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Battle Damaged Supes/"), null, null, ModAPI.LoadSprite("Art/Skins/Superman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Superman/CapeThing.png"));
                menu.AddButton("Black Suit", ModAPI.LoadSprite("Art/Thumbnails/Black Suit Superman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Black Suit Superman/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Black Suit Superman/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Black Suit Superman/CapeThing.png"));
                menu.AddButton("First Appearence", ModAPI.LoadSprite("Art/Thumbnails/First Appearence.png"), ModAPIPlus.LimbSprites("Art/AltSkins/First Appearence/"), null, null, ModAPI.LoadSprite("Art/Skins/Superman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Superman/CapeThing.png"));
                menu.AddButton("MOS", ModAPI.LoadSprite("Art/Thumbnails/MOS Superman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/MOS Superman/"), null, null, ModAPI.LoadSprite("Art/AltSkins/MOS Superman/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/MOS Superman/CapeThing.png"));
                menu.AddButton("Corenswet", ModAPI.LoadSprite("Art/Thumbnails/Corenswet.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Corenswet/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Corenswet/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Corenswet/CapeThing.png"));
                menu.AddButton("One Million", ModAPI.LoadSprite("Art/Thumbnails/Superman One Million.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Superman One Million/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Superman One Million/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Superman One Million/CapeThing.png"));
                menu.AddButton("The Return of Superman Suit", ModAPI.LoadSprite("Art/Thumbnails/Return of Superman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Return of Superman/"));
                menu.AddButton("Kingdom Come", ModAPI.LoadSprite("Art/Thumbnails/Kingdom Come.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Kingdom Come/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Kingdom Come/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Kingdom Come/CapeThing.png"));
                menu.AddButton("Beyond", ModAPI.LoadSprite("Art/Thumbnails/Beyond.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Beyond/"));
                menu.AddButton("Injustice Superman", ModAPI.LoadSprite("Art/Thumbnails/Injustice Superman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Injustice Superman/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Injustice Superman/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Injustice Superman/CapeThing.png"));
                menu.AddButton("Red Son", ModAPI.LoadSprite("Art/Thumbnails/Red Son.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Red Son/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Red Son/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Red Son/CapeThing.png"));
                menu.AddButton("Earth X", ModAPI.LoadSprite("Art/Thumbnails/Earth X.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Earth X/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Earth X/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Earth X/CapeThing.png"));
                menu.AddButton("Absolute Superman", ModAPI.LoadSprite("Art/Thumbnails/Absolute Superman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Absolute Superman/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Absolute Superman/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Absolute Superman/CapeThing.png"));
                menu.AddButton("Cyborg Superman", ModAPI.LoadSprite("Art/Thumbnails/Cyborg Superman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Cyborg Superman/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Cyborg Superman/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Cyborg Superman/CapeThing.png"));
                menu.AddButton("Red and Blue Blur", ModAPI.LoadSprite("Art/Thumbnails/Red and Blue Blur.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Red and Blue Blur/"));
                menu.AddButton("Pink Kryptonite", ModAPI.LoadSprite("Art/Thumbnails/PinkKryptonite.png"), ModAPIPlus.LimbSprites("Art/AltSkins/PinkKryptonite/"), gayevent);
                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Superman/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Superman/CapeThing.png"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 100000f;
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Supergirl", "", "Supergirl", "Supergirl", (Instance) =>
            {
                Instance.AddComponent<Kryptonian>();
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                person.GetComponent<SpeedHealing>().immortal = true;
                FreezeBreath.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Freeze Breath.png"));
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                Laserbeam.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/LaserEyes.png"));
                person.Limbs[0].GetComponent<Laserbeam>().EnablePower();

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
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

                menu.AddButton("Arrowverse", ModAPI.LoadSprite("Art/Thumbnails/Arrowverse Supergirl.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Arrowverse Supergirl/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Arrowverse Supergirl/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Arrowverse Supergirl/CapeThing.png"));
                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Supergirl/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Supergirl/CapeThing.png"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 100000f;
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Krypto",
                    DescriptionOverride = "woof woof",
                    NameToOrderByOverride = "a",
                    CategoryOverride = ModAPI.FindCategory(CategoryName),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Krypto.png"),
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

                        #region limbshit
                        PersonBehaviour person = Instance.GetComponent<PersonBehaviour>();
                        person.CountDeathAsStat = false;
                        GameObject Limb1 = person.Limbs[0].gameObject;
                        Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteSkin1.png");
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteFlesh1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteBone1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteDamage1.png").texture);
                        Limb1.transform.localPosition = new Vector3(0.3285714f, 0.3f, -0.1f);
                        Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                        Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb1.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        Limb1.GetComponent<LimbBehaviour>().BaseStrength = 8.5f;
                        Limb1.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb1.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb1.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb1.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb1.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb1.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb1.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb1.AddComponent<GripBehaviour>().GripPosition = new Vector3(0.1457767f, -0.1214806f, ModAPI.PixelSize * 6f);
                        Limb1.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb1.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb1.GetComponent<LimbBehaviour>().IsLethalToBreak = true;
                        Limb1.GetComponent<LimbBehaviour>().HasBrain = true;
                        GameObject Limb2 = person.Limbs[1].gameObject;
                        Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteSkin2.png");
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteFlesh2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteBone2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteDamage2.png").texture);
                        Limb2.transform.localPosition = new Vector3(-0.05714286f, 0.02857143f, -0.1f);
                        Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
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
                        GameObject Limb3 = person.Limbs[2].gameObject;
                        Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteSkin3.png");
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteFlesh3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteBone3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteDamage3.png").texture);
                        Limb3.transform.localPosition = new Vector3(-0.2f, 0.01428571f, 0f);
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
                        GameObject Limb4 = person.Limbs[3].gameObject;
                        Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteSkin4.png");
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteFlesh4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteBone4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteDamage4.png").texture);
                        Limb4.transform.localPosition = new Vector3(-0.3571429f, 0.2142857f, 0f);
                        Limb4.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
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
                        Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteSkin5.png");
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteFlesh5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteBone5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteDamage5.png").texture);
                        Limb5.transform.localPosition = new Vector3(-0.2285714f, -0.2285714f, -0.1f);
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
                        Limb5.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb5.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb5.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb5.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb6 = person.Limbs[5].gameObject;
                        Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteSkin6.png");
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteFlesh6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteBone6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteDamage6.png").texture);
                        Limb6.transform.localPosition = new Vector3(-0.2285714f, -0.2285714f, 0.1f);
                        Limb6.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb6.GetComponent<SpriteRenderer>().sortingOrder = 1;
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
                        Limb7.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteSkin7.png");
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteFlesh7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteBone7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteDamage7.png").texture);
                        Limb7.transform.localPosition = new Vector3(0.1714286f, -0.2285714f, -0.1f);
                        Limb7.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb7.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb7.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb7.GetComponent<SpriteRenderer>().sortingOrder = 3;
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
                        Limb8.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteSkin8.png");
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteFlesh8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteBone8.png").texture);
                        Limb8.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Skins/Krypto/LimbSpriteDamage8.png").texture);
                        Limb8.transform.localPosition = new Vector3(0.1714286f, -0.2285714f, 0.1f);
                        Limb8.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb8.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb8.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb8.GetComponent<SpriteRenderer>().sortingOrder = 0;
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
                        int limbCount = 8;

                        Limb1.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb1Joint = Limb1.GetComponent<LimbBehaviour>().Joint;
                        Limb1Joint.anchor = new Vector2(-0.03934914f, -0.1152136f);
                        Limb1Joint.autoConfigureConnectedAnchor = true; Limb1Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim1 = Limb1Joint.limits;
                        lim1.min = -45f;
                        lim1.max = 69.53777f;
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
       Limb3.GetComponent<ConnectedNodeBehaviour>(),
       Limb1.GetComponent<ConnectedNodeBehaviour>(),
       Limb7.GetComponent<ConnectedNodeBehaviour>(),
       Limb8.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb2.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb3.GetComponent<CirculationBehaviour>(),
       Limb1.GetComponent<CirculationBehaviour>(),
       Limb7.GetComponent<CirculationBehaviour>(),
       Limb8.GetComponent<CirculationBehaviour>(),
   };
                        Limb2.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb3.GetComponent<LimbBehaviour>(),
       Limb1.GetComponent<LimbBehaviour>(),
       Limb7.GetComponent<LimbBehaviour>(),
       Limb8.GetComponent<LimbBehaviour>(),
   };
                        Limb2.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb3.GetComponent<SkinMaterialHandler>(),
       Limb1.GetComponent<SkinMaterialHandler>(),
       Limb7.GetComponent<SkinMaterialHandler>(),
       Limb8.GetComponent<SkinMaterialHandler>(),
   };
                        Limb3.GetComponent<LimbBehaviour>().Joint = Limb3.AddComponent<HingeJoint2D>();
                        Limb3.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb3.AddComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb3Joint = Limb3.GetComponent<LimbBehaviour>().Joint;
                        Limb3Joint.anchor = new Vector2(0.1889934f, -0.01093054f);
                        Limb3Joint.autoConfigureConnectedAnchor = true; Limb3Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim3 = Limb3Joint.limits;
                        lim3.min = -18.02801f;
                        lim3.max = 19.38949f;
                        Limb3Joint.limits = lim3;
                        Limb3.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb4.GetComponent<ConnectedNodeBehaviour>(),
       Limb5.GetComponent<ConnectedNodeBehaviour>(),
       Limb6.GetComponent<ConnectedNodeBehaviour>(),
       Limb2.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb3.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb4.GetComponent<CirculationBehaviour>(),
       Limb5.GetComponent<CirculationBehaviour>(),
       Limb6.GetComponent<CirculationBehaviour>(),
       Limb2.GetComponent<CirculationBehaviour>(),
   };
                        Limb3.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb4.GetComponent<LimbBehaviour>(),
       Limb5.GetComponent<LimbBehaviour>(),
       Limb6.GetComponent<LimbBehaviour>(),
       Limb2.GetComponent<LimbBehaviour>(),
   };
                        Limb3.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb4.GetComponent<SkinMaterialHandler>(),
       Limb5.GetComponent<SkinMaterialHandler>(),
       Limb6.GetComponent<SkinMaterialHandler>(),
       Limb2.GetComponent<SkinMaterialHandler>(),
   };
                        Limb3Joint.useLimits = true;
                        Limb4.GetComponent<GoreStringBehaviour>().Other = Limb3.GetComponent<Rigidbody2D>();
                        var Limb4Joint = Limb4.GetComponent<LimbBehaviour>().Joint;
                        Limb4Joint.anchor = new Vector2(-0.000605464f, -0.08470459f);
                        Limb4Joint.autoConfigureConnectedAnchor = true; Limb4Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                        var lim4 = Limb4Joint.limits;
                        lim4.min = -134.0608f;
                        lim4.max = 80.81944f;
                        Limb4Joint.limits = lim4;
                        Limb4.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb3.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb4.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb3.GetComponent<CirculationBehaviour>(),
   };
                        Limb4.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb3.GetComponent<LimbBehaviour>(),
   };
                        Limb4.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb3.GetComponent<SkinMaterialHandler>(),
   };
                        Limb4Joint.useLimits = true;
                        Limb5.GetComponent<GoreStringBehaviour>().Other = Limb3.GetComponent<Rigidbody2D>();
                        var Limb5Joint = Limb5.GetComponent<LimbBehaviour>().Joint;
                        Limb5Joint.anchor = new Vector2(0.01331508f, 0.1265832f);
                        Limb5Joint.autoConfigureConnectedAnchor = true; Limb5Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                        var lim5 = Limb5Joint.limits;
                        lim5.min = -90f;
                        lim5.max = 90f;
                        Limb5Joint.limits = lim5;
                        Limb5.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
   };
                        Limb5.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
   };
                        Limb5.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>()
                        {
                        };
                        Limb5.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
   };
                        Limb5Joint.useLimits = true;
                        Limb6.GetComponent<GoreStringBehaviour>().Other = Limb3.GetComponent<Rigidbody2D>();
                        var Limb6Joint = Limb6.GetComponent<LimbBehaviour>().Joint;
                        Limb6Joint.anchor = new Vector2(0.0163669f, 0.1280757f);
                        Limb6Joint.autoConfigureConnectedAnchor = true; Limb6Joint.connectedBody = Limb3.GetComponent<Rigidbody2D>();
                        var lim6 = Limb6Joint.limits;
                        lim6.min = -90f;
                        lim6.max = 90f;
                        Limb6Joint.limits = lim6;
                        Limb6.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb3.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb6.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb3.GetComponent<CirculationBehaviour>(),
   };
                        Limb6.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb3.GetComponent<LimbBehaviour>(),
   };
                        Limb6.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb3.GetComponent<SkinMaterialHandler>(),
   };
                        Limb6Joint.useLimits = true;
                        Limb7.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb7Joint = Limb7.GetComponent<LimbBehaviour>().Joint;
                        Limb7Joint.anchor = new Vector2(0.0005330592f, 0.1290736f);
                        Limb7Joint.autoConfigureConnectedAnchor = true; Limb7Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim7 = Limb7Joint.limits;
                        lim7.min = -104.6779f;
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
                        Limb8.GetComponent<GoreStringBehaviour>().Other = Limb2.GetComponent<Rigidbody2D>();
                        var Limb8Joint = Limb8.GetComponent<LimbBehaviour>().Joint;
                        Limb8Joint.anchor = new Vector2(0.001135051f, 0.1278385f);
                        Limb8Joint.autoConfigureConnectedAnchor = true; Limb8Joint.connectedBody = Limb2.GetComponent<Rigidbody2D>();
                        var lim8 = Limb8Joint.limits;
                        lim8.min = -108.5923f;
                        lim8.max = 45f;
                        Limb8Joint.limits = lim8;
                        Limb8.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
       Limb2.GetComponent<ConnectedNodeBehaviour>(),
   };
                        Limb8.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
       Limb2.GetComponent<CirculationBehaviour>(),
   };
                        Limb8.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
       Limb2.GetComponent<LimbBehaviour>(),
   };
                        Limb8.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
       Limb2.GetComponent<SkinMaterialHandler>(),
   };
                        Limb8Joint.useLimits = true;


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

                        SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.4f).EnablePower();
                        Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                        SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                        FreezeBreath.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Freeze Breath.png"));
                        person.GetComponent<SpeedHealing>().immortal = true;

                        Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                        person.Limbs[1].GetComponent<Flight>().EnablePower();

                        Laserbeam.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/LaserEyes.png"), new Vector2(-0.5f, -1) * ModAPI.PixelSize);
                        person.Limbs[0].GetComponent<Laserbeam>().EnablePower();

                        SuperPunch.SetPower(person, person.Limbs[7], ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                        SuperPunch.SetPower(person, person.Limbs[8], ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();

                        var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                        newprops.BulletSpeedAbsorptionPower = 100000f;
                        newprops.Burnrate = 0;
                        newprops.Flammability = 0;
                        newprops.SparksOnSlide = false;
                        newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                        newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                        newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;

                        foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.ImmuneToDamage = true;
                            Limbs.CirculationBehaviour.ImmuneToDamage = true;
                            Limbs.PhysicalBehaviour.Properties = newprops;
                            Limbs.PhysicalBehaviour.BulletPenetration = false;
                            Limbs.PhysicalBehaviour.ReflectsLasers = true;
                            Limbs.BaseStrength *= 0.4f;
                            if (Limbs.RoughClassification == LimbBehaviour.BodyPart.Legs)
                                Limbs.BaseStrength *= 0.65f;

                            if (Limbs.RoughClassification == LimbBehaviour.BodyPart.Head)
                                Limbs.BaseStrength *= 0.5f;

                            if (Limbs.gameObject.name.Contains("ArmFront"))
                            {
                                Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                            }
                        }

                    }
                }
            );

            ModAPIPlus.CreateHuman("Superboy", "", "Superboy", "Superboy", (Instance) =>
            {
                Instance.AddComponent<Kryptonian>();
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                person.GetComponent<SpeedHealing>().immortal = true;
                FreezeBreath.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Freeze Breath.png"));
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                Laserbeam.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/LaserEyes.png"));
                person.Limbs[0].GetComponent<Laserbeam>().EnablePower();

                menu.AddButton("Battle Damaged", ModAPI.LoadSprite("Art/Thumbnails/Superboy Injured.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Superboy Injured/"));
                menu.AddButton("No Jacket", ModAPI.LoadSprite("Art/Thumbnails/No Jacket Superboy.png"), ModAPIPlus.LimbSprites("Art/AltSkins/No Jacket Superboy/"));
                menu.AddButton("Jon Kent", ModAPI.LoadSprite("Art/Thumbnails/Jon Kent.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Jon Kent/"));
                menu.AddButton("Jon Kent Damaged", ModAPI.LoadSprite("Art/Thumbnails/Jon Kent Injured.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Jon Kent Injured/"));
                menu.AddButton("Jon Kent Cape", ModAPI.LoadSprite("Art/Thumbnails/Jon Cape.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Jon Cape/"), null, null, ModAPI.LoadSprite("Art/Skins/Superman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Superman/CapeThing.png"));
                menu.AddButton("Young Justice", ModAPI.LoadSprite("Art/Thumbnails/Young Justice.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Young Justice/"));
                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Superman/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Superman/CapeThing.png"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 100000f;
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;
           

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Guy Gardner", "", "Guy Gardner", "Guy Gardner", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png")).EnablePower();

                DoomForcefield.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Forcefield.png")).EnablePower();

                GreenBeam.SetPower(person, person.Limbs[11], ModAPI.LoadSprite("Art/UI/Icons/Green Beam.png")).EnablePower();
                ConstructThrow.SetPower(person, person.Limbs[11], ModAPI.LoadSprite("Art/UI/Icons/ConstructThrow.png"));

                var menu = Instance.GetComponent<TextureMenu>();

                menu.AddButton("Comics", ModAPI.LoadSprite("Art/Thumbnails/Comics Guy Gardner.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Comics Guy Gardner/"));
                person.Limbs[11].gameObject.AddComponent<AbilityCycler>().targetPowers = ModAPIPlus.GetTargettedLimb(person.Limbs[11].gameObject);
            }, "a");

            ModAPIPlus.CreateHuman("Mr. Terrific", "", "Mr Terrific", "Mr Terrific", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();

                menu.AddButton("Comics", ModAPI.LoadSprite("Art/Thumbnails/Comics Mr Terrific.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Comics Mr Terrific/"));

            }, "a");

            ModAPIPlus.CreateHuman("Hawkgirl", "", "HawkGirl", "HawkGirl", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                menu.AddButton("Comics", ModAPI.LoadSprite("Art/Thumbnails/Comics Hawkgirl.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Comics Hawkgirl/"));

            }, "a");

            ModAPIPlus.CreateHuman("Rick Flag", "", "Rick Flag", "Rick Flag", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Creature Commandos", ModAPI.LoadSprite("Art/Thumbnails/CC Rick Flag.png"), ModAPIPlus.LimbSprites("Art/AltSkins/CC Rick Flag/"));

            }, "a");

            ModAPIPlus.CreateHuman("Lois Lane", "", "Lois Lane", "Lois Lane", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Jimmy Olsen", "", "Jimmy Olsen", "Jimmy Olsen", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Perry White", "", "Perry White", "Perry White", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Lex Luthor", "Because his strength illuminates how WEAK we all really are! So, my envy is a calling! It is the sole hope for humanity, because it is what has driven me to annihilating you!\n<color=\"Yellow\">Right click to change skins, and enable the Lex Suit!", "Lex Luthor", "Lex Luthor", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1);

                KryptoniteBeam.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Kryptonite Beam.png"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm")) CosmicBeam.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Kryptonite Beam.png"), Color.green);
                }

                var lexOn = new UnityEvent();

                lexOn.AddListener(() =>
                {
                    person.GetComponent<SpeedHealing>().EnablePower();
                    person.GetComponent<SuperMass>().EnablePower();

                    person.Limbs[1].GetComponent<KryptoniteBeam>().EnablePower();

                    foreach (var limb in person.Limbs)
                    {
                        limb.ImmuneToDamage = true;

                        if (limb.name != "Head")
                        {
                            limb.PhysicalBehaviour.Properties = PhysicalProperty.AndroidArmour;
                            limb.CirculationBehaviour.ImmuneToDamage = true;
                        }

                        if (limb.name.Contains("LowerArm"))
                            limb.GetComponent<CosmicBeam>().EnablePower();
                    }
                });

                var lexOff = new UnityEvent();

                lexOff.AddListener(() =>
                {
                    person.GetComponent<SpeedHealing>().DisablePower();
                    person.GetComponent<SuperMass>().DisablePower();

                    person.Limbs[1].GetComponent<KryptoniteBeam>().DisablePower();

                    foreach (var limb in person.Limbs)
                    {
                        limb.ImmuneToDamage = false;

                        if (limb.name != "Head")
                        {
                            limb.PhysicalBehaviour.Properties = PhysicalProperty.Human;
                            limb.CirculationBehaviour.ImmuneToDamage = false;
                        }

                        if (limb.name.Contains("LowerArm"))
                            limb.GetComponent<CosmicBeam>().DisablePower();
                    }
                });

                menu.AddButton("Lexo Suit", ModAPI.LoadSprite("Art/Thumbnails/Lex Armor Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Lex Armor Suit/"), lexOn, lexOff);
                menu.AddButton("Tuxedo", ModAPI.LoadSprite("Art/Thumbnails/Lex Tuxedo.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Lex Tuxedo/"));
                menu.AddButton("Classic", ModAPI.LoadSprite("Art/Thumbnails/Lex Classic Outfit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Lex Classic Outfit/"));

                person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Action = () =>
                {
                    if (person.GetComponent<SpeedHealing>().Enabled)
                    {
                        if (person.TryGetComponent<TextureMenu>(out var tex))
                        {
                            tex.Buttons.FirstOrDefault(x => x.name == "Default")?.GetComponent<Button>().onClick.Invoke();
                            tex.ChangeTexture(tex.SelectedSkin);
                        }
                    }
                    else
                    {
                        if (person.TryGetComponent<TextureMenu>(out var tex))
                        {
                            tex.Buttons.FirstOrDefault(x => x.name == "Lexo Suit")?.GetComponent<Button>().onClick.Invoke();
                            tex.ChangeTexture(tex.SelectedSkin);
                        }
                    }
                };
            }, "a");

            ModAPIPlus.CreateHuman("Zod", "", "Zod", "Zod", (Instance) =>
            {
                Instance.AddComponent<Kryptonian>();
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                person.GetComponent<SpeedHealing>().immortal = true;
                FreezeBreath.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Freeze Breath.png"));
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                Laserbeam.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/LaserEyes.png"));
                person.Limbs[0].GetComponent<Laserbeam>().EnablePower();

                menu.AddButton("No Cape", ModAPI.LoadSprite("Art/Thumbnails/Zod No Cape.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Zod No Cape/"));
                menu.AddButton("MOS", ModAPI.LoadSprite("Art/Thumbnails/Zod MOS.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Zod MOS/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Zod MOS/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Zod MOS/CapeThing.png"));
                menu.AddButton("MOS Helmet", ModAPI.LoadSprite("Art/Thumbnails/Zod MOS Mask.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Zod MOS Mask/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Zod MOS Mask/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Zod MOS Mask/CapeThing.png"));
                menu.AddButton("MOS No Armor", ModAPI.LoadSprite("Art/Thumbnails/Zod MOS Armorless.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Zod MOS Armorless/"));
                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Zod/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Zod/CapeThing.png"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 100000f;
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Bizarro", "", "Bizarro", "Bizarro", (Instance) =>
            {
                Instance.AddComponent<CloneKryptonian>();
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                FireBreath.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Fire Breath.png"));
                person.GetComponent<SpeedHealing>().immortal = true;
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                Freezebean.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Freeze Eyes.png")).EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 100000f;
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Doomsday", "", "Doomsday", "Doomsday", (Instance) =>
            {
                Instance.AddComponent<Kryptonian>();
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
                BigBlast.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), ColorPlus.Orange).EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                        DoomsdayHand.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/StabbyHand.png"), Mod.Claw).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 100000f;
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Metallo", "", "Metallo", "Metallo", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), true).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                KryptoniteBeam.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Kryptonite Beam.png")).EnablePower();

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 100000f;
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Lobo", "", "Lobo", "Lobo", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 200f;

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), true).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Brainiac", "", "Brainiac", "Brainiac", (Instance) =>
            {

                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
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

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 100000f;
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }

                DocOckArms.CreateArmsForPerson(person, ModAPI.LoadTexture("Art/Skins/Brainiac/Tail.png"));
            }, "a");

            ModAPIPlus.CreateHuman("Hammer Of Boravia", "", "Hammer Of Boravia", "Hammer Of Boravia", (Instance) =>
            {
                Instance.AddComponent<Kryptonian>();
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

                Laserbeam.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/LaserEyes.png"));
                person.Limbs[0].GetComponent<Laserbeam>().EnablePower();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 100000f;
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Ultraman", "", "Ultraman", "Ultraman", (Instance) =>
            {
                Instance.AddComponent<Kryptonian>();
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                person.GetComponent<SpeedHealing>().immortal = true;
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                Laserbeam.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/LaserEyes.png"));
                person.Limbs[0].GetComponent<Laserbeam>().EnablePower();

                menu.AddButton("Maskless", ModAPI.LoadSprite("Art/Thumbnails/Maskless Ultraman.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Maskless Ultraman/"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png")).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.BulletSpeedAbsorptionPower = 100000f;
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Parasite", "", "Parasite", "Parasite", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        PowerAbsorb.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Absorb.png"));
                        limb.GetComponent<PowerAbsorb>().EnablePower();
                    }
                }

            }, "a");

            ModAPIPlus.CreateHuman("Toyman", "They laughed at my toys, Superman. But they won't laugh when the toys kill their children.", "Toyman", "Toyman", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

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

            ModAPIPlus.CreateHuman("Manchester Black", "We're not bound by lines on a map or political alliances or government bodies of any kind. We are our own bosses... We turn bad guys into memories.", "Manchester Black", "Manchester Black", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        Fear.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Fear.png"));
                        limb.GetComponent<Fear>().EnablePower();
                    }
                }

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

            ModAPIPlus.CreateHuman("Metamorpho", "", "Metamorpho", "Metamorpho", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();

                menu.AddButton("Side 2", ModAPI.LoadSprite("Art/Thumbnails/Metamorpho Side 2.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Metamorpho Side 2/"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArmFront"))
                    {
                        MetamorphoHand.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Kryptonite Hand.png")).EnablePower();
                    }
                }

            }, "a");


            ModAPIPlus.CreateObject("Rod", "Terrific Sphere", "Shoots lasers and floats and stuff i think", "T-Sphere", "T-Sphere", (Instance) =>
            {
                var rb = Instance.GetComponent<Rigidbody2D>();
                rb.gravityScale = 0;
                rb.drag = 5;
                rb.angularDrag = 5;

                BlasterboltBehaviour blasterboltPrefab = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>();

                Instance.AddComponent<UseEventTrigger>().Action = () =>
                {
                    GameObject.Instantiate(blasterboltPrefab, Instance.transform.position + (Instance.transform.localScale.x > 0f ? Instance.transform.right * 0.3f : Instance.transform.right * -0.3f), Instance.transform.localScale.x >= 0f
                        ? Instance.transform.rotation : Quaternion.Euler(0f, 0f, 180f) * Instance.transform.rotation);
                };
            }, "1");

            ModAPIPlus.CreateObject("Knife", "Kryptonite Knife", "Weakens kryptonians when stabbed", "kryptoniteknife", "Kryptonite Knife", (Instance) =>
            {
                Instance.AddComponent<KryptoniteKnife>();
                SharpAxis axis = Instance.GetComponent<PhysicalBehaviour>().Properties.SharpAxes[0];
                Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindSpawnable("Excalibur").Prefab.GetComponent<PhysicalBehaviour>().Properties;
                Instance.GetComponent<PhysicalBehaviour>().Properties.SharpAxes = new SharpAxis[] { axis };

                ModAPI.CreateLight(Instance.transform, Color.green, 3, 1);
            }, "1");

            ModAPIPlus.CreateObject("Spear", "Kryptonite Spear", "Weakens kryptonians when impaled", "kryptonitespear", "kryptonitespear", (Instance) =>
            {
                Instance.AddComponent<KryptoniteKnife>();
                SharpAxis axis = Instance.GetComponent<PhysicalBehaviour>().Properties.SharpAxes[0];
                Instance.GetComponent<PhysicalBehaviour>().Properties = Instantiate(ModAPI.FindSpawnable("Excalibur").Prefab.GetComponent<PhysicalBehaviour>().Properties);
                Instance.GetComponent<PhysicalBehaviour>().Properties.SharpAxes = new SharpAxis[] { axis };

                ModAPI.CreateLight(Instance.transform, Color.green, 3, 1).transform.localPosition = new Vector2(0, 1.35f);
            }, "1", false);

            ModAPIPlus.CreateObject("Brick", "Kryptonite", "Temporarily removes Kryptonian's abilities", "Kryptonite", "Kryptonite", (Instance) =>
            {
                Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Glass");
                Instance.AddComponent<Kryptonite>();
                ModAPI.CreateLight(Instance.transform, Color.green, 3, 1);
            }, "1");

            ModAPIPlus.CreateObject("Brick", "Blue Kryptonite", "Weakens bizarre characters", "Blue Kryptonite", "Blue Kryptonite", (Instance) =>
            {
                Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Glass");
                Instance.AddComponent<BlueKryptonite>();

                ModAPI.CreateLight(Instance.transform, Color.blue, 3, 1);
            }, "1");

            ModAPIPlus.CreateObject("Brick", "Platinum Kryptonite", "Gives anyone the abilities of a kryptonian, and can restore kryptonian's abilities", "Platinum Kryptonite", "Platinum Kryptonite", (Instance) =>
            {
                Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Glass");
                Instance.AddComponent<PlatinumKryptonite>();

                ModAPI.CreateLight(Instance.transform, Color.white, 3, 1);
            }, "1");

            ModAPIPlus.CreateObject("Brick", "Pink Kryptonite", "Makes superman gay", "Pink Kryptonite", "Pink Kryptonite", (Instance) =>
            {
                Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Glass");
                Instance.AddComponent<PinkKryptonite>();

                ModAPI.CreateLight(Instance.transform, Color.magenta, 3, 1);
            }, "1");

            ModAPIPlus.CreateObject("Blaster", "Superman Doll", "shoots lasers like superman", "Superman Doll", "Superman Doll", (Instance) =>
            {
                Destroy(Instance.GetComponent<Collider2D>());
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1;
                Instance.FixColliders();
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Superman Doll.png", 2);
                Instance.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

                foreach (Transform item in Instance.transform)
                {
                    if (item.gameObject.name.Contains("light") || item.gameObject.name.Contains("glow"))
                        GameObject.Destroy(item.gameObject);
                }

                var firearm = Instance.GetComponent<FirearmBehaviour>();
                var blaster = Instance.gameObject.AddComponent<BlasterBehaviour>();

                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.2f;
                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 20;
            }, "1");

            ModAPIPlus.CreateObject("Pistol", "Toy Soldier", "shoots real live rounds", "Toy Soldier", "Toy Soldier", (Instance) =>
            {

            }, "1");

            ModAPIPlus.CreateObject("Sticky Grenade", "Clock Bomb", "boom", "Clock Bomb", "Clock Bomb", (Instance) =>
            {
                Instance.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Light.png");
                Instance.transform.GetChild(0).localPosition = Vector3.zero;
                Instance.transform.GetChild(0).localScale = Vector3.one;

                Instance.transform.GetChild(0).localPosition = Vector3.zero;
                Instance.transform.GetChild(0).localScale = Vector3.one;

                Instance.GetComponent<StickyGrenadeBehaviour>().Explosive.DismemberChance = 0;
                Instance.GetComponent<StickyGrenadeBehaviour>().Explosive.ShotExplodeChance = 0.001f;
                Instance.GetComponent<StickyGrenadeBehaviour>().Explosive.ImpactForceThreshold = 5;

                Destroy(Instance.GetComponent<Collider2D>());
                Instance.AddComponent<CircleCollider2D>().radius = 0.2f;
                Instance.GetComponent<CircleCollider2D>().offset = new Vector2(-0.02f, 0);

                Instance.GetComponent<Rigidbody2D>().angularDrag = 0.1f;

                if (Instance.transform.localScale.x > 0)
                    Instance.transform.localScale = Vector3.one * 1.0f;
                else
                    Instance.transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);

            }, "1");

            ModAPIPlus.CreateObject("Baseball Bat", "Hawkgirl Mace", "knocks back enemies with lethal force", "Hawkgirl Mace", "Hawkgirl Mace", (Instance) =>
            {
                Instance.AddComponent<FighterObject>();
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.5f;
                Instance.GetComponent<PhysicalBehaviour>().Properties = PhysicalProperty.Rod;
            }, "1");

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
                            new GameObject("SettingsMenu").AddComponent<SettingsMenu>();
                        }

                        Destroy(Instance);
                    }
                }
            );

            ModAPI.Register<AlternateMouseActivator>();
            ModAPI.Register<CategoryButtonEditor>();
        }
    }

    public class ScreenShot : MonoBehaviour
    {
        public KeyCode captureKey = KeyCode.F1;
        public int targetMaxResolution = 2048;
        public float padding = 0.2f;           
        public int defaultPPU = 256;           

        public void Update()
        {
            if (Input.GetKeyDown(captureKey))
            {
                CaptureSelection();
            }
        }

        private void CaptureSelection()
        {
            var selected = SelectionController.Main.SelectedObjects;
            if (selected == null || selected.Count == 0)
            {
                UISoundBehaviour.Main.Error();
                DialogBoxManager.Notification("Select at least one object to screenshot!!");
                return;
            }

            int maxDim = targetMaxResolution;
            float worldPadding = padding;
            int targetPpu = defaultPPU;
            try { maxDim = Mathf.Clamp(Settings.main.Get<int>("ScreenshotMaxRes"), 32, 16384); } catch { }
            try { worldPadding = Mathf.Max(0f, Settings.main.Get<float>("ScreenshotPadding")); } catch { }
            try { targetPpu = Mathf.Clamp(Settings.main.Get<int>("ScreenshotPPU"), 16, 4096); } catch { }

            var spriteRenderers = new List<SpriteRenderer>();
            foreach (var pb in selected)
            {
                if (!pb || !pb.gameObject.activeInHierarchy) continue;
                pb.GetComponentsInChildren(true, spriteRenderers);
            }

            spriteRenderers = spriteRenderers
                .Where(sr => sr && sr.enabled && sr.gameObject.activeInHierarchy && sr.sprite != null &&
                             (sr.gameObject.layer == Layers.Objects || sr.gameObject.layer == Layers.Debris))
                .ToList();

            if (spriteRenderers.Count == 0)
            {
                UISoundBehaviour.Main.Error();
                DialogBoxManager.Notification("No visible sprites on the selected objects!");
                return;
            }

            Bounds bounds = spriteRenderers[0].bounds;
            for (int i = 1; i < spriteRenderers.Count; i++)
            {
                bounds.Encapsulate(spriteRenderers[i].bounds);
            }
            bounds.Expand(worldPadding);

            int width = Mathf.Max(1, Mathf.CeilToInt(bounds.size.x * targetPpu));
            int height = Mathf.Max(1, Mathf.CeilToInt(bounds.size.y * targetPpu));

            int largest = Mathf.Max(width, height);
            float scale = 1f;
            if (largest > maxDim)
            {
                scale = (float)maxDim / largest;
                width = Mathf.Max(1, Mathf.RoundToInt(width * scale));
                height = Mathf.Max(1, Mathf.RoundToInt(height * scale));
            }

            float finalPpu = width / Mathf.Max(0.0001f, bounds.size.x);

            var originalLayers = new Dictionary<Transform, int>(256);
            void PushToThumbnail(Transform t)
            {
                if (!t) return;
                if (!originalLayers.ContainsKey(t))
                    originalLayers[t] = t.gameObject.layer;
                t.gameObject.layer = Layers.Thumbnail;
                for (int i = 0; i < t.childCount; i++) PushToThumbnail(t.GetChild(i));
            }
            foreach (var pb in selected)
            {
                if (pb && pb.gameObject) PushToThumbnail(pb.transform);
            }

            var camga = new GameObject("shootcamera");
            var cam = camga.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.cullingMask = 1 << Layers.Thumbnail;
            cam.allowHDR = false;
            cam.allowMSAA = false;
            cam.nearClipPlane = -1000f;
            cam.farClipPlane = 1000f;

            float halfPixelWorld = 0.5f / finalPpu;
            cam.transform.position = new Vector3(bounds.center.x, bounds.center.y, -50f);
            cam.orthographicSize = bounds.extents.y + halfPixelWorld;

            RenderTexture rendtex = null;
            Texture2D tex = null;
            var prevActive = RenderTexture.active;

            try
            {
                rendtex = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
                {
                    antiAliasing = 1,
                    filterMode = FilterMode.Point
                };

                cam.targetTexture = rendtex;
                RenderTexture.active = rendtex;
                GL.Clear(true, true, new Color(0, 0, 0, 0));
                cam.Render();

                tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Point;
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply();
            }
            finally
            {
                foreach (var kv in originalLayers)
                {
                    if (kv.Key) kv.Key.gameObject.layer = kv.Value;
                }

                cam.targetTexture = null;
                
                RenderTexture.active = prevActive;
                if (rendtex) Destroy(rendtex);
                if (camga) Destroy(camga);
            }

            var sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), finalPpu);

            ModAPI.CreatePhysicalObject("sceernshot obj", sprite);
        }
    }

    public class BigBlast : Power, Messages.IUse
    {
        public PersonBehaviour person;
        public Color color;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon, Color colo)
        {
            var power = TargetLimb.gameObject.AddComponent<BigBlast>();
            power.Name = "Big blast";
            power.Description = "A big EMP blast that shocks nearby people, causing them to convulse. \n activate with E";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Body;
            power.person = Person;
            power.color = colo;
            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled == false)
                return;

            var emp = Instantiate(ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect);
            Mod.ModAPIPlus.SetPFXColors(ModAPI.CreateParticleEffect(ParticleEffects.BigExplosion, transform.position), color);
            emp.transform.position = transform.position;
            var main = emp.GetComponent<ParticleSystem>().main;
            main.startColor = color;
            emp.transform.GetChild(0).GetComponent<ParticleSystem>().startColor = color;

            StartCoroutine(PhotonEngage());
        }

        IEnumerator PhotonEngage()
        {
            Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, 10);

            foreach (var col in cols)
            {
                if (col.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (limb.Person != person)
                    {
                        limb.Person.OverridePoseIndex = 1;
                        limb.Person.ShockLevel = 100;
                        int rand = UnityEngine.Random.Range(0, 100);
                        if (rand == 1)
                        {
                            limb.Person.SeizureTime = rand;
                        }
                    }
                }
            }

            var colliders = Physics2D.OverlapCircleAll(transform.position, 20f);

            foreach (var collider in colliders)
            {
                if (!collider.attachedRigidbody)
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

                }
                else if (limb == null)
                {
                    collider.attachedRigidbody?.AddForce((collider.transform.position - transform.position).normalized * 35f / Mathf.Clamp(Vector2.Distance(transform.position, transform.position), 0.1f, 100));
                }

            }

            yield return new WaitForSeconds(2);

            foreach (var col in cols)
            {
                if (col.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (limb.Person != person)
                        limb.Person.OverridePoseIndex = -1;
                }
            }
        }
    }

    public class CosmicBeam : Power, Mod.ModAPIPlus.IUse2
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
            power.Description = "A powerful beam of cosmic energy that can blast through enemies and objects. \n activate with custom activation key (typically H)";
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

        public void Use2()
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

                    hit.rigidbody.velocity += (Vector2)(-transform.up * 15);

                    foreach (var particlesystem in effect.GetComponentsInChildren<ParticleSystem>())
                        particlesystem.startColor = color;

                    if (hit.collider.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        limb.SkinMaterialHandler.AddDamagePoint(DamageType.Stab, hit.point, UnityEngine.Random.Range(2, 12));
                        limb.Crush();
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

    public class PinkKryptonite : MonoBehaviour
    {
        private GameObject hitbox;

        private void Start()
        {
            hitbox = new GameObject("kryptonite hitbox", typeof(SpriteRenderer), typeof(KryptoniteTrigger));
            hitbox.transform.SetParent(transform);
            hitbox.transform.localPosition = Vector3.zero;
            hitbox.transform.localScale = Vector3.one;
            hitbox.layer = 9;
            var rb = hitbox.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;
            hitbox.GetComponent<SpriteRenderer>().sprite = Mod.DoomForcefieldSprite;
            hitbox.GetComponent<SpriteRenderer>().color = Color.clear;
            hitbox.AddComponent<CircleCollider2D>();
            hitbox.GetComponent<CircleCollider2D>().isTrigger = true;
        }

        public class KryptoniteTrigger : MonoBehaviour
        {
            public bool Enabled = true;
            public List<PersonBehaviour> alreadyEffected = new List<PersonBehaviour>();

            public void OnTriggerEnter2D(Collider2D col)
            {
                if (!Enabled) return;
                if (col.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    var person = limb.Person;
                    if (!person.gameObject.GetComponent<Kryptonian>() || alreadyEffected.Contains(person)) return;
                    alreadyEffected.Add(person);
                    if (person.TryGetComponent<TextureMenu>(out var tex))
                    {
                        tex.Buttons.FirstOrDefault(x => x.name == "Pink Kryptonite")?.GetComponent<Button>().onClick.Invoke();
                        tex.ChangeTexture(tex.SelectedSkin);
                    }

                    ModAPI.Notify("<color=#eb34c9>Pink Kryptonite has made " + person.name + " attracted to men!");
                }
            }

            public void OnTriggerExit2D(Collider2D col)
            {
                if (col.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    var person = limb.Person;
                    if (!person.gameObject.GetComponent<Kryptonian>()) return;
                    StartCoroutine(UnGay(person));
                }
            }

            public IEnumerator UnGay(PersonBehaviour person)
            {
                yield return new WaitForSeconds(10f);

                alreadyEffected.Remove(person);
            }
        }
    }

    public class PlatinumKryptonite : MonoBehaviour, Messages.IOnGripped
    {
        public void OnGripped(GripBehaviour grip)
        {
            if (grip.transform.root.GetComponent<Kryptonian>())
            {
                foreach (Power powers in grip.transform.root.gameObject.GetComponents<Power>()) powers.EnablePower();

                foreach (var limbs in grip.transform.root.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.ImmuneToDamage = true;
                    limbs.CirculationBehaviour.ImmuneToDamage = true;
                    limbs.PhysicalBehaviour.BulletPenetration = false;
                    limbs.PhysicalBehaviour.ReflectsLasers = true;
                    limbs.BloodMuscleStrengthRatio = 0;

                    foreach (Power powers in limbs.GetComponents<Power>()) powers.EnablePower();
                }
            }
            else
            {
                var Instance = grip.transform.root.gameObject;
                Instance.AddComponent<Kryptonian>();
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, null).EnablePower();
                Fighter.SetPower(person, null).EnablePower();
                SpeedHealing.SetPower(person, null).EnablePower();
                person.GetComponent<SpeedHealing>().immortal = true;
                FreezeBreath.SetPower(person, person.Limbs[0], null);

                Flight.SetPower(person, person.Limbs[1], null);
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                Laserbeam.SetPower(person, person.Limbs[0], null);
                person.Limbs[0].GetComponent<Laserbeam>().EnablePower();
            }
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.relativeVelocity.magnitude > 5)
            {
                if (col.transform.root.GetComponent<Kryptonian>())
                {
                    foreach (Power powers in col.transform.root.gameObject.GetComponents<Power>()) powers.EnablePower();

                    foreach (var limbs in col.transform.root.GetComponent<PersonBehaviour>().Limbs)
                    {
                        limbs.ImmuneToDamage = true;
                        limbs.CirculationBehaviour.ImmuneToDamage = true;
                        limbs.PhysicalBehaviour.BulletPenetration = false;
                        limbs.PhysicalBehaviour.ReflectsLasers = true;
                        limbs.BloodMuscleStrengthRatio = 0;

                        foreach (Power powers in limbs.GetComponents<Power>()) powers.EnablePower();
                    }
                }
                else
                {
                    var Instance = col.transform.root.gameObject;
                    Instance.AddComponent<Kryptonian>();
                    var person = Instance.GetComponent<PersonBehaviour>();
                    SuperMass.SetPower(person, null).EnablePower();
                    Fighter.SetPower(person, null).EnablePower();
                    SpeedHealing.SetPower(person, null).EnablePower();
                    person.GetComponent<SpeedHealing>().immortal = true;
                    FreezeBreath.SetPower(person, person.Limbs[0], null);

                    Flight.SetPower(person, person.Limbs[1], null);
                    person.Limbs[1].GetComponent<Flight>().EnablePower();

                    Laserbeam.SetPower(person, person.Limbs[0], null);
                    person.Limbs[0].GetComponent<Laserbeam>().EnablePower();
                }
            }
        }
    }

    public class FighterObject : MonoBehaviour
    {
        public float strength = 1;
        public bool Shake = false;

        public void OnCollisionEnter2D(Collision2D col)
        {
            float magnitude = col.relativeVelocity.magnitude;

            if (col.relativeVelocity.magnitude > 2)
            {
                if (Shake)
                    CameraShakeBehaviour.main.Shake(col.relativeVelocity.magnitude * 0.1f, col.contacts[0].point, 1);

                ModAPI.CreateParticleEffect("Vapor", col.contacts[0].point);

                float clampedImpact = Mathf.Min(magnitude, 2f);
                col.rigidbody.AddForce(GetComponent<Rigidbody2D>().velocity * clampedImpact * 0.01f * strength, ForceMode2D.Impulse);

                if (col.collider.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    limb.Damage(col.relativeVelocity.magnitude * strength);
                }
            }

        }
    }

    public class FireBreath : Power
    {
        private GameObject obj;
        private ParticleSystem ps;
        private PhysicalBehaviour phys;
        private bool active;
        private AudioSource audioSource;
        private Vector3 initialScale;
        private Coroutine growRoutine = null;
        private Coroutine soundRoutine = null;

        public static Power SetPower(PersonBehaviour person, LimbBehaviour limb, Sprite icon)
        {
            var power = limb.gameObject.AddComponent<FireBreath>();
            power.Name = "Fire Breath";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;
            return power;
        }

        public void OnDestroy() => Destroy(obj);

        public override void DisablePower()
        {
            ps.Stop();
            base.DisablePower();
        }

        public override void Start()
        {
            obj = Instantiate(ModAPI.FindSpawnable("Flamethrower").Prefab.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject, transform.position, transform.rotation);
            obj.transform.localScale = new Vector3(obj.transform.localScale.x * Mathf.Sign(transform.lossyScale.x), obj.transform.localScale.y);
            initialScale = obj.transform.localScale;
            obj.AddComponent<ParticleCollision>().root = transform.root;
            Destroy(obj.transform.Find("FlamethrowerVFX").gameObject);
            ps = obj.GetComponent<ParticleSystem>();
            ps.loop = true;
            ps.Stop();
            ps.emissionRate = 15;
            ps.gravityModifier = 0f;
            ps.startSpeed = 0.5f;

            var collisionModule = ps.collision;
            collisionModule.sendCollisionMessages = true;

            phys = GetComponent<PhysicalBehaviour>();

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.loop = true;
            audioSource.clip = Mod.windLoop;
            if (!gameObject.GetComponent<AudioSourceTimeScaleBehaviour>())
                gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();

            base.Start();
        }

        public void Use()
        {
            if (!active && Enabled)
            {
                active = true;
                ps.Play();
                audioSource.Play();
                obj.transform.localScale = Vector3.zero;
                growRoutine = StartCoroutine(Grow());
                if (soundRoutine != null)
                {
                    StopCoroutine(soundRoutine);
                    soundRoutine = null;
                }
            }
        }

        private IEnumerator Grow()
        {
            float size = 0;
            while (size <= 1)
            {
                size += 0.05f;
                obj.transform.localScale = initialScale * size;
                audioSource.volume = size;
                yield return new WaitForSeconds(0.025f);
            }

            obj.transform.localScale = initialScale;
            audioSource.volume = 1;
        }

        private IEnumerator StopSound()
        {
            float volume = audioSource.volume;
            while (volume >= 0)
            {
                volume -= 0.05f;
                audioSource.volume = volume;
                yield return new WaitForSeconds(0.01f);
            }

            audioSource.volume = 0;
            audioSource.Stop();
            soundRoutine = null;
        }

        private void Stop()
        {
            active = false;
            ps.Stop();
            if (growRoutine != null)
            {
                StopCoroutine(growRoutine);
                growRoutine = null;
            }

            if (soundRoutine != null)
            {
                StopCoroutine(soundRoutine);
                soundRoutine = null;
            }
            soundRoutine = StartCoroutine(StopSound());
        }

        public void Update()
        {
            if (!active || !Enabled) return;
            else if (!active && !Enabled) Stop();

            if (active && (InputSystem.Up("activateDirect") || !SelectionController.Main.SelectedObjects.Contains(phys)))
            {
                Stop();
            }

            if (active && !ps.isPlaying)
            {
                ps.Play();
            }
            else if (!active)
            {
                Stop();
            }

            obj.transform.position = transform.position + (transform.root.transform.localScale.x > 0 ? transform.right : -transform.right) * Mathf.Sign(transform.lossyScale.x) / 6f + -transform.up / 10;
            obj.transform.rotation = transform.rotation;
        }

        private class ParticleCollision : MonoBehaviour
        {
            public Transform root;

            public void OnParticleCollision(GameObject col)
            {
                if (col.transform.root != root && col.gameObject.TryGetComponent<PhysicalBehaviour>(out var phys))
                {
                    phys.Ignite();
                    phys.Temperature += 25;
                }
            }
        }
    }

    public class FreezeBreath : Power
    {
        private GameObject obj;
        private ParticleSystem ps;
        private PhysicalBehaviour phys;
        private bool active;
        private AudioSource audioSource;
        private Vector3 initialScale;
        private Coroutine growRoutine = null;
        private Coroutine soundRoutine = null;

        public static Power SetPower(PersonBehaviour person, LimbBehaviour limb, Sprite icon)
        {
            var power = limb.gameObject.AddComponent<FreezeBreath>();
            power.Name = "Freeze Breath";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;
            return power;
        }

        public void OnDestroy() => Destroy(obj);

        public override void DisablePower()
        {
            ps.Stop();
            base.DisablePower();
        }

        public override void Start()
        {
            obj = Instantiate(ModAPI.FindSpawnable("Flamethrower").Prefab.GetComponent<FlamethrowerBehaviour>().particlePrefab.gameObject, transform.position, transform.rotation);
            obj.transform.localScale = new Vector3(obj.transform.localScale.x * Mathf.Sign(transform.lossyScale.x), obj.transform.localScale.y);
            initialScale = obj.transform.localScale;
            obj.AddComponent<ParticleCollision>().root = transform.root;
            Destroy(obj.transform.Find("FlamethrowerVFX").gameObject);
            ps = obj.GetComponent<ParticleSystem>();
            ps.loop = true;
            ps.Stop();
            ps.emissionRate = 15;
            ps.gravityModifier = 0f;
            ps.startSpeed = 0.5f;

            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = false;

            var mainModule = ps.main;
            mainModule.startColor = new Color(0.25f, 0.5f, 0.75f, 0.1f);

            var collisionModule = ps.collision;
            collisionModule.sendCollisionMessages = true;

            phys = GetComponent<PhysicalBehaviour>();

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.loop = true;
            audioSource.clip = Mod.windLoop;
            if (!gameObject.GetComponent<AudioSourceTimeScaleBehaviour>())
                gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();

            base.Start();
        }

        public void Use()
        {
            if (!active && Enabled)
            {
                active = true;
                ps.Play();
                audioSource.Play();
                obj.transform.localScale = Vector3.zero;
                growRoutine = StartCoroutine(Grow());
                if (soundRoutine != null)
                {
                    StopCoroutine(soundRoutine);
                    soundRoutine = null;
                }
            }
        }

        private IEnumerator Grow()
        {
            float size = 0;
            while (size <= 1)
            {
                size += 0.05f;
                obj.transform.localScale = initialScale * size;
                audioSource.volume = size;
                yield return new WaitForSeconds(0.025f);
            }

            obj.transform.localScale = initialScale;
            audioSource.volume = 1;
        }

        private IEnumerator StopSound()
        {
            float volume = audioSource.volume;
            while (volume >= 0)
            {
                volume -= 0.05f;
                audioSource.volume = volume;
                yield return new WaitForSeconds(0.01f);
            }

            audioSource.volume = 0;
            audioSource.Stop();
            soundRoutine = null;
        }

        private void Stop()
        {
            active = false;
            ps.Stop();
            if (growRoutine != null)
            {
                StopCoroutine(growRoutine);
                growRoutine = null;
            }

            if (soundRoutine != null)
            {
                StopCoroutine(soundRoutine);
                soundRoutine = null;
            }
            soundRoutine = StartCoroutine(StopSound());
        }

        public void Update()
        {
            if (!active || !Enabled) return;
            else if (!active && !Enabled) Stop();

            if (active && (InputSystem.Up("activateDirect") || !SelectionController.Main.SelectedObjects.Contains(phys)))
            {
                Stop();
            }

            if (active && !ps.isPlaying)
            {
                ps.Play();
            }
            else if (!active)
            {
                Stop();
            }

            obj.transform.position = transform.position + (transform.root.transform.localScale.x > 0 ? transform.right : -transform.right) * Mathf.Sign(transform.lossyScale.x) / 6f + -transform.up / 10;
            obj.transform.rotation = transform.rotation;
        }

        private class ParticleCollision : MonoBehaviour
        {
            public Transform root;

            public void OnParticleCollision(GameObject col)
            {
                if (col.transform.root != root && col.gameObject.TryGetComponent<PhysicalBehaviour>(out var phys))
                {
                    phys.Temperature -= 25;
                }
            }
        }
    }

    public class Kryptonian : MonoBehaviour {}

    public class Kryptonite : MonoBehaviour
    {
        private GameObject hitbox;

        private void Start()
        {
            hitbox = new GameObject("kryptonite hitbox", typeof(SpriteRenderer), typeof(KryptoniteTrigger));
            hitbox.transform.SetParent(transform);
            hitbox.transform.localPosition = Vector3.zero;
            hitbox.transform.localScale = Vector3.one;
            hitbox.layer = 9;
            var rb = hitbox.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;
            hitbox.GetComponent<SpriteRenderer>().sprite = Mod.DoomForcefieldSprite;
            hitbox.GetComponent<SpriteRenderer>().color = Color.clear;
            hitbox.AddComponent<CircleCollider2D>();
            hitbox.GetComponent<CircleCollider2D>().isTrigger = true;
        }

        public class KryptoniteTrigger : MonoBehaviour
        {
            private const float POWER_REMOVAL_TIME = 10f;
            public bool Enabled = true;

            private Dictionary<PersonBehaviour, int> kryptonianLimbCount = new Dictionary<PersonBehaviour, int>();
            private Dictionary<PhysicalBehaviour, PhysicalProperties> ogProperties = new Dictionary<PhysicalBehaviour, PhysicalProperties>();

            public void OnTriggerEnter2D(Collider2D col)
            {
                if (!Enabled) return;
                if (col.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    var person = limb.Person;
                    if (!person.gameObject.GetComponent<Kryptonian>()) return;

                    if (!kryptonianLimbCount.ContainsKey(person))
                    {
                        kryptonianLimbCount[person] = 0;

                        foreach (Power powers in person.gameObject.GetComponents<Power>()) powers.DisablePower();

                        foreach (var limbs in person.Limbs)
                        {
                            limbs.ImmuneToDamage = false;
                            limbs.CirculationBehaviour.ImmuneToDamage = false;
                            limbs.PhysicalBehaviour.BulletPenetration = true;
                            limbs.PhysicalBehaviour.ReflectsLasers = false;
                            ogProperties[limbs.PhysicalBehaviour] = limbs.PhysicalBehaviour.Properties;

                            limbs.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                            foreach (Power powers in limbs.GetComponents<Power>()) powers.DisablePower();
                        }
                    }

                    kryptonianLimbCount[person]++;
                }
            }

            public void OnTriggerExit2D(Collider2D col)
            {
                if (!Enabled) return;
                if (col.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    var person = limb.Person;
                    if (!kryptonianLimbCount.ContainsKey(person)) return;

                    kryptonianLimbCount[person]--;

                    if (kryptonianLimbCount[person] <= 0)
                    {
                        kryptonianLimbCount.Remove(person);
                        StartCoroutine(EnablePowers(person, POWER_REMOVAL_TIME));
                    }
                }
            }

            private IEnumerator EnablePowers(PersonBehaviour person, float delay)
            {
                yield return new WaitForSeconds(delay);

                if (person.Limbs[0].Health <= 0) yield break;

                foreach (Power powers in person.gameObject.GetComponents<Power>())  powers.EnablePower();

                foreach (var limbs in person.Limbs)
                {
                    limbs.ImmuneToDamage = true;
                    limbs.CirculationBehaviour.ImmuneToDamage = true;
                    limbs.PhysicalBehaviour.BulletPenetration = false;
                    limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if(ogProperties[limbs.PhysicalBehaviour])
                        limbs.PhysicalBehaviour.Properties = ogProperties[limbs.PhysicalBehaviour];
                    ogProperties[limbs.PhysicalBehaviour] = null;
                    limbs.BloodMuscleStrengthRatio = 0;

                    foreach (Power powers in limbs.GetComponents<Power>()) powers.EnablePower();
                }
            }

            public void Update()
            {
                if (!Enabled) return;
                foreach (var kvp in kryptonianLimbCount)
                {
                    PersonBehaviour person = kvp.Key;
                    float distance1 = Vector2.Distance(transform.position, person.Limbs[0].transform.position);
                    float maxRange = GetComponent<CircleCollider2D>().radius * transform.lossyScale.x;

                    float val = Time.deltaTime * 10 * (1-(Mathf.Clamp01(distance1 / maxRange)));
                    person.PainLevel += val;
                    person.ShockLevel += val;
                    person.Consciousness -= val / 10;

                    foreach (var limb in person.Limbs)
                    {
                        float distance2 = Vector2.Distance(transform.position, limb.transform.position);
                        float range = Mathf.Clamp01(distance2 / maxRange);

                        limb.Health -= 10 * Time.deltaTime * (1-range);
                        limb.BloodMuscleStrengthRatio = 0;
                    }
                }
            }
        }
    }

    public class CloneKryptonian : MonoBehaviour {}

    public class BlueKryptonite : MonoBehaviour
    {
        private GameObject hitbox;

        private void Start()
        {
            hitbox = new GameObject("BlueKryptonite hitbox", typeof(SpriteRenderer), typeof(BlueKryptoniteTrigger));
            hitbox.transform.SetParent(transform);
            hitbox.transform.localPosition = Vector3.zero;
            hitbox.transform.localScale = Vector3.one;
            hitbox.layer = 9;
            var rb = hitbox.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;
            hitbox.GetComponent<SpriteRenderer>().sprite = Mod.DoomForcefieldSprite;
            hitbox.GetComponent<SpriteRenderer>().color = Color.clear;
            hitbox.AddComponent<CircleCollider2D>();
            hitbox.GetComponent<CircleCollider2D>().isTrigger = true;
        }

        public class BlueKryptoniteTrigger : MonoBehaviour
        {
            private const float POWER_REMOVAL_TIME = 10f;
            public bool Enabled = true;

            private Dictionary<PersonBehaviour, int> CloneKryptonianLimbCount = new Dictionary<PersonBehaviour, int>();
            private Dictionary<PhysicalBehaviour, PhysicalProperties> ogProperties = new Dictionary<PhysicalBehaviour, PhysicalProperties>();

            public void OnTriggerEnter2D(Collider2D col)
            {
                if (!Enabled) return;
                if (col.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    var person = limb.Person;
                    if (!person.gameObject.GetComponent<CloneKryptonian>()) return;

                    if (!CloneKryptonianLimbCount.ContainsKey(person))
                    {
                        CloneKryptonianLimbCount[person] = 0;

                        foreach (Power powers in person.gameObject.GetComponents<Power>()) powers.DisablePower();

                        foreach (var limbs in person.Limbs)
                        {
                            limbs.ImmuneToDamage = false;
                            limbs.CirculationBehaviour.ImmuneToDamage = false;
                            limbs.PhysicalBehaviour.BulletPenetration = true;
                            limbs.PhysicalBehaviour.ReflectsLasers = false;
                            ogProperties[limbs.PhysicalBehaviour] = limbs.PhysicalBehaviour.Properties;

                            limbs.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                            foreach (Power powers in limbs.GetComponents<Power>()) powers.DisablePower();
                        }
                    }

                    CloneKryptonianLimbCount[person]++;
                }
            }

            public void OnTriggerExit2D(Collider2D col)
            {
                if (!Enabled) return;
                if (col.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    var person = limb.Person;
                    if (!CloneKryptonianLimbCount.ContainsKey(person)) return;

                    CloneKryptonianLimbCount[person]--;

                    if (CloneKryptonianLimbCount[person] <= 0)
                    {
                        CloneKryptonianLimbCount.Remove(person);
                        StartCoroutine(EnablePowers(person, POWER_REMOVAL_TIME));
                    }
                }
            }

            private IEnumerator EnablePowers(PersonBehaviour person, float delay)
            {
                yield return new WaitForSeconds(delay);

                if (person.Limbs[0].Health <= 0) yield break;

                foreach (Power powers in person.gameObject.GetComponents<Power>())  powers.EnablePower();

                foreach (var limbs in person.Limbs)
                {
                    limbs.ImmuneToDamage = true;
                    limbs.CirculationBehaviour.ImmuneToDamage = true;
                    limbs.PhysicalBehaviour.BulletPenetration = false;
                    limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if(ogProperties[limbs.PhysicalBehaviour])
                        limbs.PhysicalBehaviour.Properties = ogProperties[limbs.PhysicalBehaviour];
                    ogProperties[limbs.PhysicalBehaviour] = null;
                    limbs.BloodMuscleStrengthRatio = 0;

                    foreach (Power powers in limbs.GetComponents<Power>()) powers.EnablePower();
                }
            }

            public void Update()
            {
                if (!Enabled) return;
                foreach (var kvp in CloneKryptonianLimbCount)
                {
                    PersonBehaviour person = kvp.Key;
                    float distance1 = Vector2.Distance(transform.position, person.Limbs[0].transform.position);
                    float maxRange = GetComponent<CircleCollider2D>().radius * transform.lossyScale.x;

                    float val = Time.deltaTime * 10 * (1-(Mathf.Clamp01(distance1 / maxRange)));
                    person.PainLevel += val;
                    person.ShockLevel += val;
                    person.Consciousness -= val / 10;

                    foreach (var limb in person.Limbs)
                    {
                        float distance2 = Vector2.Distance(transform.position, limb.transform.position);
                        float range = Mathf.Clamp01(distance2 / maxRange);

                        limb.Health -= 10 * Time.deltaTime * (1-range);
                        limb.BloodMuscleStrengthRatio = 0;
                    }
                }
            }
        }
    }

    public class KryptoniteKnife : MonoBehaviour, Messages.ILodged, Messages.IDislodged
    {
        private const float POWER_REMOVAL_TIME = 10f;

        private PersonBehaviour lodgedPerson = null;
        private Dictionary<PhysicalBehaviour, PhysicalProperties> ogProperties = new Dictionary<PhysicalBehaviour, PhysicalProperties>();

        private Coroutine reenableCoroutine = null;

        public void Lodged(Stabbing stabbing)
        {
            PhysicalBehaviour victim = stabbing.victim;
            var person = victim.transform.root.GetComponent<PersonBehaviour>();

            if (!person.gameObject.GetComponent<Kryptonian>()) return;

            lodgedPerson = person;

            foreach (Power powers in person.gameObject.GetComponents<Power>()) powers.DisablePower();

            foreach (var limb in person.Limbs)
            {
                limb.ImmuneToDamage = false;
                limb.CirculationBehaviour.ImmuneToDamage = false;
                limb.PhysicalBehaviour.BulletPenetration = true;
                limb.PhysicalBehaviour.ReflectsLasers = false;

                ogProperties[limb.PhysicalBehaviour] = limb.PhysicalBehaviour.Properties;
                limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                foreach (Power powers in limb.GetComponents<Power>()) powers.DisablePower();
            }

            if (reenableCoroutine != null)
            {
                StopCoroutine(reenableCoroutine);
                reenableCoroutine = null;
            }
        }

        public void Dislodged(PhysicalBehaviour.Penetration penetration)
        {
            if (reenableCoroutine != null) StopCoroutine(reenableCoroutine);

            reenableCoroutine = StartCoroutine(ReEnablePowersAfterDelay(lodgedPerson, POWER_REMOVAL_TIME));

            lodgedPerson = null;
        }

        private IEnumerator ReEnablePowersAfterDelay(PersonBehaviour person, float delay)
        {
            yield return new WaitForSeconds(delay);

            if (person.Limbs[0].Health <= 0) yield break; 

            foreach (Power powers in person.gameObject.GetComponents<Power>()) powers.EnablePower();

            foreach (var limb in person.Limbs)
            {
                limb.ImmuneToDamage = true;
                limb.CirculationBehaviour.ImmuneToDamage = true;
                limb.PhysicalBehaviour.BulletPenetration = false;
                limb.PhysicalBehaviour.ReflectsLasers = true;
                limb.PhysicalBehaviour.Properties = ogProperties[limb.PhysicalBehaviour];
                ogProperties[limb.PhysicalBehaviour] = null;
                limb.BloodMuscleStrengthRatio = 0;

                foreach (Power powers in limb.GetComponents<Power>()) powers.EnablePower();
            }
        }

        private void Update()
        {
            if (lodgedPerson == null) return;

            foreach (var limb in lodgedPerson.Limbs)
            {
                limb.Health -= 10 * Time.deltaTime;
                limb.BloodMuscleStrengthRatio = 0;
            }

            float val = 10 * Time.deltaTime;
            lodgedPerson.PainLevel += val;
            lodgedPerson.ShockLevel += val;
            lodgedPerson.Consciousness -= val / 10; 
        }
    }

    public class GreenBeam : Power
    {
        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<GreenBeam>();
            power.Name = "Green Beam";
            power.icon = icon;
            power.person = Person;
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

        public PersonBehaviour person;

        AudioSource Source;
        bool doingTransition = false;
        bool Lasering = false;

        RaycastHit2D hit;
        LineRenderer line;
        SpriteRenderer sr;
        LightSprite ls;

        public override void Start()
        {
            sr = GetComponent<SpriteRenderer>();

            line = gameObject.GetOrAddComponent<LineRenderer>();
            Color color = new Color(0, 1, 0, 0.25f);
            line.startColor = color;
            line.endColor = color;
            line.startWidth = 0.025f;
            line.endWidth = 0.1f;
            line.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));

            line.material.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            line.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            line.sortingLayerID = gameObject.GetComponent<SpriteRenderer>().sortingLayerID;
            line.positionCount = 20;
            line.enabled = false;
            line.numCapVertices = 5;

            ls = ModAPI.CreateLight(transform, color, 1, 0);
            ls.transform.localPosition -= transform.up * 0.21f;

            Source = gameObject.AddComponent<AudioSource>();
            Source.loop = true;
            Source.clip = Mod.Laser;
            if (!gameObject.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            }
            base.Start();
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled)
            {
                return;
            }

            if (!person.Braindead)
            {
                if (!doingTransition && !Lasering)
                {
                    ls.Brightness = 30;
                    Transition();
                }
                else if (!doingTransition)
                {
                    ls.Brightness = 0;
                    Source.Stop();
                    DoneTransition();
                }
            }
        }

        public override void DisablePower()
        {
            Source.Stop();
            DoneTransition();
            base.DisablePower();
        }

        public void Update()
        {
            if (!Enabled)
                return;

            if (Lasering && person.Braindead)
            {
                DoneTransition();
            }

            hit = Physics2D.Raycast(transform.position - (transform.up * 0.25f), -transform.up, 200000, LayerMask.GetMask(new string[] { "Objects", "Bounds" }));

            if (Lasering)
            {
                Vector3 start = transform.position + (transform.up * -0.2f * transform.lossyScale.y);
                Vector3 end = hit.point;

                float frequency = 2f;
                float amplitude = 0.075f;
                float speed = 5;

                for (int i = 0; i < 20; i++)
                {
                    float t = (float)i / 19;
                    Vector3 position = Vector3.Lerp(start, end, t);

                    float progress = Mathf.SmoothStep(0f, 1f, t);
                    float offset = Mathf.Sin(Time.time * speed + t * frequency * Mathf.PI) * amplitude * progress;

                    position += (transform.root.transform.localScale.x > 0 ? transform.right : -transform.right) * offset;
                    line.SetPosition(i, position);
                }
            }
        }

        public void FixedUpdate()
        {
            if (!Enabled)
                return;

            Vector2 hitPoint = hit.point;

            if (Lasering)
            {
                line.widthMultiplier = 1f + UnityEngine.Random.Range(-0.1f, 0.1f);
                if (hit.collider != null)
                {
                    var flash = ModAPI.CreateParticleEffect("Flash", hit.point);
                    foreach (var ps in flash.GetComponentsInChildren<ParticleSystem>())
                    {
                        ps.startColor = new Color(0, 1, 0, 0.25f);
                    }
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
                                rb.AddForce(direction, ForceMode2D.Impulse);
                            }
                        }
                    }
                    else
                    {
                        if (hit.collider.TryGetComponent<Rigidbody2D>(out var rb) && hit.collider.GetComponent<SpriteRenderer>())
                        {
                            Vector2 direction = (hit.point - (Vector2)transform.position).normalized;
                            rb.AddForce(direction, ForceMode2D.Impulse);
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
            ls.Brightness = 0;

            Source.Stop();
            line.enabled = false;
            Lasering = false;
            doingTransition = false;
        }
    }

    public class KryptoniteBeam : Power
    {
        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<KryptoniteBeam>();
            power.Name = "Kryptonite Beam";
            power.icon = icon;
            power.person = Person;
            power.targetLimb = TargettedLimb.Body;
            return power;
        }

        public PersonBehaviour person;

        AudioSource Source;
        bool doingTransition = false;
        bool Lasering = false;

        RaycastHit2D hit;
        LineRenderer line;
        SpriteRenderer sr;
        LightSprite ls;

        public override void Start()
        {
            sr = GetComponent<SpriteRenderer>();

            line = gameObject.GetOrAddComponent<LineRenderer>();
            Color color = new Color(0, 1, 0, 0.25f);
            line.startColor = color;
            line.endColor = color;
            line.startWidth = 0.05f;
            line.endWidth = 0.15f;
            line.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));
            line.material.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            line.sortingOrder = sr.sortingOrder + 1;
            line.sortingLayerID = sr.sortingLayerID;
            line.positionCount = 20;
            line.enabled = false;
            line.numCapVertices = 5;

            ls = ModAPI.CreateLight(transform, color, 1, 0);
            ls.transform.localPosition += Vector3.right / 10;

            Source = gameObject.AddComponent<AudioSource>();
            Source.loop = true;
            Source.clip = Mod.Laser;
            if (!gameObject.GetComponent<AudioSourceTimeScaleBehaviour>())
                gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();

            base.Start();
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled)
                return;

            if (!person.Braindead)
            {
                if (!doingTransition && !Lasering)
                {
                    ls.Brightness = 30;
                    Transition();
                }
                else if (!doingTransition)
                {
                    ls.Brightness = 0;
                    Source.Stop();
                    DoneTransition();
                }
            }
        }

        public override void DisablePower()
        {
            Source.Stop();
            DoneTransition();
            base.DisablePower();
        }

        public void Update()
        {
            if (!Enabled)
                return;

            if (Lasering && person.Braindead)
                DoneTransition();

            Vector2 origin = (Vector2)transform.position + (Vector2)(transform.right) * Mathf.Sign(transform.root.localScale.x) * 0.2f;
            Vector2 direction = (transform.right) * Mathf.Sign(transform.root.localScale.x);

            hit = Physics2D.Raycast(origin, direction, 200000, LayerMask.GetMask("Objects", "Bounds"));

            if (Lasering)
            {
                Vector3 start = origin;
                Vector3 end = hit.collider != null ? (Vector3)hit.point : (Vector3)origin + (Vector3)(direction * 200f);

                float frequency = 2f;
                float amplitude = 0.075f;
                float speed = 5;

                for (int i = 0; i < 20; i++)
                {
                    float t = (float)i / 19;
                    Vector3 position = Vector3.Lerp(start, end, t);
                    float progress = Mathf.SmoothStep(0f, 1f, t);
                    float offset = Mathf.Sin(Time.time * speed + t * frequency * Mathf.PI) * amplitude * progress;
                    position += Vector3.up * offset;
                    line.SetPosition(i, position);
                }
            }
        }

        public void FixedUpdate()
        {
            if (!Enabled)
                return;

            if (!Lasering)
                return;

            line.widthMultiplier = 1f + UnityEngine.Random.Range(-0.1f, 0.1f);

            if (hit.collider != null)
            {
                var flash = ModAPI.CreateParticleEffect("Flash", hit.point);
                foreach (var ps in flash.GetComponentsInChildren<ParticleSystem>())
                    ps.startColor = new Color(0, 1, 0, 0.25f);

                if (hit.collider.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (limb.Person != person && limb.Person.gameObject.GetComponent<Kryptonian>() != null)
                    {
                        limb.Damage(1f);
                        limb.PhysicalBehaviour.Temperature += 1f;
                        limb.SkinMaterialHandler.AddDamagePoint(DamageType.Blunt, hit.point, 10);

                        if (hit.collider.TryGetComponent<Rigidbody2D>(out var rb) && hit.collider.GetComponent<SpriteRenderer>())
                        {
                            Vector2 direction = (hit.point - (Vector2)transform.position).normalized;
                            rb.AddForce(direction, ForceMode2D.Impulse);
                        }

                        foreach (Power p in limb.Person.gameObject.GetComponents<Power>())
                            p.DisablePower();

                        foreach (var l in limb.Person.Limbs)
                        {
                            l.ImmuneToDamage = false;
                            l.CirculationBehaviour.ImmuneToDamage = false;
                            l.PhysicalBehaviour.BulletPenetration = true;
                            l.PhysicalBehaviour.ReflectsLasers = false;

                            foreach (Power pow in l.GetComponents<Power>())
                                pow.DisablePower();
                        }
                    }
                }
                else
                {
                    if (hit.collider.TryGetComponent<Rigidbody2D>(out var rb) && hit.collider.GetComponent<SpriteRenderer>())
                    {
                        Vector2 direction = (hit.point - (Vector2)transform.position).normalized;
                        rb.AddForce(direction, ForceMode2D.Impulse);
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
            ls.Brightness = 0;
            Source.Stop();
            line.enabled = false;
            Lasering = false;
            doingTransition = false;
        }
    }

    public class ThrusterHaver : MonoBehaviour, Messages.IUse
    {
        public bool InFlight = false;

        public PersonBehaviour person;

        GameObject SpriteLightFlash;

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
            SpriteLightFlash.transform.localPosition = Vector2.zero;
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            else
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

    public class Fear : Power, Messages.IUse
    {
        public float rayDistance = 10f;
        public float forceMagnitude = 10f;
        public LayerMask layerMask;
        public float holdDistance = 4f;
        public float closeDistanceThreshold = 0.2f;

        List<PersonBehaviour> affected = new List<PersonBehaviour>();

        private LimbBehaviour limb;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Fear>();
            power.Name = "Fear";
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

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled)
                return;

            layerMask = LayerMask.GetMask("Objects");
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, -transform.up, rayDistance, layerMask);

            foreach (var hit in hits)
            {
                if (hit.collider.TryGetComponent<LimbBehaviour>(out var llimb))
                {
                    if (llimb.Person != limb.Person && !affected.Contains(llimb.Person))
                    {
                        StartCoroutine(Fearr(llimb.Person));
                    }
                }
            }
        }

        public IEnumerator Fearr(PersonBehaviour person)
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

    public class ConstructThrow : Power
    {
        private GameObject orb = null;
        private FixedJoint2D joint;
        private int stage = 0;
        private bool growing = false;
        private bool cooldown = false;
        private float alpha = 0.005f;

        private void ResetCooldown() => cooldown = false;

        private void OnDestroy()
        {
            if (orb != null)
            {
                Destroy(orb);
            }
        }

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<ConstructThrow>();
            power.Name = "Construct Throw";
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

        public void Use()
        {
            if (!Enabled || cooldown) return;

            if (stage == 0 && !growing)
            {
                orb = Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                orb.transform.position = transform.position - transform.up * 0.25f * transform.lossyScale.y;
                orb.transform.rotation = transform.rotation;
                orb.transform.localScale = Vector3.one / 50f;

                AudioSource audioSource = orb.AddComponent<AudioSource>();
                audioSource.loop = true;
                audioSource.playOnAwake = true;
                audioSource.clip = Mod.GreenMagicLoop;
                audioSource.volume = 0.25f;
                Global.main.AddAudioSource(audioSource);
                audioSource.Play();

                var spriteRenderer = orb.GetComponent<SpriteRenderer>();
                spriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                spriteRenderer.material.SetColor("_Color", new Color(2, 2, 2, 0.25f));
                spriteRenderer.sprite = Mod.DoomForcefieldSprite;
                orb.AddComponent<COLORBLALBALA>();

                var physical = orb.GetComponent<PhysicalBehaviour>();
                physical.SpawnSpawnParticles = false;
                physical.Selectable = false;
                physical.HasOutline = false;
                physical.HoldingPositions = new Vector3[0];
                GetComponent<PhysicalBehaviour>().PlayClipOnce(Mod.GreenMagic, 5);

                foreach (var col in orb.GetComponents<Collider2D>()) Destroy(col);

                var col1 = orb.AddComponent<CircleCollider2D>();

                joint = orb.AddComponent<FixedJoint2D>();
                joint.connectedBody = GetComponent<Rigidbody2D>();

                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    var col2 = limb.GetComponent<Collider2D>();
                    Physics2D.IgnoreCollision(col1, col2, true);
                }

                StartCoroutine(grow());
            }
            else if (stage == 1)
            {
                if (joint != null)
                {
                    Destroy(joint);
                }

                var rb = orb.GetComponent<Rigidbody2D>();
                rb.AddForce(-transform.up * 2); 

                orb.AddComponent<ExplodeOnCollide>();

                cooldown = true;
                stage = 0;
                orb = null;

                Invoke(nameof(ResetCooldown), 1.5f);  
            }
        }

        Vector3 vel = Vector3.zero;
        public IEnumerator grow()
        {
            growing = true;

            Vector3 targetScale = Vector3.one * 0.2f;
            Vector3 initialScale = orb.transform.localScale;

            float duration = 0.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float t = elapsed / duration;

                orb.transform.localScale = Vector3.SmoothDamp(orb.transform.localScale, targetScale, ref vel, 0.2f);
                orb.transform.position = Vector3.Lerp(transform.position - transform.up * 0.25f * transform.lossyScale.y, transform.position - transform.up / 1.5f * transform.lossyScale.y, t);

                elapsed += Time.deltaTime;
                yield return null;
            }

            orb.transform.position = transform.position - transform.up / 1.5f * transform.lossyScale.y;

            stage = 1;
            growing = false;
        }

        private class ExplodeOnCollide : MonoBehaviour
        {
            void OnCollisionEnter2D(Collision2D col)
            {
                var p = Instantiate(Mod.GreenBurst, transform.position, transform.rotation);
                p.transform.localScale *= 1.5f;
                foreach (var ps in p.GetComponentsInChildren<ParticleSystem>())
                {
                    var m = ps.main;
                    m.simulationSpeed = 1.25f;

                    var r = ps.GetComponent<ParticleSystemRenderer>();
                    r.material.SetColor("_EmissionColor", Color.green * 5);
                }
                Destroy(p, 2.5f);

                AudioSource audioSource = new GameObject().AddComponent<AudioSource>();
                audioSource.transform.position = transform.position;
                audioSource.loop = false;
                audioSource.playOnAwake = true;
                audioSource.clip = Mod.GreenMagicHit;
                audioSource.volume = 1;
                Global.main.AddAudioSource(audioSource);
                audioSource.Play();
                Destroy(audioSource.gameObject, 2.5f);

                ExplosionCreator.CreatePulseExplosion(transform.position, 5, 5, false);
                CameraShakeBehaviour.main.Shake(0.1f, transform.position);
                Destroy(gameObject);
            }
        }

        private class COLORBLALBALA : MonoBehaviour
        {
            float alpha = 0.3f;
            SpriteRenderer sr;

            void Start()
            {
                sr = GetComponent<SpriteRenderer>();
            }

            void Update()
            {
                float val = alpha + Mathf.Cos(Time.time / 2 * Mathf.PI * 2) * 0.1f;
                sr.color = new Color(2, 2, 2, val);
            }
        }
    }

    public class DoomsdayHand : Power, Mod.ModAPIPlus.IUse2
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
            var power = Limb.gameObject.AddComponent<DoomsdayHand>();
            power.Name = "Claws";
            power.Description = "A pair of sharp claws that can slice through flesh and bone.\n<color=\"yellow\">Use alternate activation key (typically H) on Lower Arm to toggle claws";
            power.icon = icon;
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
            Limb.gameObject.GetOrAddComponent<AbilityCycler>().targetPowers = Mod.ModAPIPlus.GetTargettedLimb(Limb.gameObject);
            return power;
        }

        public override void DisablePower()
        {
            base.DisablePower();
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

        public void Update()
        {
            if (Slices)
            {
                if (GetComponent<SpriteRenderer>().sprite != Slice)
                {
                    Closed = Timtam.MergeSpritesWithShaderHandling(Claw, GetComponent<SpriteRenderer>().sprite, GetComponent<SpriteRenderer>().material, false, true);
                    Slice = Timtam.MergeSpritesWithShaderHandling(GetComponent<SpriteRenderer>().sprite, Claw, GetComponent<SpriteRenderer>().material);
                    GetComponent<SpriteRenderer>().sprite = Slice;
                }
            }
            else
            {
                if (GetComponent<SpriteRenderer>().sprite != Closed)
                {
                    Closed = Timtam.MergeSpritesWithShaderHandling(Claw, GetComponent<SpriteRenderer>().sprite, GetComponent<SpriteRenderer>().material, false, true);
                    Slice = Timtam.MergeSpritesWithShaderHandling(GetComponent<SpriteRenderer>().sprite, Claw, GetComponent<SpriteRenderer>().material);
                    GetComponent<SpriteRenderer>().sprite = Closed;
                }
            }
        }

        public void Use2()
        {
            if (!Enabled)
                return;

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

    public class MetamorphoHand : Power
    {
        GameObject hitbox;
        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<MetamorphoHand>();
            power.Name = "Kryptonite Hand";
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

        public override void Start()
        {
            base.Start();
            hitbox = new GameObject("kryptonite hitbox", typeof(SpriteRenderer));
            hitbox.transform.SetParent(transform);
            hitbox.transform.localPosition = Vector3.zero;
            hitbox.transform.localScale = Vector3.one;
            hitbox.layer = 9;
            var rb = hitbox.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;
            hitbox.GetComponent<SpriteRenderer>().sprite = Mod.DoomForcefieldSprite;
            hitbox.GetComponent<SpriteRenderer>().color = Color.clear;
            hitbox.AddComponent<CircleCollider2D>();
            hitbox.GetComponent<CircleCollider2D>().isTrigger = true;

            hitbox.AddComponent<Kryptonite.KryptoniteTrigger>().Enabled = false;
        }

        void Use()
        {
            hitbox.GetComponent<Kryptonite.KryptoniteTrigger>().Enabled = !hitbox.GetComponent<Kryptonite.KryptoniteTrigger>().Enabled;

            if (hitbox.GetComponent<Kryptonite.KryptoniteTrigger>().Enabled)
            {
                GetComponent<SpriteRenderer>().sprite = Mod.metamorphokryptonite;
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = Mod.metamorphohand;
            }
        }

        public override void DisablePower()
        {
            if (hitbox.GetComponent<Kryptonite.KryptoniteTrigger>().Enabled)
            {
                hitbox.GetComponent<Kryptonite.KryptoniteTrigger>().Enabled = false;
                GetComponent<SpriteRenderer>().sprite = Mod.metamorphohand;
            }
        }
    }

    public class PowerAbsorb : Power
    {
        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<PowerAbsorb>();
            power.Name = "Power Absorb";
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
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var lim) && Enabled == true)
            {
                foreach (Power power in lim.Person.gameObject.GetComponentsInChildren<Power>())
                {
                    if (power.Enabled == true)
                        power.DisablePower();
                }
            }
        }

        void OnCollisionStay2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var lim) && Enabled == true)
            {
                lim.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("ACID"), 0.01f);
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
    }

    public class Teleportation : MonoBehaviour
    {
        public bool teleporting;
        public PersonBehaviour person;

        public void Use()
        {
            ModAPI.CreateParticleEffect("Spark", person.Limbs[2].transform.position);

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


            if (Input.GetKey(KeyCode.Mouse0) && teleporting)
            {
                teleporting = false;

                Vector3 mouseScreenPosition = Input.mousePosition;

                Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, Camera.main.nearClipPlane));

                foreach (var limb in person.Limbs)
                {
                    Vector3 newPosition = new Vector3(mouseWorldPosition.x, mouseWorldPosition.y, limb.transform.position.z);
                    limb.transform.position = newPosition;
                }
                person.gameObject.SetActive(true);
                ModAPI.CreateParticleEffect("Spark", person.Limbs[2].transform.position).transform.localScale = new Vector3(2, 2, 2);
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

    public class DoomForcefield : Power, Messages.IUse
    {
        float Transparency = 0.01f;
        public GameObject ForcefieldOBJ = null;
        public bool CanSwitch = true;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<DoomForcefield>();
            power.Name = "Forcefield";
            power.icon = icon;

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
                    ForcefieldOBJ.transform.position = transform.position;
                    ForcefieldOBJ.AddComponent<SpriteRenderer>().sprite = Mod.DoomForcefieldSprite;
                    ForcefieldOBJ.AddComponent<CircleCollider2D>();
                    ForcefieldOBJ.AddComponent<Destructable>();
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

    public class Forcefield : Power, Messages.IUse
    {
        float Transparency = 0.01f;
        public GameObject ForcefieldOBJ = null;
        public bool CanSwitch = true;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Forcefield>();
            power.Name = "Forcefield";
            power.icon = icon;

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
                    ForcefieldOBJ.transform.position = transform.position;
                    ForcefieldOBJ.AddComponent<SpriteRenderer>().sprite = Mod.ForcefieldSprite;
                    ForcefieldOBJ.AddComponent<CircleCollider2D>();
                    ForcefieldOBJ.AddComponent<Destructable>().ProceduralFragments = true;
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

    public class Destructable : MonoBehaviour
    {
        public AudioClip destroySound = null;
        public float destructionThreshold = 100f;
        public bool ProceduralFragments = false;
        public UnityEngine.Object DestructableRef;
        public List<GameObject> RandomLootToSpawnWhenDestroyed = new List<GameObject>();

        private bool canDestruct = true;
        private int hitCounter = 3;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            Rigidbody2D rb = collision.collider.GetComponent<Rigidbody2D>();
            if (rb != null && canDestruct)
            {
                float impactForce = CalculateImpactForce(collision, rb);

                if (impactForce >= destructionThreshold / 2)
                {
                    hitCounter--;

                    if (hitCounter <= 0)
                    {
                        canDestruct = false;
                        StartCoroutine(Destruct());
                    }
                }
            }
        }

        private float CalculateImpactForce(Collision2D collision, Rigidbody2D rb)
        {
            if (rb.constraints == RigidbodyConstraints2D.FreezeAll)
            {
                return collision.relativeVelocity.magnitude;
            }
            else if (rb.mass >= GetComponent<Rigidbody2D>().mass / 3)
            {
                return rb.velocity.magnitude * (rb.mass / 2);
            }
            else if (rb.mass > 2)
            {
                return collision.relativeVelocity.magnitude / (rb.mass / 2);
            }
            else
            {
                return collision.relativeVelocity.magnitude / 2.5f;
            }
        }

        public IEnumerator PlaySound()
        {
            var sound = new GameObject("Sound");
            var audioSource = sound.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1;
            audioSource.dopplerLevel = 0;
            audioSource.maxDistance = 50;
            audioSource.minDistance = 15;
            audioSource.volume = 0.1f;
            audioSource.spread = 180;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSource.clip = destroySound;
            audioSource.Play();
            sound.transform.position = transform.position;
            yield return new WaitForSeconds(audioSource.clip.length);
            Destroy(sound);
        }

        public void StartDestruction()
        {
            StartCoroutine(Destruct());
        }

        public IEnumerator Destruct()
        {
            yield return new WaitForSeconds(0.1f);

            if (RandomLootToSpawnWhenDestroyed.Count != 0)
            {
                var Destructed = Instantiate(RandomLootToSpawnWhenDestroyed[UnityEngine.Random.Range(0, RandomLootToSpawnWhenDestroyed.Count)]);
                Destructed.transform.position = transform.position;
                Destructed.transform.rotation = transform.rotation;
                foreach (var child in Destructed.GetComponentsInChildren<Rigidbody2D>())
                {
                    child.velocity = GetComponent<Rigidbody2D>().velocity * 1.3f;
                    child.angularVelocity = UnityEngine.Random.Range(-40, 40);
                }
            }

            if (!ProceduralFragments)
            {
                GameObject destructable = (GameObject)Instantiate(DestructableRef);
                destructable.transform.localScale = transform.localScale;
                destructable.transform.position = transform.position;
                destructable.transform.rotation = transform.rotation;
                foreach (var child in destructable.GetComponentsInChildren<Rigidbody2D>())
                {
                    child.velocity = GetComponent<Rigidbody2D>().velocity * 1.8f;
                    child.angularVelocity = UnityEngine.Random.Range(-40, 40);
                }
                if (destroySound != null)
                {
                    StartCoroutine(PlaySound());
                }
                foreach (SpriteRenderer child in destructable.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (GetComponent<SpriteRenderer>())
                    {
                        child.color = GetComponent<SpriteRenderer>().color;
                    }
                }
                Destroy(gameObject);
            }
            else
            {
                var targetSpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
                Sprite[] shatteredSprites = SpriteShatterer.ShatterSprite(targetSpriteRenderer);

                if (shatteredSprites != null)
                {
                    Vector3 originalPosition = targetSpriteRenderer.transform.position;
                    GameObject shardMother = new GameObject(targetSpriteRenderer.gameObject.name + "ShatterDebris");
                    shardMother.transform.position = originalPosition;

                    for (int i = 0; i < shatteredSprites.Length; i++)
                    {
                        GameObject shard = new GameObject("Shard_" + i);
                        shard.transform.parent = shardMother.transform;
                        shard.transform.position = originalPosition;
                        shard.transform.rotation = targetSpriteRenderer.transform.rotation;
                        shard.transform.localScale *= 6;
                        SpriteRenderer sr = shard.AddComponent<SpriteRenderer>();
                        sr.sprite = shatteredSprites[i];
                        sr.sortingOrder = targetSpriteRenderer.sortingOrder;
                        shard.layer = 8;

                        Rigidbody2D shardRb = shard.AddComponent<Rigidbody2D>();
                        shardRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                        shardRb.gravityScale = 4;
                        shardRb.mass = GetComponent<Rigidbody2D>().mass / 4;

                        shard.AddComponent<PolygonCollider2D>();
                        shard.AddComponent<Debris>();
                    }

                    foreach (var child in shardMother.GetComponentsInChildren<Rigidbody2D>())
                    {
                        child.velocity = GetComponent<Rigidbody2D>().velocity * 1.8f;
                        child.angularVelocity = UnityEngine.Random.Range(-40, 40);
                    }
                    if (destroySound != null)
                    {
                        StartCoroutine(PlaySound());
                    }
                    foreach (SpriteRenderer child in shardMother.GetComponentsInChildren<SpriteRenderer>())
                    {
                        if (GetComponent<SpriteRenderer>())
                        {
                            child.color = GetComponent<SpriteRenderer>().color;
                        }
                    }
                    Destroy(gameObject);
                }
            }
        }
    }

    public class SpriteShatterer : MonoBehaviour
    {
        public static Sprite[] ShatterSprite(SpriteRenderer spriteRenderer)
        {
            if (spriteRenderer == null) return null;

            int width = (int)spriteRenderer.sprite.rect.width;
            int height = (int)spriteRenderer.sprite.rect.height;
            RenderTexture renderTexture = new RenderTexture(width, height, 32);
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);

            texture = Instantiate((Texture2D)spriteRenderer.sprite.texture);

            Texture2D[] shardTextures = GenerateShards(texture);

            Sprite[] shards = new Sprite[shardTextures.Length];
            for (int i = 0; i < shardTextures.Length; i++)
            {
                shards[i] = Sprite.Create(
                    shardTextures[i],
                    new Rect(0, 0, shardTextures[i].width, shardTextures[i].height),
                    new Vector2(0.5f, 0.5f),
                    12
                );
                shards[i].texture.filterMode = FilterMode.Point;
            }

            RenderTexture.active = null;
            Destroy(renderTexture);

            return shards;
        }

        private static Texture2D[] GenerateShards(Texture2D originalTexture)
        {
            int width = originalTexture.width;
            int height = originalTexture.height;
            Texture2D[] shards = new Texture2D[4];

            Vector2Int[] offsets = new Vector2Int[]
            {
            new Vector2Int(0, height / 2),
            new Vector2Int(width / 2, height / 2),
            new Vector2Int(0, 0),
            new Vector2Int(width / 2, 0)
            };

            for (int i = 0; i < 4; i++)
            {
                shards[i] = new Texture2D(width, height, TextureFormat.RGBA32, false);

                Color[] transparentPixels = new Color[width * height];
                for (int p = 0; p < transparentPixels.Length; p++) transparentPixels[p] = Color.clear;
                shards[i].SetPixels(transparentPixels);

                for (int x = 0; x < width / 2; x++)
                {
                    for (int y = 0; y < height / 2; y++)
                    {
                        int origX = x + offsets[i].x;
                        int origY = y + offsets[i].y;

                        Color color = originalTexture.GetPixel(origX, origY);

                        if (IsNearEdge(x, y, width / 2, height / 2))
                        {
                            if (UnityEngine.Random.value > 0.2f)
                            {
                                color = Color.clear;
                            }
                        }

                        shards[i].SetPixel(x + offsets[i].x, y + offsets[i].y, color);
                    }
                }
                shards[i].Apply();
            }

            return shards;
        }

        private static bool IsNearEdge(int x, int y, int width, int height)
        {
            int edgeDistance = 1;

            return (x < edgeDistance || x >= width - edgeDistance || y < edgeDistance || y >= height - edgeDistance);
        }
    }

    public class Debris : MonoBehaviour
    {

        void Start()
        {
            StartCoroutine(DebrisDestroy(gameObject.GetComponent<SpriteRenderer>()));
        }

        public IEnumerator DebrisDestroy(SpriteRenderer renderer)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(5, 7));
            Color originalColor = renderer.color;
            float duration = UnityEngine.Random.Range(2f, 3f);
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                renderer.color = Color.Lerp(originalColor, new Color(1, 1, 1, 0), elapsedTime / duration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            renderer.color = new Color(1, 1, 1, 0);
            if (renderer.transform.parent != null && renderer.transform.parent.childCount == 1)
            {
                Destroy(renderer.transform.parent.gameObject);
            }
            else
            {
                Destroy(renderer.gameObject);
            }

        }

    }

    public class Freezebean : Power, Messages.IUse
    {
        public PersonBehaviour person;

        AudioSource Source;
        bool doingTransition;
        bool Lasering;

        RaycastHit2D hit;
        LineRenderer line;
        SpriteRenderer GlowEye;
        TrailRenderer trail;
        GameObject RaycastPoint;
        GameObject RaycastPoint2;
        public float blastRadius = 20f;
        public float maxForce = 1f;
        public float crushRadius = 5f;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Freezebean>();
            power.Name = "Freeze Eyes";
            power.icon = icon;
            power.person = Person;
            power.targetLimb = TargettedLimb.Head;
            Limb.gameObject.GetOrAddComponent<AbilityCycler>().targetPowers = Mod.ModAPIPlus.GetTargettedLimb(Limb.gameObject);
            return power;

        }

        public override void Start()
        {
            line = gameObject.GetOrAddComponent<LineRenderer>();
            line.startColor = Color.cyan;
            line.endColor = Color.cyan;
            line.startWidth = 0.025f;
            line.endWidth = 0.025f;
            line.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));
            line.material.SetFloat("_GlowIntensity", 0.05f);
            line.material.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            line.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            line.sortingLayerID = gameObject.GetComponent<SpriteRenderer>().sortingLayerID;
            line.positionCount = 2;
            line.enabled = false;

            trail = new GameObject("trail").AddComponent<TrailRenderer>();
            trail.transform.parent = transform;
            trail.transform.localPosition = new Vector3(3f, 1f, 0) * ModAPI.PixelSize;
            trail.transform.localRotation = Quaternion.identity;
            trail.transform.localScale = Vector3.one;
            trail.gameObject.layer = gameObject.layer;
            trail.time = 0.1f;
            trail.startWidth = 0.02f;
            trail.endWidth = 0.005f;
            trail.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));
            trail.startColor = new Color(0, 1, 0.4f, 0.2f);
            trail.endColor = new Color(0, 0, 0, 0);
            trail.sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            trail.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            trail.enabled = false;

            GlowEye = new GameObject("GlowEye").AddComponent<SpriteRenderer>();
            GlowEye.transform.parent = transform;
            GlowEye.transform.localPosition = Vector2.zero;
            GlowEye.transform.localRotation = Quaternion.identity;
            GlowEye.transform.localScale = Vector3.one;
            GlowEye.sprite = Mod.Eye;
            GlowEye.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));
            GlowEye.color = Color.clear;
            GlowEye.sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            GlowEye.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            GlowEye.gameObject.layer = gameObject.layer;

            Source = gameObject.AddComponent<AudioSource>();
            Source.loop = true;
            Source.clip = Mod.Laser;

            if (!gameObject.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            }

            RaycastPoint = new GameObject("RaycastPoint");
            RaycastPoint.transform.parent = transform;
            RaycastPoint.transform.localPosition = new Vector2(1.5f, 1) * ModAPI.PixelSize;
            RaycastPoint.transform.localRotation = Quaternion.identity;
            RaycastPoint2 = new GameObject("RaycastPoint2");
            RaycastPoint2.transform.parent = transform;
            RaycastPoint2.transform.localPosition = new Vector2(1.5f, 1) * ModAPI.PixelSize;
            RaycastPoint2.transform.localRotation = Quaternion.identity;
            base.Start();
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled)
                return;

            if (!person.Braindead)
            {
                if (!doingTransition && !Lasering)
                {
                    StartCoroutine(Transition());
                    StartCoroutine(PlaySound(Mod.LaserStart));
                }
                else if (!doingTransition)
                {
                    Source.Stop();
                    StartCoroutine(DoneTransition());
                    StartCoroutine(PlaySound(Mod.LaserEnd));
                }
            }
        }

        public override void DisablePower()
        {
            Source.Stop();
            if (Lasering)
                Use(null);
            base.DisablePower();
        }

        public IEnumerator Transition()
        {
            doingTransition = true;
            StartCoroutine(RendererColorTransition(GlowEye, Color.cyan, Color.clear, 1f));
            yield return new WaitForSeconds(1f);
            line.enabled = true;
            StartCoroutine(RendererColorTransition(line, Color.cyan, Color.clear, 0.1f));
            Source.Play();
            Lasering = true;
            trail.enabled = true;
            doingTransition = false;
        }

        public IEnumerator DoneTransition()
        {
            doingTransition = true;
            Source.Stop();

            StartCoroutine(RendererColorTransition(line, Color.clear, Color.cyan, 0.25f));
            yield return new WaitForSeconds(0.25f);
            StartCoroutine(RendererColorTransition(GlowEye, Color.clear, Color.cyan, 1f));

            line.enabled = false;
            Lasering = false;
            trail.enabled = false;
            doingTransition = false;
        }

        public IEnumerator RendererColorTransition(Renderer renderer, Color newColor, Color OriginalColor, float duration = 0.5f)
        {
            if (renderer.GetType() == typeof(SpriteRenderer))
            {
                var sr = renderer as SpriteRenderer;

                float elapsedTime = 0;
                while (elapsedTime < duration)
                {
                    sr.color = Color.Lerp(OriginalColor, newColor, (elapsedTime / duration));
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }
                sr.color = newColor;
            }
            else if (renderer.GetType() == typeof(LineRenderer))
            {
                var l = renderer as LineRenderer;

                float elapsedTime = 0;
                while (elapsedTime < duration)
                {
                    l.startColor = Color.Lerp(OriginalColor, newColor, (elapsedTime / duration));
                    l.endColor = Color.Lerp(OriginalColor, newColor, (elapsedTime / duration));
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }
                l.startColor = newColor;
                l.endColor = newColor;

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

        public void Update()
        {
            if (!Enabled)
                return;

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
            if (!Enabled)
                return;

            if (Lasering && person.Braindead)
            {
                Use(null);
            }

            Vector2 hitPoint = hit.point;

            if (Lasering)
            {
                if (hit.collider != null)
                {
                    Mod.ModAPIPlus.SetPFXColors(ModAPI.CreateParticleEffect("Flash", hit.point), Color.cyan);
                    if (hit.collider.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        if (limb.Person != GetComponent<LimbBehaviour>().Person)
                        {
                            limb.Damage(1f);
                            limb.PhysicalBehaviour.Temperature -= 5f;
                            if (hit.collider.TryGetComponent<Rigidbody2D>(out var rb) && hit.collider.GetComponent<SpriteRenderer>())
                            {
                                Vector2 direction = (hit.point - (Vector2)transform.position).normalized;
                                rb.AddForce(direction * maxForce, ForceMode2D.Impulse);
                            }
                        }
                    }
                    else
                    {
                        if (hit.collider.TryGetComponent<Rigidbody2D>(out var rb) && hit.collider.GetComponent<SpriteRenderer>())
                        {
                            Vector2 direction = (hit.point - (Vector2)transform.position).normalized;
                            rb.AddForce(direction * maxForce, ForceMode2D.Impulse);
                        }
                    }
                }

                CameraShakeBehaviour.main.Shake(0.1f, transform.position);
            }
        }
    }

    public class Laserbeam : Power, Messages.IUse
    {
        public PersonBehaviour person;

        AudioSource Source;
        bool doingTransition;
        bool Lasering;

        bool strong;

        RaycastHit2D hit;
        public LineRenderer line;
        public SpriteRenderer GlowEye;
        public TrailRenderer trail;
        public GameObject RaycastPoint;
        public GameObject RaycastPoint2;
        public float blastRadius = 20f;
        public float maxForce = 1f;
        public float crushRadius = 5f;

        Vector3 offset;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, Vector2 offset = default)
        {
            var power = Limb.gameObject.AddComponent<Laserbeam>();
            power.Name = "Laser Eyes";
            power.icon = icon;
            power.person = Person;
            power.targetLimb = TargettedLimb.Head;
            power.offset = offset == null ? Vector2.zero : offset;
            Limb.gameObject.GetOrAddComponent<AbilityCycler>().targetPowers = Mod.ModAPIPlus.GetTargettedLimb(Limb.gameObject);
            return power;
        }

        public override void Start()
        {
            line = gameObject.GetOrAddComponent<LineRenderer>();
            line.startColor = Color.red;
            line.endColor = Color.red;
            line.startWidth = 0.025f;
            line.endWidth = 0.025f;
            line.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));
            line.material.SetFloat("_GlowIntensity", 0.05f);
            line.material.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            line.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            line.sortingLayerID = gameObject.GetComponent<SpriteRenderer>().sortingLayerID;
            line.positionCount = 2;
            line.enabled = false;

            trail = new GameObject("trail").AddComponent<TrailRenderer>();
            trail.transform.parent = transform;
            trail.transform.localPosition = (new Vector3(3f, 1f, 0) * ModAPI.PixelSize) + offset;
            trail.transform.localRotation = Quaternion.identity;
            trail.transform.localScale = Vector3.one;
            trail.gameObject.layer = gameObject.layer;
            trail.time = 0.1f;
            trail.startWidth = 0.02f;
            trail.endWidth = 0.005f;
            trail.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));
            trail.startColor = new Color(1, 0, 0, 0.2f);
            trail.endColor = new Color(0, 0, 0, 0);
            trail.sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            trail.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            trail.enabled = false;

            GlowEye = new GameObject("GlowEye").AddComponent<SpriteRenderer>();
            GlowEye.transform.parent = transform;
            GlowEye.transform.localPosition = Vector2.zero + (Vector2)offset;
            GlowEye.transform.localRotation = Quaternion.identity;
            GlowEye.transform.localScale = Vector3.one;
            GlowEye.sprite = Mod.Eye;
            GlowEye.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));
            GlowEye.color = Color.clear;
            GlowEye.sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            GlowEye.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            GlowEye.gameObject.layer = gameObject.layer;

            Source = gameObject.AddComponent<AudioSource>();
            Source.loop = true;
            Source.clip = Mod.Laser;

            if (!gameObject.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            }

            RaycastPoint = new GameObject("RaycastPoint");
            RaycastPoint.transform.parent = transform;
            RaycastPoint.transform.localPosition = (new Vector2(1.5f, 1) * ModAPI.PixelSize) + (Vector2)offset;
            RaycastPoint.transform.localRotation = Quaternion.identity;
            RaycastPoint2 = new GameObject("RaycastPoint2");
            RaycastPoint2.transform.parent = transform;
            RaycastPoint2.transform.localPosition = (new Vector2(1.5f, 1) * ModAPI.PixelSize) +(Vector2)offset;
            RaycastPoint2.transform.localRotation = Quaternion.identity;
            base.Start();
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled)
                return;

            strong = Settings.main.Get<bool>("StrongLasers");
            line.endWidth = strong?0.1f:0.025f;

            if (!person.Braindead)
            {
                if (!doingTransition && !Lasering)
                {
                    StartCoroutine(Transition());
                    StartCoroutine(PlaySound(Mod.LaserStart));
                }
                else if (!doingTransition)
                {
                    Source.Stop();
                    StartCoroutine(DoneTransition());
                    StartCoroutine(PlaySound(Mod.LaserEnd));
                }
            }
        }

        public override void DisablePower()
        {
            Source.Stop();
            if (Lasering)
                Use(null);
            base.DisablePower();
        }

        public IEnumerator Transition()
        {
            doingTransition = true;
            StartCoroutine(RendererColorTransition(GlowEye, Color.red, Color.clear, 1f));
            yield return new WaitForSeconds(1f);
            line.enabled = true;
            StartCoroutine(RendererColorTransition(line, Color.red, Color.clear, 0.1f));
            Source.Play();
            Lasering = true;
            trail.enabled = true;
            doingTransition = false;
        }

        public IEnumerator DoneTransition()
        {
            doingTransition = true;
            Source.Stop();

            StartCoroutine(RendererColorTransition(line, Color.clear, Color.red, 0.25f));
            yield return new WaitForSeconds(0.25f);
            StartCoroutine(RendererColorTransition(GlowEye, Color.clear, Color.red, 1f));

            line.enabled = false;
            Lasering = false;
            trail.enabled = false;
            doingTransition = false;
        }

        public IEnumerator RendererColorTransition(Renderer renderer, Color newColor, Color OriginalColor, float duration = 0.5f)
        {
            if (renderer.GetType() == typeof(SpriteRenderer))
            {
                var sr = renderer as SpriteRenderer;

                float elapsedTime = 0;
                while (elapsedTime < duration)
                {
                    sr.color = Color.Lerp(OriginalColor, newColor, (elapsedTime / duration));
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }
                sr.color = newColor;
            }
            else if (renderer.GetType() == typeof(LineRenderer))
            {
                var l = renderer as LineRenderer;

                float elapsedTime = 0;
                while (elapsedTime < duration)
                {
                    l.startColor = Color.Lerp(OriginalColor, newColor, (elapsedTime / duration));
                    l.endColor = Color.Lerp(OriginalColor, newColor, (elapsedTime / duration));
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }
                l.startColor = newColor;
                l.endColor = newColor;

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

        public void Update()
        {
            if (!Enabled)
                return;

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
            if (!Enabled)
                return;

            Vector2 hitPoint = hit.point;

            if (Lasering)
            {
                if (strong)
                {
                    if (hit.collider != null)
                    {
                        var effect = ModAPI.CreateParticleEffect("BigZap", hit.point);

                        hit.rigidbody.velocity += (Vector2)(transform.root.transform.localScale.x>0?transform.right:-transform.right * 20);

                        foreach (var particlesystem in effect.GetComponentsInChildren<ParticleSystem>())
                            particlesystem.startColor = Color.red;

                        if (hit.collider.TryGetComponent<LimbBehaviour>(out var limb))
                        {
                            limb.SkinMaterialHandler.AddDamagePoint(DamageType.Bullet, hit.point, UnityEngine.Random.Range(5, 15));
                            limb.Crush();
                        }
                        else
                        {
                            if (hit.collider.TryGetComponent<Rigidbody2D>(out var rb) && hit.collider.GetComponent<SpriteRenderer>())
                            {
                                if (hit.collider.TryGetComponent<DestroyableBehaviour>(out var de))
                                {
                                    de.Break();
                                }
                            }
                        }
                    }

                    CameraShakeBehaviour.main.Shake(0.2f, transform.position);
                }

                if (hit.collider != null)
                {
                    Mod.ModAPIPlus.SetPFXColors(ModAPI.CreateParticleEffect("Flash", hit.point), Color.red);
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
                                rb.AddForce(direction * maxForce, ForceMode2D.Impulse);
                            }
                        }
                    }
                    else
                    {
                        if (hit.collider.TryGetComponent<Rigidbody2D>(out var rb) && hit.collider.GetComponent<SpriteRenderer>())
                        {
                            Vector2 direction = (hit.point - (Vector2)transform.position).normalized;
                            rb.AddForce(direction * maxForce, ForceMode2D.Impulse);
                        }
                    }
                }

                CameraShakeBehaviour.main.Shake(0.1f, transform.position);
            }
        }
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

    public class Flight : Power, Messages.IUse
    {
        public bool InFlight = false;

        public PersonBehaviour person;
        float gravity;
        float ogbasestrength = 8.5f;
        bool upright = true;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<Flight>();
            power.person = Person;
            power.Name = "Flight";
            power.Description = "Allows the user to fly through the air";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Body;
            return power;
        }

        public void FixedUpdate()
        {
            if (InFlight)
            {
                foreach (var limb in person.Limbs)
                {
                    if(!limb.gameObject.activeSelf)
                        continue;

                    if (limb.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
                    {
                        limb.GetComponent<Rigidbody2D>().angularVelocity *= 0.98f;
                        limb.GetComponent<Rigidbody2D>().velocity *= 0.98f;

                        if (limb.name.Contains("Body") && upright)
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
            if (InFlight)
                StopFlying();

            base.DisablePower(); 
        }

        public void StopFlying()
        {
            InFlight = false;
            person.OverridePoseIndex = -1;
            foreach (var limb in person.Limbs)
            {
                if (!limb.gameObject.activeSelf)
                    continue;

                if (limb.name.Contains("Arm"))
                    limb.BaseStrength = ogbasestrength;

                if (limb.TryGetComponent<GripBehaviour>(out var grip))
                    if (grip.CurrentlyHolding && grip.CurrentlyHolding.gameObject.TryGetComponent<FlightHeld>(out var fh))
                        fh.OnDrop(grip);

                if (limb.TryGetComponent<Cape>(out var cape))
                    foreach (var part in cape.capePoints)
                        part.GetComponent<Rigidbody2D>().gravityScale = 1;

                if (limb.GetComponent<Flight>())
                    if (limb.GetComponent<Flight>().InFlight)
                        limb.GetComponent<Flight>().StopFlying();

                limb.GetComponent<Rigidbody2D>().drag = 0;
                limb.GetComponent<Rigidbody2D>().gravityScale = gravity;

                Debug.Log("Stopped Flying" + limb.name);
            }
        }

        public void StartFlying()
        {
            upright = Settings.main.Get<bool>("UprightFlight");
            if (!InFlight)
            {
                person.OverridePoseIndex = 8;
                InFlight = true;
                foreach (var limb in person.Limbs)
                {
                    if (!limb.gameObject.activeSelf)
                        continue;

                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = 0;
                    }

                    if (limb.TryGetComponent<GripBehaviour>(out var grip))
                        if (grip.CurrentlyHolding && !grip.CurrentlyHolding.gameObject.GetComponent<FlightHeld>())
                        {
                            grip.CurrentlyHolding.gameObject.AddComponent<FlightHeld>().initialGravity = grip.CurrentlyHolding.rigidbody.gravityScale;
                            grip.CurrentlyHolding.rigidbody.gravityScale = 0;
                        }

                    if (limb.TryGetComponent<Cape>(out var cape))
                        foreach(var part in cape.capePoints)
                        {
                            part.GetComponent<Rigidbody2D>().drag = 5;
                            part.GetComponent<Rigidbody2D>().gravityScale = 0;
                        }
                            

                    gravity = limb.GetComponent<PhysicalBehaviour>().InitialGravityScale;
                    limb.GetComponent<Rigidbody2D>().drag = upright?1:6.5f;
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
                StartFlying();
                foreach (var limb in person.Limbs)
                    if (limb.GetComponent<Flight>())
                        if (!limb.GetComponent<Flight>().InFlight)
                            limb.GetComponent<Flight>().StartFlying();
            }
            else
            {
                StopFlying();
                foreach (var limb in person.Limbs)
                    if (limb.GetComponent<Flight>())
                        if (limb.GetComponent<Flight>().InFlight)
                            limb.GetComponent<Flight>().StopFlying();
            }
        }

        [SkipSerialisation]
        public class FlightHeld : MonoBehaviour, Messages.IOnDrop
        {
            public float initialGravity;

            public void OnDrop(GripBehaviour grip)
            {
                GetComponent<Rigidbody2D>().gravityScale = initialGravity;
                Destroy(this);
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

    public class Grabber : MonoBehaviour, Messages.IUse
    {
        public bool CanGrab;
        public Rigidbody2D Overlapping;
        public FixedJoint2D joint;

        public void Use(ActivationPropagation activation)
        {
            if (joint != null){
                Detach();
                return;
            }

            if (CanGrab && Overlapping) Grab();
        }
        public void Detach(){
            GetComponent<SpriteRenderer>().sprite = Mod.GripperOpen;
            GetComponent<PhysicalBehaviour>().RefreshOutline();
            Destroy(joint);
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                var limbCol = limb.GetComponent<Collider2D>();
                Physics2D.IgnoreCollision(limbCol, GetComponent<Collider2D>(), true);
            }
        }
        public void Grab(){
            GetComponent<SpriteRenderer>().sprite = Mod.Gripper;
            GetComponent<PhysicalBehaviour>().RefreshOutline();
            Timtam.CreateCollider(GetComponent<SpriteRenderer>());
            joint = gameObject.AddComponent<FixedJoint2D>();
            joint.connectedBody = Overlapping;
            joint.enableCollision = false;
            joint.breakForce = 70000 * Overlapping.mass;
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                var limbCol = limb.GetComponent<Collider2D>();
                Physics2D.IgnoreCollision(limbCol, GetComponent<Collider2D>(), true);
            }
        }

        public void OnCollisionStay2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent<Rigidbody2D>(out var rb) && joint == null)
            {
                Overlapping = rb;
                CanGrab = true;
            }
        }

        public void OnCollisionExit2D(Collision2D col)
        {
            CanGrab = false;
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
                    if (tailpart.GetComponent<Grabber>())
                    {
                        if (tailpart.TryGetComponent<FixedJoint2D>(out var fix))
                            if (fix != tailpart.GetComponent<Grabber>().joint)
                                Destroy(fix);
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
                if (tailpart.TryGetComponent<Rigidbody2D>(out var dis) && !tailpart.GetComponent<Grabber>())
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
                    IEnumerable<RaycastHit2D> Hit = Physics2D.RaycastAll(transform.position, Dir, Range * 4f).Where(a => a.transform.root != transform.root && (Target == null ? !a.rigidbody.GetComponent<LimbBehaviour>() : Target.transform == a.transform) && Vector3.Distance(a.point, Root.transform.position) <= Range && (Target == null || a.transform == Target.transform));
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
            var cape = limb ? limb.gameObject.AddComponent<Tail>() : person.Limbs[3].gameObject.AddComponent<Tail>();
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
                            ModAPI.CreateParticleEffect("Vapor", col.contacts[0].point).GetComponent<ParticleSystem>().startSize *= Mathf.Max(col.relativeVelocity.magnitude / 10, 1);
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

    public class Cape : MonoBehaviour
    {
        public int numberOfPoints = 20;
        public float pointSpacing = 0.085f;
        public Vector3 offset = new Vector3(-0.1675f, 0.069f, 0);
        public float sizeMultiplier = 1.0f;
        public LineRenderer lineRenderer;
        public GameObject[] capePoints;
        private Vector3[] positions;
        public Texture2D capeTexture;
        public Sprite CapeCollar;
        public GameObject CapeCollarOBJ;

        public static void CreateCapeForPerson(PersonBehaviour person, Texture2D Cape, Sprite capeCollar)
        {
            if(Settings.main.Get<bool>("UseCapes") == false)
                return;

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
            cape.lineRenderer.startWidth = 0.2f * cape.sizeMultiplier;
            cape.lineRenderer.endWidth = 0.2f * cape.sizeMultiplier;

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


    public static class PhysicalProperty
    {
        public static readonly PhysicalProperties AndroidArmour = ModAPI.FindPhysicalProperties("AndroidArmour");
        public static readonly PhysicalProperties Bottle = ModAPI.FindPhysicalProperties("Bottle");
        public static readonly PhysicalProperties BowlingBall = ModAPI.FindPhysicalProperties("Bowling ball");
        public static readonly PhysicalProperties BowlingPin = ModAPI.FindPhysicalProperties("Bowling pin");
        public static readonly PhysicalProperties Brick = ModAPI.FindPhysicalProperties("Brick");
        public static readonly PhysicalProperties Bulletproof = ModAPI.FindPhysicalProperties("Bulletproof");
        public static readonly PhysicalProperties Ceramic = ModAPI.FindPhysicalProperties("Ceramic");
        public static readonly PhysicalProperties Concrete = ModAPI.FindPhysicalProperties("Concrete");
        public static readonly PhysicalProperties FlammableMetal = ModAPI.FindPhysicalProperties("Flammable metal");
        public static readonly PhysicalProperties Glass = ModAPI.FindPhysicalProperties("Glass");
        public static readonly PhysicalProperties Gorse = ModAPI.FindPhysicalProperties("Gorse");
        public static readonly PhysicalProperties HollowMetal = ModAPI.FindPhysicalProperties("Hollow metal");
        public static readonly PhysicalProperties Human = ModAPI.FindPhysicalProperties("Human");
        public static readonly PhysicalProperties Ice = ModAPI.FindPhysicalProperties("Ice");
        public static readonly PhysicalProperties Incredible = ModAPI.FindPhysicalProperties("Incredible");
        public static readonly PhysicalProperties Insulator = ModAPI.FindPhysicalProperties("Insulator");
        public static readonly PhysicalProperties Metal = ModAPI.FindPhysicalProperties("Metal");
        public static readonly PhysicalProperties Plastic = ModAPI.FindPhysicalProperties("Plastic");
        public static readonly PhysicalProperties Rock = ModAPI.FindPhysicalProperties("Rock");
        public static readonly PhysicalProperties Rubber = ModAPI.FindPhysicalProperties("Rubber");
        public static readonly PhysicalProperties Snow = ModAPI.FindPhysicalProperties("Snow");
        public static readonly PhysicalProperties Soap = ModAPI.FindPhysicalProperties("Soap");
        public static readonly PhysicalProperties Soft = ModAPI.FindPhysicalProperties("Soft");
        public static readonly PhysicalProperties TemperedGlass = ModAPI.FindPhysicalProperties("Tempered Glass");
        public static readonly PhysicalProperties Weapon = ModAPI.FindPhysicalProperties("Weapon");
        public static readonly PhysicalProperties Wood = ModAPI.FindPhysicalProperties("Wood");
        public static readonly PhysicalProperties Rod = ModAPI.FindSpawnable("Rod").Prefab.GetComponent<PhysicalBehaviour>().Properties;
    }

    public static class Layers
    {
        public static int Default = 0;
        public static int TransparentFX = 1;
        public static int IgnoreRaycast = 2;
        public static int Water = 4;
        public static int UI = 5;
        public static int PostProcessing = 8;
        public static int Objects = 9;
        public static int Debris = 10;
        public static int Bounds = 11;
        public static int Overlay = 12;
        public static int CollidingDebris = 13;
        public static int Portal = 14;
        public static int LightSprite = 15;
        public static int ScreenUI = 16;
        public static int Energy = 17;
        public static int HoverSurface = 18;
        public static int ImmobilityField = 19;
        public static int Thumbnail = 31;

        public static class Sorting
        {
            public static string Bottom = "Bottom";
            public static string Background = "Background";
            public static string Default = "Default";
            public static string Portals = "Portals";
            public static string Foreground = "Foreground";
            public static string Bubbles = "Bubbles";
            public static string Top = "Top";
            public static string Decals = "Decals";
        }
    }

    public static class ParticleEffects
    {
        public static string BlasterImpact = "BlasterImpact";
        public static string FuseBlown = "FuseBlown";
        public static string MetalHit = "MetalHit";
        public static string Disintegration = "Disintegration";
        public static string BlasterImpactHole = "BlasterImpactHole";
        public static string Spark = "Spark";
        public static string WoodHit = "WoodHit";
        public static string PinkExplosion = "PinkExplosion";
        public static string EnormousExplosion = "EnormousExplosion";
        public static string BloodExplosion = "BloodExplosion";
        public static string BigZap = "BigZap";
        public static string BigExplosion = "BigExplosion";
        public static string HugeZap = "HugeZap";
        public static string Ricochet = "Ricochet";
        public static string BrokenElectronicsSpark = "BrokenElectronicsSpark";
        public static string Explosion = "Explosion";
        public static string RedBarrelExplosion = "RedBarrelExplosion";
        public static string Flash = "Flash";
        public static string IonExplosion = "IonExplosion";
        public static string Vapor = "Vapor";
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
                if(contextMenu.activeInHierarchy)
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

            if(!transform.root.GetComponent<AbilityMenus>())
                transform.root.gameObject.AddComponent<AbilityMenus>();

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].Item1.transform.SetParent(ui.transform.FindChild("Scroll View").FindChild("Viewport").FindChild("Content"));
                Buttons[i].Item1.transform.localScale = Vector3.one;
            }
        }

        public void OnEnable()
        {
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
            if(!contextMenu)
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

    public static class Functions{
        public static void CreatePicker<T>(UnityAction<T> PickedFunction) where T : Component
        {
            GameObject Picker = new GameObject("Picker");
            Picker PickerComponent = Picker.AddComponent<Picker>();
            PickerComponent.Upds(PickedFunction);
        }
        public static Texture2D Clone(Texture2D Tex){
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
        public static Sprite Clone(Sprite spr)
        {
            return Sprite.Create(Clone(spr.texture), new Rect(spr.textureRect.position-spr.textureRectOffset, spr.rect.size), Vector2.one * .5f, spr.pixelsPerUnit, 0U, SpriteMeshType.FullRect, spr.border, false);
        }
        public static Sprite Clone(Sprite spr, Texture2D tex){
            return Sprite.Create(tex, new Rect(spr.textureRect.position-spr.textureRectOffset, spr.rect.size), Vector2.one*.5f, spr.pixelsPerUnit, 0U, SpriteMeshType.FullRect, spr.border, false);
        }
        public static int GetArea(Texture2D Tex, Rect rect = default){
            int res = 0;
            if (rect != default){
                foreach (Color i in Tex.GetPixels((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height)){
                    if (i.a > 0) ++res;
                }
            }
            else{
                foreach (Color i in Tex.GetPixels()){
                    if (i.a > 0) ++res;
                }
            }
            return res;
        }
    }

    public class MovementParent : MonoBehaviour{
        public Transform Parent;
        public Vector3 Offset;
        public void Update(){
            if (Parent) transform.position = Parent.TransformPoint(Offset);
        }
    }

    public class Picker : MonoBehaviour{
        private LightSprite Light;
        public void Upds<T>(UnityAction<T> Action) where T:Component{
            Light = ModAPI.CreateLight(null, Color.yellow, 1, 3);
            StartCoroutine(Upd(Action));
        }
        public IEnumerator Upd<T>(UnityAction<T> Action) where T:Component{
            Light.transform.position = Global.main.MousePosition;
            if (Input.GetMouseButtonDown(0) && SelectionController.Main.CurrentlyUnderMouse){
                Component Comp = SelectionController.Main.CurrentlyUnderMouse.gameObject.GetComponent(typeof(T));
                if (Comp){
                    Action.Invoke((T)Comp);

                    Destroy(Light.gameObject);
                    Destroy(gameObject);
                }
            }
            yield return new WaitForEndOfFrame();
            StartCoroutine(Upd(Action));
        }
    }
}
