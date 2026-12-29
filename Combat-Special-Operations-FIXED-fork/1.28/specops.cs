using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
    public class Mod : MonoBehaviour
    {

        public static void Main()
        {

            string itemName;
            CategoryBuilder.Create("COMBAT SPECIAL OPERATIONS", "This mod is based on the game Call Of Duty: Modern Warfare 2019. Thank you for support. Special thanks to Kyrelink.", ModAPI.LoadSprite("Categorythumbnail4.png"));

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "SAS Operator",
                    DescriptionOverride = "A fast, agile soldier. Holds the defense to the last. You can't break him.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("sasthumb.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var skin = ModAPI.LoadTexture("sas2.png");




                        var person = Instance.GetComponent<PersonBehaviour>();


                        person.SetBodyTextures(skin, null, null, 1);


                        person.SetBruiseColor(82, 58, 58);
                        person.SetSecondBruiseColor(107, 0, 5);
                        person.SetThirdBruiseColor(150, 81, 81);
                        person.SetRottenColour(112, 30, 30);
                        person.SetBloodColour(108, 0, 4);
                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength *= 1f;
                            body.Health *= 1f;
                            body.BreakingThreshold *= 2f;
                        }


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Alpha Operator",
                    DescriptionOverride = "A strong, trained, cold-blooded soldier of the Russian army. Leads the fight to the last drop of blood.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("alphathumb.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var skin = ModAPI.LoadTexture("alpha1.png");




                        var person = Instance.GetComponent<PersonBehaviour>();


                        person.SetBodyTextures(skin, null, null, 1);


                        person.SetBruiseColor(82, 58, 58);
                        person.SetSecondBruiseColor(107, 0, 5);
                        person.SetThirdBruiseColor(150, 81, 81);
                        person.SetRottenColour(112, 30, 30);
                        person.SetBloodColour(108, 0, 4);
                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength *= 1f;
                            body.Health *= 1f;
                            body.BreakingThreshold *= 2f;
                        }


                    }
                }
            );


            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "FBI Operator",
                    DescriptionOverride = "The tactical operative of the US forces is hardened and cold-blooded. Easily keeps the heart rate at 90 beats per minute. A beautiful killing machine.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("fbithumb.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var skin = ModAPI.LoadTexture("fbi1.png");




                        var person = Instance.GetComponent<PersonBehaviour>();


                        person.SetBodyTextures(skin, null, null, 1);


                        person.SetBruiseColor(82, 58, 58);
                        person.SetSecondBruiseColor(107, 0, 5);
                        person.SetThirdBruiseColor(150, 81, 81);
                        person.SetRottenColour(112, 30, 30);
                        person.SetBloodColour(108, 0, 4);
                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength *= 1f;
                            body.Health *= 1f;
                            body.BreakingThreshold *= 2f;
                        }


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Assault Rifle"),
                    NameOverride = "Colt AR-15 (Auto)",
                    NameToOrderByOverride = "AR-15",
                    DescriptionOverride = "AR-15. USA rifle. 5,56x45mm. Bullet muzzle velocity: 935 m/s. A lethal weapon in the hands of a professional.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("AR15thumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("AR15.png", 1.6f);
                        Instance.FixColliders();
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
                        firearm.BulletsPerShot = 1;
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("ar15.wav")

                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Colt AR-15 SV (Semi)",
                    NameToOrderByOverride = "AR-15 SV",
                    DescriptionOverride = "AR-15 Sniper Variant. USA rifle. 5,56x45mm. Bullet muzzle velocity: 975 m/s. A lethal weapon in the hands of a professional.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("AR15SVthumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("ar15sv.png", 1.55f);
                        Instance.FixColliders();
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x39mm");
                        customCartridge.name = "5.56x45mm custom";
                        customCartridge.Damage *= 0.1f;
                        customCartridge.StartSpeed *= 1f;
                        customCartridge.Recoil *= 1f;
                        firearm.Cartridge = customCartridge;
                        firearm.BulletsPerShot = 1;
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("ar15sv.wav")

                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Assault Rifle"),
                    NameOverride = "FN SCAR-L STD",
                    NameToOrderByOverride = "SCAR-L",
                    DescriptionOverride = "FN SCAR-L STD variant. Country: Belgium, USA. 5,56x45mm. Used in special operations. Bullet muzzle velocity: 625 m/s.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("SCARLthumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("SCARL.png", 1.6f);
                        Instance.FixColliders();
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
                        firearm.BulletsPerShot = 1;
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("scar.wav")

                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Assault Rifle"),
                    NameOverride = "AS Val Silenced",
                    NameToOrderByOverride = "AS Val",
                    DescriptionOverride = "AS Val is silent killing machine. It was built on the basis of the Soviet VSS rifle. 9mm. Bullet muzzle velocity: 295 m/s.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("ASVALthumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("ASVAL.png", 1.55f);
                        Instance.FixColliders();
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
                        firearm.BulletsPerShot = 1;
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("asval.wav")

                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Shotgun"),
                    NameOverride = "Salvo-12",
                    NameToOrderByOverride = "Salvo-12",
                    DescriptionOverride = "SAT-8 Tactical with Salvo suppressor. Country: Italy. 12 Gauge. Magazine: 7+1",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("Salvo12thumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Salvo12.png", 1.5f);
                        Instance.FixColliders();
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
                        firearm.BulletsPerShot = 3;
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("salvo2.wav")

                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Glock-21 9x19",
                    NameToOrderByOverride = "Glock-21",
                    DescriptionOverride = "GLOCK-21 GEN4. Bullet muzzle velocity: 375 m/s. Ammo:.45 ACP. Country: Austria.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("Glockthumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Glock.png", 1.5f);
                        Instance.FixColliders();
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = ".45 ACP";
                        customCartridge.Damage *= 0.1f;
                        customCartridge.StartSpeed *= 1f;
                        customCartridge.Recoil *= 1f;
                        firearm.Cartridge = customCartridge;
                        firearm.BulletsPerShot = 1;
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Glock.wav")

                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sniper Rifle"),
                    NameOverride = "KN-105 RF",
                    NameToOrderByOverride = "KN-105",
                    DescriptionOverride = "Bolt-Ation Marksman rifle. Ammo: .300 5 rounds. Vortex Optics 6.25x scope.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("KN105thumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("KN-105.png", 1.4f);
                        Instance.FixColliders();
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
                        Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = ".300 Norma Mag";
                        customCartridge.Damage *= 0.1f;
                        customCartridge.StartSpeed *= 1f;
                        customCartridge.Recoil *= 1f;
                        firearm.Cartridge = customCartridge;
                        firearm.BulletsPerShot = 1;
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("KN-105.wav")

                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Brick"),
                    NameOverride = "Military Radio Com",
                    NameToOrderByOverride = "Military Radio ( PRESS F )",
                    DescriptionOverride = " (PRESS F) Military radio transmitter of the Russian FSB. I think there's a special operation going on right now.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("radiothumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("radio.png", 1f);
                        Instance.FixColliders();
                        AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 10;




                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("militaryradio.wav"),
                        };


                        Instance.FixColliders();

                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Handgrenade"),
                    NameOverride = "Stun Grenadee",
                    NameToOrderByOverride = "Stun Grenade",
                    DescriptionOverride = "Stun grenade allows you to blind and disorient the enemy during the attack.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("Flashbangthumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Flashbang.png", 1f);
                        Instance.FixColliders();
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            ModAPI.CreateParticleEffect("BigZap", Instance.transform.position);
                        };
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 50f;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentForce = 0.2f;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 0.001f;
                        ExplosiveBehaviour expl = Instance.GetComponent(typeof(ExplosiveBehaviour)) as ExplosiveBehaviour;
                        expl.Range = 1f;
                        expl.Delay = 2f;

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bulletproof Sheet"),
                    NameOverride = "Riot Shield Tooll",
                    NameToOrderByOverride = "Riot Shield",
                    DescriptionOverride = "A necessary thing for a successful assault on the building.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("RiotShieldthumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("RiotShield.png", 1.3f);
                        Instance.FixColliders();
                    }
                });

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sticky Grenade"),
                    NameOverride = "Breach Charge Devicee",
                    NameToOrderByOverride = "BreachCharge",
                    DescriptionOverride = "The best device for storming and seizing a building.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("BreachChargethumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("BreachCharge.png", 1f);
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentForce = 15f;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 0.4f;
                        Instance.FixColliders();
                    }
                });

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stunner"),
                    NameOverride = "Taser Device (Originally Scrapped)",
                    NameToOrderByOverride = "Taser",
                    DescriptionOverride = "found the sprite in files and said screw it.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("TaseThumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("taser.png", 3f);
                        Instance.FixColliders();
                    }
                });

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Hammer"),
                    NameOverride = "Breach Hammerr",
                    NameToOrderByOverride = "Breach Hammer",
                    DescriptionOverride = "If your neighbor won't open the door, then use it.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("BreachHammerthumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("BreachHammer.png", 8.4f);
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 200f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 200f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 200f;
                        Instance.FixColliders();
                    }
                });

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Tactical Knife Tool",
                    NameToOrderByOverride = "Tactical Knife",
                    DescriptionOverride = "Very sharp and effective knife.",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("Knifethumb.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("knife.png", 4f);
                        Instance.FixColliders();
                    }
                });

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                    NameOverride = "Night Vision Goggles (NVG)",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                    ThumbnailOverride = ModAPI.LoadSprite("nightvisiongogglesthumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        int PartCount = 1;
                        Instance.GetOrAddComponent<ArmorBehaviour>();
                        ArmorBehaviour armor = Instance.GetComponent<ArmorBehaviour>();
                        ArmorProperties prop = new ArmorProperties();
                        prop.armorPiece = "Head";
                        prop.armorTier = 3;
                        prop.sprite = ModAPI.LoadSprite("nightvisiongoggles.png", 1f);
                        prop.armorPoints = 150;
                        prop.offset = new Vector2(0f, 2f) * ModAPI.PixelSize;
                        armor.prop = prop;
                        armor.SetProperties();

                        if (armor.spawn)
                        {
                            armor.SetPieces = new ArmorBehaviour[PartCount - 1];
                        }
                        Instance.FixColliders();
                    }
                });

            ModAPI.Register(
                 new Modification()
                 {
                     OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                     NameOverride = "Spec Ops Helmett",
                     NameToOrderByOverride = "2",
                     DescriptionOverride = "",
                     CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                     ThumbnailOverride = ModAPI.LoadSprite("Helmetthumb.png"),
                     AfterSpawn = (Instance) =>
                     {


                         int PartCount = 1;
                         Instance.GetOrAddComponent<ArmorBehaviour>();
                         ArmorBehaviour armor = Instance.GetComponent<ArmorBehaviour>();
                         ArmorProperties prop = new ArmorProperties();
                         prop.armorPiece = "Head";
                         prop.armorTier = 3;
                         prop.sprite = ModAPI.LoadSprite("helmet1.png", 1f);
                         prop.armorPoints = 150;
                         prop.offset = new Vector2(0f, 2f) * ModAPI.PixelSize;
                         armor.prop = prop;
                         armor.SetProperties();

                         if (armor.spawn)
                         {
                             armor.SetPieces = new ArmorBehaviour[PartCount - 1];
                         }
                         Instance.FixColliders();
                     }
                 });

            ModAPI.RegisterLiquid(Price.Carbs.ID, new Price.Carbs());
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Life Syringe"),
                NameOverride = "Adrenaline Injector SR",
                NameToOrderByOverride = "seperate",
                DescriptionOverride = "It does stuff, as a thing of stuff does.",
                CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                ThumbnailOverride = ModAPI.LoadSprite("HealthSyringethumb.png"),
                AfterSpawn = (Instance) =>
                {
                    Destroy(Instance.GetComponent<LifeSyringe>());
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("HealthSyringe.png", 7, true);
                    Instance.AddComponent<Price>();
                }
            });

            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Insulator"),
                NameOverride = "Spec Ops Vest",
                NameToOrderByOverride = "3",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("COMBAT SPECIAL OPERATIONS"),
                ThumbnailOverride = ModAPI.LoadSprite("Vestthumb.png"),
                AfterSpawn = (Instance) =>
                {

                    int PartCount = 2;

                    if (!Instance.GetComponent<ArmorBehaviour>())
                    {
                        Instance.AddComponent<ArmorBehaviour>();
                    }
                    ArmorBehaviour armor = Instance.GetComponent<ArmorBehaviour>();
                    ArmorProperties prop = new ArmorProperties();
                    Vector3 offset = new Vector3(0f, 0f);
                    Vector3 scaleOffset = new Vector3(0f, 0f);
                    prop.armorPiece = "UpperBody";
                    prop.armorTier = 3;
                    prop.sprite = ModAPI.LoadSprite("vest_top.png");
                    prop.offset = offset;
                    prop.scaleOffset = scaleOffset;
                    prop.armorPoints = 350;
                    armor.prop = prop;
                    armor.SetProperties();

                    ArmorProperties[] armProp = new ArmorProperties[PartCount - 1];

                    armProp[0].sprite = ModAPI.LoadSprite("vest_middle.png");
                    armProp[0].armorPiece = "MiddleBody";
                    armProp[0].offset = offset;
                    armProp[0].armorTier = 2;
                    armProp[0].scaleOffset = scaleOffset;
                    armProp[0].armorPoints = 350;

                    if (armor.spawn)
                    {
                        armor.SetPieces = new ArmorBehaviour[PartCount - 1];
                        armor.SpawnOtherParts(armProp);
                    }
                    Instance.FixColliders();
                }
            });
        }
    };
        public class Price : SyringeBehaviour
        {
            public override string GetLiquidID() => "priceID";


            public class Carbs : TemporaryBodyLiquid
            {
                const string AdrenalinID = "priceID";

                public const string ID = "priceID";

                public Carbs()
                {
                    Color = new Color(1f, 1f, 1f, 0f);
                }

                public override void OnEnterLimb(LimbBehaviour limb)
                {
                    limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid(LifeSyringe.LifeSerumLiquid.ID), 1);
                }
                public override void OnUpdate(BloodContainer c)
                {
                }

                public override void OnEnterContainer(BloodContainer container)
                {
                }

                public override void OnExitContainer(BloodContainer container)
                {
                }

            };
        };
}
