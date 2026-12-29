using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
public class ChargeThing : MonoBehaviour
{
    PhysicalBehaviour b;

    void Awake()
    {
        b = GetComponent<PhysicalBehaviour>();
    }

void FixedUpdate()
        {
            b.charge = 10;
        }
    }

    public class Mod
{

    public static void Main()
        {
            CategoryBuilder.Create("Wild West from Evgen_green", "Wild West mod category", ModAPI.LoadSprite("icon.png"));

            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Revolver"), 
        NameOverride = "Hush, cowboy, there will be no duel with you", 
        NameToOrderByOverride = "!anis",
        DescriptionOverride = "Schofield Revolver rdr2", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/Schofield-Revolver-thumb.png"), 
        AfterSpawn = (Instance) => 
        {
                        ModAPI.KeepExtraObjects();

                     Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("colliders/SchofieldRevolverhb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders();  
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/Schofield-Revolver.png");
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.19f, 0.10f);

           
            var firearm = Instance.GetComponent<FirearmBehaviour>();

            
            Cartridge customCartridge = ModAPI.FindCartridge("38 Special"); 
            customCartridge.name = "shit fuck piss"; 
            customCartridge.Damage *= 5f; 
            customCartridge.StartSpeed *= 1f; 
            customCartridge.PenetrationRandomAngleMultiplier *= 0.5f; 
            customCartridge.Recoil *= 1.3f; 
            customCartridge.ImpactForce *= 4f; 

            
            firearm.Cartridge = customCartridge;

            
            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("sounds/Schofield-Revolver1.mp3"),
                
            };

        }
    }
);

