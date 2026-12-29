using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using UnityEngine.Events;
namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            Liquid.Register("synthblood", (Liquid)new synthblood());
            CategoryBuilder.Create("Indio", "Tupi",ModAPI.LoadSprite("t2.png"));


ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Spear"),
                    NameOverride = "Common Spear",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Forged for piercing, perfect for a quick and brutal impale.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K1.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K1.png", 1f);
						Instance.FixColliders();
          }
      }
  );            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Spear"),
                    NameOverride = "Explosive Spear",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A spear with a couple of tiny charges that pack a big punch. Perfect for when you want to turn a stab into a demolition job.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K8.png"),
                    AfterSpawn = (Instance) =>
                    {
            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K1.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K8.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/K8g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
{
                            ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters
                            {
                                Position = Instance.transform.position,
                                CreateParticlesAndSound = true,
                                LargeExplosionParticles = false,
                                DismemberChance = 100f,
                                FragmentForce = 2,
                                FragmentationRayCount = 32,
                                Range = 1
                            });
 UnityEngine.Object.Destroy(Instance);
                        };
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Hunting Knife",
                    NameToOrderByOverride = "A",
                    DescriptionOverride = "Standard Hunting Knife.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K2.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K2.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K2.png");
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Combat Knife",
                    NameToOrderByOverride = "A",
                    DescriptionOverride = "Standard issue. Perfect for war cri... I mean, self-defense.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K11.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K11.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K11.png");
                    }
                }
            );
          ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Explosive Knife",
                    NameToOrderByOverride = "A",
                    DescriptionOverride = "Handmade explosive crafted by tribals who believe a knife should do more than just stab.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K9.png"),
                    AfterSpawn = (Instance) =>
                    {
            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K2.png", 10);
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.40f;
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K9.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/K9g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
{
                            ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters
                            {
                                Position = Instance.transform.position,
                                CreateParticlesAndSound = true,
                                LargeExplosionParticles = false,
                                DismemberChance = 1f,
                                FragmentForce = 1,
                                FragmentationRayCount = 20,
                                Range = 1
                            });
 UnityEngine.Object.Destroy(Instance);
                        };
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Throwing Knife",
                    NameToOrderByOverride = "A",
                    DescriptionOverride = "Rusty enough to make you question if the cut or the infection will get you first.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K3.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.10f;
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K3.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K3.png");
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Spear"),
                    NameOverride = "Sharp Pole",
                    NameToOrderByOverride = "A",
                    DescriptionOverride = "But it works wonders for keeping people away... or displaying their heads up close.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K4.png", 5f),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K4.png", 1f);
                        Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.50f;
						Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "Sharp Bone Implant 1",
                    NameToOrderByOverride = "A",
                    DescriptionOverride = "A cybernetic monstrosity where a human spine is ripped out, sharpened, and turned into a deadly weapon. Brutal, visceral, and primal.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K6.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K6.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K6.png");
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Sharp Bone Implant 2",
                    NameToOrderByOverride = "A",
                    DescriptionOverride = "A rustic cybernetic implant crafted from human and bird bones. A bird's beak forms the sharp tip, while a human skull completes the gruesome ensemble. Sick in every sense of the word.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K7.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K7.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K7.png");
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "Irontec AMP Blade",
                    NameToOrderByOverride = "A",
                    DescriptionOverride = "Made by Irontec Solutions, this implanted blade doesn’t just pierce skin—it pierces souls.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K10.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K10.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K10.png");
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Tribal Double Pipe",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Two pipes that make a loud boom. Just be sure to use it point-blank, since those savages prefer their kills messy.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A8.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A8s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A8.png", 1f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A8.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 6;

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.32f, 0.10f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = "12g";
                        customCartridge.Damage = 15f;
                        customCartridge.Recoil = 0.2f;
                        customCartridge.ImpactForce = 0.8f;
                        customCartridge.StartSpeed = 1f;
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = false;
                        firearm.InitialInaccuracy = 0.13f;
                        firearm.casingPosition = new Vector2(0.28f, 0.02f);
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A8.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Irontec DBAM 12",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A beltfed shotgun in your arm.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A18.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A18s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A18.png", 1f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A18.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 6;

