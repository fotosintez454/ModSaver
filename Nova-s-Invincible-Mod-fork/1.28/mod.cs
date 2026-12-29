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
        public static string CategoryName = "Nova's Invincible Mod";

        public static GameObject GreenBurst;

        public static Transform portalEntrance, portalExit;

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
        public static Sprite Wall = ModAPI.LoadSprite("Art/Objects/Wall.png");
        public static Sprite Portal = ModAPI.LoadSprite("Art/Objects/Portal.png");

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
        public static AudioClip PortalSFX = ModAPI.LoadSound("Sounds/Portal.wav");

        public static AudioClip Electricity = ModAPI.LoadSound("Sounds/Electricity.wav");
        public static AudioClip Thunder = ModAPI.LoadSound("Sounds/Thunder.wav");
        public static AudioClip Wind = ModAPI.LoadSound("Sounds/Wind.wav");
        public static AudioClip Winder = ModAPI.LoadSound("Sounds/Winder.wav");
        public static AudioClip Vibrate = ModAPI.LoadSound("Sounds/Vibrate.wav");
        public static AudioClip Cloth = ModAPI.LoadSound("Sounds/Cloth.wav");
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

            public static TargettedLimb GetTargettedLimb(LimbBehaviour go)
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

            public static void CreateAndroid(string name, string description, string FileName, string Thumbname, Action<GameObject> AfterSpawn = null, string OrderOverride = null)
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
                        OriginalItem = ModAPI.FindSpawnable("Android"),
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
                            menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/" + Thumbname + ".png"), ModAPIPlus.LimbSprites("Art/Skins/" + FileName + "/"));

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
            Settings.main.AddSetting("Slow Motion Speed", "Adjust the slow motion speed", "SlowMotionSpeed", 0.1f, typeof(float), 0.01f, 0.1f);
            Settings.main.AddSetting("Capes", "When disabled, no characters will spawn with capes", "UseCapes", true, typeof(bool));
            Settings.main.AddSetting("Invincible Strength", "Adjust Invincible's durability and strength (0 = No powers, 15 = Omni-Man, 45 = Conquest, 75 = Thragg, etc)", "InvincibleStrength", 15, typeof(int), 0, 100);
            Settings.main.AddSetting("Allen Strength", "Adjust Allen's durability and strength (0 = No powers, 15 = Omni-Man, 45 = Conquest, 75 = Thragg, etc)", "AllenStrength", 25, typeof(int), 0, 100);
            Settings.main.AddSetting("Explode Entities", "Toggles whether Rex's bomb touch ability works on living creatures!", "BombShit", false, typeof(bool));
            Settings.main.AddSetting("Flight Stun", "Adjust the duration that a character is stunned when hit while flying", "KnockoutTime", 1.5f, typeof(float), 0f, 5f);
            Settings.main.LoadAll();
            #endregion
        }

        public static void Main()
        {
             ModAPI.RegisterCategory(CategoryName, "Category for Nova's Invincible Mod", ModAPI.LoadSprite("icon.png"));

            ModAPIPlus.CreateHuman("Invincible", "You might as well give up, I'm.. [title card]", "Invincible", "Invincible", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var str = Settings.main.Get<int>("InvincibleStrength");

                if (str > 0)
                {
                    SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), str / 2.4f, str).EnablePower();
                    Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                    SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();

                    foreach (var limb in person.Limbs)
                        if (limb.name.Contains("LowerArm"))
                            SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), str).EnablePower();

                    var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                    newprops.Burnrate = 0;
                    newprops.Flammability = 0;
                    newprops.SparksOnSlide = false;
                    newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                    newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                    newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop;
                    newprops.ShotImpact = null;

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

                    Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                    person.Limbs[1].GetComponent<Flight>().EnablePower();
                }
                else
                {
                    Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                    SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                }

                var menu = Instance.GetComponent<TextureMenu>();

                menu.AddButton("Maskless", ModAPI.LoadSprite("Art/Thumbnails/Maskless.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Maskless/"));
                menu.AddButton("Blue Suit", ModAPI.LoadSprite("Art/Thumbnails/Blue Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Blue Suit/"));
                menu.AddButton("Blue Suit Battle Damaged", ModAPI.LoadSprite("Art/Thumbnails/Hurt Blue.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Hurt Blue/"));
                menu.AddButton("Hurt", ModAPI.LoadSprite("Art/Thumbnails/Hurt.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Hurt/"), null, null, ModAPI.LoadSprite("Art/Skins/Superman/Cape.png"), ModAPI.LoadSprite("Art/Skins/Superman/CapeThing.png"));
                menu.AddButton("Mark Grayson", ModAPI.LoadSprite("Art/Thumbnails/Mark Grayson.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Mark Grayson/"));
                menu.AddButton("Homemade", ModAPI.LoadSprite("Art/Thumbnails/homemade.png"), ModAPIPlus.LimbSprites("Art/AltSkins/homemade/"));
                menu.AddButton("Coalition of Planets", ModAPI.LoadSprite("Art/Thumbnails/Coalition.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Coalition/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Coalition/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Coalition/CapeThing.png"));
                menu.AddButton("Mohawkvincible", ModAPI.LoadSprite("Art/Thumbnails/Mohawkvincible.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Mohawkvincible/"));
                menu.AddButton("Sinister Mark", ModAPI.LoadSprite("Art/Thumbnails/SinisterMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/SinisterMark/"), null, null, ModAPI.LoadSprite("Art/AltSkins/SinisterMark/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/SinisterMark/CapeThing.png"));
                menu.AddButton("Omni Mark", ModAPI.LoadSprite("Art/Thumbnails/OmniMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/OmniMark/"), null, null, ModAPI.LoadSprite("Art/AltSkins/OmniMark/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/OmniMark/CapeThing.png"));
                menu.AddButton("Goggle Mark", ModAPI.LoadSprite("Art/Thumbnails/BugEyedMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/BugEyedMark/"));
                menu.AddButton("Gay Mark", ModAPI.LoadSprite("Art/Thumbnails/GayMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/GayMark/"));
                menu.AddButton("Flaxan Mark", ModAPI.LoadSprite("Art/Thumbnails/FlaxanMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/FlaxanMark/"));
                menu.AddButton("Masked Mark", ModAPI.LoadSprite("Art/Thumbnails/MaskedMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/MaskedMark/"));
                menu.AddButton("Mustache Mark", ModAPI.LoadSprite("Art/Thumbnails/MustacheMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/MustacheMark/"));
                menu.AddButton("No Goggles Mark", ModAPI.LoadSprite("Art/Thumbnails/NoGogglesMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/NoGogglesMark/"));
                menu.AddButton("Prisoner Mark", ModAPI.LoadSprite("Art/Thumbnails/PrisonerMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/PrisonerMark/"));
                menu.AddButton("Shiesty Mark", ModAPI.LoadSprite("Art/Thumbnails/ShiestyMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/ShiestyMark/"));
                menu.AddButton("Stripes Mark", ModAPI.LoadSprite("Art/Thumbnails/StripesMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/StripesMark/"));
                menu.AddButton("Tracksuit Mark", ModAPI.LoadSprite("Art/Thumbnails/TracksuitMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/TracksuitMark/"));
                menu.AddButton("Viltrumite Mark", ModAPI.LoadSprite("Art/Thumbnails/ViltrumiteMark.png"), ModAPIPlus.LimbSprites("Art/AltSkins/ViltrumiteMark/"));
                menu.AddButton("Whatsappvincible", ModAPI.LoadSprite("Art/Thumbnails/Whatsappvincible.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Whatsappvincible/"));
                menu.AddButton("Hubvincible", ModAPI.LoadSprite("Art/Thumbnails/Hubvincible.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Hubvincible/"));
                menu.AddButton("Bulletproof", ModAPI.LoadSprite("Art/Thumbnails/InvBP.png"), ModAPIPlus.LimbSprites("Art/AltSkins/InvBP/"));
                menu.AddButton("Emperor", ModAPI.LoadSprite("Art/Thumbnails/Emperor.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Emperor/"), null, null, ModAPI.LoadSprite("Art/AltSkins/Emperor/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/Emperor/CapeThing.png"));
            }, "a");

            ModAPIPlus.CreateHuman("Omni-Man", "\"Why did you make me do this? You're fighting so you can watch everyone around you die. Think, Mark! You'll outlast every fragile, insignificant being on this planet. You'll live to see this world crumble to dust and blow away! Everyone and everything you know will be gone! What will you have after five hundred years?\" \n\n Strength: 15", "Omni-Man", "Omni-Man", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 5f, 15f);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Omni-Man/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Omni-Man/CapeThing.png"));

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, Limbs, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 15).EnablePower();
                    }

                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                }

                menu.AddButton("Battle Damaged", ModAPI.LoadSprite("Art/Thumbnails/HurtOmni.png"), ModAPIPlus.LimbSprites("Art/AltSkins/HurtOmni/"), null, null, ModAPI.LoadSprite("Art/AltSkins/HurtOmni/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/HurtOmni/CapeThing.png"));
                menu.AddButton("Beard", ModAPI.LoadSprite("Art/Thumbnails/Omnibeard.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Omnibeard/"), null, null, ModAPI.LoadSprite("Art/AltSkins/HurtOmni/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/HurtOmni/CapeThing.png"));
                menu.AddButton("Viltrum", ModAPI.LoadSprite("Art/Thumbnails/ViltrumOmni.png"), ModAPIPlus.LimbSprites("Art/AltSkins/ViltrumOmni/"));
                menu.AddButton("Emperor", ModAPI.LoadSprite("Art/Thumbnails/EmperorOmni.png"), ModAPIPlus.LimbSprites("Art/AltSkins/EmperorOmni/"), null, null, ModAPI.LoadSprite("Art/AltSkins/EmperorOmni/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/EmperorOmni/CapeThing.png"));
                menu.AddButton("Coalition of Planets", ModAPI.LoadSprite("Art/Thumbnails/CoalitionOmni.png"), ModAPIPlus.LimbSprites("Art/AltSkins/CoalitionOmni/"), null, null, ModAPI.LoadSprite("Art/AltSkins/CoalitionOmni/Cape.png"), ModAPI.LoadSprite("Art/AltSkins/CoalitionOmni/CapeThing.png"));
            }, "a");

            ModAPIPlus.CreateHuman("Atom Eve", "\"I see it all now. Every single molecule around us. I can touch them, taste them, control them.\"", "Atom Eve", "Atom Eve", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.5f);
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                DoomForcefield.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Forcefield.png")).EnablePower();

                Action<GameObject> createConstructs = new Action<GameObject>((Instance2) =>
                {
                    Instance2.GetComponent<Rigidbody2D>().mass = 3;
                    Instance2.GetComponent<PhysicalBehaviour>().Properties = Instantiate(PhysicalProperty.Excalibur);
                    Instance2.GetComponent<PhysicalBehaviour>().Properties.IgnoreStabResistance = true;
                    Instance2.GetComponent<PhysicalBehaviour>().Properties.SharpAxes = new List<SharpAxis> { new SharpAxis(Vector2.down, -0.2f, 0.2f, false, true) }.ToArray();
                });

                ConstructLauncher.SetPower(person, person.Limbs[13], ModAPI.LoadSprite("Art/UI/Icons/Wall.png"), ModAPI.LoadSprite("Art/Objects/Wall.png"), "Wall Construct", null, true, true, true, Color.white);
                ConstructLauncher.SetPower(person, person.Limbs[11], ModAPI.LoadSprite("Art/UI/Icons/Wall.png"), ModAPI.LoadSprite("Art/Objects/Wall.png"), "Wall Construct", null, true, true, true, Color.white).EnablePower();

                ConstructLauncher.SetPower(person, person.Limbs[13], ModAPI.LoadSprite("Art/UI/Icons/Wall.png"), ModAPI.LoadSprite("Art/Objects/Stabby2.png"), "Shard Construct", createConstructs, false, true, true, Color.white).EnablePower();
                ConstructLauncher.SetPower(person, person.Limbs[11], ModAPI.LoadSprite("Art/UI/Icons/Wall.png"), ModAPI.LoadSprite("Art/Objects/Stabby2.png"), "Shard Construct", createConstructs, false, true, true, Color.white);

                person.Limbs[11].gameObject.AddComponent<AbilityCycler>().targetPowers = TargettedLimb.FrontArm;
                person.Limbs[13].gameObject.AddComponent<AbilityCycler>().targetPowers = TargettedLimb.BackArm;

                Repulsor.SetPower(person, person.Limbs[13], ModAPI.LoadSprite("Art/UI/Icons/Green Beam.png"), new Color32(245, 132, 143, 255));
                Repulsor.SetPower(person, person.Limbs[11], ModAPI.LoadSprite("Art/UI/Icons/Green Beam.png"), new Color32(245, 132, 143, 255));

                Thruster.SetPower(person, person.Limbs[9], ModAPI.LoadSprite("Art/UI/Icons/Thruster.png"), new Color32(245, 132, 143, 255), new Color32(245, 132, 143, 255)).EnablePower();
                Thruster.SetPower(person, person.Limbs[6], ModAPI.LoadSprite("Art/UI/Icons/Thruster.png"), new Color32(245, 132, 143, 255), new Color32(245, 132, 143, 255)).EnablePower();
                
                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Invincible", ModAPI.LoadSprite("Art/Thumbnails/invincible eve.png"), ModAPIPlus.LimbSprites("Art/AltSkins/invincible eve/"));
                menu.AddButton("Atom Eve Special", ModAPI.LoadSprite("Art/Thumbnails/ChildEve.png"), ModAPIPlus.LimbSprites("Art/AltSkins/ChildEve/"));
            }, "a");

            ModAPIPlus.CreateHuman("Rexsplode", "\"My entire god damn skeleton, dickhead.\"", "Rexsplode", "Rexsplode", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                person.Limbs[0].GetComponent<SpriteRenderer>().sortingLayerName = person.Limbs[1].GetComponent<SpriteRenderer>().sortingLayerName;
                person.Limbs[0].GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[1].GetComponent<SpriteRenderer>().sortingOrder - 1;

                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.5f);
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                SuicideExplosion.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Explosion.png"), new Color32(145, 55, 0, 255), ModAPIPlus.LimbSprites("Art/TempForScripts/Skeleton/")).EnablePower();

                foreach (var item in person.Limbs)
                    if (item.name.Contains("LowerArm"))
                    {
                        SuperBombTouch.SetPower(person, item, ModAPI.LoadSprite("Art/UI/Icons/Bomb Touch.png"));
                        BombTouch.SetPower(person, item, ModAPI.LoadSprite("Art/UI/Icons/Bomb Touch.png")).EnablePower();
                        item.gameObject.AddComponent<AbilityCycler>().targetPowers = ModAPIPlus.GetTargettedLimb(item.gameObject);
                    }

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            var aa = ModAPIPlus.LimbSprites("Art/Skins/Duplikate/");
            Action<GameObject> kate = null;
            kate = (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SuperMass.SetPower(person, null, 0.5f, 4);
                SlowHealing.SetPower(person, null).EnablePower();
                Fighter.SetPower(person, null).EnablePower();

                Clone.SetPower(person, person.Limbs[0], null, null, new List<List<Sprite>>{ aa }, kate).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
            };

            ModAPIPlus.CreateHuman("Dupli-Kate", "\"I went through worse\"", "Duplikate", "Duplikate", kate, "a");

            ModAPIPlus.CreateHuman("Shrinking Rae", "\"When my parents discovered I had powers, they went all in on it. Suddenly, instead of soccer in the backyard, I'm learning chokeholds and bomb defusals\"", "Shrinking Rae", "Shrinking Rae", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.5f);
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                SizeChange.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Size Change.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Bulletproof", "\"Come on, man, I know your type. Be better.\"\n\n Strength: 5", "Bulletproof", "Bulletproof", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1f, 5f);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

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

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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
                menu.AddButton("Invincible", ModAPI.LoadSprite("Art/Thumbnails/BPInv.png"), ModAPIPlus.LimbSprites("Art/AltSkins/BPInv/"));
            }, "a");

            ModAPIPlus.CreateAndroid("Robot", "\"To honor my friend and everything he meant to me, I am changing my name from Rudy to Rex... so that much of him, at least, will survive. I only hope that I can live up to his courage and sacrifice. He will be deeply missed.\"", "Robot", "Robot", (Instance) =>
            {
                
                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), false).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = true;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = true;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }

                    if (Limbs.name.Contains("LowerArm"))
                    {
                        Repulsor.SetPower(person, Limbs, ModAPI.LoadSprite("Art/UI/Icons/Repulsor.png"), ColorPlus.Orange).EnablePower();
                    }
                }
                var menu = Instance.GetComponent<TextureMenu>();
                menu.AddButton("Black Armour", ModAPI.LoadSprite("Art/Thumbnails/robot2.png"), ModAPIPlus.LimbSprites("Art/AltSkins/robot2/"));

            }, "a");

            ModAPIPlus.CreateHuman("Monster Girl", "\"Still think I'm adorable?\"\n\n Strength: 10", "Monster Girl", "Monster Girl", (Instance) =>
            {
                Instance.transform.localScale = new Vector3(Instance.transform.localScale.x > 0 ? 0.8f : -0.8f, 0.8f, 0.8f);

                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"), 7, true);

                Transforming.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Transform.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Monster/")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();
            }, "a");

            ModAPIPlus.CreateHuman("Shapesmith", "\"Because I am a normal, human, superhero.\"", "Shapesmith", "Shapesmith", (Instance) =>
            {
                
                var person = Instance.GetComponent<PersonBehaviour>();

                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.5f);
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                StretchyManager.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Stretch.png")).EnablePower();
                Transformation.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Transform.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("The Immortal", "\"Where is Omni-Man?! Where is he?!\"\n\n Strength: 4", "Immortal", "Immortal", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 2.0f);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), true).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 5).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

            ModAPIPlus.CreateHuman("Darkwing", "\"Luckily, I don't have to be everywhere, only where I'm needed.\"", "Darkwing", "Darkwing", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1f, 3);
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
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

            ModAPIPlus.CreateHuman("Martian Man", "\"No Nikki, you know guardians business is too dangerous for human children.\"", "Martian Man", "Martian Man", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1f, 7);
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                StretchyManager.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Stretch.png")).EnablePower();
                Transformation.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Transform.png")).EnablePower();
                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Aquarius", "\"Finally, some action!\"", "Aquarius", "Aquarius", (Instance) =>
            {
                
                var person = Instance.GetComponent<PersonBehaviour>();

                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1.5f, 12);
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                WaterSpray.SetPower(person, person.Limbs[13], ModAPI.LoadSprite("Art/UI/Icons/WaterSpray.png")).EnablePower();
                WaterSpray.SetPower(person, person.Limbs[11], ModAPI.LoadSprite("Art/UI/Icons/WaterSpray.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Green Ghost", "\"Oh no.\"", "Green Ghost", "Green Ghost", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.5f);
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png")).EnablePower();
                Phase.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Phase.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("War Woman", "\"Regardless, it's him or us.\"\n\n Strength: 3", "War Woman", "War Woman", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 2f, 3);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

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

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

            ModAPIPlus.CreateHuman("Red Rush", "\"Olga please, you can't see things how I do, my perception is just as fast as I am, the briefest conversation with anyone seems like hours to me, it's agony!\"", "Red Rush", "Red Rush", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.7f, 8f);
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                Speedster.SetPower(person, person.Limbs[0], Color.red, new Color(0.6686f, 0, 0, 0.4235f), ModAPI.LoadSprite("Art/UI/Icons/Speed.png")).EnablePower();
                Vibration.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Vibration.png")).EnablePower();
                SpeedMirage.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Mirage.png"));

                foreach (var limb in person.Limbs) 
                    if (limb.name.Contains("LowerArm"))
                    {
                        HandPhase.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/HandPhase.png")).EnablePower();
                        TornadoArms.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Wind.png"));
                    }

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Allen The Alien", "\"Because sometimes, to save the entire universe, you have to be Allen The Alien!\"\n\n Base Strength: 25", "Allen The Alien", "Allen The Alien", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
                }
                else
                {
                    Instance.transform.localScale = new Vector3(-1.3f, 1.3f, 1.3f);
                }

                var person = Instance.GetComponent<PersonBehaviour>();

                var str = Settings.main.Get<int>("InvincibleStrength");

                if (str > 0)
                {
                    SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), str / 2.4f, str).EnablePower();
                    Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                    SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                    Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                    person.Limbs[1].GetComponent<Flight>().EnablePower();

                    var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                    newprops.Burnrate = 0;
                    newprops.Flammability = 0;
                    newprops.SparksOnSlide = false;
                    newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                    newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                    newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

                    foreach (var limb in person.Limbs)
                    {
                        if (limb.name.Contains("LowerArm"))
                        {
                            SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), str).EnablePower();
                        }
                    }
                }
                else
                {
                    Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                    SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                }

                var menu = Instance.GetComponent<TextureMenu>();
            }, "a");

            ModAPIPlus.CreateHuman("Angstrom Levy", "\"Go! Destroy everything in your path! Make them see Invincible! Make them fear Invincible! Make them hate...!\"\n\n Strength: 9", "Angstrom", "Angstrom", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 3f, 9f).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if(limb.name.Contains("LowerArm"))
                    {
                        PortalGun.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Portal.png")).EnablePower();
                        ConstructLauncher.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Wall.png"), ModAPI.LoadSprite("Art/Objects/Orb.png"), "Orb Kamikaze", null, true, false, false, Color.white);
                        limb.gameObject.AddComponent<AbilityCycler>().targetPowers = ModAPIPlus.GetTargettedLimb(limb.gameObject);
                    }

                    limb.ImmuneToDamage = true;
                }

                var menu = Instance.GetComponent<TextureMenu>();

                menu.AddButton("Season 2", ModAPI.LoadSprite("Art/Thumbnails/AngS2.png"), ModAPIPlus.LimbSprites("Art/AltSkins/AngS2/"));
                menu.AddButton("Civilian", ModAPI.LoadSprite("Art/Thumbnails/AngCiv.png"), ModAPIPlus.LimbSprites("Art/AltSkins/AngCiv/"));
            }, "a");

            ModAPIPlus.CreateHuman("Powerplex", "\"What's wrong with all of you?! He caused this. Every dead body you find is a person he killed. This is all Invincible's fault!\"", "Powerplex", "Powerplex", (Instance) =>
            {
                
                var person = Instance.GetComponent<PersonBehaviour>();

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), true).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                ElectricAura.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Electric Aura.png")).EnablePower();
                ElectricFlight.SetPower(person, person.Limbs[6], ModAPI.LoadSprite("Art/UI/Icons/Electric Flight.png")).EnablePower();
                ElectricFlight.SetPower(person, person.Limbs[9], ModAPI.LoadSprite("Art/UI/Icons/Electric Flight.png")).EnablePower();
                ElectricTelekinesis.SetPower(person, person.Limbs[11], ModAPI.LoadSprite("Art/UI/Icons/Electric TK.png"), Color.yellow).EnablePower();
                ElectricTelekinesis.SetPower(person, person.Limbs[13], ModAPI.LoadSprite("Art/UI/Icons/Electric TK.png"), Color.yellow).EnablePower();

            }, "a");

            ModAPIPlus.CreateHuman("King Lizard", "", "King Lizard", "King Lizard", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                person.Limbs[0].GetComponent<SpriteRenderer>().sortingLayerName = person.Limbs[1].GetComponent<SpriteRenderer>().sortingLayerName;
                person.Limbs[0].GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[1].GetComponent<SpriteRenderer>().sortingOrder - 1;

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Iguana", "", "Iguana", "Iguana", (Instance) =>
            {
                
                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Salamander", "", "Salamander", "Salamander", (Instance) =>
            {
                
                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Komodo Dragon", "", "Komodo", "Komodo", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(1.40f, 1.40f, 1.40f);
                }
                else
                {
                    Instance.transform.localScale = new Vector3(-1.40f, 1.40f, 1.40f);
                }


                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1).EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Mauler Twins", "\"I'd say I'll miss you, brother, but I can always make another one.\"\n\n Strength: 3", "Mauler Twins", "Mauler Twins", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(1.40f, 1.40f, 1.40f);
                }
                else
                {
                    Instance.transform.localScale = new Vector3(-1.40f, 1.40f, 1.40f);
                }

                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 2, 3).EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Titan", "\"I'm gonna make this city better for a lot of people... but some people come first.\"\n\n Strength: 7", "Titan", "Titan", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"), 7).EnablePower();

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

                StoneTransforming.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Stone Transform.png"), ModAPIPlus.LimbSprites("Art/AltSkins/RockTitan/")).EnablePower();

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = false;
                    Limbs.CirculationBehaviour.ImmuneToDamage = true;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = false;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }

                var hood = ModAPIPlus.CreateChildObject(ModAPI.LoadSprite("Art/Objects/Hood.png"), person.Limbs[0].transform);

                person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Event.AddListener(new UnityAction(() =>
                {
                    hood.SetActive(!hood.activeSelf);
                    ModAPIPlus.PlayClip(Mod.Cloth, person.Limbs[0].transform.position);
                }));
            }, "a");

            ModAPIPlus.CreateHuman("Doc Seismic", "", "Seismic", "Seismic", (Instance) =>
            {
                
                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                ShockerArms.SetPower(person, person.Limbs[13], ModAPI.LoadSprite("Art/UI/Icons/Shockwave.png")).EnablePower();
                ShockerArms.SetPower(person, person.Limbs[11], ModAPI.LoadSprite("Art/UI/Icons/Shockwave.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Flaxan", "", "Flaxan", "Flaxan", (Instance) =>
            {
                
                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"), false).EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Conquest", "\"I am a victim of my own success. \"Conquest\". I don't even get a real name, only a purpose. I am capable of so much more and no one sees it. Some days I feel so alone I could cry, but I don't. I never do. Because what would be the point? Not a single person in the entire universe would care. Take it to your grave.\" \n\n Strength: 45", "Conquest", "Conquest", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(1.20f, 1.20f, 1.20f);
                }
                else
                {
                    Instance.transform.localScale = new Vector3(-1.20f, 1.20f, 1.20f);
                }

                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 20f, 45);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 25).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

            ModAPIPlus.CreateHuman("Thragg", "\"I deserve to lead! I'm what our people need! I don't care what is decreed--what your bloodline earns you!\"\n\n Stength: 75", "Thragg", "Thragg", (Instance) =>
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
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 35.0f, 75f);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower(); 
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 50).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

            ModAPIPlus.CreateHuman("Anissa", "\"Don't move. I'm stronger than you. I'm faster that you. And you better know I'm smarter than you. So don't move. You so much as touch me and it'll set me off.\"\n\n Strength: 14", "Anissa", "Anissa", (Instance) =>
            {

                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 3.5f, 14f);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower(); 
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 20).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

            ModAPIPlus.CreateHuman("Thula", "Strength: 10", "Thula", "Thula", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 3.5f, 10f);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 15).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

                var cape = DynamicCloth.CreateCloth(person, person.Limbs[0], ModAPI.LoadTexture("Art/Objects/Pony.png"), new Vector3(-5, -5) * ModAPI.PixelSize);

                foreach (var point in cape.capePoints)
                {
                    point.GetComponent<Rigidbody2D>().mass = 0.5f;
                }

                cape.lineRenderer.sortingLayerName = Layers.Sorting.Top;
                cape.lineRenderer.sortingOrder = 10;

                var stabby = ModAPI.CreatePhysicalObject("Stabber", ModAPI.LoadSprite("Art/Objects/Stabby.png"));
                stabby.GetComponent<Rigidbody2D>().mass = 4;
                
                var ph = stabby.GetComponent<PhysicalBehaviour>();

                ph.Properties = Instantiate(PhysicalProperty.Excalibur);
                ph.Properties.SharpAxes = ModAPI.FindSpawnable("Spike Rifle").Prefab.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab.GetComponent<PhysicalBehaviour>().Properties.SharpAxes;
                ph.Properties.HardImpact = ModAPI.FindSpawnable("Spike Rifle").Prefab.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab.GetComponent<PhysicalBehaviour>().Properties.HardImpact;
                ph.Properties.SoftImpact = ModAPI.FindSpawnable("Spike Rifle").Prefab.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab.GetComponent<PhysicalBehaviour>().Properties.SoftImpact;
                
                ph.Properties.SharpAxes[0].LooseUpperLimit = false;
                ph.Properties.SharpAxes[0].LooseLowerLimit = true;
                ph.Properties.SharpAxes[0].UpperLimit = 8 * ModAPI.PixelSize; 
                ph.Properties.SharpAxes[0].LowerLimit = -8 * ModAPI.PixelSize;
                ph.Properties.SharpAxes[0].Axis = new Vector2(0, -1);

                ph.HoldingPositions = new List<Vector3>() { new Vector2(0, 0.2f) }.ToArray();

                stabby.transform.parent = person.Limbs[0].transform;
                stabby.transform.position = cape.capePoints[19].transform.position + new Vector3(0, -0.5f);

                var hin = stabby.AddComponent<HingeJoint2D>();
                hin.connectedBody = cape.capePoints[19].GetComponent<Rigidbody2D>();
                hin.autoConfigureConnectedAnchor = false;
                hin.anchor = new Vector2(0, 0.2f);
                hin.connectedAnchor = Vector2.zero;

            }, "a");

            ModAPIPlus.CreateHuman("Vindor", "Strength: 10", "Vindor", "Vindor", (Instance) =>
            {

                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 5f, 10f);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 10).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

            ModAPIPlus.CreateHuman("Lucan", "Strength: 15", "Lucan", "Lucan", (Instance) =>
            {

                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 10f, 15f);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 10).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

            ModAPIPlus.CreateHuman("Kregg", "Strength: 15", "Kregg", "Kregg", (Instance) =>
            {

                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 10f, 15f);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                var menu = Instance.GetComponent<TextureMenu>();

                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.Limbs[1].GetComponent<Flight>().EnablePower();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 10).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

            ModAPIPlus.CreateHuman("Battle Beast", "\"Long have I waited for such a worthy challenge. I will savor this. And if this conflict brings about the end of my life, I will savor it all the more.\"\n\n Strength: 75", "Battle Beast", "Battle Beast", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(1.45f, 1.45f, 1.45f);
                }
                else
                {
                    Instance.transform.localScale = new Vector3(-1.45f, 1.45f, 1.45f);
                }

                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 35f, 75);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                var menu = Instance.GetComponent<TextureMenu>();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 50).EnablePower();
                    }
                }

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

            ModAPIPlus.CreateHuman("Tech Jacket", "Strength: 10", "Tech Jacket", "Tech Jacket", (Instance) =>
            {

                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 3.5f, 10);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                var menu = Instance.GetComponent<TextureMenu>();

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        SuperPunch.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/SuperPunch.png"), 5).EnablePower();
                    }
                }

                Repulsor.SetPower(person, person.Limbs[13], ModAPI.LoadSprite("Art/UI/Icons/Green Beam.png"), ColorPlus.Teal).EnablePower();
                Repulsor.SetPower(person, person.Limbs[11], ModAPI.LoadSprite("Art/UI/Icons/Green Beam.png"), ColorPlus.Teal).EnablePower();

                Thruster.SetPower(person, person.Limbs[9], ModAPI.LoadSprite("Art/UI/Icons/Thruster.png"), ColorPlus.Teal, ColorPlus.Teal).EnablePower();
                Thruster.SetPower(person, person.Limbs[6], ModAPI.LoadSprite("Art/UI/Icons/Thruster.png"), ColorPlus.Teal, ColorPlus.Teal).EnablePower();

                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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

            ModAPIPlus.CreateHuman("Cecil Stedman", "\"We can be the good guys, or we can be the guys that save the world. We can't be both.\"", "Cecil Stedman", "Cecil Stedman", (Instance) =>
            {

                var person = Instance.GetComponent<PersonBehaviour>();

                Teleport.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Teleport.png"));
                person.Limbs[0].GetComponent<Teleport>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();


            }, "a");

            ModAPIPlus.CreateAndroid("Reanimen", "", "Reanimen", "Reanimen", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var newprops = Instantiate(PhysicalProperty.AndroidArmour);

                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = false;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Donald Ferguson", "\"Each time I died, each time I was put back together, it was because I helped make this world a little better. You did the same when you fought back against Sinclair, when you saved Invincible and William's lives. We're not our bodies. We're the decisions we make, the lives we change, the people we love. Or who love us. I don't need to forget that, and neither do you.\"", "Donald Ferguson", "Donald Ferguson", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                var newprops = ModAPI.FindPhysicalProperties("Bulletproof");

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.ImmuneToDamage = false;
                    Limbs.CirculationBehaviour.ImmuneToDamage = false;
                    Limbs.PhysicalBehaviour.Properties = newprops;
                    Limbs.PhysicalBehaviour.BulletPenetration = false;
                    Limbs.PhysicalBehaviour.ReflectsLasers = false;
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }
            }, "a");

            ModAPIPlus.CreateHuman("Debbie Grayson", "\"No...Not me...I raised the boy who defied his father and saved this planet! From what you say, these worlds are extremely different. I know the son I raised and he’s no killer!\"", "Debbie Grayson", "Debbie Grayson", (Instance) =>
            {
                
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.GetComponent<TextureMenu>();


            }, "a");

            ModAPIPlus.CreateHuman("Oliver Grayson", "\"You act like you know everything, but do you ever think Dad was right?\"\n\n Strength: 5", "Oliver Grayson", "Oliver Grayson", (Instance) =>
            {
                Instance.transform.localScale = new Vector3(Instance.transform.localScale.x>0?0.8f:-0.8f, 0.8f, 0.8f);

                var person = Instance.GetComponent<PersonBehaviour>();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 2f, 5);
                person.GetComponent<SuperMass>().EnablePower();
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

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

                
                newprops.Burnrate = 0;
                newprops.Flammability = 0;
                newprops.SparksOnSlide = false;
                newprops.SoftImpact = ModAPI.FindPhysicalProperties("Human").SoftImpact;
                newprops.HardImpact = ModAPI.FindPhysicalProperties("Human").HardImpact;
                newprops.SlidingLoop = ModAPI.FindPhysicalProperties("Human").SlidingLoop; newprops.ShotImpact = null;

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


            ModAPIPlus.CreateObject("Rod", "Angstrom Orb", "Shoots lasers and floats and stuff i think", "Angstrom Orb", "Orb", (Instance) =>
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

            ModAPIPlus.CreateObject("Rod", "War Woman Mace", "knocks back enemies with lethal force", "War Woman Mace", "War Woman Mace", (Instance) =>
            {
                Instance.AddComponent<FighterObject>();
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1.5f;
                Instance.GetComponent<PhysicalBehaviour>().Properties = PhysicalProperty.Rod;
            }, "1");

            ModAPIPlus.CreateObject("Rod", "Battle Beast Mace", "knocks back enemies with lethal force", "Battle Beast Mace", "Mace", (Instance) =>
            {
                Instance.AddComponent<FighterObject>();
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 5.0f;
                Instance.GetComponent<PhysicalBehaviour>().Properties = PhysicalProperty.Rod;
            }, "1");

            ModAPIPlus.CreateObject("Blaster", "Flaxan Blaster", "A blaster used by the Flaxans", "Blaster", "Blaster", (instance) => 
            {
                foreach(var sr in instance.GetComponentsInChildren<SpriteRenderer>())
                {
                    if(sr.gameObject != instance)
                    {
                        sr.gameObject.SetActive(false);
                    }
                }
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
            ModAPI.Register<SlowMotionController>();
        }
    }

    public class Portal : MonoBehaviour
    {
        private Transform originalParent;
        [SkipSerialisation] public bool isEntrance;
        private Vector3 origLocalPos;
        public float targetSize;

        private Collider2D parentSurfaceCollider;

        private Collider2D[] portalColliders;

        private readonly HashSet<Collider2D> _ignoringParent = new HashSet<Collider2D>();

        private readonly Dictionary<PersonBehaviour, HashSet<Collider2D>> _personsInPortal = new Dictionary<PersonBehaviour, HashSet<Collider2D>>();

        private readonly HashSet<PersonBehaviour> _recentlyTeleported = new HashSet<PersonBehaviour>();

        private float _lastCleanup;
        private const float CleanupInterval = 0.5f;

        private void Start()
        {
            originalParent = transform.parent;

            var col = gameObject.AddComponent<BoxCollider2D>();
            col.size = new Vector2(ModAPI.PixelSize * 60f, ModAPI.PixelSize * 15f);
            col.offset = new Vector2(0f, ModAPI.PixelSize * 7.5f);
            col.isTrigger = true;

            var left = gameObject.AddComponent<BoxCollider2D>();
            left.size = new Vector2(ModAPI.PixelSize * 60f, ModAPI.PixelSize * 18f);
            left.offset = new Vector2(-ModAPI.PixelSize * 60f, -ModAPI.PixelSize * 10f);

            var right = gameObject.AddComponent<BoxCollider2D>();
            right.size = new Vector2(ModAPI.PixelSize * 60f, ModAPI.PixelSize * 18f);
            right.offset = new Vector2(ModAPI.PixelSize * 60f, -ModAPI.PixelSize * 10f);

            portalColliders = new[] { col, left, right };

            if (originalParent)
                parentSurfaceCollider = originalParent.GetComponent<Collider2D>();

            origLocalPos = transform.localPosition;
        }

        private void Update()
        {
            transform.parent = null;
            transform.localScale = new Vector3(Mathf.Lerp(transform.localScale.x, targetSize, 8f * Time.deltaTime), 1f, 1f);
            transform.parent = originalParent;
            transform.localPosition = origLocalPos;

            if (originalParent && originalParent.TryGetComponent(out Rigidbody2D rb))
            {
                if (!rb.isKinematic && rb.velocity.sqrMagnitude > 9f)
                {
                    ModAPI.CreateParticleEffect("Disintegration", transform.position);
                    RestoreAllParentCollisions();
                    Destroy(gameObject);
                    return;
                }
            }

            if (Time.unscaledTime - _lastCleanup > CleanupInterval)
            {
                _lastCleanup = Time.unscaledTime;
                CleanupStaleEntries();
            }
        }

        private void CleanupStaleEntries()
        {
            var personsToRemove = new List<PersonBehaviour>();
            foreach (var kvp in _personsInPortal)
            {
                if (kvp.Key == null || kvp.Value.Count == 0)
                {
                    personsToRemove.Add(kvp.Key);
                }
            }

            foreach (var person in personsToRemove)
            {
                _personsInPortal.Remove(person);
                if (!_recentlyTeleported.Contains(person))
                {
                    IgnorePersonVsParent(person, false);
                }
            }

            _recentlyTeleported.RemoveWhere(p => p == null);
        }

        private void OnDestroy()
        {
            RestoreAllParentCollisions();
        }

        #region Collision Helpers
        private IEnumerator TempIgnore(Collider2D a, Collider2D b, float time)
        {
            if (!a || !b) yield break;
            Physics2D.IgnoreCollision(a, b, true);
            yield return new WaitForSeconds(time);
            if (a && b)
                Physics2D.IgnoreCollision(a, b, false);
        }

        private void IgnorePersonVsParent(PersonBehaviour person, bool ignore)
        {
            if (!person || !parentSurfaceCollider) return;
            foreach (var limb in person.Limbs)
            {
                if (limb && limb.Collider)
                {
                    Physics2D.IgnoreCollision(limb.Collider, parentSurfaceCollider, ignore);
                    if (ignore) _ignoringParent.Add(limb.Collider);
                    else _ignoringParent.Remove(limb.Collider);
                }
            }
        }

        private void IgnoreObjectVsParent(Collider2D rootCol, bool ignore)
        {
            if (!rootCol || !parentSurfaceCollider) return;
            foreach (var c in rootCol.transform.GetComponentsInChildren<Collider2D>())
            {
                Physics2D.IgnoreCollision(c, parentSurfaceCollider, ignore);
                if (ignore) _ignoringParent.Add(c);
                else _ignoringParent.Remove(c);
            }
        }

        private bool IsPersonCollider(Collider2D col, out PersonBehaviour person)
        {
            person = null;
            if (!col) return false;

            if (col.TryGetComponent(out LimbBehaviour limb))
            {
                person = limb.Person;
                return person != null;
            }

            var root = col.transform.root;
            if (!root) return false;

            person = root.GetComponent<PersonBehaviour>();
            if (!person) return false;

            foreach (var l in person.Limbs)
            {
                if (!l) continue;
                if (l.transform == col.transform || col.transform.IsChildOf(l.transform))
                    return true;
            }
            person = null;
            return false;
        }
        #endregion

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (!col || col.transform == originalParent || !col.attachedRigidbody) return;

            bool isPerson = IsPersonCollider(col, out var person);
            if (isPerson)
            {
                if (!_personsInPortal.ContainsKey(person))
                    _personsInPortal[person] = new HashSet<Collider2D>();

                _personsInPortal[person].Add(col);

                if (!_recentlyTeleported.Contains(person))
                {
                    IgnorePersonVsParent(person, true);
                }
            }
            else
            {
                IgnoreObjectVsParent(col, true);
            }
        }

        private void RestoreAllParentCollisions()
        {
            if (!parentSurfaceCollider) return;
            foreach (var c in _ignoringParent)
            {
                if (c)
                    Physics2D.IgnoreCollision(c, parentSurfaceCollider, false);
            }
            _ignoringParent.Clear();
            _personsInPortal.Clear();
            _recentlyTeleported.Clear();
        }

        private void OnTriggerExit2D(Collider2D col)
        {
            if (!col || col.transform == originalParent || !col.attachedRigidbody || col.attachedRigidbody.isKinematic)
                return;

            var heading = col.transform.position - transform.position;
            float dot = Vector3.Dot(heading, transform.up);

            bool isPersonPart = IsPersonCollider(col, out var person);

            if (!isPersonPart)
            {
                if (dot > 0f)
                {
                    IgnoreObjectVsParent(col, false);
                }
                else
                {
                    AudioSource.PlayClipAtPoint(Mod.PortalSFX, transform.position);
                    if (isEntrance && Mod.portalExit != null)
                        TeleportThroughPortal(col, null, Mod.portalExit);
                    else if (!isEntrance && Mod.portalEntrance != null)
                        TeleportThroughPortal(col, null, Mod.portalEntrance);
                    else
                        IgnoreObjectVsParent(col, false);
                }
                return;
            }

            if (_personsInPortal.ContainsKey(person))
            {
                _personsInPortal[person].Remove(col);
            }

            if (dot > 0f)
            {
                if (_personsInPortal.ContainsKey(person) && _personsInPortal[person].Count == 0)
                {
                    _personsInPortal.Remove(person);

                    if (!_recentlyTeleported.Contains(person))
                    {
                        IgnorePersonVsParent(person, false);
                    }
                    else
                    {
                        _recentlyTeleported.Remove(person);
                    }
                }
                return;
            }

            bool allowTeleport = false;
            if (col.TryGetComponent(out LimbBehaviour limb))
                allowTeleport = limb.RoughClassification == LimbBehaviour.BodyPart.Head;

            if (allowTeleport)
            {
                AudioSource.PlayClipAtPoint(Mod.PortalSFX, transform.position);

                _recentlyTeleported.Add(person);

                _personsInPortal.Remove(person);

                if (isEntrance && Mod.portalExit != null)
                {
                    TeleportThroughPortal(col, person, Mod.portalExit);
                }
                else if (!isEntrance && Mod.portalEntrance != null)
                {
                    TeleportThroughPortal(col, person, Mod.portalEntrance);
                }
                else
                {
                    _recentlyTeleported.Remove(person);
                    IgnorePersonVsParent(person, false);
                }
            }
        }

        private void TeleportThroughPortal(Collider2D col, PersonBehaviour person, Transform destinationPortal)
        {
            if (!destinationPortal || !col) return;

            var destParentCollider = destinationPortal.parent ?
                destinationPortal.parent.GetComponent<Collider2D>() : null;

            var limbOffsets = new List<Vector2>();
            var heldOffsets = new List<Vector2>();

            if (person)
            {
                person.PainLevel = 1f;
                person.ShockLevel = 0.6f;

                foreach (var limb in person.Limbs)
                {
                    if (!limb) continue;
                    if (limb.Joint) limb.Joint.autoConfigureConnectedAnchor = false;

                    if (limb.TryGetComponent(out GripBehaviour grip) && grip.CurrentlyHolding)
                        heldOffsets.Add(grip.CurrentlyHolding.transform.position - col.transform.position);

                    limbOffsets.Add(limb.transform.position - col.transform.position);
                }
            }

            Transform origParent = col.transform.parent;
            col.transform.parent = transform;
            Vector3 localPos = col.transform.localPosition;
            col.transform.parent = destinationPortal;
            col.transform.localPosition = localPos;
            col.transform.parent = origParent;

            col.transform.position = Vector3.MoveTowards(col.transform.position, destinationPortal.position, ModAPI.PixelSize * 4f);
            col.transform.eulerAngles += new Vector3(0f, 0f, destinationPortal.eulerAngles.z - transform.eulerAngles.z + 180f);

            if (col.attachedRigidbody)
                col.attachedRigidbody.velocity = destinationPortal.up * col.attachedRigidbody.velocity.magnitude;

            if (person)
            {
                int limbIndex = 0;
                int holdIndex = 0;

                foreach (var offset in limbOffsets)
                {
                    if (limbIndex >= person.Limbs.Length) break;
                    var limb = person.Limbs[limbIndex++];
                    if (!limb || !limb.NodeBehaviour.IsConnectedToRoot) continue;

                    limb.transform.position = (Vector2)col.transform.position + offset;
                    if (limb.TryGetComponent<Rigidbody2D>(out var limbRb))
                        limbRb.velocity = col.attachedRigidbody ? col.attachedRigidbody.velocity : limbRb.velocity;

                    if (parentSurfaceCollider && limb.Collider)
                        Physics2D.IgnoreCollision(limb.Collider, parentSurfaceCollider, true);

                    if (destParentCollider && limb.Collider)
                        StartCoroutine(TempIgnore(limb.Collider, destParentCollider, 0.45f));

                    if (limb.TryGetComponent(out GripBehaviour grip) && grip.CurrentlyHolding && holdIndex < heldOffsets.Count)
                    {
                        grip.CurrentlyHolding.transform.position = (Vector2)col.transform.position + heldOffsets[holdIndex++];
                    }
                }

                var destCols = destinationPortal.GetComponents<Collider2D>();
                if (destCols.Length >= 3)
                {
                    foreach (var limb in person.Limbs)
                    {
                        if (!limb || !limb.Collider) continue;
                        StartCoroutine(TempIgnore(limb.Collider, destCols[1], 0.4f));
                        StartCoroutine(TempIgnore(limb.Collider, destCols[2], 0.4f));
                    }
                }

                StartCoroutine(RestoreCollisionAfterDelay(person, 0.6f));
            }
            else
            {
                if (destParentCollider)
                {
                    foreach (var c in col.transform.GetComponentsInChildren<Collider2D>())
                        StartCoroutine(TempIgnore(c, destParentCollider, 0.45f));
                }
            }

            if (destParentCollider)
                StartCoroutine(TempIgnore(col, destParentCollider, 0.45f));

            bool selectedRoot = false;
            foreach (var selected in SelectionController.Main.SelectedObjects)
            {
                if (selected && selected.transform.root == col.transform.root)
                {
                    selectedRoot = true;
                    break;
                }
            }
            if (selectedRoot)
                FindObjectOfType<DragTool>()?.OnDeselect();
        }

        private IEnumerator RestoreCollisionAfterDelay(PersonBehaviour person, float delay)
        {
            yield return new WaitForSeconds(delay);

            if (person && _recentlyTeleported.Contains(person))
            {
                _recentlyTeleported.Remove(person);
                IgnorePersonVsParent(person, false);
            }
        }
    }

    public class PortalGun : Power, Messages.IUse
    {
        bool nextIsEntrance = true;
        public float targetPortalSize;

        public static PortalGun SetPower(PersonBehaviour person, LimbBehaviour limb, Sprite icon, float targetSize = 1.2f)
        {
            PortalGun power = limb.gameObject.AddComponent<PortalGun>();
            power.Name = "Portal Creation";
            power.Description = "Creates a portal that teleports objects that pass through it.";
            power.icon = icon;
            power.targetPortalSize = targetSize;
            power.targetLimb = Mod.ModAPIPlus.GetTargettedLimb(limb.gameObject);
            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled)
                return;

            RaycastHit2D ray;

            ray = Physics2D.Raycast((Vector2)transform.position + ((-(Vector2)transform.up) * 0.3f), -(Vector2)transform.up, 1000f);

            if (ray && ray.collider != GetComponent<Collider2D>())
            {
                if (ray.collider.GetComponent<LimbBehaviour>())
                {
                    GetComponent<PhysicalBehaviour>().PlayClipOnce(Mod.PortalSFX, 1f);
                    ModAPI.CreateParticleEffect("BigZap", ray.point);
                    foreach (LimbBehaviour limb in ray.collider.GetComponent<LimbBehaviour>().Person.Limbs)
                    {
                        limb.StunImpact();
                        limb.GetComponent<Rigidbody2D>().AddForce(new Vector2(UnityEngine.Random.Range(-15f, 15f), UnityEngine.Random.Range(-15f, 15f)), ForceMode2D.Impulse);
                    }
                }
                else
                {
                    GameObject g = new GameObject("Portal", typeof(SpriteRenderer));
                    g.transform.localScale = new Vector3(0.1f, 1f, 1f);
                    g.GetComponent<SpriteRenderer>().sprite = Mod.Portal;
                    g.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                    g.transform.position = ray.point;
                    g.transform.SetParent(ray.transform);
                    g.transform.rotation = Quaternion.LookRotation(Vector3.forward, ray.normal);
                    var P = ModAPI.CreateParticleEffect("Spark", ray.point);
                    P.GetComponent<ParticleSystem>().startColor = new Color(0.67f, 2.34f, 0.56f);

                    var sr = g.GetComponent<SpriteRenderer>();
                    sr.material = ModAPI.FindMaterial("VeryBright");
                    sr.color = new Color(0.05f, 0.13f, 0.05f, 1);

                    ModAPI.CreateLight(g.transform, Color.green, 7, 1);

                    Portal portalComponent = g.AddComponent<Portal>();
                    portalComponent.targetSize = targetPortalSize;
                    
                    if (nextIsEntrance)
                    {
                        if (Mod.portalEntrance != null)
                            Destroy(Mod.portalEntrance.gameObject);
                        Mod.portalEntrance = g.transform;
                        portalComponent.isEntrance = true;
                    }
                    else
                    {
                        if (Mod.portalExit != null)
                            Destroy(Mod.portalExit.gameObject);
                        Mod.portalExit = g.transform;
                        portalComponent.isEntrance = false;
                    }

                    g.layer = 9;
                    g.AddComponent<Optout>();
                    GetComponent<PhysicalBehaviour>().PlayClipOnce(Mod.PortalSFX, 1f);

                    nextIsEntrance = !nextIsEntrance;
                }
            }
        }
    }

    public class SuicideExplosion : Power
    {
        public PersonBehaviour person;
        public Color color;
        public List<SpriteRenderer> glows = new List<SpriteRenderer>();
        public float charge = 0f;
        public bool OnCooldown = false;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon, Color colo, List<Sprite> Glows = null)
        {
            var power = TargetLimb.gameObject.AddComponent<SuicideExplosion>();
            power.Name = "Suicide Explosion";
            power.Description = "A charged explosion that destroys nearby people, and breaks surroundings. \n activate with F";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;
            power.person = Person;
            power.color = colo;

            foreach (var limb in Person.Limbs)
            {
                foreach (var glow in Glows)
                {
                    string a = glow.name;
                    a = a.Replace("G", "");
                    if (limb.name.Contains(a))
                    {
                        var sr = new GameObject("Glow").AddComponent<SpriteRenderer>();
                        sr.sprite = glow;
                        sr.gameObject.layer = 9;
                        sr.sortingLayerName = limb.GetComponent<SpriteRenderer>().sortingLayerName;
                        sr.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        sr.color = Color.clear;
                        sr.material = ModAPI.FindMaterial("VeryBright");
                        sr.transform.SetParent(limb.transform, false);

                        power.glows.Add(sr);
                    }
                }
            }

            return power;
        }

        public override void EnablePower()
        {
            base.EnablePower();
            OnCooldown = false;
        }

        public void FixedUpdate()
        {
            if (GetComponent<PhysicalBehaviour>().IsBeingUsedContinuously() && charge < 45)
            {
                charge += 0.5f;
            }
            else if(charge < 45 && charge > 0)
            {
                charge -= 1f;
            }else if(charge >= 45)
            {
                Explode();
            }
        }

        public void Update()
        {
            float t = Mathf.Clamp01(charge / 45f);
            float easedAlpha = t * t;
            foreach (var glow in glows)
            {
                var target = new Color(color.r, color.g, color.b, easedAlpha);
                glow.color = Color.Lerp(glow.color, target, 0.005f);
            }
        }

        void Explode()
        {
            CameraShakeBehaviour.main.Shake(charge / 5, transform.position);

            var emp = Instantiate(ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect);

            emp.transform.position = transform.position;
            emp.transform.localScale = Vector3.one * 0.1f;
            var main = emp.GetComponent<ParticleSystem>().main;
            main.startColor = color;
            var n = main.startLifetime;
            n.constantMax *= 0.5f;
            main.simulationSpeed *= 1.5f;
            emp.transform.GetChild(0).GetComponent<ParticleSystem>().startColor = color;
            var imp = ModAPI.FindSpawnable("Power Hammer").Prefab.GetComponent<PowerHammerBehaviour>().ImpactClips;
            StartCoroutine(PlaySound(imp[UnityEngine.Random.Range(0, imp.Length)]));

            var colliders = Physics2D.OverlapCircleAll(transform.position, 20f);

            foreach (var collider in colliders)
            {
                if (!collider.attachedRigidbody)
                    continue;

                if (collider.TryGetComponent<LimbBehaviour>(out var limb) && limb.Person != person)
                {
                    limb.Damage((limb.InitialHealth / 2) * (charge / 20) / Vector2.Distance(limb.transform.position, transform.position));

                    collider.attachedRigidbody?.AddForce((collider.transform.position - transform.position).normalized * 100f / Mathf.Clamp(Vector2.Distance(transform.position, transform.position), 0.1f, 100) * (charge / 45));
                
                    if (Vector2.Distance(collider.transform.position, transform.position) < 2)
                    {
                        float rand = UnityEngine.Random.Range(0, 1);

                        if (rand <= 0.5f)
                        {
                            limb.Crush();
                        }
                    }
                }
                else if (collider.TryGetComponent<DestroyableBehaviour>(out var dest))
                {
                    float rand = UnityEngine.Random.Range(0, 3 * Vector2.Distance(collider.transform.position, transform.position));
                    Debug.Log(rand);

                    if (rand <= 2f)
                    {
                        dest.Break();
                    }

                    collider.attachedRigidbody?.AddForce((collider.transform.position - transform.position).normalized * 35f / Mathf.Clamp(Vector2.Distance(transform.position, transform.position), 0.1f, 100) * (charge / 45));

                }
                else if (limb == null && !collider.name.Contains("Cape"))
                {
                    collider.attachedRigidbody?.AddForce((collider.transform.position - transform.position).normalized * 35f / Mathf.Clamp(Vector2.Distance(transform.position, transform.position), 0.1f, 100) * (charge / 45));
                }

            }

            ExplosionCreator.CreateFragmentationExplosion(new ExplosionCreator.ExplosionParameters(150, person.Limbs[2].transform.position, 85, 50, true, ExplosionCreator.EffectSize.Large, 1, 15));

            foreach (var limb in person.Limbs)
            {
                limb.Crush();
            }
        }

        IEnumerator Cooldown()
        {
            OnCooldown = true;
            yield return new WaitForSeconds(4f);
            OnCooldown = false;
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

    public class Construct : MonoBehaviour
    {
        public bool explodes;
        public bool shatters;
        public Color color;

        public static Construct Initialize(GameObject target, Color color, bool explodes = true, bool shatters = true)
        {
            var c = target.AddComponent<Construct>();
            c.explodes = explodes;
            c.color = color;
            c.shatters = shatters;
            return c;
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.GetComponent<Construct>())
            {
                Physics2D.IgnoreCollision(col.collider, GetComponent<Collider2D>());

                return;
            }

            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb))
            {
                limb.Damage(6 + col.relativeVelocity.magnitude);
            }

            if (explodes)
            {
                if (shatters)
                {
                    var bloog = Instantiate(ModAPI.FindSpawnable("Glass Pane").Prefab.gameObject.GetComponent<DestroyableBehaviour>().DebrisPrefab);

                    var s = bloog.GetComponent<ParticleSystem>().shape;
                    s.radius = 0;
                    bloog.transform.position = transform.position;
                    bloog.transform.GetChild(1).gameObject.SetActive(false);
                    bloog.transform.GetChild(2).gameObject.SetActive(false);
                    bloog.transform.localScale = Vector3.one * 3;
                    if (color != Color.white)
                    {
                        bloog.GetComponent<ParticleSystem>().startColor = color;
                    }
                }

                var pink = ModAPI.CreateParticleEffect("Explosion", col.contacts[0].point);
                pink.transform.localScale = Vector3.one * 0.1f;
                foreach (var pink22 in pink.GetComponentsInChildren<Transform>())
                {
                    pink22.localScale = Vector3.one * 0.1f;
                }

                if (color != Color.white)
                {
                    pink.GetComponent<ParticleSystem>().startColor = color;

                    foreach (var pink2 in pink.GetComponentsInChildren<ParticleSystem>())
                    {
                        pink2.GetComponent<ParticleSystem>().startColor = color;
                    }
                }
                Destroy(gameObject);
            }else
            {
                if(col.relativeVelocity.magnitude > 25 && shatters)
                {
                    var bloog = Instantiate(ModAPI.FindSpawnable("Glass Pane").Prefab.gameObject.GetComponent<DestroyableBehaviour>().DebrisPrefab);
                    var s = bloog.GetComponent<ParticleSystem>().shape;
                    s.radius = 0;
                    bloog.transform.position = transform.position;
                    bloog.transform.GetChild(1).gameObject.SetActive(false);
                    bloog.transform.GetChild(2).gameObject.SetActive(false);
                    bloog.transform.localScale = Vector3.one * 3;
                    Destroy(gameObject);

                    if (color != Color.white)
                        bloog.GetComponent<ParticleSystem>().startColor = color;
                }
            }
        }
    }

    public class ConstructLauncher : Power, Messages.IUse
    {
        Sprite construct;
        Action<GameObject> constructExtra;
        bool explodes;
        bool glows;
        Color color;
        bool shatters;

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

        public float outlineOffset = 0.01f;

        public static Power SetPower(PersonBehaviour person, LimbBehaviour TargetLimb, Sprite icon, Sprite construct = null, string powername = "Construct Launcher", Action<GameObject> constructExtra = null, bool Explodes = true, bool glows = true, bool shatters = true, Color color = default(Color))
        {
            var power = TargetLimb.gameObject.AddComponent<ConstructLauncher>();
            power.icon = icon;
            power.Name = powername;
            power.Description = "Creates a construct that launches itself at the nearest target in front of the user, dealing significant blunt damage on impact.\n\n<color=\"yellow\">Activate with to launch the construct.";
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }
            power.construct = construct??Mod.Wall;
            power.constructExtra = constructExtra;
            power.explodes = Explodes;
            power.glows = glows;
            power.shatters = shatters;
            power.color = color == default(Color) ? new Color(Mod.ColorPlus.LightPink.r / 255, Mod.ColorPlus.LightPink.g / 255, Mod.ColorPlus.LightPink.b / 255, 255) : color;
            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled)
                return;

            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, -transform.up);

            RaycastHit2D hit = hits[0];

            foreach (var hitt in hits)
            {
                if (!hitt.collider.GetComponent<Construct>())
                {
                    if (hitt.collider.GetComponent<LimbBehaviour>())
                    {
                        if (hitt.collider.GetComponent<LimbBehaviour>().Person != GetComponent<LimbBehaviour>().Person)
                        {
                            hit = hitt;
                            break;
                        }
                    }
                    else
                    {
                        hit = hitt;
                        break;
                    }
                }
            }

            var fist = ModAPI.CreatePhysicalObject("Construct", construct);
            fist.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
            fist.transform.rotation = transform.rotation;

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                Physics2D.IgnoreCollision(fist.GetComponent<Collider2D>(), limb.GetComponent<Collider2D>(), true);
            }

            Vector2 spawnOffset = transform.up * 5;
            Vector2 spawnPosition = hit.point + spawnOffset;
            fist.transform.position = spawnPosition;

            ModAPI.CreateParticleEffect("Vapor", spawnPosition).transform.localScale = Vector2.one * 2;
            fist.AddComponent<Construct>().explodes = explodes;
            Construct.Initialize(fist, color, explodes, shatters);
            Vector2 directionToTarget = (hit.point - spawnPosition).normalized;

            float speed = 20f;
            fist.GetComponent<Rigidbody2D>().velocity = directionToTarget * speed;

            fist.GetComponent<Rigidbody2D>().mass *= 2f;

            if (glows)
            {
                var sr = fist.GetComponent<SpriteRenderer>();
                sr.material = ModAPI.FindMaterial("VeryBright");
            }

            StartCoroutine(ColorOverTime(fist, new Color(glows ? color.r / 3 : color.r, glows ? color.g / 3 : color.g, glows ? color.b / 3 : color.b, glows ? 0.1f : 1), Color.clear, 0.1f));

            if (constructExtra != null)
            {
                constructExtra.Invoke(fist);
            }
        }

        IEnumerator ColorOverTime(GameObject AffectedObject, Color newColor, Color OriginalColor, float durationn = 1)
        {
            var duration = durationn;
            float elapsedTime = 0;

            SpriteRenderer sr = AffectedObject.GetComponent<SpriteRenderer>();
            while (elapsedTime < duration)
            {
                sr.color = Color.Lerp(OriginalColor, newColor, (elapsedTime / duration));
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            sr.color = newColor;
        }
    }

    public class StoneTransforming : Power, Mod.ModAPIPlus.IUse2
    {
        public PersonBehaviour Person;

        bool TransformOnceNoAnim = false;
        bool hadHealing;
        bool hadStrength;

        public bool transformed = false;

        public List<Sprite> Sprites = new List<Sprite>();
        public List<Sprite> Skin = null;

        public Dictionary<LimbBehaviour, float> threshold = new Dictionary<LimbBehaviour, float>();

        public static StoneTransforming SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, List<Sprite> Nanotech)
        {
            var power = Limb.gameObject.AddComponent<StoneTransforming>();
            power.Name = "Stone Shell";
            power.Description = "Covers the user in stone.\n\nWhile transformed, the user will have superhuman strength, and have the properties of stone.\n\nWhile transformed, the user cannot be damaged or have their limbs broken.\n<color=\"yellow\">Activate head with custom activation key (typically H) to transform the user";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Body;
            power.Person = Limb.Person;
            power.Skin = Nanotech;

            foreach (var limb in Person.Limbs)
            {
                power.threshold.Add(limb, limb.BreakingThreshold);

                Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                clonedSprite.name = limb.name;
                power.Sprites.Add(clonedSprite);

                if (limb.Joint)
                    limb.Joint.autoConfigureConnectedAnchor = false;

                limb.BreakingThreshold = Mathf.Infinity;

                if (limb.name.Contains("LowerArm"))
                {
                    SuperPunch.SetPower(Person, limb, null, 15);
                }
            }

            return power;
        }

        public void Use2()
        {
            if (transformed)
                TransformBack();
            else if (Enabled)
                Transform();
        }

        public void FixedUpdate()
        {
            if (TransformOnceNoAnim)
                if (!Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                {
                    TransformOnceNoAnim = false;
                    Use2();
                }

            if (Enabled && !transformed)
                if (!Person.IsAlive())
                    Transform();
        }

        public void Transform()
        {
            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                return;

            foreach (var power in transform.root.GetComponentsInChildren<Power>())
            {
                if (power != this && power.Enabled)
                    power.DisablePower();
            }

            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>() || !Enabled)
            {
                TransformOnceNoAnim = true;
                return;
            }

            transformed = true;

            foreach (var limb in Person.Limbs)
            {
                limb.PhysicalBehaviour.Properties = Instantiate(PhysicalProperty.Rock);
                limb.PhysicalBehaviour.BulletPenetration = false;
                limb.PhysicalBehaviour.Properties.BulletSpeedAbsorptionPower = 1;
                limb.ImpactDamageMultiplier = 0.001f;
                limb.ImpactPainMultiplier = 0;
                limb.ShotDamageMultiplier = 0;
                limb.BreakingThreshold = Mathf.Infinity;
                limb.ImmuneToDamage = true;
                limb.CirculationBehaviour.ImmuneToDamage = true;
            }

            Sprites.Clear();
            foreach (var limb in Person.Limbs)
            {
                Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                clonedSprite.name = limb.name;
                Sprites.Add(clonedSprite);

                if (limb.GetComponent<LineRenderer>())
                {
                    limb.GetComponent<LineRenderer>().startColor = new Color(0, 0, 0, 0);
                    limb.GetComponent<LineRenderer>().endColor = new Color(0, 0, 0, 0);
                }
            }

            foreach (var limb in Person.Limbs)
            {
                limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>().Initialize(limb.GetComponent<SpriteRenderer>().sprite, Timtam.GetLimbSprite(Skin, limb), limb.GetComponent<SpriteRenderer>().material, true, 3, AnimationType.Random);

                if (limb.name.Contains("LowerArm"))
                {
                    limb.GetComponent<SuperPunch>().EnablePower();
                }

                if (Person.TryGetComponent<SpeedHealing>(out var heal))
                {
                    if (heal.Enabled)
                        hadHealing = true;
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
                    SpeedHealing.SetPower(Person, null, true).EnablePower();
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
                    SuperMass.SetPower(Person, null, 5, 25).EnablePower();
                }

            }
        }

        public void TransformBack()
        {
            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                return;

            foreach (var power in transform.root.GetComponentsInChildren<Power>())
            {
                if (power != this && power.Enabled)
                    power.DisablePower();
            }

            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
            {
                TransformOnceNoAnim = true;
                return;
            }

            transformed = false;

            foreach (var limb in Person.Limbs)
            {
                limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>().Initialize(limb.GetComponent<SpriteRenderer>().sprite, Timtam.GetLimbSprite(Sprites, limb), limb.GetComponent<SpriteRenderer>().material, true, 3, AnimationType.Random);

                limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                limb.PhysicalBehaviour.BulletPenetration = true;
                limb.ImpactDamageMultiplier = 1;
                limb.ImpactPainMultiplier = 1;
                limb.ShotDamageMultiplier = 1;
                limb.BreakingThreshold = Mathf.Infinity;
                limb.ImmuneToDamage = false;
            }

            if (!hadHealing)
                Person.GetComponent<SpeedHealing>().DisablePower();

            if (!hadStrength)
                Person.GetComponent<SuperMass>().DisablePower();
        }
    }

    public class Transforming : Power, Mod.ModAPIPlus.IUse2
    {
        public PersonBehaviour Person;

        bool TransformOnceNoAnim = false;
        bool hadHealing;
        bool hadStrength;

        public bool transformed = false;

        public List<Sprite> Sprites = new List<Sprite>();
        public List<Sprite> Skin = null;

        public Dictionary<LimbBehaviour, float> threshold = new Dictionary<LimbBehaviour, float>();

        public static Transforming SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, List<Sprite> Nanotech)
        {
            var power = Limb.gameObject.AddComponent<Transforming>();
            power.Name = "Transforming";
            power.Description = "makes the user transform into the something, greatly increasing their strength and durability.\n\nWhile transformed, the user will heal rapidly and have superhuman strength.\n\nWhile transformed, the user cannot be damaged or have their limbs broken.\n<color=\"yellow\">Activate head with custom activation key (typically H) to transform the user";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Body;
            power.Person = Limb.Person;
            power.Skin = Nanotech;

            foreach (var limb in Person.Limbs)
            {
                power.threshold.Add(limb, limb.BreakingThreshold);

                Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                clonedSprite.name = limb.name;
                power.Sprites.Add(clonedSprite);

                if (limb.Joint)
                    limb.Joint.autoConfigureConnectedAnchor = false;

                limb.BreakingThreshold = Mathf.Infinity;

                if (limb.name.Contains("LowerArm"))
                {
                    SuperPunch.SetPower(Person, limb, null, 15);
                }
            }

            return power;
        }

        public void Use2()
        {
            if (transformed)
                TransformBack();
            else if (Enabled)
                Transform();
        }

        public void FixedUpdate()
        {
            if (TransformOnceNoAnim)
                if (!Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                {
                    TransformOnceNoAnim = false;
                    Use2();
                }

            if (Enabled && !transformed)
                if (!Person.IsAlive())
                    Transform();
        }

        public void Transform()
        {
            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                return;

            foreach (var power in transform.root.GetComponentsInChildren<Power>())
            {
                if (power != this && power.Enabled)
                    power.DisablePower();
            }

            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>() || !Enabled)
            {
                TransformOnceNoAnim = true;
                return;
            }

            transformed = true;

            foreach (var limb in Person.Limbs)
            {
                StartCoroutine(SmoothScale(limb.transform, new Vector2(1.6f, 1.6f)));

                limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Incredible");
                limb.PhysicalBehaviour.BulletPenetration = false;
                limb.PhysicalBehaviour.Properties.BulletSpeedAbsorptionPower = 1;
                limb.ImpactDamageMultiplier = 0.001f;
                limb.ImpactPainMultiplier = 0;
                limb.ShotDamageMultiplier = 0;
                limb.BreakingThreshold = Mathf.Infinity;
                limb.ImmuneToDamage = true;
                limb.CirculationBehaviour.ImmuneToDamage = true;
            }

            Sprites.Clear();
            foreach (var limb in Person.Limbs)
            {
                Sprite clonedSprite = Functions.Clone(limb.PhysicalBehaviour.spriteRenderer.sprite);
                clonedSprite.name = limb.name;
                Sprites.Add(clonedSprite);

                if (limb.GetComponent<LineRenderer>())
                {
                    limb.GetComponent<LineRenderer>().startColor = new Color(0, 0, 0, 0);
                    limb.GetComponent<LineRenderer>().endColor = new Color(0, 0, 0, 0);
                }
            }

            foreach (var limb in Person.Limbs)
            {
                limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>().Initialize(limb.GetComponent<SpriteRenderer>().sprite, Timtam.GetLimbSprite(Skin, limb), limb.GetComponent<SpriteRenderer>().material, true, 3, AnimationType.Random);

                if (limb.name.Contains("LowerArm"))
                {
                    limb.GetComponent<SuperPunch>().EnablePower();
                }

                if (Person.TryGetComponent<SpeedHealing>(out var heal))
                {
                    if (heal.Enabled)
                        hadHealing = true;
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
                    SpeedHealing.SetPower(Person, null, true).EnablePower();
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
                    SuperMass.SetPower(Person, null, 4, 10).EnablePower();
                }

            }
        }

        public void TransformBack()
        {
            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
                return;

            foreach (var power in transform.root.GetComponentsInChildren<Power>())
            {
                if (power != this && power.Enabled)
                    power.DisablePower();
            }

            if (Person.GetComponentInChildren<SpriteMergerAnimatorAdvanced>())
            {
                TransformOnceNoAnim = true;
                return;
            }

            transformed = false;

            foreach (var limb in Person.Limbs)
            {
                StartCoroutine(SmoothScale(limb.transform, new Vector2(1f, 1f)));
                limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                limb.PhysicalBehaviour.BulletPenetration = true;
                limb.ImpactDamageMultiplier = 1;
                limb.ImpactPainMultiplier = 1;
                limb.ShotDamageMultiplier = 1;
                limb.BreakingThreshold = Mathf.Infinity;
                limb.ImmuneToDamage = false;
            }


            foreach (var limb in GetDeepestPushedToLimbs(Person.Limbs[1]))
            {
                Timtam.MakeCustomSkinSpread(limb, Sprites, false, true, 2, true, Sprites, 2, true);

                if (limb.TryGetComponent<LineRenderer>(out var line))
                {
                    line.startColor = Color.white;
                    line.endColor = Color.white;
                }

            }

            if (!hadHealing)
                Person.GetComponent<SpeedHealing>().DisablePower();

            if (!hadStrength)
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

        public IEnumerator SmoothScale(Transform Target, Vector2 targetScale)
        {
            Vector2 initialScale = Target.localScale;
            float elapsed = 0f;
            float stretchDuration = 1f;

            while (elapsed < stretchDuration)
            {
                float t = elapsed / stretchDuration;
                Target.localScale = Vector2.Lerp(initialScale, targetScale, t);

                var phys = Target.GetComponent<PhysicalBehaviour>();
                if (phys)
                {
                    phys.RecalculateMassBasedOnSize();
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            Target.localScale = targetScale;

            foreach (var sizeChange in transform.root.GetComponentsInChildren<SizeChange>())
            {
                sizeChange.stretching = false;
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

    public class ElectricTelekinesis : Power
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

            bolts.GetComponent<ParticleSystem>().Play();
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

                        limb.Person.OxygenLevel -= 0.1f;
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
                    if (hit.collider.transform.root != transform.root && hit.collider.gameObject.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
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
            if(GetComponent<PhysicalBehaviour>().StartedBeingUsedContinuously())
                Use2ContinuousStart();

            if (GetComponent<PhysicalBehaviour>().IsBeingUsedContinuously())
                Use2Continuous();
            
            if(GetComponent<PhysicalBehaviour>().StoppedBeingUsedContinuously())
                Use2ContinuousEnd();
        }

        public void Update()
        {
            if(GetComponent<PhysicalBehaviour>().IsBeingUsedContinuously())
                if(!bolts.GetComponent<ParticleSystem>().isPlaying)
                    bolts.GetComponent<ParticleSystem>().Play();

            if (!GetComponent<PhysicalBehaviour>().IsBeingUsedContinuously())
            {
                target = null;
                if (bolts.GetComponent<ParticleSystem>().isPlaying)
                    bolts.GetComponent<ParticleSystem>().Stop();
            }

            if (bolts != null)
            {
                bolts.transform.position = limb.transform.position;
                if (Time.timeScale < 1)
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
                    if (collision.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                        limb.Damage(impactStrength * 0.5f);
                    ModAPI.CreateParticleEffect("HugeZap", base.transform.position);
                }

            }
        }
    }

    public class TornadoArms : Power
    {
        Sprite HandSprite;
        float Charge;
        public PhysicalBehaviour PhysicalBehaviour;
        public ParticleSystem ChargeUpParticleSystem;
        private Vector3 lastPosition;
        private AudioSource Sound;
        public PersonBehaviour person;
        public float vibrationDistance = 0.021f;
        public float vibrationSpeed = 35f;

        private List<GameObject[]> vibrationClones = new List<GameObject[]>();

        public void OnDisable()
        {
            ChargeUpParticleSystem.emissionRate = 0;
            ChargeUpParticleSystem.maxParticles = 0;
            Sound.Stop();
        }

        public override void DisablePower()
        {
            ChargeUpParticleSystem.emissionRate = 0;
            ChargeUpParticleSystem.maxParticles = 0;
            Sound.Stop();
            base.DisablePower();
        }

        public static Power SetPower(PersonBehaviour person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var bolt2 = Instantiate(ModAPI.CreateParticleEffect("Vapor", TargetLimb.transform.position));
            bolt2.transform.parent = TargetLimb.transform;
            bolt2.name = "Wind";
            bolt2.transform.localPosition = Vector2.zero;
            bolt2.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            bolt2.GetComponent<ParticleSystem>().loop = true;
            bolt2.GetComponent<ParticleSystem>().startLifetime = 1;
            bolt2.GetComponent<ParticleSystem>().maxParticles = 0;
            var main = bolt2.GetComponent<ParticleSystem>().main;
            bolt2.GetComponent<ParticleSystem>().emissionRate = 0;
            var power = TargetLimb.gameObject.AddComponent<TornadoArms>();
            power.ChargeUpParticleSystem = bolt2.GetComponent<ParticleSystem>();
            power.icon = icon;
            power.Name = "Tornado Arms";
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

            lastPosition = transform.position;
            var leftClone = CreateVibrationClone(this.gameObject);
            var rightClone = CreateVibrationClone(this.gameObject);

            vibrationClones.Add(new GameObject[] { leftClone, rightClone });
            base.Start();
        }

        public float Radius = 10.0f;
        public float Angle = 30.0f;

        void FixedUpdate()
        {
            Vector2 origin = transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, Radius);

            foreach (var hitCollider in hits)
            {
                if (!GetComponent<PhysicalBehaviour>().IsBeingUsedContinuously() || Enabled == false)
                    return;

                Vector2 randomPoint = GetRandomPointInCone(origin, Radius, Angle);
                ModAPI.CreateParticleEffect("Vapor", randomPoint).transform.localScale *= UnityEngine.Random.Range(0.9f, 2f);

                var hitRb = hitCollider.attachedRigidbody;
                if (hitRb == null) continue;

                GameObject hitObj = hitRb.gameObject;
                var limb = hitObj.GetComponent<LimbBehaviour>();

                if (limb != null && limb.Person == this.GetComponent<LimbBehaviour>().Person)
                {
                    continue;
                }

                Vector2 directionToHit = (hitRb.position - origin).normalized;
                float distance = Vector2.Distance(origin, hitRb.position);

                float angleToTarget = Vector2.Angle(-transform.up, directionToHit);
                if (angleToTarget > Angle / 2) continue;

                float proximityMultiplier = Mathf.Clamp01(1 - (distance / Radius));
                Vector2 force = directionToHit * (Charge * .5f * proximityMultiplier);

                hitRb.AddForce(force, ForceMode2D.Impulse);
            }
        }

        Vector2 GetRandomPointInCone(Vector2 origin, float radius, float angle)
        {
            float distance = UnityEngine.Random.Range(0, radius);

            float randomAngle = UnityEngine.Random.Range(-angle / 2, angle / 2);

            Vector2 direction = Quaternion.Euler(0, 0, randomAngle) * -transform.up;

            return origin + direction * distance;
        }

        private void Update()
        {
            if (Enabled == false)
            {
                return;
            }

            float vibrationOffset = Mathf.Sin(Time.time * vibrationSpeed) * vibrationDistance;

            if (PhysicalBehaviour.StartedBeingUsedContinuously())
            {
                Sound.loop = false;
                Sound.PlayOneShot(Mod.Wind);
                GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
                foreach (var phase in vibrationClones)
                {
                    foreach (var clone in phase)
                    {
                        clone.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.75f);
                    }
                }
                ChargeUpParticleSystem.maxParticles = 1000;
                ChargeUpParticleSystem.transform.localScale = Vector3.zero;
            }

            if (PhysicalBehaviour.IsBeingUsedContinuously())
            {
                foreach (var clones in vibrationClones)
                {
                    clones[0].transform.localPosition = new Vector3(-vibrationOffset, 0, 0);
                    clones[1].transform.localPosition = new Vector3(vibrationOffset, 0, 0);
                }
                Charge += (Time.deltaTime / 5);
                if (ChargeUpParticleSystem.maxParticles != 1000)
                {
                    ChargeUpParticleSystem.maxParticles = 1000;
                }
                float num = Time.smoothDeltaTime / 3;

                if (Charge >= 0.9f)
                {
                    ChargeUpParticleSystem.transform.localScale = new Vector3(2f, 2f, 2f);
                    ChargeUpParticleSystem.emissionRate = 50;
                    vibrationDistance = Charge;
                }
                else
                {
                    ChargeUpParticleSystem.transform.localScale = new Vector3(Charge, Charge, Charge) * 2f;
                    ChargeUpParticleSystem.emissionRate = Charge * 15;
                    vibrationDistance = Charge;
                }
                lastPosition = transform.position;
            }

            if (PhysicalBehaviour.StoppedBeingUsedContinuously())
            {
                ChargeUpParticleSystem.transform.localScale = Vector3.zero;
                ChargeUpParticleSystem.emissionRate = 0;
                ChargeUpParticleSystem.maxParticles = 0;
                Sound.Stop();
                StartCoroutine(PlaySound(Mod.Winder));
                if (Charge >= 0.9f)
                {
                    ShootFullPower();
                }
                else if (Charge >= 0f)
                {
                    ShootLowPower();
                }

                Charge = 0f;
                GetComponent<SpriteRenderer>().color = Color.white;
                foreach (var phase in vibrationClones)
                {
                    foreach (var clone in phase)
                    {
                        clone.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0f);
                        clone.transform.localPosition = Vector3.zero;
                    }
                }
            }

            Charge = Mathf.Clamp01(Charge);
        }

        void ShootFullPower()
        {
            Vector2 origin = transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, Radius);

            foreach (var hitCollider in hits)
            {
                var hitRb = hitCollider.attachedRigidbody;
                if (hitRb == null) continue;

                GameObject hitObj = hitRb.gameObject;
                var limb = hitObj.GetComponent<LimbBehaviour>();

                if (limb != null && limb.Person == this.GetComponent<LimbBehaviour>().Person)
                {
                    continue;
                }

                Vector2 directionToHit = (hitRb.position - origin).normalized;
                float distance = Vector2.Distance(origin, hitRb.position);

                float angleToTarget = Vector2.Angle(-transform.up, directionToHit);
                if (angleToTarget > Angle / 2) continue;

                float proximityMultiplier = Mathf.Clamp01(1 - (distance / Radius));
                Vector2 force = directionToHit * (Charge * 20 * proximityMultiplier);

                hitRb.AddForce(force, ForceMode2D.Impulse);
            }
            Charge = 0;
        }

        void ShootLowPower()
        {
            Vector2 origin = transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, Radius);

            foreach (var hitCollider in hits)
            {
                var hitRb = hitCollider.attachedRigidbody;
                if (hitRb == null) continue;

                GameObject hitObj = hitRb.gameObject;
                var limb = hitObj.GetComponent<LimbBehaviour>();

                if (limb != null && limb.Person == this.GetComponent<LimbBehaviour>().Person)
                {
                    continue;
                }

                Vector2 directionToHit = (hitRb.position - origin).normalized;
                float distance = Vector2.Distance(origin, hitRb.position);

                float angleToTarget = Vector2.Angle(-transform.up, directionToHit);
                if (angleToTarget > Angle / 2) continue;

                float proximityMultiplier = Mathf.Clamp01(1 - (distance / Radius));
                Vector2 force = directionToHit * (Charge * 15 * proximityMultiplier);

                hitRb.AddForce(force, ForceMode2D.Impulse);
            }
            Charge = 0;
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
            spriteRenderer.color = new Color(1, 1, 1, 0.0f);
            spriteRenderer.sortingLayerID = limb.GetComponent<SpriteRenderer>().sortingLayerID;
            spriteRenderer.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

            clone.SetActive(true);

            return clone;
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

    public class SpeedMirage : Power, Messages.IUse
    {
        public bool Vibrating = false;
        public PersonBehaviour person;
        public float vibrationDistance = 0.01f;
        public float vibrationSpeed = 35f;
        public GameObject sound;
        public bool isClone = false;
        GameObject Clone;

        private List<GameObject[]> vibrationClones = new List<GameObject[]>();

        public void OnDestroy()
        {
            if (Clone != null)
            {
                Destroy(Clone);
            }
            Destroy(sound);
        }

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<SpeedMirage>();
            power.person = Person;
            power.icon = icon;
            power.Name = "Speed Mirage";
            power.targetLimb = TargettedLimb.Body;
            return power;
        }

        public override void DisablePower()
        {
            if (Vibrating && isClone == false)
            {
                Use(new ActivationPropagation());
            }
            base.DisablePower();
        }

        public override void Start()
        {
            sound = new GameObject();
            sound.name = "VibrationSFX";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = Mod.Vibrate;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 0.5f;
            sound.GetComponent<AudioSource>().loop = true;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();

            foreach (var limb in person.Limbs)
            {
                var leftClone = CreateVibrationClone(limb.gameObject);
                var rightClone = CreateVibrationClone(limb.gameObject);

                vibrationClones.Add(new GameObject[] { leftClone, rightClone });
            }

            base.Start();
        }

        private GameObject CreateVibrationClone(GameObject limb)
        {
            GameObject clone = new GameObject(limb.name);
            clone.transform.SetParent(limb.transform);
            clone.transform.localPosition = Vector3.zero;
            clone.transform.localRotation = Quaternion.identity;
            clone.transform.localScale = Vector3.one * 0.99f;
            var spriteRenderer = clone.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = limb.GetComponent<SpriteRenderer>().sprite;
            spriteRenderer.color = new Color(1, 1, 1, 0.1f);
            spriteRenderer.sortingLayerID = limb.GetComponent<SpriteRenderer>().sortingLayerID;
            spriteRenderer.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

            clone.SetActive(false);

            return clone;
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled == false || isClone == true)
            {
                return;
            }

            Vibrating = !Vibrating;

            if (sound.GetComponent<AudioSource>().isPlaying)
            {
                sound.GetComponent<AudioSource>().Stop();
            }
            else
            {
                sound.GetComponent<AudioSource>().Play();
            }

            foreach (var limb in person.Limbs)
            {
                limb.GetComponent<SpriteRenderer>().color = Vibrating ? new Color(1, 1, 1, 0.84f) : Color.white;
            }

            foreach (var clones in vibrationClones)
            {
                foreach (var clone in clones)
                {
                    clone.SetActive(Vibrating);
                }
            }

            if (Clone == null)
            {
                Clone = GameObject.Instantiate(ModAPI.FindSpawnable(person.name).Prefab, person.Limbs[2].transform.position, Quaternion.identity);
                CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(person.name), Clone);
                Clone.transform.root.transform.localScale = transform.root.transform.localScale;
                Clone.GetComponentInChildren<SpeedMirage>().isClone = true;
                Clone.GetComponentInChildren<SpeedMirage>().Vibrating = true;
                foreach (var limb1 in Clone.GetComponent<PersonBehaviour>().Limbs)
                {
                    limb1.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.84f);
                    limb1.PhysicalBehaviour.SpawnSpawnParticles = false;
                    foreach (var limb2 in person.Limbs)
                    {
                        if (limb1.name == limb2.name)
                        {
                            limb1.transform.position = limb2.transform.position;
                            limb1.transform.rotation = limb2.transform.rotation;
                        }
                        Physics2D.IgnoreCollision(limb1.GetComponent<Collider2D>(), limb2.GetComponent<Collider2D>(), true);
                    }
                }
            }
            else
            {
                Destroy(Clone);
            }
        }

        void FixedUpdate()
        {
            if (isClone == false && Clone != null)
            {
                foreach (var limb in Clone.GetComponent<PersonBehaviour>().Limbs)
                {
                    foreach (var limb2 in person.Limbs)
                    {
                        if (limb.name == limb2.name)
                        {
                            limb.Health = limb2.Health;
                            limb.SkinMaterialHandler.damagePoints = limb2.SkinMaterialHandler.damagePoints;
                        }
                    }
                }
            }

            if (isClone == true)
            {
                foreach (var limb in person.Limbs)
                {
                    limb.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.84f);
                }
                foreach (var clone in vibrationClones)
                {
                    foreach (var clon in clone)
                    {
                        clon.SetActive(true);
                    }
                }
            }

            foreach (var clone in vibrationClones)
            {
                if (clone[0].GetComponent<SpriteRenderer>().sprite != clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite)
                {
                    clone[0].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                    clone[1].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        private void Update()
        {
            sound.transform.position = person.Limbs[2].transform.position;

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

    public class HandPhase : Power, Messages.IUse
    {
        public bool Vibrating = false;
        public PersonBehaviour person;
        public float vibrationDistance = 0.021f;
        public float vibrationSpeed = 34f;
        public GameObject sound;

        private List<GameObject[]> vibrationClones = new List<GameObject[]>();

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<HandPhase>();
            power.person = Person;
            power.icon = icon;
            power.Name = "Hand Phase";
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

        public void OnDestroy()
        {
            Destroy(sound);
        }

        public override void Start()
        {
            sound = new GameObject();
            sound.name = "VibrationSFX";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = Mod.Vibrate;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.GetComponent<AudioSource>().loop = true;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();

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

            if (sound.GetComponent<AudioSource>().isPlaying)
            {
                sound.GetComponent<AudioSource>().Stop();
            }
            else
            {
                sound.GetComponent<AudioSource>().Play();
            }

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
            sound.transform.position = person.Limbs[2].transform.position;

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

    public class Vibration : Power, Messages.IUse
    {
        public bool Vibrating = false;
        public PersonBehaviour person;
        public float vibrationDistance = 0.02f;
        public float vibrationSpeed = 35f;
        public GameObject sound;

        private List<GameObject[]> vibrationClones = new List<GameObject[]>();

        public void OnDestroy()
        {
            Destroy(sound);
        }

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<Vibration>();
            power.person = Person;
            power.Name = "Vibration";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Body;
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
            sound = new GameObject();
            sound.name = "VibrationSFX";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = Mod.Vibrate;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.GetComponent<AudioSource>().loop = true;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();

            foreach (var limb in person.Limbs)
            {
                var leftClone = CreateVibrationClone(limb.gameObject);
                var rightClone = CreateVibrationClone(limb.gameObject);

                vibrationClones.Add(new GameObject[] { leftClone, rightClone });
            }

            base.Start();
        }

        private GameObject CreateVibrationClone(GameObject limb)
        {
            GameObject clone = new GameObject(limb.name);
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

            if (sound.GetComponent<AudioSource>().isPlaying)
            {
                sound.GetComponent<AudioSource>().Stop();
            }
            else
            {
                sound.GetComponent<AudioSource>().Play();
            }

            foreach (var limb in person.Limbs)
            {
                limb.gameObject.layer = Vibrating ? 10 : 9;
                limb.GetComponent<SpriteRenderer>().color = Vibrating ? new Color(1, 1, 1, 0.3f) : Color.white;
            }

            foreach (var clones in vibrationClones)
            {
                foreach (var clone in clones)
                {
                    clone.SetActive(Vibrating);
                }
            }
        }

        void FixedUpdate()
        {
            foreach (var clone in vibrationClones)
            {
                if (clone[0].GetComponent<SpriteRenderer>().sprite != clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite)
                {
                    clone[0].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                    clone[1].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        private void Update()
        {
            sound.transform.position = person.Limbs[2].transform.position;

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

    public class Speedster : Power
    {
        public bool SpeedOn = false;
        private SlowMotionController _controller;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Color color, Color trailcolor, Sprite icon)
        {
            foreach (var limb in Person.Limbs)
            {
                limb.PhysicalBehaviour.ForceNoCharge = true;

                var trail = limb.gameObject.GetComponent<TrailRenderer>() ?? limb.gameObject.AddComponent<TrailRenderer>();
                trail.emitting = true;
                trail.startColor = trailcolor;
                trail.endColor = new Color(0, 0, 0, 0);
                trail.startWidth = 0.2f;
                trail.endWidth = 0.1f;
                trail.time = 0.5f;
                trail.sortingLayerName = "Background";
                trail.sortingOrder = -1000;
                trail.material = ModAPI.FindMaterial("VeryBright");
                trail.enabled = false;
            }

            TargetLimb.gameObject.GetOrAddComponent<UseEventTrigger>().Action = () =>
            {
                var sp = TargetLimb.gameObject.GetComponent<Speedster>();
                sp.Activate();

                foreach (var limb in Person.Limbs)
                {
                    var trail = limb.gameObject.GetComponent<TrailRenderer>();
                    if (trail) trail.enabled = sp.SpeedOn;
                }
            };

            var power = TargetLimb.gameObject.AddComponent<Speedster>();
            power.Name = "Flash Time";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;
            return power;
        }

        public override void DisablePower()
        {
            if (SpeedOn)
            {
                Activate();
            }
            base.DisablePower();
        }

        public void OnDestroy()
        {
            _controller = _controller ?? SlowMotionController.Instance ?? UnityEngine.Object.FindObjectOfType<SlowMotionController>();
            if (_controller == null) return;

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (_controller._ignoreSet.Remove(limb))
                {
                    _controller.IgnoreLimbs.Remove(limb);
                }
                _controller.RemoveIgnoreLimb(limb);
            }
        }

        public void Activate()
        {
            if (!Enabled) return;

            _controller = _controller ?? SlowMotionController.Instance ?? UnityEngine.Object.FindObjectOfType<SlowMotionController>();
            if (_controller == null) return;

            SpeedOn = !SpeedOn;

            var person = GetComponent<LimbBehaviour>().Person;
            if (SpeedOn)
            {
                foreach (var limb in person.Limbs) _controller.AddIgnoreLimb(limb);
            }
            else
            {
                foreach (var limb in person.Limbs)
                {
                    _controller.RemoveIgnoreLimb(limb);
                }
            }
        }
    }

    public class SlowMotionController : MonoBehaviour
    {
        public float slowFactor = 0.02f;

        public bool isSlowMotionActive = false;
        public bool FirstSlow = true;

        public static SlowMotionController Instance;

        public List<LimbBehaviour> IgnoreLimbs = new List<LimbBehaviour>();

        public readonly HashSet<LimbBehaviour> _ignoreSet = new HashSet<LimbBehaviour>();

        private readonly Dictionary<Rigidbody2D, TrackedBody> _bodies = new Dictionary<Rigidbody2D, TrackedBody>(512);
        private readonly Dictionary<LimbBehaviour, TrackedLimb> _limbs = new Dictionary<LimbBehaviour, TrackedLimb>(128);

        private readonly Dictionary<ParticleSystem, float> _originalParticleTimeScale = new Dictionary<ParticleSystem, float>(256);
        private readonly Dictionary<AudioSource, float> _originalPitch = new Dictionary<AudioSource, float>(256);

        private readonly List<Rigidbody2D> _scratchRBs = new List<Rigidbody2D>(1024);
        private readonly List<LimbBehaviour> _scratchLimbs = new List<LimbBehaviour>(256);

        private bool _applied = false;
        private float _lastCacheRefreshTime = -999f;
        private const float CacheRefreshInterval = 0.5f;
        private const float EPS = 0.0001f;

        bool scaleMass = true;

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        private void OnEnable()
        {
            StartCoroutine(CacheRefreshLoop());
        }

        private void OnDisable()
        {
            RestoreAllImmediate();
        }

        public void OnDestroy()
        {
            RestoreAllImmediate();
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (_ignoreSet.Count != IgnoreLimbs.Count)
            {
                _ignoreSet.Clear();
                for (int i = 0; i < IgnoreLimbs.Count; i++)
                {
                    if (IgnoreLimbs[i] != null) _ignoreSet.Add(IgnoreLimbs[i]);
                }
            }

            isSlowMotionActive = _ignoreSet.Count > 0;

            if (isSlowMotionActive && !_applied)
            {
                ApplyAll();
            }
            else if (!isSlowMotionActive && _applied)
            {
                RestoreAll();
            }
        }

        private void FixedUpdate()
        {
            if (_applied && isSlowMotionActive)
            {
                UpdateDynamicAdjustments();
            }
        }

        public void AddIgnoreLimb(LimbBehaviour limb)
        {
            if (!limb) return;
            if (_ignoreSet.Add(limb))
            {
                IgnoreLimbs.Add(limb);
            }
        }

        public void RemoveIgnoreLimb(LimbBehaviour limb)
        {
            if (!limb) return;
            if (_ignoreSet.Remove(limb))
            {
                IgnoreLimbs.Remove(limb);
            }
        }

        private IEnumerator CacheRefreshLoop()
        {
            while (this != null)
            {
                RefreshCache();
                yield return new WaitForSeconds(CacheRefreshInterval);
            }
        }

        private void RefreshCache()
        {
            if (Time.unscaledTime - _lastCacheRefreshTime < CacheRefreshInterval) return;
            _lastCacheRefreshTime = Time.unscaledTime;

            _scratchRBs.Clear();
            _scratchRBs.AddRange(UnityEngine.Object.FindObjectsOfType<Rigidbody2D>());

            for (int i = 0; i < _scratchRBs.Count; i++)
            {
                var rb = _scratchRBs[i];
                if (!rb || rb.gameObject.name == "ToolController") continue;
                if (!_bodies.ContainsKey(rb))
                {
                    _bodies[rb] = new TrackedBody(rb);

                    if (_applied)
                    {
                        var limb = rb.GetComponent<LimbBehaviour>();
                        bool isIgnored = limb && _ignoreSet.Contains(limb);
                        if (!isIgnored) _bodies[rb].ApplySlow(ClampSlow(slowFactor), scaleMass);
                    }
                }
            }

            var toRemoveRBs = new List<Rigidbody2D>();
            foreach (var kvp in _bodies)
            {
                if (!kvp.Key)
                {
                    toRemoveRBs.Add(kvp.Key);
                }
            }
            for (int i = 0; i < toRemoveRBs.Count; i++)
                _bodies.Remove(toRemoveRBs[i]);

            _scratchLimbs.Clear();
            _scratchLimbs.AddRange(UnityEngine.Object.FindObjectsOfType<LimbBehaviour>());

            for (int i = 0; i < _scratchLimbs.Count; i++)
            {
                var limb = _scratchLimbs[i];
                if (!limb) continue;
                if (!_limbs.ContainsKey(limb))
                {
                    _limbs[limb] = new TrackedLimb(limb);

                    if (_applied && !_ignoreSet.Contains(limb))
                    {
                        _limbs[limb].ApplySlow(ClampSlow(slowFactor));
                    }
                }
            }

            var toRemoveLimbs = new List<LimbBehaviour>();
            foreach (var kvp in _limbs)
            {
                if (!kvp.Key)
                {
                    toRemoveLimbs.Add(kvp.Key);
                }
            }
            for (int i = 0; i < toRemoveLimbs.Count; i++)
                _limbs.Remove(toRemoveLimbs[i]);

            if (_applied) ApplyNewRealtimeObjects();
        }

        private void ApplyNewRealtimeObjects()
        {
            float factor = ClampSlow(slowFactor);

            var systems = UnityEngine.Object.FindObjectsOfType<ParticleSystem>();
            for (int i = 0; i < systems.Length; i++)
            {
                var ps = systems[i];
                if (!_originalParticleTimeScale.ContainsKey(ps))
                {
                    var main = ps.main;
                    _originalParticleTimeScale[ps] = main.simulationSpeed;
                    main.simulationSpeed = factor;
                }
            }

            var audios = UnityEngine.Object.FindObjectsOfType<AudioSource>();
            for (int i = 0; i < audios.Length; i++)
            {
                var a = audios[i];
                if (!_originalPitch.ContainsKey(a))
                {
                    _originalPitch[a] = a.pitch;
                    if (!a.gameObject.name.Contains("UI Sound"))
                        a.pitch = factor;
                }
            }
        }

        private void ApplyAll()
        {
            slowFactor = Settings.main.Get<float>("SlowMotionSpeed");

            _applied = true;
            FirstSlow = false;

            float factor = ClampSlow(slowFactor);

            _originalParticleTimeScale.Clear();
            _originalPitch.Clear();

            foreach (var kvp in _bodies)
            {
                var rb = kvp.Key;
                if (!rb || rb.gameObject.name == "ToolController") continue;

                var limb = rb.GetComponent<LimbBehaviour>();
                if (limb && _ignoreSet.Contains(limb))
                {
                    kvp.Value.RestoreImmediate();
                    continue;
                }

                kvp.Value.ApplySlow(factor, scaleMass);
            }

            foreach (var kvp in _limbs)
            {
                var limb = kvp.Key;
                if (!limb) continue;

                if (_ignoreSet.Contains(limb))
                {
                    kvp.Value.RestoreImmediate();
                    continue;
                }

                kvp.Value.ApplySlow(factor);
            }

            foreach (var kvp in _bodies)
            {
                var rb = kvp.Key;
                if (!rb || rb.gameObject.name == "ToolController") continue;

                var limb = rb.GetComponent<LimbBehaviour>();
                if (limb && _ignoreSet.Contains(limb)) continue;

                if (!kvp.Value.VelRemoved)
                {
                    rb.velocity *= factor;
                    rb.angularVelocity *= factor;
                    kvp.Value.VelRemoved = true;
                }
            }

            ApplyNewRealtimeObjects();
        }

        private void RestoreAll()
        {
            foreach (var kvp in _bodies) kvp.Value.RestoreImmediate();
            foreach (var kvp in _limbs) kvp.Value.RestoreImmediate();

            foreach (var kvp in _bodies)
            {
                var rb = kvp.Key;
                if (!rb) continue;

                if (kvp.Value.VelRemoved)
                {
                    float factor = ClampSlow(slowFactor);
                    if (factor > EPS)
                    {
                        rb.velocity /= factor;
                        rb.angularVelocity /= factor;
                    }
                    kvp.Value.VelRemoved = false;
                }
            }

            var audioList = new List<KeyValuePair<AudioSource, float>>(_originalPitch);
            for (int i = 0; i < audioList.Count; i++)
            {
                var a = audioList[i].Key;
                var pitch = audioList[i].Value;
                if (!a) continue;
                a.pitch = pitch;
            }

            var psList = new List<KeyValuePair<ParticleSystem, float>>(_originalParticleTimeScale);
            for (int i = 0; i < psList.Count; i++)
            {
                var ps = psList[i].Key;
                var sim = psList[i].Value;
                if (!ps) continue;
                var main = ps.main;
                main.simulationSpeed = Mathf.Max(sim, EPS);
            }

            _originalPitch.Clear();
            _originalParticleTimeScale.Clear();

            _applied = false;
        }

        private void RestoreAllImmediate()
        {
            try
            {
                RestoreAll();
            }
            catch { }
        }

        private void UpdateDynamicAdjustments()
        {
            float factor = ClampSlow(slowFactor);

            foreach (var kvp in _bodies)
            {
                var rb = kvp.Key;
                var tracked = kvp.Value;
                if (!rb) continue;

                var limb = rb.GetComponent<LimbBehaviour>();
                bool ignored = limb && _ignoreSet.Contains(limb);

                if (ignored)
                {
                    tracked.RestoreImmediate();
                    continue;
                }

                tracked.AdaptAndApplyIfNeeded(factor, scaleMass);
            }

            foreach (var kvp in _limbs)
            {
                var limb = kvp.Key;
                var tracked = kvp.Value;
                if (!limb) continue;

                if (_ignoreSet.Contains(limb))
                {
                    tracked.RestoreImmediate();
                    continue;
                }

                tracked.AdaptAndApplyIfNeeded(factor);
            }
        }

        private static float ClampSlow(float s)
        {
            return Mathf.Clamp(s, 0.01f, 1f);
        }

        private sealed class TrackedBody
        {
            private readonly Rigidbody2D _rb;

            private float _baseMass;
            private float _baseGravity;
            private float _baseDrag;
            private float _baseAngularDrag;

            private float _appliedMass;
            private float _appliedGravity;
            private float _appliedDrag;
            private float _appliedAngularDrag;

            public bool VelRemoved;

            public TrackedBody(Rigidbody2D rb)
            {
                _rb = rb;
                CaptureBaseline();
            }

            public void CaptureBaseline()
            {
                if (!_rb || _rb.gameObject.name == "ToolController") return;
                _baseMass = Mathf.Max(EPS, _rb.mass);
                _baseGravity = _rb.gravityScale;
                _baseDrag = _rb.drag;
                _baseAngularDrag = _rb.angularDrag;

                _appliedMass = _rb.mass;
                _appliedGravity = _rb.gravityScale;
                _appliedDrag = _rb.drag;
                _appliedAngularDrag = _rb.angularDrag;

                VelRemoved = false;
            }

            public void ApplySlow(float factor, bool scaleMass)
            {
                if (!_rb || _rb.gameObject.name == "ToolController") return;
                if (_rb.bodyType == RigidbodyType2D.Static) return;

                if (scaleMass)
                {
                    float targetMass = Mathf.Max(EPS, _baseMass * factor);
                    if (!Mathf.Approximately(_rb.mass, targetMass))
                        _rb.mass = targetMass;
                }

                float targetGravity = _baseGravity * factor;
                float targetDrag = _baseDrag * factor;
                float targetAngDrag = _baseAngularDrag * factor;

                if (!Mathf.Approximately(_rb.gravityScale, targetGravity))
                    _rb.gravityScale = 0;

                if (!Mathf.Approximately(_rb.drag, targetDrag))
                    _rb.drag = targetDrag;

                if (!Mathf.Approximately(_rb.angularDrag, targetAngDrag))
                    _rb.angularDrag = targetAngDrag;

                _appliedMass = _rb.mass;
                _appliedGravity = _rb.gravityScale;
                _appliedDrag = _rb.drag;
                _appliedAngularDrag = _rb.angularDrag;
            }

            public void RestoreImmediate()
            {
                if (_rb.gameObject.name == "ToolController") return;

                if (_rb.bodyType != RigidbodyType2D.Static)
                {
                    _rb.mass = _baseMass;
                    _rb.gravityScale = _baseGravity;
                    _rb.drag = _baseDrag;
                    _rb.angularDrag = _baseAngularDrag;
                }
                _appliedMass = _rb.mass;
                _appliedGravity = _rb.gravityScale;
                _appliedDrag = _rb.drag;
                _appliedAngularDrag = _rb.angularDrag;
            }

            public void AdaptAndApplyIfNeeded(float factor, bool scaleMass)
            {
                if (!_rb || _rb.gameObject.name == "ToolController") return;
                if (_rb.bodyType == RigidbodyType2D.Static) return;

                float expectedGravity = _baseGravity * factor;
                float expectedDrag = _baseDrag * factor;
                float expectedAngDrag = _baseAngularDrag * factor;

                bool externalGravChange = !ApproximatelyWithEps(_rb.gravityScale, expectedGravity) && !ApproximatelyWithEps(_rb.gravityScale, _appliedGravity);
                bool externalDragChange = !ApproximatelyWithEps(_rb.drag, expectedDrag) && !ApproximatelyWithEps(_rb.drag, _appliedDrag);
                bool externalAngDragChange = !ApproximatelyWithEps(_rb.angularDrag, expectedAngDrag) && !ApproximatelyWithEps(_rb.angularDrag, _appliedAngularDrag);

                if (externalGravChange)
                    _baseGravity = _rb.gravityScale / Mathf.Max(EPS, factor);
                if (externalDragChange)
                    _baseDrag = _rb.drag / Mathf.Max(EPS, factor);
                if (externalAngDragChange)
                    _baseAngularDrag = _rb.angularDrag / Mathf.Max(EPS, factor);

                if (scaleMass && !ApproximatelyWithEps(_rb.mass, _baseMass * factor) && !ApproximatelyWithEps(_rb.mass, _appliedMass))
                {
                    _baseMass = _rb.mass / Mathf.Max(EPS, factor);
                }

                ApplySlow(factor, scaleMass);
            }

            private static bool ApproximatelyWithEps(float a, float b) => Mathf.Abs(a - b) <= 0.0005f;
        }

        private sealed class TrackedLimb
        {
            private readonly LimbBehaviour _limb;

            private float _baseStrength;
            private float _baseImpactMult;
            private float _baseBreakThresh;
            private float _baseUprightForce;

            private float _appliedStrength;
            private float _appliedImpactMult;
            private float _appliedBreakThresh;
            private float _appliedUprightForce;

            public TrackedLimb(LimbBehaviour limb)
            {
                _limb = limb;
                CaptureBaseline();
            }

            public void CaptureBaseline()
            {
                if (!_limb) return;
                _baseStrength = _limb.BaseStrength;
                _baseImpactMult = _limb.ImpactDamageMultiplier;
                _baseBreakThresh = _limb.BreakingThreshold;
                _baseUprightForce = _limb.FakeUprightForce;

                _appliedStrength = _baseStrength;
                _appliedImpactMult = _baseImpactMult;
                _appliedBreakThresh = _baseBreakThresh;
                _appliedUprightForce = _baseUprightForce;
            }

            public void ApplySlow(float factor)
            {
                if (!_limb) return;
                factor /= 10;
                float newStrength = _baseStrength * factor;
                float newUpright = _baseUprightForce * factor;
                float newBreak = _baseBreakThresh * factor;
                float newImpact = _baseImpactMult / Mathf.Max(EPS, factor);

                if (!Mathf.Approximately(_limb.BaseStrength, newStrength)) _limb.BaseStrength = newStrength;
                if (!Mathf.Approximately(_limb.FakeUprightForce, newUpright)) _limb.FakeUprightForce = newUpright;
                if (!Mathf.Approximately(_limb.ImpactDamageMultiplier, newImpact)) _limb.ImpactDamageMultiplier = newImpact;

                _appliedStrength = _limb.BaseStrength;
                _appliedImpactMult = _limb.ImpactDamageMultiplier;
                _appliedBreakThresh = _limb.BreakingThreshold;
                _appliedUprightForce = _limb.FakeUprightForce;

                if (_limb.Person && _limb.Person.ActivePose != null)
                {
                    _limb.Person.ActivePose.AnimationSpeedMultiplier = factor;
                }
            }

            public void RestoreImmediate()
            {
                if (!_limb) return;

                _limb.BaseStrength = _baseStrength;
                _limb.FakeUprightForce = _baseUprightForce;
                _limb.BreakingThreshold = _baseBreakThresh;
                _limb.ImpactDamageMultiplier = _baseImpactMult;

                if (_limb.Person && _limb.Person.ActivePose != null)
                {
                    _limb.Person.ActivePose.AnimationSpeedMultiplier = 1;
                }

                _appliedStrength = _limb.BaseStrength;
                _appliedImpactMult = _limb.ImpactDamageMultiplier;
                _appliedBreakThresh = _limb.BreakingThreshold;
                _appliedUprightForce = _limb.FakeUprightForce;
            }

            public void AdaptAndApplyIfNeeded(float factor)
            {
                if (!_limb) return;

                float expStrength = _baseStrength * factor;
                float expUpright = _baseUprightForce * factor;
                float expBreak = _baseBreakThresh * factor;
                float expImpact = _baseImpactMult / Mathf.Max(EPS, factor);

                bool chStrength = !Approx(_limb.BaseStrength, expStrength) && !Approx(_limb.BaseStrength, _appliedStrength);
                bool chUpright = !Approx(_limb.FakeUprightForce, expUpright) && !Approx(_limb.FakeUprightForce, _appliedUprightForce);
                bool chBreak = !Approx(_limb.BreakingThreshold, expBreak) && !Approx(_limb.BreakingThreshold, _appliedBreakThresh);
                bool chImpact = !Approx(_limb.ImpactDamageMultiplier, expImpact) && !Approx(_limb.ImpactDamageMultiplier, _appliedImpactMult);

                if (chStrength) _baseStrength = _limb.BaseStrength / Mathf.Max(EPS, factor);
                if (chUpright) _baseUprightForce = _limb.FakeUprightForce / Mathf.Max(EPS, factor);
                if (chBreak) _baseBreakThresh = _limb.BreakingThreshold / Mathf.Max(EPS, factor);
                if (chImpact) _baseImpactMult = _limb.ImpactDamageMultiplier * factor;

                ApplySlow(factor);
            }

            private static bool Approx(float a, float b) => Mathf.Abs(a - b) <= 0.0005f;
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

    public class StretchyBody : MonoBehaviour, Messages.IUse
    {
        public float SizeAdded = 0;
        public bool CanStretch = false;
        public bool Stretched = false;
        float stretchDuration = 0.5f;
        public bool stretching;

        public void Start()
        {
            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => !ColorpickerDialogBehaviour.IsOpen, "setAddSizeThing", "Add Stretch Size", "Add Stretch Size", delegate
            {
                Utils.OpenFloatInputDialog(0, this, delegate (StretchyBody obj, float c)
                {
                    if (c >= 10)
                    {
                        DialogBox dialog = (DialogBox)null;
                        dialog = DialogBoxManager.Notification($"<color=\"red\">This size is too big, please choose a size <10");
                    }
                    else
                    {
                        SizeAdded = c;
                    }

                }, "Add More Size", "Size to add");
            }));
        }

        public void Use(ActivationPropagation activation)
        {
            if (!CanStretch || stretching)
                return;

            if (Stretched)
            {
                stretching = true;
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    if (limb.GetComponent<StretchyArms>())
                    {
                        limb.GetComponent<StretchyArms>().Stretched = false;
                        limb.GetComponent<StretchyArms>().CanStretch = true;
                    }
                    StartCoroutine(SmoothScale(limb.transform, new Vector2(1, 1)));
                }
                Stretched = false;
            }
            else
            {
                stretching = true;
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {

                    if (limb.GetComponent<StretchyArms>())
                    {
                        limb.GetComponent<StretchyArms>().CanStretch = false;
                    }
                    if (limb.name.Contains("Head"))
                    {
                        StartCoroutine(SmoothScale(limb.transform, new Vector2(1.8f + SizeAdded, 1.8f + SizeAdded)));
                    }
                    if (limb.name.Contains("Body"))
                    {
                        StartCoroutine(SmoothScale(limb.transform, new Vector2(1.9f + SizeAdded, 1.9f + SizeAdded)));
                    }
                    if (limb.name.Contains("UpperArm"))
                    {
                        StartCoroutine(SmoothScale(limb.transform, new Vector2(2f + SizeAdded, 2f + SizeAdded)));
                    }
                    if (limb.name.Contains("LowerArm"))
                    {
                        StartCoroutine(SmoothScale(limb.transform, new Vector2(1.8f + SizeAdded, 1.8f + SizeAdded)));
                    }
                    if (limb.name.Contains("Leg"))
                    {
                        StartCoroutine(SmoothScale(limb.transform, new Vector2(1.8f + SizeAdded, 1.8f + SizeAdded)));
                    }
                    if (limb.name.Contains("Foot"))
                    {
                        StartCoroutine(SmoothScale(limb.transform, new Vector2(1.5f + SizeAdded, 1.5f + SizeAdded)));
                    }
                }
                Stretched = true;
            }
        }

        public IEnumerator SmoothScale(Transform Target, Vector2 targetScale)
        {
            Vector2 initialScale = Target.localScale;
            float elapsed = 0f;

            while (elapsed < stretchDuration)
            {
                Target.localScale = Vector2.Lerp(initialScale, targetScale, elapsed / stretchDuration);
                Target.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                elapsed += Time.deltaTime;
                yield return null;
            }

            Target.localScale = targetScale;
            stretching = false;
        }
    }

    public class StretchyArms : MonoBehaviour, Messages.IUse
    {
        public float StretchLength = 0.5f;
        public bool CanStretch = false;
        public bool Stretched = false;
        float stretchDuration = 0.5f;
        public bool stretching;

        public void Start()
        {
            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => !ColorpickerDialogBehaviour.IsOpen, "changeStretchLength", "Change Stretch Length", "Change Stretch Length", delegate
            {
                Utils.OpenFloatInputDialog(1, this, delegate (StretchyArms obj, float c)
                {
                    if (c >= 10)
                    {
                        DialogBox dialog = (DialogBox)null;
                        dialog = DialogBoxManager.Notification($"<color=\"red\">This size is too big, please choose a size <10");
                    }
                    else
                    {
                        StretchLength = c;
                    }
                }, "Add More Size", "Size to add");
            }));
        }

        public void Use(ActivationPropagation activation)
        {
            if (!CanStretch || stretching)
                return;

            if (Stretched)
            {
                stretching = true;
                foreach (var limb in transform.parent.GetComponentsInChildren<LimbBehaviour>())
                {
                    StartCoroutine(SmoothScale(limb.transform, new Vector2(1, 1)));
                }
                Stretched = false;
            }
            else
            {
                stretching = true;
                foreach (var limb in transform.parent.GetComponentsInChildren<LimbBehaviour>())
                {
                    StartCoroutine(SmoothScale(limb.transform, new Vector2(limb.transform.localScale.x + StretchLength, limb.transform.localScale.y + StretchLength)));
                }
                Stretched = true;
            }
        }

        public IEnumerator SmoothScale(Transform Target, Vector2 targetScale)
        {
            Vector2 initialScale = Target.localScale;
            float elapsed = 0f;

            while (elapsed < stretchDuration)
            {
                Target.localScale = Vector2.Lerp(initialScale, targetScale, elapsed / stretchDuration);
                Target.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                elapsed += Time.deltaTime;
                yield return null;
            }

            Target.localScale = targetScale;
            stretching = false;
        }
    }

    public class StretchyManager : Power
    {
        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<StretchyManager>();
            power.Name = "Strechy";
            power.icon = icon;

            power.targetLimb = TargettedLimb.Head;


            foreach (var limb in Person.Limbs)
            {
                if (limb.Joint != null)
                {
                    limb.Joint.autoConfigureConnectedAnchor = false;
                }

                if (limb.name.Contains("UpperBody"))
                {
                    limb.gameObject.AddComponent<StretchyBody>();
                }

                if (limb.name.Contains("UpperArm"))
                {
                    limb.gameObject.AddComponent<StretchyArms>();
                }

                if (limb.name.Contains("UpperLeg"))
                {
                    limb.gameObject.AddComponent<StretchyArms>();
                }
            }

            return power;
        }

        public override void EnablePower()
        {
            base.EnablePower();

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.TryGetComponent<StretchyArms>(out var arm))
                {
                    arm.CanStretch = true;
                }

                if (limb.TryGetComponent<StretchyBody>(out var bod))
                {
                    bod.CanStretch = true;
                }
            }
        }

        public override void DisablePower()
        {
            base.DisablePower();

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.TryGetComponent<StretchyArms>(out var arm))
                {
                    arm.CanStretch = false;
                    arm.stretching = true;
                    foreach (var limbb in transform.parent.GetComponentsInChildren<LimbBehaviour>())
                    {
                        StartCoroutine(arm.SmoothScale(limbb.transform, new Vector2(1, 1)));
                    }
                    arm.Stretched = false;
                }

                if (limb.TryGetComponent<StretchyBody>(out var bod))
                {
                    bod.CanStretch = false;
                    bod.stretching = true;
                    foreach (var limbb in transform.parent.GetComponentsInChildren<LimbBehaviour>())
                    {
                        StartCoroutine(bod.SmoothScale(limbb.transform, new Vector2(1, 1)));
                    }
                    bod.Stretched = false;
                }
            }
        }
    }

    public class Clone : Power, Messages.IUse
    {
        public PersonBehaviour person;
        public GameObject prefab;
        public string pfxname;
        public List<List<Sprite>> cloneSprite;
        public List<GameObject> clones = new List<GameObject>();
        public Action<GameObject> edit;

        public static Clone SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, GameObject prefab, List<List<Sprite>> cloneSprite, Action<GameObject> edit = null)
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
            power.edit = edit;
            return power;
        }

        public void Use(ActivationPropagation activation)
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
                                limb.transform.position = limbb.transform.position;
                                limb.transform.rotation = limbb.transform.rotation;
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

                if (copyPerson != null && copyPerson.Limbs != null && clones != null)
                {
                    foreach (var limb in copyPerson.Limbs)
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
    }

    public class SizeChange : Power, Messages.IUse
    {
        float defaultSize = 3;
        public float Size = 3;
        public bool Stretched = false;
        float stretchDuration = 1f;
        public bool stretching;

        List<GameObject> decals = new List<GameObject>();
        public static SizeChange SetPower(PersonBehaviour person, LimbBehaviour limb, Sprite icon, float size = 0.1f, string name = "Shrink")
        {
            var power = limb.gameObject.AddComponent<SizeChange>();
            power.icon = icon;
            power.Name = name;
            power.Description = name + "s the user";
            power.targetLimb = Mod.ModAPIPlus.GetTargettedLimb(limb.gameObject);
            power.Size = size;
            power.defaultSize = size;

            limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => !ColorpickerDialogBehaviour.IsOpen, "setAddSizeThing", "Change Size", "Change Size", delegate
            {
                Utils.OpenFloatInputDialog(power.Size, power, delegate (SizeChange obj, float c)
                {
                    power.Size = c;

                }, "Change " + name + " Size", "Change the target size of the user's ability (Default value is" + power.defaultSize + ")");
            }));

            foreach (var Limb in person.Limbs)
                if (Limb.Joint != null)
                    Limb.Joint.autoConfigureConnectedAnchor = false;
            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled || stretching)
                return;

            if (Stretched)
            {
                foreach (var sizeChange in transform.root.GetComponentsInChildren<SizeChange>())
                {
                    sizeChange.stretching = true;
                }
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    ModAPI.CreateParticleEffect("Flash", limb.transform.position);
                    StartCoroutine(SmoothScale(limb.transform, new Vector2(1, 1)));
                }
                foreach (var sizeChange in transform.root.GetComponentsInChildren<SizeChange>())
                {
                    sizeChange.Stretched = false;
                }
            }
            else
            {
                foreach (var sizeChange in transform.root.GetComponentsInChildren<SizeChange>())
                {
                    sizeChange.stretching = true;
                }
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    ModAPI.CreateParticleEffect("Spark", limb.transform.position);
                    StartCoroutine(SmoothScale(limb.transform, new Vector2(Size, Size)));
                }
                foreach (var sizeChange in transform.root.GetComponentsInChildren<SizeChange>())
                {
                    sizeChange.Stretched = true;
                }
            }
        }

        public void OnDestroy()
        {
            foreach (var dec in decals)
                Destroy(dec);
        }

        public IEnumerator SmoothScale(Transform Target, Vector2 targetScale)
        {
            Vector2 initialScale = Target.localScale;
            float elapsed = 0f;

            float[] thresholds = { 0.25f, 0.50f, 0.75f, 1.0f };
            int nextThresholdIndex = 0;

            while (elapsed < stretchDuration)
            {
                float t = elapsed / stretchDuration;
                Target.localScale = Vector2.Lerp(initialScale, targetScale, t);

                var phys = Target.GetComponent<PhysicalBehaviour>();
                if (phys)
                {
                    phys.RecalculateMassBasedOnSize();
                }

                while (nextThresholdIndex < thresholds.Length && t >= thresholds[nextThresholdIndex])
                {
                    StartCoroutine(CreateAfterimage(Target));
                    nextThresholdIndex++;
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            Target.localScale = targetScale;
            if (nextThresholdIndex < thresholds.Length)
            {
                StartCoroutine(CreateAfterimage(Target));
            }

            foreach (var sizeChange in transform.root.GetComponentsInChildren<SizeChange>())
            {
                sizeChange.stretching = false;
            }
        }

        private IEnumerator CreateAfterimage(Transform target)
        {
            if (!target) yield break;

            var sr = target.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null) yield break;

            GameObject afterimage = new GameObject("Afterimage");
            afterimage.transform.position = target.position;
            afterimage.transform.rotation = target.rotation;
            var a = target.transform.localScale;
            var b = target.transform.root.localScale;
            afterimage.transform.localScale = new Vector3(a.x * b.x, a.y * b.y, 1);

            var aisr = afterimage.AddComponent<SpriteRenderer>();
            aisr.sprite = sr.sprite;
            aisr.flipX = sr.flipX;
            aisr.flipY = sr.flipY;
            aisr.sortingLayerID = sr.sortingLayerID;
            aisr.sortingOrder = sr.sortingOrder - 1;
            aisr.material = sr.sharedMaterial;

            Color baseColor = sr.color;
            baseColor.a = 0.9f;
            aisr.color = baseColor;
            decals.Add(afterimage);
            yield return StartCoroutine(FadeAndDestroy(aisr, 2f));
        }

        private IEnumerator FadeAndDestroy(SpriteRenderer sr, float duration)
        {
            if (!sr) yield break;
            float elapsed = 0f;
            Color start = sr.color;
            while (elapsed < duration && sr)
            {
                float t = elapsed / duration;
                if (sr)
                {
                    Color c = start;
                    c.a = Mathf.Lerp(start.a, 0f, t);
                    sr.color = c;
                }
                elapsed += Time.deltaTime;
                yield return null;
            }
            if (sr)
            {
                Color c = sr.color;
                c.a = 0f;
                sr.color = c;
                decals.Remove(sr.gameObject);
                Destroy(sr.gameObject);
            }
        }
    }

    public class Thruster : Power, Messages.IUse
    {
        public bool InFlight = false;
        bool thruststart = false;
        public PersonBehaviour person;

        GameObject SpriteLightFlash;

        float gravity;
        float ogbasestrength = 8.5f;

        public Color32 ThrustColor = new Color32(52, 204, 255, 255);
        public Color32 ThrustColor2 = new Color32(96, 210, 255, 20);

        public static Thruster SetPower(PersonBehaviour person, LimbBehaviour limb, Sprite icon, Color32 thrust = new Color32(), Color32 thrust2 = new Color32(), bool thrustOnStart = false)
        {
            var power = limb.gameObject.AddComponent<Thruster>();
            power.icon = icon;
            power.person = person;
            power.Name = "Thruster";
            power.Description = "Allows the user to fly by activating their feet!";
            power.targetLimb = Mod.ModAPIPlus.GetTargettedLimb(limb.gameObject);
            power.ThrustColor = thrust.CompareRGB(new Color32()) ? power.ThrustColor : thrust;
            power.ThrustColor2 = thrust2.CompareRGB(new Color32()) ? power.ThrustColor2 : thrust2;
            power.targetLimb = Mod.ModAPIPlus.GetTargettedLimb(limb.gameObject);
            power.thruststart = thrustOnStart;
            return power;
        }

        void OnDestroy()
        {
            Destroy(SpriteLightFlash);
        }

        public override void DisablePower()
        {
            base.DisablePower();
        }

        public override void Start()
        {
            base.Start();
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


            if (thruststart)
            {
                StartThrusting();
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
                        limb.GetComponent<Rigidbody2D>().angularVelocity *= 0.94f;
                        limb.GetComponent<Rigidbody2D>().velocity *= 0.94f;
                        limb.GetComponent<Rigidbody2D>().gravityScale = 0;

                        if (limb.name.Contains("Body"))
                        {
                            float num2 = 0.01f / 1.5f;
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
            if (!InFlight)
                return;

            InFlight = false;
            SpriteLightFlash.GetComponent<ParticleSystem>().Stop();
            person.OverridePoseIndex = -1;
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Arm"))
                {
                    limb.BaseStrength = ogbasestrength;
                }

                if (limb.TryGetComponent<Thruster>(out var thrus) && thrus != this)
                    thrus.StopThrusting();

                limb.GetComponent<Rigidbody2D>().gravityScale = 1;
            }
        }

        public void StartThrusting()
        {
            if (!InFlight && Enabled)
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
                    if (limb.TryGetComponent<Thruster>(out var thrus) && thrus != this)
                        thrus.StartThrusting();
                }
            }
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled)
                return;

            if (!InFlight)
            {
                StartThrusting();
            }
            else
            {
                StopThrusting();
            }
        }
    }

    public class Repulsor : Power
    {
        LimbBehaviour limb;
        public Vector2 BarrelPos = new Vector2(0, -0.25f);
        public Color32 laserColor = new Color(0, 255, 250, 255);

        public static Repulsor SetPower(PersonBehaviour person, LimbBehaviour limb, Sprite icon, Color32 laserColor = new Color32())
        {
            var power = limb.gameObject.AddComponent<Repulsor>();
            power.limb = limb;
            power.icon = icon;
            power.Name = "Repulsor";
            power.Description = "Shoots a powerful energy blast.";
            power.targetLimb = Mod.ModAPIPlus.GetTargettedLimb(limb.gameObject);
            power.laserColor = laserColor.CompareRGB(new Color32()) ? power.laserColor : laserColor;
            return power;
        }

        public override void EnablePower()
        {
            base.EnablePower();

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

            var blaster = gameObject.AddComponent<BlasterBehaviour>();
            var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

            blaster.barrelDirection = Vector2.down;

            blaster.barrelPosition = BarrelPos;

            var audiosource = gameObject.AddComponent<AudioSource>();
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
            muzzleflash.GetComponent<ParticleSystem>().startColor = laserColor;
            muzzleflash.transform.GetChild(0).GetComponent<ParticleSystem>().startColor = laserColor;
            if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
            {
                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
            }
            blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

            blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = laserColor;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = laserColor;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
            
            blaster.Clips = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Clips;
        }

        public override void DisablePower()
        {
            base.DisablePower();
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

    public class Phase : Power, Messages.IUse
    {
        public bool Vibrating = false;
        public PersonBehaviour person;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<Phase>();
            power.person = Person;
            power.Name = "Phasing";
            power.Description = "Allows the user able to phase through objects\n<color=\"yellow\">Disabling the power will revert the user back to their original form, but they can also be reverted by activating the limb again";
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
                limb.GetComponent<SpriteRenderer>().color = Vibrating ? new Color(1, 1, 1, 0.4f) : Color.white;

                limb.gameObject.layer = Vibrating ? 10 : 9;
            }
        }
    }

    public class Explosive : MonoBehaviour
    {
        private readonly Vector2[] offsets = new Vector2[]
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

        public float outlineOffset = 0.03f;

        public void Start()
        {
            CreateOutlineGlow(gameObject, gameObject.GetComponent<SpriteRenderer>().sprite, new Color32(255, 165, 0, 100), "GlowThing?");
        }


        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.relativeVelocity.magnitude > 3)
            {
                ExplosionCreator.Explode(transform.position, (GetComponent<Rigidbody2D>().mass + 1) * 2);
                if (TryGetComponent<LimbBehaviour>(out var l))
                    l.Crush();
                else
                    Destroy(gameObject);
            }
        }

        public void CreateOutlineGlow(GameObject obj, Sprite sprite, Color color, string name)
        {
            GameObject glow = new GameObject(name);
            glow.transform.SetParent(obj.transform);
            glow.transform.localPosition = Vector2.zero;
            glow.transform.localRotation = Quaternion.identity;
            glow.transform.localScale = Vector3.one;

            SpriteRenderer sr = glow.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = obj.GetComponent<SpriteRenderer>().sortingLayerName;
            sr.sortingOrder = obj.GetComponent<SpriteRenderer>().sortingOrder + 1;
            sr.material = ModAPI.FindMaterial("VeryBright");
            sr.color = color;
        }
    }

    public class SuperBombTouch : Power
    {
        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<SuperBombTouch>();
            power.Name = "Super Bomb Touch";
            power.Description = "Any object you touch with this limb will become explosive.";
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

        public void OnCollisionEnter2D(Collision2D Held)
        {
            if (!Enabled)
                return;

            if (Held.gameObject.GetComponent<Rigidbody2D>() && Held.collider.GetComponent<SpriteRenderer>() && Held.collider.gameObject.layer == 9)
            {
                if (!Held.collider.GetComponent<Explosive>())
                {
                    if (Settings.main.Get<bool>("BombShit") == false && Held.collider.GetComponent<LimbBehaviour>())
                        return;
                    foreach(var child in Held.transform.root.GetComponentsInChildren<PhysicalBehaviour>())
                        if(!child.gameObject.GetComponent<Explosive>() && child.GetComponent<SpriteRenderer>())
                            child.gameObject.AddComponent<Explosive>();
                }
            }
        }
    }

    public class BombTouch : Power
    {
        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<BombTouch>();
            power.Name = "Bomb Touch";
            power.Description = "Any object you grab with this limb will become explosive.";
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

        public void FixedUpdate()
        {
            if (Enabled == true && TryGetComponent<GripBehaviour>(out var grip))
            {
                if (grip.CurrentlyHolding != null)
                {
                    GameObject Held = grip.CurrentlyHolding.gameObject;
                    if (!Held.GetComponent<Explosive>())
                    {
                        Held.AddComponent<Explosive>();
                    }
                }
            }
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

    public class WaterSpray : Power
    {
        public AudioClip splat;
        private ParticleSystem particleSystem;

        public static Power SetPower(PersonBehaviour person, LimbBehaviour limb, Sprite icon)
        {
            var power = limb.gameObject.AddComponent<WaterSpray>();
            power.Name = "Water Spray";
            power.icon = icon;
            power.targetLimb = limb.name.Contains("Front")?TargettedLimb.FrontArm:TargettedLimb.BackArm;
            return power;
        }

        public override void Start()
        {
            base.Start();
            particleSystem = Instantiate<ParticleSystem>(ModAPI.FindSpawnable("Blood Tank").Prefab.GetComponent<BloodTankBehaviour>().BloodDrainParticles, transform, false);

            particleSystem.transform.localPosition = new Vector2(0, -0.25f);
            particleSystem.transform.localRotation = Quaternion.Euler(0, 0, 180);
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
                if (!Enabled)
                    return;
                particleSystem.Play();
                RaycastHit2D[] hit;

                hit = Physics2D.RaycastAll(transform.position, -transform.up, 4);

                RaycastHit2D hitt = Physics2D.Raycast(new Vector2(9999999, 9999999), Vector2.down);

                foreach (var hi in hit)
                {
                    if (hi.collider.TryGetComponent<LimbBehaviour>(out var lim))
                    {
                        if(lim.Person == GetComponent<LimbBehaviour>().Person)
                            continue;
                        hitt = hi;
                    }
                    else
                    {
                        hitt = hi;
                        break;
                    }
                }

                if(hitt.collider.TryGetComponent<Rigidbody2D>(out var rb) && rb.bodyType !=RigidbodyType2D.Static)
                {
                    Vector2 direction = (hitt.point - (Vector2)transform.position).normalized;
                    rb.AddForce(direction * 2, ForceMode2D.Impulse);
                }

                if (hitt.collider.TryGetComponent<LimbBehaviour>(out var limbb))
                {

                    limbb.Damage(limbb.InitialHealth / 100);
                    limbb.SkinMaterialHandler.AddDamagePoint(DamageType.Blunt, hitt.point, UnityEngine.Random.Range(1f, 10f));

                    foreach (var limb in limbb.Person.Limbs)
                    {
                        limb.PhysicalBehaviour.Extinguish();
                        limb.PhysicalBehaviour.BurnIntensity = 0;
                    }
                }
            }
            else
            {
                particleSystem.Stop();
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

            foreach (var limb in Person.Limbs)
            {
                if(!limb.gameObject.GetComponent<FlightLimb>())
                {
                    limb.gameObject.AddComponent<FlightLimb>().flight = power;
                }
            }

            return power;
        }

        public void FixedUpdate()
        {
            foreach (var limb in person.Limbs)
                limb.gameObject.GetComponent<Rigidbody2D>().drag = Mathf.Lerp(limb.gameObject.GetComponent<Rigidbody2D>().drag, InFlight ? upright ? 1 : 6.5f : 0, 0.1f);

            if (InFlight)
            {
                if (person.Braindead)
                    StopFlying();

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

                if (limb.TryGetComponent<DynamicCloth>(out var cloth))
                    foreach (var part in cloth.capePoints)
                    {
                        part.GetComponent<Rigidbody2D>().drag = 0.25f;
                        part.GetComponent<Rigidbody2D>().gravityScale = 1;
                    }

                limb.GetComponent<Rigidbody2D>().drag = 0;
                limb.GetComponent<Rigidbody2D>().gravityScale = gravity;
            }
        }

        public void StunFlying()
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


                if (limb.GetComponent<Flight>())
                    if (limb.GetComponent<Flight>().InFlight)
                        limb.GetComponent<Flight>().StunFlying();

                limb.GetComponent<Rigidbody2D>().drag = 0;
            }
        }

        public void StartFlying()
        {
            upright = false;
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
                        ogbasestrength = limb.BaseStrength;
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

                    if (limb.TryGetComponent<DynamicCloth>(out var cloth))
                        foreach (var part in cloth.capePoints)
                        {
                            part.GetComponent<Rigidbody2D>().drag = 5;
                            part.GetComponent<Rigidbody2D>().gravityScale = 0;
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

        public class FlightLimb : MonoBehaviour
        {
            public Flight flight;

            bool onCooldown = false;

            public void OnCollisionEnter2D(Collision2D collision)
            {
                if(flight.InFlight && !onCooldown && collision.rigidbody.mass > 0.01f && collision.rigidbody.bodyType != RigidbodyType2D.Static && collision.rigidbody.velocity.magnitude > GetComponent<Rigidbody2D>().velocity.magnitude && collision.relativeVelocity.magnitude > 15)
                {
                    flight.StunFlying();
                    StartCoroutine(Knockout(Mathf.Clamp(collision.relativeVelocity.magnitude * collision.rigidbody.mass * 0.5f, 0.7f, Settings.main.Get<float>("KnockoutTime"))));
                }
            }

            public void FixedUpdate()
            {
                if (onCooldown)
                {
                    if (GetComponent<Rigidbody2D>().velocity.magnitude < 3f)
                    {
                        flight.StartFlying();
                    }
                }
            }

            public IEnumerator Knockout(float time)
            {
                onCooldown = true;
                yield return new WaitForSeconds(time * 0.7f);
                flight.StartFlying();
                yield return new WaitForSeconds(time * 0.3f);
                onCooldown = false;
            }
        }
    }

    public class SuperPunch : Power
    {
        float strength = 4;
        float maxDeltaV = 50;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, float strength = 4)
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
            power.strength = strength;
            return power;
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (!Enabled)
                return;

            var rbSelf = GetComponent<Rigidbody2D>();
            var rbOther = collision.rigidbody;
            if (rbSelf == null || rbOther == null || rbOther.bodyType == RigidbodyType2D.Static)
                return;

            var relVel = collision.relativeVelocity;
            if (relVel.magnitude <= 3f)
                return;

            Vector2 toSelf = (rbSelf.position - rbOther.position).normalized;
            float approaching = Vector2.Dot(relVel, toSelf);
            if (approaching <= 0f)
                return;

            float reducedMass = (rbSelf.mass * rbOther.mass) / Mathf.Max(rbSelf.mass + rbOther.mass, 0.0001f);
            float restitution = 0.2f;
            float baseImpulse = approaching * reducedMass * strength * (1f + restitution);

            float massInfluence = rbOther.mass / Mathf.Max(rbSelf.mass + rbOther.mass, 0.0001f);
            float knockbackScale = Mathf.Clamp(massInfluence * 2f, 0.15f, 1f);

            float impulse = baseImpulse * knockbackScale;

            float maxImpulse = 15f * Mathf.Max(1f, strength);
            impulse = Mathf.Min(impulse, maxImpulse);

            Vector2 dir = (rbOther.position - rbSelf.position).normalized;
            Vector2 deltaV = (dir * impulse) / Mathf.Max(rbOther.mass, 0.0001f);

            if (deltaV.magnitude > maxDeltaV)
                deltaV = deltaV.normalized * maxDeltaV;

            rbOther.velocity += deltaV;

            CameraShakeBehaviour.main.Shake(Mathf.Clamp(deltaV.magnitude, 0.5f, 5f), transform.position);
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
        public float strength = 10;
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
                        limb.Damage(Mathf.Clamp(col.relativeVelocity.magnitude * strength * GetComponent<Rigidbody2D>().mass, 0, limb.InitialHealth * 0.25f));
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
        public float BreakingThreshold;
        public float GForceDamageThreshold;
        public float ImpactDamageMultiplier;
        public float ImpactPainMultiplier;
        public float ShotDamageMultiplier;
        public float InitialHealth;
        public float Health;
        public float FakeUprightForce;
        public float TrueInitialMass;

        public Limbs(LimbBehaviour limbb, float mass, float stength, float breaking, float gforce, float impactdam, float impactpain, float shotdamage, float initial, float health, float upright, float initialMass)
        {
            limb = limbb;
            originalMass = mass;
            originalStrength = stength;
            BreakingThreshold = breaking;
            GForceDamageThreshold = gforce;
            ImpactDamageMultiplier = impactdam;
            ImpactPainMultiplier = impactpain;
            ShotDamageMultiplier = shotdamage;
            InitialHealth = initial;
            Health = health;
            FakeUprightForce = upright;
            TrueInitialMass = initialMass;
        }
    }

    public class SuperMass : Power
    {
        public List<Limbs> limbs = new List<Limbs>();
        bool firstStart = true;
        public float NewMass = 0.5f;
        float strength = 1;

        public IEnumerator ChangeMassAfterSeconds()
        {

            if (firstStart)
            {
                firstStart = false;

                foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
                {
                    if (limb.GetComponent<Rigidbody2D>())
                    {
                        limbs.Add(new Limbs(
                            limb,
                            limb.GetComponent<Rigidbody2D>().mass,
                            limb.BaseStrength,
                            limb.BreakingThreshold,
                            limb.GForceDamageThreshold,
                            limb.ImpactDamageMultiplier,
                            limb.ImpactPainMultiplier,
                            limb.ShotDamageMultiplier,
                            limb.InitialHealth,
                            limb.Health,
                            limb.FakeUprightForce,
                            limb.PhysicalBehaviour.TrueInitialMass
                            ));
                    }
                }
            }

            foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
            {
                limb.BreakingThreshold *= strength;
                limb.GForceDamageThreshold *= strength;
                limb.ImpactDamageMultiplier /= strength == 1 ? strength : strength * 10;
                limb.ImpactPainMultiplier /= strength == 1 ? strength : strength * 10;
                limb.ShotDamageMultiplier /= strength == 1 ? strength : strength * 10;

                if (limb.HasBrain)
                {
                    limb.gameObject.AddComponent<FakeHead>().limb = limb;
                    limb.HasBrain = false;
                }

                limb.HasBrain = false;
                limb.InitialHealth *= strength;
                limb.Health *= strength;
            }

            yield return new WaitForSecondsRealtime(0.2f);

            foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
            {
                limb.BaseStrength *= NewMass >= 1 ? (NewMass * 10) < 15 ? NewMass * 10 : NewMass * 5 : 1;

                if(limb.FakeUprightForce > 0)
                    limb.FakeUprightForce *= NewMass >= 1 ? NewMass < 15 ? NewMass : (NewMass / 2) : 1;

                if (limb.GetComponent<Rigidbody2D>())
                    limb.GetComponent<Rigidbody2D>().mass = NewMass;
                limb.PhysicalBehaviour.TrueInitialMass = NewMass;
            }
        }

        public static Power SetPower(PersonBehaviour Person, Sprite icon, float newMass = 0.5f, float strength = 1)
        {
            var power = Person.gameObject.AddComponent<SuperMass>();
            power.Name = "Strength";
            power.Description = "Allows the user to become stronger, increasing the mass of their limbs and making them more powerful. \n<color=\"yellow\">This only increases mass of the human to make moving or damaging it with other objects harder, when disabled the user will return to their original mass.</color>";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Internal;
            power.NewMass = newMass;
            power.strength = strength;
            return power;
        }

        public override void DisablePower()
        {
            base.DisablePower();

            foreach (var limbb in GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (var limb in limbs)
                {
                    if (limb.limb == limbb)
                    {
                        limbb.BaseStrength = limb.originalStrength;
                        limbb.FakeUprightForce = limb.FakeUprightForce;
                        limbb.PhysicalBehaviour.TrueInitialMass = limb.originalMass;
                        if (limbb.GetComponent<Rigidbody2D>())
                            limbb.GetComponent<Rigidbody2D>().mass = limb.originalMass;
                        limbb.BreakingThreshold = limb.BreakingThreshold;
                        limbb.GForceDamageThreshold = limb.GForceDamageThreshold;
                        limbb.ImpactDamageMultiplier = limb.ImpactDamageMultiplier;
                        limbb.ImpactPainMultiplier = limb.ImpactPainMultiplier;
                        limbb.ShotDamageMultiplier = limb.ShotDamageMultiplier;
                        limbb.InitialHealth = limb.InitialHealth;
                        limbb.Health = limb.Health;
                        limbb.FakeUprightForce = limb.FakeUprightForce;
                        Debug.Log(limb.FakeUprightForce);
                        Debug.Log(limbb.FakeUprightForce);
                    }
                }
            }
        }

        public override void EnablePower()
        {
            base.EnablePower();

            StartCoroutine(ChangeMassAfterSeconds());
        }

        public class FakeHead : MonoBehaviour
        {
            public LimbBehaviour limb;
            public void FixedUpdate()
            {
                if (limb.Health <= 0)
                {
                    limb.Person.Braindead = true;
                }
            }
        }
    }

    public class DynamicCloth : MonoBehaviour
    {
        public int numberOfPoints = 20;
        public float pointSpacing = 0.085f;
        public Vector3 offset = new Vector3(-0.13f, 0.12f, 0);
        public LineRenderer lineRenderer;
        public GameObject[] capePoints;
        private Vector3[] positions;
        public Texture2D capeTexture;
        public Sprite CapeCollar;
        public GameObject CapeCollarOBJ;

        [Range(0f, 1f)] public float curveTension = 0.2f;
        [Range(-180f, 180f)] public float rotationDegrees = 0f;
        [Range(2, 50)] public int samplesPerSegment = 8;

        public static DynamicCloth CreateCloth(PersonBehaviour person, LimbBehaviour limb, Texture2D capeTex, Vector3 attachOffset)
        {
            float capeLength = capeTex.width;
            int dynamicPoints = capeTex.width / 2;

            var cape = limb.gameObject.AddComponent<DynamicCloth>();
            cape.capeTexture = capeTex;
            cape.numberOfPoints = dynamicPoints;
            cape.pointSpacing = capeLength / (dynamicPoints - 1) * ModAPI.PixelSize;
            cape.offset = attachOffset;

            cape.CapeCollarOBJ = new GameObject("CapeCollar");
            cape.CapeCollarOBJ.transform.parent = limb.transform;
            cape.CapeCollarOBJ.transform.localPosition = Vector3.zero;
            cape.CapeCollarOBJ.transform.localRotation = Quaternion.identity;
            cape.CapeCollarOBJ.transform.localScale = Vector3.one;
            var sr = cape.CapeCollarOBJ.AddComponent<SpriteRenderer>();
            sr.sprite = cape.CapeCollar;
            sr.sortingLayerID = limb.GetComponent<SpriteRenderer>().sortingLayerID;
            sr.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var renderObj = new GameObject("render");
            renderObj.transform.parent = cape.transform;
            renderObj.transform.localPosition = Vector3.zero;
            renderObj.transform.localRotation = Quaternion.identity;
            renderObj.transform.localScale = Vector3.one;
            cape.lineRenderer = renderObj.gameObject.AddComponent<LineRenderer>();
            cape.lineRenderer.positionCount = dynamicPoints;
            cape.lineRenderer.startWidth = capeTex.height * ModAPI.PixelSize;
            cape.lineRenderer.endWidth = capeTex.height * ModAPI.PixelSize;
            Material material = new Material(Shader.Find("Sprites/Default"))
            {
                mainTexture = capeTex
            };
            cape.lineRenderer.material = material;
            cape.lineRenderer.startColor = Color.white;
            cape.lineRenderer.endColor = Color.white;
            cape.lineRenderer.useWorldSpace = false;
            cape.lineRenderer.alignment = LineAlignment.View;
            cape.lineRenderer.sortingLayerName = limb.GetComponent<SpriteRenderer>().sortingLayerName;
            cape.lineRenderer.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 5;

            cape.capePoints = new GameObject[dynamicPoints];
            cape.positions = new Vector3[dynamicPoints];
            for (int i = 0; i < dynamicPoints; i++)
            {
                GameObject point = new GameObject("CapePoint" + i);
                point.transform.parent = cape.transform;
                if (i == 0)
                    point.transform.localPosition = cape.offset;
                else
                    point.transform.localPosition = cape.offset + new Vector3(0, -i * cape.pointSpacing, 0);

                Rigidbody2D rb = point.AddComponent<Rigidbody2D>();
                rb.gravityScale = 1f;
                rb.mass = 0.001f;
                rb.drag = 1.2f;
                CircleCollider2D collider = point.AddComponent<CircleCollider2D>();
                collider.radius = 0.05f;

                cape.capePoints[i] = point;
                cape.positions[i] = point.transform.localPosition;
            }

            FixedJoint2D firstJoint = cape.capePoints[0].AddComponent<FixedJoint2D>();
            firstJoint.connectedBody = cape.GetComponent<Rigidbody2D>();
            firstJoint.autoConfigureConnectedAnchor = false;

            for (int i = 0; i < dynamicPoints - 1; i++)
            {
                DistanceJoint2D joint = cape.capePoints[i].AddComponent<DistanceJoint2D>();
                joint.connectedBody = cape.capePoints[i + 1].GetComponent<Rigidbody2D>();
                cape.capePoints[i + 1].GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
                joint.autoConfigureDistance = false;
                joint.distance = cape.pointSpacing;
            }

            return cape;
        }

        public static DynamicCloth CreateCloth(GameObject attached, Texture2D capeTex, Vector3 attachOffset)
        {
            float capeLength = capeTex.width;
            int dynamicPoints = capeTex.width / 2;

            var cape = attached.gameObject.AddComponent<DynamicCloth>();
            cape.capeTexture = capeTex;
            cape.numberOfPoints = dynamicPoints;
            cape.pointSpacing = capeLength / (dynamicPoints - 1) * ModAPI.PixelSize;
            cape.offset = attachOffset;

            cape.CapeCollarOBJ = new GameObject("CapeCollar");
            cape.CapeCollarOBJ.transform.parent = attached.transform;
            cape.CapeCollarOBJ.transform.localPosition = Vector3.zero;
            cape.CapeCollarOBJ.transform.localRotation = Quaternion.identity;
            cape.CapeCollarOBJ.transform.localScale = Vector3.one;
            var sr = cape.CapeCollarOBJ.AddComponent<SpriteRenderer>();
            sr.sprite = cape.CapeCollar;
            sr.sortingLayerID = attached.GetComponent<SpriteRenderer>().sortingLayerID;
            sr.sortingOrder = attached.GetComponent<SpriteRenderer>().sortingOrder + 1;
            var renderObj = new GameObject("render");
            renderObj.transform.parent = cape.transform;
            renderObj.transform.localPosition = Vector3.zero;
            renderObj.transform.localRotation = Quaternion.identity;
            renderObj.transform.localScale = Vector3.one;
            cape.lineRenderer = renderObj.gameObject.AddComponent<LineRenderer>();
            cape.lineRenderer.positionCount = dynamicPoints;
            cape.lineRenderer.startWidth = capeTex.height * ModAPI.PixelSize;
            cape.lineRenderer.endWidth = capeTex.height * ModAPI.PixelSize;
            Material material = new Material(Shader.Find("Sprites/Default"))
            {
                mainTexture = capeTex
            };
            cape.lineRenderer.material = material;
            cape.lineRenderer.startColor = Color.white;
            cape.lineRenderer.endColor = Color.white;
            cape.lineRenderer.useWorldSpace = false;
            cape.lineRenderer.alignment = LineAlignment.View;
            cape.lineRenderer.sortingLayerName = attached.GetComponent<SpriteRenderer>().sortingLayerName;
            cape.lineRenderer.sortingOrder = attached.GetComponent<SpriteRenderer>().sortingOrder + 5;

            cape.capePoints = new GameObject[dynamicPoints];
            cape.positions = new Vector3[dynamicPoints];
            for (int i = 0; i < dynamicPoints; i++)
            {
                GameObject point = new GameObject("CapePoint" + i);
                point.transform.parent = cape.transform;
                if (i == 0)
                    point.transform.localPosition = cape.offset;
                else
                    point.transform.localPosition = cape.offset + new Vector3(0, -i * cape.pointSpacing, 0);

                Rigidbody2D rb = point.AddComponent<Rigidbody2D>();
                rb.gravityScale = 1f;
                rb.mass = 0.001f;
                rb.drag = 1.2f;
                CircleCollider2D collider = point.AddComponent<CircleCollider2D>();
                collider.radius = 0.05f;

                cape.capePoints[i] = point;
                cape.positions[i] = point.transform.localPosition;
            }

            FixedJoint2D firstJoint = cape.capePoints[0].AddComponent<FixedJoint2D>();
            firstJoint.connectedBody = cape.GetComponent<Rigidbody2D>();
            firstJoint.autoConfigureConnectedAnchor = false;

            for (int i = 0; i < dynamicPoints - 1; i++)
            {
                DistanceJoint2D joint = cape.capePoints[i].AddComponent<DistanceJoint2D>();
                joint.connectedBody = cape.capePoints[i + 1].GetComponent<Rigidbody2D>();
                cape.capePoints[i + 1].GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
                joint.autoConfigureDistance = false;
                joint.distance = cape.pointSpacing;
            }

            return cape;
        }


        public void Update()
        {
            CapeCollarOBJ.GetComponent<SpriteRenderer>().sprite = CapeCollar;
            lineRenderer.material.mainTexture = capeTexture;

            int segCount = numberOfPoints - 1;
            int samples = Mathf.Max(2, samplesPerSegment);
            Vector3[] positions = new Vector3[segCount * samples + 1];

            float s = Mathf.Clamp01(curveTension);
            for (int i = 0; i < segCount; i++)
            {
                Vector3 p0 = (i > 0) ? capePoints[i - 1].transform.localPosition : capePoints[i].transform.localPosition;
                Vector3 p1 = capePoints[i].transform.localPosition;
                Vector3 p2 = capePoints[i + 1].transform.localPosition;
                Vector3 p3 = (i < segCount - 1) ? capePoints[i + 2].transform.localPosition : capePoints[i + 1].transform.localPosition;

                Vector3 m1 = 0.5f * (1f - s) * (p2 - p0);
                Vector3 m2 = 0.5f * (1f - s) * (p3 - p1);

                for (int j = 0; j < samples; j++)
                {
                    float t = j / (float)samples;
                    float t2 = t * t;
                    float t3 = t2 * t;

                    float h00 = 2f * t3 - 3f * t2 + 1f;
                    float h10 = t3 - 2f * t2 + t;
                    float h01 = -2f * t3 + 3f * t2;
                    float h11 = t3 - t2;

                    positions[i * samples + j] = h00 * p1 + h10 * m1 + h01 * p2 + h11 * m2;
                }
            }

            positions[positions.Length - 1] = capePoints[numberOfPoints - 1].transform.localPosition;

            if (Mathf.Abs(rotationDegrees) > Mathf.Epsilon)
            {
                Vector3 pivot = capePoints[0].transform.localPosition;
                Quaternion rot = Quaternion.Euler(0f, 0f, rotationDegrees);
                for (int k = 0; k < positions.Length; k++)
                {
                    positions[k] = pivot + rot * (positions[k] - pivot);
                }
            }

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
        public static readonly PhysicalProperties Excalibur = ModAPI.FindSpawnable("Excalibur").Prefab.GetComponent<PhysicalBehaviour>().Properties;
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

        private List<List<Vector2Int>> GetPixelsOrderedLayers(Texture2D overlay, Texture2D baseTex, AnimationType type, bool randomize)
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
                    if (overlayPixel.a > 0 || basePixel.a > 0)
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
            overlaySprites.Add(overlaySprites[overlaySprites.Count - 1]);
            overlaySprites.Add(overlaySprites[overlaySprites.Count - 1]);
            overlaySprites.Add(overlaySprites[overlaySprites.Count - 1]);
            overlaySprites.Add(overlaySprites[overlaySprites.Count - 1]);
            overlaySprites.Add(overlaySprites[overlaySprites.Count - 1]);

            spriteRenderer = GetComponent<SpriteRenderer>();
            this.material = material;
            this.removeExcessTransparent = removeExcessTransparent;
            this.randomizeSpread = randomizeSpread;
            this.animationType = animationType;
            this.layerCount = overlaySprites.Count;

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
            foreach (var spr in overlaySprites)
            {
                finalWidth = Mathf.Max(finalWidth, (int)spr.rect.width);
                finalHeight = Mathf.Max(finalHeight, (int)spr.rect.height);
            }
            finalRect = new Rect(0, 0, finalWidth, finalHeight);

            baseTexture = CreateTextureFromSprite(baseSprite, finalRect);

            overlayTextures = new List<Texture2D>();
            foreach (var spr in overlaySprites)
            {
                overlayTextures.Add(CreateTextureFromSprite(spr, finalRect));
            }

            centeredFleshTex = CreateCenteredTexture(material.GetTexture("_FleshTex") as Texture2D, baseSprite.rect, finalRect);
            centeredBoneTex = CreateCenteredTexture(material.GetTexture("_BoneTex") as Texture2D, baseSprite.rect, finalRect);
            centeredDamageTex = CreateCenteredDamageTexture(Mod.DamageTexture, finalRect);

            List<List<List<Vector2Int>>> overlaysLayers = new List<List<List<Vector2Int>>>();
            foreach (var overlayTex in overlayTextures)
            {
                overlaysLayers.Add(GroupPixelsByLayer(
                    GetPixelsOrderedLayers(overlayTex, baseTexture, animationType, randomizeSpread)
                        .SelectMany(l => l).ToList(),
                    animationType, overlayTex.width, overlayTex.height));
            }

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
            bool firstLayerJustCompleted = false;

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
                            firstLayerJustCompleted = true;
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

                        baseTexture.SetPixel(pos.x, pos.y, cO);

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
                if (firstLayerJustCompleted)
                {
                    firstLayerJustCompleted = false;
                    if (IsFinalAppearanceReached(overlays[overlays.Count - 1], baseTexture))
                    {
                        break;
                    }
                }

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

        private bool IsFinalAppearanceReached(Texture2D finalTex, Texture2D currentTex)
        {
            if (!finalTex || !currentTex) return false;
            if (finalTex.width != currentTex.width || finalTex.height != currentTex.height) return false;

            var a = currentTex.GetPixels32();
            var b = finalTex.GetPixels32();
            if (a.Length != b.Length) return false;

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i].r != b[i].r || a[i].g != b[i].g || a[i].b != b[i].b || a[i].a != b[i].a)
                    return false;
            }
            return true;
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
                for (int x = 0; x < width; x++)
                    texture.SetPixel(x, y, clearColor);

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
                for (int x = 0; x < width; x++)
                    newTexture.SetPixel(x, y, clearColor);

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
                for (int x = 0; x < width; x++)
                    newTexture.SetPixel(x, y, clearColor);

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
                if (other != null)
                    limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>().Initialize(sr.sprite, new List<Sprite> { othersprite, sprite }, sr.material, true, duration, animtype, random);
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
                merg.Initialize(sr.sprite, spritess, sr.material, true, speed, invertcircle ? AnimationType.CircleIn : AnimationType.CircleOut, randomize);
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
        public static void SpreadSprite(CirculationBehaviour source, LimbBehaviour limb, List<Sprite> sprites1, List<Sprite> sprites2 = null, float speed = 4, bool randomized = true, int otherspeed = 3, HashSet<CirculationBehaviour> processedLimbs = null)
        {
            if (processedLimbs == null)
                processedLimbs = new HashSet<CirculationBehaviour>();

            processedLimbs.Add(limb.CirculationBehaviour);

            foreach (var connectedLimb in limb.CirculationBehaviour.PushesTo)
            {
                if (processedLimbs.Contains(connectedLimb))
                    continue;

                Sprite matched = GetLimbSprite(sprites1, connectedLimb.Limb);

                if (!matched)
                    continue;

                if (!connectedLimb.Limb.GetComponent<SpriteMergerAnimatorAdvanced>() && connectedLimb != source)
                {
                    processedLimbs.Add(connectedLimb);

                    var sr = connectedLimb.Limb.GetComponent<SpriteRenderer>();
                    var merg = connectedLimb.Limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>();

                    merg.OnAnimationComplete.AddListener(() =>
                    {
                        SpreadSprite(limb.CirculationBehaviour, connectedLimb.Limb, sprites1, sprites2, speed, randomized, otherspeed, processedLimbs);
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

            if (limb.CirculationBehaviour.Source != null && limb.CirculationBehaviour.Source != source)
            {
                if (processedLimbs.Contains(limb.CirculationBehaviour.Source))
                    return;

                var connectedLimb = limb.CirculationBehaviour.Source;
                Sprite matched = GetLimbSprite(sprites1, connectedLimb.Limb);

                if (!matched)
                    return;

                if (!connectedLimb.Limb.GetComponent<SpriteMergerAnimatorAdvanced>())
                {
                    processedLimbs.Add(connectedLimb);

                    var sr = connectedLimb.Limb.GetComponent<SpriteRenderer>();
                    var merg = connectedLimb.Limb.gameObject.AddComponent<SpriteMergerAnimatorAdvanced>();

                    merg.OnAnimationComplete.AddListener(() =>
                    {
                        SpreadSprite(limb.CirculationBehaviour, connectedLimb.Limb, sprites1, sprites2, speed, randomized, otherspeed, processedLimbs);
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