ModAPI.Register(
				new Modification()
				{
					OriginalItem = ModAPI.FindSpawnable("Rod"),
					NameOverride = "Cannon from RDR2",
					DescriptionOverride = " ",
					CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
					ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/cannon.png"),
					AfterSpawn = (Instance) =>
					{

						Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("base.png");
						
						Instance.FixColliders();

						GameObject Wheel = ModAPI.CreatePhysicalObject("Wheel", ModAPI.LoadSprite("wheel.png"));
						Wheel.transform.SetParent(Instance.transform);
						GameObject.Destroy(Wheel.GetComponent<Collider2D>());
						Wheel.AddComponent<CircleCollider2D>();
						if (Instance.transform.lossyScale.x < 0)
						{
							Wheel.transform.position = (Vector2)Instance.transform.position - new Vector2(1.9f, 0.3f); 
						}
						else
						{
							Wheel.transform.position = (Vector2)Instance.transform.position - new Vector2(-1.9f, 0.3f); 
						}
						var Joint = Wheel.AddComponent<HingeJoint2D>();
						Joint.connectedBody = Instance.GetComponent<Rigidbody2D>();
						Joint.enableCollision = false;
						PhysicalBehaviour physicalBehaviour = Wheel.GetComponent<PhysicalBehaviour>();
						physicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Soft");
						physicalBehaviour.OverrideShotSounds = new AudioClip[0];
						physicalBehaviour.OverrideImpactSounds = new AudioClip[0];
						Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Middle";
						Wheel.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
						var E = Wheel.AddComponent<EBikeBehaviour>();
						E.Hinge = Joint;
						E.Speed = -100f;

						Instance.GetComponent<PhysicalBehaviour>().InitialMass = 10f;
						Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 10f;

						GameObject cannon = ModAPI.CreatePhysicalObject("cannon", ModAPI.LoadSprite("barrel.png"));
						cannon.transform.SetParent(Instance.transform);
						GameObject.Destroy(cannon.GetComponent<Collider2D>());
						cannon.FixColliders();
						var Joint2 = cannon.AddComponent<HingeJoint2D>();
						Joint2.connectedBody = Instance.GetComponent<Rigidbody2D>();
						Joint2.enableCollision = false;
						PhysicalBehaviour physicalBehaviour2 = cannon.GetComponent<PhysicalBehaviour>();
						physicalBehaviour2.Properties = ModAPI.FindPhysicalProperties("Metal");

						
						if (Instance.transform.lossyScale.x < 0)
						{
							cannon.transform.position = (Vector2)Instance.transform.position - new Vector2(3f, -0.2f); 
							cannon.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("barrelflop.png");
							Joint2.anchor = new Vector3(1f, 0f);
						}
						else
						{
							cannon.transform.position = (Vector2)Instance.transform.position - new Vector2(-3f, -0.2f); 
							cannon.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("barrel.png");
							Joint2.anchor = new Vector3(-1f, 0f);
						}
						JointMotor2D motor = new JointMotor2D();
						motor.maxMotorTorque = 50;
						cannon.GetComponent<HingeJoint2D>().motor = motor;
						JointMotor2D motor2 = new JointMotor2D();
						motor2.maxMotorTorque = 10;
						Wheel.GetComponent<HingeJoint2D>().motor = motor2;
						var shoota = cannon.AddComponent<ProjectileLauncherBehaviour>();
						shoota.projectileAsset = ModAPI.FindSpawnable("Field Cannon Round");
						shoota.recoilMultiplier = 2.5f;

						if (Instance.transform.lossyScale.x < 0)
						{
							shoota.projectileLaunchStrength = -17f;
							shoota.barrelPosition = new Vector2(-0f, 0f);
						}
						else
						{
							shoota.projectileLaunchStrength = 17f;
							shoota.barrelPosition = new Vector2(0f, 0f);
						}
						
						var allColliders = Instance.GetComponentsInChildren<Collider2D>();
						foreach (var a in allColliders)
							foreach (var b in allColliders)
								Physics2D.IgnoreCollision(a, b);
						

						

						

					}
				}
		);

			ModAPI.Register(
				new Modification()
				{
					OriginalItem = ModAPI.FindSpawnable("Red Barrel"),
					NameOverride = "Field Cannon Round",
					DescriptionOverride = "A highly fragile explosive round.",
					CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
					ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/thumb2.png"),
					AfterSpawn = (Instance) =>
					{
						foreach (UnityEngine.Object component in Instance.GetComponents<Collider2D>())
							UnityEngine.Object.Destroy(component);
						Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("blingus.png");
						Instance.AddComponent<BoxCollider2D>();
						Instance.GetComponent<ExplosiveBehaviour>().Range = 3.5f;
						Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 1f;
						Instance.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 40;
						Instance.GetComponent<ExplosiveBehaviour>().FragmentForce = 10f;
						Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
						Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
						Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;
						Instance.GetComponent<ExplosiveBehaviour>().ExplodeBurnProgressThreshold = 2.5f;
						Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 15f;
					}
				}
			);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"), 
        NameOverride = "Hat infantryman", 
	NameToOrderByOverride = "Hat14",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("Hats/UnionCapThumb.png"), 
        AfterSpawn = (Instance) => 
        {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/UnionCap.png"); 
            Instance.FixColliders();
            ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();

            armor.stabResistance = 0f;
            armor.armorPiece = "Head";
            armor.armorTier = 0;

        }
                }
            );


ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"), 
        NameOverride = "Cowboy Hat 1", 
        NameToOrderByOverride = "Hat1",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("Hats/HatTanThumb.png"), 
        AfterSpawn = (Instance) => 
        {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/HatTan.png"); 
            Instance.FixColliders();
            ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();

            armor.stabResistance = 0f;
            armor.armorPiece = "Head";
            armor.armorTier = 0;

        }
                }
            );

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"), 
        NameOverride = "Cowboy Hat 2", 
	NameToOrderByOverride = "Hat4",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("Hats/HatRedBrownThumb.png"), 
        AfterSpawn = (Instance) => 
        {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/HatRedBrown.png"); 
            Instance.FixColliders();
            ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();

            armor.stabResistance = 0f;
            armor.armorPiece = "Head";
            armor.armorTier = 0;

        }
                }
            );

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Mask from the skull",
        DescriptionOverride = "",
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
        ThumbnailOverride = ModAPI.LoadSprite("Hats/indmt.png"),
        AfterSpawn = (Instance) =>

        {
            Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/indm", 1f);
            Instance.FixColliders();


            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/indm.png", 1f);
            ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();

           
            armor.armorPiece = "Head";
            armor.armorTier = 1;

            Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.03f;
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.03f;
            Instance.FixColliders();
        }
    }
);


