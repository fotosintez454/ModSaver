using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Messages;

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
        public static AudioClip ProjectileLaunchReady = ModAPI.LoadSound("Sounds/Charge.wav");
        public static AudioClip HandVibrate = ModAPI.LoadSound("Sounds/HandVibrate.wav");
        public static AudioClip SandevistanClip = ModAPI.LoadSound("Sounds/Sandevistan.wav");
        public static AudioClip SandevistanExitClip = ModAPI.LoadSound("Sounds/SandevistanExit.wav");
        public static AudioClip Shing = ModAPI.LoadSound("Sounds/Shing.wav");
        public static string CategoryName = "Nova's Cyberpunk Mod";

        public static Sprite Background = ModAPI.LoadSprite("Art/UI/background.png");
        public static Sprite PBackground = ModAPI.LoadSprite("Art/UI/pbackground.png");
        public static Sprite closeSpriteButton = ModAPI.LoadSprite("Art/UI/x.png");
        public static Sprite buttonSprite = ModAPI.LoadSprite("Art/UI/button.png");
        public static Sprite ToggledSprite = ModAPI.LoadSprite("Art/UI/off.png");

        public static Sprite SandyHead = ModAPI.LoadSprite("Art/Implants/Sandevistan/Head.png");
        public static Sprite SandyUpperBod = ModAPI.LoadSprite("Art/Implants/Sandevistan/UpperBody.png");
        public static Sprite SandyMiddleBod = ModAPI.LoadSprite("Art/Implants/Sandevistan/MiddleBody.png");
        public static Sprite SandyLowerBod = ModAPI.LoadSprite("Art/Implants/Sandevistan/LowerBody.png");
        public static Sprite GorillaArm = ModAPI.LoadSprite("Art/Implants/GorillaArm.png");
        public static Sprite MonowireSprite = ModAPI.LoadSprite("Art/Implants/Monowire.png");
        public static Sprite MantisBlade = ModAPI.LoadSprite("Art/Implants/MantisBlade.png");

        public static Sprite Pointer1 = ModAPI.LoadSprite("Art/Objects/Pointer1.png");
        public static Sprite Pointer2 = ModAPI.LoadSprite("Art/Objects/Pointer2.png");
        public static Sprite Pointer3 = ModAPI.LoadSprite("Art/Objects/Pointer3.png");
        public static Sprite Pointer4 = ModAPI.LoadSprite("Art/Objects/Pointer4.png");
        public static Sprite Pointer5 = ModAPI.LoadSprite("Art/Objects/Pointer5.png");

        public static Sprite Circle1 = ModAPI.LoadSprite("Art/Objects/Circle1.png");
        public static Sprite Circle2 = ModAPI.LoadSprite("Art/Objects/Circle2.png");
        public static Sprite Circle3 = ModAPI.LoadSprite("Art/Objects/Circle3.png");
        public static Sprite Circle4 = ModAPI.LoadSprite("Art/Objects/Circle4.png");
        public static Sprite Circle5 = ModAPI.LoadSprite("Art/Objects/Circle5.png");

        public static Sprite ProjectileLaunchSprite = ModAPI.LoadSprite("Art/Implants/ProjectileLaunchArm.png");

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

            ModAPI.RegisterCategory(CategoryName, "Characters and mechanics from the world of Cyberpunk.", ModAPI.LoadSprite("icon.png"));
            List<AudioClip> tracks = ModAPI.FindSpawnable("Jukebox").Prefab.GetComponent<JukeboxBehaviour>().tracks.ToList();
            
            tracks.Add(ModAPI.LoadSound("Sounds/I REALLY WANT TO STAY AT YOUR HOUSE.wav"));

            tracks.Add(ModAPI.LoadSound("Sounds/The Rebel Path.wav"));

            ModAPI.FindSpawnable("Jukebox").Prefab.GetComponent<JukeboxBehaviour>().tracks = tracks.ToArray();

            ModAPI.Register<SlowMotionController>();

            ModAPIPlus.CreateHuman("Adam Smasher", "\"You look like a cut of fuckable meat. Are you?\"", "AdamSmasher", "AdamSmasher", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                
                if (person.transform.localScale.x > 0)
                {
                    person.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
                }else
                {
                    person.transform.localScale = new Vector3(-1.3f, 1.3f, 1.3f);
                }

                person.Limbs[0].transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        FirearmArm.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/FirearmArm.png"));
                        limb.GetComponent<FirearmArm>().EnablePower();
                    }else if(limb.name == "UpperBody")
                    {
                        Sandevistan.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Sandevistan.png"));
                        limb.GetComponent<Sandevistan>().EnablePower();
                    }
                    limb.CirculationBehaviour.ImmuneToDamage = true;
                    limb.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                    limb.GetComponent<PhysicalBehaviour>().Properties.SparksOnSlide = true;
                    limb.GetComponent<PhysicalBehaviour>().BulletPenetration = false;
                    limb.GForceDamageThreshold = 20;
                    limb.BreakingThreshold = Mathf.Infinity;
                    limb.ImpactDamageMultiplier = 0.01f;
                }
            }, "2");

            ModAPIPlus.CreateHuman("V Male", "\"If I gotta die, rather fall into my grave gun in hand and on fire. And not drag anyone down with me.\"", "V Male", "V Male", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
            }, "3");

            ModAPIPlus.CreateHuman("V Female", "\"If I gotta die, rather fall into my grave gun in hand and on fire. And not drag anyone down with me.\"", "V Female", "V Female", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
            }, "4");

            ModAPIPlus.CreateHuman("David Martinez", "\"Whatever choom, like I give a shit\"", "David", "David", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                person.GetComponent<SpeedHealing>().EnablePower();
                foreach (var limb in person.Limbs)
                {
                    if (limb.name == "UpperBody")
                    {
                        Sandevistan.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Sandevistan.png"));
                        limb.GetComponent<Sandevistan>().EnablePower();
                    }
                }

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/David.png"), ModAPIPlus.LimbSprites("Art/Skins/David/"));
                menu.AddButton("Timeskip David", ModAPI.LoadSprite("Art/Thumbnails/David Older.png"), ModAPIPlus.LimbSprites("Art/AltSkins/David Older/"));
            }, "5");

            ModAPIPlus.CreateHuman("Lucy", "\"You Never Had To Save Me.\"", "Lucy", "Lucy", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                Cyberdeck.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Cyberdeck.png"));
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        Monowire.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Monowire.png"));
                        limb.GetComponent<Monowire>().EnablePower();
                    }
                }

            }, "b");

            ModAPIPlus.CreateHuman("Maine", "\"This Is It. It’s The End Of The Line For Me. But Not For You.\"", "Maine", "Maine", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                person.GetComponent<SuperMass>().EnablePower();
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        ProjectileLaunchSystem.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/FirearmArm.png"));
                        limb.GetComponent<ProjectileLaunchSystem>().EnablePower();
                    }
                }
            }, "b");

            ModAPIPlus.CreateHuman("Johnny Silverhand", "\"OK, I'tell ya why I wanna destroy Arasaka, but I'll tell ya once. Wanna hear it? I saw corps strip farmers of water... and eventually of land. Saw them transform Night City into a machine fueled by people's crushed spirits, broken dreams and emptied pockets.\"", "Johnny", "Johnny", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                UnityEvent BaseSelectEvent = new UnityEvent();
                var uparmaltn = ModAPI.LoadSprite("Art/Skins/Johnny/UpperArmAlt.png");
                var loarmaltn = ModAPI.LoadSprite("Art/Skins/Johnny/LowerArmAlt.png");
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

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Johnny.png"), ModAPIPlus.LimbSprites("Art/Skins/Johnny/"), BaseSelectEvent);
                var iggi = ModAPI.LoadSprite("Art/Skins/Johnny/UpperArmAlt.png");
                var boboboblobo = ModAPI.LoadSprite("Art/Skins/Johnny/LowerArmAlt.png");
                person.gameObject.AddComponent<BuckyArmShit>().UpperArm = iggi;
                person.gameObject.GetComponent<BuckyArmShit>().LowerArm = boboboblobo;
            }, "5");

            ModAPIPlus.CreateHuman("Rebecca", "\"What’s Up, Choom?\"", "Rebecca", "Rebecca", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
            }, "b");

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Cyberpunk Mod] Projectile Launch System Implant",
                    NameToOrderByOverride = "1",
                    DescriptionOverride = "An arm implant that allows the wielder to shoot a high velocity missile from their arm after a short charge up.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Cyberpunk Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/ProjectileLaunchSystem.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Implants/ProjectileLaunchObject.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.AddComponent<ProjectileLaunchSystemGiver>().Icon = ModAPI.LoadSprite("Art/UI/Icons/FirearmArm.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Cyberpunk Mod] Firearm-Arm Implant",
                    NameToOrderByOverride = "1",
                    DescriptionOverride = "An arm implant that allows the wielder to use their arm as a firearm \n [Right click limb to change firearm type]",
                    CategoryOverride = ModAPI.FindCategory("Nova's Cyberpunk Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/FirearmArm.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Implants/FirearmArm.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.AddComponent<FirearmArmGiver>().Icon = ModAPI.LoadSprite("Art/UI/Icons/FirearmArm.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Cyberpunk Mod] Sandevistan Implant",
                    NameToOrderByOverride = "1",
                    DescriptionOverride = "A spinal implant that allows the wielder to slow time and perform actions not capable of a normal human.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Cyberpunk Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Sandevistan.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Implants/Sandevistan.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.AddComponent<SandevistanGiver>().Icon = ModAPI.LoadSprite("Art/UI/Icons/Sandevistan.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Cyberpunk Mod] Gorilla Arm Implant",
                    NameToOrderByOverride = "1",
                    DescriptionOverride = "An arm implant that gives the user increased fist-fighting capabilities.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Cyberpunk Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/GorillaArm.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Implants/GorillaArmObject.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.AddComponent<GorillaArmGiver>().Icon = ModAPI.LoadSprite("Art/UI/Icons/GorillaArm.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Cyberpunk Mod] Mantis Blade Implant",
                    NameToOrderByOverride = "1",
                    DescriptionOverride = "An arm implant that gives the user mantis-arm-like blades.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Cyberpunk Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/MantisBlade.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Implants/MantisBladeObject.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.AddComponent<MantisBladeGiver>().Icon = ModAPI.LoadSprite("Art/UI/Icons/MantisBlade.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Cyberpunk Mod] Monowire Implant",
                    NameToOrderByOverride = "1",
                    DescriptionOverride = "An arm implant that gives the user wires that they can attach to stuff like a rope.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Cyberpunk Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Monowire.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Implants/MonowireObject.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.AddComponent<MonowireGiver>().Icon = ModAPI.LoadSprite("Art/UI/Icons/Monowire.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Cyberpunk Mod] Militech Canto Cyberdeck",
                    NameToOrderByOverride = "1",
                    DescriptionOverride = "A cyberdeck with all available quickhacks I decided to make.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Cyberpunk Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Cyberdeck.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Implants/Cyberdeck.png");
                        Instance.FixColliders();
                        Instance.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.AddComponent<CyberdeckGiver>().Icon = ModAPI.LoadSprite("Art/UI/Icons/Cyberdeck.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Cyberpunk Mod] Rara Avis",
                    NameToOrderByOverride = "1",
                    DescriptionOverride = "A skeletal cybernetic implant that increases durability, and strength. (increases user's mass to simulate strength)",
                    CategoryOverride = ModAPI.FindCategory("Nova's Cyberpunk Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/RaraAvis.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Implants/RaraAvis.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.AddComponent<MassGiver>().Icon = ModAPI.LoadSprite("Art/UI/Icons/Strength.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Cyberpunk Mod] Blood Pump",
                    NameToOrderByOverride = "1",
                    DescriptionOverride = "A circulatory system cybernetic implant that causes user's health to steadily increase as if always being supplied with health. If hit in a vital area such as the brain, the implant cannot save the user.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Cyberpunk Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/BloodPump.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Implants/BloodPump.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.AddComponent<HealingGiver>().Icon = ModAPI.LoadSprite("Art/UI/Icons/Heal.png");
                    }
                }
            );
        }
    }

    public class MassGiver : MonoBehaviour
    {
        public Sprite Icon;

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb))
            {
                if (!limb.Person.GetComponent<SuperMass>())
                {
                    SuperMass.SetPower(limb.Person, Icon);
                    limb.Person.GetComponent<SuperMass>().EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class HealingGiver : MonoBehaviour
    {
        public Sprite Icon;

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb))
            {
                if (!limb.Person.GetComponent<SpeedHealing>())
                {
                    SpeedHealing.SetPower(limb.Person, Icon);
                    limb.Person.GetComponent<SpeedHealing>().EnablePower();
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

    public class MonowireGiver : MonoBehaviour
    {
        public Sprite Icon;

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb) && col.collider.name.Contains("LowerArm"))
            {
                if (!limb.GetComponent<Monowire>())
                {
                    Monowire.SetPower(limb.Person, limb, Icon);
                    limb.GetComponent<Monowire>().EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class Monowire : Power, Messages.IUse
    {
        private bool isFired = false;
        public Vector2 barrelPosition = new Vector2(0f, -0.1f);
        public float TheBreakForce = 1000f;
        private Vector2 firstVector;
        private Rigidbody2D firstRB;
        public Sprite web;

        public Vector2 BarrelPosition
        {
            get { return transform.TransformPoint(barrelPosition); }
        }

        public void Use(ActivationPropagation activation)
        {
            
            if (Enabled)
                Shoot();
        }

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Monowire>();
            power.Name = "Monowire";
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

            GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(GetComponent<SpriteRenderer>().sprite, Mod.MonowireSprite, GetComponent<SpriteRenderer>().material, true, false);
        }

        public override void DisablePower()
        {
            if (isFired)
            {
                DestroyJoints();
                isFired = false;
                return;
            }
            GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(GetComponent<SpriteRenderer>().sprite, GetComponent<OGSprite>().OGsprite, GetComponent<SpriteRenderer>().material, false, true);

            base.DisablePower();
        }

        public void OnDestroy()
        {
            if (isFired)
            {
                DestroyJoints();
                isFired = false;
                return;
            }
            GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(GetComponent<SpriteRenderer>().sprite, GetComponent<OGSprite>().OGsprite, GetComponent<SpriteRenderer>().material, false, true);

        }

        public void Shoot()
        {
            if (isFired)
            {
                DestroyJoints();
                isFired = false;
                return;
            }

            var direction = -transform.up;

            RaycastHit2D hit = GetValidHit(Physics2D.RaycastAll(BarrelPosition, direction, 6));
            if (hit.collider != null)
            {
                CreateJoint(hit.collider.gameObject.GetComponent<Rigidbody2D>(), hit.transform.InverseTransformPoint(hit.point));
                if (hit.collider.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    limb.SkinMaterialHandler.AddDamagePoint(DamageType.Stab, hit.point, 10);
                    limb.Damage(10);
                    var splat = ModAPI.CreateParticleEffect("BloodExplosion", hit.collider.transform.position);
                    splat.transform.localScale = Vector3.one * 0.5f;
                    foreach (ParticleSystem sys in splat.GetComponentsInChildren<ParticleSystem>())
                    {
                        sys.startColor = limb.CirculationBehaviour.GetComputedColor();
                    }
                }
            }
            else
            {
                Vector2 endPoint = BarrelPosition + (Vector2)(direction * 4);
                CreateJoint(null, endPoint);
            }

            isFired = true;
        }

        void CreateJoint(Rigidbody2D connectedBody, Vector2 connectedAnchor)
        {
            DistanceJoint2D joint = gameObject.AddComponent<DistanceJoint2D>();
            joint.maxDistanceOnly = true;
            joint.enableCollision = true;
            joint.autoConfigureDistance = true;
            joint.breakForce = TheBreakForce;
            joint.breakTorque = Mathf.Infinity;
            joint.anchor = new Vector2(0f, -0.1f);
            joint.connectedBody = connectedBody;
            joint.connectedAnchor = connectedAnchor;

            if (connectedBody != null)
                firstRB = connectedBody;

            firstVector = connectedAnchor;

            JointCreated(joint);
        }

        void DestroyJoints()
        {
            foreach (var joint in GetComponents<DistanceJoint2D>())
            {
                Destroy(joint);
            }
            foreach (var wire in GetComponents<EnergyWireBehaviour>())
            {
                Destroy(wire);
            }
        }

        RaycastHit2D GetValidHit(RaycastHit2D[] hits)
        {
            var selfPerson = GetComponent<LimbBehaviour>().Person;
            foreach (var hit in hits)
            {
                if (hit.collider.TryGetComponent(out LimbBehaviour limb))
                {
                    if (limb.Person != selfPerson)
                    {
                        if (!System.Array.Exists(selfPerson.Limbs, l => l == limb))
                        {
                            return hit;
                        }
                    }
                }
                else
                {
                    return hit;
                }
            }
            return default;
        }

        void JointCreated(DistanceJoint2D joint)
        {
            var energyWire = joint.gameObject.AddComponent<EnergyWireBehaviour>();
            energyWire.WireColor = new Color (0.3f, 0, 0, 1);
            energyWire.WireMaterial = GetComponent<SpriteRenderer>().material;
            energyWire.WireWidth = 0.025f;
            energyWire.typedJoint = joint;
            energyWire.WireMaterial = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));
            energyWire.WireMaterial.SetFloat("_GlowIntensity", 0f);
        }
    }

    public enum CyberdeckMode
    {
        SynapseBurnout,
        CyberwareMalfunction,
        Suicide,
        blackwall
    }

    public class CyberdeckGiver : MonoBehaviour
    {
        public Sprite Icon;

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb) && col.collider.name == "Head")
            {
                if (!limb.GetComponent<Cyberdeck>())
                {
                    Cyberdeck.SetPower(limb.Person, limb, Icon);
                    limb.GetComponent<Cyberdeck>().EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class Cyberdeck : Power, Messages.IUse
    {
        CyberdeckMode type = CyberdeckMode.SynapseBurnout;
        GameObject Cursor;
        bool Selecting;

        List<MonoBehaviour> use = new List<MonoBehaviour>();

        Sprite[] pointerSprites =
        {
            Mod.Pointer1,
            Mod.Pointer2,
            Mod.Pointer3,
            Mod.Pointer4,
            Mod.Pointer5
        };

        Sprite[] circleSprites =
        {
            Mod.Circle1,
            Mod.Circle2,
            Mod.Circle3,
            Mod.Circle4,
            Mod.Circle5
        };

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Cyberdeck>();
            power.Name = "Cyberdeck";
            power.icon = icon;
            Limb.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => !ColorpickerDialogBehaviour.IsOpen, "SetCyberdeckMode", "Set Cyberdeck Mode", "Set Cyberdeck Mode", delegate
            {
                DialogBox dialogBox = DialogBoxManager.Dialog("<b>Cyberdeck Modes</b>", buttons(power));
            }));

            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Selecting && enabled)
            {
                Selecting = true;
                Cursor = new GameObject("cursor");
                Cursor.AddComponent<SpriteRenderer>();
                Cursor.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                Cursor.GetComponent<SpriteRenderer>().sortingOrder = 1000;
                Cursor.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);

                if (type != CyberdeckMode.blackwall)
                {
                    StartCoroutine(PointerAnim(Cursor));
                }
                else
                {
                    Cursor.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
                    StartCoroutine(CircleAnim(Cursor));
                } 
            }
        }

        public static DialogButton[] buttons(Cyberdeck arm)
        {
            List<DialogButton> buttons = new List<DialogButton>();

            buttons.Add(new DialogButton($"<b><size=25>Synapse Burnout</b>", true, new UnityAction[1]
            {
                () => arm.type = CyberdeckMode.SynapseBurnout
            }));

            buttons.Add(new DialogButton($"<b><size=25>Cyberware Malfunction</b>", true, new UnityAction[1]
            {
                () => arm.type = CyberdeckMode.CyberwareMalfunction
            }));

            buttons.Add(new DialogButton($"<b><size=25>Suicide</b>", true, new UnityAction[1]
            {
                () => arm.type = CyberdeckMode.Suicide
            }));

            buttons.Add(new DialogButton($"<b><size=25>Blackwall Gateway</b>", true, new UnityAction[1]
            {
                () => arm.type = CyberdeckMode.blackwall
            }));

            return buttons.ToArray();
        }

        public override void DisablePower()
        {
            base.DisablePower();
            Destroy(Cursor);
            foreach (var user in use)
            {
                user.enabled = true;
            }
            Selecting = false;
        }

        public void OnDestroy()
        {
            var Limb = GetComponent<LimbBehaviour>();
            Destroy(Cursor);
            foreach (var user in use)
            {
                user.enabled = true;
            }
            Selecting = false;
        }

        public void Update()
        {
            if (Cursor != null && Selecting)
            {
                Cursor.transform.position = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 0);
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Collider2D hitCollider = Physics2D.OverlapPoint(mousePos);

                Collider2D[] hitColliders = Physics2D.OverlapCircleAll(mousePos, 1.5f);

                if (Input.GetKeyDown(KeyCode.Mouse0))
                {
                    if (type == CyberdeckMode.blackwall)
                    {
                        ModAPI.CreateParticleEffect("Disintegration", mousePos);

                        foreach (var hit in hitColliders)
                        {
                            if (hit.TryGetComponent<DamagableMachineryBehaviour>(out var ds))
                            {
                                ModAPI.CreateParticleEffect("BigZap", hit.transform.position);
                                ds.ForceBreak();
                            }

                            if (hit.TryGetComponent<LimbBehaviour>(out var limb))
                            {
                                if (limb.Person != GetComponent<LimbBehaviour>().Person)
                                {
                                    ModAPI.CreateParticleEffect("BloodExplosion", hit.transform.position);
                                    limb.Health = 0;
                                    limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("ACID"), 0.3f);
                                    limb.PhysicalBehaviour.charge += 5;
                                }
                            }
                        }

                        Destroy(Cursor);
                        Selecting = false;
                    }

                    if (hitCollider != null)
                    {
                        if (hitCollider.GetComponent<LimbBehaviour>())
                        {
                            if (type == CyberdeckMode.SynapseBurnout)
                            {
                                StartCoroutine(SynapseBurnout(hitCollider.GetComponent<LimbBehaviour>()));
                            }

                            if (type == CyberdeckMode.Suicide)
                            {
                                StartCoroutine(Suicide(hitCollider.GetComponent<LimbBehaviour>().Person));
                            }
                        }
                        
                        if (type == CyberdeckMode.CyberwareMalfunction)
                        {
                            bool hasuse = false;
                            foreach (var component in hitCollider.transform.root.GetComponentsInChildren<MonoBehaviour>())
                            {
                                var componentusable = component as IUse;
                                if (componentusable != null)
                                {
                                    hasuse = true;
                                }
                            }

                            if(hasuse)
                                StartCoroutine(CyberwareMalfunction(hitCollider.transform.root.gameObject, hitCollider.gameObject));
                        }
                    }
                    Destroy(Cursor);
                    Selecting = false;
                }
            }
        }

        public IEnumerator SynapseBurnout(LimbBehaviour limb)
        {
            if (limb != null)
            {
                limb.PhysicalBehaviour.charge += 5;
                limb.Person.Consciousness = 0;
                limb.Health -= 25;
                ModAPI.CreateParticleEffect("BigZap", limb.transform.position);
            }

            yield return null;
        }

        public IEnumerator CyberwareMalfunction(GameObject RootObject, GameObject UseObject)
        {
            ModAPI.CreateParticleEffect("BrokenElectronicsSpark", UseObject.transform.position);

            foreach (var user in RootObject.GetComponentsInChildren<MonoBehaviour>())
            {
                var useruse = user as IUse;
                if (useruse != null)
                {
                    if (user.enabled)
                    {
                        use.Add(user);

                        user.enabled = false;
                    }
                }
            }

            yield return new WaitForSeconds(5);

            ModAPI.CreateParticleEffect("Flash", UseObject.transform.position);

            foreach (var user in RootObject.GetComponentsInChildren<MonoBehaviour>())
            {
                var useruse = user as IUse;
                if (useruse != null)
                {
                    if(use.Contains(user))
                        use.Remove(user);

                    user.enabled = true;
                }
            }

            yield return null;
        }

        public IEnumerator Suicide(PersonBehaviour person)
        {
            var gun = Instantiate(ModAPI.FindSpawnable("Handcannon").Prefab);
            gun.transform.parent = person.Limbs[0].transform;
            gun.transform.localPosition = new Vector3(-0.8f, 0);
            if (person.transform.localScale.x < 0)
                gun.transform.localScale = new Vector3(1, 1, 1);
            gun.transform.localRotation = Quaternion.identity;
            gun.transform.parent = null;
            gun.AddComponent<FixedJoint2D>().connectedBody = person.Limbs[0].GetComponent<Rigidbody2D>();

            ModAPI.CreateParticleEffect("Disintegration", gun.transform.position);

            yield return new WaitForSeconds(2f);

            gun.GetComponent<FirearmBehaviour>().Use(new ActivationPropagation());

            yield return new WaitForSeconds(0.01f);

            ModAPI.CreateParticleEffect("BloodExplosion", person.Limbs[0].transform.position);
            person.Limbs[0].Crush();
            person.Limbs[0].Health = 0;
            person.Braindead = true;
            person.Limbs[0].gameObject.SetActive(false);

            yield return new WaitForSeconds(1);
            ModAPI.CreateParticleEffect("Disintegration", gun.transform.position);
            Destroy(gun);
        }

        public IEnumerator PointerAnim(GameObject pointer)
        {
            pointer.GetComponent<SpriteRenderer>().sprite = pointerSprites[UnityEngine.Random.Range(0, pointerSprites.Length)];
            while (pointer != null)
            {
                yield return new WaitForSeconds(0.05f);
                int randomNum = UnityEngine.Random.Range(0, pointerSprites.Length);
                pointer.GetComponent<SpriteRenderer>().sprite = pointerSprites[randomNum];
            }

            yield return null;
        }

        public IEnumerator CircleAnim(GameObject pointer)
        {
            pointer.GetComponent<SpriteRenderer>().sprite = circleSprites[UnityEngine.Random.Range(0, circleSprites.Length)];
            while (pointer != null)
            {
                yield return new WaitForSeconds(0.05f);
                int randomNum = UnityEngine.Random.Range(0, circleSprites.Length);
                pointer.GetComponent<SpriteRenderer>().sprite = circleSprites[randomNum];
            }

            yield return null;
        }

    }

    public enum ArmType
    {
        normal,
        thermal,
        toxic,
        electrifying
    }

    public class GorillaArmGiver : MonoBehaviour
    {
        public Sprite Icon;

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb) && col.collider.name.Contains("LowerArm"))
            {
                if (!limb.GetComponent<GorillaArm>())
                {
                    GorillaArm.SetPower(limb.Person, limb, Icon);
                    limb.GetComponent<GorillaArm>().EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class GorillaArm : Power
    {
        ArmType type;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<GorillaArm>();
            power.Name = "Gorilla Arm";
            power.icon = icon;
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }

            Limb.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => !ColorpickerDialogBehaviour.IsOpen, "SetGorillaArmType", "Set Gorilla Arm Type", "Set Gorilla Arm Type", delegate
            {
                DialogBox dialogBox = DialogBoxManager.Dialog("<b>Arm Types</b>", buttons(power));
            }));
            return power;
        }

        public static DialogButton[] buttons(GorillaArm arm)
        {
            List<DialogButton> buttons = new List<DialogButton>();

            buttons.Add(new DialogButton($"<b><size=25>Normal</b>", true, new UnityAction[1]
            {
                () => arm.type = ArmType.normal
            }));

            buttons.Add(new DialogButton($"<b><size=25>Thermal</b>", true, new UnityAction[1]
            {
                () => arm.type = ArmType.thermal
            }));

            buttons.Add(new DialogButton($"<b><size=25>Toxic</b>", true, new UnityAction[1]
            {
                () => arm.type = ArmType.toxic
            }));

            buttons.Add(new DialogButton($"<b><size=25>Electrifying</b>", true, new UnityAction[1]
            {
                () => arm.type = ArmType.electrifying
            }));

            return buttons.ToArray();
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

            GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(GetComponent<SpriteRenderer>().sprite, Mod.GorillaArm, GetComponent<SpriteRenderer>().material, true, false);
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

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (!enabled)
                return;

            Vector2 relativeVelocity = collision.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * 3;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 6)
            {
                Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - collision.rigidbody.position).normalized;

                float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                if (dotProduct > 0)
                {
                    if(GameObject.FindObjectOfType<SlowMotionController>().isSlowMotionActive == false)
                        collision.gameObject.GetComponent<Rigidbody2D>().velocity = -relativeVelocity.normalized * impactStrength;

                    CameraShakeBehaviour.main.Shake(2, base.transform.position);

                    if (type == ArmType.thermal)
                    {
                        if (collision.gameObject.GetComponent<PhysicalBehaviour>())
                        {
                            collision.gameObject.GetComponent<PhysicalBehaviour>().Temperature += 50;
                            collision.gameObject.GetComponent<PhysicalBehaviour>().BurnIntensity += 100;
                            ModAPI.CreateParticleEffect("BlasterImpact", collision.contacts[0].point);
                        }
                    }
                    else if (type == ArmType.toxic)
                    {
                        if (collision.gameObject.GetComponent<CirculationBehaviour>())
                        {
                            collision.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("ACID"), 5);
                            var splat = ModAPI.CreateParticleEffect("BloodExplosion", collision.transform.position);
                            foreach (ParticleSystem sys in splat.GetComponentsInChildren<ParticleSystem>())
                            {
                                sys.startColor = Color.green;
                            }
                        }
                    }
                    else if (type == ArmType.electrifying)
                    {
                        if (collision.gameObject.GetComponent<PhysicalBehaviour>())
                        {
                            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                            {
                                limb.PhysicalBehaviour.ForceNoCharge = false;
                            }
                            StartCoroutine(WaitAndEnableElectrifiability());
                            collision.gameObject.GetComponent<PhysicalBehaviour>().charge += 5;
                            ModAPI.CreateParticleEffect("HugeZap", collision.contacts[0].point);
                        }
                    }
                }

            }
        }
    }

    public class MantisBladeGiver : MonoBehaviour
    {
        public Sprite Icon;

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb) && col.collider.name.Contains("LowerArm"))
            {
                if (!limb.GetComponent<MantisBlade>())
                {
                    MantisBlade.SetPower(limb.Person, limb, Icon);
                    limb.GetComponent<MantisBlade>().EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class MantisBlade : Power, Messages.IUse
    {
        ArmType type;
        public Collider2D triggerCol;
        public bool Slices = true;

        bool OnCooldown;
        FixedJoint2D joint;
        public List<Transform> stabPoints = new List<Transform>();

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<MantisBlade>();
            power.Name = "Mantis Blade";
            power.icon = icon;
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }

            var col = Limb.gameObject.AddComponent<BoxCollider2D>();
            power.triggerCol = col;
            col.isTrigger = true;
            col.offset = new Vector2(0.1861525f, -0.2605795f);
            col.size = new Vector2(0.07716209f, 0.6197556f);

            var stabber1 = new GameObject("StabPoint1");

            stabber1.transform.parent = Limb.transform;
            stabber1.transform.localPosition = new Vector2(0.175f, -0.549f);

            var stabber2 = new GameObject("StabPoint2");

            stabber2.transform.parent = Limb.transform;
            stabber2.transform.localPosition = new Vector2(0.204f, -0.359f);

            var stabber3 = new GameObject("StabPoint3");

            stabber3.transform.parent = Limb.transform;
            stabber3.transform.localPosition = new Vector2(0.22f, -0.171f);

            var stabber4 = new GameObject("StabPoint4");

            stabber4.transform.parent = Limb.transform;
            stabber4.transform.localPosition = new Vector2(0.217f, -0.017f);

            power.stabPoints.Add(stabber1.transform);
            power.stabPoints.Add(stabber2.transform);
            power.stabPoints.Add(stabber3.transform);
            power.stabPoints.Add(stabber4.transform);

            Limb.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => !ColorpickerDialogBehaviour.IsOpen, "SetMantisBladeType", "Set Mantis Blade Type", "Set Mantis Blade Type", delegate
            {
                DialogBox dialogBox = DialogBoxManager.Dialog("<b>Blade Types</b>", buttons(power));
            }));

            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (!Enabled)
                return;
            StartCoroutine(PlaySound(Mod.Shing));
            if (Slices)
            {
                triggerCol.enabled = false;
                GetComponent<SpriteRenderer>().sprite = GetComponent<OGSprite>().OGsprite;
                GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(GetComponent<SpriteRenderer>().sprite, GetComponent<OGSprite>().OGsprite, GetComponent<SpriteRenderer>().material, false, true);

                Slices = false;
            }
            else
            {

                triggerCol.enabled = true;

                GetComponent<SpriteRenderer>().sprite = GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(GetComponent<SpriteRenderer>().sprite, Mod.MantisBlade, GetComponent<SpriteRenderer>().material, false, true);

                Slices = true;
            }
        }

        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.gameObject.GetComponent<LimbBehaviour>() && !OnCooldown && Slices)
            {
                if (GetComponent<LimbBehaviour>().Person != col.GetComponent<LimbBehaviour>().Person)
                {
                    
                    col.GetComponent<LimbBehaviour>().Damage(20);
                    if (type == ArmType.normal)
                    {
                        ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    }
                    else if (type == ArmType.thermal)
                    {
                        if (col.gameObject.GetComponent<PhysicalBehaviour>())
                        {
                            col.gameObject.GetComponent<PhysicalBehaviour>().Temperature += 50;
                            col.gameObject.GetComponent<PhysicalBehaviour>().BurnIntensity += 100;
                            ModAPI.CreateParticleEffect("BlasterImpact", col.transform.position);
                        }
                    }
                    else if (type == ArmType.toxic)
                    {
                        if (col.gameObject.GetComponent<CirculationBehaviour>())
                        {
                            col.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("ACID"), 5);
                            var splat = ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position);
                            foreach (ParticleSystem sys in splat.GetComponentsInChildren<ParticleSystem>())
                            {
                                sys.startColor = Color.green;
                            }
                        }
                    }
                    else if (type == ArmType.electrifying)
                    {
                        if (col.gameObject.GetComponent<PhysicalBehaviour>())
                        {
                            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                            {
                                limb.PhysicalBehaviour.ForceNoCharge = false;
                            }
                            StartCoroutine(WaitAndEnableElectrifiability());
                            col.gameObject.GetComponent<PhysicalBehaviour>().charge += 5;
                            ModAPI.CreateParticleEffect("HugeZap", col.transform.position);
                        }
                    }
                }

            }
        }

        void OnTriggerExit2D(Collider2D col)
        {
            if (col.gameObject.GetComponent<LimbBehaviour>() && !OnCooldown && Slices)
            {
                if (GetComponent<LimbBehaviour>().Person != col.GetComponent<LimbBehaviour>().Person)
                {
                    if (type == ArmType.normal)
                    {
                        ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    }
                    else if (type == ArmType.thermal)
                    {
                        if (col.gameObject.GetComponent<PhysicalBehaviour>())
                        {
                            col.gameObject.GetComponent<PhysicalBehaviour>().Temperature += 50;
                            col.gameObject.GetComponent<PhysicalBehaviour>().BurnIntensity += 100;
                            ModAPI.CreateParticleEffect("BlasterImpact", col.transform.position);
                        }
                    }
                    else if (type == ArmType.toxic)
                    {
                        if (col.gameObject.GetComponent<CirculationBehaviour>())
                        {
                            col.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("ACID"), 5);
                            var splat = ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position);
                            foreach (ParticleSystem sys in splat.GetComponentsInChildren<ParticleSystem>())
                            {
                                sys.startColor = Color.green;
                            }
                        }
                    }
                    else if (type == ArmType.electrifying)
                    {
                        if (col.gameObject.GetComponent<PhysicalBehaviour>())
                        {
                            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                            {
                                limb.PhysicalBehaviour.ForceNoCharge = false;
                            }
                            StartCoroutine(WaitAndEnableElectrifiability());
                            col.gameObject.GetComponent<PhysicalBehaviour>().charge += 5;
                            ModAPI.CreateParticleEffect("HugeZap", col.transform.position);
                        }
                    }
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

        public static DialogButton[] buttons(MantisBlade arm)
        {
            List<DialogButton> buttons = new List<DialogButton>
            {
                new DialogButton($"<b><size=25>Normal</b>", true, new UnityAction[1]
            {
                () => arm.type = ArmType.normal
            }),
                new DialogButton($"<b><size=25>Thermal</b>", true, new UnityAction[1]
            {
                () => arm.type = ArmType.thermal
            }),
                new DialogButton($"<b><size=25>Toxic</b>", true, new UnityAction[1]
            {
                () => arm.type = ArmType.toxic
            }),
                new DialogButton($"<b><size=25>Electrifying</b>", true, new UnityAction[1]
            {
                () => arm.type = ArmType.electrifying
            })
            };

            return buttons.ToArray();
        }

        IEnumerator WaitAndEnableElectrifiability()
        {
            yield return new WaitForSeconds(2);

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                limb.PhysicalBehaviour.ForceNoCharge = false;
            }
        }

        public override void DisablePower()
        {
            triggerCol.enabled = false;

            Slices = false;

            var Limb = GetComponent<LimbBehaviour>();
            Limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Limb.GetComponent<SpriteRenderer>().sprite, GetComponent<OGSprite>().OGsprite, Limb.GetComponent<SpriteRenderer>().material, false, true);
            base.DisablePower();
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

            GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(GetComponent<SpriteRenderer>().sprite, Mod.MantisBlade, GetComponent<SpriteRenderer>().material, false, true);
        }

        public void OnDestroy()
        {
            var Limb = GetComponent<LimbBehaviour>();
            
            triggerCol.enabled = false;

            Limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Limb.GetComponent<SpriteRenderer>().sprite, GetComponent<OGSprite>().OGsprite, Limb.GetComponent<SpriteRenderer>().material, false, true);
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

    }

    public class SandevistanGiver : MonoBehaviour
    {
        public Sprite Icon;

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb) && col.collider.name.Contains("UpperBody"))
            {
                if (!limb.GetComponent<Sandevistan>())
                {
                    Sandevistan.SetPower(limb.Person, limb, Icon);
                    limb.GetComponent<Sandevistan>().EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class Sandevistan : Power
    {
        public bool SpeedOn = false;
        public PersonBehaviour personBehaviour;

        public GameObject limbEffectPrefab;

        public float effectFadeDuration = 2f;

        private Vector3 lastRecordedPosition;

        Sprite OGHead;
        Sprite OGUpper;
        Sprite OGMiddle;
        Sprite OGLower;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<Sandevistan>();
            power.Name = "Sandevistan";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Body;
            power.personBehaviour = Person;

            TargetLimb.gameObject.AddComponent<UseEventTrigger>().Action = () =>
            {
                TargetLimb.gameObject.GetComponent<Sandevistan>().Activate();
            };

            foreach (var limb in Person.Limbs)
            {
                if (limb.name == "Head")
                {
                    power.OGHead = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, Mod.SandyHead, limb.GetComponent<SpriteRenderer>().material, false, false);
                }
                else if (limb.name == "UpperBody")
                {
                    power.OGUpper = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, Mod.SandyUpperBod, limb.GetComponent<SpriteRenderer>().material, false, false);
                }
                else if (limb.name == "MiddleBody")
                {
                    power.OGMiddle = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, Mod.SandyMiddleBod, limb.GetComponent<SpriteRenderer>().material, false, false);
                }
                else if (limb.name == "LowerBody")
                {
                    power.OGLower = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, Mod.SandyLowerBod, limb.GetComponent<SpriteRenderer>().material, false, false);
                }
            }

            return power;
        }

        public override void DisablePower()
        {
            if (SpeedOn == true)
            {
                Activate();
            }
            foreach (var limb in personBehaviour.Limbs)
            {
                if (limb.name == "Head")
                {
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, OGHead, limb.GetComponent<SpriteRenderer>().material, false, true);
                }
                else if (limb.name == "UpperBody")
                {
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, OGUpper, limb.GetComponent<SpriteRenderer>().material, false, true);
                }
                else if (limb.name == "MiddleBody")
                {
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, OGMiddle, limb.GetComponent<SpriteRenderer>().material, false, true);
                }
                else if (limb.name == "LowerBody")
                {
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, OGLower, limb.GetComponent<SpriteRenderer>().material, false, true);
                }
            }

            foreach (GameObject fader in faders)
            {
                Destroy(fader);
            }

            faders.Clear();

            base.DisablePower();
        }

        public void OnDestroy()
        {
            foreach (GameObject fader in faders)
            {
                Destroy(fader);
            }
            
            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (FindObjectOfType<SlowMotionController>().IgnoreLimbs.Contains(limb))
                {
                    FindObjectOfType<SlowMotionController>().IgnoreLimbs.Remove(limb);
                }
            }

            foreach (var limb in personBehaviour.Limbs)
            {
                if (limb.name == "Head")
                {
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, OGHead, limb.GetComponent<SpriteRenderer>().material, false, true);
                }
                else if (limb.name == "UpperBody")
                {
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, OGUpper, limb.GetComponent<SpriteRenderer>().material, false, true);
                }
                else if (limb.name == "MiddleBody")
                {
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, OGMiddle, limb.GetComponent<SpriteRenderer>().material, false, true);
                }
                else if (limb.name == "LowerBody")
                {
                    limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, OGLower, limb.GetComponent<SpriteRenderer>().material, false, true);
                }
            }
        }

        List<GameObject> faders = new List<GameObject>();

        public void Update()
        {
            if (SpeedOn == false)
                return;

            Vector3 currentPosition = personBehaviour.Limbs[2].transform.position;
            if (Vector3.Distance(currentPosition, lastRecordedPosition) > 0.7f)
            {
                lastRecordedPosition = currentPosition;

                foreach (var limb in personBehaviour.Limbs)
                {
                    CreateLimbEffect(limb.transform, limb.Person.transform, limb.GetComponent<SpriteRenderer>().sprite);
                }
            }
        }

        public void Activate()
        {
            if (Enabled == false)
            {
                return;
            }
            
            lastRecordedPosition = personBehaviour.Limbs[2].transform.position;

            var slow = FindObjectOfType<SlowMotionController>();
            SpeedOn = !SpeedOn;

            if (SpeedOn)
            {
                StartCoroutine(PlaySound(Mod.SandevistanClip));
            }else
            {
                StartCoroutine(PlaySound(Mod.SandevistanExitClip));
            }

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (!slow.IgnoreLimbs.Contains(limb) && SpeedOn)
                {
                    slow.IgnoreLimbs.Add(limb);
                }
                else if (slow.IgnoreLimbs.Contains(limb) && !SpeedOn)
                {
                    slow.IgnoreLimbs.Remove(limb);

                    limb.GetComponent<Rigidbody2D>().velocity *= slow.slowFactor;
                    limb.GetComponent<Rigidbody2D>().angularVelocity *= slow.slowFactor;
                }
            }
        }

        void CreateLimbEffect(Transform Object, Transform Person, Sprite sprite)
        {

            GameObject effect = new GameObject("LimbEffectThing");
            effect.transform.position = Object.position;
            effect.transform.rotation = Object.rotation;
            effect.transform.localScale = Person.localScale;
            faders.Add(effect);
            SpriteRenderer spriteRenderer = effect.AddComponent<SpriteRenderer>();

            Color shiftingColor = Color.HSVToRGB(Time.time % 1f, 1f, 1f);
            shiftingColor.a = 0.5f;
            spriteRenderer.color = shiftingColor;
            spriteRenderer.sprite = sprite;

            StartCoroutine(FadeAway(spriteRenderer));
        }

        public IEnumerator FadeAway(SpriteRenderer renderer)
        {
            yield return new WaitForSeconds(2);
            Color originalColor = renderer.color;
            float duration = 2;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                renderer.color = Color.Lerp(originalColor, new Color(originalColor.r, originalColor.g, originalColor.b, 0), elapsedTime / duration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            renderer.color = new Color(1, 1, 1, 0);
            faders.Remove(renderer.gameObject);
            Destroy(renderer.gameObject);
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX (UI Sound)";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

    }

    public class SlowMotionController : MonoBehaviour
    {
        public float slowFactor = 0.02f;
        public bool isSlowMotionActive = false;
        public bool FirstSlow = true;
        private Dictionary<ParticleSystem, float> originalParticleTimeScale = new Dictionary<ParticleSystem, float>();

        private Dictionary<LimbBehaviour, float> LimbStrength = new Dictionary<LimbBehaviour, float>();
        private Dictionary<LimbBehaviour, float> LimbHitMult = new Dictionary<LimbBehaviour, float>();
        private Dictionary<LimbBehaviour, float> LimbBreakThresh = new Dictionary<LimbBehaviour, float>();
        private Dictionary<LimbBehaviour, float> LimbForce = new Dictionary<LimbBehaviour, float>();

        private Dictionary<AudioSource, float> originalPitch = new Dictionary<AudioSource, float>();

        private Dictionary<Rigidbody2D, float> originalMass = new Dictionary<Rigidbody2D, float>();
        private Dictionary<Rigidbody2D, float> originalGravityScale = new Dictionary<Rigidbody2D, float>();
        public List<LimbBehaviour> IgnoreLimbs = new List<LimbBehaviour>();
        public List<Rigidbody2D> VelocityAddedAlready = new List<Rigidbody2D>();
        public List<Rigidbody2D> VelocityRemovedAlready = new List<Rigidbody2D>();

        public void OnDestroy()
        {
            RestoreNormalSpeed();
        }

        void Update()
        {
            if (IgnoreLimbs.Count == 0)
            {
                isSlowMotionActive = false;
            }
            else
            {
                isSlowMotionActive = true;
            }
        }

        void FixedUpdate()
        {
            if (isSlowMotionActive)
            {
                ApplySlowMotion();
            }
            else
            {
                RestoreNormalSpeed();
            }
        }
        private void ApplySlowMotion()
        {
            var rigidbodies = FindObjectsOfType<Rigidbody2D>();
            var particleSystems = FindObjectsOfType<ParticleSystem>();
            var audioSources = FindObjectsOfType<AudioSource>();

            VelocityAddedAlready = new List<Rigidbody2D>();
            FirstSlow = false;
            foreach (var aus in audioSources)
            {
                if (!originalPitch.ContainsKey(aus))
                {
                    originalPitch[aus] = aus.pitch;
                }

                if (!aus.gameObject.name.Contains("UI Sound"))
                    aus.pitch = slowFactor;
            }

            foreach (ParticleSystem ps in particleSystems)
            {
                if (!originalParticleTimeScale.ContainsKey(ps))
                {
                    originalParticleTimeScale[ps] = ps.main.simulationSpeed;
                }

                var main = ps.main;
                main.simulationSpeed = slowFactor;
            }

            foreach (var limbb in IgnoreLimbs)
            {
                var rb = limbb.GetComponent<Rigidbody2D>();
                if (!LimbStrength.ContainsKey(limbb))
                {
                    LimbStrength[limbb] = limbb.BaseStrength;
                }

                if (!LimbBreakThresh.ContainsKey(limbb))
                {
                    LimbBreakThresh[limbb] = limbb.BaseStrength;
                }

                if (!LimbHitMult.ContainsKey(limbb))
                {
                    LimbHitMult[limbb] = limbb.ImpactDamageMultiplier;
                }

                if (!LimbForce.ContainsKey(limbb))
                {
                    LimbForce[limbb] = limbb.FakeUprightForce;
                }

                if (!originalMass.ContainsKey(rb))
                {
                    originalMass[rb] = rb.mass;
                    originalGravityScale[rb] = rb.gravityScale;
                }
                limbb.Person.ActivePose.AnimationSpeedMultiplier = 1;
                limbb.BaseStrength = LimbStrength[limbb];
                limbb.BreakingThreshold = LimbBreakThresh[limbb];
                limbb.ImpactDamageMultiplier = LimbHitMult[limbb];
                limbb.FakeUprightForce = LimbForce[limbb];
                rb.mass = originalMass[rb];
                rb.gravityScale = originalGravityScale[rb];
            }

            foreach (var rb in rigidbodies)
            {
                if (rb.GetComponent<LimbBehaviour>())
                {
                    var limbb = rb.GetComponent<LimbBehaviour>();
                    if (!IgnoreLimbs.Contains(limbb) && rb.gameObject.layer == 9 && !limbb.Person.Limbs[0].GetComponent<SlowMotionController>())
                    {
                        limbb.Person.ActivePose.AnimationSpeedMultiplier = slowFactor;

                        if (!LimbStrength.ContainsKey(limbb))
                        {
                            LimbStrength[limbb] = limbb.BaseStrength;
                        }

                        if (!LimbBreakThresh.ContainsKey(limbb))
                        {
                            LimbBreakThresh[limbb] = limbb.BaseStrength;
                        }

                        if (!LimbHitMult.ContainsKey(limbb))
                        {
                            LimbHitMult[limbb] = limbb.ImpactDamageMultiplier;
                        }

                        if (!LimbForce.ContainsKey(limbb))
                        {
                            LimbForce[limbb] = limbb.FakeUprightForce;
                        }

                        if (limbb.BaseStrength != (LimbStrength[limbb] * slowFactor))
                        {
                            limbb.BaseStrength = (LimbStrength[limbb] * slowFactor);
                        }

                        if (limbb.FakeUprightForce != (LimbForce[limbb] * slowFactor))
                        {
                            limbb.FakeUprightForce = (LimbForce[limbb] * slowFactor);
                        }

                        if (limbb.BreakingThreshold != (LimbBreakThresh[limbb] * slowFactor))
                        {
                            limbb.BreakingThreshold = (LimbBreakThresh[limbb] * slowFactor);
                        }

                        if (limbb.ImpactDamageMultiplier != (LimbHitMult[limbb] / slowFactor))
                        {
                            limbb.ImpactDamageMultiplier = (LimbHitMult[limbb] / slowFactor);
                        }

                        if (!originalMass.ContainsKey(rb))
                        {
                            originalMass[rb] = rb.mass;
                            originalGravityScale[rb] = rb.gravityScale;
                        }

                        if (rb.mass != (originalMass[rb] / slowFactor))
                        {
                            rb.mass = (originalMass[rb] / slowFactor);
                        }

                        rb.gravityScale = originalGravityScale[rb] * slowFactor;

                        if (!VelocityRemovedAlready.Contains(rb))
                        {
                            rb.velocity *= slowFactor;
                            rb.angularVelocity *= slowFactor;
                            VelocityRemovedAlready.Add(rb);
                        }
                    }
                }
                else
                {

                    if (!originalMass.ContainsKey(rb))
                    {
                        originalMass[rb] = rb.mass;
                        originalGravityScale[rb] = rb.gravityScale;
                    }

                    if (rb.mass != (originalMass[rb] / slowFactor))
                    {
                        rb.mass = (originalMass[rb] / slowFactor);
                    }

                    rb.gravityScale = originalGravityScale[rb] * slowFactor;

                    if (!VelocityRemovedAlready.Contains(rb))
                    {
                        rb.velocity *= slowFactor;
                        rb.angularVelocity *= slowFactor;
                        VelocityRemovedAlready.Add(rb);
                    }
                }

            }
        }

        private void RestoreNormalSpeed()
        {
            var rigidbodies = FindObjectsOfType<Rigidbody2D>();
            var particleSystems = FindObjectsOfType<ParticleSystem>();
            var audioSources = FindObjectsOfType<AudioSource>();
            VelocityRemovedAlready = new List<Rigidbody2D>();

            if (FirstSlow)
            {
                return;
            }

            foreach (Rigidbody2D rb in rigidbodies)
            {
                if (rb.GetComponent<PhysicalBehaviour>())
                {
                    if (rb.TryGetComponent<LimbBehaviour>(out var limbb))
                    {
                        if (!limbb.Person.Limbs[0].GetComponent<SlowMotionController>())
                        {
                            if (!IgnoreLimbs.Contains(limbb))
                            {
                                if (!LimbStrength.ContainsKey(limbb))
                                {
                                    LimbStrength[limbb] = limbb.BaseStrength;
                                }

                                if (!LimbBreakThresh.ContainsKey(limbb))
                                {
                                    LimbBreakThresh[limbb] = limbb.BaseStrength;
                                }

                                if (!LimbHitMult.ContainsKey(limbb))
                                {
                                    LimbHitMult[limbb] = limbb.ImpactDamageMultiplier;
                                }

                                if (!LimbForce.ContainsKey(limbb))
                                {
                                    LimbForce[limbb] = limbb.FakeUprightForce;
                                }

                                if (!originalMass.ContainsKey(rb))
                                {
                                    originalMass[rb] = rb.mass;
                                    originalGravityScale[rb] = rb.gravityScale;
                                }
                                limbb.Person.ActivePose.AnimationSpeedMultiplier = 1;
                                limbb.BaseStrength = LimbStrength[limbb];
                                limbb.BreakingThreshold = LimbBreakThresh[limbb];
                                limbb.ImpactDamageMultiplier = LimbHitMult[limbb];
                                limbb.FakeUprightForce = LimbForce[limbb];
                                rb.mass = originalMass[rb];
                                rb.gravityScale = originalGravityScale[rb];
                                if (!VelocityAddedAlready.Contains(rb))
                                {
                                    rb.velocity /= slowFactor;
                                    rb.angularVelocity /= slowFactor;
                                    VelocityAddedAlready.Add(rb);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (!originalMass.ContainsKey(rb))
                        {
                            originalMass[rb] = rb.mass;
                            originalGravityScale[rb] = rb.gravityScale;
                        }

                        rb.mass = originalMass[rb];
                        rb.gravityScale = originalGravityScale[rb];
                        if (!VelocityAddedAlready.Contains(rb))
                        {
                            rb.velocity /= slowFactor;
                            rb.angularVelocity /= slowFactor;
                            VelocityAddedAlready.Add(rb);
                        }
                    }
                }
            }
            foreach (AudioSource aus in GameObject.FindObjectsOfType<AudioSource>())
            {
                aus.pitch = 1;
            }
            foreach (ParticleSystem ps in particleSystems)
            {
                if (!originalParticleTimeScale.ContainsKey(ps))
                {
                    originalParticleTimeScale[ps] = ps.main.simulationSpeed;
                }
                var main = ps.main;
                main.simulationSpeed = originalParticleTimeScale[ps];
            }
        }
    }

    public class ProjectileLaunchSystemGiver : MonoBehaviour
    {
        public Sprite Icon;

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb) && col.collider.name.Contains("LowerArm"))
            {
                if (!limb.GetComponent<ProjectileLaunchSystem>())
                {
                    ProjectileLaunchSystem.SetPower(limb.Person, limb, Icon);
                    limb.GetComponent<ProjectileLaunchSystem>().EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class FirearmArmGiver : MonoBehaviour
    {
        public Sprite Icon;

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<LimbBehaviour>(out var limb) && col.collider.name.Contains("LowerArm"))
            {
                if (!limb.GetComponent<FirearmArm>())
                {
                    FirearmArm.SetPower(limb.Person, limb, Icon);
                    limb.GetComponent<FirearmArm>().EnablePower();
                    Destroy(gameObject);
                }
            }
        }
    }

    public class ProjectileLaunchSystem : Power
    {
        LimbBehaviour limb;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<ProjectileLaunchSystem>();
            power.Name = "Projectile Launch System";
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
            base.DisablePower();

            if (limb.TryGetComponent<FirearmBehaviour>(out var firarm))
            {
                Destroy(firarm);
            }
            else if (limb.TryGetComponent<MachineGunBehaviour>(out var firarm2))
            {
                Destroy(firarm2);
            }
            else if (limb.TryGetComponent<ProjectileLauncherBehaviour>(out var firarm3))
            {
                Destroy(firarm3);
            }
            else if (limb.TryGetComponent<BlasterBehaviour>(out var firarm4))
            {
                Destroy(firarm4);
            }
            else if (limb.TryGetComponent<RocketLauncherBehaviour>(out var firarm5))
            {
                Destroy(firarm5);
            }
        }
        public float MaxChargeTime = 2;
        public float CurrentChargeProgress;
        Sprite OgSprite;
        Sprite OverLay = Mod.ProjectileLaunchSprite;

        public void Update()
        {
            if (Enabled == false)
                return;

            if (limb.PhysicalBehaviour.StartedBeingUsedContinuously())
            {
                OgSprite = limb.GetComponent<SpriteRenderer>().sprite;
                limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(OgSprite, OverLay, limb.GetComponent<SpriteRenderer>().material, false, true);
            }

            if (limb.PhysicalBehaviour.IsBeingUsedContinuously())
            {
                CurrentChargeProgress += Time.deltaTime / MaxChargeTime;
                if (CurrentChargeProgress >= 0.9999f && CurrentChargeProgress < 1.1f)
                {
                    var gun = limb.GetComponent<RocketLauncherBehaviour>();
                    gun.AudioSource.PlayOneShot(Mod.ProjectileLaunchReady);
                }
            }

            if (limb.PhysicalBehaviour.StoppedBeingUsedContinuously() && CurrentChargeProgress >= 0.9999f)
            {
                var gun = limb.GetComponent<RocketLauncherBehaviour>();
                if (gun.LaunchingSounds != null && gun.LaunchingSounds.Length != 0)
                {
                    gun.AudioSource.PlayOneShot(gun.LaunchingSounds.PickRandom());
                }
                else
                {
                    gun.AudioSource.PlayOneShot(gun.AudioSource.clip);
                }

                CameraShakeBehaviour.main.Shake(gun.ScreenShakeIntensity, gun.BarrelPosition);
                Instantiate(gun.Projectile, gun.BarrelPosition, Quaternion.identity).transform.right = gun.BarrelDirection;
                CurrentChargeProgress = 0f;
                limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, OgSprite, limb.GetComponent<SpriteRenderer>().material, false, true);
            }else if (limb.PhysicalBehaviour.StoppedBeingUsedContinuously() && CurrentChargeProgress < 0.9999f)
            {
                CurrentChargeProgress = 0f;
                limb.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, OgSprite, limb.GetComponent<SpriteRenderer>().material, false, true);
            }
        }

        public override void EnablePower()
        {
            base.EnablePower();

            if (Enabled == false)
            {
                return;
            }

            var firearmArm = limb.gameObject.AddComponent<RocketLauncherBehaviour>();
            firearmArm.barrelPosition = new Vector2(0.1f, -0.2f);
            firearmArm.barrelDirection = Vector2.down;
            firearmArm.Projectile = ModAPI.FindSpawnable("Bazooka").Prefab.GetComponent<RocketLauncherBehaviour>().Projectile;
            firearmArm.ScreenShakeIntensity = ModAPI.FindSpawnable("Bazooka").Prefab.GetComponent<RocketLauncherBehaviour>().ScreenShakeIntensity;
            firearmArm.LaunchingSounds = ModAPI.FindSpawnable("Bazooka").Prefab.GetComponent<RocketLauncherBehaviour>().LaunchingSounds;
            firearmArm.AudioSource = limb.gameObject.AddComponent<AudioSource>();
            firearmArm.AudioSource.spatialBlend = 1;
            firearmArm.enabled = false;
        }

    }

    public class FirearmArm : Power
    {
        LimbBehaviour limb;
        public string FireArmType;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon, string FiringType = "Light Machine Gun")
        {
            var power = Limb.gameObject.AddComponent<FirearmArm>();
            power.Name = "Firearm-Arm";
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
            power.FireArmType = FiringType;
            Limb.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => !ColorpickerDialogBehaviour.IsOpen, "setFirearmType", "Set Firearm Type", "Set Firearm Type", delegate
            {
                Utils.OpenTextInputDialog("Light Machine Gun", power, delegate (FirearmArm obj, string c)
                {
                    if (ModAPI.FindSpawnable(c) == null)
                    {
                        DialogBox dialog = (DialogBox)null;
                        dialog = DialogBoxManager.Notification($"<color=\"red\">This item either doesn't exist or it does not have a FirearmBehaviour attached to it!");
                        return;
                    }
                    if (ModAPI.FindSpawnable(c).Prefab.GetComponent<FirearmBehaviour>() || ModAPI.FindSpawnable(c).Prefab.GetComponent<MachineGunBehaviour>() || ModAPI.FindSpawnable(c).Prefab.GetComponent<ProjectileLauncherBehaviour>() || ModAPI.FindSpawnable(c).Prefab.GetComponent<BlasterBehaviour>() || ModAPI.FindSpawnable(c).Prefab.GetComponent<RocketLauncherBehaviour>())
                    {
                        obj.FireArmType = c;
                        power.DisablePower();
                        power.EnablePower();
                    }else
                    {
                        DialogBox dialog = (DialogBox)null;
                        dialog = DialogBoxManager.Notification($"<color=\"red\">This item either doesn't exist or it does not have a FirearmBehaviour attached to it!");
                    }
                    
                }, null, "Set Firearm Type");
            }));

            return power;
        }

        public override void DisablePower()
        {
            base.DisablePower();

            if (limb.TryGetComponent<FirearmBehaviour>(out var firarm))
            {
                Destroy(firarm);
            }else if (limb.TryGetComponent<MachineGunBehaviour>(out var firarm2))
            {
                Destroy(firarm2);
            }
            else if (limb.TryGetComponent<ProjectileLauncherBehaviour>(out var firarm3))
            {
                Destroy(firarm3);
            }
            else if (limb.TryGetComponent<BlasterBehaviour>(out var firarm4))
            {
                Destroy(firarm4);
            }
            else if (limb.TryGetComponent<RocketLauncherBehaviour>(out var firarm5))
            {
                Destroy(firarm5);
            }

            if (limb.TryGetComponent<AudioSourceTimeScaleBehaviour>(out var astsb))
            {
                Destroy(astsb);
            }
        }

        public override void EnablePower()
        {
            base.EnablePower();

            if (Enabled == false)
            {
                return;
            }

            if (ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<FirearmBehaviour>())
            {
                var firearmArm = limb.gameObject.AddComponent<FirearmBehaviour>();
                firearmArm.barrelPosition = new Vector2(0f, -0.2f);
                firearmArm.barrelDirection = Vector2.down;
                firearmArm.ShotSounds = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<FirearmBehaviour>().ShotSounds;
                firearmArm.DistantSound = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<FirearmBehaviour>().DistantSound;
                firearmArm.TriggerSound = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<FirearmBehaviour>().TriggerSound;
                firearmArm.Cartridge = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<FirearmBehaviour>().Cartridge;
                firearmArm.Automatic = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<FirearmBehaviour>().Automatic;
                firearmArm.AutomaticFireInterval = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<FirearmBehaviour>().AutomaticFireInterval;
                firearmArm.Phys = limb.PhysicalBehaviour;
                firearmArm.CasingSizeMultiplier = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<FirearmBehaviour>().CasingSizeMultiplier;
                firearmArm.LayersToHit = LayerMask.GetMask("Bounds", "Objects", "Debris");
                firearmArm.enabled = true;
            }else if (ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<MachineGunBehaviour>())
            {
                var firearmArm = limb.gameObject.AddComponent<MachineGunBehaviour>();
                firearmArm.barrelPosition = new Vector2(0f, -0.2f);
                firearmArm.barrelDirection = Vector2.down;
                firearmArm.Sounds = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<MachineGunBehaviour>().Sounds;
                firearmArm.DistantSound = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<MachineGunBehaviour>().DistantSound;
                firearmArm.Cartridge = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<MachineGunBehaviour>().Cartridge;
                firearmArm.Automatic = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<MachineGunBehaviour>().Automatic;
                firearmArm.FireRateMultiplier = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<MachineGunBehaviour>().FireRateMultiplier;
                firearmArm.Effect = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<MachineGunBehaviour>().Effect;
                firearmArm.ImpactEffect = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<MachineGunBehaviour>().ImpactEffect;
                firearmArm.RicochetEffect = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<MachineGunBehaviour>().RicochetEffect;
                firearmArm.ShockwaveIntensity = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<MachineGunBehaviour>().ShockwaveIntensity;
                firearmArm.AudioSource = limb.gameObject.AddComponent<AudioSource>();
                firearmArm.AudioSource.spatialBlend = 1;
                firearmArm.enabled = true;
            }
            else if (ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<ProjectileLauncherBehaviour>())
            {
                var firearmArm = limb.gameObject.AddComponent<ProjectileLauncherBehaviour>();
                firearmArm.barrelPosition = new Vector2(0, -0.2f);
                firearmArm.barrelDirection = Vector2.down;
                firearmArm.OnLaunchEvent.AddListener(() => { firearmArm.projectilePrefab.transform.rotation = Quaternion.Euler(0, 0, 90); });
                firearmArm.IsAutomatic = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<ProjectileLauncherBehaviour>().IsAutomatic;
                firearmArm.launchSound = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<ProjectileLauncherBehaviour>().launchSound;
                firearmArm.ScreenShake = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<ProjectileLauncherBehaviour>().ScreenShake;
                firearmArm.projectileLaunchStrength = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength;
                firearmArm.projectilePrefab = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab;
                firearmArm.muzzleFlashPrefab = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<ProjectileLauncherBehaviour>().muzzleFlashPrefab;
                firearmArm.LayerToPutProjectileOn = LayerMask.GetMask("Bounds", "Objects", "Debris");
                firearmArm.recoilMultiplier = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<ProjectileLauncherBehaviour>().recoilMultiplier;
                firearmArm.projectileAsset = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<ProjectileLauncherBehaviour>().projectileAsset;
                firearmArm.OnLaunchEvent = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<ProjectileLauncherBehaviour>().OnLaunchEvent;
                firearmArm.launchAudioSource = limb.gameObject.AddComponent<AudioSource>();
                firearmArm.launchAudioSource.spatialBlend = 1;
                firearmArm.enabled = true;
            }
            else if (ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<BlasterBehaviour>())
            {
                var firearmArm = limb.gameObject.AddComponent<BlasterBehaviour>();
                firearmArm.barrelPosition = new Vector2(0, -0.2f);
                firearmArm.barrelDirection = Vector2.down;
                firearmArm.Interval = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<BlasterBehaviour>().Interval;
                firearmArm.ScreenShakeMultiplier = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<BlasterBehaviour>().ScreenShakeMultiplier;
                firearmArm.Automatic = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<BlasterBehaviour>().Automatic;
                firearmArm.Bolt = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<BlasterBehaviour>().Bolt;
                firearmArm.Clips = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<BlasterBehaviour>().Clips;
                firearmArm.FlipMuzzleFlash = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<BlasterBehaviour>().FlipMuzzleFlash;
                firearmArm.Muzzleflash = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<BlasterBehaviour>().Muzzleflash;
                firearmArm.InaccuracyMultiplier = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<BlasterBehaviour>().InaccuracyMultiplier;
                firearmArm.blasterSoundSource = limb.gameObject.AddComponent<AudioSource>();
                firearmArm.blasterSoundSource.spatialBlend = 1;
                firearmArm.enabled = true;
            }
            else if (ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<RocketLauncherBehaviour>())
            {
                var firearmArm = limb.gameObject.AddComponent<RocketLauncherBehaviour>();
                firearmArm.barrelPosition = new Vector2(0, -0.2f);
                firearmArm.barrelDirection = Vector2.down;
                firearmArm.Projectile = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<RocketLauncherBehaviour>().Projectile;
                firearmArm.ScreenShakeIntensity = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<RocketLauncherBehaviour>().ScreenShakeIntensity;
                firearmArm.LaunchingSounds = ModAPI.FindSpawnable(FireArmType).Prefab.GetComponent<RocketLauncherBehaviour>().LaunchingSounds;
                firearmArm.AudioSource = limb.gameObject.AddComponent<AudioSource>();
                firearmArm.AudioSource.spatialBlend = 1;
                firearmArm.enabled = true;
            }

            if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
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

        public IEnumerator Pausething()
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

        public void LateUpdate()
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
                limb.BreakingThreshold = Mathf.Infinity;
                if (limb.HasJoint)
                {
                    limb.Joint.breakForce = Mathf.Infinity;
                }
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
            if (targetLimb != TargettedLimb.Internal)
            {
                foreach (Power power in GetComponents<Power>())
                {
                    if (power != this)
                    {
                        power.DisablePower();
                    }
                }
            }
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
                limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Internal Implant Menu", "Internal Implant Menu", "Internal Implant Menu", () =>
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
            textt.text = "Set Implant";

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
            Selnametext.text = "<align=center>Select an implant</align>";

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

            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Implant Menu", "Implant Menu", "Implant Menu", () =>
            {
                UpdateUI();
                ui.SetActive(true);
                UpdateUI();
            }));

            UpdateUI();
        }

        public void UpdateUI()
        {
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

                Buttons[i].GetComponent<Image>().enabled = true;
                Buttons[i].GetComponent<Button>().enabled = true;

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
            textt.text = "Set Implant";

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
            Selnametext.text = "<align=center>Select an implant</align>";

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
                AddButton(" No Implant", Mod.NoPowerSprite, NoPower.SetPower(gameObject.GetComponent<LimbBehaviour>().Person, gameObject.GetComponent<LimbBehaviour>()));
        }

        public void AddButton(string name, Sprite sprite, Power power)
        {
            if (ui != null)
            {
                GameObject canvas = GameObject.Find("Canvas");
                GameObject button = new GameObject(name);
                Image buttonImage = button.AddComponent<Image>();
                buttonImage.sprite = sprite;
                buttonImage.enabled = true;
                RectTransform buttonTransform = button.GetComponent<RectTransform>();

                Button uiButton = button.AddComponent<Button>();
                uiButton.enabled = true;
                uiButton.onClick.AddListener(() =>
                {
                    CurrentPower = power;
                    Selnametext.text = "<align=center>" + name + "</align>";
                });

                Buttons.Add(button);
                buttonCount++;
                UpdateUI();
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
