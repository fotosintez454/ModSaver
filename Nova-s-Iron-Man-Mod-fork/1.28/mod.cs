using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
#pragma warning disable CS0618
namespace Mod
{
    public class Mod : MonoBehaviour
    {
        public static Texture HeadFlesh = ModAPI.LoadSprite("Art/TempForScripts/HeadSpriteFlesh.png").texture;
        public static Texture HeadBone = ModAPI.LoadSprite("Art/TempForScripts/HeadSpriteBone.png").texture;
        public static Texture HeadDamage = ModAPI.LoadSprite("Art/TempForScripts/HeadSpriteDamage.png").texture;

        public static Texture UpperBodyFlesh = ModAPI.LoadSprite("Art/TempForScripts/UpperBodySpriteFlesh.png").texture;
        public static Texture UpperBodyBone = ModAPI.LoadSprite("Art/TempForScripts/UpperBodySpriteBone.png").texture;
        public static Texture UpperBodyDamage = ModAPI.LoadSprite("Art/TempForScripts/UpperBodySpriteDamage.png").texture;

        public static Texture MiddleBodyFlesh = ModAPI.LoadSprite("Art/TempForScripts/MiddleBodySpriteFlesh.png").texture;
        public static Texture MiddleBodyBone = ModAPI.LoadSprite("Art/TempForScripts/MiddleBodySpriteBone.png").texture;
        public static Texture MiddleBodyDamage = ModAPI.LoadSprite("Art/TempForScripts/MiddleBodySpriteDamage.png").texture;

        public static Texture LowerBodyFlesh = ModAPI.LoadSprite("Art/TempForScripts/LowerBodySpriteFlesh.png").texture;
        public static Texture LowerBodyBone = ModAPI.LoadSprite("Art/TempForScripts/LowerBodySpriteBone.png").texture;
        public static Texture LowerBodyDamage = ModAPI.LoadSprite("Art/TempForScripts/LowerBodySpriteDamage.png").texture;

        public static Texture UpperArmFlesh = ModAPI.LoadSprite("Art/TempForScripts/UpperArmSpriteFlesh.png").texture;
        public static Texture UpperArmBone = ModAPI.LoadSprite("Art/TempForScripts/UpperArmSpriteBone.png").texture;
        public static Texture UpperArmDamage = ModAPI.LoadSprite("Art/TempForScripts/UpperArmSpriteDamage.png").texture;

        public static Texture LowerArmFlesh = ModAPI.LoadSprite("Art/TempForScripts/LowerArmSpriteFlesh.png").texture;
        public static Texture LowerArmBone = ModAPI.LoadSprite("Art/TempForScripts/LowerArmSpriteBone.png").texture;
        public static Texture LowerArmDamage = ModAPI.LoadSprite("Art/TempForScripts/LowerArmSpriteDamage.png").texture;

        public static Texture UpperLegFlesh = ModAPI.LoadSprite("Art/TempForScripts/UpperLegSpriteFlesh.png").texture;
        public static Texture UpperLegBone = ModAPI.LoadSprite("Art/TempForScripts/UpperLegSpriteBone.png").texture;
        public static Texture UpperLegDamage = ModAPI.LoadSprite("Art/TempForScripts/UpperLegSpriteDamage.png").texture;

        public static Texture LowerLegFlesh = ModAPI.LoadSprite("Art/TempForScripts/LowerLegSpriteFlesh.png").texture;
        public static Texture LowerLegBone = ModAPI.LoadSprite("Art/TempForScripts/LowerLegSpriteBone.png").texture;
        public static Texture LowerLegDamage = ModAPI.LoadSprite("Art/TempForScripts/LowerLegSpriteDamage.png").texture;

        public static Texture FootFlesh = ModAPI.LoadSprite("Art/TempForScripts/FootSpriteFlesh.png").texture;
        public static Texture FootBone = ModAPI.LoadSprite("Art/TempForScripts/FootSpriteBone.png").texture;
        public static Texture FootDamage = ModAPI.LoadSprite("Art/TempForScripts/FootSpriteDamage.png").texture;

        public static Texture2D DamageTexture = ModAPI.LoadSprite("Art/TempForScripts/DamageTexture.png").texture;

        public static Sprite ArcBody = ModAPI.LoadSprite("Art/Objects/ArcBody.png");
        public static Sprite RepulsorCannon = ModAPI.LoadSprite("Art/Skins/Mark-85/Cannon.png");
        public static Sprite NanoBlade = ModAPI.LoadSprite("Art/Skins/Mark-85/Sword.png");

        public static Sprite SuperiorRepulsorCannon = ModAPI.LoadSprite("Art/Skins/Superior/Cannon.png");
        public static Sprite SuperiorNanoBlade = ModAPI.LoadSprite("Art/Skins/Superior/Sword.png");

        public static AudioClip ArcBlast = ModAPI.LoadSound("Sounds/Repulsor.wav");
        public static AudioClip ArcBlast2 = ModAPI.LoadSound("Sounds/Repulsor2.wav");
        public static AudioClip Thruster = ModAPI.LoadSound("Sounds/Thruster.wav");
        public static AudioClip Laser = ModAPI.LoadSound("Sounds/Laser.wav");

        public static AudioClip NanoTransform = ModAPI.LoadSound("Sounds/Nanotech.wav");
        public static AudioClip NanoGunTransform = ModAPI.LoadSound("Sounds/BlasterTransform.wav");
        public static AudioClip SuitUp = ModAPI.LoadSound("Sounds/SuitUp.wav");

        public static Sprite AltHulk = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/AltBod.png");
        public static Sprite Hulk = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin2.png");

        public static Sprite HandNormFront = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin12.png");
        public static Sprite HandNormBack = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/LimbSpriteSkin14.png");

        public static Sprite HandFistFront = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/FrontArmFist.png");
        public static Sprite HandFistBack = ModAPI.LoadSprite("Art/HulkbusterCreatureSprites/BackArmFist.png");

        public static List<Sprite> LimbSprites(string FilePath)
        {
            List<Sprite> limbSprites = new List<Sprite>();

            string[] spriteNames = { "Head", "UpperBody", "MiddleBody", "LowerBody", "UpperArm", "LowerArm", "UpperLeg", "LowerLeg", "Foot" };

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
                    Debug.Log("No " + spriteName + " Sprite");
                }
            }

