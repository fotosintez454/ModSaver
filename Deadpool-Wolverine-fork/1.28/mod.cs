using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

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

        public static AudioClip Shing = ModAPI.LoadSound("Sounds/Unsheath.wav");
        
        public static Sprite DeadpoolMask = ModAPI.LoadSprite("Art/Skins/Deadpool/Mask.png");
        public static Sprite DeadpoolHead = ModAPI.LoadSprite("Art/Skins/Deadpool/Head.png");
        public static Sprite WolverineMask = ModAPI.LoadSprite("Art/Skins/Wolverine/Mask.png");
        public static Sprite WolverineHead = ModAPI.LoadSprite("Art/Skins/Wolverine/Head.png");
        public static Sprite WolverineBrownMask = ModAPI.LoadSprite("Art/Skins/BrownWolverine/Mask.png");
        public static Sprite WolverineBrownHead = ModAPI.LoadSprite("Art/Skins/BrownWolverine/Head.png");
        public static Sprite X23Mask = ModAPI.LoadSprite("Art/Skins/X-23/Glasses.png");
        public static Sprite X23Head = ModAPI.LoadSprite("Art/Skins/X-23/Head.png");

        public static Sprite WolverineClaws = ModAPI.LoadSprite("Art/Skins/Wolverine/Claws2.png");
        public static Sprite Claws2 = ModAPI.LoadSprite("Art/Weapons/Claws2actual.png");
        public static Sprite X23Claws = ModAPI.LoadSprite("Art/Skins/X-23/Claws.png");

        public static void Main()
        {
            ModAPI.RegisterCategory("Deadpool & Wolverine", "The dynamic duo here to cause mischief in people playground!", ModAPI.LoadSprite("icon.png"));

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Deadpool",
                    NameToOrderByOverride = "1",
                    DescriptionOverride = "Pegging isn't new for me, friendo. But it is for Disney.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Deadpool.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Deadpool/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, DeadpoolMask, ModAPI.LoadSprite("Art/Skins/Deadpool/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/Deadpool/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/Deadpool/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/Deadpool/UpperArm.png"), null, null, null, null);

                        person.gameObject.AddComponent<Immortality>();

                        person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Action = () => {

                            if (person.Limbs[0].SkinMaterialHandler.renderer.sprite == DeadpoolHead)
                            {
                                person.Limbs[0].SkinMaterialHandler.renderer.sprite = DeadpoolMask;
                                person.Limbs[0].PhysicalBehaviour.RefreshOutline();
                            }
                            else
                            {
                                person.Limbs[0].SkinMaterialHandler.renderer.sprite = DeadpoolHead;
                                person.Limbs[0].PhysicalBehaviour.RefreshOutline();
                            }
                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Cowboypool",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "Best gunslinger in the west",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Cowboy.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Deadpool/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Cowboy/Head.png"), ModAPI.LoadSprite("Art/Skins/Cowboy/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/Cowboy/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/Cowboy/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/Deadpool/UpperArm.png"), null, null, ModAPI.LoadSprite("Art/Skins/Cowboy/LowerLeg.png"), ModAPI.LoadSprite("Art/Skins/Cowboy/Foot.png"));

                        person.gameObject.AddComponent<Immortality>();

                        person.Limbs[9].GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[8].GetComponent<SpriteRenderer>().sortingOrder + 1;
                        person.Limbs[6].GetComponent<SpriteRenderer>().sortingOrder = person.Limbs[5].GetComponent<SpriteRenderer>().sortingOrder + 1;

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Wolverine",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "You really are God's Perfect Idiot, aren't you?",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Wolverine.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Wolverine/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Wolverine/Head.png"), ModAPI.LoadSprite("Art/Skins/Wolverine/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/Wolverine/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/Wolverine/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/Wolverine/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/Wolverine/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/Wolverine/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/Wolverine/LowerLeg.png"), null);

                        person.gameObject.AddComponent<Immortality>();
                        person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Action = () => {

                            if (person.Limbs[0].SkinMaterialHandler.renderer.sprite == WolverineHead)
                            {
                                person.Limbs[0].SkinMaterialHandler.renderer.sprite = WolverineMask;
                                person.Limbs[0].PhysicalBehaviour.RefreshOutline();
                            }
                            else
                            {
                                person.Limbs[0].SkinMaterialHandler.renderer.sprite = WolverineHead;
                                person.Limbs[0].PhysicalBehaviour.RefreshOutline();
                            }
                        };

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.3408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/Wolverine/LowerArmClaw.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/Wolverine/LowerArm.png");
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

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Logan",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "its logan!!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Logan2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Logan2/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Logan2/Head.png"), ModAPI.LoadSprite("Art/Skins/Logan2/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/Logan2/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/Logan2/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/Logan2/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/Logan2/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/Logan2/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/Logan2/LowerLeg.png"), null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.3408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/Logan2/LowerArmClaw.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/Logan2/LowerArm.png");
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

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Young Logan",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "its logan BUT YOUNG!!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Logan3.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Logan3/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Logan3/Head.png"), ModAPI.LoadSprite("Art/Skins/Logan3/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/Logan3/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/Logan3/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/Logan3/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/Logan3/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/Logan3/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/Logan3/LowerLeg.png"), null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.3408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/Logan3/LowerArmClaw.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/Logan3/LowerArm.png");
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

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Brown Suit Wolverine",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "You really are God's Perfect Idiot, aren't you?",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/BrownWolverine.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/BrownWolverine/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/BrownWolverine/Head.png"), ModAPI.LoadSprite("Art/Skins/BrownWolverine/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/BrownWolverine/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/BrownWolverine/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/BrownWolverine/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/BrownWolverine/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/BrownWolverine/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/BrownWolverine/LowerLeg.png"), null);

                        person.gameObject.AddComponent<Immortality>();
                        person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Action = () => {

                            if (person.Limbs[0].SkinMaterialHandler.renderer.sprite == WolverineBrownHead)
                            {
                                person.Limbs[0].SkinMaterialHandler.renderer.sprite = WolverineBrownMask;
                                person.Limbs[0].PhysicalBehaviour.RefreshOutline();
                            }
                            else
                            {
                                person.Limbs[0].SkinMaterialHandler.renderer.sprite = WolverineBrownHead;
                                person.Limbs[0].PhysicalBehaviour.RefreshOutline();
                            }
                        };
                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.3408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/BrownWolverine/LowerArmClaw.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/BrownWolverine/LowerArm.png");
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

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Patch",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "You really are God's Perfect Idiot, aren't you?",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Patch.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Patch/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Patch/Head.png"), null, null, null, ModAPI.LoadSprite("Art/Skins/Patch/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/Patch/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/Wolverine/Patch.png"), null, null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.3408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/Patch/LowerArmClaw.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/Patch/LowerArm.png");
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

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Old Man Wolverine",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "The variant seen in the movie for a few seconds!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/OldWolverine.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/OldWolverine/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, null, null, null, ModAPI.LoadSprite("Art/Skins/OldWolverine/LowerBody.png"), null, ModAPI.LoadSprite("Art/Skins/OldWolverine/LowerArm.png"), null, null, null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.3408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/OldWolverine/LowerArmClaw.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/OldWolverine/LowerArm.png");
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

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Wolverine On The Cross",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "The variant seen in the movie for a few seconds!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/NakedWolverine.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/NakedWolverine/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/NakedWolverine/Head.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/LowerLeg.png"), null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.3408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/NakedWolverine/LowerArmClaw.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/NakedWolverine/LowerArm.png");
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

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Wolverine On The Cross",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "The variant seen in the movie for a few seconds!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/NakedWolverine.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/NakedWolverine/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/NakedWolverine/Head.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/NakedWolverine/LowerLeg.png"), null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.3408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/NakedWolverine/LowerArmClaw.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/NakedWolverine/LowerArm.png");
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

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Age of Apocalypse Wolverine",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "The variant seen in the movie for a few seconds!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/APWolverine.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/APWolverine/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/APWolverine/Head.png"), ModAPI.LoadSprite("Art/Skins/APWolverine/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/APWolverine/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/APWolverine/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/APWolverine/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/APWolverine/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/APWolverine/UpperLeg.png"), null, null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.3408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/APWolverine/LowerArmClaw.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/APWolverine/LowerArm.png");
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

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] X-Men Movie Sabertooth",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "its saber time!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/MovieSaber.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/MovieSaber/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/MovieSaber/Head.png"), ModAPI.LoadSprite("Art/Skins/MovieSaber/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/MovieSaber/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/MovieSaber/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/MovieSaber/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/MovieSaber/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/MovieSaber/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/MovieSaber/LowerLeg.png"), null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.2408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/MovieSaber/Claws.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/MovieSaber/LowerArm.png");
                                slicer.triggerCol = newCol;
                                slicer.Untrigger = true;
                                var stabber1 = new GameObject("StabPoint1");

                                stabber1.transform.parent = limb.transform;
                                stabber1.transform.localPosition = new Vector2(0, -0.267f);

                                var stabber3 = new GameObject("StabPoint3");

                                stabber3.transform.parent = limb.transform;
                                stabber3.transform.localPosition = new Vector2(-0.056f, -0.267f);

                                var stabber4 = new GameObject("StabPoint4");

                                stabber4.transform.parent = limb.transform;
                                stabber4.transform.localPosition = new Vector2(0.056f, -0.267f);

                                slicer.stabPoints.Add(stabber1.transform);
                                slicer.stabPoints.Add(stabber3.transform);
                                slicer.stabPoints.Add(stabber4.transform);

                            }
                        }

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LegFront") || limb.name.Contains("FootFront"))
                            {
                                limb.SkinMaterialHandler.renderer.sortingLayerName = "Default";
                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Comic Sabertooth",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "its saber time!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/ComicsSaber.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/ComicsSaber/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/ComicsSaber/Head.png"), ModAPI.LoadSprite("Art/Skins/ComicsSaber/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/ComicsSaber/MiddleBody.png"), null, ModAPI.LoadSprite("Art/Skins/ComicsSaber/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/ComicsSaber/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/ComicsSaber/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/ComicsSaber/LowerLeg.png"), null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.2408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/ComicsSaber/Claws.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/ComicsSaber/LowerArm.png");
                                slicer.triggerCol = newCol;
                                slicer.Untrigger = true;
                                var stabber1 = new GameObject("StabPoint1");

                                stabber1.transform.parent = limb.transform;
                                stabber1.transform.localPosition = new Vector2(0, -0.267f);

                                var stabber3 = new GameObject("StabPoint3");

                                stabber3.transform.parent = limb.transform;
                                stabber3.transform.localPosition = new Vector2(-0.056f, -0.267f);

                                var stabber4 = new GameObject("StabPoint4");

                                stabber4.transform.parent = limb.transform;
                                stabber4.transform.localPosition = new Vector2(0.056f, -0.267f);

                                slicer.stabPoints.Add(stabber1.transform);
                                slicer.stabPoints.Add(stabber3.transform);
                                slicer.stabPoints.Add(stabber4.transform);

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Sabertooth",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "its saber time!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Sabertooth.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Sabertooth/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Sabertooth/Head.png"), ModAPI.LoadSprite("Art/Skins/Sabertooth/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/Sabertooth/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/Sabertooth/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/Sabertooth/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/Sabertooth/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/Sabertooth/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/Sabertooth/LowerLeg.png"), null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.2408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/Sabertooth/Claws.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/Sabertooth/LowerArm.png");
                                slicer.triggerCol = newCol;
                                slicer.Untrigger = true;
                                var stabber1 = new GameObject("StabPoint1");

                                stabber1.transform.parent = limb.transform;
                                stabber1.transform.localPosition = new Vector2(0, -0.267f);

                                var stabber3 = new GameObject("StabPoint3");

                                stabber3.transform.parent = limb.transform;
                                stabber3.transform.localPosition = new Vector2(-0.056f, -0.267f);

                                var stabber4 = new GameObject("StabPoint4");

                                stabber4.transform.parent = limb.transform;
                                stabber4.transform.localPosition = new Vector2(0.056f, -0.267f);

                                slicer.stabPoints.Add(stabber1.transform);
                                slicer.stabPoints.Add(stabber3.transform);
                                slicer.stabPoints.Add(stabber4.transform);

                            }
                        }

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LegFront") || limb.name.Contains("FootFront"))
                            {
                                limb.SkinMaterialHandler.renderer.sortingLayerName = "Default";
                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Juggernaut",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "its saber time!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Juggernaut.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Juggernaut/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Juggernaut/Head.png"), ModAPI.LoadSprite("Art/Skins/Juggernaut/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/Juggernaut/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/Juggernaut/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/Juggernaut/UpperArm.png"), ModAPI.LoadSprite("Art/Skins/Juggernaut/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/Juggernaut/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/Juggernaut/LowerLeg.png"), null);

                        person.gameObject.AddComponent<Immortality>();

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                limb.gameObject.AddComponent<SuperPunch>();
                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] X-23",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "You were always the wrong guy. Until you weren't.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/X-23.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/X-23/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/X-23/Head.png"), null, null, null, null, ModAPI.LoadSprite("Art/Skins/X-23/LowerArm.png"), null, null, ModAPI.LoadSprite("Art/Skins/X-23/Foot.png"));

                        person.gameObject.AddComponent<Immortality>();
                        person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Action = () => {

                            if (person.Limbs[0].SkinMaterialHandler.renderer.sprite == X23Head)
                            {
                                person.Limbs[0].SkinMaterialHandler.renderer.sprite = X23Mask;
                                person.Limbs[0].PhysicalBehaviour.RefreshOutline();
                            }
                            else
                            {
                                person.Limbs[0].SkinMaterialHandler.renderer.sprite = X23Head;
                                person.Limbs[0].PhysicalBehaviour.RefreshOutline();
                            }
                        };

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                                newCol.size = new Vector2(0.142849f, 0.2273769f);
                                newCol.offset = new Vector2(0, -0.3408651f);

                                limb.GetComponent<GripBehaviour>().enabled = false;
                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/X-23/Claws.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/X-23/LowerArm.png");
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

                            }
                            if (limb.name.Contains("Foot"))
                            {
                                var newCol = limb.gameObject.AddComponent<BoxCollider2D>();
                                foreach (var box in limb.GetComponents<BoxCollider2D>())
                                {
                                    if (box != newCol)
                                    {
                                        newCol.size = box.size;
                                    }
                                }
                                
                                newCol.offset = new Vector2(0.2f, 0f);

                                var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                                slicer.Slice = ModAPI.LoadSprite("Art/Skins/X-23/FootClaws.png");
                                slicer.Closed = ModAPI.LoadSprite("Art/Skins/X-23/Foot.png");
                                slicer.triggerCol = newCol;
                                slicer.Untrigger = true;
                                var stabber1 = new GameObject("StabPoint1");
                                stabber1.transform.parent = limb.transform;
                                stabber1.transform.localPosition = new Vector2(0.3f, 0);

                                slicer.stabPoints.Add(stabber1.transform);

                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Nicepool",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "Healing factor?",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Nicepool.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Nicepool/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Nicepool/Head.png"), ModAPI.LoadSprite("Art/Skins/Nicepool/UpperBody.png"), ModAPI.LoadSprite("Art/Skins/Nicepool/MiddleBody.png"), ModAPI.LoadSprite("Art/Skins/Deadpool/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/Deadpool/UpperArm.png"), null, null, null, null);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Ladypool",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "Uzi time, baby.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Ladypool.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Ladypool/Skin.png");
                        person.SetBodyTextures(skin);
                        person.gameObject.AddComponent<Immortality>();
                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Ladypool/Head.png"), ModAPI.LoadSprite("Art/Skins/Ladypool/UpperBody.png"), null, ModAPI.LoadSprite("Art/Skins/Ladypool/LowerBody.png"), ModAPI.LoadSprite("Art/Skins/Ladypool/UpperArm.png"), null, null, null, null);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Elektra",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "Every time one of us has gone up against her, they die. The Punisher, the Quicksilver, the Daredevil.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Elektra.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Elektra/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Elektra/Head.png"), null, null, ModAPI.LoadSprite("Art/Skins/Elektra/LowerBody.png"), null, null, null, null, null);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Johnny Storm",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "Every time one of us has gone up against her, they die. The Punisher, the Quicksilver, the Daredevil.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Johnny.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Johnny/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Johnny/Head.png"), null, null, ModAPI.LoadSprite("Art/Skins/Johnny/LowerBody.png"), null, null, null, null, null);
                        var fire = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[0].transform);
                        fire.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        var fire2 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[2].transform);
                        fire2.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        fire2.gameObject.transform.localScale = new Vector3(3, 3, 3);
                        var fire3 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[5].transform);
                        fire3.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        var fire4 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[8].transform);
                        fire4.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        var fire5 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[11].transform);
                        fire5.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        var fire6 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[13].transform);
                        fire6.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        foreach (var limb in person.Limbs)
                        {
                            var newprops = GameObject.Instantiate(limb.PhysicalBehaviour.Properties);
                            newprops.Flammability = 0;
                            limb.PhysicalBehaviour.Properties = newprops;

                            if (limb.name.Contains("LowerArm"))
                            {
                                limb.gameObject.AddComponent<FirebenderAbility>().Activate(limb);
                            }
                        }

                        person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Action = () => { 
                        
                            if (fire.GetComponent<ParticleSystem>().isPlaying)
                            {
                                fire.GetComponent<ParticleSystem>().Stop();
                                fire2.GetComponent<ParticleSystem>().Stop();
                                fire3.GetComponent<ParticleSystem>().Stop();
                                fire4.GetComponent<ParticleSystem>().Stop();
                                fire5.GetComponent<ParticleSystem>().Stop();
                                fire6.GetComponent<ParticleSystem>().Stop();
                            }
                            else
                            {
                                fire.GetComponent<ParticleSystem>().Play();
                                fire2.GetComponent<ParticleSystem>().Play();
                                fire3.GetComponent<ParticleSystem>().Play();
                                fire4.GetComponent<ParticleSystem>().Play();
                                fire5.GetComponent<ParticleSystem>().Play();
                                fire6.GetComponent<ParticleSystem>().Play();
                            }
                        
                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Pyro",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "Every time one of us has gone up against her, they die. The Punisher, the Quicksilver, the Daredevil.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Pyro.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Pyro/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Pyro/Head.png"), null, null, null, null, ModAPI.LoadSprite("Art/Skins/Pyro/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/Pyro/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/Pyro/LowerLeg.png"), null);
                        var fire = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[0].transform);
                        fire.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        var fire2 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[2].transform);
                        fire2.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        fire2.gameObject.transform.localScale = new Vector3(3, 3, 3);
                        var fire3 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[5].transform);
                        fire3.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        var fire4 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[8].transform);
                        fire4.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        var fire5 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[11].transform);
                        fire5.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        var fire6 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().FireParticles, person.Limbs[13].transform);
                        fire6.gameObject.transform.localPosition = new Vector3(0, -0.1f);
                        foreach (var limb in person.Limbs)
                        {
                            var newprops = GameObject.Instantiate(limb.PhysicalBehaviour.Properties);
                            newprops.Flammability = 0;
                            limb.PhysicalBehaviour.Properties = newprops;

                            if (limb.name.Contains("LowerArm"))
                            {
                                limb.gameObject.AddComponent<FirebenderAbility>().Activate(limb);
                            }
                        }

                        person.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Action = () => {

                            if (fire.GetComponent<ParticleSystem>().isPlaying)
                            {
                                fire.GetComponent<ParticleSystem>().Stop();
                                fire2.GetComponent<ParticleSystem>().Stop();
                                fire3.GetComponent<ParticleSystem>().Stop();
                                fire4.GetComponent<ParticleSystem>().Stop();
                                fire5.GetComponent<ParticleSystem>().Stop();
                                fire6.GetComponent<ParticleSystem>().Stop();
                            }
                            else
                            {
                                fire.GetComponent<ParticleSystem>().Play();
                                fire2.GetComponent<ParticleSystem>().Play();
                                fire3.GetComponent<ParticleSystem>().Play();
                                fire4.GetComponent<ParticleSystem>().Play();
                                fire5.GetComponent<ParticleSystem>().Play();
                                fire6.GetComponent<ParticleSystem>().Play();
                            }

                        };
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Mr. Paradox",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Paradox.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Paradox/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Paradox/Head.png"), null, null, null, null, ModAPI.LoadSprite("Art/Skins/Paradox/LowerArm.png"), null, ModAPI.LoadSprite("Art/Skins/Paradox/LowerLeg.png"), null);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Toad",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "Ribbit",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Toad.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Toad/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/toad/Head.png"), ModAPI.LoadSprite("Art/Skins/toad/UpperBody.png"), null, null, null, ModAPI.LoadSprite("Art/Skins/Toad/LowerArm.png"), ModAPI.LoadSprite("Art/Skins/Toad/UpperLeg.png"), ModAPI.LoadSprite("Art/Skins/Toad/LowerLeg.png"), null);
                        person.Limbs[0].Joint.useLimits = false;
                        person.Limbs[0].gameObject.AddComponent<WebBehaviour>().web = ModAPI.LoadSprite("Art/Weapons/Tongue.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Cassandra Nova",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Cassandra.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Cassandra/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, null, ModAPI.LoadSprite("Art/Skins/Cassandra/UpperBody.png"), null, ModAPI.LoadSprite("Art/Skins/Cassandra/LowerBody.png"), null, null, null, null, null);

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LowerArm"))
                            {
                                limb.gameObject.AddComponent<Telekinesis>();
                            }
                            if (limb.name.Contains("LegFront") || limb.name.Contains("FootFront"))
                            {
                                limb.SkinMaterialHandler.renderer.sortingLayerName = "Default";
                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] The Gambit",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "I'm about to make a name for myself!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Gambit.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Gambit/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Gambit/Head.png"), ModAPI.LoadSprite("Art/Skins/Gambit/UpperBody.png"), null, ModAPI.LoadSprite("Art/Skins/Gambit/LowerBody.png"), null, null, null, null, null);

                        foreach (var limb in person.Limbs)
                        {
                            if (limb.name.Contains("LegFront") || limb.name.Contains("FootFront"))
                            {
                                limb.SkinMaterialHandler.renderer.sortingLayerName = "Default";
                            }
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] TVA Agent",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "The storm troopers of the marvel multiverse.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/TVA.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/TVA/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/TVA/Head.png"), null, null, ModAPI.LoadSprite("Art/Skins/TVA/LowerBody.png"), null, ModAPI.LoadSprite("Art/Skins/TVA/LowerArm.png"), null, null, null);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Blade",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "There's only ever gonna be one blade.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Blade.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Blade/Skin.png");
                        person.SetBodyTextures(skin);

                        Timtam.MakeCustomSkin(person, ModAPI.LoadSprite("Art/Skins/Blade/Head.png"), null, null, ModAPI.LoadSprite("Art/Skins/Blade/LowerBody.png"), null, null, null, null, null);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "[DP&Wolverine] Logan Skeleton",
                    NameToOrderByOverride = "3",
                    DescriptionOverride = "So this is what it feels like.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Logan.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Art/Skins/Logan/Skin.png");
                        person.SetBodyTextures(skin);

                        person.Braindead = true;

                        foreach (var limb in person.Limbs)
                        {
                            limb.CirculationBehaviour.ClearLiquid();
                            limb.CirculationBehaviour.ForceSetAllLiquid(0);
                            limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("BLOOD"), 99999);
                            limb.Health = 0;
                            if (limb.HasJoint)
                            {
                                limb.BreakingThreshold = 0.5f;
                            }
                            limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Metal");
                        }


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "[DP&Wolverine] Katana",
                    NameToOrderByOverride = "!!!!",
                    DescriptionOverride = "One of deadpool's favorite tools for slaughtering people.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Katana.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Weapons/Katana.png");
                        Instance.GetComponent<PhysicalBehaviour>().RefreshOutline();

                        foreach (var col in Instance.GetComponents<Collider2D>())
                        {
                            Destroy(col);
                        }

                        var trigCol = Instance.AddComponent<BoxCollider2D>();
                        trigCol.offset = new Vector2(0, 0.1282685f);
                        trigCol.size = new Vector2 (0.05714286f, 0.8577486f);

                        var Col = Instance.AddComponent<BoxCollider2D>();
                        Col.offset = new Vector2(0f, -0.414285f);
                        Col.size = new Vector2(0.06495667f, 0.2857157f);

                        var stabber1 = new GameObject("StabPoint1");

                        stabber1.transform.parent = Instance.transform;
                        stabber1.transform.localPosition = new Vector2(0, 0.55f);

                        var stabber2 = new GameObject("StabPoint2");

                        stabber2.transform.parent = Instance.transform;
                        stabber2.transform.localPosition = new Vector2(0, 0.443f);

                        var stabber3 = new GameObject("StabPoint3");

                        stabber3.transform.parent = Instance.transform;
                        stabber3.transform.localPosition = new Vector2(0, 0.28f);

                        var stabber4 = new GameObject("StabPoint4");

                        stabber4.transform.parent = Instance.transform;
                        stabber4.transform.localPosition = new Vector2(0, 0.142f);

                        var stabber5 = new GameObject("StabPoint5");

                        stabber5.transform.parent = Instance.transform;
                        stabber5.transform.localPosition = new Vector2(0, 0);

                        var stabber6 = new GameObject("StabPoint6");

                        stabber6.transform.parent = Instance.transform;
                        stabber6.transform.localPosition = new Vector2(0, -0.119f);

                        var stabber7 = new GameObject("StabPoint7");

                        stabber7.transform.parent = Instance.transform;
                        stabber7.transform.localPosition = new Vector2(0, -0.236f);

                        Instance.gameObject.AddComponent<SliceyBehaviour>().triggerCol = trigCol;
                        Instance.gameObject.GetComponent<SliceyBehaviour>().Slice = ModAPI.LoadSprite("Art/Weapons/Katana.png");
                        Instance.gameObject.GetComponent<SliceyBehaviour>().Closed = ModAPI.LoadSprite("Art/Weapons/ClosedKatana.png");
                        Instance.gameObject.GetComponent<SliceyBehaviour>().stabPoints.Add(stabber1.transform);
                        Instance.gameObject.GetComponent<SliceyBehaviour>().stabPoints.Add(stabber2.transform);
                        Instance.gameObject.GetComponent<SliceyBehaviour>().stabPoints.Add(stabber3.transform);
                        Instance.gameObject.GetComponent<SliceyBehaviour>().stabPoints.Add(stabber4.transform);
                        Instance.gameObject.GetComponent<SliceyBehaviour>().stabPoints.Add(stabber5.transform);
                        Instance.gameObject.GetComponent<SliceyBehaviour>().stabPoints.Add(stabber6.transform);
                        Instance.gameObject.GetComponent<SliceyBehaviour>().stabPoints.Add(stabber7.transform);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[DP&Wolverine] Gambit's Telescoping Bo Staff",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "Gambit's weapon of choice for attacking wrong-doers, aside from cards of course.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Staff.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Weapons/Staff2Small.png");
                        Instance.GetComponent<PhysicalBehaviour>().RefreshOutline();
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        Instance.AddComponent<Staff>().StaffOpened = ModAPI.LoadSprite("Art/Weapons/Staff2.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("9mm Pistol"),
                    NameOverride = "[DP&Wolverine] Golden Pistol",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "They are extremely shiney",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Pistol.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Weapons/Pistol.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                        UnityEngine.Object.Destroy(Instance.transform.FindChild("Slide").gameObject.GetComponent<RemoveWhenModded>());
                        Instance.transform.FindChild("Slide").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Weapons/PistolThing.png");
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Magnum Revolver"),
                    NameOverride = "[DP&Wolverine] Golden Revolver",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "Fit for the best gunslinger in the west!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Revolver.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Weapons/Revolver.png");
                        Instance.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "[DP&Wolverine] Wolverine Claws",
                    NameToOrderByOverride = "!!!!",
                    DescriptionOverride = "Attach to anyone's arms and they can get sick claws like sabertooth!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Claws.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Weapons/Claws.png");
                        Instance.GetComponent<PhysicalBehaviour>().RefreshOutline();
                        Instance.FixColliders();
                        Instance.AddComponent<WolverineGiver>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "[DP&Wolverine] Sabertooth Claws",
                    NameToOrderByOverride = "!!!!",
                    DescriptionOverride = "Attach to anyone's arms and they can get sick claws like wolverine!",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Claws2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Weapons/Claws2.png");
                        Instance.GetComponent<PhysicalBehaviour>().RefreshOutline();
                        Instance.FixColliders();
                        Instance.AddComponent<ClawGiver>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "[DP&Wolverine] Elektra's Sais",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "long daggers with narrow blades and twin blade guards.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Sai.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Weapons/Sai.png");
                        Instance.GetComponent<PhysicalBehaviour>().RefreshOutline();
                        Instance.FixColliders();
                    }
                }
            );

            #region ce

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Dogpool",
                    NameToOrderByOverride = "2",
                    DescriptionOverride = "Dogpool's tongue is an acquired taste. I recommend not acquiring it.",
                    CategoryOverride = ModAPI.FindCategory("Deadpool & Wolverine"),
                    ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/Dogpool.png"),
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

                        Instance.AddComponent<Immortality>();

                        PersonBehaviour person = Instance.GetComponent<PersonBehaviour>();
                        person.CountDeathAsStat = false;
                        GameObject Limb1 = person.Limbs[0].gameObject;
                        Limb1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Dogpool/LimbSpriteSkin1.png");
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteFlesh1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteBone1.png").texture);
                        Limb1.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteDamage1.png").texture);
                        Limb1.transform.localPosition = new Vector3(0f, 0.01428571f, 0f);
                        Limb1.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb1.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Torso;
                        Limb1.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb1.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb1.GetComponent<LimbBehaviour>().BaseStrength = 3f;
                        Limb1.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb1.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb1.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb1.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb1.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb1.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb1.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb1.GetComponent<CirculationBehaviour>().IsPump = true;
                        Limb1.GetComponent<LimbBehaviour>().HasLungs = true;
                        Limb1.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb1.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb2 = person.Limbs[1].gameObject;
                        Limb2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Dogpool/LimbSpriteSkin2.png");
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteFlesh2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteBone2.png").texture);
                        Limb2.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteDamage2.png").texture);
                        Limb2.transform.localPosition = new Vector3(-0.1285714f, -0.1428571f, 0.1f);
                        Limb2.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb2.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb2.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb2.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb2.GetComponent<LimbBehaviour>().BaseStrength = 3f;
                        Limb2.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb2.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb2.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb2.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb2.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb2.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb2.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb2.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb2.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb2.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb2.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb3 = person.Limbs[2].gameObject;
                        Limb3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Dogpool/LimbSpriteSkin3.png");
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteFlesh3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteBone3.png").texture);
                        Limb3.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteDamage3.png").texture);
                        Limb3.transform.localPosition = new Vector3(-0.1285714f, -0.1428571f, -0.1f);
                        Limb3.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb3.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb3.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb3.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb3.GetComponent<LimbBehaviour>().BaseStrength = 3f;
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
                        Limb4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Dogpool/LimbSpriteSkin4.png");
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteFlesh4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteBone4.png").texture);
                        Limb4.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteDamage4.png").texture);
                        Limb4.transform.localPosition = new Vector3(0.1285714f, -0.1428571f, 0.1f);
                        Limb4.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb4.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb4.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
                        Limb4.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb4.GetComponent<LimbBehaviour>().BaseStrength = 3f;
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
                        Limb5.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Dogpool/LimbSpriteSkin5.png");
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteFlesh5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteBone5.png").texture);
                        Limb5.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteDamage5.png").texture);
                        Limb5.transform.localPosition = new Vector3(0.1285714f, -0.1428571f, -0.1f);
                        Limb5.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb5.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Legs;
                        Limb5.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Limb5.GetComponent<SpriteRenderer>().sortingOrder = 0;
                        Limb5.GetComponent<LimbBehaviour>().BaseStrength = 3f;
                        Limb5.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb5.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb5.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb5.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb5.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb5.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb5.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb5.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb5.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb5.GetComponent<LimbBehaviour>().IsLethalToBreak = false;
                        Limb5.GetComponent<LimbBehaviour>().HasBrain = false;
                        GameObject Limb6 = person.Limbs[5].gameObject;
                        Limb6.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Dogpool/LimbSpriteSkin6.png");
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteFlesh6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteBone6.png").texture);
                        Limb6.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteDamage6.png").texture);
                        Limb6.transform.localPosition = new Vector3(0.2428571f, 0.1f, 0f);
                        Limb6.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb6.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Head;
                        Limb6.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb6.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb6.GetComponent<LimbBehaviour>().BaseStrength = 3f;
                        Limb6.GetComponent<LimbBehaviour>().BloodMuscleStrengthRatio = 1f;
                        Limb6.GetComponent<LimbBehaviour>().InitialHealth = 50f;
                        Limb6.GetComponent<LimbBehaviour>().Health = 50f;
                        Limb6.GetComponent<LimbBehaviour>().FakeUprightForce = 0.005f;
                        Limb6.GetComponent<LimbBehaviour>().BreakingThreshold = 4f;
                        Limb6.GetComponent<LimbBehaviour>().Vitality = 2f;
                        Limb6.GetComponent<LimbBehaviour>().VitalParts = null;
                        Limb6.GetComponent<CirculationBehaviour>().IsPump = false;
                        Limb6.GetComponent<LimbBehaviour>().HasLungs = false;
                        Limb6.GetComponent<LimbBehaviour>().IsLethalToBreak = true;
                        Limb6.GetComponent<LimbBehaviour>().HasBrain = true;
                        Limb6.AddComponent<GripBehaviour>();
                        GameObject Limb7 = person.Limbs[6].gameObject;
                        Limb7.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Art/Dogpool/LimbSpriteSkin7.png");
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteFlesh7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteBone7.png").texture);
                        Limb7.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", ModAPI.LoadSprite("Art/Dogpool/LimbSpriteDamage7.png").texture);
                        Limb7.transform.localPosition = new Vector3(-0.2857143f, 0.07142857f, 0f);
                        Limb7.transform.eulerAngles = new Vector3(0f, 0f, 0f) * Mathf.Sign(person.transform.localScale.x);
                        Limb7.GetComponent<LimbBehaviour>().RoughClassification = LimbBehaviour.BodyPart.Arms;
                        Limb7.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                        Limb7.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Limb7.GetComponent<LimbBehaviour>().BaseStrength = 3f;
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
                        int limbCount = 7;

                        GameObject.Destroy(Limb1.GetComponent<LimbBehaviour>().Joint);
                        Limb1.GetComponent<LimbBehaviour>().HasJoint = false;
                        Limb1.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb6.GetComponent<ConnectedNodeBehaviour>(),
                   Limb4.GetComponent<ConnectedNodeBehaviour>(),
                   Limb5.GetComponent<ConnectedNodeBehaviour>(),
                   Limb2.GetComponent<ConnectedNodeBehaviour>(),
                   Limb3.GetComponent<ConnectedNodeBehaviour>(),
                   Limb7.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb1.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb6.GetComponent<CirculationBehaviour>(),
                   Limb4.GetComponent<CirculationBehaviour>(),
                   Limb5.GetComponent<CirculationBehaviour>(),
                   Limb2.GetComponent<CirculationBehaviour>(),
                   Limb3.GetComponent<CirculationBehaviour>(),
                   Limb7.GetComponent<CirculationBehaviour>(),
               };
                        Limb1.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb6.GetComponent<LimbBehaviour>(),
                   Limb4.GetComponent<LimbBehaviour>(),
                   Limb5.GetComponent<LimbBehaviour>(),
                   Limb2.GetComponent<LimbBehaviour>(),
                   Limb3.GetComponent<LimbBehaviour>(),
                   Limb7.GetComponent<LimbBehaviour>(),
               };
                        Limb1.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb6.GetComponent<SkinMaterialHandler>(),
                   Limb4.GetComponent<SkinMaterialHandler>(),
                   Limb5.GetComponent<SkinMaterialHandler>(),
                   Limb2.GetComponent<SkinMaterialHandler>(),
                   Limb3.GetComponent<SkinMaterialHandler>(),
                   Limb7.GetComponent<SkinMaterialHandler>(),
               };
                        Limb2.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb2Joint = Limb2.GetComponent<LimbBehaviour>().Joint;
                        Limb2Joint.anchor = new Vector2(-0.01367769f, 0.05750774f);
                        Limb2Joint.autoConfigureConnectedAnchor = true; Limb2Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim2 = Limb2Joint.limits;
                        lim2.min = -90f;
                        lim2.max = 90f;
                        Limb2Joint.limits = lim2;
                        Limb2.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb2.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb2.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb2.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb2Joint.useLimits = true;
                        Limb3.GetComponent<LimbBehaviour>().Joint = Limb3.AddComponent<HingeJoint2D>();
                        Limb3.GetComponent<LimbBehaviour>().HasJoint = true;
                        Limb3.AddComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb3Joint = Limb3.GetComponent<LimbBehaviour>().Joint;
                        Limb3Joint.anchor = new Vector2(-0.01658009f, 0.05562955f);
                        Limb3Joint.autoConfigureConnectedAnchor = true; Limb3Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim3 = Limb3Joint.limits;
                        lim3.min = -90f;
                        lim3.max = 90f;
                        Limb3Joint.limits = lim3;
                        Limb3.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb3.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb3.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb3.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb3Joint.useLimits = true;
                        Limb4.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb4Joint = Limb4.GetComponent<LimbBehaviour>().Joint;
                        Limb4Joint.anchor = new Vector2(-0.02685486f, 0.05750774f);
                        Limb4Joint.autoConfigureConnectedAnchor = true; Limb4Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim4 = Limb4Joint.limits;
                        lim4.min = -90f;
                        lim4.max = 90f;
                        Limb4Joint.limits = lim4;
                        Limb4.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb4.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb4.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb4.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb4Joint.useLimits = true;
                        Limb5.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb5Joint = Limb5.GetComponent<LimbBehaviour>().Joint;
                        Limb5Joint.anchor = new Vector2(-0.02813932f, 0.06011513f);
                        Limb5Joint.autoConfigureConnectedAnchor = true; Limb5Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim5 = Limb5Joint.limits;
                        lim5.min = -90f;
                        lim5.max = 90f;
                        Limb5Joint.limits = lim5;
                        Limb5.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb5.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb5.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb5.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb5Joint.useLimits = true;
                        Limb6.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb6Joint = Limb6.GetComponent<LimbBehaviour>().Joint;
                        Limb6Joint.anchor = new Vector2(-0.07304588f, -0.01524458f);
                        Limb6Joint.autoConfigureConnectedAnchor = true; Limb6Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim6 = Limb6Joint.limits;
                        lim6.min = -76.93067f;
                        lim6.max = 63.43497f;
                        Limb6Joint.limits = lim6;
                        Limb6.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb6.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb6.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb6.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb6Joint.useLimits = true;
                        Limb7.GetComponent<GoreStringBehaviour>().Other = Limb1.GetComponent<Rigidbody2D>();
                        var Limb7Joint = Limb7.GetComponent<LimbBehaviour>().Joint;
                        Limb7Joint.anchor = new Vector2(0.0581159f, -0.04268564f);
                        Limb7Joint.autoConfigureConnectedAnchor = true; Limb7Joint.connectedBody = Limb1.GetComponent<Rigidbody2D>();
                        var lim7 = Limb7Joint.limits;
                        lim7.min = -71.56506f;
                        lim7.max = 85.55875f;
                        Limb7Joint.limits = lim7;
                        Limb7.GetComponent<ConnectedNodeBehaviour>().Connections = new ConnectedNodeBehaviour[]{
                   Limb1.GetComponent<ConnectedNodeBehaviour>(),
               };
                        Limb7.GetComponent<CirculationBehaviour>().PushesTo = new CirculationBehaviour[]{
                   Limb1.GetComponent<CirculationBehaviour>(),
               };
                        Limb7.GetComponent<LimbBehaviour>().ConnectedLimbs = new List<LimbBehaviour>(){
                   Limb1.GetComponent<LimbBehaviour>(),
               };
                        Limb7.GetComponent<SkinMaterialHandler>().adjacentLimbs = new SkinMaterialHandler[]{
                   Limb1.GetComponent<SkinMaterialHandler>(),
               };
                        Limb7Joint.useLimits = true;


                        for (int i = limbCount; i < person.Limbs.Length; i++)
                        {
                            person.Limbs[i].PhysicalBehaviour.Disintegrate();
                        }

                        foreach (var Limb in person.Limbs)
                        {
                            Limb.gameObject.FixColliders();
                            Limb.ImmuneToDamage = true;
                            Limb.CirculationBehaviour.ImmuneToDamage = true;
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
                    }
                }
            );

            #endregion
        }
    }

    public class WebBehaviour : MonoBehaviour, Messages.IUse
    {
        private bool isFired = false;
        public Vector2 barrelPosition = new Vector2(0.14f, -0.1f);
        public float TheBreakForce = 1000f;
        private Vector2 firstVector;
        private Rigidbody2D firstRB;
        public Sprite web;

        public void Start()
        {
            web.texture.wrapMode = TextureWrapMode.Repeat;
        }

        public Vector2 BarrelPosition
        {
            get { return transform.TransformPoint(barrelPosition); }
        }

        public void Use(ActivationPropagation activation)
        {
            Shoot();
        }

        public void Shoot()
        {
            if (isFired)
            {
                DestroyJoints();
                isFired = false;
                return;
            }

            var direction = transform.right;
            if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
            {
                direction = -transform.right;
            }

            RaycastHit2D hit = GetValidHit(Physics2D.RaycastAll(BarrelPosition, direction, 1));
            if (hit.collider != null)
            {
                CreateJoint(hit.collider.gameObject.GetComponent<Rigidbody2D>(), hit.transform.InverseTransformPoint(hit.point));
            }
            else
            {
                Vector2 endPoint = BarrelPosition + (Vector2)(direction * 1);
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
            joint.anchor = new Vector2(0.14f, -0.1f);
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
            energyWire.WireColor = new Color(205, 205, 207);
            energyWire.WireMaterial = GetComponent<SpriteRenderer>().material;
            energyWire.WireWidth = 0.055f;
            energyWire.typedJoint = joint;
            energyWire.WireMaterial.mainTexture = web.texture;
        }
    }

    public class SuperPunch : MonoBehaviour
    {
        void OnCollisionEnter2D(Collision2D collision)
        {
            Vector2 relativeVelocity = collision.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * 5;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 6)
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
            }else
            {
                muzzle.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            
            flame.Muzzle = muzzle.transform;
        }
    }

    public class Staff : MonoBehaviour, Messages.IUse
    {
        bool staffOut = false;
        public Sprite StaffOpened;
        Sprite StaffClosed;

        void Start()
        {
            StaffClosed = GetComponent<SpriteRenderer>().sprite;
        }

        public void Use(ActivationPropagation activation)
        {
            if (staffOut)
            {
                GetComponent<SpriteRenderer>().sprite = StaffClosed;
                GetComponent<PhysicalBehaviour>().RefreshOutline();
                GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                this.gameObject.FixColliders();
                staffOut = false;
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = StaffOpened;
                GetComponent<PhysicalBehaviour>().RefreshOutline();
                GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                this.gameObject.FixColliders();
                staffOut = true;
            }
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            Vector2 relativeVelocity = collision.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * 5;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 6 && staffOut)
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

    public class Telekinesis : MonoBehaviour, Messages.IUseContinuous, Messages.IUse
    {
        public float rayDistance = 10f;
        public float forceMagnitude = 20f;
        public LayerMask layerMask;
        public float holdDistance = 4f;
        public float closeDistanceThreshold = 0.1f;

        private GameObject target;

        public void Use(ActivationPropagation activation)
        {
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

        public void UseContinuous(ActivationPropagation activation)
        {
            if (target != null)
            {
                Rigidbody2D rb = target.GetComponent<Rigidbody2D>();

                if (rb != null && rb.bodyType != RigidbodyType2D.Static)
                {
                    Vector2 targetPosition = (Vector3)transform.position + (-transform.up * holdDistance);
                    Vector2 direction = targetPosition - rb.position;
                    float distance = direction.magnitude;

                    float adjustedForceMagnitude = Mathf.Lerp(0, forceMagnitude, distance / closeDistanceThreshold);
                    adjustedForceMagnitude = Mathf.Clamp(adjustedForceMagnitude, 0, forceMagnitude);

                    rb.velocity = direction.normalized * adjustedForceMagnitude;
                }
            }else
            {
                layerMask = LayerMask.GetMask("Objects");
                RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up, rayDistance, layerMask);

                if (hit.collider != null)
                {
                    if (target != hit.collider.gameObject && hit.collider.gameObject.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Static)
                    {
                        target = hit.collider.gameObject;
                    }
                }
            }
        }
    }

    public class ClawGiver : MonoBehaviour
    {

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.GetComponent<LimbBehaviour>())
            {
                if (col.gameObject.name.Contains("LowerArm"))
                {
                    var limb = col.gameObject.GetComponent<LimbBehaviour>();
                    var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                    newCol.size = new Vector2(0.142849f, 0.2273769f);
                    newCol.offset = new Vector2(0, -0.3408651f);

                    limb.GetComponent<GripBehaviour>().enabled = false;
                    var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                    slicer.Slice = Timtam.MergeSpritesWithShaderHandling(limb.GetComponent<SpriteRenderer>().sprite, Mod.Claws2, limb.GetComponent<SpriteRenderer>().material);
                    slicer.Closed = limb.GetComponent<SpriteRenderer>().sprite;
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

                    Destroy(gameObject);
                }
            }
        }

    }

    public class WolverineGiver : MonoBehaviour
    {

        public void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.GetComponent<LimbBehaviour>())
            {
                if (col.gameObject.name.Contains("LowerArm"))
                {
                    var limb = col.gameObject.GetComponent<LimbBehaviour>();
                    var newCol = limb.gameObject.AddComponent<BoxCollider2D>();

                    newCol.size = new Vector2(0.142849f, 0.2273769f);
                    newCol.offset = new Vector2(0, -0.3408651f);

                    limb.GetComponent<GripBehaviour>().enabled = false;
                    var slicer = limb.gameObject.AddComponent<SliceyBehaviour>();
                    slicer.Slice = Mod.WolverineClaws;
                    slicer.Closed = limb.GetComponent<SpriteRenderer>().sprite;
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

                    Destroy(gameObject);
                }
            }
        }

    }

    public class SliceyBehaviour : MonoBehaviour, Messages.IUse
    {
        public Collider2D triggerCol;

        public bool Slices;
        public bool Untrigger;
        bool SwitchTextures;
        bool OnCooldown;
        public Sprite Slice;
        public Sprite Closed;
        FixedJoint2D joint;
        public List<Transform> stabPoints = new List<Transform>();
        bool limb = false;

        void OnDisable()
        {
            if (joint != null)
            {
                Destroy(joint);
            }
        }

        void Start()
        {
            if (Slice != null && Closed != null)
            {
                SwitchTextures = true;

                if (Slices)
                {
                    GetComponent<SpriteRenderer>().sprite = Slice;
                    GetComponent<PhysicalBehaviour>().RefreshOutline();
                }else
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
            }else
            {
                triggerCol.isTrigger = false;
            }

            if (Untrigger)
            {
                triggerCol.isTrigger = true;
            }
        }

        public void Use(ActivationPropagation activation)
        {
            StartCoroutine(PlaySound(Mod.Shing));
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
                        ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        col.GetComponent<LimbBehaviour>().Damage(20);
                    }
                }else
                {
                    ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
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
                        ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        col.GetComponent<LimbBehaviour>().Damage(20);
                    }
                }
                else
                {
                    ModAPI.CreateParticleEffect("BloodExplosion", col.transform.position).transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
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
                    }else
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
                }else if (!OnCooldown)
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

    public class Immortality : MonoBehaviour
    {

        public bool onCooldown = false;
        public PersonBehaviour person;

        public void OnEnable()
        {
            onCooldown = false;
        }

        public void Start()
        {
            person = GetComponent<PersonBehaviour>();
            person.Limbs[1].CirculationBehaviour.ImmuneToDamage = false;
            foreach (var limb in person.Limbs)
            {
                limb.ImmuneToDamage = true;
                limb.BreakingThreshold = Mathf.Infinity;
                if (limb.HasJoint)
                {
                    limb.Joint.breakForce = Mathf.Infinity;
                }
            }
        }

        public void FixedUpdate()
        {
            person.Consciousness = 100;
            person.PainLevel = 0;
            person.AdrenalineLevel = 100;
            person.Braindead = false;
            person.BrainDamagedTime = 0;
            person.BrainDamaged = false;
            person.Heartbeat = 666;
            
            foreach (var limb in person.Limbs)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("BLOOD"), 1);
                limb.Numbness = 0;
                limb.CirculationBehaviour.BleedingRate *= 0.9f;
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

        public static void MakeCustomHead(GameObject Head, Sprite HeadSprite)
        {
            Head.GetComponent<SpriteRenderer>().sprite = Timtam.MergeSpritesWithShaderHandling(Head.GetComponent<SpriteRenderer>().sprite, HeadSprite, Head.GetComponent<SpriteRenderer>().material);
        }

        public static void MakeCustomSkin(PersonBehaviour person, Sprite HeadSprite, Sprite UpperBodySprite, Sprite MiddleBodySprite, Sprite LowerBodySprite, Sprite UpperArmSprite, Sprite LowerArmSprite, Sprite UpperLegSprite, Sprite LowerLegSprite, Sprite FootSprite)
        {
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Head"))
                {
                    if (HeadSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, HeadSprite, Head.material);
                    }
                }
                else if (limb.name.Contains("UpperBody"))
                {
                    if (UpperBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, UpperBodySprite, Head.material);
                    }
                }
                else if (limb.name.Contains("MiddleBody"))
                {
                    if (MiddleBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, MiddleBodySprite, Head.material);
                    }
                }
                else if (limb.name.Contains("LowerBody"))
                {
                    if (LowerBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, LowerBodySprite, Head.material);
                    }
                }
                else if (limb.name.Contains("UpperArm"))
                {
                    if (UpperArmSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, UpperArmSprite, Head.material);
                    }
                }
                else if (limb.name.Contains("LowerArm"))
                {
                    if (LowerArmSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, LowerArmSprite, Head.material);
                    }
                }
                else if (limb.name.Contains("UpperLeg"))
                {
                    if (UpperLegSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, UpperLegSprite, Head.material);
                    }
                }
                else if (limb.name.Contains("LowerLeg"))
                {
                    if (LowerLegSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, LowerLegSprite, Head.material);
                    }
                }
                if (limb.name.Contains("Foot"))
                {
                    if (FootSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, FootSprite, Head.material);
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
