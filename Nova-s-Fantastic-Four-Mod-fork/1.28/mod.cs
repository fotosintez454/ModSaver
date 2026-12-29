using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Mod.Mod;
using static Mod.SurfBoard;

#pragma warning disable CS0618


namespace Mod
{
    public class Mod : MonoBehaviour
    {

        public static Texture2D DamageTexture = ModAPI.LoadSprite("Art/TempForScripts/DamageTexture.png").texture;

        public static AudioClip ElectricLoop = ModAPI.LoadSound("Sounds/Electricity.wav");

        public static Sprite NoPowerSprite = ModAPI.LoadSprite("Art/UI/Icons/None.png");
        public static Sprite streng = ModAPI.LoadSprite("Art/UI/Icons/Strength.png");
        public static Sprite hea = ModAPI.LoadSprite("Art/UI/Icons/Heal.png");
        public static string CategoryName = "Nova's Fantastic Four Mod";

        public static Sprite Background = ModAPI.LoadSprite("Art/UI/background.png");
        public static Sprite PBackground = ModAPI.LoadSprite("Art/UI/pbackground.png");
        public static Sprite closeSpriteButton = ModAPI.LoadSprite("Art/UI/x.png");
        public static Sprite buttonSprite = ModAPI.LoadSprite("Art/UI/button.png");
        public static Sprite ToggledSprite = ModAPI.LoadSprite("Art/UI/off.png");

        public static Sprite Pointer = ModAPI.LoadSprite("Art/Objects/Point.png");
        public static Sprite ForcefieldSprite = ModAPI.LoadSprite("Art/Objects/Forcefield.png");
        public static Sprite DoomForcefieldSprite = ModAPI.LoadSprite("Art/Objects/Forcefield2.png");

        public static AudioClip Charge = ModAPI.LoadSound("Sounds/Charge.wav");
        public static AudioClip Laser = ModAPI.LoadSound("Sounds/LaserLoop.wav");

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

            ModAPI.RegisterCategory(CategoryName, "the fantastic four!!", ModAPI.LoadSprite("icon.png"));

            ModAPIPlus.CreateHuman("Mr Fantastic", "\"I learned that the difference between living and dying is managing fear. Not being so afraid of losing the things you love that you hold them too tight.\"", "Mr Fantastic", "Mr Fantastic", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                StretchyManager.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Stretch.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.Limbs[0].GetComponent<StretchyManager>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Mr Fantastic.png"), ModAPIPlus.LimbSprites("Art/Skins/Mr Fantastic/"));
                menu.AddButton("Fant4stic Reed", ModAPI.LoadSprite("Art/Thumbnails/Fant4stic Reed.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Fant4stic Reed/"));
                menu.AddButton("Future Foundation Reed", ModAPI.LoadSprite("Art/Thumbnails/Future Foundation Reed.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Future Foundation Reed/"));
                menu.AddButton("Mr Fantastic Black Suit", ModAPI.LoadSprite("Art/Thumbnails/Mr Fantastic Black Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Mr Fantastic Black Suit/"));
                menu.AddButton("Reed First Steps", ModAPI.LoadSprite("Art/Thumbnails/Reed First Steps.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Reed First Steps/"));
                menu.AddButton("The Maker", ModAPI.LoadSprite("Art/Thumbnails/The Maker.png"), ModAPIPlus.LimbSprites("Art/AltSkins/The Maker/"));
            }, "2");

