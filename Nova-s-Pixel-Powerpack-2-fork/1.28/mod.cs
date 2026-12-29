using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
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
        public static string CategoryName = "Nova Pixel Powerpack 2 Mod";


        public static Texture2D DamageTexture = ModAPI.LoadSprite("Art/TempForScripts/DamageTexture.png").texture;
        public static Sprite ToggledSprite = ModAPI.LoadSprite("Art/UI/off.png");
        public static Sprite NoPowerSprite = ModAPI.LoadSprite("Art/UI/Icons/None.png");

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

                            if(skin != null && flesh != null && bone != null)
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
        }

        public static void Main()
        {
             ModAPI.RegisterCategory(CategoryName, "Category for a mod", ModAPI.LoadSprite("icon.png"));

            ModAPIPlus.CreateHuman("Pixel", "mc of the power pack", "Pixel", "Pixel", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "1");

            ModAPIPlus.CreateHuman("Kevin", "Kevin", "Kevin", "Kevin", (Instance) =>
            {

                var person = Instance.GetComponent<PersonBehaviour>();

                Instance.AddComponent<kysfuckyou>();

                foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (limb.name.Contains("UpperLeg"))
                    {
                        limb.Joint.anchor = new Vector2(0, 0.5f);
                        limb.Joint.connectedAnchor = new Vector2(0, 0.127f);
                    }
                    else if (limb.name.Contains("LowerLeg"))
                    {
                        limb.Joint.anchor = new Vector2(0, 0.72f);
                        limb.Joint.connectedAnchor = new Vector2(0f, 0.294f);
                    }
                    else if (limb.name.Contains("LowerBody"))
                    {
                        limb.Joint.anchor = new Vector2(0f, 0.3053486f);
                        limb.Joint.connectedAnchor = new Vector2(0f, 0.04034861f);
                    }
                    else if (limb.name.Contains("Foot"))
                    {
                        limb.Joint.anchor = new Vector2(-0.055f, 0.7969799f);
                        limb.Joint.connectedAnchor = new Vector2(0f, 0.5543798f);
                    }
                    else if (limb.name.Contains("LowerArm"))
                    {
                        limb.Joint.anchor = new Vector2(0, 0.32f);
                        limb.Joint.connectedAnchor = new Vector2(0f, -0.072f);
                    }
                }

                foreach (var limb in person.Limbs)
                {
                    Destroy(limb.Collider);
                    limb.Collider = limb.gameObject.AddComponent<PolygonCollider2D>();
                    Timtam.CreateCollider(limb.SkinMaterialHandler.renderer);

                    foreach (var limb2 in person.Limbs)
                    {
                        Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), limb2.GetComponent<Collider2D>(), true);
                        limb2.gameObject.AddComponent<NoCollidea>().other = limb.gameObject;
                    }
                }

            }, "b");

            ModAPIPlus.CreateHuman("Spector", "sparkle", "Spector", "Spector", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.GetComponent<Fighter>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

                Cape.CreateCapeForPerson(person, ModAPI.LoadSprite("Art/Skins/Spector/Cape.png").texture, ModAPI.LoadSprite("Art/Skins/Spector/CapeThing.png"));
            }, "a");

            ModAPIPlus.CreateHuman("Timtams", "im cool", "Timtam", "Timtam", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Richard", "from pixel power pack 1", "Richard", "Richard", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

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
                menu.AddButton("Tank Top", ModAPI.LoadSprite("Art/Thumbnails/Tank Top.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Tank Top/"));
                menu.AddButton("Pregnant", ModAPI.LoadSprite("Art/Thumbnails/Pregnant.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Pregnant/"));
            }, "a");

            ModAPIPlus.CreateHuman("Quan", "makes mods and stuff", "Quan", "Quan", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.GetComponent<Fighter>().EnablePower();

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

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Kuro", "codes mods and other stuff", "Kuro", "Kuro", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.GetComponent<Fighter>().EnablePower();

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

            ModAPIPlus.CreateHuman("Kazibleh", "draws things", "Kazibleh", "Kazibleh", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).immortal = true;
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                var flight = Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png"));
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.GetComponent<Fighter>().EnablePower();

                var gooner = new UnityEvent();
                var gooner2 = new UnityEvent();

                var goon = new UnityAction(() =>
                {
                    flight.EnablePower();
                });

                var goon2 = new UnityAction(() =>
                {
                    flight.DisablePower();
                });

                gooner.AddListener(goon);
                gooner2.AddListener(goon2);

                var menu = Instance.GetComponent<TextureMenu>();

                menu.AddButton("Kazi Devil Trigger", ModAPI.LoadSprite("Art/Thumbnails/Kazi DT.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Kazi DT/"), gooner, gooner2);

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

            ModAPIPlus.CreateHuman("Malakai", "draws things", "Malakai", "Malakai", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).immortal = true;
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.GetComponent<Fighter>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Inigoat", "draws things", "inigoat", "inigoat", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"));
                Flight.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Flight.png")).EnablePower();
                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.GetComponent<Fighter>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Chiggsters", "the most important member of the team", "Chiggsters", "Chiggsters", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).immortal = true;
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 1);
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png"), 1, true);

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.GetComponent<Fighter>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Xavier Garmilla", "He stayed up for a week", "Xavier", "Xavier", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.GetComponent<Fighter>().EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Beavis", "kazibleh wanted to add him idk", "Beavis", "Beavis", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateHuman("Butthead", "kazibleh wanted to add him idk", "Butthead", "Butthead", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SlowHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png")).EnablePower();
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                Fighter.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Fight.png")).EnablePower();

                var menu = Instance.GetComponent<TextureMenu>();

            }, "a");

            ModAPIPlus.CreateObject("Soap", "Cheese", "He made a skin but im too lazy to add it so hes a block of cheese", "Cheese", "Cheese", (Instance) =>
            {

            }, "2");


            ModAPI.Register<AlternateMouseActivator>();
            ModAPI.Register<CategoryButtonEditor>();
        }

    }


    public class Flight : Power, Messages.IUse
    {
        public bool InFlight = false;

        public PersonBehaviour person;
        float gravity;
        float ogbasestrength = 8.5f;

        public static Flight SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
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

    public class kysfuckyou : MonoBehaviour
    {
        public void Start()
        {
            StartCoroutine(aaa());
        }
        public IEnumerator aaa()
        {
            yield return new WaitForSeconds(0.01f);

            var Instance = gameObject;
            var limbStatusObjects = FindObjectsOfType<LimbStatusBehaviour>(true);
            foreach (var status in limbStatusObjects)
            {
                foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                    {
                        var myStatus = status;
                        if (limb.name.Contains("UpperLeg"))
                        {
                            limb.Joint.anchor = new Vector2(0, 0.5f);
                            limb.Joint.connectedAnchor = new Vector2(0, 0.127f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.5f, 0));
                        }
                        else if (limb.name.Contains("LowerLeg"))
                        {
                            limb.Joint.anchor = new Vector2(0, 0.72f);
                            limb.Joint.connectedAnchor = new Vector2(0f, 0.294f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.8f, 0));
                        }
                        else if (limb.name.Contains("LowerBody"))
                        {
                            limb.Joint.anchor = new Vector2(0f, 0.3053486f);
                            limb.Joint.connectedAnchor = new Vector2(0f, 0.04034861f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.25f, 0));
                        }
                        else if (limb.name.Contains("MiddleBody"))
                        {
                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.12f, 0));
                        }
                        else if (limb.name.Contains("Foot"))
                        {
                            limb.Joint.anchor = new Vector2(-0.055f, 0.7969799f);
                            limb.Joint.connectedAnchor = new Vector2(0f, 0.5543798f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.95f, 0));
                        }
                        else if (limb.name.Contains("LowerArm"))
                        {
                            limb.Joint.anchor = new Vector2(0, 0.32f);
                            limb.Joint.connectedAnchor = new Vector2(0f, -0.072f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.2f, 0));
                        }
                    }
                }
            }

            yield return new WaitForSeconds(0.01f);

            foreach (var status in limbStatusObjects)
            {
                foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                    {
                        var myStatus = status;
                        if (limb.name.Contains("UpperLeg"))
                        {
                            limb.Joint.anchor = new Vector2(0, 0.5f);
                            limb.Joint.connectedAnchor = new Vector2(0, 0.127f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.5f, 0));
                        }
                        else if (limb.name.Contains("LowerLeg"))
                        {
                            limb.Joint.anchor = new Vector2(0, 0.72f);
                            limb.Joint.connectedAnchor = new Vector2(0f, 0.294f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.8f, 0));
                        }
                        else if (limb.name.Contains("LowerBody"))
                        {
                            limb.Joint.anchor = new Vector2(0f, 0.3053486f);
                            limb.Joint.connectedAnchor = new Vector2(0f, 0.04034861f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.25f, 0));
                        }
                        else if (limb.name.Contains("MiddleBody"))
                        {
                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.12f, 0));
                        }
                        else if (limb.name.Contains("Foot"))
                        {
                            limb.Joint.anchor = new Vector2(-0.055f, 0.7969799f);
                            limb.Joint.connectedAnchor = new Vector2(0f, 0.5543798f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.95f, 0));
                        }
                        else if (limb.name.Contains("LowerArm"))
                        {
                            limb.Joint.anchor = new Vector2(0, 0.32f);
                            limb.Joint.connectedAnchor = new Vector2(0f, -0.072f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.2f, 0));
                        }
                    }
                }
            }

            yield return new WaitForSeconds(0.01f);

            foreach (var status in limbStatusObjects)
            {
                foreach (var limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (status.GetComponent<LimbStatusBehaviour>().limb == limb)
                    {
                        var myStatus = status;
                        if (limb.name.Contains("UpperLeg"))
                        {
                            limb.Joint.anchor = new Vector2(0, 0.5f);
                            limb.Joint.connectedAnchor = new Vector2(0, 0.127f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.5f, 0));
                        }
                        else if (limb.name.Contains("LowerLeg"))
                        {
                            limb.Joint.anchor = new Vector2(0, 0.72f);
                            limb.Joint.connectedAnchor = new Vector2(0f, 0.294f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.8f, 0));
                        }
                        else if (limb.name.Contains("LowerBody"))
                        {
                            limb.Joint.anchor = new Vector2(0f, 0.3053486f);
                            limb.Joint.connectedAnchor = new Vector2(0f, 0.04034861f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.25f, 0));
                        }
                        else if (limb.name.Contains("MiddleBody"))
                        {
                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.12f, 0));
                        }
                        else if (limb.name.Contains("Foot"))
                        {
                            limb.Joint.anchor = new Vector2(-0.055f, 0.7969799f);
                            limb.Joint.connectedAnchor = new Vector2(0f, 0.5543798f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.95f, 0));
                        }
                        else if (limb.name.Contains("LowerArm"))
                        {
                            limb.Joint.anchor = new Vector2(0, 0.32f);
                            limb.Joint.connectedAnchor = new Vector2(0f, -0.072f);

                            myStatus.GetComponent<ParentConstraint>().SetTranslationOffset(0, new Vector3(0, 0.2f, 0));
                        }
                    }
                }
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

        public static SpeedHealing SetPower(PersonBehaviour Personb, Sprite icon, bool immortal = false)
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

    public class DynamicCape : MonoBehaviour
    {
        [Tooltip("World-space offset for the top of the cape.")]
        public Vector3 offset = Vector3.zero;

        [Tooltip("Scale factor for spacing between points.")]
        public float sizeMultiplier = 1.0f;

        [Tooltip("Texture to tile along the spline.")]
        public Texture2D capeTexture;

        [Tooltip("Pixels Per Unit used when importing the capeTexture in Unity.")]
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
                        var sr = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, sprite, sr.material, true);
                    }
                    else if (limb.name.Contains("UpperBody") && sprite.name == "UpperBody")
                    {
                        var sr = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, sprite, sr.material, true);
                    }
                    else if (limb.name.Contains("MiddleBody") && sprite.name == "MiddleBody")
                    {
                        var sr = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, sprite, sr.material, true);
                    }
                    else if (limb.name.Contains("LowerBody") && sprite.name == "LowerBody")
                    {
                        var sr = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, sprite, sr.material, true);
                    }
                    else if (limb.name == "UpperArm" && sprite.name == "UpperArm")
                    {
                        var sr = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, sprite, sr.material, true);
                    }
                    else if (limb.name == "LowerArm" && sprite.name == "LowerArm")
                    {
                        var sr = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, sprite, sr.material, true);
                    }
                    else if (limb.name == "UpperLeg" && sprite.name == "UpperLeg")
                    {
                        var sr = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, sprite, sr.material, true);
                    }
                    else if (limb.name == "LowerLeg" && sprite.name == "LowerLeg")
                    {
                        var sr = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, sprite, sr.material, true);
                    }
                    else if (limb.name == "Foot" && sprite.name == "Foot")
                    {
                        var sr = limb.GetComponent<SpriteRenderer>();
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, sprite, sr.material, true);
                    }
                }

                if (limb.name.Contains("Front"))
                {
                    var sr = limb.GetComponent<SpriteRenderer>();
                    var matchingSprite = sprites.FirstOrDefault(s => s.name == limb.name);
                    if (matchingSprite != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, matchingSprite, sr.material, true);
                    }
                    else
                    {
                        var nonFrontSprite = sprites.FirstOrDefault(s => s.name == limb.name.Replace("Front", ""));
                        if (nonFrontSprite != null)
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(sr.sprite, nonFrontSprite, sr.material, true);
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
        public static Sprite ToggledSprite = Mod.ToggledSprite;
        public GameObject ui;
        public static GameObject MenuPrefab;
        private int buttonCount = 0;
        private List<(GameObject, Power)> Buttons = new List<(GameObject, Power)>();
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
        public GameObject ui;
        public static GameObject MenuPrefab;
        private int buttonCount = 0;
        private List<GameObject> Buttons = new List<GameObject>();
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
}