ModAPI.Register(
                 new Modification()
                 {
                     OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                     NameOverride = "Bow from RDR2",
                     DescriptionOverride = "",
                     CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                     ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/bowt.png"),
                     AfterSpawn = (Instance) =>
                     {
                         Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/bow1.png", 3.0f);
                         Instance.GetComponent<SpriteRenderer>().sortingOrder = 1;
                         Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("Arrow");
                         Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 1.75f;
                         Instance.FixColliders();
                      }
                 }
             );

              ModAPI.Register(
                  new Modification()
                  {
                      OriginalItem = ModAPI.FindSpawnable("Crossbow Bolt"),
                      NameOverride = "Arrow",
                      DescriptionOverride = "",
                      CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                      ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/bow2t.png"),
                      AfterSpawn = (Instance) =>
                      {
                          Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/bow2.png", 3.0f);
                      }
                  }
              );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"), 
        NameOverride = "Indian hat", 
	NameToOrderByOverride = "Hat4",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("Hats/ind12.png"), 
        AfterSpawn = (Instance) => 
        {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/ind11.png"); 
            Instance.FixColliders();
            ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();

            armor.stabResistance = 0f;
            armor.armorPiece = "Head";
            armor.armorTier = 0;

        }
                }
            );

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Ku Klux Klan mask",
        DescriptionOverride = "",
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
        ThumbnailOverride = ModAPI.LoadSprite("Hats/maskt.png"),
        AfterSpawn = (Instance) =>

        {
            Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/mask3", 1f);
            Instance.FixColliders();


            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/mask3.png", 1f);
            ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();

           
            armor.armorPiece = "Head";
            armor.armorTier = 1;

            Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.03f;
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.03f;
            Instance.FixColliders();
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"), 
        NameOverride = "Cowboy Hat 3", 
	NameToOrderByOverride = "Hat3",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("Hats/HatDarkBrownThumb.png"), 
        AfterSpawn = (Instance) => 
        {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/HatDarkBrown.png"); 
            Instance.FixColliders();
            ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();

            armor.stabResistance = 0f;
            armor.armorPiece = "Head";
            armor.armorTier = 0;

        }
                }
            );

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"), 
        NameOverride = "Cowboy Hat 4", 
	NameToOrderByOverride = "Hat2",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("Hats/HatBrownThumb.png"), 
        AfterSpawn = (Instance) => 
        {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/HatBrown.png"); 
            Instance.FixColliders();
            ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();

            armor.stabResistance = 0f;
            armor.armorPiece = "Head";
            armor.armorTier = 0;

        }
                }
            );

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"), 
        NameOverride = "Ranger's hat", 
        NameToOrderByOverride = "HatPolice",
        DescriptionOverride = "Hat.", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("Hats/BritPoliceHatThumb.png"), 
        AfterSpawn = (Instance) => 
        {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Hats/BritPoliceHat.png"); 
            Instance.FixColliders();
            ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();

            armor.stabResistance = 0f;
            armor.armorPiece = "Head";
            armor.armorTier = 0;

        }
                }
            );
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("M1 Garand"), 
        NameOverride = "One of my favorite weapons in the game rdr2", 
        NameToOrderByOverride = "!anis",
        DescriptionOverride = "Bolt Action Rifle rdr2", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/BoltActionthumb.png"), 
        AfterSpawn = (Instance) => 
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/boltslider.png");
                        GunSlide.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;

                   Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("colliders/bolthb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders(); 
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/bolt.png");

            Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.87f, 0.11f);
            Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;

                        var childObject = new GameObject("penis");
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("sprites/CS/boltmask.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Middle";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;



           
            var firearm = Instance.GetComponent<FirearmBehaviour>();

            
            Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm"); 
            customCartridge.name = "kar98"; 
            customCartridge.Damage *= 5f; 
            customCartridge.StartSpeed *= 2f; 
            customCartridge.PenetrationRandomAngleMultiplier *= 1f; 
            customCartridge.Recoil *= 1.5f; 
            customCartridge.ImpactForce *= 7f; 
            firearm.casingPosition = new Vector2(-0.12f, 0.10f);
            firearm.Automatic = false;
            firearm.InitialInaccuracy = 0.02f;

            
            firearm.Cartridge = customCartridge;

            
            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("sounds/bolt1.mp3"),
                ModAPI.LoadSound("sounds/bolt2.mp3"),
                ModAPI.LoadSound("sounds/bolt3.mp3"),
            };

        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Revolver"), 
        NameOverride = "Double Action Revolver RDR2", 
        NameToOrderByOverride = "!anis",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/re123.png"), 
        AfterSpawn = (Instance) => 
        {
                      Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("colliders/re1hb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders();  
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/re1.png", 1f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.32f, 0.09f);

           
            var firearm = Instance.GetComponent<FirearmBehaviour>();

            
            Cartridge customCartridge = ModAPI.FindCartridge("38 Special"); 
            customCartridge.name = "hembridge"; 
            customCartridge.Damage *= 5f; 
            customCartridge.StartSpeed *= 2f; 
            customCartridge.PenetrationRandomAngleMultiplier *= 0.5f; 
            customCartridge.Recoil *= 1.2f; 
            customCartridge.ImpactForce *= 2.1f; 

            
            firearm.Cartridge = customCartridge;

            
            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("sounds/res1.mp3"),
                
            };

            
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Revolver"), 
        NameOverride = "Micahs Revolver RDR2", 
        NameToOrderByOverride = "!anis",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/re234.png"), 
        AfterSpawn = (Instance) => 
        {
                     
                     Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("colliders/re2hb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders();  
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/re2.png");
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.30f, 0.09f);

           
            var firearm = Instance.GetComponent<FirearmBehaviour>();

            
            Cartridge customCartridge = ModAPI.FindCartridge("38 Special"); 
            customCartridge.name = "reichsrevolver"; 
            customCartridge.Damage *= 4f; 
            customCartridge.StartSpeed *= 1f; 
            customCartridge.PenetrationRandomAngleMultiplier *= 0.5f; 
            customCartridge.Recoil *= 1.6f; 
            customCartridge.ImpactForce *= 3.2f; 

            
            firearm.Cartridge = customCartridge;

            
            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("sounds/res2.wav"),
                
            };

        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Revolver"), 
        NameOverride = "Flacos Revolver RDR2", 
        NameToOrderByOverride = "!anis",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/re345.png"), 
        AfterSpawn = (Instance) => 
        {
                     
                     Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("colliders/re3hb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders();  
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/re3.png");
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.30f, 0.09f);

           
            var firearm = Instance.GetComponent<FirearmBehaviour>();

            
            Cartridge customCartridge = ModAPI.FindCartridge("38 Special"); 
            customCartridge.name = "reichsrevolver"; 
            customCartridge.Damage *= 3f; 
            customCartridge.StartSpeed *= 1f; 
            customCartridge.PenetrationRandomAngleMultiplier *= 0.8f; 
            customCartridge.Recoil *= 0.8f; 
            customCartridge.ImpactForce *= 2.5f; 

            
            firearm.Cartridge = customCartridge;

            
            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("sounds/res3.wav"),
                
            };

        }
    }
);

ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Mauser Pistol",
                    DescriptionOverride = "",
                    NameToOrderByOverride = "!anis",
                    CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/lugert.png"),
                    AfterSpawn = (Instance) =>
                    {

                        ModAPI.KeepExtraObjects();

                        var MakarovSlide = Instance.transform.Find("Slide");
                        MakarovSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/lugerslider.png");

                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("colliders/lugerhb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders();  

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/luger.png");
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.25f, 0.08f);
                        
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;



                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
                        {
                          ModAPI.LoadSound("sounds/Mauser-Pistol.mp3"),
                          
                        };

                        Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = "Belluten";
                        customCartridge.Damage = 2.5f;
                        customCartridge.Recoil = 0.8f;
                        customCartridge.ImpactForce = 0.6f;
                        firearm.Cartridge = customCartridge;                  
                    }
                }
            );

ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Pistol M1899 RDR2",
                    DescriptionOverride = "",
                    NameToOrderByOverride = "!anis",
                    CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/m1899t.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var MakarovSlide = Instance.transform.Find("Slide");
                        MakarovSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/m189.png");

                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("colliders/m18hb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders();   

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/m18.png");
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.16f, 0.10f);

                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;


                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
                        {
                           ModAPI.LoadSound("sounds/m1899.wav"),
                           
                        };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "Bellut8";
                        customCartridge.Damage = 1.9f;
                        customCartridge.Recoil = 0.4f;
                        customCartridge.ImpactForce = 0.5f;
                        firearm.Cartridge = customCartridge;                  
                    }
                }
             );

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("M1 Garand"), 
        NameOverride = "Semi Auto Shotgun RDR2", 
        NameToOrderByOverride = "!anis",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/se123.png"), 
        AfterSpawn = (Instance) => 
                    {

                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/se2.png");
                        GunSlide.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;

                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("colliders/se1hb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders(); 

          Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/se1.png", 1f);
            Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.69f, 0.09f);
            Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 6;

                        var childObject = new GameObject("penis");
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("sprites/CS/se3.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Middle";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;


           
            var firearm = Instance.GetComponent<FirearmBehaviour>();

            
            Cartridge customCartridge = ModAPI.FindCartridge("7.62x39mm"); 
            customCartridge.name = "TRENCH"; 
            customCartridge.Damage *= 2.5f; 
            customCartridge.StartSpeed *= 2f; 
            customCartridge.PenetrationRandomAngleMultiplier *= 0.5f; 
            customCartridge.Recoil *= 0.6f; 
            customCartridge.ImpactForce *= 3.5f; 
                        firearm.EjectShells = true;
           firearm.casingPosition = new Vector2(-0.10f, 0.14f);
            firearm.InitialInaccuracy = 0.07f;
  

            
            firearm.Cartridge = customCartridge;

            
            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("sounds/Semi-Auto-Shotgun.mp3"),
                
            };
        }
    }
);

