using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

namespace Humans
{
    public class Humans
    {

        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Bandit H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "A mischeivious little thing",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("BanditThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Bandit.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Businessman H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Does his taxes!",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("BusinessmanThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Businessman.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Prisoner H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Does(n't do) his taxes!\n(New texture completly by Adept on the PPG discord)",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("PrisonerThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Prisoner.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Casual H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Not so filthy",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("CasualThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Casual.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "SWAT H+",
                    NameToOrderByOverride = "HumanSWAT2",
                    DescriptionOverride = "OPEN UP \n (This new texture was completly inspired by Adept's texture from the PPG discord)",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("SWATThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("SWAT.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

						var head = Instance.transform.Find("Head");
						var headRenderer = head.GetComponent<SpriteRenderer>();
						
						var partyhat = new GameObject("hat");
						partyhat.transform.SetParent(head);
						partyhat.transform.localPosition = new Vector3(0f, 0f);
						partyhat.transform.localRotation = Quaternion.identity;
						partyhat.transform.localScale = Vector3.one;

						var partyhatsprite = partyhat.AddComponent<SpriteRenderer>();
						partyhatsprite.sprite = ModAPI.LoadSprite("SWATHelm.png");
						partyhatsprite.sortingLayerName = headRenderer.sortingLayerName;
						partyhatsprite.sortingOrder = headRenderer.sortingOrder + 1;
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Soldier (Grass) H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "*Vietnam Flashbacks*",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("GrassSoldierThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("GrassSoldier.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Soldier (Sand) H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Queue: Darude Sandstorm",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("SandSoldierThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("SandSoldier.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Surgeon H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "90% Mortality Rate",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("SurgeonThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Surgeon.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Policeman H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Hands in the air!",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("PoliceThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Police.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Casual 2 H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Greenscreen?",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("Casual2Thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Casual2.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Casual 3 H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Hey apple",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("Casual3Thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Casual3.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Casual 4 H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "I want your lemons",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("Casual4Thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Casual4.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Hazmat Suit H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "2 metres!\n(New texture completly by Adept on the PPG discord)",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("HazmatThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Hazmat.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Blue Man H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Abu Dee Abu Die",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("BlueThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Blue.png");
                        var flesh = ModAPI.LoadTexture("BlueFlesh.png");
                        var bone = ModAPI.LoadTexture("BlueSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();

                        person.SetBodyTextures(skin, flesh, bone, 1);

                        person.SetBruiseColor(94, 135, 255);
                        person.SetSecondBruiseColor(8, 0, 255);
                        person.SetThirdBruiseColor(238, 0, 255);
                        person.SetBloodColour(14, 11, 163);
                        person.SetRottenColour(111, 0, 237);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "namuH H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "detrevnI",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("namuHThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("namuH.png");
                        var flesh = ModAPI.LoadTexture("hselF.png");
                        var bone = ModAPI.LoadTexture("notelekS.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();

                        person.SetBodyTextures(skin, flesh, bone, 1);

                        person.SetBruiseColor(169, 193, 125);
                        person.SetSecondBruiseColor(101, 255, 248);
                        person.SetThirdBruiseColor(48, 49, 135);
                        person.SetBloodColour(108, 0, 4);
                        person.SetRottenColour(147, 255, 251);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Ghost H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "The soul of one of your victims",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("GhostThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Ghost.png");
                        var flesh = ModAPI.LoadTexture("GhostFlesh.png");
                        var bone = ModAPI.LoadTexture("GhostSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "World War Soldier 1 H+",
                    NameToOrderByOverride = "HumanWW1",
                    DescriptionOverride = "*insert flashbacks*",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("WWSoldierThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("WWSoldier.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "World War Soldier 2 H+",
                    NameToOrderByOverride = "HumanWW2",
                    DescriptionOverride = "blu",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("WWSoldier2Thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("WWSoldier2.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Furfs Human H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "This was suggested and textures supplied by Youthful Comrade on the discord server",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("FurfsThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Furfs.png");
                        var flesh = ModAPI.LoadTexture("FurfsFlesh.png");
                        var bone = ModAPI.LoadTexture("FurfsSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Squire 1 H+",
                    NameToOrderByOverride = "HumanSquire1",
                    DescriptionOverride = "Sire, there seems to be giant wooden horse at the door",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("SquireThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Squire.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Squire 2 H+",
                    NameToOrderByOverride = "HumanSquire2",
                    DescriptionOverride = "Everyone quiet! They might be taking the horse bait!",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("Squire2Thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Squire2.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Dummy H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Crash Testing",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("DummyThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Dummy.png");
                        var flesh = ModAPI.LoadTexture("DummyFlesh.png");
                        var bone = ModAPI.LoadTexture("DummySkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBruiseColor(207, 117, 0);
                        person.SetSecondBruiseColor(247, 176, 77);
                        person.SetThirdBruiseColor(255, 149, 0);
                        person.SetBloodColour(173, 101, 0);
                        person.SetRottenColour(255, 162, 0);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Queen's Guard H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Why guard someone who is immortal?\n (Texture mostly by Professor Dark on Discord)",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("BritishGuardThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("BritishGuard.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

						var head = Instance.transform.Find("Head");
						var helm = new GameObject("hat");
						var headRenderer = head.GetComponent<SpriteRenderer>();
						helm.transform.SetParent(head);
						helm.transform.localPosition = new Vector3(0, 0.17f);
						helm.transform.localRotation = Quaternion.identity;
						helm.transform.localScale = Vector3.one;

						var helmSprite = helm.AddComponent<SpriteRenderer>();
						helmSprite.sprite = ModAPI.LoadSprite("BritishGuardHat.png");
						helmSprite.sortingLayerName = headRenderer.sortingLayerName;
						helmSprite.sortingOrder = headRenderer.sortingOrder + 1;
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Doctor H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "An apple a day keeps the tears at bay!",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("DoctorThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Doctor.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Gorse"),
                    NameOverride = "Android Gorse H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Not a human",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("AndroidGorseThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("AndroidGorseSkin.png");
                        var flesh = ModAPI.LoadTexture("AndroidGorseFlesh.png");
                        var bone = ModAPI.LoadTexture("AndroidGorseSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();

                        foreach (var body in person.Limbs)
                        {
                            body.IsAndroid = true;
                            body.transform.root.localScale *= 1.01f;
                        }
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Birthday Human H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Happy 1st Birthday for People Playground!\n (Hat and Kazooi by Professor Dark on Discord)",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("BirthdayThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Human.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

						var head = Instance.transform.Find("Head");
						var headRenderer = head.GetComponent<SpriteRenderer>();
						
						var partyhat = new GameObject("hat");
						partyhat.transform.SetParent(head);
						partyhat.transform.localPosition = new Vector3(0, 0.12f);
						partyhat.transform.localRotation = Quaternion.identity;
						partyhat.transform.localScale = Vector3.one;

						var partyhatsprite = partyhat.AddComponent<SpriteRenderer>();
						partyhatsprite.sprite = ModAPI.LoadSprite("BirthdayHat.png");
						partyhatsprite.sortingLayerName = headRenderer.sortingLayerName;
						partyhatsprite.sortingOrder = headRenderer.sortingOrder + 1;
						
						var partystreamer = new GameObject("hat");
						partystreamer.transform.SetParent(head);
						partystreamer.transform.localPosition = new Vector3(0.11f, 0f);
						partystreamer.transform.localRotation = Quaternion.identity;
						partystreamer.transform.localScale = Vector3.one;

						var partystreamersprite = partystreamer.AddComponent<SpriteRenderer>();
						partystreamersprite.sprite = ModAPI.LoadSprite("BirthdayKazoo.png");
						partystreamersprite.sortingLayerName = headRenderer.sortingLayerName;
						partystreamersprite.sortingOrder = headRenderer.sortingOrder + 1;

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Construction Worker H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Labour at its finest",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("ConstructionThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Construction.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

						var head = Instance.transform.Find("Head");
						var headRenderer = head.GetComponent<SpriteRenderer>();
						
						var hat = new GameObject("hat");
						hat.transform.SetParent(head);
						hat.transform.localPosition = new Vector3(2f/35f, 1f/35f);
						hat.transform.localRotation = Quaternion.identity;
						hat.transform.localScale = Vector3.one;

						var hatsprite = hat.AddComponent<SpriteRenderer>();
						hatsprite.sprite = ModAPI.LoadSprite("ConstructionHat.png");
						hatsprite.sortingLayerName = headRenderer.sortingLayerName;
						hatsprite.sortingOrder = headRenderer.sortingOrder + 1;
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "SWAT (Balaclava) H+",
                    NameToOrderByOverride = "HumanSWAT2",
                    DescriptionOverride = "Face Mask \n (This new texture was completly inspired by Adept's texture from the PPG discord)",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("SWATmaskThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("SWATmask.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Chef H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Oui Oui\n (Texture by Professor Dark on Discord because people make too many textures for me to make my own)",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("ChefThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Chef.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

						var head = Instance.transform.Find("Head");
						var headRenderer = head.GetComponent<SpriteRenderer>();
						
						var hat = new GameObject("hat");
						hat.transform.SetParent(head);
						hat.transform.localPosition = new Vector3(0f, 0.28f);
						hat.transform.localRotation = Quaternion.identity;
						hat.transform.localScale = Vector3.one;

						var hatsprite = hat.AddComponent<SpriteRenderer>();
						hatsprite.sprite = ModAPI.LoadSprite("ChefHat.png");
						hatsprite.sortingLayerName = headRenderer.sortingLayerName;
						hatsprite.sortingOrder = headRenderer.sortingOrder + 1;
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Self-Healing Skeleton H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Goes from skeleton to human when damaged - kinda",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("HealHumanThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("HumanSkeleton.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("Human.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Transparent Human H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Science!",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("TransparentThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Transparent.png");
                        var flesh = ModAPI.LoadTexture("TransparentFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Paranoid Human H+",
                    NameToOrderByOverride = "Human2",
                    DescriptionOverride = "Looks for the danger that isnt there",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("ParanoidThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Paranoid.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


                        var head = Instance.transform.GetChild(5);
                        var eye = new GameObject("eye");
                        var eyeOffset = new GameObject("eyeOffset");
                        eyeOffset.transform.SetParent(head);
                        var eyeOffsetTransform = eyeOffset.transform;

                        eye.transform.SetParent(eyeOffsetTransform);
                        eye.transform.localPosition = new Vector3(0f, 0f);
                        eye.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        eye.transform.localScale = new Vector3(1f, 1f);


                        eyeOffset.transform.localScale = new Vector3(1f, 1f);
                        eyeOffset.transform.localPosition = new Vector3(0.08f, 0.04f);
                        eyeOffset.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

                        var eyesprite = eye.AddComponent<SpriteRenderer>();
                        eyesprite.sprite = ModAPI.LoadSprite("HumanEye.png");
                        eyesprite.sortingLayerName = "Top";

                        var eyeBehaviour = eye.AddComponent<GorseEyeBehaviour>();

                        var headLimbBehaviour = head.GetComponent<LimbBehaviour>();

                        eyeBehaviour.Limb = headLimbBehaviour;
                        eyeBehaviour.Renderer = eyesprite;
                        eyeBehaviour.LargeRange = new Vector2(0.5f, 0.5f);
                        eyeBehaviour.SmallRange = new Vector2(0.2f, 0.2f);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Astronaut H+",
                    NameToOrderByOverride = "HumanWW3",
                    DescriptionOverride = "Always has been",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("AstronautThumb.png"),
                    AfterSpawn = (Instance) =>
					{ 
                        var skin = ModAPI.LoadTexture("Astronaut.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

						
						var uppack = new GameObject("uppack");
						var upbod = Instance.transform.Find("Body/UpperBody");
						var upbodRenderer = upbod.GetComponent<SpriteRenderer>();
							
						uppack.transform.SetParent(upbod);
						uppack.transform.localPosition = new Vector3(-6f/35f, 0f, 0f);
						uppack.transform.localRotation = Quaternion.identity;
						uppack.transform.localScale = Vector3.one;

						var uppacksprite = uppack.AddComponent<SpriteRenderer>();
						uppacksprite.sprite = ModAPI.LoadSprite("astropackup.png");
						uppacksprite.sortingLayerName = upbodRenderer.sortingLayerName;
						uppacksprite.sortingOrder = upbodRenderer.sortingOrder + 1;
						
						var midpack = new GameObject("midpack");
						var midbod = Instance.transform.Find("Body/MiddleBody");
						var midbodrenderer = midbod.GetComponent<SpriteRenderer>();
							
						midpack.transform.SetParent(midbod);
						midpack.transform.localPosition = new Vector3(-6f/35f, 0f, 0f);
						midpack.transform.localRotation = Quaternion.identity;
						midpack.transform.localScale = Vector3.one;

						var midpacksprite = midpack.AddComponent<SpriteRenderer>();
						midpacksprite.sprite = ModAPI.LoadSprite("astropackmid.png");
						midpacksprite.sortingLayerName = midbodrenderer.sortingLayerName;
						midpacksprite.sortingOrder = midbodrenderer.sortingOrder + 1;
						
						var lowpack = new GameObject("lowpack");
						var lowbod = Instance.transform.Find("Body/LowerBody");
						var lowbodrenderer = lowbod.GetComponent<SpriteRenderer>();
						
						lowpack.transform.SetParent(lowbod);
						lowpack.transform.localPosition = new Vector3(-6f/35f, 0f, 0f);
						lowpack.transform.localRotation = Quaternion.identity;
						lowpack.transform.localScale = Vector3.one;
						
						var lowpacksprite = lowpack.AddComponent<SpriteRenderer>();
						lowpacksprite.sprite = ModAPI.LoadSprite("astropacklow.png");
						lowpacksprite.sortingLayerName = lowbodrenderer.sortingLayerName;
						lowpacksprite.sortingOrder = lowbodrenderer.sortingOrder + 1;
						
						var head = Instance.transform.Find("Head");
						var helm = new GameObject("hat");
						var headRenderer = head.GetComponent<SpriteRenderer>();
						helm.transform.SetParent(head);
						helm.transform.localPosition = new Vector3(0f, 0f, 0f);
						helm.transform.localRotation = Quaternion.identity;
						helm.transform.localScale = Vector3.one;

						var helmSprite = helm.AddComponent<SpriteRenderer>();
						helmSprite.sprite = ModAPI.LoadSprite("astrohelm.png");
						helmSprite.sortingLayerName = headRenderer.sortingLayerName;
						helmSprite.sortingOrder = headRenderer.sortingOrder + 1;
					}
                }
            );
			ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Sky Bandit H+",
                    NameToOrderByOverride = "HumanWW3",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("SkyBanditThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("SkyBandit.png");
                        var flesh = ModAPI.LoadTexture("SkyBanditFlesh.png");
                        var bone = ModAPI.LoadTexture("SkyBanditSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
						
						var head = Instance.transform.Find("Head");
						var helm = new GameObject("hat");
						var headRenderer = head.GetComponent<SpriteRenderer>();
						helm.transform.SetParent(head);
						helm.transform.localPosition = new Vector3(-1f/35f, 0f, 0f);
						helm.transform.localRotation = Quaternion.identity;
						helm.transform.localScale = Vector3.one;

						var helmSprite = helm.AddComponent<SpriteRenderer>();
						helmSprite.sprite = ModAPI.LoadSprite("SkyBanditHat.png");
						helmSprite.sortingLayerName = headRenderer.sortingLayerName;
						helmSprite.sortingOrder = headRenderer.sortingOrder + 1;
                    }
                }
            );
			ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Female Human H+",
                    NameToOrderByOverride = "HumanWW3",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("FemaleThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Female.png");
                        var flesh = ModAPI.LoadTexture("FemaleFlesh.png");
                        var boner = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, boner);
						
						var chest = new GameObject("chest");
						var upbod = Instance.transform.Find("Body/UpperBody");
						var chestRenderer = upbod.GetComponent<SpriteRenderer>();
							
						chest.transform.SetParent(upbod);
						chest.transform.localPosition = new Vector3(1f/35f, 0f, 0f);
						chest.transform.localRotation = Quaternion.identity;
						chest.transform.localScale = Vector3.one;

						var chestsprite = chest.AddComponent<SpriteRenderer>();
						chestsprite.sprite = ModAPI.LoadSprite("FemaleChest.png");
						chestsprite.sortingLayerName = chestRenderer.sortingLayerName;
						chestsprite.sortingOrder = chestRenderer.sortingOrder + 1;
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Bandit Edit H+",
                    NameToOrderByOverride = "HumanWW3",
                    DescriptionOverride = "I made this a while ago. Who's 'I'? The person who readded unused content, obviously",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("banditedit/BanditThumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("banditedit/Bandit.png");
                        var flesh = ModAPI.LoadTexture("HumanFlesh.png");
                        var bone = ModAPI.LoadTexture("HumanSkeleton.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                    }
                }
            );
        }
    }
}
