using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Rod"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tan Rod",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tan/tanrod.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/tan/TanRod.png");
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Rod"),
                  NameOverride = "<color=#fc9738>[MM]</color> Green Rod",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/green/greenrod.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/green/GreenRod.png");
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Green I-Beam",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/green/largegreen.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                        {
                           ModAPI.LoadSprite("spr/green/LargeGreen.png"),
                        };

                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Green I-Beam (Corners)",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/green/largegreencorners.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                        {
                           ModAPI.LoadSprite("spr/green/LargeGreenCorners.png"),
                        };
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tan I-Beam",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tan/largetan.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                        {
                           ModAPI.LoadSprite("spr/tan/LargeTan.png"),
                        };
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tan I-Beam (Corners)",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tan/largetancorners.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                        {
                           ModAPI.LoadSprite("spr/tan/LargeTanCorners.png"),
                        };
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Green Small I-Beam",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/green/smallgreenbeam.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/green/SmallGreen.png");
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Green Small I-Beam (Corners)",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/green/smallgreenbeamcorners.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/green/SmallGreenCorners.png");
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tan Small I-Beam",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tan/smalltanbeam.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/tan/SmallTan.png");
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tan Small I-Beam (Corners)",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tan/smalltanbeamcorners.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/tan/SmallTanCorners.png");
                     Instance.FixColliders();
                  }
            });
            ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Metal Pole"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tan Metal Pole",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tan/tanpole.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/tan/TanMetalPole.png");
                     Instance.FixColliders();
                  }
            });
            ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Metal Pole"),
                  NameOverride = "<color=#fc9738>[MM]</color> Green Metal Pole",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/green/greenpole.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/green/GreenMetalPole.png");
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Metal Pole"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tigerstripe Pole",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tigerstripe/tigerstripemetalpole.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/tigerstripe/TigerstripeMetalPole.png");
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Rod"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tigerstripe Rod",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tigerstripe/tigerstriperod.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/tigerstripe/TigerstripeRod.png");
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Small Tigerstripe Beam",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tigerstripe/smalltigerstripe.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/tigerstripe/SmallTigerstripe.png");
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Small Tigerstripe Beam (Corners)",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tigerstripe/smalltigerstripecorners.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/tigerstripe/SmallTigerstripeCorners.png");
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tigerstripe I-Beam",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tigerstripe/largetigerstripe.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                        {
                           ModAPI.LoadSprite("spr/tigerstripe/LargeTigerstripe.png"),
                        };
                     Instance.FixColliders();
                  }
            });
             ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tigerstripe I-Beam (Corners)",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/tigerstripe/largetigerstripecorners.png"),
                  AfterSpawn = (Instance) => {
                    Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                        {
                           ModAPI.LoadSprite("spr/tigerstripe/LargeTigerstripeCorners.png"),
                        };
                     Instance.FixColliders();
                  }
            });
            ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Bulletproof Sheet"),
                  NameOverride = "<color=#fc9738>[MM]</color> Composite Armor",
                  DescriptionOverride = "",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/props/compositearmor.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/props/CompositeArmor.png");
                     Instance.FixColliders();
                     var phys = Instance.GetComponent<PhysicalBehaviour>();
                     phys.Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                  }
            });
               ModAPI.Register(
                  new Modification() {
                     OriginalItem = ModAPI.FindSpawnable("Bowling Ball"),
                        NameOverride = "<color=#fc9738>[MM]</color> View Port",
                        DescriptionOverride = "",
                        CategoryOverride = ModAPI.FindCategory("Misc."),
                        ThumbnailOverride = ModAPI.LoadSprite("icn/props/viewports.png"),
                        AfterSpawn = (Instance) => {
                           foreach (var c in Instance.GetComponents<Collider2D>())
                              {
                                 GameObject.Destroy(c);
                              }
                           var Collision1 = Instance.AddComponent<BoxCollider2D>();
                           Collision1.size = new Vector2(0.4f, 0.1152007f);
                           Collision1.offset = new Vector2(0f, 0.1852568f);
                           var Collision2 = Instance.AddComponent<BoxCollider2D>();
                           Collision2.size = new Vector2(0.4f, 0.1132853f);
                           Collision2.offset = new Vector2(0f, -0.1862147f);
                           Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                           {
                           ModAPI.LoadSprite("spr/tan/viewporttan.png"),
                           ModAPI.LoadSprite("spr/green/viewportgreen.png"), 
                           ModAPI.LoadSprite("spr/tigerstripe/viewporttigerstripe.png"), 
                           };
                    }
            });
               ModAPI.Register(
                     new Modification() {
                        OriginalItem = ModAPI.FindSpawnable("Bowling Ball"),
                           NameOverride = "<color=#fc9738>[MM]</color> View Port Cover",
                           DescriptionOverride = "",
                           CategoryOverride = ModAPI.FindCategory("Misc."),
                           ThumbnailOverride = ModAPI.LoadSprite("icn/props/viewcovers.png"),
                           AfterSpawn = (Instance) => {
                              foreach (var c in Instance.GetComponents<Collider2D>())
                                 {
                                    GameObject.Destroy(c);
                                 }
                              var Collision1 = Instance.AddComponent<BoxCollider2D>();
                              Collision1.size = new Vector2(0.08571429f, 0.1727009f);
                              Collision1.offset = new Vector2(0f, 0.1565067f);
                              var Collision2 = Instance.AddComponent<BoxCollider2D>();
                              Collision2.size = new Vector2(0.08571429f, 0.2251057f);
                              Collision2.offset = new Vector2(0f, -0.1303042f);
                              Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                           {
                              ModAPI.LoadSprite("spr/tan/viewcovertan.png"),
                              ModAPI.LoadSprite("spr/green/viewcovergreen.png"), 
                              ModAPI.LoadSprite("spr/tigerstripe/viewcovertigerstripe.png"), 
                           };
                           
                           var phys = Instance.GetComponent<PhysicalBehaviour>();
                     phys.Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                         }
            });
                   ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Bulletproof Sheet"),
                  NameOverride = "<color=#fc9738>[MM]</color> Composite Armor Panel",
                  DescriptionOverride = "A singular composite armor panel.",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/props/CompositeArmorPanel.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/props/CompositeArmorPanel.png");
                     Instance.FixColliders();
                     var phys = Instance.GetComponent<PhysicalBehaviour>();
                     phys.Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                  }
            });
            ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Stick"),
                  NameOverride = "<color=#fc9738>[MM]</color> Composite Armor Buffer",
                  DescriptionOverride = "A composite armor buffer. Has the same properties as wood!",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/props/CompositeArmorBuffer.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/props/CompositeArmorBuffer.png");
                     Instance.FixColliders();
                     var phys = Instance.GetComponent<PhysicalBehaviour>();
                     phys.Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                  }
            });
            ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Red Barrel"),
                  NameOverride = "<color=#fc9738>[MM]</color> Tank Engine",
                  DescriptionOverride = "test item lol",
                  CategoryOverride = ModAPI.FindCategory(""),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/props/placeholder.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite(".png");
                     Instance.FixColliders();
                  }
            });
            ModAPI.Register(
                  new Modification() {
                     OriginalItem = ModAPI.FindSpawnable("Rod"),
                        NameOverride = "<color=#fc9738>[MM]</color> Shovel",
                        DescriptionOverride = "Enjoy the custom colliders I worked my ass off for!",
                        CategoryOverride = ModAPI.FindCategory("Misc."),
                        ThumbnailOverride = ModAPI.LoadSprite("icn/props/RussianShovel.png"),
                        AfterSpawn = (Instance) => {
                           Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/props/RussianShovel.png");
                           foreach (var c in Instance.GetComponents<Collider2D>())
                              {
                                 GameObject.Destroy(c);
                              }
                           var Collision1 = Instance.AddComponent<BoxCollider2D>();
                           Collision1.size = new Vector2(0.1442557f, 0.1154877f);
                           Collision1.offset = new Vector2(-0.0004908293f, -0.4565419f);
                           var Collision2 = Instance.AddComponent<BoxCollider2D>();
                           Collision2.size = new Vector2(0.09263033f, 0.5117339f);
                           Collision2.offset = new Vector2(-0.001750141f, -0.1411068f);
                           var Collision3 = Instance.AddComponent<BoxCollider2D>();
                           Collision3.size = new Vector2(0.2571429f, 0.3971307f);
                           Collision3.offset = new Vector2(0f, 0.3157203f);
                        }
            });
            ModAPI.Register(
                  new Modification() {
                     OriginalItem = ModAPI.FindSpawnable("Rod"),
                        NameOverride = "<color=#fc9738>[MM]</color> E-Tool",
                        DescriptionOverride = "Baby Shovel",
                        CategoryOverride = ModAPI.FindCategory("Misc."),
                        ThumbnailOverride = ModAPI.LoadSprite("icn/props/RussianETool.png"),
                        AfterSpawn = (Instance) => {
                           Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/props/RussianETool.png");
                           foreach (var c in Instance.GetComponents<Collider2D>())
                              {
                                 GameObject.Destroy(c);
                              }
                           var Collision1 = Instance.AddComponent<BoxCollider2D>();
                           Collision1.size = new Vector2(0.1449561f, 0.08596838f);
                           Collision1.offset = new Vector2(-0.0002393126f, -0.2998729f);
                           var Collision2 = Instance.AddComponent<BoxCollider2D>();
                           Collision2.size = new Vector2(0.08872271f, 0.3721469f);
                           Collision2.offset = new Vector2(0.0003681779f, -0.07091066f);
                           var Collision3 = Instance.AddComponent<BoxCollider2D>();
                           Collision3.size = new Vector2(0.2f, 0.2276729f);
                           Collision3.offset = new Vector2(0f, 0.2290207f);
                        }
            });
            ModAPI.Register(
                  new Modification() {
                     OriginalItem = ModAPI.FindSpawnable("Bowling Ball"),
                        NameOverride = "<color=#fc9738>[MM]</color> Number Decals 0-4",
                        DescriptionOverride = " ",
                        CategoryOverride = ModAPI.FindCategory("Misc."),
                        ThumbnailOverride = ModAPI.LoadSprite("icn/props/numberdecals0.png"),
                        AfterSpawn = (Instance) => {
                           Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                        {
                           ModAPI.LoadSprite("spr/dec/0.png"),
                           ModAPI.LoadSprite("spr/dec/1.png"), 
                           ModAPI.LoadSprite("spr/dec/2.png"), 
                           ModAPI.LoadSprite("spr/dec/3.png"), 
                           ModAPI.LoadSprite("spr/dec/4.png"),  
                        };
                        foreach (var c in Instance.GetComponents<Collider2D>())
                              {
                                 GameObject.Destroy(c);
                              }
                           var Collision1 = Instance.AddComponent<BoxCollider2D>();
                           Collision1.size = new Vector2(0.1428571f, 0.2f);
                           Collision1.offset = new Vector2(-0f, 0f);
                  }
            });
            ModAPI.Register(
                  new Modification() {
                     OriginalItem = ModAPI.FindSpawnable("Bowling Ball"),
                        NameOverride = "<color=#fc9738>[MM]</color> Number Decals 5-9",
                        DescriptionOverride = " ",
                        CategoryOverride = ModAPI.FindCategory("Misc."),
                        ThumbnailOverride = ModAPI.LoadSprite("icn/props/numberdecals5.png"),
                        AfterSpawn = (Instance) => {
                           Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                        {
                           ModAPI.LoadSprite("spr/dec/5.png"),
                           ModAPI.LoadSprite("spr/dec/6.png"),
                           ModAPI.LoadSprite("spr/dec/7.png"), 
                           ModAPI.LoadSprite("spr/dec/8.png"),
                           ModAPI.LoadSprite("spr/dec/9.png"),  
                        };
                         foreach (var c in Instance.GetComponents<Collider2D>())
                              {
                                 GameObject.Destroy(c);
                              }
                           var Collision1 = Instance.AddComponent<BoxCollider2D>();
                           Collision1.size = new Vector2(0.1428571f, 0.2f);
                           Collision1.offset = new Vector2(-0f, 0f);
                  }
            });
                                     ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Dark I-Beam",
                  DescriptionOverride = "Dark I-Beam",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/dark/darkibeam.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                        {
                           ModAPI.LoadSprite("spr/dark/DarkIBeam.png"),
                        };

                     Instance.FixColliders();
                    }});
            
            ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Rod"),
                  NameOverride = "<color=#fc9738>[MM]</color> Dark Rod",
                  DescriptionOverride = "Dark Rod",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/dark/darkrod.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/dark/DarkRod.png");
                     Instance.FixColliders();
                  }
            });
            ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                  NameOverride = "<color=#fc9738>[MM]</color> Dark Small I-Beam",
                  DescriptionOverride = "Dark Small I-Beam",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/dark/darksmallbeam.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/dark/SmallDarkMetalBeam.png");
                     Instance.FixColliders();
                  }
            });
            ModAPI.Register(
            new Modification() {
               OriginalItem = ModAPI.FindSpawnable("Metal Pole"),
                  NameOverride = "<color=#fc9738>[MM]</color> Dark Metal Pole",
                  DescriptionOverride = "Dark Metal Pole",
                  CategoryOverride = ModAPI.FindCategory("Misc."),
                  ThumbnailOverride = ModAPI.LoadSprite("icn/dark/darkmetalpole.png"),
                  AfterSpawn = (Instance) => {
                     Instance.GetComponent < SpriteRenderer > ().sprite = ModAPI.LoadSprite("spr/dark/DarkMetalPole.png");
                     Instance.FixColliders();
                  }
            });

               ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Hammer"),
                    NameOverride = "<color=#fc9738>[MM]</color> Dark Tank Tread",
                    DescriptionOverride = "A nice DARK tread",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("icn/dark/treaddark.png", 1f),
                    AfterSpawn = (Instance) =>
					{
						Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.4f;
						Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
						
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("spr/dark/treaddark.png", 1f);
						var phys = Instance.GetComponent<PhysicalBehaviour>();
                        phys.Properties = ModAPI.FindPhysicalProperties("Bowling Ball");
						
						foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
						
                        var Track = Instance.AddComponent<BoxCollider2D>();
                        Track.size = new Vector2(.5f, .08f);
						
						Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.4f;
						Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
						
						PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.friction = 2.0f;
						
						Track.sharedMaterial = mat;
                    }});

               ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Hammer"),
                    NameOverride = "<color=#fc9738>[MM]</color> Tan Tank Tread",
                    DescriptionOverride = "A nice TAN tread",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("icn/tan/treadtan.png", 1f),
                    AfterSpawn = (Instance) =>
					{
						Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.4f;
						Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
						
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("spr/tan/treadtan.png", 1f);
						var phys = Instance.GetComponent<PhysicalBehaviour>();
                        phys.Properties = ModAPI.FindPhysicalProperties("Bowling Ball");
						
						foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
						
                        var Track = Instance.AddComponent<BoxCollider2D>();
                        Track.size = new Vector2(.5f, .08f);
						
						Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.4f;
						Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
						
						PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.friction = 2.0f;
						
						Track.sharedMaterial = mat;
                    }});

               ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Hammer"),
                    NameOverride = "<color=#fc9738>[MM]</color> Green Tank Tread",
                    DescriptionOverride = "A nice GREEN tread",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("icn/green/treadgreen.png", 1f),
                    AfterSpawn = (Instance) =>
					{
						Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.4f;
						Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
						
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("spr/green/treadgreen.png", 1f);
						var phys = Instance.GetComponent<PhysicalBehaviour>();
                        phys.Properties = ModAPI.FindPhysicalProperties("Bowling Ball");
						
						foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
						
                        var Track = Instance.AddComponent<BoxCollider2D>();
                        Track.size = new Vector2(.5f, .08f);
						
						Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.4f;
						Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
						
						PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.friction = 2.0f;
						
						Track.sharedMaterial = mat;
                    }});     
          }
       }
   }
