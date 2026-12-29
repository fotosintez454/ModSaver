using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

namespace pack
{
        public class pack
    {

        public static void Main()
        {




            ModAPI.Register(
                new Modification()
                {
                        OriginalItem = ModAPI.FindSpawnable("Human"),
                        NameOverride = "Sergal",
                        NameToOrderByOverride = "Sergal",
                        DescriptionOverride = "Unique pointy fluffer. Named after a.. cheese?",
                        CategoryOverride = ModAPI.FindCategory("Entities"),
                        ThumbnailOverride = ModAPI.LoadSprite("sergalicon.png"),
                        AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("sergalskin.png");
                        var flesh = ModAPI.LoadTexture("ssergalflesh.png");
                        var bone = ModAPI.LoadTexture("sergalbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.02f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("sergalhead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("sergaltail.png");
                        cSpr1.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 1.01f;
                        }


                    }
                }
            );


            ModAPI.Register(
        new Modification()
        {
                        OriginalItem = ModAPI.FindSpawnable("Human"),
            NameOverride = "Fishe",
            NameToOrderByOverride = "Fishe",
            DescriptionOverride = "I have no idea how to sprite fish-people.. Sorry, fish-furries :C",
            CategoryOverride = ModAPI.FindCategory("Entities"),
            ThumbnailOverride = ModAPI.LoadSprite("fisheicon.png"),
            AfterSpawn = (Instance) =>
            {
                var skin = ModAPI.LoadTexture("fisheskin.png");
                var flesh = ModAPI.LoadTexture("sharkflesh.png");
                var bone = ModAPI.LoadTexture("sharkbone.png");
                var person = Instance.GetComponent<PersonBehaviour>();
                Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                var tail1 = Instance.transform.GetChild(5);
                var cObj1 = new GameObject("finne");
                cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                cObj1.transform.localScale = new Vector3(1f, 1f);
                var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                cSpr1.sprite = ModAPI.LoadSprite("fishefin.png");
                cSpr1.sortingLayerName = "Bottom";

                            person.SetBruiseColor(176, 45, 45);
                            person.SetSecondBruiseColor(224, 116, 92);
                            person.SetThirdBruiseColor(224, 156, 92);
                            person.SetRottenColour(202, 199, 104);
                            person.SetBloodColour(202, 87, 102);

                            foreach (var body in person.Limbs)
                {
                    body.transform.root.localScale *= 0.99f;
                }


            }
        }
);

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Bee",
                                NameToOrderByOverride = "Bee",
                                DescriptionOverride = "Just a bee. He doesn't really vomit honey.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("beeicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("beeskin.png");
                                    var flesh = ModAPI.LoadTexture("beeflesh.png");
                                    var bone = ModAPI.LoadTexture("beebone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("visor");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("beehead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("wings");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.34f, -0.1f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("beewing.png");
                                    cSpr1.sortingLayerName = "Top";

                                    var tail2 = Instance.transform.GetChild(5);
                                    var cObj2 = new GameObject("beetail");
                                    cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                                    cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj2.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                                    cSpr2.sprite = ModAPI.LoadSprite("beetail.png");
                                    cSpr2.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(61, 51, 34);
                                    person.SetSecondBruiseColor(220, 200, 119);
                                    person.SetThirdBruiseColor(255, 236, 159);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(220, 195, 90);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 0.99f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                new Modification()
                {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Wasp",
                    NameToOrderByOverride = "Wasp",
                    DescriptionOverride = "Get it away!! GET IT AWAY!!",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("waspicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("waspskin.png");
                        var flesh = ModAPI.LoadTexture("beeflesh.png");
                        var bone = ModAPI.LoadTexture("beebone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("wasphead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("wings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.34f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("waspwing.png");
                        cSpr1.sortingLayerName = "Top";

                        var tail2 = Instance.transform.GetChild(5);
                        var cObj2 = new GameObject("beetail");
                        cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj2.transform.localScale = new Vector3(1f, 1f);
                        var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                        cSpr2.sprite = ModAPI.LoadSprite("wasptail.png");
                        cSpr2.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(61, 51, 34);
                                    person.SetSecondBruiseColor(220, 200, 119);
                                    person.SetThirdBruiseColor(255, 236, 159);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(220, 195, 90);

                                    foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 1.01f;
                        }


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Ant",
                    NameToOrderByOverride = "Ant",
                    DescriptionOverride = "Itsy bitsy antsy.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("antyicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("antyskin.png");
                        var flesh = ModAPI.LoadTexture("beeflesh.png");
                        var bone = ModAPI.LoadTexture("beebone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("antyhead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail2 = Instance.transform.GetChild(5);
                        var cObj2 = new GameObject("beetail");
                        cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj2.transform.localScale = new Vector3(1f, 1f);
                        var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                        cSpr2.sprite = ModAPI.LoadSprite("antytail.png");
                        cSpr2.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(61, 51, 34);
                                    person.SetSecondBruiseColor(220, 200, 119);
                                    person.SetThirdBruiseColor(255, 236, 159);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(220, 195, 90);

                                    foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.97f;
                        }


                    }
                }
            );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Wolf, Dark",
                                NameToOrderByOverride = "Wolf, Dark",
                                DescriptionOverride = "Shameless recolor. I felt something was wrong when I made the grey wolf.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("darkwolficon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("darkwolfskin.png");
                                    var flesh = ModAPI.LoadTexture("sebbeflesh.png");
                                    var bone = ModAPI.LoadTexture("sebbebone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("visor");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("darkwolfhead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("ninetail");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("darkwolftail.png");
                                    cSpr1.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 1.02f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Cat, Siamese",
                                NameToOrderByOverride = "Cat, Siamese",
                                DescriptionOverride = "Fancy cat.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("siamesecattyicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("siamesecattyskin.png");
                                    var flesh = ModAPI.LoadTexture("cattyflesh.png");
                                    var bone = ModAPI.LoadTexture("cattybone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("visor");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("siamesecattyhead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("ninelivestail");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1.25f, 1.25f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("siamesecattytail.png");
                                    cSpr1.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 0.99f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Cat, White",
                                NameToOrderByOverride = "Cat, White",
                                DescriptionOverride = "White-colored cat.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("wcattyicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("wcattyskin.png");
                                    var flesh = ModAPI.LoadTexture("cattyflesh.png");
                                    var bone = ModAPI.LoadTexture("cattybone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("visor");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("wcattyhead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("ninelivestail");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1.25f, 1.25f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("wcattytail.png");
                                    cSpr1.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 0.99f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                new Modification()
                {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cat, Vinny",
                    NameToOrderByOverride = "Cat, Vinny",
                    DescriptionOverride = "Strange cat, inside his eyes is the void.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("vcattyicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("vcattyskin.png");
                        var flesh = ModAPI.LoadTexture("cattyflesh.png");
                        var bone = ModAPI.LoadTexture("cattybone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("vcattyhead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninelivestail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.25f, 1.25f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("vcattytail.png");
                        cSpr1.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.98f;
                        }


                    }
                }
            );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Cat, Serval",
                                NameToOrderByOverride = "Cat, Serval",
                                DescriptionOverride = "SMOZZZZZZZZZZZ",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("smozzicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("smozzskin.png");
                                    var flesh = ModAPI.LoadTexture("cattyflesh.png");
                                    var bone = ModAPI.LoadTexture("cattybone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("visor");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("smozzhead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("ninelivestail");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1.25f, 1.25f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("smozztail.png");
                                    cSpr1.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 0.99f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                new Modification()
                {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Cat, Caracal",
                    NameToOrderByOverride = "Cat, Caracal",
                    DescriptionOverride = "Just waking up in the morning, gotta thank God.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("floppaicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("floppaskin.png");
                        var flesh = ModAPI.LoadTexture("cattyflesh.png");
                        var bone = ModAPI.LoadTexture("cattybone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("floppahead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninelivestail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.25f, 1.25f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("floppatail.png");
                        cSpr1.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 1.01f;
                        }


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stick"),
                    NameOverride = "Moth Plush",
                    DescriptionOverride = "Now, show me on the moth plush where the assistant stabbed you.",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("plushmoth.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("plushmoth.png");
                        Instance.FixColliders();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stick"),
                    NameOverride = "Snake Plush",
                    DescriptionOverride = "Remember the glory of the man who unloaded 23 boxes of snakes into the escape shuttle.",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("plushsnake.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("plushsnake.png");
                        Instance.FixColliders();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stick"),
                    NameOverride = "Bee Plush",
                    DescriptionOverride = "Not the bees!!.",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("plushbee.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("plushbee.png");
                        Instance.FixColliders();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stick"),
                    NameOverride = "Lizard Plush",
                    DescriptionOverride = "Does he speak draconic?",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("plushlizard.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("plushlizard.png");
                        Instance.FixColliders();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stick"),
                    NameOverride = "Ralsei Plush",
                    DescriptionOverride = "The power of fluffy boys shines within you.",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("plushralsei.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("plushralsei.png");
                        Instance.FixColliders();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stick"),
                    NameOverride = "Honey Bun",
                    DescriptionOverride = "Bees, the only creature I'd drink vomit from.. That doesn't sound right.",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("honeybun.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("honeybun.png");
                        Instance.FixColliders();
                    }

                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Claws",
                    DescriptionOverride = "I prefer knives myself.",
                    CategoryOverride = ModAPI.FindCategory("Melee"),
                    ThumbnailOverride = ModAPI.LoadSprite("clawsthumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                         Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("claws.png");
                    }
                }
            );


            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Wolf, Grey",
                                NameToOrderByOverride = "Wolf, Grey",
                                DescriptionOverride = "Darker, wilder fluffer.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("greywolficon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("greywolfskin.png");
                                    var flesh = ModAPI.LoadTexture("sebbeflesh.png");
                                    var bone = ModAPI.LoadTexture("sebbebone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("visor");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("greywolfhead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("ninetail");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("greywolftail.png");
                                    cSpr1.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 1.01f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Bird, Red, Striped",
                                NameToOrderByOverride = "Bird, Red, Striped",
                                DescriptionOverride = "Winged feathery creature, but red and with stripes.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("rsbirdicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("rsbirdskin.png");
                                    var flesh = ModAPI.LoadTexture("birdflesh.png");
                                    var bone = ModAPI.LoadTexture("birdbone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("beak");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("rsbirdhead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("birdwings");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.2f, -0.3f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1.2f, 1.2f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("rsbirdwing.png");
                                    cSpr1.sortingLayerName = "Top";

                                    var tail2 = Instance.transform.GetChild(5);
                                    var cObj2 = new GameObject("birdtaile");
                                    cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                                    cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj2.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                                    cSpr2.sprite = ModAPI.LoadSprite("rsbirdtail.png");
                                    cSpr2.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 0.99f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Bird, Maya",
                                NameToOrderByOverride = "Bird, Maya",
                                DescriptionOverride = "Winged feathery creature, common to a certain place.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("mayaicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("mayaskin.png");
                                    var flesh = ModAPI.LoadTexture("birdflesh.png");
                                    var bone = ModAPI.LoadTexture("birdbone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("beak");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("mayahead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("birdwings");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.2f, -0.3f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1.2f, 1.2f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("mayawing.png");
                                    cSpr1.sortingLayerName = "Top";

                                    var tail2 = Instance.transform.GetChild(5);
                                    var cObj2 = new GameObject("birdtaile");
                                    cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                                    cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj2.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                                    cSpr2.sprite = ModAPI.LoadSprite("mayatail.png");
                                    cSpr2.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 0.99f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Bird, American Eagle",
                                NameToOrderByOverride = "Bird, American Eagle",
                                DescriptionOverride = "Winged feathery creature, the bird of the land of stars and stripes.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("eagleicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("eagleskin.png");
                                    var flesh = ModAPI.LoadTexture("birdflesh.png");
                                    var bone = ModAPI.LoadTexture("birdbone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("beak");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("eaglehead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("birdwings");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.2f, -0.3f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1.2f, 1.2f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("eaglewing.png");
                                    cSpr1.sortingLayerName = "Top";

                                    var tail2 = Instance.transform.GetChild(5);
                                    var cObj2 = new GameObject("birdtaile");
                                    cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                                    cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj2.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                                    cSpr2.sprite = ModAPI.LoadSprite("eagletail.png");
                                    cSpr2.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 1.02f;
                                    }


                                }
                            }
                        );


            ModAPI.Register(
                new Modification()
                {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Seagull",
                    NameToOrderByOverride = "Seagull",
                    DescriptionOverride = "STOP STEALING MY FOOD",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("gullicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("gullskin.png");
                        var flesh = ModAPI.LoadTexture("birdflesh.png");
                        var bone = ModAPI.LoadTexture("birdbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("beak");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("gullhead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("birdwings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.2f, -0.3f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.2f, 1.2f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("gullwing.png");
                        cSpr1.sortingLayerName = "Top";

                        var tail2 = Instance.transform.GetChild(5);
                        var cObj2 = new GameObject("birdtaile");
                        cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj2.transform.localScale = new Vector3(1f, 1f);
                        var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                        cSpr2.sprite = ModAPI.LoadSprite("gulltail.png");
                        cSpr2.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.99f;
                        }


                    }
                }
            );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Bird, Red",
                                NameToOrderByOverride = "Bird, Red",
                                DescriptionOverride = "Winged feathery creature, but red.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("rbirdicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("rbirdskin.png");
                                    var flesh = ModAPI.LoadTexture("birdflesh.png");
                                    var bone = ModAPI.LoadTexture("birdbone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("beak");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("rbirdhead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("birdwings");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.2f, -0.3f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1.2f, 1.2f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("rbirdwing.png");
                                    cSpr1.sortingLayerName = "Top";

                                    var tail2 = Instance.transform.GetChild(5);
                                    var cObj2 = new GameObject("birdtaile");
                                    cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                                    cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj2.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                                    cSpr2.sprite = ModAPI.LoadSprite("rbirdtail.png");
                                    cSpr2.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 0.99f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Bird, White",
                                NameToOrderByOverride = "Bird, White",
                                DescriptionOverride = "Winged feathery creature.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("wbirdicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("wbirdskin.png");
                                    var flesh = ModAPI.LoadTexture("birdflesh.png");
                                    var bone = ModAPI.LoadTexture("birdbone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("beak");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("wbirdhead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("birdwings");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.2f, -0.3f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1.2f, 1.2f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("wbirdwing.png");
                                    cSpr1.sortingLayerName = "Top";

                                    var tail2 = Instance.transform.GetChild(5);
                                    var cObj2 = new GameObject("birdtaile");
                                    cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                                    cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj2.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                                    cSpr2.sprite = ModAPI.LoadSprite("wbirdtail.png");
                                    cSpr2.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 0.99f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Shark, Red",
                                NameToOrderByOverride = "Shark, Red",
                                DescriptionOverride = "Red anthropomorphic shark. Give it a Neon Annihilator and a gas mask.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("redsharkicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("redsharkskin.png");
                                    var flesh = ModAPI.LoadTexture("sharkflesh.png");
                                    var bone = ModAPI.LoadTexture("sharkbone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("visor");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("redsharkhead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail1 = Instance.transform.GetChild(5);
                                    var cObj1 = new GameObject("finne");
                                    cObj1.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                                    cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                                    cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj1.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                                    cSpr1.sprite = ModAPI.LoadSprite("redsharkfin.png");
                                    cSpr1.sortingLayerName = "Bottom";

                                    var tail2 = Instance.transform.GetChild(5);
                                    var cObj2 = new GameObject("sharktaile");
                                    cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                                    cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj2.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                                    cSpr2.sprite = ModAPI.LoadSprite("redsharktail.png");
                                    cSpr2.sortingLayerName = "Top";

                                    person.SetBruiseColor(176, 45, 45);
                                    person.SetSecondBruiseColor(224, 116, 92);
                                    person.SetThirdBruiseColor(224, 156, 92);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 87, 102);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 1.01f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                            new Modification()
                            {
                                OriginalItem = ModAPI.FindSpawnable("Human"),
                                NameOverride = "Axolotl",
                                NameToOrderByOverride = "Axolotl",
                                DescriptionOverride = "Anthropomorphic sea-salamander.",
                                CategoryOverride = ModAPI.FindCategory("Entities"),
                                ThumbnailOverride = ModAPI.LoadSprite("axoicon.png"),
                                AfterSpawn = (Instance) =>
                                {
                                    var skin = ModAPI.LoadTexture("axoskin.png");
                                    var flesh = ModAPI.LoadTexture("axoflesh.png");
                                    var bone = ModAPI.LoadTexture("axobone.png");
                                    var person = Instance.GetComponent<PersonBehaviour>();
                                    Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                                    var head = Instance.transform.GetChild(5);
                                    var cObj = new GameObject("axovisor");
                                    cObj.transform.SetParent(head);
                                    cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                                    cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr = cObj.AddComponent<SpriteRenderer>();
                                    cSpr.sprite = ModAPI.LoadSprite("axohead.png");
                                    cSpr.sortingLayerName = "Top";

                                    var tail2 = Instance.transform.GetChild(5);
                                    var cObj2 = new GameObject("axotaile");
                                    cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                                    cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                                    cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                                    cObj2.transform.localScale = new Vector3(1f, 1f);
                                    var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                                    cSpr2.sprite = ModAPI.LoadSprite("axotail.png");
                                    cSpr2.sortingLayerName = "Bottom";

                                    person.SetBruiseColor(188, 162, 106);
                                    person.SetSecondBruiseColor(192, 77, 96);
                                    person.SetThirdBruiseColor(240, 140, 97);
                                    person.SetRottenColour(202, 199, 104);
                                    person.SetBloodColour(202, 187, 182);

                                    foreach (var body in person.Limbs)
                                    {
                                        body.transform.root.localScale *= 0.98f;
                                    }


                                }
                            }
                        );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"), 
                    NameOverride = "Wingymoth", 
                    NameToOrderByOverride = "Wingymoth",
                    DescriptionOverride = "A purple-winged mothy.", 
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("tiraicon.png"), 
                    AfterSpawn = (Instance) => 
                    {
                        var skin = ModAPI.LoadTexture("tiraskin.png");
                        var flesh = ModAPI.LoadTexture("tiraflesh.png");
                        var bone = ModAPI.LoadTexture("tirabone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
						
						var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("tirahead.png");
                        cSpr.sortingLayerName = "Top";

						var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("wings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("tirawing.png");
                        cSpr1.sortingLayerName = "Top";

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.99f;
                        }

                    }
                }
            );

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"), 
                    NameOverride = "Snowmoth", 
                    NameToOrderByOverride = "Snowmoth",
                    DescriptionOverride = "Just a smoth.", 
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("snowicon.png"), 
                    AfterSpawn = (Instance) => 
                    {
                        var skin = ModAPI.LoadTexture("snowskin.png");
                        var flesh = ModAPI.LoadTexture("snowflesh.png");
                        var bone = ModAPI.LoadTexture("snowbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
						
						var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("snowhead.png");
                        cSpr.sortingLayerName = "Top";

						var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("wings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("snowwing.png");
                        cSpr1.sortingLayerName = "Top";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 187, 182);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.99f;
                        }


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Mothman",
                    NameToOrderByOverride = "Mothman",
                    DescriptionOverride = "Famous dark cryptid..",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("cryptidicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("cryptidskin.png");
                        var flesh = ModAPI.LoadTexture("cryptidflesh.png");
                        var bone = ModAPI.LoadTexture("purobone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("cryptidhead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("wings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("cryptidwing.png");
                        cSpr1.sortingLayerName = "Top";

                        person.SetBruiseColor(34, 26, 37);
                        person.SetSecondBruiseColor(71, 16, 20);
                        person.SetThirdBruiseColor(64, 33, 35);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 187, 182);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 1.01f;
                        }


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"), 
                    NameOverride = "Moff", 
                    NameToOrderByOverride = "Moff",
                    DescriptionOverride = "Assistant moth, from Space Station 13.", 
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("mofficon.png"), 
                    AfterSpawn = (Instance) => 
                    {
                        var skin = ModAPI.LoadTexture("moffskin.png");
                        var flesh = ModAPI.LoadTexture("moffflesh.png");
                        var bone = ModAPI.LoadTexture("moffbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
						
						var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("moffhead.png");
                        cSpr.sortingLayerName = "Top";

						var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("wings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("moffwing.png");
                        cSpr1.sortingLayerName = "Top";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.99f;
                        }


                    }
                }
            );
		
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"), 
                    NameOverride = "Shark", 
                    NameToOrderByOverride = "Shark",
                    DescriptionOverride = "Anthropomorphic shark.", 
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("sharkicon.png"), 
                    AfterSpawn = (Instance) => 
                    {
                        var skin = ModAPI.LoadTexture("sharkskin.png");
                        var flesh = ModAPI.LoadTexture("sharkflesh.png");
                        var bone = ModAPI.LoadTexture("sharkbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
						
						var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("sharkhead.png");
                        cSpr.sortingLayerName = "Top";

						var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("finne");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("sharkfin.png");
                        cSpr1.sortingLayerName = "Bottom";

                        var tail2 = Instance.transform.GetChild(5);
                        var cObj2 = new GameObject("sharktaile");
                        cObj2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj2.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj2.transform.localScale = new Vector3(1f, 1f);
                        var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                        cSpr2.sprite = ModAPI.LoadSprite("sharktail.png");
                        cSpr2.sortingLayerName = "Top";

                        person.SetBruiseColor(103, 104, 153);
                        person.SetSecondBruiseColor(172, 100, 117);
                        person.SetThirdBruiseColor(108, 158, 192);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 1.01f;
                        }


                    }
                }
            );

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"), 
                    NameOverride = "Sebbe", 
                    NameToOrderByOverride = "Sebbe",
                    DescriptionOverride = "White fluffer.", 
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("sebbeicon.png"), 
                    AfterSpawn = (Instance) => 
                    {
                        var skin = ModAPI.LoadTexture("sebbeskin.png");
                        var flesh = ModAPI.LoadTexture("sebbeflesh.png");
                        var bone = ModAPI.LoadTexture("sebbebone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
						
						var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("sebbehead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("sebbetail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Latis",
                    NameToOrderByOverride = "Latis",
                    DescriptionOverride = "Interesting fluffer, with long socks.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("latisicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("latisskin.png");
                        var flesh = ModAPI.LoadTexture("sebbeflesh.png");
                        var bone = ModAPI.LoadTexture("sebbebone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.055f, 0.1125f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("latishead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("latistail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Forrest",
                    NameToOrderByOverride = "Forrest",
                    DescriptionOverride = "Chump's goat.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("forresticon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("forrestskin.png");
                        var flesh = ModAPI.LoadTexture("sebbeflesh.png");
                        var bone = ModAPI.LoadTexture("sebbebone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("forresthead.png");
                        cSpr.sortingLayerName = "Top";

                        var head2 = Instance.transform.GetChild(5);
                        var cObj2 = new GameObject("hair");
                        cObj2.transform.SetParent(head);
                        cObj2.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj2.transform.localScale = new Vector3(0.5f, 0.5f);
                        var cSpr2 = cObj2.AddComponent<SpriteRenderer>();
                        cSpr2.sprite = ModAPI.LoadSprite("forrestheadx2.png");
                        cSpr2.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.3f, 0.375f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.1f, 1.1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("forresttail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);


                    }
                }
            );

            ModAPI.Register(
    new Modification()
    {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Goat, White",
        NameToOrderByOverride = "Goat, White",
        DescriptionOverride = "Goat template.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("wgoaticon.png"),
        AfterSpawn = (Instance) =>
        {
            var skin = ModAPI.LoadTexture("wgoatskin.png");
            var flesh = ModAPI.LoadTexture("sebbeflesh.png");
            var bone = ModAPI.LoadTexture("sebbebone.png");
            var person = Instance.GetComponent<PersonBehaviour>();
            Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

            var head = Instance.transform.GetChild(5);
            var cObj = new GameObject("visor");
            cObj.transform.SetParent(head);
            cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
            cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            cObj.transform.localScale = new Vector3(1f, 1f);
            var cSpr = cObj.AddComponent<SpriteRenderer>();
            cSpr.sprite = ModAPI.LoadSprite("wgoathead.png");
            cSpr.sortingLayerName = "Top";

            var tail1 = Instance.transform.GetChild(5);
            var cObj1 = new GameObject("ninetail");
            cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
            cObj1.transform.localPosition = new Vector3(-0.3f, 0.375f);
            cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            cObj1.transform.localScale = new Vector3(1.1f, 1.1f);
            var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
            cSpr1.sprite = ModAPI.LoadSprite("wgoattail.png");
            cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);


                    }
    }
);

                        ModAPI.Register(
    new Modification()
    {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Goat, White, Horned",
        NameToOrderByOverride = "Goat, White, Horned",
        DescriptionOverride = "Goat template with horns.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("whgoaticon.png"),
        AfterSpawn = (Instance) =>
        {
            var skin = ModAPI.LoadTexture("wgoatskin.png");
            var flesh = ModAPI.LoadTexture("sebbeflesh.png");
            var bone = ModAPI.LoadTexture("sebbebone.png");
            var person = Instance.GetComponent<PersonBehaviour>();
            Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

            var head = Instance.transform.GetChild(5);
            var cObj = new GameObject("visor");
            cObj.transform.SetParent(head);
            cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
            cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            cObj.transform.localScale = new Vector3(1f, 1f);
            var cSpr = cObj.AddComponent<SpriteRenderer>();
            cSpr.sprite = ModAPI.LoadSprite("whgoathead.png");
            cSpr.sortingLayerName = "Top";

            var tail1 = Instance.transform.GetChild(5);
            var cObj1 = new GameObject("ninetail");
            cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
            cObj1.transform.localPosition = new Vector3(-0.3f, 0.375f);
            cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            cObj1.transform.localScale = new Vector3(1.1f, 1.1f);
            var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
            cSpr1.sprite = ModAPI.LoadSprite("wgoattail.png");
            cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);


                    }
    }
);

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Stev",
                    NameToOrderByOverride = "Stev",
                    DescriptionOverride = "Cyber blue fluffer.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("stevicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("stevskin.png");
                        var flesh = ModAPI.LoadTexture("stevflesh.png");
                        var bone = ModAPI.LoadTexture("stevbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("stevhead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.323f, 0.18f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.1f, 1.1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("stevtail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"), 
                    NameOverride = "Ringa", 
                    NameToOrderByOverride = "Ringa",
                    DescriptionOverride = "Big tailed person.", 
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("ringaicon.png"), 
                    AfterSpawn = (Instance) => 
                    {
                        var skin = ModAPI.LoadTexture("ringaskin.png");
                        var flesh = ModAPI.LoadTexture("ringaflesh.png");
                        var bone = ModAPI.LoadTexture("ringabone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
						
						var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("ringaears.png");
                        cSpr.sortingLayerName = "Top";

						var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("ringatail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 1.01f;
                        }


                    }
                }
            );

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"), 
                    NameOverride = "Puro", 
                    NameToOrderByOverride = "Puro",
                    DescriptionOverride = "Gooey fluffer.", 
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("puroicon.png"), 
                    AfterSpawn = (Instance) => 
                    {
                        var skin = ModAPI.LoadTexture("puroskin.png");
                        var flesh = ModAPI.LoadTexture("puroflesh.png");
                        var bone = ModAPI.LoadTexture("purobone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
						
						var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(Instance.transform.Find("Head"));
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("puromask.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.45f, 1.45f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("purotail.png");
                        cSpr1.sortingLayerName = "Bottom";

                            person.SetBruiseColor(45, 45, 70);
                        person.SetSecondBruiseColor(30, 30, 55);
                        person.SetThirdBruiseColor(35, 35, 65);
                        person.SetRottenColour(25, 25, 45);
                        person.SetBloodColour(25, 25, 45);

                        foreach (var body in person.Limbs)
                        {
                            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Wood");
                            body.BaseStrength *= 2f;
                            body.Health *= 5f;
                        }

                    }
                }
            );

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"), 
                    NameOverride = "Proto-moth", 
                    NameToOrderByOverride = "Proto-moth",
                    DescriptionOverride = "A robotic moth with a familiar screen face.", 
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("protomothicon.png"), 
                    AfterSpawn = (Instance) => 
                    {
                        var skin = ModAPI.LoadTexture("protomothskin.png");
                        var flesh = ModAPI.LoadTexture("protomothflesh.png");
                        var bone = ModAPI.LoadTexture("protomothbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
						
						var head = Instance.transform.Find("Head");
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("protomothhead.png");
                        cSpr.sortingLayerName = "Top";

						var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("wings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("protomothwing.png");
                        cSpr1.sortingLayerName = "Top";



                    }
                }
            );

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"), 
                    NameOverride = "Moth", 
                    NameToOrderByOverride = "Moth",
                    DescriptionOverride = "Just a moth.", 
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("mothyicon.png"), 
                    AfterSpawn = (Instance) => 
                    {
                        var skin = ModAPI.LoadTexture("mothyskin.png");
                        var flesh = ModAPI.LoadTexture("mothyflesh.png");
                        var bone = ModAPI.LoadTexture("mothybone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
						
						var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("mothyhead.png");
                        cSpr.sortingLayerName = "Top";

						var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("wings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("mothywing.png");
                        cSpr1.sortingLayerName = "Top";


                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.99f;
                        }


                    }
                }
            );

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "Latex Creature",
                    NameToOrderByOverride = "Latex Creature",
                    DescriptionOverride = "Creature without blood.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("latexicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("latexskin.png");
                        var flesh = ModAPI.LoadTexture("latexflesh.png");
                        var bone = ModAPI.LoadTexture("latexbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(Instance.transform.Find("Head"));
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("latexmask.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.45f, 1.45f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("latextail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(255, 255, 255);
                        person.SetSecondBruiseColor(200, 200, 200);
                        person.SetThirdBruiseColor(155, 155, 155);
                        person.SetRottenColour(25, 25, 45);
                        person.SetBloodColour(90, 90, 90);

                        foreach (var body in person.Limbs)
                        {
                            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Wood");
                            body.BaseStrength *= 2f;
                            body.Health *= 5f;
                        }

                    }
                }
            );

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Carne (Clothed)",
                    NameToOrderByOverride = "Carne (Clothed)",
                    DescriptionOverride = "Dark furry alien with fem clothes.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("ccarneicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("ccarneskin.png");
                        var flesh = ModAPI.LoadTexture("flesh.png");
                        var bone = ModAPI.LoadTexture("bone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(Instance.transform.Find("Head"));
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("carnehead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("carnetail.png");
                        cSpr1.sortingLayerName = "Bottom";


                        person.SetBruiseColor(68, 169, 153);
                        person.SetSecondBruiseColor(32, 82, 76);
                        person.SetThirdBruiseColor(32, 62, 81);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(136, 206, 176);

                    }
                }
            );

         ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Carne",
                    NameToOrderByOverride = "Carne",
                    DescriptionOverride = "Dark furry alien.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("carneicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("carneskin.png");
                        var flesh = ModAPI.LoadTexture("flesh.png");
                        var bone = ModAPI.LoadTexture("bone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(Instance.transform.Find("Head"));
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("carnehead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("carnetail.png");
                        cSpr1.sortingLayerName = "Bottom";


                        person.SetBruiseColor(68, 169, 153);
                        person.SetSecondBruiseColor(32, 82, 76);
                        person.SetThirdBruiseColor(32, 62, 81);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(136, 206, 176);

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Lumo / Con",
                    NameToOrderByOverride = "Lumo / Con",
                    DescriptionOverride = "The creator of the moth mods. Pair with cathode grenades for a fun experience.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("conicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("conskin.png");
                        var flesh = ModAPI.LoadTexture("conflesh.png");
                        var bone = ModAPI.LoadTexture("conbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("conhead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("wings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("conwing.png");
                        cSpr1.sortingLayerName = "Top";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.99f;
                        }


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Android"),
                    NameOverride = "Doctor K",
                    NameToOrderByOverride = "Doctor K",
                    DescriptionOverride = "He's wearing timbs!!",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("kicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("kskin.png");
                        var flesh = ModAPI.LoadTexture("kflesh.png");
                        var bone = ModAPI.LoadTexture("kbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(Instance.transform.Find("Head"));
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("kmask.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.45f, 1.45f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("ktail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(255, 255, 255);
                        person.SetSecondBruiseColor(200, 200, 200);
                        person.SetThirdBruiseColor(155, 155, 155);
                        person.SetRottenColour(25, 25, 45);
                        person.SetBloodColour(90, 90, 90);

                        foreach (var body in person.Limbs)
                        {
                            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Wood");
                            body.BaseStrength *= 2f;
                            body.Health *= 5f;
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Doge",
                    NameToOrderByOverride = "Doge",
                    DescriptionOverride = "Back in 2013, you could barely understand this guy..",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("dogeicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("dogeskin.png");
                        var flesh = ModAPI.LoadTexture("dogeflesh.png");
                        var bone = ModAPI.LoadTexture("dogebone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("dogehead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("dogetail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Dog, Beagle",
                    NameToOrderByOverride = "Dog, Beagle",
                    DescriptionOverride = "Dog's got droopy ears.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("droopicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("droopskin.png");
                        var flesh = ModAPI.LoadTexture("dogeflesh.png");
                        var bone = ModAPI.LoadTexture("dogebone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("droophead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("drooptail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Fluffmoth",
                    NameToOrderByOverride = "Fluffmoth",
                    DescriptionOverride = "A fluffy friend.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("flufficon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("fluffskin.png");
                        var flesh = ModAPI.LoadTexture("fluffflesh.png");
                        var bone = ModAPI.LoadTexture("fluffbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("fluffhead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("wings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("fluffwing.png");
                        cSpr1.sortingLayerName = "Top";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.99f;
                        }

                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Fox",
                    NameToOrderByOverride = "Fox",
                    DescriptionOverride = "Orange forest/snow fluffer.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("foxicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("foxskin.png");
                        var flesh = ModAPI.LoadTexture("foxflesh.png");
                        var bone = ModAPI.LoadTexture("foxbone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("foxhead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("foxtail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.99f;
                        }


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Taromoth",
                    NameToOrderByOverride = "Taromoth",
                    DescriptionOverride = "Just iggy moth.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("taroicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("taroskin.png");
                        var flesh = ModAPI.LoadTexture("taroflesh.png");
                        var bone = ModAPI.LoadTexture("tarobone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1f, 1f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("tarohead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("wings");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        cObj1.transform.localPosition = new Vector3(-0.30f, -0.1f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1f, 1f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("tarowing.png");
                        cSpr1.sortingLayerName = "Top";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);

                        foreach (var body in person.Limbs)
                        {
                            body.transform.root.localScale *= 0.99f;
                        }


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "JoDoge",
                    NameToOrderByOverride = "JoDoge",
                    DescriptionOverride = "Yare Yare, Doge.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("jodogeicon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("jodogeskin.png");
                        var flesh = ModAPI.LoadTexture("jodogeflesh.png");
                        var bone = ModAPI.LoadTexture("jodogebone.png");
                        var person = Instance.GetComponent<PersonBehaviour>();
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var head = Instance.transform.GetChild(5);
                        var cObj = new GameObject("visor");
                        cObj.transform.SetParent(head);
                        cObj.transform.localPosition = new Vector3(0.06f, 0.112f);
                        cObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj.transform.localScale = new Vector3(1.001f, 1.001f);
                        var cSpr = cObj.AddComponent<SpriteRenderer>();
                        cSpr.sprite = ModAPI.LoadSprite("jodogehead.png");
                        cSpr.sortingLayerName = "Top";

                        var tail1 = Instance.transform.GetChild(5);
                        var cObj1 = new GameObject("ninetail");
                        cObj1.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        cObj1.transform.localPosition = new Vector3(-0.26f, 0.5f);
                        cObj1.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                        cObj1.transform.localScale = new Vector3(1.5f, 1.5f);
                        var cSpr1 = cObj1.AddComponent<SpriteRenderer>();
                        cSpr1.sprite = ModAPI.LoadSprite("jodogetail.png");
                        cSpr1.sortingLayerName = "Bottom";

                        person.SetBruiseColor(188, 162, 106);
                        person.SetSecondBruiseColor(192, 77, 96);
                        person.SetThirdBruiseColor(240, 140, 97);
                        person.SetRottenColour(202, 199, 104);
                        person.SetBloodColour(202, 87, 102);


                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Plastic Barrel"),
                    NameOverride = "Stasis Tube",
                    DescriptionOverride = "Plot armor for furries.",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("cryotubethumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("cryotube.png");
                        Instance.FixColliders();
                    }
                }
            );


        }
     }
    }