            ModAPIPlus.CreateHuman("The Thing", "\"It's Clobbering Time!\"", "The Thing", "The Thing", (Instance) =>
            {
                if (Instance.transform.localScale.x > 0)
                {
                    Instance.transform.localScale = new Vector3(1.25f, 1.25f, 1.25f);
                }else
                {
                    Instance.transform.localScale = new Vector3(-1.25f, 1.25f, 1.25f);
                }
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.9f);

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                foreach (var limb in person.Limbs)
                {
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Rock");
                    limb.PhysicalBehaviour.BulletPenetration = false;
                    if (limb.name.Contains("Head"))
                    {
                        limb.ImmuneToDamage = true;
                    }
                }

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/The Thing.png"), ModAPIPlus.LimbSprites("Art/Skins/The Thing/"));
                menu.AddButton("Ben Black Variant", ModAPI.LoadSprite("Art/Thumbnails/Ben Black Variant.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Ben Black Variant/"));
                menu.AddButton("Ben First Steps", ModAPI.LoadSprite("Art/Thumbnails/Ben First Steps.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Ben First Steps/"));
                menu.AddButton("Ben Trench Coat", ModAPI.LoadSprite("Art/Thumbnails/Ben Trench Coat.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Ben Trench Coat/"));
                menu.AddButton("Future Foundation Ben", ModAPI.LoadSprite("Art/Thumbnails/Future Foundation Ben.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Future Foundation Ben/"));
            }, "3");

            ModAPIPlus.CreateHuman("Johnny Storm", "\"FLAME ON!\"", "Johnny Storm", "Johnny Storm", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                FlameOn.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/FlameOn.png"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        FlameArm.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/FlameArm.png"));
                        limb.GetComponent<FlameArm>().EnablePower();
                    }

                    if (limb.name.Contains("Foot"))
                    {
                        FlameFly.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/FlameFly.png"));
                        limb.GetComponent<FlameFly>().EnablePower();
                    }
                }

                person.GetComponent<SpeedHealing>().EnablePower();
                person.Limbs[0].GetComponent<FlameOn>().EnablePower();

                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Johnny Storm.png"), ModAPIPlus.LimbSprites("Art/Skins/Johnny Storm/"));
                menu.AddButton("Fant4stic Johnny", ModAPI.LoadSprite("Art/Thumbnails/Fant4stic Johnny.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Fant4stic Johnny/"));
                menu.AddButton("Johnny Annihulus Arc", ModAPI.LoadSprite("Art/Thumbnails/Johnny Annihulus Arc.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Johnny Annihulus Arc/"));
                menu.AddButton("Johnny Storm Black Suit", ModAPI.LoadSprite("Art/Thumbnails/Johnny Storm Black Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Johnny Storm Black Suit/"));
                menu.AddButton("Johnny Storm First Steps", ModAPI.LoadSprite("Art/Thumbnails/Johnny Storm First Steps.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Johnny Storm First Steps/"));
            }, "4");

            ModAPIPlus.CreateHuman("Sue Storm", "\"After all these years, saving the world still hasn't gotten old.\"", "Sue Storm", "Sue Storm", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                Invisibility.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Invisibility.png"));
                Forcefield.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Forcefield.png"));

                person.GetComponent<SpeedHealing>().EnablePower();
                person.Limbs[0].GetComponent<Invisibility>().EnablePower();
                person.Limbs[1].GetComponent<Forcefield>().EnablePower();

                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Sue Storm.png"), ModAPIPlus.LimbSprites("Art/Skins/Sue Storm/"));
                menu.AddButton("Fant4stic Sue Storm", ModAPI.LoadSprite("Art/Thumbnails/Fant4stic Sue Storm.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Fant4stic Sue Storm/"));
                menu.AddButton("Future Foundation Sue", ModAPI.LoadSprite("Art/Thumbnails/Future Foundation Sue.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Future Foundation Sue/"));
                menu.AddButton("Invisible Woman Black Suit", ModAPI.LoadSprite("Art/Thumbnails/Invisible Woman Black Suit.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Invisible Woman Black Suit/"));
                menu.AddButton("Sue First Steps", ModAPI.LoadSprite("Art/Thumbnails/Sue First Steps.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Sue First Steps/"));
            }, "5");

            ModAPIPlus.CreateHuman("Mole Man", "\"Soon... all of mankind shall be sightless... unable to stop the Mole Man from conquering the entire planet!\"", "Mole Man", "Mole Man", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Mole Man.png"), ModAPIPlus.LimbSprites("Art/Skins/Mole Man/"));

                var capething = new GameObject("CapeThing");
                capething.transform.parent = person.Limbs[1].transform;
                capething.transform.localPosition = Vector3.zero;
                capething.transform.localRotation = Quaternion.identity;
                capething.transform.localScale = Vector3.one;
                capething.AddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mole Man/CapeThing.png");
                capething.GetComponent<SpriteRenderer>().sortingLayerID = person.Limbs[1].GetComponent<SpriteRenderer>().sortingLayerID;
                capething.GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[1].GetComponent<SpriteRenderer>().sortingOrder + 1;

                person.Limbs[1].gameObject.AddComponent<Cape>().capeTexture = ModAPI.LoadSprite("Art/Skins/Mole Man/Cape.png").texture;

                foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (Limbs.gameObject.name.Contains("ArmFront"))
                    {
                        Limbs.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    }
                }

            }, "1");

            ModAPIPlus.CreateHuman("Dr. Doom", "\"Nothing can save you, save for the enlightened rule of a single person who can make the hard choices. One who is above being bribed, being corrupted, who does not care about petty comforts that confound other men. Doom is above money. Doom is above desire. Doom is above all. And in his magnanimity, in his pity, in his greatness...Doom will save you.\"", "Dr. Doom", "Dr. Doom", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                DoomForcefield.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Forcefield.png"));
                Teleport.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Teleport.png"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        Telekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Telekinesis.png"));
                        limb.GetComponent<Telekinesis>().EnablePower();
                    }
                }

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[1].GetComponent<DoomForcefield>().EnablePower();
                person.Limbs[0].GetComponent<Teleport>().EnablePower();

                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Dr. Doom.png"), ModAPIPlus.LimbSprites("Art/Skins/Dr. Doom/"));

                var capething = new GameObject("CapeThing");
                capething.transform.parent = person.Limbs[1].transform;
                capething.transform.localPosition = Vector3.zero;
                capething.transform.localRotation = Quaternion.identity;
                capething.transform.localScale = Vector3.one;
                capething.AddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Dr. Doom/CapeThing.png");
                capething.GetComponent<SpriteRenderer>().sortingLayerID = person.Limbs[1].GetComponent<SpriteRenderer>().sortingLayerID;
                capething.GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[1].GetComponent<SpriteRenderer>().sortingOrder + 1;

                person.Limbs[1].gameObject.AddComponent<Cape>().capeTexture = ModAPI.LoadSprite("Art/Skins/Dr. Doom/Cape.png").texture;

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
            }, "1");

            ModAPIPlus.CreateHuman("God Emperor Doom", "\"Nothing can save you, save for the enlightened rule of a single person who can make the hard choices. One who is above being bribed, being corrupted, who does not care about petty comforts that confound other men. Doom is above money. Doom is above desire. Doom is above all. And in his magnanimity, in his pity, in his greatness...Doom will save you.\"", "God Emperor Doom", "God Emperor Doom", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"));
                DoomForcefield.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Forcefield.png"));
                Teleport.SetPower(person, person.Limbs[0], ModAPI.LoadSprite("Art/UI/Icons/Teleport.png"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {

                        CosmicBeam.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/CosmicBeam.png"));
                        Telekinesis.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Telekinesis.png"));
                        limb.GetComponent<CosmicBeam>().EnablePower();
                    }
                }

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[1].GetComponent<DoomForcefield>().EnablePower();
                person.Limbs[0].GetComponent<Teleport>().EnablePower();

                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/God Emperor Doom.png"), ModAPIPlus.LimbSprites("Art/Skins/God Emperor Doom/"));

                var capething = new GameObject("CapeThing");
                capething.transform.parent = person.Limbs[1].transform;
                capething.transform.localPosition = Vector3.zero;
                capething.transform.localRotation = Quaternion.identity;
                capething.transform.localScale = Vector3.one;
                capething.AddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/God Emperor Doom/CapeThing.png");
                capething.GetComponent<SpriteRenderer>().sortingLayerID = person.Limbs[1].GetComponent<SpriteRenderer>().sortingLayerID;
                capething.GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[1].GetComponent<SpriteRenderer>().sortingOrder + 1;

                person.Limbs[1].gameObject.AddComponent<Cape>().capeTexture = ModAPI.LoadSprite("Art/Skins/God Emperor Doom/Cape.png").texture;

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
            }, "1");

            ModAPIPlus.CreateHuman("Galactus", "\"In a time beyond time shall be born a new universe and into that universe there shall be one entity like no other -- a living organism who possesses the matchless power and raging appetite of a galaxy. But he shall be more than a galaxy. He shall be a galactic ravager...He shall be...Galactus!\"", "Galactus", "Galactus", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.9f);

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<Galactus>().CanStretch = true;
                person.Limbs[2].gameObject.AddComponent<ChargeBeam>().person = person;
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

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

                foreach (var limb in person.Limbs)
                {
                    if (limb.Joint != null)
                    {
                        limb.Joint.autoConfigureConnectedAnchor = false;
                    }
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Incredible");
                    limb.PhysicalBehaviour.BulletPenetration = false;
                    if (limb.name.Contains("Head"))
                    {
                        limb.ImmuneToDamage = true;
                    }
                }
            }, "1");

            ModAPIPlus.CreateHuman("Silver Surfer", "\"I am not a god. I have never created life... but I have lived. That is enough. So I will fight to preserve that same opportunity -- to love, to dream, to soar among the stars -- for all those yet to come. Many lives will be lost in the battle ahead -- but their efforts will ensure that some remain to remember their deeds. And, like the gods, they will truly live forever... even after they are gone.\"", "Silver Surfer", "Silver Surfer", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));
                SuperMass.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Strength.png"), 0.9f);

                person.GetComponent<SpeedHealing>().EnablePower();
                person.GetComponent<SuperMass>().EnablePower();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();

                foreach (var limb in person.Limbs)
                {
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Metal");
                    limb.PhysicalBehaviour.BulletPenetration = false; 
                    if(limb.name == "Head")
                        limb.ImmuneToDamage = true;
                    if (limb.name.Contains("LowerArm"))
                    {
                        CosmicBeam.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/CosmicBeam.png"));
                    }
                    limb.CirculationBehaviour.ImmuneToDamage = true;
                }
            }, "1");

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Nova's Fantastic Four Mod] Silver Surfer's Board",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "Floats around and stuff (can't ride the thing because anything we tried was super shitty so it kinda just floats around)",
                    CategoryOverride = ModAPI.FindCategory("Nova's Fantastic Four Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Board.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Board.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();

                        Instance.AddComponent<SurfBoard>();
                    }
                }
            );

        }
    }

    public class SurfBoard : MonoBehaviour
    {
        public void FixedUpdate()
        {
            GetComponent<Rigidbody2D>().gravityScale = 0;

            GetComponent<Rigidbody2D>().angularVelocity *= 0.99f;
            GetComponent<Rigidbody2D>().velocity *= 0.99f;

            float num2 = gameObject.GetComponent<PhysicalBehaviour>().rigidbody.mass / 1.5f;
            float num3 = 10 * Mathf.Clamp(gameObject.GetComponent<PhysicalBehaviour>().Charge, 1f, 5f) * num2 * num2;
            gameObject.GetComponent<PhysicalBehaviour>().rigidbody.angularVelocity *= Mathf.Pow(0.5f, 1f);
            gameObject.GetComponent<Rigidbody2D>().AddTorque(Mathf.DeltaAngle(transform.eulerAngles.z, 0f) * num3);
        }
    };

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
            power.Name = "Cosmic Beam";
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
            line.startColor = Color.white;
            line.endColor = Color.white;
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
                    ModAPI.CreateParticleEffect("Spark", hit.point);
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

    public class ChargeBeam : MonoBehaviour, Messages.IUse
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

        public void Start()
        {
            line = gameObject.GetOrAddComponent<LineRenderer>();
            line.startColor = Color.cyan;
            line.endColor = Color.cyan;
            line.startWidth = 0.3f;
            line.endWidth = 0.3f;
            line.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));
            line.material.SetFloat("_GlowIntensity", 0.01f);
            line.material.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            line.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 10;
            line.sortingLayerID = gameObject.GetComponent<SpriteRenderer>().sortingLayerID;
            line.positionCount = 2;
            line.enabled = false;
            Source = gameObject.AddComponent<AudioSource>();
            Source.loop = true;
            Source.clip = Mod.Laser;
            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            RaycastPoint = new GameObject("RaycastPoint");
            RaycastPoint.transform.parent = transform;
            RaycastPoint.transform.localPosition = new Vector2(0, 0f);
            RaycastPoint.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }

        public void Use(ActivationPropagation activation)
        {
            float ogstrjaw = 20;
            float ogstrtongue = 20;
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Jaw"))
                {
                    limb.BaseStrength = 0;
                }
                else if (limb.name.Contains("Tongue"))
                {
                    limb.BaseStrength = 0;
                }
            }

            if (!person.Braindead)
            {
                if (!doingTransition && !Lasering)
                {
                    StartCoroutine(Transition());
                }
                else if (!doingTransition)
                {
                    Source.Stop();
                    DoneTransition();
                    foreach (var limb in person.Limbs)
                    {
                        if (limb.name.Contains("Jaw"))
                        {
                            limb.BaseStrength = ogstrjaw;
                        }
                        else if (limb.name == "Tongue")
                        {
                            limb.BaseStrength = ogstrtongue;
                        }
                    }
                }
            }
        }

        public void Update()
        {
            person.Consciousness = 100;
            person.AdrenalineLevel = 100;
            foreach (var limb in person.Limbs)
            {
                limb.CirculationBehaviour.BleedingRate *= 0.9f;
                limb.Health = Mathf.Lerp(limb.Health, limb.InitialHealth, 0.0005f);
            }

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

        IEnumerator Cooldowner()
        {
            cooldown = true;
            yield return new WaitForSeconds(0.1f);
            cooldown = false;
        }

        public void FixedUpdate()
        {
            Vector2 hitPoint = hit.point;

            if (Lasering)
            {
                if (hit.collider != null)
                {
                    if (cooldown == false)
                    {
                        var pink = ModAPI.CreateParticleEffect("PinkExplosion", hit.point);
                        pink.GetComponent<ParticleSystem>().startColor = Color.cyan;
                        foreach (var pink2 in pink.GetComponentsInChildren<ParticleSystem>())
                        {
                            pink2.GetComponent<ParticleSystem>().startColor = Color.cyan;
                        }
                        StartCoroutine(Cooldowner());
                    }

                    Collider2D[] colliders = Physics2D.OverlapCircleAll(hitPoint, blastRadius);
                    foreach (Collider2D collider in colliders)
                    {
                        Rigidbody2D rb = collider.attachedRigidbody;
                        if (rb != null)
                        {
                            float distance = Vector2.Distance(hitPoint, rb.position);
                            float forceMultiplier = Mathf.Clamp01(1 - (distance / blastRadius));

                            if (rb.TryGetComponent<LimbBehaviour>(out var lim))
                            {
                                if (lim.Person != person)
                                {
                                    Vector2 forceDirection = (rb.position - hitPoint).normalized;
                                    rb.AddForce(forceDirection * maxForce * forceMultiplier, ForceMode2D.Impulse);
                                }

                            }
                            else
                            {
                                Vector2 forceDirection = (rb.position - hitPoint).normalized;
                                rb.AddForce(forceDirection * maxForce * forceMultiplier, ForceMode2D.Impulse);
                            }


                            DestroyableBehaviour destroyable = collider.GetComponent<DestroyableBehaviour>();
                            if (destroyable != null && distance <= blastRadius)
                            {
                                destroyable.Break();
                            }

                            LimbBehaviour limb = collider.GetComponent<LimbBehaviour>();
                            if (limb != null && distance <= crushRadius)
                            {
                                if (limb.Person != person)
                                {
                                    limb.Crush();
                                }
                            }
                        }
                    }

                }
                CameraShakeBehaviour.main.Shake(1, transform.position);
            }
        }

        public void DoneTransition()
        {
            doingTransition = true;
            Source.Stop();
            line.enabled = false;
            Lasering = false;
            doingTransition = false;
        }

        public IEnumerator Transition()
        {
            doingTransition = true;

            StartCoroutine(PlaySound(Mod.Charge));

            yield return new WaitForSeconds(20f);
            line.enabled = true;
            Source.Play();
            Lasering = true;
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

    public class Galactus : MonoBehaviour, Messages.IUse
    {
        public float Size = 10;
        public bool CanStretch = false;
        public bool Stretched = false;
        float stretchDuration = 0.5f;
        public bool stretching;

        public void Start()
        {
            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => !ColorpickerDialogBehaviour.IsOpen, "setAddSizeThing", "Add Stretch Size", "Add Stretch Size", delegate
            {
                Utils.OpenFloatInputDialog(0, this, delegate (Galactus obj, float c)
                {
                    Size = c;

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
                    StartCoroutine(SmoothScale(limb.transform, new Vector2(Size, Size)));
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

    public class FlameOn : Power, Messages.IUse
    {
        public bool FlameIsOn = false;
        public List<GameObject> GlowObjects = new List<GameObject>();
        bool CanSwitch = true;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<FlameOn>();
            power.Name = "Flame Aura";
            power.icon = icon;

            power.targetLimb = TargettedLimb.Head;

            
            foreach (var limb in Person.Limbs)
            {
                var newprops = GameObject.Instantiate(limb.PhysicalBehaviour.Properties);
                newprops.Flammability = 0;
                limb.PhysicalBehaviour.Properties = newprops;

                var glow = new GameObject("GlowFlame");

                glow.transform.parent = limb.transform;

                glow.AddComponent<SpriteRenderer>().sprite = limb.GetComponent<SpriteRenderer>().sprite;
                glow.GetComponent<SpriteRenderer>().sortingLayerName = limb.GetComponent<SpriteRenderer>().sortingLayerName;
                glow.GetComponent<SpriteRenderer>().sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

                glow.transform.localScale = Vector3.one;
                glow.transform.localRotation = Quaternion.identity;
                glow.transform.localPosition = Vector3.zero;

                glow.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                glow.GetComponent<SpriteRenderer>().color = new Color32(255, 165, 0, 0);
                power.GlowObjects.Add(glow);
            }

            return power;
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
                    var glow = new GameObject("GlowFlame");

                    glow.transform.parent = limb.transform;

                    glow.AddComponent<SpriteRenderer>().sprite = limb.GetComponent<SpriteRenderer>().sprite;
                    glow.GetComponent<SpriteRenderer>().sortingLayerName = limb.GetComponent<SpriteRenderer>().sortingLayerName;
                    glow.GetComponent<SpriteRenderer>().sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

                    glow.transform.localScale = Vector3.one;
                    glow.transform.localRotation = Quaternion.identity;
                    glow.transform.localPosition = Vector3.zero;

                    glow.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                    glow.GetComponent<SpriteRenderer>().color = new Color32(255, 165, 0, 0);
                    GlowObjects.Add(glow);
                }

                if (FlameIsOn)
                {
                    foreach (var glow in GlowObjects)
                    {
                        StartCoroutine(ColorOverTime(glow, new Color32(255, 165, 0, 0), new Color32(255, 165, 0, 15)));
                    }

                    FlameIsOn = false;
                }
                else
                {
                    foreach (var glow in GlowObjects)
                    {
                        StartCoroutine(ColorOverTime(glow, new Color32(255, 165, 0, 15), new Color32(255, 165, 0, 0)));
                    }

                    FlameIsOn = true;
                }
            }
        }

        public override void DisablePower()
        {
            foreach (var glow in GlowObjects)
            {
                StartCoroutine(ColorOverTime(glow, new Color(255, 165, 0, 0), ColorPlus.Orange));
            }

            base.DisablePower();
        }

        public void OnDestroy()
        {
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

    public class FlameFly : Power, Messages.IUse
    {
        public bool InFlight = false;

        public PersonBehaviour person;
        public ParticleSystem FlamePFX;
        public ParticleSystem FlamePFX2;
        float gravity;
        float ogbasestrength = 8.5f;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<FlameFly>();
            power.Name = "Flame Fly";
            power.icon = icon;
            power.person = Person;
            return power;
        }

        public override void Start()
        {
            FlamePFX = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, transform);
            FlamePFX2 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, transform);

            base.Start();
        }

        public override void DisablePower()
        {
            StopThrusting();

            base.DisablePower();
        }

        public void OnDestroy()
        {
            StopThrusting();
            Destroy(FlamePFX.gameObject);
            Destroy(FlamePFX2.gameObject);
        }

        public void FixedUpdate()
        {
            if (InFlight)
            {
                foreach (var limb in person.Limbs)
                {
                    if (limb.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
                    {
                        limb.GetComponent<Rigidbody2D>().angularVelocity *= 0.99f;
                        limb.GetComponent<Rigidbody2D>().velocity *= 0.99f;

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
            person.OverridePoseIndex = -1;
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Arm"))
                {
                    limb.BaseStrength = ogbasestrength;
                }

                if (limb.GetComponent<FlameFly>())
                {
                    if (limb.GetComponent<FlameFly>().InFlight)
                    {
                        limb.GetComponent<FlameFly>().StopThrusting();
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
                FlamePFX.Play();
                FlamePFX2.Play();
                person.OverridePoseIndex = 8;
                InFlight = true;
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = 0;
                    }
                    if (limb.GetComponent<FlameFly>())
                    {
                        if (!limb.GetComponent<FlameFly>().InFlight)
                        {
                            limb.GetComponent<FlameFly>().StartThrusting();
                            limb.GetComponent<FlameFly>().InFlight = true;
                            limb.GetComponent<FlameFly>().FlamePFX.Play();
                            limb.GetComponent<FlameFly>().FlamePFX2.Play();
                        }
                    }
                    gravity = limb.GetComponent<PhysicalBehaviour>().InitialGravityScale;
                    limb.GetComponent<Rigidbody2D>().gravityScale = 0;
                }
            }
            else
            {
                FlamePFX.Stop();
                FlamePFX2.Stop();
                InFlight = false;
                person.OverridePoseIndex = -1;
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = ogbasestrength;
                    }

                    if (limb.GetComponent<FlameFly>())
                    {
                        if (limb.GetComponent<FlameFly>().InFlight)
                        {
                            limb.GetComponent<FlameFly>().StopThrusting();
                            limb.GetComponent<FlameFly>().InFlight = false;
                            limb.GetComponent<FlameFly>().FlamePFX.Stop();
                            limb.GetComponent<FlameFly>().FlamePFX2.Stop();
                        }
                    }
                    limb.GetComponent<Rigidbody2D>().gravityScale = gravity;
                }
            }
        }

    }

    public class Telekinesis : Power, Messages.IUseContinuous, Messages.IUse
    {
        public float rayDistance = 10f;
        public float forceMagnitude = 30f;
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
            var power = Limb.gameObject.AddComponent<Telekinesis>();
            power.Name = "Telekinesis";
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
            audioSource.clip = Mod.ElectricLoop;
            audioSource.loop = true;
            limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            searching.GetChild(0).GetComponent<ParticleSystemRenderer>().materials[1].color = new Color(0f, 0.5f, 0f, 1f);
            searching.GetChild(0).GetComponent<ParticleSystem>().startColor = new Color(0f, 0.5f, 0f, 1f);
            searching.GetChild(0).GetComponent<ParticleSystem>().startSize = 0.1f;

            bolts.GetComponent<ParticleSystemRenderer>().materials[1].color = new Color(0f, 0.5f, 0f, 1f);
            bolts.GetComponent<ParticleSystem>().startColor = new Color(0f, 0.5f, 0f, 1f);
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

                    float adjustedForceMagnitude = Mathf.Lerp(0, forceMagnitude, distance / closeDistanceThreshold);
                    adjustedForceMagnitude = Mathf.Clamp(adjustedForceMagnitude, 0, forceMagnitude);

                    rb.velocity = direction.normalized * adjustedForceMagnitude;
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
                            
                    }else if(hit.collider.gameObject.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
                    {
                        this.target = hit.collider.gameObject;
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
            if(Enabled)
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

    public class Invisibility : Power, Messages.IUse
    {
        float Transparency = 0.1f;
        public bool Invisible = false;
        public bool CanSwitch = true;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour Limb, Sprite icon)
        {
            var power = Limb.gameObject.AddComponent<Invisibility>();
            power.Name = "Invisibility";
            power.icon = icon;

            power.targetLimb = TargettedLimb.Head;

            return power;
        }

        public void Use(ActivationPropagation activation)
        {
            if (this.gameObject.GetComponent<LimbBehaviour>().Person.IsAlive() && Enabled)
            {
                if (this.CanSwitch)
                {
                    if (this.Invisible == true)
                    {
                        foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            StartCoroutine(ColorOverTime(limb.gameObject, Color.white, new Color(1, 1, 1, Transparency)));
                            this.Invisible = false;
                        }
                    }
                    else
                    {
                        foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            StartCoroutine(ColorOverTime(limb.gameObject, new Color(1, 1, 1, Transparency), Color.white));
                            this.Invisible = true;
                        }
                    }
                }
            }
        }
        public override void DisablePower()
        {
            if (this.Invisible == true)
            {
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    StartCoroutine(ColorOverTime(limb.gameObject, Color.white, new Color(1, 1, 1, Transparency)));
                    this.Invisible = false;
                }
            }
            base.DisablePower();
        }

        public void OnDestroy()
        {
            if (this.Invisible)
            {
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    StartCoroutine(ColorOverTime(limb.gameObject, new Color(1, 1, 1, 0), Color.white));
                    this.Invisible = false;
                }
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

        public void SetTransparency(float value)
        {
            Transparency = value;
        }
    }

    public class Cape : MonoBehaviour
    {
        public int numberOfPoints = 20;
        public float pointSpacing = 0.085f;
        public Vector3 offset = new Vector3(-0.13f, 0.12f, 0);
        public float sizeMultiplier = 1.0f;
        private LineRenderer lineRenderer;
        private GameObject[] capePoints;
        private Vector3[] positions;
        public Texture2D capeTexture;

        void Start()
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
            lineRenderer.positionCount = numberOfPoints;
            lineRenderer.startWidth = 0.175f * sizeMultiplier;
            lineRenderer.endWidth = 0.175f * sizeMultiplier;

            if (capeTexture != null)
            {
                Material material = new Material(Shader.Find("Sprites/Default"));
                material.mainTexture = capeTexture;
                lineRenderer.material = material;
                lineRenderer.startColor = Color.white;
                lineRenderer.endColor = Color.white;
            }
            else
            {
                lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
                lineRenderer.startColor = Color.red;
                lineRenderer.endColor = Color.red;
            }

            lineRenderer.useWorldSpace = false;
            lineRenderer.alignment = LineAlignment.View;

            capePoints = new GameObject[numberOfPoints];
            positions = new Vector3[numberOfPoints];

            for (int i = 0; i < numberOfPoints; i++)
            {
                GameObject point = new GameObject("CapePoint" + i);
                point.transform.parent = transform;
                if (i == 0)
                {
                    point.transform.localPosition = offset;
                }
                else
                {
                    point.transform.localPosition = offset + new Vector3(0, -i * pointSpacing * sizeMultiplier, 0);
                }

                Rigidbody2D rb = point.AddComponent<Rigidbody2D>();
                rb.gravityScale = 1f;
                rb.mass = 0.001f;
                rb.drag = 1.2f;
                CircleCollider2D collider = point.AddComponent<CircleCollider2D>();
                collider.radius = 0.05f * sizeMultiplier;

                capePoints[i] = point;
                positions[i] = point.transform.localPosition;
            }

            FixedJoint2D firstJoint = capePoints[0].AddComponent<FixedJoint2D>();
            firstJoint.connectedBody = GetComponent<Rigidbody2D>();

            for (int i = 0; i < numberOfPoints - 1; i++)
            {
                DistanceJoint2D joint = capePoints[i].AddComponent<DistanceJoint2D>();
                joint.connectedBody = capePoints[i + 1].GetComponent<Rigidbody2D>();
                capePoints[i + 1].GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
                joint.autoConfigureDistance = false;
                joint.distance = pointSpacing * sizeMultiplier;
            }
        }

        void Update()
        {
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
        public float NewMass = 0.5f;

        public static Power SetPower(PersonBehaviour Person, Sprite icon, float newMass = 0.5f)
        {
            var power = Person.gameObject.AddComponent<SuperMass>();
            power.Name = "Strength";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Internal;
            power.NewMass = newMass;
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
                    limb.GetComponent<Rigidbody2D>().mass = NewMass;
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
        public static Vector2 CalculateDirection(LimbBehaviour limb)
        {
            if (limb.transform.root.localScale.x < 0)
            {
                return Vector2.left;
            }

            return Vector2.right;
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