            return limbSprites;
        }

        public static void Main()
        {
            ModAPI.RegisterCategory("Nova's Iron Man Mod", "Category for iron man and his suits", ModAPI.LoadSprite("icon.png"));

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[Iron Man Mod] Tony Stark",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "I am Iron Man. The suit and I are one. To turn over the Iron Man suit would be to turn over myself, which is tantamount to indentured servitude or prostitution, depending on what state you're in. You can't have it.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Tony.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Tony/Skin1.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Tony/Head1.png"), null, null, null, null, null, null, null, null);

                        foreach (var limb in person.Limbs)
                        {
                        }
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[Iron Man Mod] James Rhodes",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "Boom, you looking for this?",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Rhodey.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Rhodey/Skin.png");
                        person.SetBodyTextures(skin);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "[Iron Man Mod] War Machine",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "Boom, you looking for this? x2",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/WarMachine.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/WarMachine/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, Mod.LimbSprites("Art/Skins/WarMachine/"), false);

                        var UpperTorso = person.Limbs[1].gameObject;

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                limb.gameObject.AddComponent<ProjectileLauncherBehaviour>().projectilePrefab = ModAPI.FindSpawnable("Grenade Launcher").Prefab.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab;
                                limb.gameObject.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("Grenade Launcher").Prefab.GetComponent<ProjectileLauncherBehaviour>().projectileAsset;
                                limb.gameObject.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(0, -0.25f);
                                limb.gameObject.GetComponent<ProjectileLauncherBehaviour>().barrelDirection = Vector2.down;
                                limb.gameObject.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 0.7f;
                            }else if (limb.name.Contains("Foot"))
                            {
                                limb.gameObject.AddComponent<ThrusterHaver>().person = person;
                                limb.gameObject.GetComponent<ThrusterHaver>().ThrustColor = new Color(0.8f, 0f, 0, 4);
                                limb.gameObject.GetComponent<ThrusterHaver>().ThrustColor2 = new Color(0.8f, 0.1f, 0.1f, 2);
                            }
                        }

                        var machinegun = Instantiate(ModAPI.FindSpawnable("Light Machine Gun").Prefab);

                        machinegun.transform.parent = UpperTorso.transform;
                        machinegun.transform.localPosition = new Vector3(ModAPI.PixelSize * -7, ModAPI.PixelSize * 19);
                        machinegun.transform.localRotation = Quaternion.identity;
                        machinegun.transform.localScale = Vector3.one;
                        machinegun.AddComponent<AudioSourceTimeScaleBehaviour>();
                        machinegun.AddComponent<HingeJoint2D>().connectedBody = UpperTorso.GetComponent<Rigidbody2D>();
                        machinegun.GetComponent<HingeJoint2D>().connectedAnchor = new Vector3(ModAPI.PixelSize * -3, ModAPI.PixelSize * -3);
                        machinegun.GetComponent<HingeJoint2D>().anchor = new Vector3(ModAPI.PixelSize * -3, ModAPI.PixelSize * -3);
                        machinegun.GetComponent<HingeJoint2D>().useMotor = true;
                        var motor = machinegun.GetComponent<HingeJoint2D>().motor;
                        motor.motorSpeed = 0f;
                        motor.maxMotorTorque = 7f;
                        machinegun.GetComponent<HingeJoint2D>().motor = motor;
                        machinegun.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/WarMachine/Gun.png");
                        machinegun.GetComponent<PhysicalBehaviour>().RefreshOutline();
                        machinegun.FixColliders();
                        Destroy(machinegun.GetComponent<VertexColourBasedOnTemperatureBehaviour>());

                        machinegun.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.1f, 0f);

                        machinegun.AddComponent<NoCol>().person = person;

                        UpperTorso.AddComponent<EnterableArmorBehaviour>().Head = person.Limbs[0].GetComponent<SpriteRenderer>();
                        UpperTorso.GetComponent<EnterableArmorBehaviour>().overlayHead = ModAPI.LoadSprite("Art/Skins/WarMachine/Head2.png");
                        UpperTorso.GetComponent<EnterableArmorBehaviour>().normHead = ModAPI.LoadSprite("Art/Skins/WarMachine/Head.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "[Iron Man Mod] Iron Patriot",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "Boom, you looking for this? x3",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Patriot.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Patriot/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, Mod.LimbSprites("Art/Skins/Patriot/"), false, true);

                        var UpperTorso = person.Limbs[1].gameObject;

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                limb.gameObject.AddComponent<FirearmBehaviour>().barrelPosition = new Vector2(-0.1f, -0.2f);
                                limb.gameObject.GetComponent<FirearmBehaviour>().barrelDirection = Vector2.down;
                                limb.gameObject.GetComponent<FirearmBehaviour>().ShotSounds = ModAPI.FindSpawnable("Light Machine Gun").Prefab.GetComponent<FirearmBehaviour>().ShotSounds;
                                limb.gameObject.GetComponent<FirearmBehaviour>().DistantSound = ModAPI.FindSpawnable("Light Machine Gun").Prefab.GetComponent<FirearmBehaviour>().DistantSound;
                                limb.gameObject.GetComponent<FirearmBehaviour>().TriggerSound = ModAPI.FindSpawnable("Light Machine Gun").Prefab.GetComponent<FirearmBehaviour>().TriggerSound;
                                limb.gameObject.GetComponent<FirearmBehaviour>().Cartridge = ModAPI.FindSpawnable("Light Machine Gun").Prefab.GetComponent<FirearmBehaviour>().Cartridge;
                                limb.gameObject.GetComponent<FirearmBehaviour>().Automatic = true;
                                limb.gameObject.GetComponent<FirearmBehaviour>().AutomaticFireInterval = 0.05f;
                                limb.gameObject.GetComponent<FirearmBehaviour>().Phys = limb.PhysicalBehaviour;
                                limb.gameObject.GetComponent<FirearmBehaviour>().CasingSizeMultiplier = 0.5f;
                                limb.gameObject.GetComponent<FirearmBehaviour>().LayersToHit = LayerMask.GetMask("Bounds", "Objects", "Debris");
                                limb.gameObject.GetComponent<FirearmBehaviour>().enabled = true;
                            }
                            else if (limb.name.Contains("Foot"))
                            {
                                limb.gameObject.AddComponent<ThrusterHaver>().person = person;
                                limb.gameObject.GetComponent<ThrusterHaver>().ThrustColor = new Color(0.8f, 0f, 0, 4);
                                limb.gameObject.GetComponent<ThrusterHaver>().ThrustColor2 = new Color(0.8f, 0.1f, 0.1f, 2);
                            }
                        }

                        var machinegun = Instantiate(ModAPI.FindSpawnable("Light Machine Gun").Prefab);

                        machinegun.transform.parent = UpperTorso.transform;
                        machinegun.transform.localPosition = new Vector3(ModAPI.PixelSize * -7, ModAPI.PixelSize * 19);
                        machinegun.transform.localRotation = Quaternion.identity;
                        machinegun.transform.localScale = Vector3.one;
                        machinegun.AddComponent<AudioSourceTimeScaleBehaviour>();
                        machinegun.AddComponent<HingeJoint2D>().connectedBody = UpperTorso.GetComponent<Rigidbody2D>();
                        machinegun.GetComponent<HingeJoint2D>().connectedAnchor = new Vector3(ModAPI.PixelSize * -3, ModAPI.PixelSize * -3);
                        machinegun.GetComponent<HingeJoint2D>().anchor = new Vector3(ModAPI.PixelSize * -3, ModAPI.PixelSize * -3);
                        machinegun.GetComponent<HingeJoint2D>().useMotor = true;
                        var motor = machinegun.GetComponent<HingeJoint2D>().motor;
                        motor.motorSpeed = 0f;
                        motor.maxMotorTorque = 7f;
                        machinegun.GetComponent<HingeJoint2D>().motor = motor;
                        machinegun.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Patriot/Gun.png");
                        machinegun.GetComponent<PhysicalBehaviour>().RefreshOutline();
                        machinegun.FixColliders();
                        Destroy(machinegun.GetComponent<VertexColourBasedOnTemperatureBehaviour>());

                        machinegun.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.1f, 0f);

                        machinegun.AddComponent<NoCol>().person = person;

                        UpperTorso.AddComponent<EnterableArmorBehaviour>().Head = person.Limbs[0].GetComponent<SpriteRenderer>();
                        UpperTorso.GetComponent<EnterableArmorBehaviour>().overlayHead = ModAPI.LoadSprite("Art/Skins/Patriot/Head2.png");
                        UpperTorso.GetComponent<EnterableArmorBehaviour>().normHead = ModAPI.LoadSprite("Art/Skins/Patriot/Head.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "[Iron Man Mod] Iron Man Mark-6",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "built to replace the Mark IV after Stark created an improved Arc Reactor with a higher energy output using a new element.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Mark-6.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Mark-6/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, Mod.LimbSprites("Art/Skins/Mark-6/"), false, true);

                        var UpperTorso = person.Limbs[1].gameObject;

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var TargetPerson = limb.Person;
                                var blaster = limb.gameObject.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                                var target = limb.gameObject;
                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
                                audiosource.volume = 0.5f;
                                audiosource.spatialBlend = 1;

                                if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                                {
                                    target.AddComponent<AudioSourceTimeScaleBehaviour>();
                                }
                                else
                                {
                                    Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                                    target.AddComponent<AudioSourceTimeScaleBehaviour>();
                                }
                                blaster.blasterSoundSource = audiosource;
                                blaster.Recoil = 1;

                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = limb.transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0f, -0.3f);
                                if (limb.GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }
                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();

                                clips.Add(Mod.ArcBlast);

                                blaster.Clips = clips.ToArray();
                            }
                            else if (limb.name.Contains("UpperBody"))
                            {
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
                                var target = limb.gameObject;
                                var TargetPerson = limb.Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelDirection = Vector2.right;
                                    blaster.barrelPosition = new Vector2(0.2f, 0);
                                }
                                else
                                {
                                    blaster.barrelDirection = Vector2.right;
                                    blaster.barrelPosition = new Vector2(0.2f, 0);
                                }
                                var audiosource = target.AddComponent<AudioSource>();
                                audiosource.volume = 0.5f;
                                audiosource.spatialBlend = 1;
                                blaster.blasterSoundSource = audiosource;
                                blaster.Recoil = 1;
                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                                Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);
                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = limb.transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                                muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
                                if (limb.Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }
                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();
                                clips.Add(Mod.ArcBlast2);
                                blaster.Clips = clips.ToArray();

                                if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                                {
                                    Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                                }

                                target.AddComponent<AudioSourceTimeScaleBehaviour>();
                            }
                            else if (limb.name.Contains("Foot"))
                            {
                                limb.gameObject.AddComponent<ThrusterHaver>().person = person;
                            }
                        }

                        UpperTorso.AddComponent<EnterableArmorBehaviour>().Head = person.Limbs[0].GetComponent<SpriteRenderer>();
                        UpperTorso.GetComponent<EnterableArmorBehaviour>().overlayHead = ModAPI.LoadSprite("Art/Skins/Mark-6/Head2.png");
                        UpperTorso.GetComponent<EnterableArmorBehaviour>().normHead = ModAPI.LoadSprite("Art/Skins/Mark-6/Head.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "[Iron Man Mod] Iron Man Mark-39",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "Designed to specialize in sub-orbital space travel. It was a part of the Iron Legion and was destroyed during the Clean Slate Protocol.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Mark-39.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Mark-39/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, Mod.LimbSprites("Art/Skins/Mark-39/"), false, true);

                        var UpperTorso = person.Limbs[1].gameObject;

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var TargetPerson = limb.Person;
                                var blaster = limb.gameObject.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                                var target = limb.gameObject;
                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
                                audiosource.volume = 0.5f;
                                audiosource.spatialBlend = 1;

                                if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                                {
                                    target.AddComponent<AudioSourceTimeScaleBehaviour>();
                                }
                                else
                                {
                                    Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                                    target.AddComponent<AudioSourceTimeScaleBehaviour>();
                                }
                                blaster.blasterSoundSource = audiosource;
                                blaster.Recoil = 1;

                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = limb.transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0f, -0.3f);
                                if (limb.GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }
                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();

                                clips.Add(Mod.ArcBlast);

                                blaster.Clips = clips.ToArray();
                            }
                            else if (limb.name.Contains("UpperBody"))
                            {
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
                                var target = limb.gameObject;
                                var TargetPerson = limb.Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelDirection = Vector2.right;
                                    blaster.barrelPosition = new Vector2(0.2f, 0);
                                }
                                else
                                {
                                    blaster.barrelDirection = Vector2.right;
                                    blaster.barrelPosition = new Vector2(0.2f, 0);
                                }
                                var audiosource = target.AddComponent<AudioSource>();
                                audiosource.volume = 0.5f;
                                audiosource.spatialBlend = 1;
                                blaster.blasterSoundSource = audiosource;
                                blaster.Recoil = 1;
                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                                Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);
                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = limb.transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                                muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
                                if (limb.Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }
                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();
                                clips.Add(Mod.ArcBlast2);
                                blaster.Clips = clips.ToArray();

                                if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                                {
                                    Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                                }

                                target.AddComponent<AudioSourceTimeScaleBehaviour>();
                            }
                            else if (limb.name.Contains("Foot"))
                            {
                                limb.gameObject.AddComponent<ThrusterHaver>().person = person;
                            }
                        }

                        UpperTorso.AddComponent<EnterableArmorBehaviour>().Head = person.Limbs[0].GetComponent<SpriteRenderer>();
                        UpperTorso.GetComponent<EnterableArmorBehaviour>().overlayHead = ModAPI.LoadSprite("Art/Skins/Mark-39/Head2.png");
                        UpperTorso.GetComponent<EnterableArmorBehaviour>().normHead = ModAPI.LoadSprite("Art/Skins/Mark-39/Head.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Iron Man Mod] Mark 42",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "the 42nd suit of iron man armor created by tony stark. Input the arc reactor into someone's chest, and activate the chest of the user to summon the suit. reactivate chest to detach suit.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Mark-42.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/Head.png");
                        Instance.AddComponent<Mark42>().LimbName = "Head";
                        var UpperTorso = Instantiate(Instance);
                        UpperTorso.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/UpperBody.png");
                        UpperTorso.GetComponent<Mark42>().LimbName = "UpperBody";
                        UpperTorso.GetComponent<Mark42>().HasGun = true;
                        UpperTorso.GetComponent<Mark42>().ChestBeam = true;
                        var MiddleTorso = Instantiate(Instance);
                        MiddleTorso.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/MiddleBody.png");
                        MiddleTorso.GetComponent<Mark42>().LimbName = "MiddleBody";
                        var LowerTorso = Instantiate(Instance);
                        LowerTorso.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/LowerBody.png");
                        LowerTorso.GetComponent<Mark42>().LimbName = "LowerBody";
                        var UpperArmFront = Instantiate(Instance);
                        UpperArmFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/UpperArm.png");
                        UpperArmFront.GetComponent<Mark42>().LimbName = "UpperArmFront";
                        var UpperArm = Instantiate(Instance);
                        UpperArm.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/UpperArm.png");
                        UpperArm.GetComponent<Mark42>().LimbName = "UpperArm";
                        var LowerArmFront = Instantiate(Instance);
                        LowerArmFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/LowerArm.png");
                        LowerArmFront.GetComponent<Mark42>().LimbName = "LowerArmFront";
                        LowerArmFront.GetComponent<Mark42>().HasGun = true;
                        var LowerArm = Instantiate(Instance);
                        LowerArm.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/LowerArm.png");
                        LowerArm.GetComponent<Mark42>().LimbName = "LowerArm";
                        LowerArm.GetComponent<Mark42>().HasGun = true;
                        var UpperLegFront = Instantiate(Instance);
                        UpperLegFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/UpperLeg.png");
                        UpperLegFront.GetComponent<Mark42>().LimbName = "UpperLegFront";
                        var UpperLeg = Instantiate(Instance);
                        UpperLeg.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/UpperLeg.png");
                        UpperLeg.GetComponent<Mark42>().LimbName = "UpperLeg";
                        var LowerLegFront = Instantiate(Instance);
                        LowerLegFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/LowerLeg.png");
                        LowerLegFront.GetComponent<Mark42>().LimbName = "LowerLegFront";
                        var LowerLeg = Instantiate(Instance);
                        LowerLeg.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/LowerLeg.png");
                        LowerLeg.GetComponent<Mark42>().LimbName = "LowerLeg";
                        var FootFront = Instantiate(Instance);
                        FootFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/Foot.png");
                        FootFront.GetComponent<Mark42>().LimbName = "FootFront";
                        FootFront.GetComponent<Mark42>().ThrusterOne = true;
                        var Foot = Instantiate(Instance);
                        Foot.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-42/Foot.png");
                        Foot.GetComponent<Mark42>().LimbName = "Foot";
                        Foot.GetComponent<Mark42>().ThrusterOne = true;
                        var ArcReactor = Instantiate(Instance);
                        ArcReactor.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Arc.png");
                        Destroy(ArcReactor.GetComponent<Mark42>());
                        ArcReactor.AddComponent<Reactor>().mk42.Add(Instance.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(UpperTorso.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(MiddleTorso.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(LowerTorso.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(UpperArmFront.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(UpperArm.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(LowerArm.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(LowerArmFront.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(UpperLegFront.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(UpperLeg.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(LowerLeg.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(LowerLegFront.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(Foot.GetComponent<Mark42>());
                        ArcReactor.GetComponent<Reactor>().mk42.Add(FootFront.GetComponent<Mark42>());
                        ArcReactor.FixColliders();
                        foreach (var piece in ArcReactor.GetComponent<Reactor>().mk42)
                        {
                            piece.gameObject.FixColliders();
                        }
                        foreach (var piece in ArcReactor.GetComponent<Reactor>().mk42)
                        {
                            piece.objectCollider = piece.GetComponent<PolygonCollider2D>();
                            Physics2D.IgnoreCollision(ArcReactor.GetComponent<Collider2D>(), piece.GetComponent<Collider2D>(), true);
                            foreach (var piece2 in ArcReactor.GetComponent<Reactor>().mk42)
                            {
                                Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), piece2.GetComponent<Collider2D>(), true);
                            }
                        }

                        Instance.AddComponent<DestroyTheseIfDestroyed>().DestroyObjects.Add(ArcReactor);

                        foreach (var obj in ArcReactor.GetComponent<Reactor>().mk42)
                        {
                            Instance.GetComponent<DestroyTheseIfDestroyed>().DestroyObjects.Add(obj.gameObject);
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Iron Man Mod] Iron Man Mark 1",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "The first iron man suit ever constructed, made in a cave with a box of scraps.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Mark-1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/Head.png");
                        Instance.AddComponent<DetachedSuitPart>().LimbName = "Head";
                        var UpperTorso = Instantiate(Instance);
                        UpperTorso.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/UpperBody.png");
                        UpperTorso.GetComponent<DetachedSuitPart>().LimbName = "UpperBody";
                        var MiddleTorso = Instantiate(Instance);
                        MiddleTorso.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/MiddleBody.png");
                        MiddleTorso.GetComponent<DetachedSuitPart>().LimbName = "MiddleBody";
                        var LowerTorso = Instantiate(Instance);
                        LowerTorso.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/LowerBody.png");
                        LowerTorso.GetComponent<DetachedSuitPart>().LimbName = "LowerBody";
                        var UpperArmFront = Instantiate(Instance);
                        UpperArmFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/UpperArm.png");
                        UpperArmFront.GetComponent<DetachedSuitPart>().LimbName = "UpperArm";
                        var UpperArm = Instantiate(Instance);
                        UpperArm.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/UpperArm.png");
                        UpperArm.GetComponent<DetachedSuitPart>().LimbName = "UpperArmFront";
                        var LowerArmFront = Instantiate(Instance);
                        LowerArmFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/LowerArm.png");
                        LowerArmFront.GetComponent<DetachedSuitPart>().LimbName = "LowerArm";
                        LowerArmFront.GetComponent<DetachedSuitPart>().FlameThrower = true;
                        var LowerArm = Instantiate(Instance);
                        LowerArm.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/LowerArm.png");
                        LowerArm.GetComponent<DetachedSuitPart>().LimbName = "LowerArmFront";
                        LowerArm.GetComponent<DetachedSuitPart>().FlameThrower = true;
                        var UpperLegFront = Instantiate(Instance);
                        UpperLegFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/UpperLeg.png");
                        UpperLegFront.GetComponent<DetachedSuitPart>().LimbName = "UpperLeg";
                        var UpperLeg = Instantiate(Instance);
                        UpperLeg.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/UpperLeg.png");
                        UpperLeg.GetComponent<DetachedSuitPart>().LimbName = "UpperLegFront";
                        var LowerLegFront = Instantiate(Instance);
                        LowerLegFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/LowerLeg.png");
                        LowerLegFront.GetComponent<DetachedSuitPart>().LimbName = "LowerLeg";
                        var LowerLeg = Instantiate(Instance);
                        LowerLeg.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/LowerLeg.png");
                        LowerLeg.GetComponent<DetachedSuitPart>().LimbName = "LowerLegFront";
                        var FootFront = Instantiate(Instance);
                        FootFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/Foot.png");
                        FootFront.GetComponent<DetachedSuitPart>().LimbName = "Foot";
                        FootFront.GetComponent<DetachedSuitPart>().ThrusterOne = true;
                        var Foot = Instantiate(Instance);
                        Foot.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-1/Foot.png");
                        Foot.GetComponent<DetachedSuitPart>().LimbName = "FootFront";
                        Foot.GetComponent<DetachedSuitPart>().ThrusterOne = true;
                        List<DetachedSuitPart> mk = new List<DetachedSuitPart>();
                        mk.Add(Instance.GetComponent<DetachedSuitPart>());
                        mk.Add(UpperTorso.GetComponent<DetachedSuitPart>());
                        mk.Add(MiddleTorso.GetComponent<DetachedSuitPart>());
                        mk.Add(LowerTorso.GetComponent<DetachedSuitPart>());
                        mk.Add(UpperArmFront.GetComponent<DetachedSuitPart>());
                        mk.Add(UpperArm.GetComponent<DetachedSuitPart>());
                        mk.Add(LowerArm.GetComponent<DetachedSuitPart>());
                        mk.Add(LowerArmFront.GetComponent<DetachedSuitPart>());
                        mk.Add(UpperLegFront.GetComponent<DetachedSuitPart>());
                        mk.Add(UpperLeg.GetComponent<DetachedSuitPart>());
                        mk.Add(LowerLeg.GetComponent<DetachedSuitPart>());
                        mk.Add(LowerLegFront.GetComponent<DetachedSuitPart>());
                        mk.Add(Foot.GetComponent<DetachedSuitPart>());
                        mk.Add(FootFront.GetComponent<DetachedSuitPart>());
                        foreach (var piece in mk)
                        {
                            piece.gameObject.FixColliders();
                        }
                        foreach (var piece in mk)
                        {
                            foreach (var piece2 in mk)
                            {
                                piece.gameObject.AddComponent<NoCollide>().other = piece.gameObject;
                            }
                        }
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Iron Man Mod] Iron Man Mark 2",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "The second iron man suit ever constructed, It was the first suit with fully functional flight and working repulsors.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Mark-2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/Head.png");
                        Instance.AddComponent<DetachedSuitPart>().LimbName = "Head";
                        var UpperTorso = Instantiate(Instance);
                        UpperTorso.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/UpperBody.png");
                        UpperTorso.GetComponent<DetachedSuitPart>().LimbName = "UpperBody";
                        UpperTorso.GetComponent<DetachedSuitPart>().HasGun = true;
                        UpperTorso.GetComponent<DetachedSuitPart>().ChestBeam = true;
                        var MiddleTorso = Instantiate(Instance);
                        MiddleTorso.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/MiddleBody.png");
                        MiddleTorso.GetComponent<DetachedSuitPart>().LimbName = "MiddleBody";
                        var LowerTorso = Instantiate(Instance);
                        LowerTorso.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/LowerBody.png");
                        LowerTorso.GetComponent<DetachedSuitPart>().LimbName = "LowerBody";
                        var UpperArmFront = Instantiate(Instance);
                        UpperArmFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/UpperArm.png");
                        UpperArmFront.GetComponent<DetachedSuitPart>().LimbName = "UpperArmFront";
                        var UpperArm = Instantiate(Instance);
                        UpperArm.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/UpperArm.png");
                        UpperArm.GetComponent<DetachedSuitPart>().LimbName = "UpperArm";
                        var LowerArmFront = Instantiate(Instance);
                        LowerArmFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/LowerArm.png");
                        LowerArmFront.GetComponent<DetachedSuitPart>().LimbName = "LowerArmFront";
                        LowerArmFront.GetComponent<DetachedSuitPart>().HasGun = true;
                        var LowerArm = Instantiate(Instance);
                        LowerArm.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/LowerArm.png");
                        LowerArm.GetComponent<DetachedSuitPart>().LimbName = "LowerArm";
                        LowerArm.GetComponent<DetachedSuitPart>().HasGun = true;
                        var UpperLegFront = Instantiate(Instance);
                        UpperLegFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/UpperLeg.png");
                        UpperLegFront.GetComponent<DetachedSuitPart>().LimbName = "UpperLegFront";
                        var UpperLeg = Instantiate(Instance);
                        UpperLeg.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/UpperLeg.png");
                        UpperLeg.GetComponent<DetachedSuitPart>().LimbName = "UpperLeg";
                        var LowerLegFront = Instantiate(Instance);
                        LowerLegFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/LowerLeg.png");
                        LowerLegFront.GetComponent<DetachedSuitPart>().LimbName = "LowerLegFront";
                        var LowerLeg = Instantiate(Instance);
                        LowerLeg.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/LowerLeg.png");
                        LowerLeg.GetComponent<DetachedSuitPart>().LimbName = "LowerLeg";
                        var FootFront = Instantiate(Instance);
                        FootFront.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/Foot.png");
                        FootFront.GetComponent<DetachedSuitPart>().LimbName = "FootFront";
                        FootFront.GetComponent<DetachedSuitPart>().ThrusterOne = true;
                        var Foot = Instantiate(Instance);
                        Foot.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Mark-2/Foot.png");
                        Foot.GetComponent<DetachedSuitPart>().LimbName = "Foot";
                        Foot.GetComponent<DetachedSuitPart>().ThrusterOne = true;
                        List<DetachedSuitPart> mk = new List<DetachedSuitPart>();
                        mk.Add(Instance.GetComponent<DetachedSuitPart>());
                        mk.Add(UpperTorso.GetComponent<DetachedSuitPart>());
                        mk.Add(MiddleTorso.GetComponent<DetachedSuitPart>());
                        mk.Add(LowerTorso.GetComponent<DetachedSuitPart>());
                        mk.Add(UpperArmFront.GetComponent<DetachedSuitPart>());
                        mk.Add(UpperArm.GetComponent<DetachedSuitPart>());
                        mk.Add(LowerArm.GetComponent<DetachedSuitPart>());
                        mk.Add(LowerArmFront.GetComponent<DetachedSuitPart>());
                        mk.Add(UpperLegFront.GetComponent<DetachedSuitPart>());
                        mk.Add(UpperLeg.GetComponent<DetachedSuitPart>());
                        mk.Add(LowerLeg.GetComponent<DetachedSuitPart>());
                        mk.Add(LowerLegFront.GetComponent<DetachedSuitPart>());
                        mk.Add(Foot.GetComponent<DetachedSuitPart>());
                        mk.Add(FootFront.GetComponent<DetachedSuitPart>());
                        foreach (var piece in mk)
                        {
                            piece.gameObject.FixColliders();
                        }
                        foreach (var piece in mk)
                        {
                            foreach (var piece2 in mk)
                            {
                                piece.gameObject.AddComponent<NoCollide>().other = piece.gameObject;
                            }
                        }
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Iron Man Mod] Mark 85 Nanotech Armor",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "The nano-tech suit used by Tony in endgame",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Mark-85.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Arc2.png");
                        var testSpriteCol = Instance.AddComponent<TestSpriteCol>();
                        testSpriteCol.Head = ModAPI.LoadSprite("Art/Skins/Mark-85/Head.png");
                        testSpriteCol.UpperBody = ModAPI.LoadSprite("Art/Skins/Mark-85/UpperBody.png");
                        testSpriteCol.MiddleBody = ModAPI.LoadSprite("Art/Skins/Mark-85/MiddleBody.png");
                        testSpriteCol.LowerBody = ModAPI.LoadSprite("Art/Skins/Mark-85/LowerBody.png");
                        testSpriteCol.UpperArm = ModAPI.LoadSprite("Art/Skins/Mark-85/UpperArm.png");
                        testSpriteCol.LowerArm = ModAPI.LoadSprite("Art/Skins/Mark-85/LowerArm.png");
                        testSpriteCol.UpperLeg = ModAPI.LoadSprite("Art/Skins/Mark-85/UpperLeg.png");
                        testSpriteCol.LowerLeg = ModAPI.LoadSprite("Art/Skins/Mark-85/LowerLeg.png");
                        testSpriteCol.Foot = ModAPI.LoadSprite("Art/Skins/Mark-85/Foot.png");
                        Instance.FixColliders();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Iron Man Mod] Superior Iron Man Armor",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "The Symbiotic Suit used by Anthony Edward Stark",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Superior.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Arc3.png");
                        var testSpriteCol = Instance.AddComponent<TestSpriteCol2>();
                        testSpriteCol.Head = ModAPI.LoadSprite("Art/Skins/Superior/Head.png");
                        testSpriteCol.HeadOther = ModAPI.LoadSprite("Art/Skins/Superior/EmptyHead.png");
                        testSpriteCol.UpperBody = ModAPI.LoadSprite("Art/Skins/Superior/UpperBody.png");
                        testSpriteCol.MiddleBody = ModAPI.LoadSprite("Art/Skins/Superior/MiddleBody.png");
                        testSpriteCol.LowerBody = ModAPI.LoadSprite("Art/Skins/Superior/LowerBody.png");
                        testSpriteCol.UpperArm = ModAPI.LoadSprite("Art/Skins/Superior/UpperArm.png");
                        testSpriteCol.LowerArm = ModAPI.LoadSprite("Art/Skins/Superior/LowerArm.png");
                        testSpriteCol.UpperLeg = ModAPI.LoadSprite("Art/Skins/Superior/UpperLeg.png");
                        testSpriteCol.LowerLeg = ModAPI.LoadSprite("Art/Skins/Superior/LowerLeg.png");
                        testSpriteCol.Foot = ModAPI.LoadSprite("Art/Skins/Superior/Foot.png");
                        Instance.FixColliders();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Soap"),
                    NameOverride = "[Iron Man Mod] Stark's Suit",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Suit.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Suit/Suit.png");
                        Instance.FixColliders();
                        Instance.AddComponent<ClothingBehaviour>().clothingSprites = LimbSprites("Art/Skins/Suit/");
                        Instance.GetComponent<ClothingBehaviour>().Wrap = true;
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Soap"),
                    NameOverride = "[Iron Man Mod]Infinity War Jumpsuit",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "suit he wears in infinity war",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Jumpsuit.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Jumpsuit/Suit.png");
                        Instance.FixColliders();
                        Instance.AddComponent<ClothingBehaviour>().clothingSprites = LimbSprites("Art/Skins/Jumpsuit/");
                        Instance.GetComponent<ClothingBehaviour>().Wrap = false;
                        Instance.GetComponent<ClothingBehaviour>().OnlyOverlay = true;
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Iron Man Mod] Edith Glasses",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "purely cosmetic glasses",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Edith.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Skins/Edith/Head.png");
                        Instance.FixColliders();
                        Instance.AddComponent<ClothingBehaviour>().clothingSprites = LimbSprites("Art/Skins/Edith/");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[Iron Man Mod] Mark-5",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "The first suit to specialize on portability and easy access, it was used by Stark during the Duel of Monaco, where it was damaged by Whiplash.",
                    CategoryOverride = ModAPI.FindCategory("Nova's Iron Man Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Mark-5.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Objects/Suitcase.png");
                        Instance.FixColliders();
                        Instance.AddComponent<SuitCase>().armorSprites = Mod.LimbSprites("Art/Skins/Mark-5/");
                        Instance.GetComponent<SuitCase>().open = ModAPI.LoadSprite("Art/Objects/Suitcase2.png");
                        Instance.GetComponent<SuitCase>().close = ModAPI.LoadSprite("Art/Objects/Suitcase.png");
                    }
                }
            );
        }
    }

    public class SuitBeh : MonoBehaviour
    {

    }

    public class DetachedSuitPart : MonoBehaviour
    {
        public string LimbName;
        public bool ThrusterOne = false;
        public PersonBehaviour TargetPerson;
        public bool HasGun = false;
        public bool ChestBeam = false;
        GameObject SpriteLightFlash;
        public Collider2D objectCollider;
        bool adding = false;
        public bool FlameThrower = false;
        public Sprite OGLimbSprite;

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.relativeVelocity.magnitude > 3 && adding == false)
            {
                if (collision.collider.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    foreach (var Limb in limb.Person.Limbs)
                    {
                        if (Limb.GetComponent<ThrusterHaver>() || Limb.GetComponent<BlasterBehaviour>() || Limb.GetComponent<MK24Holder>())
                        {
                            if (!Limb.GetComponent<SuitBeh>())
                            {
                                return;
                            }
                        }
                    }
                    foreach (var limbs in limb.Person.Limbs)
                    {
                        if (limbs.name == LimbName && !limbs.GetComponent<SuitBeh>())
                        {
                            AttachToTarget(limbs.gameObject);
                        }
                    }
                }
            }
        }

        private void AttachToTarget(GameObject target)
        {
            adding = true;
            target.AddComponent<SuitBeh>();
            StartCoroutine(PlaySound(Mod.SuitUp));
            OGLimbSprite = target.GetComponent<SpriteRenderer>().sprite;
            target.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(target.GetComponent<SpriteRenderer>().sprite, GetComponent<SpriteRenderer>().sprite, target.GetComponent<SpriteRenderer>().material, false, true);
            target.GetComponent<PhysicalBehaviour>().RefreshOutline();
            target.GetComponent<PhysicalBehaviour>().Properties = GetComponent<PhysicalBehaviour>().Properties;
            target.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = true;
            target.GetComponent<LimbBehaviour>().ImmuneToDamage = true;
            if (ThrusterOne)
            {
                target.AddComponent<ThrusterHaver>().person = target.GetComponent<LimbBehaviour>().Person;
                target.GetComponent<ThrusterHaver>().ThrustColor = Color.white;
                target.GetComponent<ThrusterHaver>().ThrustColor2 = Color.white;
            }
            if (HasGun)
            {
                BlasterGiver(target.GetComponent<LimbBehaviour>());
            }
            if (ChestBeam)
            {
                ChestBlaster(target.GetComponent<LimbBehaviour>());
            }
            if(FlameThrower)
            {
                target.gameObject.AddComponent<FirebenderAbility>().Activate(target.GetComponent<LimbBehaviour>());
            }

            ContextMenuButton RemovePerson = new ContextMenuButton("Remove Armor", "Remove Armor", "Remove Armor", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                {

                    target.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(target.GetComponent<SpriteRenderer>().sprite, OGLimbSprite, target.GetComponent<SpriteRenderer>().material, false, true);
                    target.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    target.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
                    target.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = false;
                    target.GetComponent<LimbBehaviour>().ImmuneToDamage = false;
                    var limb = target;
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
                    if (limb.GetComponent<SuitBeh>())
                    {
                        Destroy(limb.GetComponent<SuitBeh>());
                    }
                    if (limb.GetComponent<FirebenderAbility>())
                    {
                        Destroy(limb.GetComponent<FlamethrowerBehaviour>());
                        Destroy(limb.GetComponent<FirebenderAbility>());
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    if(limb.TryGetComponent<FirebenderAbility>(out var flame))
                    {
                        Destroy(flame);
                    }

                    if(limb.TryGetComponent<ThrusterHaver>(out var thruster))
                    {
                        if(thruster.InFlight)
                        {
                            thruster.StopThrusting();
                        }
                        Destroy(thruster);
                    }
                }
                )
            });

            target.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

            gameObject.SetActive(false);
        }

        public void ChestBlaster(LimbBehaviour limb)
        {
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
            var target = limb.gameObject;
            var TargetPerson = limb.Person;
            var blaster = target.AddComponent<BlasterBehaviour>();
            var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
            if (TargetPerson.transform.localScale.x > 0)
            {
                blaster.barrelDirection = Vector2.right;
                blaster.barrelPosition = new Vector2(0.2f, 0);
            }
            else
            {
                blaster.barrelDirection = Vector2.right;
                blaster.barrelPosition = new Vector2(0.2f, 0);
            }
            var audiosource = target.AddComponent<AudioSource>();
            audiosource.volume = 0.5f;
            audiosource.spatialBlend = 1;
            blaster.blasterSoundSource = audiosource;
            blaster.Recoil = 1;
            blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

            Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);
            var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
            muzzleflash.transform.parent = limb.transform;
            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
            muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
            if (limb.Person.transform.localScale.x < 0)
            {
                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
            }
            blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
            blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
            List<AudioClip> clips = new List<AudioClip>();
            clips.Add(Mod.ArcBlast2);
            blaster.Clips = clips.ToArray();

            if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
            }

            target.AddComponent<AudioSourceTimeScaleBehaviour>();
        }

        public void BlasterGiver(LimbBehaviour limb)
        {
            var TargetPerson = limb.Person;
            var blaster = limb.gameObject.AddComponent<BlasterBehaviour>();
            var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
            var target = limb.gameObject;
            blaster.barrelDirection = Vector2.down;
            if (TargetPerson.transform.localScale.x > 0)
            {
                blaster.barrelPosition = new Vector2(0f, -0.25f);
            }
            else
            {
                blaster.barrelPosition = new Vector2(0f, -0.25f);
            }

            var audiosource = target.AddComponent<AudioSource>();
            audiosource.volume = 0.5f;
            audiosource.spatialBlend = 1;

            if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                target.AddComponent<AudioSourceTimeScaleBehaviour>();
            }
            else
            {
                Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                target.AddComponent<AudioSourceTimeScaleBehaviour>();
            }
            blaster.blasterSoundSource = audiosource;
            blaster.Recoil = 1;

            blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
            blaster.Bolt.GetComponent<TrailRenderer>().startColor = Color.white;
            blaster.Bolt.GetComponent<TrailRenderer>().endColor = Color.white;
            var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
            muzzleflash.transform.parent = limb.transform;
            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
            muzzleflash.transform.localPosition = new Vector2(0f, -0.3f);
            if (limb.GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
            {
                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
            }
            blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

            blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
            List<AudioClip> clips = new List<AudioClip>();

            clips.Add(Mod.ArcBlast);

            blaster.Clips = clips.ToArray();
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

    public class FirebenderAbility : MonoBehaviour, Messages.IUseContinuous
    {
        public FlamethrowerBehaviour flame;
        public Transform pos;


        public void UseContinuous(ActivationPropagation activation)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up, 5);

            if (hit.collider.GetComponent<PhysicalBehaviour>())
            {
                hit.collider.GetComponent<PhysicalBehaviour>().Ignite();
            }
        }

        public void Activate(LimbBehaviour limb)
        {
            ModAPI.Notify("Ability Activated!");

            flame = limb.gameObject.AddComponent<FlamethrowerBehaviour>();
            GameObject flamethrowerPrefab = ModAPI.FindSpawnable("Flamethrower").Prefab;
            FlamethrowerBehaviour prefabFlame = flamethrowerPrefab.GetComponent<FlamethrowerBehaviour>();

            flame.particlePrefab = prefabFlame.particlePrefab;
            flame.Effect = FlamethrowerBehaviour.SprayEffect.Ignite;
            flame.Point = limb.transform.position;
            flame.Range = prefabFlame.Range;
            flame.Angle = 0;
            flame.RayCount = prefabFlame.RayCount;
            flame.LayerMask = prefabFlame.LayerMask;
            flame.IgnitionSound = prefabFlame.IgnitionSound;
            var sound = limb.gameObject.AddComponent<AudioSource>();
            sound.spatialBlend = 1;
            sound.volume = 2f;
            sound.loop = true;
            limb.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            flame.IgnitionSource = sound;
            limb.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            GameObject muzzle = new GameObject("Muzzle");
            muzzle.transform.parent = limb.transform;
            muzzle.transform.position = limb.transform.position + -limb.transform.up * 0.25f;
            if (limb.Person.transform.localScale.x > 0)
            {
                muzzle.transform.localRotation = Quaternion.Euler(0, 0, -90);
            }
            else
            {
                muzzle.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }

            flame.Muzzle = muzzle.transform;
        }
    }

    public class SuitCase : MonoBehaviour, Messages.IUse
    {
        public bool Opened;
        bool transforming;
        PersonBehaviour Human;
        public List<Sprite> armorSprites;
        public Sprite open;
        public Sprite close;

        Sprite Head;
        Sprite UpperBody;
        Sprite MiddleBody;
        Sprite LowerBody;
        Sprite UpperLegFront;
        Sprite UpperLeg;
        Sprite LowerLegFront;
        Sprite LowerLeg;
        Sprite FootFront;
        Sprite Foot;
        Sprite UpperArmFront;
        Sprite UpperArm;
        Sprite LowerArmFront;
        Sprite LowerArm;

        public void Use(ActivationPropagation activation)
        {
            if (Opened == false && !transforming)
            {
                Transform closestLimb;

                Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 3);

                Collider2D[] limbs = colliders.Where(c => c.GetComponent<LimbBehaviour>() != null).ToArray();

                if (limbs.Length == 0)
                {
                    closestLimb = null;
                    return;
                }

                closestLimb = limbs
                    .Select(c => c.transform)
                    .OrderBy(t => Vector2.Distance(transform.position, t.position))
                    .FirstOrDefault();

                if (closestLimb != null)
                {
                    if (closestLimb.GetComponent<SpriteMergerAnimator>() || closestLimb.GetComponent<ThrusterHaver>() || closestLimb.GetComponent<BlasterBehaviour>() || closestLimb.GetComponent<LimbBehaviour>().Person.GetComponent<Mark85>() || closestLimb.GetComponent<LimbBehaviour>().Person.GetComponent<Superior>())
                    {
                        return;
                    }

                    Opened = true;
                    transforming = true;
                    GetComponent<SpriteRenderer>().sprite = open;

                    Human = closestLimb.GetComponent<LimbBehaviour>().Person;

                    StartCoroutine(Transformation());
                }
            }else if (Opened && !transforming)
            {
                Opened = false;
                transforming = true;
                GetComponent<SpriteRenderer>().sprite = close;

                StartCoroutine(UnTransformation());
            }
        }

        public IEnumerator Transformation()
        {
            StartCoroutine(PlaySound(Mod.SuitUp));
            Head = Human.Limbs[0].GetComponent<SpriteRenderer>().sprite;
            UpperBody = Human.Limbs[1].GetComponent<SpriteRenderer>().sprite;
            MiddleBody = Human.Limbs[2].GetComponent<SpriteRenderer>().sprite;
            LowerBody = Human.Limbs[3].GetComponent<SpriteRenderer>().sprite;
            UpperLegFront = Human.Limbs[4].GetComponent<SpriteRenderer>().sprite;
            LowerLegFront = Human.Limbs[5].GetComponent<SpriteRenderer>().sprite;
            FootFront = Human.Limbs[6].GetComponent<SpriteRenderer>().sprite;
            UpperLeg = Human.Limbs[7].GetComponent<SpriteRenderer>().sprite;
            LowerLeg = Human.Limbs[8].GetComponent<SpriteRenderer>().sprite;
            Foot = Human.Limbs[9].GetComponent<SpriteRenderer>().sprite;
            UpperArmFront = Human.Limbs[10].GetComponent<SpriteRenderer>().sprite;
            LowerArmFront = Human.Limbs[11].GetComponent<SpriteRenderer>().sprite;
            UpperArm = Human.Limbs[12].GetComponent<SpriteRenderer>().sprite;
            LowerArm = Human.Limbs[13].GetComponent<SpriteRenderer>().sprite;
            foreach (var sprite in armorSprites)
            {

                if (sprite.name == "UpperBody")
                {
                    Human.Limbs[1].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[1].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[1].GetComponent<SpriteRenderer>().material, false, true);
                    ChestBlaster(Human.Limbs[1]);
                }
                Human.Limbs[1].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                if (sprite.name == "MiddleBody")
                {
                    Human.Limbs[2].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[2].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[2].GetComponent<SpriteRenderer>().material, false, true);
                }
                Human.Limbs[2].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
            }
            yield return new WaitForSeconds(1);

            StartCoroutine(PlaySound(Mod.SuitUp));
            foreach (var sprite in armorSprites)
            {
                if (sprite.name == "Head")
                {
                    Human.Limbs[0].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[0].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[0].GetComponent<SpriteRenderer>().material, false, true);
                }
                Human.Limbs[0].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                if (sprite.name == "LowerBody")
                {
                    Human.Limbs[3].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[3].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[3].GetComponent<SpriteRenderer>().material, false, true);
                }
                Human.Limbs[3].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
            }
            yield return new WaitForSeconds(1);
            StartCoroutine(PlaySound(Mod.SuitUp));
            foreach (var sprite in armorSprites)
            {
                if (sprite.name == "UpperLeg")
                {
                    Human.Limbs[4].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[4].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[4].GetComponent<SpriteRenderer>().material, false, true);
                    Human.Limbs[4].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                    Human.Limbs[7].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[7].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[7].GetComponent<SpriteRenderer>().material, false, true);
                    Human.Limbs[7].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                }

                if (sprite.name == "UpperArm")
                {
                    Human.Limbs[10].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[10].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[10].GetComponent<SpriteRenderer>().material, false, true);
                    Human.Limbs[10].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                    Human.Limbs[12].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[12].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[12].GetComponent<SpriteRenderer>().material, false, true);
                    Human.Limbs[12].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                }
            }
            yield return new WaitForSeconds(1);
            StartCoroutine(PlaySound(Mod.SuitUp));
            foreach (var sprite in armorSprites)
            {
                if (sprite.name == "LowerLeg")
                {
                    Human.Limbs[5].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[5].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[5].GetComponent<SpriteRenderer>().material, false, true);
                    Human.Limbs[5].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                    Human.Limbs[8].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[8].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[8].GetComponent<SpriteRenderer>().material, false, true);
                    Human.Limbs[8].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                }

                if (sprite.name == "Foot")
                {
                    Human.Limbs[6].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[6].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[6].GetComponent<SpriteRenderer>().material, false, true);
                    Human.Limbs[6].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                    Human.Limbs[9].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[9].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[9].GetComponent<SpriteRenderer>().material, false, true);
                    Human.Limbs[9].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                    if(!Human.Limbs[6].gameObject.GetComponent<ThrusterHaver>())
                        Human.Limbs[6].gameObject.AddComponent<ThrusterHaver>().person = Human;
                    if (!Human.Limbs[9].gameObject.GetComponent<ThrusterHaver>())
                        Human.Limbs[9].gameObject.AddComponent<ThrusterHaver>().person = Human;
                }

                if (sprite.name == "LowerArm")
                {
                    Human.Limbs[11].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[11].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[11].GetComponent<SpriteRenderer>().material, false, true);
                    Human.Limbs[11].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                    Human.Limbs[13].GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Human.Limbs[13].GetComponent<SpriteRenderer>().sprite, sprite, Human.Limbs[13].GetComponent<SpriteRenderer>().material, false, true);
                    Human.Limbs[13].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                    BlasterGiver(Human.Limbs[11]);
                    BlasterGiver(Human.Limbs[13]);
                }
            }

            foreach (var limb in Human.Limbs)
            {
                limb.PhysicalBehaviour.RefreshOutline();
                limb.ImmuneToDamage = true;
                limb.CirculationBehaviour.ImmuneToDamage = true;
            }

            transforming = false;
        }

        public IEnumerator UnTransformation()
        {
            StartCoroutine(PlaySound(Mod.SuitUp));

            Human.Limbs[5].GetComponent<SpriteRenderer>().sprite = LowerLegFront;
            Human.Limbs[5].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            Human.Limbs[6].GetComponent<SpriteRenderer>().sprite = FootFront;
            Human.Limbs[6].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            Human.Limbs[8].GetComponent<SpriteRenderer>().sprite = LowerLeg;
            Human.Limbs[8].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            Human.Limbs[9].GetComponent<SpriteRenderer>().sprite = Foot;
            Human.Limbs[9].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            Human.Limbs[11].GetComponent<SpriteRenderer>().sprite = LowerArmFront;
            Human.Limbs[11].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            Human.Limbs[13].GetComponent<SpriteRenderer>().sprite = LowerArm;
            Human.Limbs[13].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

            Destroy(Human.Limbs[11].GetComponent<BlasterBehaviour>().Muzzleflash.gameObject);
            Destroy(Human.Limbs[11].GetComponent<BlasterBehaviour>().blasterSoundSource);
            Destroy(Human.Limbs[11].GetComponent<BlasterBehaviour>());
            Destroy(Human.Limbs[11].GetComponent<AudioSourceTimeScaleBehaviour>());
            Destroy(Human.Limbs[11].GetComponent<AudioDistortionFilter>());

            Destroy(Human.Limbs[13].GetComponent<BlasterBehaviour>().Muzzleflash.gameObject);
            Destroy(Human.Limbs[13].GetComponent<BlasterBehaviour>().blasterSoundSource);
            Destroy(Human.Limbs[13].GetComponent<BlasterBehaviour>());
            Destroy(Human.Limbs[13].GetComponent<AudioSourceTimeScaleBehaviour>());
            Destroy(Human.Limbs[13].GetComponent<AudioDistortionFilter>());
            if(Human.Limbs[9].GetComponent<ThrusterHaver>().InFlight)
                Human.Limbs[9].GetComponent<ThrusterHaver>().StopThrusting();

            Destroy(Human.Limbs[9].GetComponent<ThrusterHaver>());
            Destroy(Human.Limbs[6].GetComponent<ThrusterHaver>());

            yield return new WaitForSeconds(1);

            StartCoroutine(PlaySound(Mod.SuitUp));


            Human.Limbs[4].GetComponent<SpriteRenderer>().sprite = UpperLegFront;
            Human.Limbs[4].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            Human.Limbs[7].GetComponent<SpriteRenderer>().sprite = UpperLeg;
            Human.Limbs[7].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            Human.Limbs[10].GetComponent<SpriteRenderer>().sprite = UpperArmFront;
            Human.Limbs[10].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            Human.Limbs[12].GetComponent<SpriteRenderer>().sprite = UpperArm;
            Human.Limbs[12].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            yield return new WaitForSeconds(1);
            StartCoroutine(PlaySound(Mod.SuitUp));

            Human.Limbs[3].GetComponent<SpriteRenderer>().sprite = LowerBody;
            Human.Limbs[3].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            Human.Limbs[0].GetComponent<SpriteRenderer>().sprite = Head;
            Human.Limbs[0].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            yield return new WaitForSeconds(1);
            StartCoroutine(PlaySound(Mod.SuitUp));

            Human.Limbs[1].GetComponent<SpriteRenderer>().sprite = UpperBody;
            Human.Limbs[1].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
            Human.Limbs[2].GetComponent<SpriteRenderer>().sprite = MiddleBody;
            Human.Limbs[2].PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

            Destroy(Human.Limbs[1].GetComponent<BlasterBehaviour>().Muzzleflash.gameObject);
            Destroy(Human.Limbs[1].GetComponent<BlasterBehaviour>().blasterSoundSource);
            Destroy(Human.Limbs[1].GetComponent<BlasterBehaviour>());
            Destroy(Human.Limbs[1].GetComponent<AudioSourceTimeScaleBehaviour>());
            Destroy(Human.Limbs[1].GetComponent<AudioDistortionFilter>());
            foreach (var limb in Human.Limbs)
            {
                limb.ImmuneToDamage = false;
                limb.CirculationBehaviour.ImmuneToDamage = false;
                limb.PhysicalBehaviour.RefreshOutline();
            }
            Human = null;
            transforming = false;
        }

        public void ChestBlaster(LimbBehaviour limb)
        {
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
            var target = limb.gameObject;
            var TargetPerson = limb.Person;
            var blaster = target.AddComponent<BlasterBehaviour>();
            var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
            if (TargetPerson.transform.localScale.x > 0)
            {
                blaster.barrelDirection = Vector2.right;
                blaster.barrelPosition = new Vector2(0.2f, 0);
            }
            else
            {
                blaster.barrelDirection = Vector2.right;
                blaster.barrelPosition = new Vector2(0.2f, 0);
            }
            var audiosource = target.AddComponent<AudioSource>();
            audiosource.volume = 0.5f;
            audiosource.spatialBlend = 1;
            blaster.blasterSoundSource = audiosource;
            blaster.Recoil = 1;
            blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

            Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);
            var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
            muzzleflash.transform.parent = limb.transform;
            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
            muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
            if (limb.Person.transform.localScale.x < 0)
            {
                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
            }
            blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
            blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
            List<AudioClip> clips = new List<AudioClip>();
            clips.Add(Mod.ArcBlast2);
            blaster.Clips = clips.ToArray();

            if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
            }

            target.AddComponent<AudioSourceTimeScaleBehaviour>();
        }

        public void BlasterGiver(LimbBehaviour limb)
        {
            var TargetPerson = limb.Person;
            var blaster = limb.gameObject.AddComponent<BlasterBehaviour>();
            var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
            var target = limb.gameObject;
            blaster.barrelDirection = Vector2.down;
            if (TargetPerson.transform.localScale.x > 0)
            {
                blaster.barrelPosition = new Vector2(0f, -0.25f);
            }
            else
            {
                blaster.barrelPosition = new Vector2(0f, -0.25f);
            }

            var audiosource = target.AddComponent<AudioSource>();
            audiosource.volume = 0.5f;
            audiosource.spatialBlend = 1;

            if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                target.AddComponent<AudioSourceTimeScaleBehaviour>();
            }
            else
            {
                Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                target.AddComponent<AudioSourceTimeScaleBehaviour>();
            }
            blaster.blasterSoundSource = audiosource;
            blaster.Recoil = 1;

            blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

            var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
            muzzleflash.transform.parent = limb.transform;
            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
            muzzleflash.transform.localPosition = new Vector2(0f, -0.3f);
            if (limb.GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
            {
                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
            }
            blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

            blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
            blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
            List<AudioClip> clips = new List<AudioClip>();

            clips.Add(Mod.ArcBlast);

            blaster.Clips = clips.ToArray();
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

    public class NoCol : MonoBehaviour
    {
        public PersonBehaviour person;

        public void FixedUpdate()
        {
            foreach (var limb in person.Limbs)
            {
                Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), GetComponent<Collider2D>());
            }
        }
    }

    public class ClothingBehaviour : MonoBehaviour
    {
        public List<Sprite> clothingSprites;
        bool startedcol;
        public bool Wrap;
        public bool OnlyOverlay = false;
        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.GetComponent<LimbBehaviour>() && !startedcol)
            {
                startedcol = true;

                Sprite HeadSprite = GetSpriteByName("Head");
                Sprite UpperBodySprite = GetSpriteByName("UpperBody");
                Sprite MiddleBodySprite = GetSpriteByName("MiddleBody");
                Sprite LowerBodySprite = GetSpriteByName("LowerBody");
                Sprite UpperArmSprite = GetSpriteByName("UpperArm");
                Sprite LowerArmSprite = GetSpriteByName("LowerArm");
                Sprite UpperLegSprite = GetSpriteByName("UpperLeg");
                Sprite LowerLegSprite = GetSpriteByName("LowerLeg");
                Sprite FootSprite = GetSpriteByName("Foot");

                Timtam.MakeCustomSkin(
                    col.gameObject.GetComponent<LimbBehaviour>().Person, clothingSprites, Wrap, OnlyOverlay
                );

                Destroy(gameObject);
            }
        }

        private Sprite GetSpriteByName(string name)
        {
            foreach (var sprite in clothingSprites)
            {
                if (sprite.name == name)
                {
                    return sprite;
                }
            }
            return null;
        }

    }

    public class EnterableArmorBehaviour : MonoBehaviour
    {

        public PersonBehaviour Human;
        public bool SomeoneIsInside = false;
        public bool SentaryMode = false;
        public bool Opened;
        public SpriteRenderer Head;
        public Sprite overlayHead;
        public Sprite normHead;
        JointMotor2D LockJoint;
        JointMotor2D LockJoint2;

        public void Start()
        {
            Update();
            LockJoint = new JointMotor2D { maxMotorTorque = 100000 };
            LockJoint2 = new JointMotor2D { maxMotorTorque = 0 };
            ContextMenuButton RemovePerson3 = new ContextMenuButton("Remove From Suit", "Remove From Suit", "Remove From Suit", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        ExitSuit();
                    }
                )
            });

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson3);

            ContextMenuButton RemovePerson4 = new ContextMenuButton("Toggle Sentary Mode", "Toggle Sentary Mode", "Toggle Sentary Mode", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(!SomeoneIsInside)
                        {
                            if(SentaryMode)
                            {
                                SentaryMode = false;
                            }else
                            {
                                SentaryMode = true;
                            }
                            
                        }
                    }
                )
            });

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson4);

            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson3);

            ContextMenuButton ToggleHelm = new ContextMenuButton("Toggle Helmet", "Toggle Helmet", "Toggle Helmet", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(!SomeoneIsInside)
                        {
                            if(Opened)
                            {
                                Head.sprite = normHead;
                                Opened = false;
                            }else
                            {
                                Head.sprite = overlayHead;
                                Opened = true;
                            }
                        }else
                        {
                            if(Opened)
                            {
                                Head.sprite = normHead;
                                foreach (SpriteRenderer ren in Head.GetComponentsInChildren<SpriteRenderer>())
                                {
                                    if(ren.gameObject != Head.gameObject)
                                        ren.color = new Color(0, 0, 0, 0);
                                }
                                Opened = false;
                            }else
                            {
                                Head.sprite = Human.Limbs[0].GetComponent<SpriteRenderer>().sprite;
                                foreach (SpriteRenderer ren in Head.GetComponentsInChildren<SpriteRenderer>())
                                {
                                    ren.color = Color.white;
                                }
                                Opened = true;
                            }
                        }
                    }
                )
            });

            GetComponent<LimbBehaviour>().Person.Limbs[0].GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(ToggleHelm);
        }

        public void Update()
        {
            if (SomeoneIsInside && Human == null)
            {
                SomeoneIsInside = false;
            }

            if (SomeoneIsInside && Human != null && SentaryMode)
            {
                SentaryMode = false;
            }

            if (Human != null && Opened)
            {
                foreach (SpriteRenderer ren in Head.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (ren != null && ren.gameObject != Head.gameObject)
                    {
                        ren.color = Color.white;
                    }

                }
            }

            if (SomeoneIsInside || SomeoneIsInside == false && SentaryMode)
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
            else
            {
                foreach (SpriteRenderer ren in Head.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (ren != null && ren.gameObject != Head.gameObject)
                    {
                        ren.color = new Color(0, 0, 0, 0);
                    }
                }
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
        }

        public void ExitSuit()
        {
            if (SomeoneIsInside)
            {
                Human.gameObject.SetActive(true); StartCoroutine(PlaySound(Mod.SuitUp));

                var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

                foreach (var status in limbStatusObjects)
                {
                    foreach (var limb in Human.Limbs)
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
                StartCoroutine(DisableColliders(Human, GetComponent<LimbBehaviour>().Person, 4f));
                foreach (var limb in Human.Limbs)
                {
                    foreach (var limb2 in Human.Limbs)
                    {
                        Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), limb2.GetComponent<Collider2D>(), true);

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

                foreach (SpriteRenderer ren in Head.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (ren != null && ren.gameObject != Head.gameObject)
                        Destroy(ren.gameObject);
                }
                if (Opened)
                {
                    Head.sprite = overlayHead;
                }
                else
                {
                    Head.sprite = normHead;
                }
                Human = null;
                SomeoneIsInside = false;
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
                        StartCoroutine(PlaySound(Mod.SuitUp));
                        collision.gameObject.GetComponent<LimbBehaviour>().Person.gameObject.SetActive(false);
                        Human = collision.gameObject.GetComponent<LimbBehaviour>().Person;
                        if(Opened)
                            Head.sprite = collision.gameObject.GetComponent<LimbBehaviour>().Person.Limbs[0].GetComponent<SpriteRenderer>().sprite;

                        SomeoneIsInside = true;
                        SentaryMode = false;

                        var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

                        foreach (var status in limbStatusObjects)
                        {
                            foreach (var limb in Human.Limbs)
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

                        foreach (var limb in collision.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            if (limb.name == "Head")
                            {
                                GameObject thing2 = new GameObject("Accessory");
                                thing2.AddComponent<SpriteRenderer>().sprite = overlayHead;

                                thing2.GetComponent<SpriteRenderer>().sortingOrder = Head.sortingOrder + 1;
                                thing2.GetComponent<SpriteRenderer>().sortingLayerName = Head.sortingLayerName;
                                thing2.transform.parent = Head.transform;
                                thing2.transform.localPosition = Vector2.zero;
                                thing2.transform.localRotation = Quaternion.identity;
                                thing2.transform.localScale = Vector2.one;

                                foreach (SpriteRenderer ren in limb.GetComponentsInChildren<SpriteRenderer>())
                                {
                                    if (ren.gameObject != limb.gameObject)
                                    {
                                        GameObject thing = new GameObject("Accessory");
                                        thing.AddComponent<SpriteRenderer>().sprite = ren.sprite;
                                        thing.GetComponent<SpriteRenderer>().sortingLayerName = ren.sortingLayerName;
                                        if (limb.GetComponent<SpriteRenderer>().sortingOrder > ren.sortingOrder)
                                        {
                                            thing.GetComponent<SpriteRenderer>().sortingOrder = Head.sortingOrder - 1;
                                        }
                                        else
                                        {
                                            thing.GetComponent<SpriteRenderer>().sortingOrder = Head.sortingOrder + 1;
                                        }

                                        thing.transform.parent = Head.transform;
                                        thing.transform.localPosition = Vector2.zero;
                                        thing.transform.localRotation = Quaternion.identity;
                                        thing.transform.localScale = Vector2.one;
                                    }
                                }
                            }

                            if (limb.HasJoint)
                            {
                                limb.Joint.autoConfigureConnectedAnchor = false;
                            }
                        }
                    }
                }
            }

        }

        IEnumerator DisableColliders(PersonBehaviour Hum1, PersonBehaviour Hum2, float forhowlong)
        {
            List<Collider2D> collidersToIgnore = new List<Collider2D>();

            foreach (var limb in Hum1.Limbs)
            {
                foreach (var limb2 in Hum2.Limbs)
                {
                    Collider2D collider1 = limb.GetComponent<Collider2D>();
                    Collider2D collider2 = limb2.GetComponent<Collider2D>();

                    Physics2D.IgnoreCollision(collider1, collider2, true);

                    collidersToIgnore.Add(collider1);
                    collidersToIgnore.Add(collider2);
                }
            }

            yield return new WaitForSeconds(forhowlong);

            foreach (var limb in Hum1.Limbs)
            {
                foreach (var limb2 in Hum2.Limbs)
                {
                    Collider2D collider1 = limb.GetComponent<Collider2D>();
                    Collider2D collider2 = limb2.GetComponent<Collider2D>();

                    Physics2D.IgnoreCollision(collider1, collider2, false);
                }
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

        public void EnterSuit(GameObject collision)
        {

            if (collision.gameObject.GetComponent<LimbBehaviour>() && !SomeoneIsInside)
            {
                if (collision.gameObject.GetComponent<LimbBehaviour>().SpeciesIdentity != "Android")
                {
                    if (collision.gameObject.GetComponent<LimbBehaviour>().Person.IsAlive())
                    {
                        StartCoroutine(PlaySound(Mod.SuitUp));
                        collision.gameObject.GetComponent<LimbBehaviour>().Person.gameObject.SetActive(false);
                        Human = collision.gameObject.GetComponent<LimbBehaviour>().Person;
                        Head.sprite = collision.gameObject.GetComponent<LimbBehaviour>().Person.Limbs[0].GetComponent<SpriteRenderer>().sprite;
                        SomeoneIsInside = true;
                        SentaryMode = false;

                        var limbStatusObjects = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Limb status(Clone)");

                        foreach (var status in limbStatusObjects)
                        {
                            foreach (var limb in Human.Limbs)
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

                        foreach (var limb in collision.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            if (limb.name == "Head")
                            {
                                foreach (SpriteRenderer ren in limb.GetComponentsInChildren<SpriteRenderer>())
                                {
                                    if (ren.gameObject != limb.gameObject)
                                    {
                                        GameObject thing = new GameObject("Accessory");
                                        thing.AddComponent<SpriteRenderer>().sprite = ren.sprite;
                                        if (limb.GetComponent<SpriteRenderer>().sortingOrder > ren.sortingOrder)
                                        {
                                            thing.GetComponent<SpriteRenderer>().sortingOrder = Head.sortingOrder - 1;
                                        }
                                        else
                                        {
                                            thing.GetComponent<SpriteRenderer>().sortingOrder = Head.sortingOrder + 1;
                                        }

                                        thing.transform.parent = Head.transform;
                                        thing.transform.localPosition = Vector2.zero;
                                        thing.transform.localRotation = Quaternion.identity;
                                        thing.transform.localScale = Vector2.one;
                                    }
                                }
                            }
                        }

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

        }

    }

    public class SuperMass : MonoBehaviour
    {
        public float Mass = 4;
        public PersonBehaviour person;

        public void FixedUpdate()
        {
            foreach (var limb in person.Limbs)
            {
                if(limb.GetComponent<Rigidbody2D>().mass != Mass && limb.name != "Head")
                    limb.GetComponent<Rigidbody2D>().mass = Mass;
            }
        }

    }

    public class SuperPunch : MonoBehaviour
    {
        bool works = true;
        void OnDisable()
        {
            works = false;
        }

        void OnEnable()
        {
            works = true;
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            Vector2 relativeVelocity = collision.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * 5;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 6 && works == true)
            {
                Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - collision.rigidbody.position).normalized;

                float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                if (dotProduct > 0)
                {
                    collision.gameObject.GetComponent<Rigidbody2D>().velocity = -relativeVelocity.normalized * impactStrength;
                    CameraShakeBehaviour.main.Shake(5, base.transform.position);
                }

            }
        }
    }

    public class ChargeBeam : MonoBehaviour, Messages.IUse
    {
        public PersonBehaviour person;

        AudioSource Source;
        bool doingTransition;
        bool Lasering;

        RaycastHit2D hit;
        LineRenderer line;
        GameObject RaycastPoint;
        GameObject RaycastPoint2;
        public float blastRadius = 20f;
        public float maxForce = 5f;
        public float crushRadius = 5f;

        public void Start()
        {
            line = gameObject.GetOrAddComponent<LineRenderer>();
            line.startColor = Color.yellow;
            line.endColor = Color.yellow;
            line.startWidth = 0.3f;
            line.endWidth = 0.3f;
            line.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("VeryBright"));

            line.material.SetFloat("_GlowIntensity", 0.05f);

            line.material.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            line.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
            line.sortingLayerID = gameObject.GetComponent<SpriteRenderer>().sortingLayerID;
            line.positionCount = 2;
            line.enabled = false;
            Source = gameObject.AddComponent<AudioSource>();
            Source.loop = true;
            Source.clip = Mod.Laser;
            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            RaycastPoint = new GameObject("RaycastPoint");
            RaycastPoint.transform.parent = transform;
            RaycastPoint.transform.localPosition = new Vector2(ModAPI.PixelSize * 3, ModAPI.PixelSize * -11);
            RaycastPoint.transform.localRotation = Quaternion.Euler(0, 0, -80);
            RaycastPoint2 = new GameObject("RaycastPoint2");
            RaycastPoint2.transform.parent = transform;
            RaycastPoint2.transform.localPosition = new Vector2(ModAPI.PixelSize * 3, ModAPI.PixelSize * -11);
            RaycastPoint2.transform.localRotation = Quaternion.Euler(0, 0, -80);
        }

        public void Use(ActivationPropagation activation)
        {

            if (!person.Braindead)
            {
                if (!doingTransition && !Lasering)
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
            Vector2 hitPoint = hit.point;

            if (Lasering)
            {
                if (hit.collider != null)
                {
                    ModAPI.CreateParticleEffect("BigZap", hit.point);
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

    public class SuperiorNanoBlade : MonoBehaviour
    {
        public bool usingBlade = false;
        public Sprite OGArmSprite;
        public Vector2 OGBoxColliderSize;
        public Superior mark85;
        PhysicalProperties stabhandproperties;

        public void Update()
        {
            if (!usingBlade)
            {
                if (GetComponent<RepulsorCannons>())
                {
                    if (!GetComponent<RepulsorCannons>().usingCannon)
                    {
                        OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                    }
                }
                if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                {
                    OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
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

        public void Unblade()
        {
            if (usingBlade)
            {
                gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                gameObject.GetComponent<PhysicalBehaviour>().Properties = GetComponent<LimbBehaviour>().Person.Limbs[2].PhysicalBehaviour.Properties;
                gameObject.GetComponent<BoxCollider2D>().size = OGBoxColliderSize;
                gameObject.GetComponent<BoxCollider2D>().offset = Vector2.zero;
                foreach (var blast in GetComponents<BlasterBehaviour>())
                {
                    Destroy(blast.Muzzleflash.gameObject);
                    Destroy(blast.blasterSoundSource);
                    Destroy(blast);
                }

                if (mark85.isIron)
                {
                    var target = gameObject;
                    var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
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
                    muzzleflash.transform.parent = transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }

                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();

                }

                usingBlade = false;
            }
        }

        public void Start()
        {
            OGBoxColliderSize = GetComponent<BoxCollider2D>().size;
            ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nano-Blade", "Toggle Nano-Blade", "Toggle Nano-Blade", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(GetComponent<SpriteMergerAnimator>())
                            return;

                        StartCoroutine(PlaySound(Mod.NanoGunTransform));

                        if(usingBlade)
                        {
                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                            gameObject.GetComponent<PhysicalBehaviour>().Properties = GetComponent<LimbBehaviour>().Person.Limbs[2].PhysicalBehaviour.Properties;
                            gameObject.GetComponent<BoxCollider2D>().size = OGBoxColliderSize;
                            gameObject.GetComponent<BoxCollider2D>().offset = Vector2.zero;
                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            if(mark85.isIron)
                            {
                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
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
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }

                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();

                                clips.Add(Mod.ArcBlast);

                                blaster.Clips = clips.ToArray();

                            }

                            usingBlade = false;
                        }else
                        {

                            if(GetComponent<RepulsorCannons>())
                            {
                                if(GetComponent<RepulsorCannons>().usingCannon)
                                {
                                    GetComponent<RepulsorCannons>().UnCannon();
                                    return;
                                }
                            }

                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, Mod.SuperiorNanoBlade, gameObject.GetComponent<SpriteRenderer>().material, false);
                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            stabhandproperties = ScriptableObject.Instantiate(ModAPI.FindPhysicalProperties("AndroidArmour"));
                            stabhandproperties.Sharp = true;

                            stabhandproperties.SharpAxes = new SharpAxis[]
                            {
                                new SharpAxis(Vector2.down, -0.74f, 1f, true, true)
                            };

                            gameObject.GetComponent<LimbBehaviour>().PhysicalBehaviour.Properties = stabhandproperties;

                            GetComponent<BoxCollider2D>().size = new Vector2(OGBoxColliderSize.x, OGBoxColliderSize.y + OGBoxColliderSize.y);
                            GetComponent<BoxCollider2D>().offset = new Vector2(0, -0.2f);

                            usingBlade = true;
                        }
                    }
                )
            }
            );
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

    }

    public class SuperiorCannons : MonoBehaviour
    {
        public bool usingCannon = false;

        public Sprite OGArmSprite;

        public Superior mark85;

        public void Update()
        {
            if (!usingCannon)
            {
                if (GetComponent<NanoBlade>())
                {
                    if (!GetComponent<NanoBlade>().usingBlade)
                    {
                        if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                        {
                            OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                        }
                    }
                } else if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                {
                    OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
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

        public void UnCannon()
        {
            if (usingCannon)
            {
                gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                foreach (var blast in GetComponents<BlasterBehaviour>())
                {
                    Destroy(blast.Muzzleflash.gameObject);
                    Destroy(blast.blasterSoundSource);
                    Destroy(blast);
                }

                if (mark85.isIron)
                {
                    var target = gameObject;
                    var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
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
                    muzzleflash.transform.parent = transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }

                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();

                }

                usingCannon = false;
            }
        }

        public void Start()
        {
            ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Repulsor Cannon", "Toggle Repulsor Cannon", "Toggle Repulsor Cannon", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(GetComponent<SpriteMergerAnimator>())
                            return;

                        StartCoroutine(PlaySound(Mod.NanoGunTransform));

                        if(usingCannon)
                        {
                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            if(mark85.isIron)
                            {
                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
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
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }

                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();

                                clips.Add(Mod.ArcBlast);

                                blaster.Clips = clips.ToArray();

                            }

                            usingCannon = false;
                        }else
                        {
                            if(GetComponent<NanoBlade>())
                            {
                                if(GetComponent<NanoBlade>().usingBlade)
                                {
                                    GetComponent<NanoBlade>().Unblade();
                                    return;
                                }
                            }

                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, Mod.SuperiorRepulsorCannon, gameObject.GetComponent<SpriteRenderer>().material, false);

                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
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

                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;
                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.1f);
                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }
                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                                Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);


                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();
                                clips.Add(Mod.ArcBlast2);
                                blaster.Clips = clips.ToArray();

                                usingCannon = true;
                        }
                    }
                )
            }
            );
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

    }

    public class RepulsorCannons : MonoBehaviour
    {
        public bool usingCannon = false;

        public Sprite OGArmSprite;

        public Mark85 mark85;

        public void Update()
        {
            if (!usingCannon)
            {
                if (GetComponent<NanoBlade>())
                {
                    if (!GetComponent<NanoBlade>().usingBlade)
                    {
                        if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                        {
                            OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                        }
                    }
                }
                else if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                {
                    OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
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

        public void UnCannon()
        {
            if (usingCannon)
            {
                gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                foreach (var blast in GetComponents<BlasterBehaviour>())
                {
                    Destroy(blast.Muzzleflash.gameObject);
                    Destroy(blast.blasterSoundSource);
                    Destroy(blast);
                }

                if (mark85.isIron)
                {
                    var target = gameObject;
                    var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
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
                    muzzleflash.transform.parent = transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }

                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();

                }

                usingCannon = false;
            }
        }

        public void Start()
        {
            ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Repulsor Cannon", "Toggle Repulsor Cannon", "Toggle Repulsor Cannon", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(GetComponent<SpriteMergerAnimator>())
                            return;

                        StartCoroutine(PlaySound(Mod.NanoGunTransform));

                        if(usingCannon)
                        {
                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            if(mark85.isIron)
                            {
                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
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
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }

                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();

                                clips.Add(Mod.ArcBlast);

                                blaster.Clips = clips.ToArray();

                            }

                            usingCannon = false;
                        }else
                        {
                            if(GetComponent<NanoBlade>())
                            {
                                if(GetComponent<NanoBlade>().usingBlade)
                                {
                                    GetComponent<NanoBlade>().Unblade();
                                    return;
                                }
                            }

                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, Mod.RepulsorCannon, gameObject.GetComponent<SpriteRenderer>().material, false);

                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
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

                                blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;
                                var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.1f);
                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }
                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                                Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);


                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();
                                clips.Add(Mod.ArcBlast2);
                                blaster.Clips = clips.ToArray();

                                usingCannon = true;
                        }
                    }
                )
            }
            );
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

    }

    public class NanoBlade : MonoBehaviour
    {
        public bool usingBlade = false;
        public Sprite OGArmSprite;
        public Vector2 OGBoxColliderSize;
        public Mark85 mark85;
        PhysicalProperties stabhandproperties;

        public void Update()
        {
            if (!usingBlade)
            {
                if (GetComponent<RepulsorCannons>())
                {
                    if (!GetComponent<RepulsorCannons>().usingCannon)
                    {
                        OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                    }
                }
                if (GetComponent<SpriteRenderer>().sprite != OGArmSprite)
                {
                    OGArmSprite = GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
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

        public void Unblade()
        {
            if (usingBlade)
            {
                gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                gameObject.GetComponent<PhysicalBehaviour>().Properties = GetComponent<LimbBehaviour>().Person.Limbs[2].PhysicalBehaviour.Properties;
                gameObject.GetComponent<BoxCollider2D>().size = OGBoxColliderSize;
                gameObject.GetComponent<BoxCollider2D>().offset = Vector2.zero;
                foreach (var blast in GetComponents<BlasterBehaviour>())
                {
                    Destroy(blast.Muzzleflash.gameObject);
                    Destroy(blast.blasterSoundSource);
                    Destroy(blast);
                }

                if (mark85.isIron)
                {
                    var target = gameObject;
                    var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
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
                    muzzleflash.transform.parent = transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }

                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();

                }

                usingBlade = false;
            }
        }

        public void Start()
        {
            OGBoxColliderSize = GetComponent<BoxCollider2D>().size;
            ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nano-Blade", "Toggle Nano-Blade", "Toggle Nano-Blade", new UnityAction[1]
            {
                (UnityAction)
                (() =>
                    {
                        if(GetComponent<SpriteMergerAnimator>())
                            return;

                        StartCoroutine(PlaySound(Mod.NanoGunTransform));

                        if(usingBlade)
                        {
                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, OGArmSprite, gameObject.GetComponent<SpriteRenderer>().material, true);

                            gameObject.GetComponent<PhysicalBehaviour>().Properties = GetComponent<LimbBehaviour>().Person.Limbs[2].PhysicalBehaviour.Properties;
                            gameObject.GetComponent<BoxCollider2D>().size = OGBoxColliderSize;
                            gameObject.GetComponent<BoxCollider2D>().offset = Vector2.zero;
                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            if(mark85.isIron)
                            {
                                var target = gameObject;
                                var TargetPerson = gameObject.GetComponent<LimbBehaviour>().Person;
                                var blaster = target.AddComponent<BlasterBehaviour>();
                                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                blaster.barrelDirection = Vector2.down;
                                if (TargetPerson.transform.localScale.x > 0)
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }
                                else
                                {
                                    blaster.barrelPosition = new Vector2(0f, -0.25f);
                                }

                                var audiosource = target.AddComponent<AudioSource>();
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
                                muzzleflash.transform.parent = transform;
                                muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                muzzleflash.transform.localPosition = new Vector2(0, -0.3f);

                                if(GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                {
                                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                    muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                }

                                blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                List<AudioClip> clips = new List<AudioClip>();

                                clips.Add(Mod.ArcBlast);

                                blaster.Clips = clips.ToArray();

                            }

                            usingBlade = false;
                        }else
                        {

                            if(GetComponent<RepulsorCannons>())
                            {
                                if(GetComponent<RepulsorCannons>().usingCannon)
                                {
                                    GetComponent<RepulsorCannons>().UnCannon();
                                    return;
                                }
                            }

                            gameObject.AddComponent<SpriteMergerAnimator>().Initialize(gameObject.GetComponent<SpriteRenderer>().sprite, Mod.NanoBlade, gameObject.GetComponent<SpriteRenderer>().material, false);
                            foreach(var blast in GetComponents<BlasterBehaviour>())
                            {
                                Destroy(blast.Muzzleflash.gameObject);
                                Destroy(blast.blasterSoundSource);
                                Destroy(blast);
                            }

                            stabhandproperties = ScriptableObject.Instantiate(ModAPI.FindPhysicalProperties("AndroidArmour"));
                            stabhandproperties.Sharp = true;

                            stabhandproperties.SharpAxes = new SharpAxis[]
                            {
                                new SharpAxis(Vector2.down, -0.74f, 1f, true, true)
                            };

                            gameObject.GetComponent<LimbBehaviour>().PhysicalBehaviour.Properties = stabhandproperties;

                            GetComponent<BoxCollider2D>().size = new Vector2(OGBoxColliderSize.x, OGBoxColliderSize.y + OGBoxColliderSize.y);
                            GetComponent<BoxCollider2D>().offset = new Vector2(0, -0.2f);

                            usingBlade = true;
                        }
                    }
                )
            }
            );
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

    }

    public class Superior : MonoBehaviour, Messages.IUse
    {
        public bool isIron = false;
        public bool allowotherpixels = false;
        public Sprite Head;
        public Sprite UpperBody;
        public Sprite MiddleBody;
        public Sprite LowerBody;
        public Sprite UpperArm;
        public Sprite LowerArm;
        public Sprite UpperLeg;
        public Sprite LowerLeg;
        public Sprite Foot;

        public Sprite OGHead;
        public Sprite OGUpperBody;
        public Sprite OGMiddleBody;
        public Sprite OGLowerBody;
        public Sprite OGUpperArm;
        public Sprite OGLowerArm;
        public Sprite OGUpperLeg;
        public Sprite OGLowerLeg;
        public Sprite OGFoot;
        public Sprite OGUpperArmFront;
        public Sprite OGLowerArmFront;
        public Sprite OGUpperLegFront;
        public Sprite OGLowerLegFront;
        public Sprite OGFootFront;

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 1f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

        public void Start()
        {
            StartCoroutine(PlaySound(Mod.NanoTransform));

            foreach (var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.name.Contains("Head") && Head != null)
                {
                    OGHead = limb.GetComponent<SpriteRenderer>().sprite;
                    if (allowotherpixels)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, false);
                    }
                    else
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if(allowotherpixels)
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, false);
                                    }else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    Debug.Log("transforming");
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGHead, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("UpperBody") && UpperBody != null)
                {
                    OGUpperBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);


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

                    var target = limb.gameObject;
                    var TargetPerson = limb.Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                    else
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    if (!target.GetComponent<AudioDistortionFilter>())
                    {
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioDistortionFilter>());
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                    Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);

                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = limb.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();
                    clips.Add(Mod.ArcBlast2);
                    blaster.Clips = clips.ToArray();

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
{
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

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

                                    var target2 = limb.gameObject;
                                    var TargetPerson2 = limb.Person;
                                    var blaster2 = target2.AddComponent<BlasterBehaviour>();
                                    var prefGun2 = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                                    if (TargetPerson2.transform.localScale.x > 0)
                                    {
                                        blaster2.barrelDirection = Vector2.right;
                                        blaster2.barrelPosition = new Vector2(0.2f, 0);
                                    }
                                    else
                                    {
                                        blaster2.barrelDirection = Vector2.right;
                                        blaster2.barrelPosition = new Vector2(0.2f, 0);
                                    }
                                    var audiosource2 = target2.AddComponent<AudioSource>();
                                    audiosource2.volume = 0.5f;
                                    audiosource2.spatialBlend = 1;
                                    if (!target2.GetComponent<AudioDistortionFilter>())
                                    {
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }
                                    else
                                    {
                                        Destroy(target2.GetComponent<AudioDistortionFilter>());
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }

                                    if (!target2.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    else
                                    {
                                        Destroy(target2.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    blaster2.blasterSoundSource = audiosource2;
                                    blaster2.Recoil = 1;

                                    blaster2.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                                    Destroy(blaster2.Bolt.transform.FindChild("glow2").gameObject);

                                    var muzzleflash2 = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                    muzzleflash2.transform.parent = limb.transform;
                                    muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 0);
                                    muzzleflash2.transform.localPosition = new Vector2(0.1f, 0);
                                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                    {
                                        muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 180);
                                        muzzleflash2.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                    }
                                    blaster2.Muzzleflash = muzzleflash2.GetComponent<ParticleSystem>();

                                    blaster2.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                    List<AudioClip> clips2 = new List<AudioClip> { Mod.ArcBlast2 };
                                    blaster2.Clips = clips2.ToArray();

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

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
                        )
});
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                {
                    OGMiddleBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGMiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("LowerBody") && LowerBody != null)
                {
                    OGLowerBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("UpperArm") && UpperArm != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGUpperArmFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGUpperArm = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("LowerArm") && LowerArm != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGLowerArmFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGLowerArm = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                    {
                        Destroy(blast.Muzzleflash.gameObject);
                        Destroy(blast.blasterSoundSource);
                        Destroy(blast);
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    var target = limb.gameObject;
                    var TargetPerson = limb.Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    if (!target.GetComponent<AudioDistortionFilter>())
                    {
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioDistortionFilter>());
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = limb.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0f, -0.3f);
                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();
                    var repuls = limb.gameObject.AddComponent<SuperiorCannons>();
                    repuls.mark85 = this;
                    repuls.OGArmSprite = LowerArm;

                    var repuls2 = limb.gameObject.AddComponent<SuperiorNanoBlade>();
                    repuls2.mark85 = this;
                    repuls2.OGArmSprite = LowerArm;

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if(limb.GetComponent<SuperiorNanoBlade>().usingBlade)
                                    {
                                        limb.GetComponent<SuperiorNanoBlade>().OGArmSprite = LowerArm;
                                        limb.GetComponent<SuperiorNanoBlade>().Unblade();
                                    }else if(limb.GetComponent<SuperiorCannons>().usingCannon)
                                    {
                                        limb.GetComponent<SuperiorCannons>().OGArmSprite = LowerArm;
                                        limb.GetComponent<SuperiorCannons>().UnCannon();
                                    }else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }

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
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                    var target2 = limb.gameObject;
                                    var TargetPerson2 = limb.Person;
                                    var blaster2 = target2.AddComponent<BlasterBehaviour>();
                                    var prefGun2 = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                    blaster2.barrelDirection = Vector2.down;
                                    if (TargetPerson2.transform.localScale.x > 0)
                                    {
                                        blaster2.barrelPosition = new Vector2(0f, -0.25f);
                                    }
                                    else
                                    {
                                        blaster2.barrelPosition = new Vector2(0f, -0.25f);
                                    }

                                    var audiosource2 = target2.AddComponent<AudioSource>();
                                    audiosource2.volume = 0.5f;
                                    audiosource2.spatialBlend = 1;
                                    if (!target2.GetComponent<AudioDistortionFilter>())
                                    {
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }else
                                    {
                                        Destroy(target2.GetComponent<AudioDistortionFilter>());
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }

                                    if (!target2.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }else
                                    {
                                        Destroy(target2.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    blaster2.blasterSoundSource = audiosource2;
                                    blaster2.Recoil = 1;

                                    blaster2.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                                    var muzzleflash2 = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                    muzzleflash2.transform.parent = limb.transform;
                                    muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                    muzzleflash2.transform.localPosition = new Vector2(0f, -0.3f);
                                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                    {
                                        muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                        muzzleflash2.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                    }
                                    blaster2.Muzzleflash = muzzleflash2.GetComponent<ParticleSystem>();

                                    blaster2.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                    List<AudioClip> clips2 = new List<AudioClip> { Mod.ArcBlast };
                                    blaster2.Clips = clips2.ToArray();

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        if(limb.GetComponent<SuperiorNanoBlade>().usingBlade)
                                        {
                                            limb.GetComponent<SuperiorNanoBlade>().OGArmSprite = OGLowerArmFront;
                                            limb.GetComponent<SuperiorNanoBlade>().Unblade();
                                        }else if(limb.GetComponent<SuperiorCannons>().usingCannon)
                                        {
                                            limb.GetComponent<SuperiorCannons>().OGArmSprite = OGLowerArmFront;
                                            limb.GetComponent<SuperiorCannons>().UnCannon();
                                        }else
                                        {
                                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                        }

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
                                    else
                                    {
                                        if(limb.GetComponent<SuperiorNanoBlade>().usingBlade)
                                        {
                                            limb.GetComponent<SuperiorNanoBlade>().OGArmSprite = OGLowerArm;
                                            limb.GetComponent<SuperiorNanoBlade>().Unblade();
                                        }else if(limb.GetComponent<SuperiorCannons>().usingCannon)
                                        {
                                            limb.GetComponent<SuperiorCannons>().OGArmSprite = OGLowerArm;
                                            limb.GetComponent<SuperiorCannons>().UnCannon();
                                        }else
                                        {
                                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                        }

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
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGUpperLegFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGUpperLeg = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGLowerLegFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGLowerLeg = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("Foot") && Foot != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGFootFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGFoot = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                                    limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;
                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFootFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFoot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    if (limb.GetComponent<ThrusterHaver>())
                                    {
                                        foreach (var blast in limb.GetComponents<ThrusterHaver>())
                                        {
                                            if(blast.InFlight)
                                                blast.StopThrusting();

                                            Destroy(blast);
                                        }
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                limb.ImmuneToDamage = true;
                limb.CirculationBehaviour.ImmuneToDamage = true;
                limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
            }
            isIron = true;
        }

        public void Use(ActivationPropagation activation)
        {
            if (!isIron && !GetComponent<SpriteMergerAnimator>())
            {
                StartCoroutine(PlaySound(Mod.NanoTransform));
                foreach (var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                {

                    if (limb.name.Contains("Head") && Head != null)
                    {
                        if (allowotherpixels)
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, false);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("UpperBody") && UpperBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        var target = limb.gameObject;
                        var TargetPerson = limb.Person;
                        foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                        {
                            Destroy(blast.Muzzleflash.gameObject);
                            Destroy(blast.blasterSoundSource);
                            Destroy(blast);
                        }
                        if (limb.GetComponent<AudioDistortionFilter>())
                        {
                            Destroy(GetComponent<AudioDistortionFilter>());
                        }
                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            Destroy(GetComponent<AudioSourceTimeScaleBehaviour>());
                        }
                        var blaster = target.AddComponent<BlasterBehaviour>();
                        var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                        if (TargetPerson.transform.localScale.x > 0)
                        {
                            blaster.barrelDirection = Vector2.right;
                            blaster.barrelPosition = new Vector2(0.2f, 0);
                        }
                        else
                        {
                            blaster.barrelDirection = Vector2.right;
                            blaster.barrelPosition = new Vector2(0.2f, 0);
                        }
                        var audiosource = target.AddComponent<AudioSource>();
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

                        blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                        Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);

                        var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                        muzzleflash.transform.parent = limb.transform;
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                        muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
                        if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                        {
                            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                            muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                        }
                        blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                        blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                        List<AudioClip> clips = new List<AudioClip>();
                        clips.Add(Mod.ArcBlast2);
                        blaster.Clips = clips.ToArray();
                    }
                    else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerBody") && LowerBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperArm") && UpperArm != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerArm") && LowerArm != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        limb.GetComponent<SuperiorNanoBlade>().OGArmSprite = LowerArm;
                        limb.GetComponent<SuperiorNanoBlade>().Unblade();
                        limb.GetComponent<SuperiorCannons>().OGArmSprite = LowerArm;
                        limb.GetComponent<SuperiorCannons>().UnCannon();
                        var target = limb.gameObject;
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

                        var blaster = target.AddComponent<BlasterBehaviour>();
                        var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                        blaster.barrelDirection = Vector2.down;
                        if (TargetPerson.transform.localScale.x > 0)
                        {
                            blaster.barrelPosition = new Vector2(0f, -0.25f);
                        }
                        else
                        {
                            blaster.barrelPosition = new Vector2(0f, -0.25f);
                        }

                        var audiosource = target.AddComponent<AudioSource>();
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
                        if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                        {
                            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                            muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                        }
                        blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                        blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                        List<AudioClip> clips = new List<AudioClip>();

                        clips.Add(Mod.ArcBlast);

                        blaster.Clips = clips.ToArray();

                    }
                    else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("Foot") && Foot != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;
                    }
                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    limb.ImmuneToDamage = true;
                    limb.CirculationBehaviour.ImmuneToDamage = true;
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                }
                isIron = true;
            }
            else if (isIron && !GetComponent<SpriteMergerAnimator>())
            {
                StartCoroutine(PlaySound(Mod.NanoTransform));
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                    {
                        Destroy(blast.Muzzleflash.gameObject);
                        Destroy(blast.blasterSoundSource);
                        Destroy(blast);
                    }
                    if (limb.GetComponent<SuperiorCannons>())
                    {
                        limb.GetComponent<SuperiorCannons>().usingCannon = false;
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    if (limb.GetComponent<AudioDistortionFilter>())
                    {
                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                    }

                    if (limb.GetComponent<ThrusterHaver>())
                    {
                        foreach (var blast in limb.GetComponents<ThrusterHaver>())
                        {
                            if (blast.InFlight)
                                blast.StopThrusting();

                            Destroy(blast);
                        }
                    }

                    if (limb.name.Contains("Head") && Head != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGHead, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperBody") && UpperBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGMiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerBody") && LowerBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperArm") && UpperArm != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("LowerArm") && LowerArm != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        limb.GetComponent<SuperiorNanoBlade>().OGArmSprite = OGLowerArm;
                        limb.GetComponent<SuperiorNanoBlade>().Unblade();
                        limb.GetComponent<SuperiorCannons>().OGArmSprite = OGLowerArm;
                        limb.GetComponent<SuperiorCannons>().UnCannon();
                    }
                    else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("Foot") && Foot != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFootFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFoot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    limb.GetComponent<PhysicalBehaviour>().MakeWeightful();
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                    limb.ImmuneToDamage = false;
                    limb.CirculationBehaviour.ImmuneToDamage = false;

                }
                isIron = false;
            }
        }
    }

    public class Mark85 : MonoBehaviour, Messages.IUse
    {
        public bool isIron = false;
        public Sprite Head;
        public Sprite UpperBody;
        public Sprite MiddleBody;
        public Sprite LowerBody;
        public Sprite UpperArm;
        public Sprite LowerArm;
        public Sprite UpperLeg;
        public Sprite LowerLeg;
        public Sprite Foot;

        public Sprite OGHead;
        public Sprite OGUpperBody;
        public Sprite OGMiddleBody;
        public Sprite OGLowerBody;
        public Sprite OGUpperArm;
        public Sprite OGLowerArm;
        public Sprite OGUpperLeg;
        public Sprite OGLowerLeg;
        public Sprite OGFoot;
        public Sprite OGUpperArmFront;
        public Sprite OGLowerArmFront;
        public Sprite OGUpperLegFront;
        public Sprite OGLowerLegFront;
        public Sprite OGFootFront;

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX Thing";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 1f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

        public void Start()
        {
            StartCoroutine(PlaySound(Mod.NanoTransform));

            foreach (var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (limb.name.Contains("Head") && Head != null)
                {
                    OGHead = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    Debug.Log("transforming");
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGHead, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("UpperBody") && UpperBody != null)
                {
                    OGUpperBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);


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

                    var target = limb.gameObject;
                    var TargetPerson = limb.Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                    else
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    if (!target.GetComponent<AudioDistortionFilter>())
                    {
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioDistortionFilter>());
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    else
                    {
                        Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                    Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);

                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = limb.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();
                    clips.Add(Mod.ArcBlast2);
                    blaster.Clips = clips.ToArray();

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
{
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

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

                                    var target2 = limb.gameObject;
                                    var TargetPerson2 = limb.Person;
                                    var blaster2 = target2.AddComponent<BlasterBehaviour>();
                                    var prefGun2 = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                                    if (TargetPerson2.transform.localScale.x > 0)
                                    {
                                        blaster2.barrelDirection = Vector2.right;
                                        blaster2.barrelPosition = new Vector2(0.2f, 0);
                                    }
                                    else
                                    {
                                        blaster2.barrelDirection = Vector2.right;
                                        blaster2.barrelPosition = new Vector2(0.2f, 0);
                                    }
                                    var audiosource2 = target2.AddComponent<AudioSource>();
                                    audiosource2.volume = 0.5f;
                                    audiosource2.spatialBlend = 1;
                                    if (!target2.GetComponent<AudioDistortionFilter>())
                                    {
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }
                                    else
                                    {
                                        Destroy(target2.GetComponent<AudioDistortionFilter>());
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }

                                    if (!target2.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    else
                                    {
                                        Destroy(target2.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    blaster2.blasterSoundSource = audiosource2;
                                    blaster2.Recoil = 1;

                                    blaster2.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                                    Destroy(blaster2.Bolt.transform.FindChild("glow2").gameObject);

                                    var muzzleflash2 = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                    muzzleflash2.transform.parent = limb.transform;
                                    muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 0);
                                    muzzleflash2.transform.localPosition = new Vector2(0.1f, 0);
                                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                    {
                                        muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 180);
                                        muzzleflash2.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                    }
                                    blaster2.Muzzleflash = muzzleflash2.GetComponent<ParticleSystem>();

                                    blaster2.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                    List<AudioClip> clips2 = new List<AudioClip> { Mod.ArcBlast2 };
                                    blaster2.Clips = clips2.ToArray();

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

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
                        )
});
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                {
                    OGMiddleBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(! limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGMiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("LowerBody") && LowerBody != null)
                {
                    OGLowerBody = limb.GetComponent<SpriteRenderer>().sprite;
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("UpperArm") && UpperArm != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGUpperArmFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGUpperArm = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }                                    
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("LowerArm") && LowerArm != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGLowerArmFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGLowerArm = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                    {
                        Destroy(blast.Muzzleflash.gameObject);
                        Destroy(blast.blasterSoundSource); 
                        Destroy(blast);
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    var target = limb.gameObject;
                    var TargetPerson = limb.Person;
                    var blaster = target.AddComponent<BlasterBehaviour>();
                    var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }

                    var audiosource = target.AddComponent<AudioSource>();
                    audiosource.volume = 0.5f;
                    audiosource.spatialBlend = 1;
                    if (!target.GetComponent<AudioDistortionFilter>())
                    {
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }else
                    {
                        Destroy(target.GetComponent<AudioDistortionFilter>());
                        target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                    }

                    if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }else
                    {
                        Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                        target.AddComponent<AudioSourceTimeScaleBehaviour>();
                    }
                    blaster.blasterSoundSource = audiosource;
                    blaster.Recoil = 1;

                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = limb.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0f, -0.3f);
                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                    }
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                    blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                    List<AudioClip> clips = new List<AudioClip>();

                    clips.Add(Mod.ArcBlast);

                    blaster.Clips = clips.ToArray();
                    var repuls = limb.gameObject.AddComponent<RepulsorCannons>();
                    repuls.mark85 = this;
                    repuls.OGArmSprite = LowerArm;

                    var repuls2 = limb.gameObject.AddComponent<NanoBlade>();
                    repuls2.mark85 = this;
                    repuls2.OGArmSprite = LowerArm;

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if(limb.GetComponent<NanoBlade>().usingBlade)
                                    {
                                        limb.GetComponent<NanoBlade>().OGArmSprite = LowerArm;
                                        limb.GetComponent<NanoBlade>().Unblade();
                                    }else if(limb.GetComponent<RepulsorCannons>().usingCannon)
                                    {
                                        limb.GetComponent<RepulsorCannons>().OGArmSprite = LowerArm;
                                        limb.GetComponent<RepulsorCannons>().UnCannon();
                                    }else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }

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
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                    var target2 = limb.gameObject;
                                    var TargetPerson2 = limb.Person;
                                    var blaster2 = target2.AddComponent<BlasterBehaviour>();
                                    var prefGun2 = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                                    blaster2.barrelDirection = Vector2.down;
                                    if (TargetPerson2.transform.localScale.x > 0)
                                    {
                                        blaster2.barrelPosition = new Vector2(0f, -0.25f);
                                    }
                                    else
                                    {
                                        blaster2.barrelPosition = new Vector2(0f, -0.25f);
                                    }

                                    var audiosource2 = target2.AddComponent<AudioSource>();
                                    audiosource2.volume = 0.5f;
                                    audiosource2.spatialBlend = 1;
                                    if (!target2.GetComponent<AudioDistortionFilter>())
                                    {
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }else
                                    {
                                        Destroy(target2.GetComponent<AudioDistortionFilter>());
                                        target2.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                                    }

                                    if (!target2.GetComponent<AudioSourceTimeScaleBehaviour>())
                                    {
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }else
                                    {
                                        Destroy(target2.GetComponent<AudioSourceTimeScaleBehaviour>());
                                        target2.AddComponent<AudioSourceTimeScaleBehaviour>();
                                    }
                                    blaster2.blasterSoundSource = audiosource2;
                                    blaster2.Recoil = 1;

                                    blaster2.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);

                                    var muzzleflash2 = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                                    muzzleflash2.transform.parent = limb.transform;
                                    muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 270);
                                    muzzleflash2.transform.localPosition = new Vector2(0f, -0.3f);
                                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                                    {
                                        muzzleflash2.transform.localRotation = Quaternion.Euler(0, 0, 90);
                                        muzzleflash2.transform.localScale = new Vector2(0.8703f, 0.8703f);
                                    }
                                    blaster2.Muzzleflash = muzzleflash2.GetComponent<ParticleSystem>();

                                    blaster2.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                                    blaster2.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                                    List<AudioClip> clips2 = new List<AudioClip> { Mod.ArcBlast };
                                    blaster2.Clips = clips2.ToArray();

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        if(limb.GetComponent<NanoBlade>().usingBlade)
                                        {
                                            limb.GetComponent<NanoBlade>().OGArmSprite = OGLowerArmFront;
                                            limb.GetComponent<NanoBlade>().Unblade();
                                        }else if(limb.GetComponent<RepulsorCannons>().usingCannon)
                                        {
                                            limb.GetComponent<RepulsorCannons>().OGArmSprite = OGLowerArmFront;
                                            limb.GetComponent<RepulsorCannons>().UnCannon();
                                        }else
                                        {
                                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                        }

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
                                    else
                                    {
                                        if(limb.GetComponent<NanoBlade>().usingBlade)
                                        {
                                            limb.GetComponent<NanoBlade>().OGArmSprite = OGLowerArm;
                                            limb.GetComponent<NanoBlade>().Unblade();
                                        }else if(limb.GetComponent<RepulsorCannons>().usingCannon)
                                        {
                                            limb.GetComponent<RepulsorCannons>().OGArmSprite = OGLowerArm;
                                            limb.GetComponent<RepulsorCannons>().UnCannon();
                                        }else
                                        {
                                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                        }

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
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGUpperLegFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGUpperLeg = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
                }
                else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGLowerLegFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGLowerLeg = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                else if (limb.name.Contains("Foot") && Foot != null)
                {
                    if (limb.name.Contains("Front"))
                    {
                        OGFootFront = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    else
                    {
                        OGFoot = limb.GetComponent<SpriteRenderer>().sprite;
                    }
                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;

                    ContextMenuButton RemovePerson = new ContextMenuButton("Toggle Nanotech", "Toggle Nanotech", "Toggle Nanotech", new UnityAction[1]
                    {
                        (UnityAction)
                        (() =>
                            {
                                if(GetComponent<SpriteMergerAnimator>())
                                    return;

                                StartCoroutine(PlaySound(Mod.NanoTransform));

                                if(!limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = true;
                                    limb.CirculationBehaviour.ImmuneToDamage = true;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                                    limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;
                                }else if(limb.PhysicalBehaviour.Properties.name.Contains("AndroidArmour"))
                                {
                                    if (limb.name.Contains("Front"))
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFootFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    else
                                    {
                                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFoot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                                    }
                                    if (limb.GetComponent<ThrusterHaver>())
                                    {
                                        foreach (var blast in limb.GetComponents<ThrusterHaver>())
                                        {
                                            if(blast.InFlight)
                                                blast.StopThrusting();

                                            Destroy(blast);
                                        }
                                    }
                                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                                    limb.ImmuneToDamage = false;
                                    limb.CirculationBehaviour.ImmuneToDamage = false;
                                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");

                                }

                            }
                        )
                    });
                    limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);

                }
                limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                limb.ImmuneToDamage = true;
                limb.CirculationBehaviour.ImmuneToDamage = true;
                limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
            }
            isIron = true;
        }

        public void Use(ActivationPropagation activation)
        {
            if (!isIron && !GetComponent<SpriteMergerAnimator>())
            {
                StartCoroutine(PlaySound(Mod.NanoTransform));
                foreach (var limb in gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                {

                    if (limb.name.Contains("Head") && Head != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Head, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperBody") && UpperBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        var target = limb.gameObject;
                        var TargetPerson = limb.Person;
                        foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                        {
                            Destroy(blast.Muzzleflash.gameObject);
                            Destroy(blast.blasterSoundSource); 
                            Destroy(blast);
                        }
                        if (limb.GetComponent<AudioDistortionFilter>())
                        {
                            Destroy(GetComponent<AudioDistortionFilter>());
                        }
                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            Destroy(GetComponent<AudioSourceTimeScaleBehaviour>());
                        }
                        var blaster = target.AddComponent<BlasterBehaviour>();
                        var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();
                        if (TargetPerson.transform.localScale.x > 0)
                        {
                            blaster.barrelDirection = Vector2.right;
                            blaster.barrelPosition = new Vector2(0.2f, 0);
                        }
                        else
                        {
                            blaster.barrelDirection = Vector2.right;
                            blaster.barrelPosition = new Vector2(0.2f, 0);
                        }
                        var audiosource = target.AddComponent<AudioSource>();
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

                        blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                        Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);

                        var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                        muzzleflash.transform.parent = limb.transform;
                        muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                        muzzleflash.transform.localPosition = new Vector2(0.1f, 0);
                        if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                        {
                            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 180);
                            muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                        }
                        blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                        blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                        List<AudioClip> clips = new List<AudioClip>();
                        clips.Add(Mod.ArcBlast2);
                        blaster.Clips = clips.ToArray();
                    }
                    else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, MiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerBody") && LowerBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperArm") && UpperArm != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerArm") && LowerArm != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        limb.GetComponent<NanoBlade>().OGArmSprite = LowerArm;
                        limb.GetComponent<NanoBlade>().Unblade();
                        limb.GetComponent<RepulsorCannons>().OGArmSprite = LowerArm;
                        limb.GetComponent<RepulsorCannons>().UnCannon();
                        var target = limb.gameObject;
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

                        var blaster = target.AddComponent<BlasterBehaviour>();
                        var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                        blaster.barrelDirection = Vector2.down;
                        if (TargetPerson.transform.localScale.x > 0)
                        {
                            blaster.barrelPosition = new Vector2(0f, -0.25f);
                        }
                        else
                        {
                            blaster.barrelPosition = new Vector2(0f, -0.25f);
                        }

                        var audiosource = target.AddComponent<AudioSource>();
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
                        if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                        {
                            muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 90);
                            muzzleflash.transform.localScale = new Vector2(0.8703f, 0.8703f);
                        }
                        blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();

                        blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                        blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                        List<AudioClip> clips = new List<AudioClip>();

                        clips.Add(Mod.ArcBlast);

                        blaster.Clips = clips.ToArray();

                    }
                    else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, UpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, LowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("Foot") && Foot != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, Foot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        limb.gameObject.AddComponent<ThrusterHaver>().person = limb.GetComponent<LimbBehaviour>().Person;
                    }
                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    limb.ImmuneToDamage = true;
                    limb.CirculationBehaviour.ImmuneToDamage = true;
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");

                }
                isIron = true;
            }
            else if (isIron && !GetComponent<SpriteMergerAnimator>())
            {
                StartCoroutine(PlaySound(Mod.NanoTransform));
                foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    foreach (var blast in limb.GetComponents<BlasterBehaviour>())
                    {
                        Destroy(blast.Muzzleflash.gameObject);
                        Destroy(blast.blasterSoundSource); 
                        Destroy(blast);
                    }
                    if (limb.GetComponent<RepulsorCannons>())
                    {
                        limb.GetComponent<RepulsorCannons>().usingCannon = false;
                    }
                    if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                    {
                        Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                    }

                    if (limb.GetComponent<AudioDistortionFilter>())
                    {
                        Destroy(limb.GetComponent<AudioDistortionFilter>());
                    }

                    if (limb.GetComponent<ThrusterHaver>())
                    {
                        foreach (var blast in limb.GetComponents<ThrusterHaver>())
                        {
                            if(blast.InFlight)
                                blast.StopThrusting();
                            
                            Destroy(blast);
                        }
                    }

                    if (limb.name.Contains("Head") && Head != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGHead, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperBody") && UpperBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("MiddleBody") && MiddleBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGMiddleBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("LowerBody") && LowerBody != null)
                    {
                        limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerBody, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                    }
                    else if (limb.name.Contains("UpperArm") && UpperArm != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("LowerArm") && LowerArm != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArmFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerArm, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        limb.GetComponent<NanoBlade>().OGArmSprite = OGLowerArm;
                        limb.GetComponent<NanoBlade>().Unblade();
                        limb.GetComponent<RepulsorCannons>().OGArmSprite = OGLowerArm;
                        limb.GetComponent<RepulsorCannons>().UnCannon();
                    }
                    else if (limb.name.Contains("UpperLeg") && UpperLeg != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGUpperLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("LowerLeg") && LowerLeg != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLegFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGLowerLeg, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    else if (limb.name.Contains("Foot") && Foot != null)
                    {
                        if (limb.name.Contains("Front"))
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFootFront, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                        else
                        {
                            limb.gameObject.AddComponent<SpriteMergerAnimator>().Initialize(limb.gameObject.GetComponent<SpriteRenderer>().sprite, OGFoot, limb.gameObject.GetComponent<SpriteRenderer>().material, true);
                        }
                    }
                    limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    limb.GetComponent<PhysicalBehaviour>().MakeWeightful();
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                    limb.ImmuneToDamage = false;
                    limb.CirculationBehaviour.ImmuneToDamage = false;

                }
                isIron = false;
            }
        }
    }

    public class TestSpriteCol2 : MonoBehaviour
    {
        public Sprite Head;
        public Sprite HeadOther;
        public Sprite UpperBody;
        public Sprite MiddleBody;
        public Sprite LowerBody;
        public Sprite UpperArm;
        public Sprite LowerArm;
        public Sprite UpperLeg;
        public Sprite LowerLeg;
        public Sprite Foot;

        bool OnCooldown = false;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb) && !col.gameObject.GetComponent<SpriteMergerAnimator>() && !OnCooldown)
            {
                if (col.gameObject.name.Contains("UpperBody") && !limb.Person.Limbs[0].GetComponent<Superior>())
                {
                    var testSpriteCol = limb.Person.Limbs[0].gameObject.AddComponent<Superior>();
                    if (limb.Person.name.Contains("Tony"))
                    {
                        testSpriteCol.Head = Head;
                    }else
                    {
                        testSpriteCol.Head = HeadOther;
                        testSpriteCol.allowotherpixels = true;
                    }
                    
                    testSpriteCol.UpperBody = UpperBody;
                    testSpriteCol.MiddleBody = MiddleBody;
                    testSpriteCol.LowerBody = LowerBody;
                    testSpriteCol.UpperArm = UpperArm;
                    testSpriteCol.LowerArm = LowerArm;
                    testSpriteCol.UpperLeg = UpperLeg;
                    testSpriteCol.LowerLeg = LowerLeg;
                    testSpriteCol.Foot = Foot;

                    Destroy(gameObject);
                }
            }
        }

    }

    public class TestSpriteCol : MonoBehaviour
    {
        public Sprite Head;
        public Sprite UpperBody;
        public Sprite MiddleBody;
        public Sprite LowerBody;
        public Sprite UpperArm;
        public Sprite LowerArm;
        public Sprite UpperLeg;
        public Sprite LowerLeg;
        public Sprite Foot;

        bool OnCooldown = false;

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb) && !col.gameObject.GetComponent<SpriteMergerAnimator>() && !OnCooldown)
            {
                if (col.gameObject.name.Contains("UpperBody") && !limb.Person.Limbs[0].GetComponent<Mark85>())
                {
                    var testSpriteCol = limb.Person.Limbs[0].gameObject.AddComponent<Mark85>();
                    testSpriteCol.Head = Head;
                    testSpriteCol.UpperBody = UpperBody;
                    testSpriteCol.MiddleBody = MiddleBody;
                    testSpriteCol.LowerBody = LowerBody;
                    testSpriteCol.UpperArm = UpperArm;
                    testSpriteCol.LowerArm = LowerArm;
                    testSpriteCol.UpperLeg = UpperLeg;
                    testSpriteCol.LowerLeg = LowerLeg;
                    testSpriteCol.Foot = Foot;

                    Destroy(gameObject);
                }
            }
        }

    }

    public class Reactor : MonoBehaviour
    {
        public List<Mark42> mk42 = new List<Mark42>();

        public void Start()
        {
            foreach (var piece in mk42)
            {
                foreach (var piece2 in mk42)
                {
                    Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), piece2.GetComponent<Collider2D>());
                }

                Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(),GetComponent<Collider2D>(), true);
            }
        }

        public void OnCollisionEnter2D(Collision2D col)
        {
            foreach (var piece in mk42)
            {
                foreach (var piece2 in mk42)
                {
                    Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), piece2.GetComponent<Collider2D>());
                }

                Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), GetComponent<Collider2D>(), true);
            }
            if (col.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
            {
                if (limb.Person.Limbs[0].GetComponent<Mark85>())
                    return;

                if (limb.name.Contains("UpperBody"))
                {
                    GameObject armor = new GameObject("Reactor");
                    armor.transform.parent = col.transform;
                    armor.AddComponent<SpriteRenderer>().sprite = Mod.ArcBody;
                    armor.transform.localRotation = Quaternion.identity;
                    armor.transform.localScale = Vector3.one;
                    armor.transform.localPosition = Vector2.zero;
                    armor.GetComponent<SpriteRenderer>().sortingLayerName = col.gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                    armor.GetComponent<SpriteRenderer>().sortingOrder = col.gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
                    col.gameObject.GetComponent<PhysicalBehaviour>().Properties = GetComponent<PhysicalBehaviour>().Properties;
                    col.gameObject.AddComponent<MK24Holder>().armorPieces = mk42;
                    foreach (var piece in mk42)
                    {
                        piece.TargetPerson = col.gameObject.GetComponent<LimbBehaviour>().Person;
                        foreach (var Limb in col.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            if (Limb.name == piece.LimbName)
                            {
                                piece.target = Limb.gameObject;
                            }
                        }
                    }
                    col.gameObject.AddComponent<DestroyTheseIfDestroyed>();
                    foreach (var piece in mk42)
                    {
                        col.gameObject.GetComponent<DestroyTheseIfDestroyed>().DestroyObjects.Add(piece.gameObject);
                        foreach (var piece2 in mk42)
                        {
                            Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), piece2.GetComponent<Collider2D>());
                        }

                        Physics2D.IgnoreCollision(piece.GetComponent<Collider2D>(), GetComponent<Collider2D>(), true);
                    }
                    gameObject.SetActive(false);
                }
            }
        }
    }

    public class MK24Holder : MonoBehaviour, Messages.IUse
    {

        public List<Mark42> armorPieces;

        public void Start()
        {
            ContextMenuButton RemovePerson = new ContextMenuButton("Remove Armor", "Remove Armor", "Remove Armor", new UnityAction[1]
            {
            (UnityAction)
            (() =>{
                    foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                    {
                        if (limb.gameObject.name.Contains("UpperBody"))
                        {
                            limb.transform.FindChild("Reactor").gameObject.SetActive(true);
                        }
                        if (limb.GetComponent<BlasterBehaviour>())
                        {
                            Destroy(limb.GetComponent<BlasterBehaviour>());
                        }

                        if (limb.GetComponent<AudioSourceTimeScaleBehaviour>())
                        {
                            Destroy(limb.GetComponent<AudioSourceTimeScaleBehaviour>());
                        }

                        if (limb.GetComponent<ThrusterHaver>())
                        {
                            if(limb.GetComponent<ThrusterHaver>().InFlight)
                            {
                                limb.GetComponent<ThrusterHaver>().StopThrusting();
                            }
                            
                            Destroy(limb.GetComponent<ThrusterHaver>());
                        }

                        if (limb.GetComponent<AudioDistortionFilter>())
                        {
                            Destroy(limb.GetComponent<AudioDistortionFilter>());
                        }

                        limb.GetComponent<SpriteRenderer>().color = Color.white;
                        limb.GetComponent<PhysicalBehaviour>().MakeWeightful();
                        foreach (var child in GetComponent<LimbBehaviour>().Person.transform.GetComponentsInChildren<SpriteRenderer>())
                        {
                            if (child.name.Contains("Armor"))
                            {
                                Destroy(child.gameObject);
                            }
                        }

                        limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                        limb.ImmuneToDamage = false;
                        limb.CirculationBehaviour.ImmuneToDamage = false;
                    }

                    foreach (var armor in armorPieces)
                    {
                        armor.gameObject.SetActive(true);
                        armor.isFloating = false;
                        armor.afterFlight = false;
                        armor.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                        armor.GetComponent<Rigidbody2D>().angularVelocity = 0;
                        foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                        {
                            Physics2D.IgnoreCollision(limb.GetComponent<Collider2D>(), armor.GetComponent<Collider2D>());
                        }
                        foreach(var armor2 in armorPieces)
                        {
                            Physics2D.IgnoreCollision(armor2.GetComponent<Collider2D>(), armor.GetComponent<Collider2D>());
                        }
                        armor.transform.position = armor.target.transform.position;
                    }
                }
            )
            });

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
                limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(RemovePerson);
        }

        public void Use(ActivationPropagation activation)
        {
            if (armorPieces.Count > 0)
            {
                if (armorPieces[0].gameObject.activeSelf)
                {
                    foreach (var armor in armorPieces)
                    {
                        armor.isFloating = true;
                        armor.StartCoroutine(armor.afterFlightDoer());
                    }
                }
            }
        }
    }

    public class DestroyTheseIfDestroyed : MonoBehaviour
    {
        public List<GameObject> DestroyObjects = new List<GameObject>();

        void OnDestroy()
        {
            foreach (var destroyable in DestroyObjects)
            {
                Destroy(destroyable);
            }
        }
    }

    public class BusterThrusterHaver : MonoBehaviour, Messages.IUse
    {
        public bool InFlight = false;
        public PersonBehaviour person;
        GameObject SpriteLightFlash;
        GameObject SpriteLightFlash2;
        GameObject SpriteLightFlash3;
        GameObject SpriteLightFlash4;
        float gravity;
        float ogbasestrength = 8.5f;

        void OnDestroy()
        {
            Destroy(SpriteLightFlash);
            Destroy(SpriteLightFlash2);
            Destroy(SpriteLightFlash3);
            Destroy(SpriteLightFlash4);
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
            SpriteLightFlash.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash.transform.parent = transform;
            SpriteLightFlash.transform.localPosition = Vector2.zero;
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash.transform.localRotation = Quaternion.Euler(0, 0, 80);
            }
            else
            {
                SpriteLightFlash.transform.localRotation = Quaternion.Euler(0, 0, 260);
            }

            SpriteLightFlash.transform.localScale = new Vector3(2, 1, 1);
            SpriteLightFlash.transform.localPosition = new Vector3(-0.3857f, - 0.471f, 0);

            SpriteLightFlash2 = Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab.gameObject);
            foreach (Component comp in SpriteLightFlash2.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType() != typeof(ParticleSystem) || comp.GetType() != typeof(ParticleSystemRenderer) || comp.GetType() != typeof(Transform) || comp.GetType() != typeof(GameObject))
                {
                    Destroy(comp);
                }
            }
            Destroy(SpriteLightFlash2.GetComponent<GlowingHotMetalBehaviour>());
            Destroy(SpriteLightFlash2.GetComponent<PhysicalBehaviour>());
            Destroy(SpriteLightFlash2.GetComponent<Rigidbody2D>());
            Destroy(SpriteLightFlash2.GetComponent<BoxCollider2D>());
            Destroy(SpriteLightFlash2.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash2.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash2.GetComponent<SpriteRenderer>());
            SpriteLightFlash2.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash2.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash2.transform.parent = transform;
            SpriteLightFlash2.transform.localPosition = Vector2.zero;
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash2.transform.localRotation = Quaternion.Euler(0, 0, 70);
            }
            else
            {
                SpriteLightFlash2.transform.localRotation = Quaternion.Euler(0, 0, 250);
            }
            SpriteLightFlash2.transform.localScale = new Vector3(2, 1, 1);
            SpriteLightFlash2.transform.localPosition = new Vector3(-0.4857f, 0.471f, 0);

            SpriteLightFlash3 = Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab.gameObject);
            foreach (Component comp in SpriteLightFlash3.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType() != typeof(ParticleSystem) || comp.GetType() != typeof(ParticleSystemRenderer) || comp.GetType() != typeof(Transform) || comp.GetType() != typeof(GameObject))
                {
                    Destroy(comp);
                }
            }
            Destroy(SpriteLightFlash3.GetComponent<GlowingHotMetalBehaviour>());
            Destroy(SpriteLightFlash3.GetComponent<PhysicalBehaviour>());
            Destroy(SpriteLightFlash3.GetComponent<Rigidbody2D>());
            Destroy(SpriteLightFlash3.GetComponent<BoxCollider2D>());
            Destroy(SpriteLightFlash3.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash3.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash3.GetComponent<SpriteRenderer>());
            SpriteLightFlash3.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash3.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash3.transform.parent = person.Limbs[6].transform;
            SpriteLightFlash3.transform.localPosition = Vector2.zero;
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash3.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            else
            {
                SpriteLightFlash3.transform.localRotation = Quaternion.Euler(0, 0, -90);
            }
            SpriteLightFlash3.transform.localScale = new Vector3(2, 1, 1);
            SpriteLightFlash3.transform.localPosition = new Vector2(ModAPI.PixelSize * -9, ModAPI.PixelSize * -11);

            SpriteLightFlash4 = Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab.gameObject);
            foreach (Component comp in SpriteLightFlash4.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType() != typeof(ParticleSystem) || comp.GetType() != typeof(ParticleSystemRenderer) || comp.GetType() != typeof(Transform) || comp.GetType() != typeof(GameObject))
                {
                    Destroy(comp);
                }
            }
            Destroy(SpriteLightFlash4.GetComponent<GlowingHotMetalBehaviour>());
            Destroy(SpriteLightFlash4.GetComponent<PhysicalBehaviour>());
            Destroy(SpriteLightFlash4.GetComponent<Rigidbody2D>());
            Destroy(SpriteLightFlash4.GetComponent<BoxCollider2D>());
            Destroy(SpriteLightFlash4.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash4.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash4.GetComponent<SpriteRenderer>());
            SpriteLightFlash4.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash4.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
            SpriteLightFlash4.transform.parent = person.Limbs[9].transform;
            SpriteLightFlash4.transform.localPosition = Vector2.zero;
            if (person.transform.localScale.x > 0)
            {
                SpriteLightFlash4.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            else
            {
                SpriteLightFlash4.transform.localRotation = Quaternion.Euler(0, 0, -90);
            }
            SpriteLightFlash4.transform.localScale = new Vector3(2, 1, 1);
            SpriteLightFlash4.transform.localPosition = new Vector2(ModAPI.PixelSize * -9, ModAPI.PixelSize * -11);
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

        public void Use(ActivationPropagation activation)
        {
            if (!InFlight)
            {
                person.OverridePoseIndex = 8;
                InFlight = true;
                SpriteLightFlash.GetComponent<ParticleSystem>().Play();
                SpriteLightFlash2.GetComponent<ParticleSystem>().Play();
                SpriteLightFlash3.GetComponent<ParticleSystem>().Play();
                SpriteLightFlash4.GetComponent<ParticleSystem>().Play();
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
            else
            {
                InFlight = false;
                SpriteLightFlash.GetComponent<ParticleSystem>().Stop();
                SpriteLightFlash2.GetComponent<ParticleSystem>().Stop();
                SpriteLightFlash3.GetComponent<ParticleSystem>().Stop();
                SpriteLightFlash4.GetComponent<ParticleSystem>().Stop();
                person.OverridePoseIndex = -1;
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("Arm"))
                    {
                        limb.BaseStrength = ogbasestrength;
                    }

                    limb.GetComponent<Rigidbody2D>().gravityScale = gravity;
                }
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
            }else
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
            }else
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

    public class Mark42 : MonoBehaviour, Messages.IUse
    {
        public string LimbName;
        public bool ThrusterOne = false;
        public GameObject target;
        public PersonBehaviour TargetPerson;
        public bool HasGun = false;
        public bool ChestBeam = false;
        public bool isFloating = false;
        public float floatDamping = 0.95f;
        public float moveSpeed = 2f;
        public float disableDistance = 0.5f;
        GameObject SpriteLightFlash;
        private Rigidbody2D rb;
        public Collider2D objectCollider;
        public bool afterFlight = false;
        private HashSet<Collider2D> ignoredColliders = new HashSet<Collider2D>();

        public void Use(ActivationPropagation activation)
        {
            isFloating = true;
            StartCoroutine(afterFlightDoer());
        }

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            SpriteLightFlash = Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab.gameObject);
            foreach (Component comp in SpriteLightFlash.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType() != typeof(ParticleSystem) && comp.GetType() != typeof(PhysicalBehaviour) && comp.GetType() != typeof(ParticleSystemRenderer) && comp.GetType() != typeof(Transform) && comp.GetType() != typeof(GameObject))
                {
                    Destroy(comp);
                }
            }
            Destroy(SpriteLightFlash.GetComponent<GlowingHotMetalBehaviour>());
            Destroy(SpriteLightFlash.GetComponent<PhysicalBehaviour>());
            Destroy(SpriteLightFlash.GetComponent<Rigidbody2D>());
            Destroy(SpriteLightFlash.GetComponent<BoxCollider2D>());
            Destroy(SpriteLightFlash.GetComponent<AudioSource>());
            Destroy(SpriteLightFlash.GetComponent<SpriteRenderer>());
            SpriteLightFlash.transform.parent = transform;
            SpriteLightFlash.transform.localPosition = Vector2.zero;
            SpriteLightFlash.transform.localRotation = Quaternion.identity;
            SpriteLightFlash.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
        }

        void FixedUpdate()
        {
            if (isFloating)
            {
                if (!SpriteLightFlash.GetComponent<ParticleSystem>().isPlaying)
                {
                    SpriteLightFlash.GetComponent<ParticleSystem>().Play();
                }
                if (rb.bodyType != RigidbodyType2D.Static)
                {
                    rb.velocity *= floatDamping;

                    if (rb.velocity.magnitude > 0.1f)
                    {
                        float angle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg;
                        rb.MoveRotation(angle + 180);
                    }
                }
            }
            else if (afterFlight)
            {
                if (!SpriteLightFlash.GetComponent<ParticleSystem>().isPlaying)
                {
                    SpriteLightFlash.GetComponent<ParticleSystem>().Play();
                }
                if (rb.bodyType != RigidbodyType2D.Static)
                {
                    Vector2 targetVelocity = target.GetComponent<Rigidbody2D>().velocity;

                    Vector2 predictedTargetPosition = (Vector2)target.transform.position + targetVelocity * Time.fixedDeltaTime;

                    Vector2 directionToTarget = (predictedTargetPosition - rb.position).normalized;

                    float adjustedMoveSpeed = moveSpeed;
                    if (targetVelocity.magnitude > moveSpeed)
                    {
                        adjustedMoveSpeed = targetVelocity.magnitude + 1f;
                    }

                    rb.AddForce(directionToTarget * adjustedMoveSpeed);

                    float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
                    float currentAngle = rb.rotation;

                    float angleDifference = Mathf.DeltaAngle(currentAngle, targetAngle);

                    rb.angularVelocity = angleDifference * 10f;

                    if (Vector2.Distance(rb.position, target.transform.position) <= disableDistance)
                    {
                        AttachToTarget();
                    }
                }
            }
            else if (!afterFlight && !isFloating)
            {
                if (SpriteLightFlash.GetComponent<ParticleSystem>().isPlaying)
                {
                    SpriteLightFlash.GetComponent<ParticleSystem>().Stop();
                }
            }
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (afterFlight && !ignoredColliders.Contains(collision.collider))
            {
                if (collision.gameObject.layer == 9)
                {
                    Physics2D.IgnoreCollision(objectCollider, collision.collider);
                    ignoredColliders.Add(collision.collider);
                }
            }
        }

        public IEnumerator afterFlightDoer()
        {
            yield return new WaitForSeconds(0.5f);
            AfterFlight();
        }

        void AfterFlight()
        {
            isFloating = false;
            afterFlight = true;
            rb.velocity = Vector2.zero;
        }

        private void AttachToTarget()
        {
            foreach (SpriteRenderer child in target.GetComponentsInChildren<SpriteRenderer>())
            {
                if (child.name.Contains("Reactor"))
                {
                    child.gameObject.SetActive(false);
                }
            }
            GameObject armor = new GameObject("ArmorPiece");
            armor.transform.parent = target.transform;
            armor.AddComponent<SpriteRenderer>().sprite = GetComponent<SpriteRenderer>().sprite;
            armor.transform.localRotation = Quaternion.identity;
            armor.transform.localScale = Vector3.one;
            armor.transform.localPosition = Vector2.zero;
            armor.GetComponent<SpriteRenderer>().sortingLayerName = target.GetComponent<SpriteRenderer>().sortingLayerName;
            armor.GetComponent<SpriteRenderer>().sortingOrder = target.GetComponent<SpriteRenderer>().sortingOrder + 1;
            target.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
            target.GetComponent<PhysicalBehaviour>().Properties = GetComponent<PhysicalBehaviour>().Properties;
            target.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = true;
            target.GetComponent<LimbBehaviour>().ImmuneToDamage = true;
            if (ThrusterOne)
            {
                target.AddComponent<ThrusterHaver>().person = target.GetComponent<LimbBehaviour>().Person;
            }
            if (HasGun)
            {
                var blaster = target.AddComponent<BlasterBehaviour>();
                var prefGun = ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>();

                if (ChestBeam)
                {
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                    else
                    {
                        blaster.barrelDirection = Vector2.right;
                        blaster.barrelPosition = new Vector2(0.2f, 0);
                    }
                }
                else
                {
                    blaster.barrelDirection = Vector2.down;
                    if (TargetPerson.transform.localScale.x > 0)
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                    else
                    {
                        blaster.barrelPosition = new Vector2(0f, -0.25f);
                    }
                }
                var audiosource = target.AddComponent<AudioSource>();
                audiosource.volume = 0.5f;
                audiosource.spatialBlend = 1;
                if (!target.GetComponent<AudioDistortionFilter>())
                {
                    target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                }
                else
                {
                    Destroy(target.GetComponent<AudioDistortionFilter>());
                    target.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
                }

                if (!target.GetComponent<AudioSourceTimeScaleBehaviour>())
                {
                    target.AddComponent<AudioSourceTimeScaleBehaviour>();
                }
                else
                {
                    Destroy(target.GetComponent<AudioSourceTimeScaleBehaviour>());
                    target.AddComponent<AudioSourceTimeScaleBehaviour>();
                }
                blaster.blasterSoundSource = audiosource;
                blaster.Recoil = 1;
                if (ChestBeam)
                {
                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt.GetComponent<TrailRenderer>().startColor;

                    blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.white;

                    Destroy(blaster.Bolt.transform.FindChild("glow2").gameObject);
                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = target.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    muzzleflash.transform.localPosition = new Vector2(0.01f, 0f);
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
                }
                else
                {
                    blaster.Bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                    var muzzleflash = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.transform.GetChild(0).gameObject);
                    muzzleflash.transform.parent = target.transform;
                    muzzleflash.transform.localRotation = Quaternion.Euler(0, 0, 270);
                    muzzleflash.transform.localPosition = new Vector2(0, -0.3f);
                    blaster.Muzzleflash = muzzleflash.GetComponent<ParticleSystem>();
                }

                blaster.Bolt.transform.position = new Vector3(999990f, 999990f, 999990f);
                blaster.Bolt.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier = +0.2f;
                blaster.Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = 0.1f;
                blaster.Bolt.GetComponent<BlasterboltBehaviour>().damage = 10;
                List<AudioClip> clips = new List<AudioClip>();
                if (ChestBeam)
                {
                    clips.Add(Mod.ArcBlast2);
                }
                else
                {
                    clips.Add(Mod.ArcBlast);
                }
                blaster.Clips = clips.ToArray();
            }
            gameObject.SetActive(false);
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

        public static void MakeCustomHead(GameObject Head, Sprite HeadSprite)
        {
            Head.GetComponent<SpriteRenderer>().sprite = HeadSprite;

            Head.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", Mod.HeadFlesh);
            Head.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", Mod.HeadBone);
            Head.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", Mod.HeadDamage);

            Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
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


}