var cuObject = new GameObject("glow"); 
                        cuObject.transform.SetParent(Instance.transform);
                        cuObject.transform.localPosition = new Vector3(0f, 0f);
                        cuObject.transform.localScale = new Vector3(1f, 1f);
                        cuObject.transform.rotation = Instance.transform.rotation;
                        var cuSprite = cuObject.AddComponent<SpriteRenderer>();
                        cuSprite.sprite = ModAPI.LoadSprite("Sprites/A18g.png");
                        cuSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        cuSprite.sortingLayerName = "Foreground";
                        cuSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A18c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A18ca.png");

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.32f, 0.10f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = "12g";
                        customCartridge.Damage = 10f;
                        customCartridge.Recoil = 0.1f;
                        customCartridge.ImpactForce = 0.05f;
                        customCartridge.StartSpeed = 1f;
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = true;
                        firearm.InitialInaccuracy = 0.05f;
                        firearm.casingDirection = new Vector2(-0.32f, -0.15f);
                        firearm.casingPosition = new Vector2(-0.32f, 0.02f);
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A8.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Irontec 12g belt", 
        NameToOrderByOverride = "A1", 
        DescriptionOverride = "The mecanism grabs and extracts each round.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Zanicom APDA", 
        NameToOrderByOverride = "A1", 
        DescriptionOverride = "The Arm Personal Digital Assistant developed by Zanicom. While not widely popular, it proves invaluable in remote environments like the jungle.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/DD11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/DD11.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/DD11g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
      }
   }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Tribal Big Pipe",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A damn pipe that happens to fire .50 rounds. Perfect for when you want to turn someone into mist.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A5.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A5s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A5.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A5.png");

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.82f, 0.055f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = "50 BMG";
                        customCartridge.Damage = 150f;
                        customCartridge.Recoil = 1.6f;
                        customCartridge.ImpactForce = 2f;
                        customCartridge.StartSpeed = 9f;
                        firearm.Cartridge = customCartridge;
                        firearm.AutomaticFireInterval = 1.1f;
                        firearm.EjectShells = false;
                        firearm.casingPosition = new Vector2(0.28f, 0.02f);
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A5.wav"),
                        };
                    }
                }
            );

ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Boltec N6520",
                    DescriptionOverride = "Easy manage pistol for those hard boiled fellas.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A1s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A1.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A1.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.11f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.32f, 0.10f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A1.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = "10mm";
                        customCartridge.Damage = 21.5f;
                        customCartridge.Recoil = 1f;
                        customCartridge.ImpactForce = 1f;
                        firearm.Cartridge = customCartridge;

            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Taurus CTT2032",
                    DescriptionOverride = "Better hold on tight, because she's a wild one.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A2s.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A2c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A2.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A2.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.05f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.29f, 0.10f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A2a.wav"),
                ModAPI.LoadSound("Sounds/A2b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = "10mm";
                        customCartridge.Damage = 25.5f;
                        customCartridge.Recoil = 0.50f;
                        customCartridge.ImpactForce = 0.55f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.10f;
                        firearm.Automatic = true;
            
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Kalatek AK2062",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "An old, reliable assault rifle. Easy to handle, so simple even a kid could manage it.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A3.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A3s.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A3c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A3.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A3.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.76f, 0.050f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x39mm");
                        customCartridge.name = "5mm";
                        customCartridge.Damage = 12f;
                        customCartridge.Recoil = 0.9f;
                        customCartridge.ImpactForce = 0.5f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(-0.11f, 0.02f);
                        firearm.Automatic = true;
                        firearm.AutomaticFireInterval = 0.091f;

                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A3.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "IMBEL AM233",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A semi-auto hunting rifle built for precision and durability. Rugged, dependable, and with a kick strong enough to bring down any cyborg or mutant in the wild.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A4.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A4s.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A4c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A4.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A4.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.76f, 0.050f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm");
                        customCartridge.name = ".223";
                        customCartridge.Damage = 35f;
                        customCartridge.Recoil = 1.0f;
                        customCartridge.ImpactForce = 1.5f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(-0.16f, 0.02f);

                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A4.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "IMBEL AGLC-M2",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Crude, but reliable enough for the tribals who don’t mind a little rust between shots.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A6.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A6s.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A6c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A6.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A6.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.83f, 0.057f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm");
                        customCartridge.name = "7.62x51mm";
                        customCartridge.Damage = 20f;
                        customCartridge.Recoil = 1f;
                        customCartridge.ImpactForce = 0.8f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(-0.21f, 0.02f);
                        firearm.AutomaticFireInterval = 0.091f;

                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A6.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "IMBEL AGLC-GG2",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Those savages think that bigger is better. Well, the GG2 is their answer. With an absurdly long barrel for those who believe size matters in every sense.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A7.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A7s.png");

                        var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A7g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A7.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A7.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(1.36f, 0.042f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm");
                        customCartridge.name = ".308";
                        customCartridge.Damage = 42f;
                        customCartridge.Recoil = 2f;
                        customCartridge.ImpactForce = 1f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(-0.77f, 0.02f);
                        firearm.AutomaticFireInterval = 0.091f;

                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A7.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Boltec Mk.50 BFC",
                    DescriptionOverride = "That's a big fucking cannon. Spits lead like a beast.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A9.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A9s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A9g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A9c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A9.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A9.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.15f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(1.02f, 0.05f);

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A9ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A9a.wav"),
                ModAPI.LoadSound("Sounds/A9b.wav"),
                ModAPI.LoadSound("Sounds/A9c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = ".50";
                        customCartridge.Damage = 87f;
                        customCartridge.Recoil = 1f;
                        customCartridge.ImpactForce = 0.05f;
                        firearm.Cartridge = customCartridge;
                        firearm.AutomaticFireInterval = 0.25f;
                        firearm.Automatic = true;
            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Boltec Ultramag",
                    DescriptionOverride = "Well crafted and kicks like a mule, making a hell of a mess",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A10.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A10s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A10g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A10c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A10.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A10.png");
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.15f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.36f, 0.12f);

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A10ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A10a.wav"),
                ModAPI.LoadSound("Sounds/A10b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = "14mm";
                        customCartridge.Damage = 85f;
                        customCartridge.Recoil = 1f;
                        customCartridge.ImpactForce = 1.5f;
                        firearm.Cartridge = customCartridge;
            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Kalatek Krunker-04",
                    DescriptionOverride = "A 14mm Russian monster. Hits harder than a freight train—pray you're not on the wrong end.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A22.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A22s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A22g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A22c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A22.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A22.png");
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.10f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.36f, 0.10f);

                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            ModAPI.CreateParticleEffect("FuseBlown", Instance.GetComponent<CanShoot>().BarrelPosition);
                        };

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A22ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A10a.wav"),
                ModAPI.LoadSound("Sounds/A10b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = "14mm Russian";
                        customCartridge.Damage = 100f;
                        customCartridge.Recoil = 1.5f;
                        customCartridge.ImpactForce = 2f;
                        firearm.Cartridge = customCartridge;
            
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Kalatek PT Grade 32",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "With this hand cannon, every shot hits like a wrecking ball.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A11.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A11s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A11g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A11c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";


                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A11.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A11.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 2;

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A11ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(1.16f, 0.010f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = ".50";
                        customCartridge.Damage = 200f;
                        customCartridge.Recoil = 2.5f;
                        customCartridge.ImpactForce = 1f;
                        customCartridge.PenetrationRandomAngleMultiplier = 10f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(-0.77f, 0.02f);

                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A11a.wav"),
                            ModAPI.LoadSound("Sounds/A11b.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Irontec SAM CI 22",
                    DescriptionOverride = "Silenced Arm-Mounted .22 Cannon Implant. It may be 'just' a .22, but nothing says 'shut up' like a silenced cannon in your arm.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A12.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A12s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A12.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A12g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        Instance.FixColliders();

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A12ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);         

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A12.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.10f, 0.03f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.25f, -0.01f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A12a.wav"),
                ModAPI.LoadSound("Sounds/A12b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = ".22";
                        customCartridge.Damage = 0.75f;
                        customCartridge.Recoil = 0.05f;
                        customCartridge.ImpactForce = 0.02f;
                        firearm.Cartridge = customCartridge;

            
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Irontec VX-Serpentis",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "This wrist-mounted crossbow is seamlessly integrated into the user's forearm. It fires thin blades coated with an corrosive acid compound.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A23.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A23.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A23g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        Instance.FixColliders();
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("8mm Acid Composite Dart");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 2f;
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();

Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(0.30f, 0.02f);
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Irontec VX-Serpentis Mount", 
        NameToOrderByOverride = "A1", 
        DescriptionOverride = " This mount provides a secure alternative for those without cybernetic arms.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A23m.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A23m.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/A23mg.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Middle";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 0;
      }
   }
);
ModAPI.Register(
            new Modification()
            {

                OriginalItem = ModAPI.FindSpawnable("Crossbow Bolt"),
                NameOverride = "8mm Acid Composite Dart",
                NameToOrderByOverride = "A1",
                DescriptionOverride = "Handle with care, it's not just a sting. In seconds, it turns flesh and skin into liquid.",
                CategoryOverride = ModAPI.FindCategory("Indio"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A23k.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A23k.png");
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.10f;
                    Instance.AddComponent<PoisonedMeleeBehaviour>();
            Instance.FixColliders();
                }
            });
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Boltec Newo Gun",
                    DescriptionOverride = "An aussie submachine gun with a messed-up look but damn fine firepower.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A13.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A13s.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A13g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A13.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A13.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.05f, 0.03f);
                        Instance.GetComponent<FirearmBehaviour>().casingDirection = new Vector2(0.05f, -0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.55f, -0.05f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A13a.wav"),
                ModAPI.LoadSound("Sounds/A13b.wav"),
                ModAPI.LoadSound("Sounds/A13c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "9mm";
                        customCartridge.Damage = 5f;
                        customCartridge.Recoil = 0.5f;
                        customCartridge.ImpactForce = 0.05f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.10f;
                        firearm.Automatic = true;
            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Boltec 'Tuc-Tuc' SSX2051",
                    DescriptionOverride = "Famous in the streets, now in the jungle. Cheap and easy to manage.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A14.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A14s.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A14c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A14.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A14.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.11f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.32f, 0.10f);


                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A14a.wav"),
                ModAPI.LoadSound("Sounds/A14b.wav"),
                ModAPI.LoadSound("Sounds/A14c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "9mm";
                        customCartridge.Damage = 10f;
                        customCartridge.Recoil = 0.5f;
                        customCartridge.ImpactForce = 0.05f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.15f;
                        firearm.Automatic = true;
            
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Kalatek Siberia Lake",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A russian grenade launcher that fires a 35mm grenade that brutally explodes it target.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A15.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A15.png");
                        Instance.FixColliders();
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("35mm");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 2f;
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(0.84f, 0.015f);
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stielhandgranate"),
                    NameOverride = "35mm",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Will explode, what a mess.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A15k.png"),
                    AfterSpawn = (Instance) =>
                    {
            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A15k.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A15k.png");
                        Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 0f;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 1f;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 1f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 0f;
                        Instance.GetComponent<ExplosiveBehaviour>().BallisticShrapnelCount = 0;
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "IMBEL 'Tucuruvi' FA-15",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "For when you need to clear a favela or just impress your neighbors at the shooting range.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A16.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A16s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A16g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A16c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A16.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A16.png");

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.66f, 0.050f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x39mm");
                        customCartridge.name = "7.62mm";
                        customCartridge.Damage = 24f;
                        customCartridge.Recoil = 0.9f;
                        customCartridge.ImpactForce = 0.5f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(0.21f, 0.02f);
                        firearm.Automatic = true;
 	                firearm.AutomaticFireInterval = 0.13f;

                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A16a.wav"),
                            ModAPI.LoadSound("Sounds/A16b.wav"),
                            ModAPI.LoadSound("Sounds/A16c.wav"),
                            ModAPI.LoadSound("Sounds/A16d.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Taurus QDP2045",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "This .45 packs a punch strong enough to rattle your bones and snap a finger if you’re not careful.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A17.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A17s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A17g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A17c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A17.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A17.png");

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.26f, 0.10f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = ".45";
                        customCartridge.Damage = 18f;
                        customCartridge.Recoil = 0.75f;
                        customCartridge.ImpactForce = 0.75f;
                        firearm.Cartridge = customCartridge;

            
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A17a.wav"),
                            ModAPI.LoadSound("Sounds/A17b.wav"),
                            ModAPI.LoadSound("Sounds/A17c.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Boltec M2047 AC",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "An american auto carbine designed to rip through anything in its path.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A19.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A19s.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A19c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A19.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A19.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.79f, 0.081f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm");
                        customCartridge.name = "7.62mm";
                        customCartridge.Damage = 24f;
                        customCartridge.Recoil = 1.0f;
                        customCartridge.ImpactForce = 0.50f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.10f;
                        firearm.Automatic = true;
                        firearm.casingPosition = new Vector2(-0.10f, 0.02f);

                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A16a.wav"),
                            ModAPI.LoadSound("Sounds/A16b.wav"),
                            ModAPI.LoadSound("Sounds/A16c.wav"),
                            ModAPI.LoadSound("Sounds/A16d.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "IMBEL 'Carcará' FAB-54",
                    DescriptionOverride = "Bullpup assault rifle, a fierce, true Brazilian pride! Built tough enough to leave a mess of anyone in its sights.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A20.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A20s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A20g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A20c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A20.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A20.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.29f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.64f, 0.14f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A20a.wav"),
                ModAPI.LoadSound("Sounds/A20b.wav"),
                ModAPI.LoadSound("Sounds/A20c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("5.56x45mm");
                        customCartridge.name = "5.56mm";
                        customCartridge.Damage = 20f;
                        customCartridge.Recoil = 0.75f;
                        customCartridge.ImpactForce = 0.20f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.10f;
                        firearm.Automatic = true;
            
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Taurus PT2028-C",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A tough auto .45, built to endure, ready to unleash lead.",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A21.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A21s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A21g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A21.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A21.png");

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.29f, 0.10f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = ".45";
                        customCartridge.Damage = 24f;
                        customCartridge.Recoil = 0.75f;
                        customCartridge.ImpactForce = 1.0f;
                        firearm.Cartridge = customCartridge;

            
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A21a.wav"),
                            ModAPI.LoadSound("Sounds/A21b.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Krautec Sturmbrecher G44 (Madeira Version)",
                    DescriptionOverride = "Straight from Germany! Brazilian forces likes some Krautec gear, specially the weird ones.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A24.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A24s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A24g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A24c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A24.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A24.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.72f, 0.03f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A24a.wav"),
                ModAPI.LoadSound("Sounds/A24b.wav"),
                ModAPI.LoadSound("Sounds/A24c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("5.56x45mm");
                        customCartridge.name = "4,7mm caseless";
                        customCartridge.Damage = 25f;
                        customCartridge.Recoil = 0.50f;
                        customCartridge.ImpactForce = 0.50f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.10f;
                        firearm.Automatic = true;
                        firearm.EjectShells = false;
        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Tribal Punk 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Should I go with the spear for that classic vibe, or grab the rifle for some bang?'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/T1.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Tribal Punk 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Man, I love those sticks that go boom!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/T2.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Tribal Punk 3",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'People around here don’t trust you. Neither do I.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T3.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/T3.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Tribal Punk 4",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Some of the cyborgs around here have shiny eyes; they're so pretty!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T4.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/T4.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Tribal Punk 5",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Im the Choosen Fucking One!",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T5.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/T5.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Tribal Punk 6",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'No! Im the Choosen Fucking One!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T6.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/T6.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Tribal Punk 7",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'The cannibals come alive at night, and they’re always on the hunt.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T7.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/T7.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cyborg Tribal Punk",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Look at me, my eyes glow!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T8.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/T8.png");
                        var flesh = ModAPI.LoadTexture("Sprites/T8f.png");
                        var bone = ModAPI.LoadTexture("Sprites/T8b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/T8g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  
var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
                            body.BaseStrength += 2f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cannibal 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Hope you taste as good as you look!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C1.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                var arm3 = Instance.transform.Find("Head");
                var phys3 = arm3.GetComponent<PhysicalBehaviour>();
                var prop3 = ModAPI.FindPhysicalProperties("Human");
                prop3.Sharp = true;
                prop3.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, true),
                       };
                phys3.Properties = prop3;
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cannibal 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Just one more step, and you’ll be my snack.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C2.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                var arm3 = Instance.transform.Find("Head");
                var phys3 = arm3.GetComponent<PhysicalBehaviour>();
                var prop3 = ModAPI.FindPhysicalProperties("Human");
                prop3.Sharp = true;
                prop3.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, true),
                       };
                phys3.Properties = prop3;
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cannibal 3",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'I'll impale you and roast you alive!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C3.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C3.png");
                        var flesh = ModAPI.LoadTexture("Sprites/C3f.png");
                        var bone = ModAPI.LoadTexture("Sprites/C3b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                var arm3 = Instance.transform.Find("Head");
                var phys3 = arm3.GetComponent<PhysicalBehaviour>();
                var prop3 = ModAPI.FindPhysicalProperties("Human");
var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 


                        var head = Instance.transform.GetChild(5);
                        var childObject = new GameObject("Cabos");
                        childObject.transform.SetParent(head);
                        childObject.transform.localPosition = new Vector3(-0.014f, 0.014f);
                        childObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/C3h.png");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.sortingOrder += 1;

            var upb = Instance.transform.Find("Body").Find("UpperBody");
            var upbObject = new GameObject("jacket");
            upbObject.transform.SetParent(upb);
            upbObject.transform.localPosition = new Vector3(0f, 0f);
            upbObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            upbObject.transform.localScale = new Vector3(1f, 1f);
            var upbSprite = upbObject.AddComponent<SpriteRenderer>();
            upbSprite.sprite = ModAPI.LoadSprite("Sprites/C3j.png");
            upbSprite.sortingLayerName = "Foreground";
            upbSprite.sortingOrder += 1;            

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Gorse");
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }
                prop3.Sharp = true;
                prop3.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, true),
                       };
                phys3.Properties = prop3;
                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
                      }
                    }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cannibal 4",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'I'll fill you with bullets and make you the main course, with extra lead!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C4.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C4.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                var arm3 = Instance.transform.Find("Head");
                var phys3 = arm3.GetComponent<PhysicalBehaviour>();
                var prop3 = ModAPI.FindPhysicalProperties("Human");
                prop3.Sharp = true;
                prop3.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, true),
                       };
                phys3.Properties = prop3;

            var upb = Instance.transform.Find("Body").Find("UpperBody");
            var upbObject = new GameObject("jacket");
            upbObject.transform.SetParent(upb);
            upbObject.transform.localPosition = new Vector3(0f, 0f);
            upbObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            upbObject.transform.localScale = new Vector3(1f, 1f);
            var upbSprite = upbObject.AddComponent<SpriteRenderer>();
            upbSprite.sprite = ModAPI.LoadSprite("Sprites/C3j.png");
            upbSprite.sortingLayerName = "Foreground";
            upbSprite.sortingOrder += 1;

            var person = Instance.GetComponent<PersonBehaviour>();

            person.SetBodyTextures(skin, flesh, bone);    

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cannibal 5",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'I'll skewer your eyes like a kebab!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C5.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C5.png");
                        var flesh = ModAPI.LoadTexture("Sprites/C5f.png");
                        var bone = ModAPI.LoadTexture("Sprites/C5b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                var arm3 = Instance.transform.Find("Head");
                var phys3 = arm3.GetComponent<PhysicalBehaviour>();
                var prop3 = ModAPI.FindPhysicalProperties("Metal");

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Gorse");
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;

                        }
                prop3.Sharp = true;
                prop3.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.right, 0f, 0.0f, false, true),
                       };
                phys3.Properties = prop3;
                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
                      }
                    }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cannibal 6",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'I will eat your ass!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C6.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/C6.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                var arm3 = Instance.transform.Find("Head");
                var phys3 = arm3.GetComponent<PhysicalBehaviour>();
                var prop3 = ModAPI.FindPhysicalProperties("Human");
                prop3.Sharp = true;
                prop3.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, true),
                       };
                phys3.Properties = prop3;
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cyborg Cannibal 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'ME SKIN YOU ALIVE! ME HUNGRY FOR FLESH!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/CA1.png"),
                    AfterSpawn = (Instance) =>

                    {
                        var skin = ModAPI.LoadTexture("Sprites/CA1.png");
                        var flesh = ModAPI.LoadTexture("Sprites/CA1f.png");
                        var bone = ModAPI.LoadTexture("Sprites/CA1b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                var arm3 = Instance.transform.Find("Head");
                var phys3 = arm3.GetComponent<PhysicalBehaviour>();
                var prop3 = ModAPI.FindPhysicalProperties("Metal");

Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/CA1g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top";

var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 
                prop3.Sharp = true;
                prop3.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.right, 0f, 0.02f, false, true),
                       };
                phys3.Properties = prop3;
                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
                      }
                    }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cyborg Cannibal 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'GIVE ME YOUR FACE! NOW!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C7.png"),
                    AfterSpawn = (Instance) =>

                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/C7.png");
                        var flesh = ModAPI.LoadTexture("Sprites/C7f.png");
                        var bone = ModAPI.LoadTexture("Sprites/C7b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                var arm3 = Instance.transform.Find("Head");
                var phys3 = arm3.GetComponent<PhysicalBehaviour>();
                var prop3 = ModAPI.FindPhysicalProperties("Metal");
Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/C7g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top";
var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 
                prop3.Sharp = true;
                prop3.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, true),
                       };
                phys3.Properties = prop3;
                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
                      }
                    }
                }
            );

ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Slaver 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Try not to break too many bones, I still gotta sell you.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/SL1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/SL1.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Slaver 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'You’re just a paycheck with a heartbeat.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/SL2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/SL2.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Slaver 3",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Oh, you like babbling in your gibberish? How about I tighten this collar until your words sound like choking?'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/SL6.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/SL6.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Slaver 4",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Relax, it's just business. The sooner you accept that you're property now, the easier it'll be for both of us.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/SL7.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/SL7.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cyborg Slaver 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'You can scream all you want, fleshbag. I’ve had half my brain replaced, and the other half doesn’t care. Now, get in the cage or I’ll tear off what's left of you.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/SL3.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/SL3.png");
                        var flesh = ModAPI.LoadTexture("Sprites/SL3f.png");
                        var bone = ModAPI.LoadTexture("Sprites/SL3b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/SL3g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.35f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsAndroid = true;

                        }
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cyborg Slaver 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Get in the cage, fleshbag. Or I'll drag what's left of you in.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/SL9.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/SL9.png");
                        var flesh = ModAPI.LoadTexture("Sprites/SL9f.png");
                        var bone = ModAPI.LoadTexture("Sprites/SL9b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

            var upb = Instance.transform.Find("Body").Find("UpperBody");
            var upbObject = new GameObject("jacket");
            upbObject.transform.SetParent(upb);
            upbObject.transform.localPosition = new Vector3(0f, 0f);
            upbObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            upbObject.transform.localScale = new Vector3(1f, 1f);
            var upbSprite = upbObject.AddComponent<SpriteRenderer>();
            upbSprite.sprite = ModAPI.LoadSprite("Sprites/SL9j.png");
            upbSprite.sortingLayerName = "Foreground";
            upbSprite.sortingOrder += 1;


   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/SL9g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  
var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
                            body.BaseStrength += 2f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.IsZombie = true;
                            body.HasBrain = false;
                            body.HasLungs = false;
                        }
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Slave 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Please, no! I’ll do anything else, just don’t send me to the mines!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/SL4.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/SL4.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Slave 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'I… I don’t wanna go! Please, not there. I know what he does to the girls!'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/SL5.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/SL5.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Militia 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Remember, shoot first, ask questions never. We don't got time for second chances.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/O1.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Militia 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'If you’re lost out here, better pray we find you before something else does. Or don’t, it’s not like we care.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O2.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/O2.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Militia 3",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Rules? Laws? Out here, we make them up as we go. Now step back, before I decide you’re part of the problem.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O3.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/O3.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Militia Cyborg 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'A comedian, huh? Fuck off, I don’t have time for your inane faggotry.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O4.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/O4.png");
                        var flesh = ModAPI.LoadTexture("Sprites/O4f.png");
                        var bone = ModAPI.LoadTexture("Sprites/O4b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/O4g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  
var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
                            body.BaseStrength += 2f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Militia Cyborg 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Better back off now, idiot. I’m faster than you’ll ever be, and you won’t even see it coming.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O5.png"),
                    AfterSpawn = (Instance) =>
        {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/O5.png");
                        var flesh = ModAPI.LoadTexture("Sprites/O5f.png");
                        var bone = ModAPI.LoadTexture("Sprites/O5b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/O5g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.ImpactPainMultiplier += 0.01f;
                            body.IsZombie = true;
                        }
                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
                      }
                    }
                }
            ); 
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "The Crusader",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Faith is not forged in tranquility, brother, but in the fire and steel of trial. May our cause endure, even amidst the ruin.'",
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/MS1.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/MS1.png");
                        var flesh = ModAPI.LoadTexture("Sprites/MS1f.png");
                        var bone = ModAPI.LoadTexture("Sprites/MS1b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


            var upb = Instance.transform.Find("Body").Find("UpperBody");
            var upbObject = new GameObject("gola");
            upbObject.transform.SetParent(upb);
            upbObject.transform.localPosition = new Vector3(0f, 0f);
            upbObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            upbObject.transform.localScale = new Vector3(1f, 1f);
            var upbSprite = upbObject.AddComponent<SpriteRenderer>();
            upbSprite.sprite = ModAPI.LoadSprite("Sprites/MSA2c.png");
            upbSprite.sortingLayerName = "Foreground";
            upbSprite.sortingOrder += 1;

   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/MS1g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.35f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsAndroid = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
            ModAPI.Register(
            new Modification()
            {
            OriginalItem = ModAPI.FindSpawnable("Human"),
            NameOverride = "The Apex Predator",
            NameToOrderByOverride = "A2",
            DescriptionOverride = "'THE BLOOD IS NEVER ENOUGH... I NEED MORE! ALWAYS MORE!'",
            CategoryOverride = ModAPI.FindCategory("Indio"),
            ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C8.png"),
            AfterSpawn = (Instance) =>
            {
                       var skin = ModAPI.LoadTexture("Sprites/C8.png");
                        var flesh = ModAPI.LoadTexture("Sprites/C8f.png");
                        var bone = ModAPI.LoadTexture("Sprites/C8b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone, 1);
                var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                var arm3 = Instance.transform.Find("Head");
                var phys1 = arm1.GetComponent<PhysicalBehaviour>();
                var phys3 = arm3.GetComponent<PhysicalBehaviour>();
                var prop = ModAPI.FindPhysicalProperties("Metal");
                var prop3 = ModAPI.FindPhysicalProperties("Metal");

Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/C8g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top";

var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 2f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.35f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsAndroid = true;
                        }

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 

                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
            } 
                prop.Sharp = true;
                prop.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.down, 0f, 0.1f, false, true),
                       };

                prop3.Sharp = true;
                prop3.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.right, 0f, 0.1f, false, true),
                       };
                phys1.Properties = prop;
                var phys2 = arm2.GetComponent<PhysicalBehaviour>();
                phys2.Properties = prop;
                phys3.Properties = prop3;
          }
      }
  );  
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Woke Up Like This", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Just rolled out of bed.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Military Tribal", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Perfect for those who value straight cuts.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "The Alpha", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Wild and free.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Male One", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Kinda civilized", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Female One", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Still civilized", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Cool Dreads", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Who needs a comb?", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Nanam Cut", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "For typical nomad gals", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Wild Bun", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Imagine the smell.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Mohawk and Bun", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "That's freaking wild.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kuruminha", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Brazilian indian girl cut.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H21.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H21.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Spike Mohawk", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "For the mean ones.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H10.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Savage Mohawk", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Wild, brutal, and unapologetically messy.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H11.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Rough Cut", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "For those who hate hair.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blue Tail", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "A messy ponytail dyed blue, kinda unique around here.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Devil", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Dig.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Green Black White", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Bury Me.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blue Digger", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Underneath.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Red Skewer", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Everything that I am.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H17.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Road Butcher", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "For the roadkillers who lives on the edge.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H18.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H18.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Short Dread", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Ideal for those who want to show off their wild rebellious spirit.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H19.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H19.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Shaved Tail", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Edgy and elegant.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H20.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H20.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Dirty Money", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Short and shaved cut.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H22.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H22.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Casualty Maker", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Really plain cut.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H23.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H23.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Who Cares?", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "I don't. Just pay me.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H24.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H24.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "War Crimes", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Did your family died there? What a shame...", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H25.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H25.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "No Questions Asked", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Less talk, more money.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H26.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H26.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blood Debt", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "If you don't pay, you get a reminder in lead, because negotiations are for people who can afford them.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H27.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H27.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Rebel's Cut", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "I’m here to clean up the chaos by causing a bit more of it. It’s all part of the job.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H28.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H28.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Off the Books", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Only the winners write history, and I’m here to make sure my chapter’s a bestseller.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H29.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H29.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Profit Cut", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Calculated and close, perfect when profit is priority and comfort’s just a bonus.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H30.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H30.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Enforcer Style", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Rough style, the look of someone who settles things by force.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H31.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H31.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Auction Look", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Clean and charming, as if to put value on what’s meant to be sold.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H32.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H32.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Scalp Tax", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "A slaver’s classic, shaved down to the essentials, leaving nothing but a shiny dome to prove they’re all business.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H33.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H33.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Crop Watcher", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "For those always watching their prey.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H34.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H34.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Torso Belt (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Carry somethings.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Torso Belt (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Around the world, around the world.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Normal Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It's normal.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Leather Shoulder", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It's protective.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Pockets Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Go get your stuff.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Bag (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It's a mess, but at least have a lot space.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Bag (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Happy Trails.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Rifle Ammo Shoulder", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Easier acess.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Rifle Ammo Forearm", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Even easier acess.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S10.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Leather Cloak", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = " Just to keep the dust off.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S11.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/S11a.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;	
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Leather Forearm (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "You can stop bullets with it.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Leather Forearm (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Protect your arms, savage.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Savage Skirt 1", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For the females.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/S8.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Savage Skirt 2", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For the males.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/S13.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Savage Skirt 3", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For the males.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/S14.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Savage Skirt 5", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For the females.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S17.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/S17.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Savage Skirt 6", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For the females.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S18.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S18.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/S18.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Strap 1", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A simple small strap.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Strap 2", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A strap that wraps around half of the upper arm.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Forearm Acessory", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A wristband made of rugged leather and small bones.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S20.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S20.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Collar 1", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A simple string of bones tied together.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S19.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S19.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Collar 2", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A symbol of faith among the few Christian tribals.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S21.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S21.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Collar 3", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A crude amulet, crafted from the bones of fallen foes.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S22.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S22.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Makeshift Steel Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A rugged, hastily assembled suit of armor made from repurposed steel plates and industrial materials.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S23a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S23a.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Makeshift Steel Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It'll stop a knife, maybe even a bullet, but don't expect it to save your life.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S23b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S23b.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Makeshift Steel Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Offers decent head protection, but don't rely on the tech, you'll be guessing half the time.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S23d.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S23d.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/S23dg.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Makeshift Steel Shoulder (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It won’t stop a tank round, but it'll make you feel a bit tougher.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S23c1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S23c.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Makeshift Steel Shoulder (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Some old junk welded onto your shoulders.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S23c2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S23c.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Stielhandgranate"),
        NameOverride = ".50 HE Ammo Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Hope nobody hits you while you're wearing this. The tribals sometimes use it as fireworks.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/S24.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/S24.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Crusader Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "He was sent by the Reformed Jesuit Order to aid both the Jesuits and the Tribals during the Acre Crisis.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/MSA1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/MSA1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/MSA1g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Crusader Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "His real name is Michael Dimas.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/MSA2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/MSA2.png");

            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Crusader Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "He is from a secluded catholic community in the heart of Lancaster County, Pennsylvania. Following his calling, he became a Jesuit and, after the Second Civil War, he took up the mantle of a Jesuit combatant.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/MSA3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/MSA3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Crusader Armor Robes", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "In the war, he defended the community from the Libertarian Vanguard, a far-left terrorist group from the county that, during the Civil War, took advantage of the chaos to attack churches and Catholic communities.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/MSA4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/MSA4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/MSA4.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Crusader Armor Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It features a special compartment for his rosary and a slot for a small devotional book.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/MSA7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/MSA7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Crusader Armor Shoulder (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "His saint of devotion is Saint George. Before each battle, he prays to him for strength and guidance.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/MSA5a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/MSA5a.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Crusader Armor Shoulder (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "He is pious, merciful, and above all, Just. During the war, he witnessed how the violence of battle left no room for mercy. He came to understand that justice, though often brutal, was sometimes the only way to restore balance.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/MSA5b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/MSA5b.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Crusader Arm PDA (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It’s his arm PDA. It only contains a journal, maps, and the Holy Bible in digital text.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/MSA6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/MSA6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/MSA6g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Crusader Arm Protection", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Although skilled in combat, the Crusader spends most of his time praying, studying, and assisting the tribals, Jesuits, and priests in their daily struggles.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/MSA8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/MSA8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Apex Predator Hair", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "His name is Erico Hernandes, a former militia member. The unforgiving jungle has driven him to madness, twisting both his mind and body.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H35.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H35.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Apex Predator Blood Mouth", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Captured by the Cannibals, he was subjected to relentless and brutal experiments—a grotesque attempt to forge the ultimate hunter.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Apex Predator Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The procedures left him scarred and broken, physically transformed into a cybermonstrosity.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/AP1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/AP1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Apex Predator Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The excruciating pain and relentless modifications shattered his sanity, leaving behind a twisted mind that only knew agony and rage.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/AP2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/AP2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Apex Predator Friend Head", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The decaying head of Juan, an old friend of his militia days. Driven by madness, he killed him. Now, that head serves as a both punishment and companion, a symbol of the silent guilt. Sometimes, he speaks to it.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/AP3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/AP3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/AP3.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "That's very expensive.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Keep you organs intact.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Combat Armor Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A belt to hold the armor.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Shoulder (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Looks good...", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P4a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Shoulder (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "and bulky.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P4b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Futuristic shit and protective too.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/P5g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Forearm (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Protect your arms, they're important.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P6a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Forearm (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Do you like your arm? Than use it.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P6b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Combat Armor Backpack", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "That's very expensive.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Mk2 (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "That's even more expensive.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Mk2 (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "M freaking K freaking 2.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Combat Armor Mk2 Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Belt but black, and MK fucking 2.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P10.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Mk2 Shoulder (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Mk2 shoulder.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P11a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P11.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Mk2 Shoulder (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Buy a Mk2.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P11b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P11.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Helmet Mk2", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Well, now you have a protective mask. And Mk2 on the name.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/P12g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Forearm Mk2 (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Do you know it's mk2 right? No? It's mark 2. That's it.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P13a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Forearm Mk2 (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It's Mk2? Yes? Good.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P13b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Leg (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Keep walking.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P14a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Leg (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Don't get shot in the leg.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P14b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Comm Webbing (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Voice chat, slurs included.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/P15g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Comm Webbing (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Communicate with your partners.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Comm Webbing Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It even's plays music! Playlist: Me Libera - Djavú; Welcome To The Jungle - Guns N' Roses; Dig - Mudvayne;", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P17.png");

						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/M1.mp3"),
                            ModAPI.LoadSound("Sounds/M2.mp3"),
                            ModAPI.LoadSound("Sounds/M3.mp3"),
                        };
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();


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
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Scout Antenna", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For when you want reinforcements to know exactly where you are.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P18.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P18.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/P18g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Gas Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Great for keeping the poison out.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P19.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P19.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/P19g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Combat Webbing (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Designed for shadows, this armor keeps you hidden.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P20.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P20.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Combat Webbing (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Just remember, being unseen doesn't guarantee survival.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P21.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P21.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Light Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Light Belt with some .22 darts.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P22.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P22.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Helmet Light", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Futuristic shit, but light. Still protective too.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P23.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P23.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/P5g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Combat Armor Helmet Light (No Visor)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Not futuristic shit, but still protective.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P24.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/P24.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/P5g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Rotten Face", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "That's not healthy", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
}
				}
			);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Hood", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "If you are a little timid.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Sack Hood", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "If you are really timid", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Welding Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Can stop bullets too.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Skull Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Back to the bone.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Welding Googles", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "But they are not used for welding.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Animal Cranium", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Cubone!", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Brown tapes mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Cover you mouth. It stinks.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Respirator", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Some areas in the jungle are toxic.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G9g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Full Respirator", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Extra protection for the eyes. Those beautiful eyes.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G10.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G10g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Half Sack Hood", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Made from a potato sack.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G11.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Coat", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For the jacket guys. Or people who have the same clothing palletes.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/G12.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Torn Robe", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Savage vibes.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/G13.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Torn Skirt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "She is kinda clumsy, or retarded, or both.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/G14.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Skull Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "To send a message.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/G15.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Cool Hood", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Stalker of the night.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "GL-EYES", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A sleek piece of cyberware that gives your eyes a cool glow. Now used by cannibals to strike fear into their preys.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G17.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G17g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Spike Shoulder (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Safe space guaranteed.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G18.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G18.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Spike Shoulder (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Safe space guaranteed. Remember 2+2=4.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G18a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G18.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver Skull Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Half a mask, full intimidation.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G19.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G19.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Stielhandgranate"),
        NameOverride = "Explosive Collar", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Guaranteed to keep slaves obedient, because losing your head over disobedience isn't just a figure of speech.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G20.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G20.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

                        Instance.GetComponent<ExplosiveBehaviour>().Delay = 0.01f;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 0.20f;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 100f;
                        Instance.GetComponent<ExplosiveBehaviour>().BallisticShrapnelCount = 0;

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G20g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver Coat", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For the Tough Jacket Slaver Cyborg. He's not a friendly type.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G21.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G21.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/G21.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slave Bag With Holes", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It stinks.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G22.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G22.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slave Bag Marked", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The red 'X' marks high value: healthy, strong, ready for the highest bidder.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G23.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G23.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Slaver Iron Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Enough steel to silence any doubt.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G24.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G24.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Slaver Hockey Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "How did this even make it to South America? Guess terror is universal.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G25.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G25.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver Cap", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For shade over your eyes or to hide that nasty glare.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G26.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G26.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver Cloth Half-Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Soft enough to breathe, tough enough to intimidate.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G27.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G27.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver Comm Cap", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Slurs slavist edition 2064 updated.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G28.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G28.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G28g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Slaver Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Protective and Cheap. What? Subdermic armor is expensive!", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Very common around here.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver Armor Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Armor Belt to storage ammo.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Slaver Armor Shoulder (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Big Shoulders.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Slaver Armor Shoulder (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Very Big Shoulders.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D4a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Slaver Light Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Light variant, to run more faster.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D11.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver Light Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Pocket's full of explosive collars. Without powder, they're not idiots.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Light Slaver Armor Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Light Belt to storage ammo.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Comm Slaver (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "To alert your buddies.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D15.png");
            
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/D15g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;

ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Comm Slaver (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "To alert when a fleshbag escapes the cage. Because losing inventory is a real downer for business.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Comm Slaver Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Has a Tecpix Communicator, and an extra small space for something special—like the hopes of those slaves.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D17.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Ammo Pouches (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "There's ammo on it. Grab some.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Ammo Pouches (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Firm Webbing.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Ammo Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "More ammo!", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Light Protection (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Save you from some shots.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 1f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Light Protection (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Be careful.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 1f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Light Protection Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For those quick reloads.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/D10.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Tribal Face Paint 1", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "A pedra é dura.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/R1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/R1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Tribal Face Paint 2", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "A agua é mole.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/R2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/R2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Tribal Face Paint 3", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "Furei a pedra.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/R3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/R3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Tribal Face Paint 4", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "Classic plain red.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/R4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/R4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Tribal Face Paint 5", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "Simple and pretty much the favorite around here.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/R5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/R5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver's Forehead Tattoo", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "An 'SL' right between the eyes. An identification between the slavers. Membership has its perks.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M0.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M0.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver Face Paint", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "Thick black line, marking them as hunters.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M01.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M01.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Slaver Camo Paint", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "To blend in with the jungle.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M02.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M02.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Cohiba Cigars", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "Strong, earthy, with a hint of spice. Only for the bold. The preferred smoke from that Cuban dictator.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M03.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M03.png");
            
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/M03g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;

ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blood Mouth 1", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "The first bite is always easy, a desperate gnawing on a warm, trembling muscle.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blood Mouth 2", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "Your body rejects it at first, like it knows you’ve become something less than human. Then comes the hunger.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blood Mouth 3", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "Not for food, no. For control, for dominance, for the raw satisfaction of breaking someone down piece by piece.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blood Mouth 4", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "As the meat rots in your gut, it starts to change you. Your veins feel tight, as if the blood of your victim still flows in them.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blood Mouth 5", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "Your bones ache like they’re being gnawed at from within, cracking under the weight of your sins.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blood Arm 1 (Front)", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "It’s not the flesh that pulls you back, not the blood that fills your mouth with that metallic tang. It’s the need.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blood Arm 1 (Back)", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "A deep, primal craving that burns in your veins. You’ll try to resist, tell yourself you’re still human.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M6a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blood Arm 2 (Front)", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "The addiction wraps its claws around your soul, drags you deeper into the abyss, until the only thing that matters is the next kill.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blood Arm 2 (Back)", 
        NameToOrderByOverride = "A5", 
        DescriptionOverride = "It’s about control, power the sick satisfaction of consuming another life.", 
        CategoryOverride = ModAPI.FindCategory("Indio"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M7a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
                                   }
				}
			     );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".50 AP Cartridge",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "A heavy rifle caliber. Be careful.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z1a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z1a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".50 AP Casing",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Where is the powder?",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z1b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z1b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "PT Grade 32 Magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Holds 4 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z1c.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z1c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "PT Grade 32 Unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z1d.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z1d.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".50 HE Cartridge",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "A heavy rifle caliber. To make it work better, put the explosive attachment. Disable collision first.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z2a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z2a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".50 HE Casing",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Where is the powder?",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z2b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z2b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "BFC Magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Holds 300 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z2c.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z2c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "BFC Unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "The giant is sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z2d.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z2d.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "14mm AP Cartridge",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "A heavy rifle caliber. To make it work better, put the explosive attachment. Disable collision first.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z3a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z3a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "14mm AP Casing",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Where is the powder?",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z3b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z3b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Ultramag Magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Holds 6 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z3c.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z3c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Ultramag Unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z3d.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z3d.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".22 GRS",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Engineered for subsonic velocity, it delivers a quiet kill while the razor shard tip maximizes internal damage, shredding organs on impact.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z4a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z4a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".22 GRS Casing",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Where is the green shard?",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z4b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z4b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Newo Magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "32 rounds. 9mm directly from australia. For those who enjoy shooting but don’t care if it actually does any damage.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z5a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z5a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Newo unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z5b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z5b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Tuc Tuc Magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "24 rounds with 9mm, useless against anything with a spine. Aim for the head, or don’t bother.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z6a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z6a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Tuc Tuc unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z6b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z6b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stielhandgranate"),
                    NameOverride = "35mm round",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "35mm Round. Explosive. Handle with care. They turn targets into shredded meat.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z7a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z7a.png");
                        Instance.FixColliders();
                        Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 2f;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 0;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 1f;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 0.02f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 1f;
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Tucuruvi unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z8b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z8b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Tucuruvi magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "30 rounds of 7.62 just itching to punch through anything in their way.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z8a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z8a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "QDP2045 unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z9b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z9b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "QDP2045 magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "9 rounds of .45.If you can’t get the job done with this, maybe you’re the problem.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z9a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z9a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "M2047 unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z10b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z10b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "M2047 magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "25 rounds of 7,62. Just enough to make some serious dents.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z10a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z10a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Carcará unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z11b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z11b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Carcará magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "40 rounds of 5.56mm. Look at that curve, ready to spray trouble.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z11a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z11a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "PT2028-C unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z12b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z12b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "PT2028-C magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "10 rounds of pure .45. Made in Brazil.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z12a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z12a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Krunker-04 unloaded",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Sleeping.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z13b.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z13b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Krunker-04 magazine",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "5 rounds of russian high damage 14mm.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z13a.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z13a.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "14mm HD Russian",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "Only they would think a regular 14mm wasn’t enough and crank it up to levels that make you question their sanity.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z13c.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z13c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "14mm HD Russian Casing",
                    NameToOrderByOverride = "Z",
                    DescriptionOverride = "The powder is gone",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z13d.png"),
                    CategoryOverride = ModAPI.FindCategory("Indio"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z13d.png");
                        Instance.FixColliders();
                    }
                }
            );
}
    public class PoisonedMeleeBehaviour : MonoBehaviour
    {
        private string potion = "ACID";
        public void Start()
        {

            
            StartCoroutine(CheckForLimb());
        }

  IEnumerator CheckForLimb()
{
    yield return new WaitForSeconds(0.1f);
    foreach (var item in gameObject.GetComponents<SliderJoint2D>())
    {
        item.connectedBody.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid(potion), 100);
    }
            StartCoroutine(CheckForLimb());
     }
        }
    }
    public class synthblood : Blood
    {
        public new const string ID = "synthblood";
        public new const float RedColorValue = 0.95f;
        public new const float GreenColorValue = 0.95f;
        public new const float BlueColorValue = 0.85f;
        public new const float TransparencyValue = 1.0f;
 
        public synthblood() => this.Color = new Color(RedColorValue, GreenColorValue, BlueColorValue, TransparencyValue);
 
        public override void OnEnterContainer(BloodContainer container)
        {
 
        }
 
        public override void OnEnterLimb(LimbBehaviour limb)
        {
            if (limb.SpeciesIdentity == "Android")
                limb.PhysicalBehaviour.Charge += 0.1f;
            if (!(limb.SpeciesIdentity == "Gorse"))
                return;
            limb.Health -= 0.25f;
        }
 
        public override void OnExitContainer(BloodContainer container)
        {
    }
  }
}