ModAPI.Register(
new Modification()
{
OriginalItem = ModAPI.FindSpawnable("Shotgun"),
    NameOverride = "Double barrel RDR2",
    DescriptionOverride = "",
    CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
    NameToOrderByOverride = "3",
    ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/DoubleShotgunthumb.png"),
    AfterSpawn = (Instance) =>
    {
        

        

        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/doushot.png");
        foreach (var c in Instance.GetComponents<Collider2D>())
        {
            GameObject.Destroy(c);
        }
        Instance.FixColliders();
        

        var firearm = Instance.GetComponent<FirearmBehaviour>();
        

        firearm.ShotSounds = new AudioClip[]
        {
                ModAPI.LoadSound("sounds/Double-Barrel-Shotgun.mp3"),
        };

        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
        customCartridge.name = "12 gauge";
        customCartridge.Damage *= 3.7f;
        customCartridge.StartSpeed *= 1.25f;
        customCartridge.PenetrationRandomAngleMultiplier *= 0.6f;
        customCartridge.Recoil *= 0.8f;
        customCartridge.ImpactForce *= 0.85f;
        firearm.Cartridge = customCartridge;

        Instance.FixColliders();
}
}
);

ModAPI.Register(
				new Modification()
				{
					OriginalItem = ModAPI.FindSpawnable("Plank"),
					NameOverride = "Tumbleweed",
					NameToOrderByOverride = "env",
					DescriptionOverride = "",
					CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
					ThumbnailOverride = ModAPI.LoadSprite("plants/tumbleweedview.png", 5f),
					AfterSpawn = (Instance) =>
					{
						Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("plants/rodspherecollider.png", 10f);
						Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
						Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("plants/tumbleweed.png", 1f);
						Instance.FixColliders();
					}
				}
			);

ModAPI.Register(
				new Modification()
				{
					OriginalItem = ModAPI.FindSpawnable("Plank"),
					NameOverride = "Cactus",
					NameToOrderByOverride = "env",
					DescriptionOverride = "",
					CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
					ThumbnailOverride = ModAPI.LoadSprite("plants/cactiview.png", 5f),
					AfterSpawn = (Instance) =>
					{
						Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("plants/cacti.png", 1f);
						Instance.layer = 10;
						Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
						Instance.FixColliders();
					}
				}
			);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("M1 Garand"), 
        NameOverride = "With this weapon, it’s not scary even to go to the bear", 
        NameToOrderByOverride = "!anis",
        DescriptionOverride = "Pump Action Shotgun rdr2", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/pumpthumb.png"), 
        AfterSpawn = (Instance) => 
        {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/pumpslider.png");
                        GunSlide.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;

                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("colliders/pumphb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders(); 

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/pumpgun.png");
            Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.75f, 0.12f);
            Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 6;

                        var childObject = new GameObject("penis");
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("sprites/CS/pumpmask.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Middle";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;

           
            var firearm = Instance.GetComponent<FirearmBehaviour>();

            
            Cartridge customCartridge = ModAPI.FindCartridge("7.62x39mm"); 
            customCartridge.name = "shells"; 
            customCartridge.Damage *= 3.3f; 
            customCartridge.StartSpeed *= 1f; 
            customCartridge.PenetrationRandomAngleMultiplier *= 1f; 
            customCartridge.Recoil *= 0.9f; 
            customCartridge.ImpactForce *= 3f; 
	    firearm.AutomaticFireInterval = 0.25f;
            firearm.Automatic = false;
           firearm.casingPosition = new Vector2(-0.12f, 0.14f);
            firearm.InitialInaccuracy = 0.08f;
  

            
            firearm.Cartridge = customCartridge;

            
            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("sounds/pump1.mp3"),
                
            };
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Light Machine Gun"), 
        NameOverride = "Maxim machine gun RDR,RDR2", 
        NameToOrderByOverride = "!anis",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/maximt.png"), 
        AfterSpawn = (Instance) => 
        {     

                   Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("colliders/maximhb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders();                
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/maxim.png");
                     Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.98f, 0.013f);
			Instance.GetComponent<FirearmBehaviour>().casingDirection = new Vector2(1f, -1f);

                      var newBelt = ModAPI.LoadTexture("sprites/CS/maximbelt.png");
                        newBelt.wrapMode = TextureWrapMode.Repeat;
                        Instance.GetComponentInChildren<LineRenderer>().material.mainTexture = newBelt;

           
            var firearm = Instance.GetComponent<FirearmBehaviour>();

            
            Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm"); 
            customCartridge.name = "Tea Terrorism"; 
            customCartridge.Damage *= 1.5f; 
            customCartridge.StartSpeed *= 2f; 
            customCartridge.PenetrationRandomAngleMultiplier *= 0.5f; 
            customCartridge.Recoil *= 4f; 
            customCartridge.ImpactForce *= 4f; 
	    firearm.AutomaticFireInterval = 0.13f;
            firearm.casingPosition = new Vector2(-0.15f, -0.04f);
            firearm.Automatic = true;

            
            firearm.Cartridge = customCartridge;

            
            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("sounds/maximsound1.mp3"),
                
            };
        }
    }
);

ModAPI.Register(
                  new Modification()
                  {
                      OriginalItem = ModAPI.FindSpawnable("Spear"),
                      NameOverride = "Indians weapons1",
                      DescriptionOverride = "",
                      CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                      ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/Eastspeart.png"),
                      AfterSpawn = (Instance) =>
                      {
                          Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/East spear.png", 2.0f);

                          Instance.FixColliders();
                      }
                  }
              );

ModAPI.Register(
                  new Modification()
                  {
                      OriginalItem = ModAPI.FindSpawnable("Knife"),
                      NameOverride = "Indians weapons2",
                      DescriptionOverride = "",
                      CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                      ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/Saxont.png"),
                      AfterSpawn = (Instance) =>
                      {
                          Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/Saxon.png", 2.0f);

                          Instance.FixColliders();
                      }
                  }
              );
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Knife"),
        NameOverride = "Knife",
        DescriptionOverride = "",
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
        NameToOrderByOverride = "1",
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/1117t.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/1117.png");
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
                GameObject.Destroy(c);
            }
            var knife = Instance.AddComponent<BoxCollider2D>();
            knife.size = new Vector2(0.1f, 0.57f);
                        
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
            phys.Sharp = true;
            phys.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.up, -0.06f, 0.26f, true, false),
            };
        }

    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("M1 Garand"), 
        NameOverride = "If we are talking about the Wild West, then this gun is immediately on my mind", 
        NameToOrderByOverride = "!anis",
        DescriptionOverride = "Winchester", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/winchestert.png"), 
        AfterSpawn = (Instance) => 
                    {

                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/winchesterslider.png");
                        GunSlide.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;

                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/winchesterhb.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders(); 

          Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/winchester.png", 1f);
            Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.60f, 0.12f);
            Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;

           
            var firearm = Instance.GetComponent<FirearmBehaviour>();

            
            Cartridge customCartridge = ModAPI.FindCartridge("7.62x39mm"); 
            customCartridge.name = "winchester 2"; 
            customCartridge.Damage *= 3f; 
            customCartridge.StartSpeed *= 1f; 
            customCartridge.PenetrationRandomAngleMultiplier *= 0.5f; 
            customCartridge.Recoil *= 0.9f; 
            customCartridge.ImpactForce *= 7f; 
                        firearm.EjectShells = true;
           firearm.casingPosition = new Vector2(-0.12f, 0.14f);


                        var childObject = new GameObject("penis");
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("sprites/CS/winchestermask.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Middle";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
  

            
            firearm.Cartridge = customCartridge;

            
            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("sounds/Lancaster-Repeater.mp3"),
                
            };
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("M1 Garand"), 
        NameOverride = "Carcano Rifle RDR2", 
        NameToOrderByOverride = "!anis",
        DescriptionOverride = "", 
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/Carcano Riflet.png"), 
        AfterSpawn = (Instance) => 
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/carc1.png");
                        GunSlide.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;

                  
                        Instance.FixColliders(); 
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/Carcano Rifle.png");

            Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.87f, 0.02f);
            Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;

                        var childObject = new GameObject("penis");
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("sprites/CS/carc2.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Middle";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;



           
            var firearm = Instance.GetComponent<FirearmBehaviour>();

            
            Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm"); 
            customCartridge.name = "SVT"; 
            customCartridge.Damage *= 3.9f; 
            customCartridge.StartSpeed *= 2f; 
            customCartridge.PenetrationRandomAngleMultiplier *= 0.1f; 
            customCartridge.Recoil *= 2f; 
            customCartridge.ImpactForce *= 5f; 
            firearm.casingPosition = new Vector2(-0.12f, 0.10f);
            firearm.Automatic = false;
            firearm.InitialInaccuracy = 0.01f;

            
            firearm.Cartridge = customCartridge;

            
            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("sounds/Carcano-Rifle.mp3"),
                
            };

        }
    }
);

ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Gold Bar",
                    DescriptionOverride = "Did you rob a bank?",
                    NameToOrderByOverride = "B",
                    CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/goldt.png"),
                    AfterSpawn = (Instance) =>
				    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/gold.png");
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Revolver"),
                    NameOverride = "Calloway's Revolver RDR2",
                    NameToOrderByOverride = "!BONrevolvercolt",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/coltrevolvert.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/coltrevolver.png");
                        Instance.FixColliders();
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = "revolvo";
                        customCartridge.Damage = 3f;
                        customCartridge.Recoil = 3f;
                        customCartridge.ImpactForce = 1f;
                        firearm.Cartridge = customCartridge;

                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("sounds/Cattleman-Revolver.mp3"),
                            
                        };

                        
                    }
                }
            );

ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Civilians", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "8 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/Civ9Thumb.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("flesh.png");
                    var bone = ModAPI.LoadTexture("bone.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/c1.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/c2.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/c3.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/c4.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/c5.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/c6.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/c7.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/c8.png"));
                        }
                    }
                }
            );

ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Bandits", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "4 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/gb123.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("flesh.png");
                    var bone = ModAPI.LoadTexture("bone.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/gb1.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/gb2.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/gb3.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/gb4.png"));
                            
                        }
                    }
                }
            );
ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Rangers", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "5 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/LawBrit1Thumb.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("flesh.png");
                    var bone = ModAPI.LoadTexture("bone.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/l1.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/l2.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/l3.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/l4.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/l5.png")); 
                           
                        }
                    }
                }
            );

ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Infantrys", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "5 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/Infantry1Thumb.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("flesh.png");
                    var bone = ModAPI.LoadTexture("bone.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/p1.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/p2.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/p3.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/p4.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/p5.png")); 
                            
                        }
                    }
                }
            );

ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Gringo traveler and his brother Hasa", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "2 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/geinhas.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("flesh.png");
                    var bone = ModAPI.LoadTexture("bone.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/hasa.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/geingo.png"));
                             
                            
                            
                        }
                    }
                }
            );
ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Sheriffs", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "3 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/ch123.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("flesh.png");
                    var bone = ModAPI.LoadTexture("bone.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/sh1.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/sh2.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/sh3.png")); 
                             
                           
                        }
                    }
                }
            );

            ModAPI.Register(
                        new Modification()
                        {
                            OriginalItem = ModAPI.FindSpawnable("Human"),
                            NameOverride = "Sheriff's Deputies",
                            NameToOrderByOverride = "A",
                            DescriptionOverride = "3 skins",
                            CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                            ThumbnailOverride = ModAPI.LoadSprite("Humans/c123.png"),
                            AfterSpawn = (Instance) =>
                            {
                                var flesh = ModAPI.LoadTexture("flesh.png");
                                var bone = ModAPI.LoadTexture("bone.png");
                                var person = Instance.GetComponent<PersonBehaviour>();
                                person.SetBruiseColor(145, 30, 30);
                                person.SetSecondBruiseColor(60, 0, 0);
                                person.SetThirdBruiseColor(30, 0, 0);
                                person.SetRottenColour(202, 199, 104);
                                person.SetBloodColour(108, 0, 4);
                                foreach (var limb in person.Limbs)
                                {
                                    var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                                    HumanSprites.person = person;
                                    HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ch1.png"));
                                    HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ch2.png"));
                                    HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ch3.png"));
                                    

                                }
                            }
                        }
                        );

            ModAPI.Register(
                        new Modification()
                        {
                            OriginalItem = ModAPI.FindSpawnable("Human"),
                            NameOverride = "Bankers",
                            NameToOrderByOverride = "A",
                            DescriptionOverride = "3 skins",
                            CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                            ThumbnailOverride = ModAPI.LoadSprite("Humans/ba123.png"),
                            AfterSpawn = (Instance) =>
                            {
                                var flesh = ModAPI.LoadTexture("flesh.png");
                                var bone = ModAPI.LoadTexture("bone.png");
                                var person = Instance.GetComponent<PersonBehaviour>();
                                person.SetBruiseColor(145, 30, 30);
                                person.SetSecondBruiseColor(60, 0, 0);
                                person.SetThirdBruiseColor(30, 0, 0);
                                person.SetRottenColour(202, 199, 104);
                                person.SetBloodColour(108, 0, 4);
                                foreach (var limb in person.Limbs)
                                {
                                    var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                                    HumanSprites.person = person;
                                    HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ba1.png"));
                                    HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ba2.png"));
                                    HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ba3.png"));
                                    

                                }
                            }
                        }
                        );

ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Bartenders", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "3 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/b123.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("flesh.png");
                    var bone = ModAPI.LoadTexture("bone.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/b1.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/b2.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/b3.png")); 
                            
                           
                        }
                    }
                }
            );
            
ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Female characters", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "7 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/w123.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("ww1.png");
                    var bone = ModAPI.LoadTexture("ww2.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/w1.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/w2.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/w3.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/w4.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/w5.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/w6.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/w7.png"));
                            
                        }
                    }
                }
            );

ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Arthur Morgan rdr2", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "3 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/ArthurMorgan123.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("ar2.png");
                    var bone = ModAPI.LoadTexture("ar1.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ArthurMorgan1.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ArthurMorgan2.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ArthurMorgan3.png")); 
                            
                        }
                    }
                }
            );

ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Indians", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "3 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/i123.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("ar2.png");
                    var bone = ModAPI.LoadTexture("ar1.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/i1.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/i2.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/i3.png")); 
                            
                        }
                    }
                }
            );
ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Django Unchained", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "4 skins",
                CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"), 
                ThumbnailOverride = ModAPI.LoadSprite("Humans/ga123.png"),
                AfterSpawn = (Instance) =>
                {
                    var flesh = ModAPI.LoadTexture("ar2.png");
                    var bone = ModAPI.LoadTexture("ar1.png");
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ga1.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ga2.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ga3.png"));
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("Humans/ga4.png"));
                        } 
                    }
                }
            );
      
        ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Game Warden", 
                NameToOrderByOverride = "A",
                DescriptionOverride = " ",
                CategoryOverride = ModAPI.FindCategory("Mini's Roleplay Mod"), 
                ThumbnailOverride = ModAPI.LoadSprite("icon/game.png"),
                AfterSpawn = (Instance) =>
                {
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 
                        foreach (var limb in person.Limbs)
                        {
                            var HumanSprites = limb.gameObject.GetOrAddComponent<RandomHumanTextureBehaviour>();
                            HumanSprites.person = person;
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("npcs/game.png")); 
                            HumanSprites.Textures.Add(ModAPI.LoadTexture("npcs/game2.png"));
                        }
                    }
                }
            );
        
        
            
            
        ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"), 
                NameOverride = "Secret Rainbow Man", 
                NameToOrderByOverride = "A",
                DescriptionOverride = "Congratulations! You found the secret rainbow man lol",
                CategoryOverride = ModAPI.FindCategory("secret"), 
                ThumbnailOverride = ModAPI.LoadSprite("icon/rainbow.png"),
                AfterSpawn = (Instance) =>
                {
                    var skin = ModAPI.LoadTexture("npcs/rainbow.png");

                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBruiseColor(145, 30, 30); 
			            person.SetSecondBruiseColor(60, 0, 0); 
			            person.SetThirdBruiseColor(30, 0, 0); 
			            person.SetRottenColour(202, 199, 104); 
			            person.SetBloodColour(108, 0, 4); 

                    person.SetBodyTextures(skin, null, null, 1);

                }

            }
        );
        
            
                
                
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Dynamite"),
                    NameOverride = "Dynamite Stick",
					NameToOrderByOverride = "D",
                    DescriptionOverride = " ",
                    CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/dynamitet.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/dynamite.png");
                        Instance.GetComponent<ExplosiveBehaviour>().ArmOnUse = true;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 5f;
                        Instance.GetComponent<ExplosiveBehaviour>().Delay = 0f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 50;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 20f;
                        Instance.GetComponent<ExplosiveBehaviour>().BurnPower = -1f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShotExplodeChance = 0.1f;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 5f;
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Red Barrel"),
                    NameOverride = "Molotov",
					NameToOrderByOverride = "D",
                    DescriptionOverride = " ",
                    CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/molotovt.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/CS/molotov.png");
                        Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 4f;
                        Instance.GetComponent<ExplosiveBehaviour>().ArmOnUse = true;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 3f;
                        Instance.GetComponent<ExplosiveBehaviour>().Delay = 0f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 1;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 1f;
                        Instance.GetComponent<ExplosiveBehaviour>().BurnPower = 4f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShotExplodeChance = 0.1f;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 0f;
                        Instance.FixColliders();
                    }
                }
            );
            
            
            
      ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Dynamite"),
        NameOverride = "Bundle of dynamites",
        DescriptionOverride = " ",
        NameToOrderByOverride = "D",
        CategoryOverride = ModAPI.FindCategory("Wild West from Evgen_green"),
        ThumbnailOverride = ModAPI.LoadSprite("thumbs/CS/c42t.png"),
        AfterSpawn = (Instance) =>{
          Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("sprites/CS/c42.png");
          Instance.FixColliders();
          ExplosiveBehaviour expl = Instance.GetComponent(typeof(ExplosiveBehaviour)) as ExplosiveBehaviour;
          expl.ShockwaveStrength = 100;
          expl.ShockwaveLiftForce = 100f;
          expl.Range = 13f;
          expl.ArmOnUse = true;
          expl.Delay = 0f;
        }
      });
        
    }
}
public class RandomHumanTextureBehaviour : MonoBehaviour 
    {
        public List<Texture2D> Textures = new List<Texture2D>();
        int chosenIndex = 0;
        public PersonBehaviour person;
        ContextMenuButton menuButton;
        public void Start()
        {
            chosenIndex = UnityEngine.Random.Range(0, Textures.Count - -1); 
            ChangeTexture();   
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(menuButton = new ContextMenuButton("ChangeTexture", "Change Texture", "Switches to the change human skin", new UnityAction[1]
                 {
                (UnityAction) (() =>
                {
                    ChangeTexture();
                    foreach (var humanSkin in person.Limbs)
                    {
                        if (humanSkin.GetComponent<RandomHumanTextureBehaviour>())
                        {
                           humanSkin.GetComponent<RandomHumanTextureBehaviour>().chosenIndex = chosenIndex;
                        }
                    }

                })
                 }));     
        }
        public void ChangeTexture()
        {
            chosenIndex -= 1;
            if (chosenIndex > Textures.Count - 1)
                chosenIndex = 0;
            person.SetBodyTextures(Textures[chosenIndex]);
        }
    }
}
