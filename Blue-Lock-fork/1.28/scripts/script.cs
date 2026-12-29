using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Lol;

namespace Mod
{
    public class Mod
    {
		public static GameObject FirePrefab = ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("fire").transform.gameObject;
        public static Texture2D puzzlehairTexture = ModAPI.LoadTexture("sprites/isage/hairpuzzle.png");
        public static AudioClip awake = ModAPI.LoadSound("sounds/isagiawake.wav");
        public static AudioClip Switch = ModAPI.LoadSound("sounds/switch.wav");
        public static AudioClip monster = ModAPI.LoadSound("sounds/monster.wav");
        public static AudioClip shidou = ModAPI.LoadSound("sounds/shidou.wav");
		public static AudioClip dash = ModAPI.LoadSound("sounds/dash.wav");
        public static AudioClip sae = ModAPI.LoadSound("sounds/sae.wav");
        public static AudioClip aiku = ModAPI.LoadSound("sounds/aiku.wav");
        public static AudioClip flow = ModAPI.LoadSound("sounds/nagi.wav");
        public static AudioClip crush = ModAPI.LoadSound("sounds/crush.wav");
        public static AudioClip king = ModAPI.LoadSound("sounds/barou.wav");
        public static AudioClip copy = ModAPI.LoadSound("sounds/reo.wav");
        public static AudioClip sped = ModAPI.LoadSound("sounds/sped.wav");
		public static AudioClip turn = ModAPI.LoadSound("sounds/turn.wav");
        public static AudioClip Deflating = ModAPI.LoadSound("sounds/Deflating.wav");
        public static AudioClip Popping = ModAPI.LoadSound("sounds/Popping.wav");    
        public static AudioClip FootballHard_1 = ModAPI.LoadSound("sounds/FootballHard_1.wav");        

        public static float powermultiplier = 100f;
        public static float limits = 20f;
        public static bool ex = false;
        public static Sprite Chidori_1 = ModAPI.LoadSprite("sprites/sae/aura.png");
        public static Sprite defence = ModAPI.LoadSprite("effect/aikudefence.png");

        public static void Main() {
            CategoryBuilder.Create("BL", "IDK", ModAPI.LoadSprite("thumb/thumb.png"));


			
    ModAPI.Register(new Modification() {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "<color=#FF0008>[KING] <color=white> Barou Shouei",
                DescriptionOverride = "<color=#FF0008>KING",
                CategoryOverride = ModAPI.FindCategory("BL"),
                ThumbnailOverride = ModAPI.LoadSprite("thumb/barouicon.png"),
                AfterSpawn = (Instance) => {
                    var skin = ModAPI.LoadTexture("sprites/barou/barou.png");
                    var skin1 = ModAPI.LoadTexture("sprites/barou/barou1.png");
                    var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
                    var bone = ModAPI.LoadTexture("sprites/bone layer.png");
                    var hairSprite = ModAPI.LoadSprite("sprites/barou/barouhair.png");
                    var head = Instance.transform.Find("Head");

                    if (head != null) {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        if (person != null) {
                            person.SetBodyTextures(skin, flesh, bone, 1);
							
							

                            var hairObject = new GameObject("Hair");
                            hairObject.transform.SetParent(head);
                            hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                            hairObject.transform.localScale = Vector3.one;

                            var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                            hairRenderer.sprite = hairSprite;
                            hairRenderer.sortingLayerName = "Foreground";
                            hairRenderer.sortingOrder += 1;

                            foreach (var body in person.Limbs) {
                                body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                                body.Health = 2500000f;
                                body.InitialHealth = 2500000f;
                                body.BreakingThreshold = 9999f;
                                body.RegenerationSpeed = 9999f;
                            }

                            head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#FF0008>Skin Menu", "<color=#FF0008>Skin Menu", () => {
                                DialogBoxManager.Dialog("<color=#FF0008>Skin Menu",
                                    new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                                        person.SetBodyTextures(skin, flesh, bone, 1);
                                        hairRenderer.sprite = hairSprite;
                                        foreach (var limb in person.Limbs) {
                                            var bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("bolts").gameObject);
                                            if (bolt != null) {
                                                bolt.transform.SetParent(limb.transform);
                                                bolt.transform.localPosition = Vector2.zero;
                                                bolt.transform.localScale = new Vector3(0.6f, 0.6f, 0.3f);
                                                
                                                var renderer = bolt.GetComponent<Renderer>();
                                                if (renderer != null && renderer.material != null) {
                                                    Color color = renderer.material.color;
                                                    renderer.material.color = new Color(color.r, color.g, color.b, 0.2f);
                                                }

                                                var particleSystem = bolt.GetComponent<ParticleSystem>();
                                                if (particleSystem != null) {
                                                    var main = particleSystem.main;
                                                    main.startColor = new Color(1f, 0f, 0f, 0.2f);                                     
                                                    particleSystem.Stop();        
                                                }
                                            }
                                        }
                                    }) }),
                                    new DialogButton("<color=#FF0008>KING FLOW", true, new UnityAction[1] { (UnityAction)(() => {
                                        AudioSource talk = new GameObject().AddComponent<AudioSource>();
                                        talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                                        GameObject.FindObjectOfType<Global>().AddAudioSource(talk, false);
                                        talk.minDistance = 1;
                                        talk.maxDistance = 50;
                                        talk.volume = 1;
                                        talk.clip = king;
                                        talk.Play();

                                        person.SetBodyTextures(skin1, flesh, bone, 1);
                                        foreach (var limb in person.Limbs) {
                                            var bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("bolts").gameObject);
                                            if (bolt != null) {
                                                bolt.transform.SetParent(limb.transform);
                                                bolt.transform.localPosition = Vector2.zero;
                                                bolt.transform.localScale = new Vector3(0.6f, 0.6f, 0.3f);
                                                
                                            

                                                var particleSystem = bolt.GetComponent<ParticleSystem>();
                                                if (particleSystem != null) {
                                                    var main = particleSystem.main;
                                                    main.startColor = new Color(1f, 0f, 0f, 0.2f);
                                                    particleSystem.Play();
                                    }
                                }
                            }
                        }) })
                    );
                }));
            }
        }
    }
});
ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#2EFF23>[NINJA] <color=white> Eita Otoya",
    DescriptionOverride = "<color=white>Ninja Gamer. Ball Stealer",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/otoyaicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/otoya/otoya.png");   
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/otoya/otoyahair.png");
        var head = Instance.transform.Find("Head");
		var middle = Instance.transform.Find("Body").Find("LowerBody");

        if (head != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone, 1);

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;

                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f;
                    body.InitialHealth = 2500000f;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;
                }
				foreach (var limb in person.Limbs) {
    GameObject Fire = UnityEngine.Object.Instantiate(Mod.FirePrefab, middle );
    var particle = Fire.GetComponent<ParticleSystem>();

    Fire.transform.localScale = new Vector3(1.5f, 4f, 0.2f);

    ParticleSystem.MainModule main_light = Fire.transform.Find("SpriteLightFlash").gameObject.GetComponent<ParticleSystem>().main;
    main_light.startColor = new Color(0f, 1f, 0f, 0.01f);

    Fire.transform.localPosition = new Vector3(0f, -.15f, 0f);
    particle.Stop();
}

               
                  

                head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#2EFF23>Skin Menu", "<color=#2EFF23>Skin Menu", () => {
                    DialogBoxManager.Dialog("<color=#2EFF23> Skin Menu",
                        new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                            person.SetBodyTextures(skin, flesh, bone, 1);
                            hairRenderer.sprite = hairSprite;
                            foreach (var limb in person.Limbs) {
                                var particleSystem = limb.GetComponentInChildren<ParticleSystem>();
                                if (particleSystem != null) {
                                    particleSystem.Stop();
                                }
                            }
                        }) }),
                        new DialogButton("<color=#2EFF23> Ninja", true, new UnityAction[1] { (UnityAction)(() => {
                            person.SetBodyTextures(skin, flesh, bone, 1);
                            foreach (var limb in person.Limbs) {
                                var particleSystem = limb.GetComponentInChildren<ParticleSystem>();
                                if (particleSystem != null) {
                                    var main = particleSystem.main;
                                    main.startColor = new Color(0f, 1f, 0f, 0.2f);
                                    particleSystem.Play();
                                }
                            }
                        }) })
                    );
                }));
            }
        }
    }
});

ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#FF5400>[STREET-DRIBBLER]<color=white> Yukimiya Kenyu</color>",
    DescriptionOverride = "<color=white>A BACHIRA ENEMY?</color>",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/yukimiyaicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/yukimiya/yuki.png");       
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/yukimiya/hair.png");
        var head = Instance.transform.Find("Head");

        if (head != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone, 1);

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;

                ParticleSystem particleSystem = null;

                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f;
                    body.InitialHealth = 2500000f;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;

                    var bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("fire").gameObject);
                    if (bolt != null) {
                        bolt.transform.SetParent(head);
                        bolt.transform.localPosition = Vector2.zero;
                        bolt.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

                        var renderer = bolt.GetComponent<Renderer>();
                        if (renderer != null && renderer.material != null) {
                            Color color = renderer.material.color;
                            renderer.material.color = new Color(color.r, color.g, color.b, 0.2f);
                        }

                        particleSystem = bolt.GetComponent<ParticleSystem>();
                        if (particleSystem != null) {
                            var main = particleSystem.main;
                            main.startColor = new Color(1f, 0f, 0f, 0.2f);
                            particleSystem.Stop();
                        }
                    }
                }

                var physicalBehaviour = head.gameObject.GetComponent<PhysicalBehaviour>();
                if (physicalBehaviour != null) {
                    physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#FF5400>Skin Menu</color>", "<color=#FF5400>Skin Menu</color>", () => {
                        DialogBoxManager.Dialog("<color=#FF5400>Skin Menu</color>",
                            new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                                person.SetBodyTextures(skin, flesh, bone, 1);
                                if (hairRenderer != null) {
                                    hairRenderer.sprite = hairSprite;
                                }
                                if (particleSystem != null) {
                                    particleSystem.Stop();
                                }
                            }) }),
                            new DialogButton("<color=#FF5400>Street Dribbler</color>", true, new UnityAction[1] { (UnityAction)(() => {
                                AudioSource talk = new GameObject().AddComponent<AudioSource>();
                                talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                                GameObject.FindObjectOfType<Global>().AddAudioSource(talk, false);
                                talk.minDistance = 1;
                                talk.maxDistance = 50;
                                talk.volume = 1;
                                talk.clip = king;
                                talk.Play();
                                
                                if (particleSystem != null) {
                                    particleSystem.Play();
                                }

                                person.SetBodyTextures(skin, flesh, bone, 1);
                            }) })
                        );
                    }));
                }
            }
        }
    }
});
                            

        
ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#FF004C>[PINK PANTHER]<color=white> Chigiri Henma",
    DescriptionOverride = "<color=white>Like Loki",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/chigiriicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/chigiri/chigiri.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/chigiri/chigirihair.png");

        var head = Instance.transform.Find("Head");
        if (head == null) {
            return;
        }

        var person = Instance.GetComponent<PersonBehaviour>();
        if (person == null) {
            return;
        }

        person.SetBodyTextures(skin, flesh, bone, 1);

        var physicalBehaviour = head.gameObject.GetComponent<PhysicalBehaviour>();
        if (physicalBehaviour != null) {
       bool isDashEnabled = false;

physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("ToggleDash", "Toggle Dash (Press H)", "Toggle Dash", new UnityAction[1]
{
    (UnityAction) (() => {
        if (!isDashEnabled)
        {
            var teleportation = head.gameObject.AddComponent<Teleportation>();
            teleportation.person = Instance.transform; 
            teleportation.Blow = true;
            isDashEnabled = true;
			AudioSource talk = new GameObject().AddComponent<AudioSource>();
                    talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                    GameObject.FindObjectOfType<Global>().AddAudioSource(talk, false);
                    talk.minDistance = 1;
                    talk.maxDistance = 50;
                    talk.volume = 1;
                    AudioClip spawnClip = dash; 
                    talk.clip = spawnClip;
                    talk.Play();
        }
        else
        {
            var teleportation = head.gameObject.GetComponent<Teleportation>();
            if (teleportation != null)
            {
                teleportation.Blow = false;
                UnityEngine.Object.Destroy(teleportation);
            }
            isDashEnabled = false;
        }
    })
}));

        var hairObject = new GameObject("Hair");
        hairObject.transform.SetParent(head);
        hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
        hairObject.transform.rotation = Quaternion.identity;
        hairObject.transform.localScale = Vector3.one;

        var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
        hairRenderer.sprite = hairSprite;
        hairRenderer.sortingLayerName = "Foreground";
        hairRenderer.sortingOrder += 1;

        foreach (var body in person.Limbs) {
            body.SkinMaterialHandler.intensityMultiplier = 0.75f;
            body.Health = 2500000f * Mod.powermultiplier;
            body.InitialHealth = 2500000f * Mod.powermultiplier;
            body.BreakingThreshold = 9999f;
            body.RegenerationSpeed = 9999f;
        }

        physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#FF004C>Skin Menu", "<color=#FF004C>Skin Menu", () => {
            DialogBoxManager.Dialog("<color=#FF004C>Skin Menu",
                new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                    person.SetBodyTextures(skin, flesh, bone, 1);
                    hairRenderer.sprite = hairSprite;

                    foreach (var limb in person.Limbs) {
                        var trail = limb.gameObject.GetComponent<TrailRenderer>();
                        if (trail != null) {
                            trail.enabled = false;
                        }
                    }
                }) }),
                new DialogButton("<color=#FF004C>Speedster", true, new UnityAction[1] { (UnityAction)(() => {
                    AudioSource talk = new GameObject().AddComponent<AudioSource>();
                    talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                    GameObject.FindObjectOfType<Global>().AddAudioSource(talk, false);
                    talk.minDistance = 1;
                    talk.maxDistance = 50;
                    talk.volume = 1;
                    AudioClip spawnClip = sped; 
                    talk.clip = spawnClip;
                    talk.Play();

                    person.SetBodyTextures(skin, flesh, bone, 1);

                    foreach (var limb in person.Limbs) {
                        var trail = limb.gameObject.AddComponent<TrailRenderer>();
                        trail.emitting = true;
                        trail.startColor = Color.red; 
                        trail.endColor = new Color(0, 0, 0, 0);
                        trail.startWidth = 0.2f;
                        trail.endWidth = 0.1f;
                        trail.time = 0.3f;
                        trail.sortingLayerName = "Background";
                        trail.sortingOrder = -1000;
                        trail.material = ModAPI.FindMaterial("VeryBright");
                    }
                }) })
            );
        }));
		}
    }
});
                
               
ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#00FF21>[DEFENDER]<color=white> Aiku</color>",
    DescriptionOverride = "<color=white>I won't let you get the ball.</color>",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/aikuicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/aiku/aiku.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/aiku/aikuhair.png");             
        var crushSprite = ModAPI.LoadSprite("sprites/aiku/xd.png");
		var middle = Instance.transform.Find("Body").Find("LowerBody");
		var defence = ModAPI.LoadSprite("effect/aikudefence.png");

        var head = Instance.transform.Find("Head");
        GameObject crushObject = null;
        GameObject defenceObject = null;

        if (head != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone, 1);
                
                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f * Mod.powermultiplier;
                    body.InitialHealth = 2500000f * Mod.powermultiplier;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;
                }
				
                var physicalBehaviour = head.gameObject.GetComponent<PhysicalBehaviour>();
                physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("ToggleD", "Toggle Defence (WIP)", "ToggleD", new UnityAction[1] {
                    (UnityAction) (() => {
                        if (defenceObject == null) {
                            defenceObject = new GameObject("Defence");
                            defenceObject.transform.SetParent(middle);
                            defenceObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                            defenceObject.transform.localScale = new Vector3(1f, 0.1f, 1f);
                            defenceObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

                            var defenceSpriteRenderer = defenceObject.AddComponent<SpriteRenderer>();
                            defenceSpriteRenderer.sprite = ModAPI.LoadSprite("effect/aikudefence.png");
                            defenceSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                            defenceSpriteRenderer.color = new Color(1, 1, 1, 0.4f);
                            defenceSpriteRenderer.sortingLayerName = "Top";

                            var bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("bolts").gameObject);
                            if (bolt != null) {
                                bolt.transform.SetParent(defenceObject.transform);
                                bolt.transform.localPosition = Vector2.zero;
                                bolt.transform.localScale = new Vector3(0.6f, 0.6f, 0.3f);
                                var particleSystem = bolt.GetComponent<ParticleSystem>();
                                if (particleSystem != null) {
                                    var main = particleSystem.main;
                                    main.startColor = new Color(1f, 0f, 0f, 0.2f);
                                    particleSystem.Play();
                                }
                            }
                        } else {
                            GameObject.Destroy(defenceObject);
                            defenceObject = null;
                        }
                    })
                }));

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.rotation = Quaternion.identity;
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;
				
				crushObject = new GameObject("Crush");
                            crushObject.transform.SetParent(head);
                            crushObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                            crushObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                            crushObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

                            var crushSpriteRenderer = crushObject.AddComponent<SpriteRenderer>();
                            crushSpriteRenderer.sprite = null;
                            crushSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                            crushSpriteRenderer.color = new Color(1, 1, 1, 1f);
                            crushSpriteRenderer.sortingLayerName = "Bubbles";

                head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#00FF21>Skin Menu</color>", "<color=#00FF21>Skin Menu</color>", () => {
                    DialogBoxManager.Dialog("<color=#00FF21>Skin Menu</color>",
                        new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                            person.SetBodyTextures(skin, flesh, bone, 1);
                            hairRenderer.sprite = hairSprite;
							crushSpriteRenderer.sprite = null;

                            if (crushObject != null) {
                                GameObject.Destroy(crushObject);
                                crushObject = null;
                            }
                        }) }),
                        new DialogButton("<color=#00FF21>Absolute Defence</color>", true, new UnityAction[1] { (UnityAction)(() => {
                            hairRenderer.sprite = hairSprite;
							crushSpriteRenderer.sprite = crushSprite;
                            AudioSource talk = new GameObject().AddComponent<AudioSource>();
                            talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                            talk.minDistance = 1;
                            talk.maxDistance = 50;
                            talk.volume = 1;
                            AudioClip spawnClip = aiku;
                            talk.clip = spawnClip;
                            talk.Play();

                            person.SetBodyTextures(skin, flesh, bone, 1);
                            
                            

                            
																		   }) })
                            );
                        }));
                    }
                }}
            });
			ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#FFD400>[GK] <color=white> Gagamaru Gin</color>",
    DescriptionOverride = "<color=white>Wild, forest... GK? </color>",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/gagamaruicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/gagamaru/gagamaru.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/gagamaru/gagamaruhair.png");             
        var crushSprite = ModAPI.LoadSprite("sprites/gagamaru/xd.png");
        var head = Instance.transform.Find("Head");

        if (head != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone, 1);

                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f * Mod.powermultiplier;
                    body.InitialHealth = 2500000f * Mod.powermultiplier;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;
                }

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0f, 0f);
                hairObject.transform.rotation = Quaternion.identity;
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;

                var crushObject = new GameObject("Crush");
                crushObject.transform.SetParent(head);
                crushObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                crushObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                crushObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

                var crushSpriteRenderer = crushObject.AddComponent<SpriteRenderer>();
                crushSpriteRenderer.sprite = null;
                crushSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                crushSpriteRenderer.color = new Color(1, 1, 1, 1f);
                crushSpriteRenderer.sortingLayerName = "Bubbles";

                var trail = crushObject.AddComponent<TrailRenderer>();
                trail.emitting = false;
                trail.startColor = new Color(1.0f, 1.0f, 1.0f, 1.0f);
                trail.endColor = new Color(1.0f, 1.0f, 1.0f, 0.0f);
                trail.startWidth = 0.01f;
                trail.endWidth = 0.01f;
                trail.time = 0.3f;
                trail.sortingLayerName = "Bottom";
                trail.sortingOrder = -1000;
                trail.material = ModAPI.FindMaterial("VeryBright");

                head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#FFD400>Skin Menu</color>", "<color=#FFD400>Skin Menu</color>", () => {
                    DialogBoxManager.Dialog("<color=#FFD400>Skin Menu</color>",
                        new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                            person.SetBodyTextures(skin, flesh, bone, 1);
                            hairRenderer.sprite = hairSprite;
                            crushSpriteRenderer.sprite = null;
                            trail.emitting = false;
                        }) }),
                        new DialogButton("<color=FFD400>Wild Reflex</color>", true, new UnityAction[1] { (UnityAction)(() => {
                            hairRenderer.sprite = hairSprite;
                            crushSpriteRenderer.sprite = crushSprite;
                            trail.emitting = true;
                            
                            person.SetBodyTextures(skin, flesh, bone, 1);
                        }) })
                    );
                }));
            }
        }
    }
});

	ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#2B5556>[CRUSH] <color=white> Itoshi Rin",
    DescriptionOverride = "<color=white>I'l crush you, I kill you!",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/rinicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/rin/rin.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/rin/rinhair.png");
        var skin2 = ModAPI.LoadTexture("sprites/rin/rin1.png");
        var crushSprite = ModAPI.LoadSprite("sprites/rin/crush.png");
        var upperBody = Instance.transform.Find("Body/UpperBody");
        var head = Instance.transform.Find("Head");

        if (head == null) return;

        var person = Instance.GetComponent<PersonBehaviour>();
        if (person == null) return;

        person.SetBodyTextures(skin, flesh, bone, 1);

        var dodgeComponent = upperBody.gameObject.GetOrAddComponent<dodge>();
        dodgeComponent.Blow = true;

        if (dodgeComponent.Blow) {
            AudioSource talk = new GameObject().AddComponent<AudioSource>();
            talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            talk.minDistance = 1;
            talk.maxDistance = 50;
            talk.volume = 1;
            talk.clip = turn;
            talk.Play();
        }

        foreach (var body in person.Limbs) {
            body.SkinMaterialHandler.intensityMultiplier = 0.75f;
            body.Health = 2500000f * Mod.powermultiplier;
            body.InitialHealth = 2500000f * Mod.powermultiplier;
            body.BreakingThreshold = 9999f;
            body.RegenerationSpeed = 9999f;
        }
                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.rotation = Quaternion.identity;
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1; 
									
        var crushObject = new GameObject("Crush");
        crushObject.transform.SetParent(head);
        crushObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
        crushObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        
        var crushSpriteRenderer = crushObject.AddComponent<SpriteRenderer>();
        crushSpriteRenderer.sprite = null;
        crushSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
        crushSpriteRenderer.color = new Color(1, 1, 1, 1f);
        crushSpriteRenderer.sortingLayerName = "Foreground";
        crushSpriteRenderer.sortingOrder = 1;
		
        var trail = crushObject.gameObject.AddComponent<TrailRenderer>();
        trail.emitting = false;
        trail.startColor = new Color(0.0f, 0.5f, 0.5f);
        trail.endColor = new Color(0, 0, 0, 0);
        trail.startWidth = 0.01f;
        trail.endWidth = 0.01f;
        trail.time = 0.3f;
        trail.sortingLayerName = "Bottom";
        trail.sortingOrder = -1000;
        trail.material = ModAPI.FindMaterial("VeryBright");

        head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#2B5556>Skin Menu</color>", "<color=#2B5556>Skin Menu</color>", () => {
            DialogBoxManager.Dialog("<color=#2B5556>Skin Menu</color>",
                new DialogButton("Usually", true, new UnityAction[1] { () => {
                    person.SetBodyTextures(skin, flesh, bone, 1);
                    hairRenderer.sprite = hairSprite;
                    crushSpriteRenderer.sprite = null;
                    trail.emitting = false;
                }}),
                new DialogButton("<color=#2B5556>Crusher</color>", true, new UnityAction[1] { () => {
                    hairRenderer.sprite = hairSprite;
                    crushSpriteRenderer.sprite = crushSprite;
                    person.SetBodyTextures(skin2, flesh, bone, 1);
                    AudioSource talk = new GameObject().AddComponent<AudioSource>();
                    talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                    talk.minDistance = 1;
                    talk.maxDistance = 50;
                    talk.volume = 1;
                    talk.clip = crush;
                    talk.Play();
                    trail.emitting = true;
                }})
            );
        }));
    }
});
ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#4CA5FF>[PASS]  <color=white> Hiori Yo",
    DescriptionOverride = "<color=white>Football... It wiil be interesting",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/hioriicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/hiori/hiori.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/hiori/hiorihair.png");
        var skin2 = ModAPI.LoadTexture("sprites/hiori/hiori1.png");
        var eyeSprite = ModAPI.LoadSprite("sprites/hiori/snow.png");
        var upperBody = Instance.transform.Find("Body/UpperBody");
        var head = Instance.transform.Find("Head");

        if (head == null) return;

        var person = Instance.GetComponent<PersonBehaviour>();
        if (person == null) return;

        person.SetBodyTextures(skin, flesh, bone, 1);

     

        foreach (var body in person.Limbs) {
            body.SkinMaterialHandler.intensityMultiplier = 0.75f;
            body.Health = 2500000f * Mod.powermultiplier;
            body.InitialHealth = 2500000f * Mod.powermultiplier;
            body.BreakingThreshold = 9999f;
            body.RegenerationSpeed = 9999f;
        }

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.rotation = Quaternion.identity;
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;

        var crushObject = new GameObject("Crush");
        crushObject.transform.SetParent(head);
        crushObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
        crushObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        
        var crushSpriteRenderer = crushObject.AddComponent<SpriteRenderer>();
        crushSpriteRenderer.sprite = null;
        crushSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
        crushSpriteRenderer.color = new Color(1, 1, 1, 1f);
        crushSpriteRenderer.sortingLayerName = "Foreground";
        crushSpriteRenderer.sortingOrder = 1;
		
		var trail = crushObject.gameObject.AddComponent<TrailRenderer>();
trail.emitting = false;
trail.startColor = new Color(0.0f, 0.5f, 0.5f);
trail.endColor = new Color(0, 0, 0, 0);
trail.startWidth = 0.01f;
trail.endWidth = 0.01f;
trail.time = 0.3f;
trail.sortingLayerName = "Bottom";
trail.sortingOrder = -1000;
trail.material = ModAPI.FindMaterial("VeryBright");

        head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=purple>Skin Menu</color>", "<color=purple>Skin Menu</color>", () => {
            DialogBoxManager.Dialog("<color=purple>Skin Menu</color>",
                new DialogButton("Usually", true, new UnityAction[1] { () => {
                    person.SetBodyTextures(skin, flesh, bone, 1);
                    hairRenderer.sprite = hairSprite;
                    crushSpriteRenderer.sprite = null;
					trail.emitting = false;
                }}),
                new DialogButton("<color=blue>Passer</color>", true, new UnityAction[1] { () => {
                    hairRenderer.sprite = hairSprite;
                    crushSpriteRenderer.sprite = eyeSprite;
					
person.SetBodyTextures(skin2, flesh, bone, 1);
                   
					
					trail.emitting = true;
					
					
					
		
						

                    
                }})
            );
        }));
    }
});
ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#FFB135>[MONSTER]<color=white>Bachira Meguru",
    DescriptionOverride = "<color=white>Monster",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/bachiroicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/bachiro/bachiro.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/bachiro/bachirohair.png");
        var skin2 = ModAPI.LoadTexture("sprites/bachiro/bachiro1.png");
        var monsterSprite = ModAPI.LoadSprite("sprites/bachiro/monster.png");

        var head = Instance.transform.Find("Head");
        GameObject monsterObject = null;

        if (head != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone, 1);

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.rotation = Quaternion.identity;
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;

                monsterObject = new GameObject("Monster");
                monsterObject.transform.SetParent(head);
                monsterObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                monsterObject.transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);

                var monsterRenderer = monsterObject.AddComponent<SpriteRenderer>();
                monsterRenderer.sprite = monsterSprite;
                monsterRenderer.material = ModAPI.FindMaterial("VeryBright");
                monsterRenderer.sortingLayerName = "Bottom";
                monsterRenderer.sortingOrder = 2;

                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f * Mod.powermultiplier;
                    body.InitialHealth = 2500000f * Mod.powermultiplier;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;
                }

                head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=yellow>Skin Menu", "<color=yellow>Skin Menu", () => {
                    DialogBoxManager.Dialog("<color=yellow>Skin Menu",
                    new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                        person.SetBodyTextures(skin, flesh, bone, 1);
                        hairRenderer.sprite = hairSprite;
                        monsterRenderer.sprite = monsterSprite;
                    }) }),
                    new DialogButton("<color=yellow>Monster", true, new UnityAction[1] { (UnityAction)(() => {
                        AudioSource talk = new GameObject("MonsterAudio").AddComponent<AudioSource>();
                        talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                        talk.minDistance = 1;
                        talk.maxDistance = 50;
                        talk.volume = 1;
                        AudioClip spawnclip = monster;
                        talk.clip = spawnclip;
                        talk.Play();

                       

                        person.SetBodyTextures(skin2, flesh, bone, 1);
                        monsterRenderer.sprite = monsterSprite;
                    }) })
                    );
                }));
            }
        }
    }
});
			ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#1974FF>[Genius] <color=white> Nagi Seishiro!",
    DescriptionOverride = "<color=white>Nice to meet you japan, my name is Nagi Seishiro",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/nagiicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/nagi/nagi.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/nagi/nagihair.png");
        var skin2 = ModAPI.LoadTexture("sprites/nagi/nagiflow.png");
        var nagiSprite = ModAPI.LoadSprite("sprites/nagi/xd.png");
        var upper = Instance.transform.Find("Body").Find("UpperBody");

        var head = Instance.transform.Find("Head");
        GameObject nagiObject = null;

        if (head != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone, 1);
                
                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f * powermultiplier;
                    body.InitialHealth = 2500000f * powermultiplier;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;
                }

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.rotation = Quaternion.identity;
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;

                nagiObject = new GameObject("Nagi");
                nagiObject.transform.SetParent(upper);
                nagiObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                nagiObject.transform.localScale = new Vector3(0.6f, 0.6f);

                var nagiSpriteRenderer = nagiObject.AddComponent<SpriteRenderer>();
                nagiSpriteRenderer.sprite = null;
                nagiSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                nagiSpriteRenderer.color = new Color(1, 1, 1, 0.05f);
                nagiSpriteRenderer.sortingLayerName = "Bottom";

                head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#1974FF>Skin Menu", "<color=#1974FF>Skin Menu", () => {
                    DialogBoxManager.Dialog("<color=#1974FF>Skin Menu",
                    new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                        person.SetBodyTextures(skin, flesh, bone, 1);
                        hairRenderer.sprite = hairSprite;
                        nagiSpriteRenderer.sprite = null;
                    }) }),
                    new DialogButton("<color=#1974FF>Lazy Genius", true, new UnityAction[1] { (UnityAction)(() => {
                        AudioSource talk = new GameObject("AudioSource").AddComponent<AudioSource>();
                        talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                        talk.minDistance = 1;
                        talk.maxDistance = 50;
                        talk.volume = 1;
                        AudioClip spawnclip = flow;
                        talk.clip = spawnclip;
                        talk.Play();

                        person.SetBodyTextures(skin2, flesh, bone, 1);
                        hairRenderer.sprite = hairSprite;
                        nagiSpriteRenderer.sprite = nagiSprite;

                        
                    }) })
                    );
                }));
            }
        }
    }
});
                               
			            ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#FF0072>[SEMI-DEFENDER] <color=white> Itoshi Sae",
    DescriptionOverride = "<color=white>This is one shot match!",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/saeicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/sae/sae.png");  
        var skin2 = ModAPI.LoadTexture("sprites/sae/sae1.png");		
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/sae/saehair.png");                                  
        var auraSprite = ModAPI.LoadSprite("sprites/sae/aura.png");

        var upperBody = Instance.transform.Find("Body/UpperBody");
        var head = Instance.transform.Find("Head");
        var middle = Instance.transform.Find("Body/LowerBody");
		
		var dodgeComponent = upperBody.gameObject.GetOrAddComponent<dodge>();
        dodgeComponent.Blow = true;

        if (head != null && upperBody != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone, 1);
                GameObject auraObject = null;

                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f * powermultiplier;
                    body.InitialHealth = 2500000f * powermultiplier;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;
                }

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.rotation = Quaternion.identity;
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;

                auraObject = new GameObject("Aura");
                auraObject.transform.SetParent(upperBody);
                auraObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                auraObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                auraObject.transform.localScale = new Vector3(0.1f, 0.1f, 1f);

                var auraSpriteRenderer = auraObject.AddComponent<SpriteRenderer>();
                auraSpriteRenderer.sprite = null;
                auraSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                auraSpriteRenderer.color = new Color(1, 1, 1, 1f);
                auraSpriteRenderer.sortingLayerName = "Top";

                foreach (var limb in person.Limbs) {
                    GameObject fire = UnityEngine.Object.Instantiate(Mod.FirePrefab, middle); 
                    var particle = fire.GetComponent<ParticleSystem>();

                    fire.transform.localScale = new Vector3(1.5f, 4f, 0.2f);

                    ParticleSystem.MainModule main_light = fire.transform.Find("SpriteLightFlash").gameObject.GetComponent<ParticleSystem>().main;
                    main_light.startColor = new Color(0.5f, 0f, 0.5f, 0.01f);

                    fire.transform.localPosition = new Vector3(0f, -0.15f, 0f);
                    particle.Stop();
                }

                head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=purple>Skin Menu", "<color=purple>Skin Menu", () => {
                    DialogBoxManager.Dialog("<color=purple>Skin Menu",
                    new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                        person.SetBodyTextures(skin, flesh, bone, 1);
                        hairRenderer.sprite = hairSprite;
                        auraSpriteRenderer.sprite = null;
                        foreach (var limb in person.Limbs) {
                            var particleSystem = limb.GetComponentInChildren<ParticleSystem>();
                            if (particleSystem != null) {
                                particleSystem.Stop();
                            }
                        }
                    }) }),
                    new DialogButton("<color=purple>Perfect Game", true, new UnityAction[1] { (UnityAction)(() => {
                        hairRenderer.sprite = hairSprite;
                        auraSpriteRenderer.sprite = auraSprite;
                        person.SetBodyTextures(skin2, flesh, bone, 1);
                        AudioSource talk = new GameObject().AddComponent<AudioSource>();
                        talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                        talk.minDistance = 1;
                        talk.maxDistance = 50;
                        talk.volume = 1;
                        AudioClip spawnclip = sae;
                        talk.clip = spawnclip;
                        talk.Play();
                        foreach (var limb in person.Limbs) {
                            var particleSystem = limb.GetComponentInChildren<ParticleSystem>();
                            if (particleSystem != null) {
								var main = particleSystem.main;
                                    main.startColor = new Color(0.5f, 0f, 0.5f, 0.2f);
                                particleSystem.Play();
                            }
                        }
                    }) })
                );
            }));
        }
    }
	}
});;
			ModAPI.Register(new Modification() {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "<color=#7D030F>[DEMON] <color=white> Shidou",
                DescriptionOverride = "<color=white>I love sae pass <3",
                CategoryOverride = ModAPI.FindCategory("BL"),
                ThumbnailOverride = ModAPI.LoadSprite("thumb/shidouicon.png"),
                AfterSpawn = (Instance) => {
					var skin = ModAPI.LoadTexture("sprites/shidou/shidou.png");
                    var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
                    var bone = ModAPI.LoadTexture("sprites/bone layer.png");
                    var hairSprite = ModAPI.LoadSprite("sprites/shidou/shidouhair.png");
                    var skin2 = ModAPI.LoadTexture("sprites/shidou/shidou2.png");
                    var shidouSprite = ModAPI.LoadSprite("sprites/shidou/wings.png");
                    var upper = Instance.transform.Find("Body").Find("UpperBody");
                    

                    var head = Instance.transform.Find("Head");
                    GameObject shidouObject = null;

                    if (head != null) {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        if (person != null) {
                            person.SetBodyTextures(skin, flesh, bone, 1);
                            
                            foreach (var body in person.Limbs) {
								            body.SkinMaterialHandler.intensityMultiplier = 0.25f;
                             body.BaseStrength *= 1.1f;
                             body.Health = 100000000000000000000000f;
                             body.InitialHealth = 100000000000000000000000f;
                             body.BreakingThreshold = 1000000000000000000000f;
                             body.IsAndroid = false;
                             body.ShotDamageMultiplier = -100000f;
                             body.ImpactPainMultiplier = -100000f;
                             body.IsLethalToBreak = false;
                                
                            }

                            var hairObject = new GameObject("Hair");
                            hairObject.transform.SetParent(head);
                            hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                            hairObject.transform.rotation = Quaternion.identity;
                            hairObject.transform.localScale = Vector3.one;

                            var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                            hairRenderer.sprite = hairSprite;
                            hairRenderer.sortingLayerName = "Foreground";
                            hairRenderer.sortingOrder += 1;
							
							shidouObject = new GameObject("shidou");
                                    shidouObject.transform.SetParent(upper);
                                    shidouObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                                    shidouObject.transform.localScale = new Vector3(1.2f, 1.2f);
                                    
                                    var shidouSpriteRenderer = shidouObject.AddComponent<SpriteRenderer>();
                                    shidouSpriteRenderer.sprite = null;
                                    shidouSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                                    shidouSpriteRenderer.color = new Color(1, 1, 1, 1.5f);
                                    shidouSpriteRenderer.sortingLayerName = "Bubbles";
									


                            head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#7D030F>Skin Menu", "<color=#7D030F>Skin Menu", () => {
                                DialogBoxManager.Dialog("<color=#7D030F>Skin Menu",
                                new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                                    person.SetBodyTextures(skin, flesh, bone, 1);
                                    hairRenderer.sprite = hairSprite;
									shidouSpriteRenderer.sprite = null;

                                    if (shidouObject != null) {
                                        GameObject.Destroy(shidouObject);
                                        shidouObject = null;
                                    }
                                }) }),
                                new DialogButton("<color=#7D030F>Demon Wings", true, new UnityAction[1] { (UnityAction)(() => {
                                    AudioSource talk = new GameObject().AddComponent<AudioSource>();
                                    talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                                    talk.minDistance = 1;
                                    talk.maxDistance = 50;
                                    talk.volume = 1;
                                    AudioClip spawnclip = shidou;
                                    talk.clip = spawnclip;
                                    talk.Play();

                                    person.SetBodyTextures(skin2, flesh, bone, 1);
                                    
                                    hairRenderer.sprite = hairSprite;
									shidouSpriteRenderer.sprite = shidouSprite;

                                    
									   }) })
                            );
                        }));
                    }
                }}
            });

			 ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=purple>[CHAMELEON] <color=white> Reo Mikage!",
    DescriptionOverride = "<color=white>Chameleon?",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/reoicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/reo/reo.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/reo/reohair.png");
        var skin2 = ModAPI.LoadTexture("sprites/reo/reocopy.png");
        var eyeSprite = ModAPI.LoadSprite("sprites/reo/eye");

        var head = Instance.transform.Find("Head");
        GameObject reoObject = null;

        if (head != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone, 1);

                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f * Mod.powermultiplier;
                    body.InitialHealth = 2500000f * Mod.powermultiplier;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;
                }

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.rotation = Quaternion.identity;
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;

                head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=purple>Skin Menu", "<color=purple>Skin Menu", () => {
                    DialogBoxManager.Dialog("<color=purple>Skin Menu",
                    new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                        person.SetBodyTextures(skin, flesh, bone, 1);
                        hairRenderer.sprite = hairSprite;

                        if (reoObject != null) {
                            GameObject.Destroy(reoObject);
                            reoObject = null;
                        }
                    }) }),
                    new DialogButton("<color=purple>CopyCat", true, new UnityAction[1] { (UnityAction)(() => {
                        AudioSource talk = new GameObject().AddComponent<AudioSource>();
                        talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                        talk.minDistance = 1;
                        talk.maxDistance = 50;
                        talk.volume = 1;
                        AudioClip spawnclip = copy;
                        talk.clip = spawnclip;
                        talk.Play();

                        person.SetBodyTextures(skin2, flesh, bone, 1);

                        reoObject = new GameObject("reo");
                        reoObject.transform.SetParent(head);
                        reoObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                        reoObject.transform.localScale = new Vector3(0.6f, 0.6f);

                        var reoSpriteRenderer = reoObject.AddComponent<SpriteRenderer>();
                        reoSpriteRenderer.sprite = eyeSprite;
                        reoSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                        reoSpriteRenderer.color = new Color(1, 1, 1, 1.5f);
                        reoSpriteRenderer.sortingLayerName = "Top";
                   }) })
                            );
                        }));
                    }
                }}
            });
			ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#4C4CFF>[EGOIST] <color=white> Isagi Yoichi",
    DescriptionOverride = "<color=white>I want to be the number one striker!",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/isageicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/Isage/isage.png");
        var skin2 = ModAPI.LoadTexture("sprites/Isage/isagepuzzle.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/isage/hair.png");
        var hairSprite2 = ModAPI.LoadSprite("sprites/isage/hairpuzzle.png");
        var eyeSprite = ModAPI.LoadSprite("sprites/isage/eye.png");
		

        
        var head = Instance.transform.Find("Head");
        GameObject eyeObject = null;

        if (head != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone, 1);
                
                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f * powermultiplier;
                    body.InitialHealth = 2500000f * powermultiplier;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;
                }

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.rotation = Quaternion.identity;
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;

                eyeObject = new GameObject("Eye");
                eyeObject.transform.SetParent(head);
                eyeObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                eyeObject.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
                
                var eyeSpriteRenderer = eyeObject.AddComponent<SpriteRenderer>();
                eyeSpriteRenderer.sprite = null;
                eyeSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                eyeSpriteRenderer.color = new Color(1, 1, 1, 0.05f);
                eyeSpriteRenderer.sortingLayerName = "Bottom";

                head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#4C4CFF>Skin Menu", "<color=#4C4CFF>Skin Menu", () => {
                    DialogBoxManager.Dialog("<color=#4C4CFF>Skin Menu",
                    new DialogButton("Usually", true, new UnityAction[1] { (UnityAction)(() => {
                        person.SetBodyTextures(skin, flesh, bone, 1);
                        hairRenderer.sprite = hairSprite;
                        eyeSpriteRenderer.sprite = eyeSprite;

                    }) }),
                    new DialogButton("<color=#4C4CFF>Puzzle Flow", true, new UnityAction[1] { (UnityAction)(() => {
                        AudioSource talk = new GameObject("AudioSource").AddComponent<AudioSource>();
                        talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                        talk.minDistance = 1;
                        talk.maxDistance = 50;
                        talk.volume = 1;
                        AudioClip spawnclip = awake;
                        talk.clip = spawnclip;
                        talk.Play();
                        
                        eyeSpriteRenderer.sprite = eyeSprite;
                        person.SetBodyTextures(skin2, flesh, bone, 1);
                        hairRenderer.sprite = hairSprite2;

                        GameObject.Destroy(talk.gameObject, spawnclip.length);
                    }) })
                    );
                }));
            }
        }
    }
});
			ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#FF1000>[GK] <color=white> Gollogram",
    DescriptionOverride = "<color=white>AI GK",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/GK.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/goalkeeper/blue.png");
        var skin2 = ModAPI.LoadTexture("sprites/goalkeeper/red.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        
        var head = Instance.transform.Find("Head");

        if (head != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone);
                
                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f;
                    body.InitialHealth = 2500000f;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;
                }
                
                head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("skin", "<color=#FF1000>Skin Menu", "<color=#FF1000>Skin Menu", () => {
                    DialogBoxManager.Dialog("<color=#FF1000>Skin Menu",
                    new DialogButton("<color=#0015FF>Blue", true, new UnityAction[1] { (UnityAction)(() => {
                        AudioSource talk = new GameObject().AddComponent<AudioSource>();
                        talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                        talk.minDistance = 1;
                        talk.maxDistance = 50;
                        talk.volume = 1;
                        talk.clip = Switch;
                        talk.Play();
                        person.SetBodyTextures(skin, flesh, bone, 1);
                    }) }),
                    new DialogButton("<color=#FF1000>Red", true, new UnityAction[1] { (UnityAction)(() => {
                        AudioSource talk = new GameObject().AddComponent<AudioSource>();
                        talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                        talk.minDistance = 1;
                        talk.maxDistance = 50;
                        talk.volume = 1;
                        talk.clip = Switch;
                        talk.Play();
                        person.SetBodyTextures(skin2, flesh, bone, 1);
						                    }) })
                    );
                }));
            }
        }
    }		
});

ModAPI.Register(new Modification() {
    OriginalItem = ModAPI.FindSpawnable("Human"),
    NameOverride = "<color=#6600FF  >[EGO] <color=white> Ego Jinpachi",
    DescriptionOverride = "<color=white>Hello my uncut diamonds!",
    CategoryOverride = ModAPI.FindCategory("BL"),
    ThumbnailOverride = ModAPI.LoadSprite("thumb/egoicon.png"),
    AfterSpawn = (Instance) => {
        var skin = ModAPI.LoadTexture("sprites/ego/ego.png");
        var flesh = ModAPI.LoadTexture("sprite/flesh layer.png");
        var bone = ModAPI.LoadTexture("sprites/bone layer.png");
        var hairSprite = ModAPI.LoadSprite("sprites/ego/egohair.png");
       
		

        
        var head = Instance.transform.Find("Head");


        if (head != null) {
            var person = Instance.GetComponent<PersonBehaviour>();
            if (person != null) {
                person.SetBodyTextures(skin, flesh, bone, 1);
                
                foreach (var body in person.Limbs) {
                    body.SkinMaterialHandler.intensityMultiplier = 0.75f;
                    body.Health = 2500000f * powermultiplier;
                    body.InitialHealth = 2500000f * powermultiplier;
                    body.BreakingThreshold = 9999f;
                    body.RegenerationSpeed = 9999f;
                }

                var hairObject = new GameObject("Hair");
                hairObject.transform.SetParent(head);
                hairObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
                hairObject.transform.rotation = Quaternion.identity;
                hairObject.transform.localScale = Vector3.one;

                var hairRenderer = hairObject.AddComponent<SpriteRenderer>();
                hairRenderer.sprite = hairSprite;
                hairRenderer.sortingLayerName = "Foreground";
                hairRenderer.sortingOrder += 1;
				                                            
                    }
                }
	}
}

            );

                        ModAPI.Register(new Modification(){
            OriginalItem = ModAPI.FindSpawnable("Rod"),
            NameOverride = "<color=#DBCC25> Gatekeeper",
            DescriptionOverride = "Gatekeeper",
            CategoryOverride = ModAPI.FindCategory("BL"),
            ThumbnailOverride = ModAPI.LoadSprite("sprites/goal.png"),
            AfterSpawn = (instance) =>
            {
            var spriteRenderer = instance.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = ModAPI.LoadSprite("sprites/goal.png");
            instance.FixColliders();
        }
    });
  

                

            ModAPI.Register(
	new Modification()
	{
      OriginalItem = ModAPI.FindSpawnable("Rod"),
      NameOverride = "<color=#DBCC25> Football",
      DescriptionOverride = "Blue lock Ball",
      CategoryOverride = ModAPI.FindCategory("BL"),
      ThumbnailOverride = ModAPI.LoadSprite("sprites/football.png"),
      AfterSpawn = (Instance) =>
      {
         Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/football.png");
         Instance.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
         Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.642f;
         Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.642f;
         Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.642f;
         var phys = Instance.GetComponent<PhysicalBehaviour>();
         phys.Properties = ModAPI.FindPhysicalProperties("Soft");

         foreach (var ObjectColliders in Instance.GetComponents<Collider2D>())
         {
            GameObject.Destroy(ObjectColliders);
				}

         CircleCollider2D circle = Instance.AddComponent<CircleCollider2D>();
         PhysicsMaterial2D mat = new PhysicsMaterial2D();
         mat.bounciness = 0.641f;
         circle.sharedMaterial = mat;

         Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();

         Instance.GetComponent<PhysicalBehaviour>().OverrideImpactSounds = new AudioClip[]
         {
            Mod.FootballHard_1
		      };	
		   }
      }
   );
         }
      }
   
   public class LightBehaviour : MonoBehaviour
   {
      public float Accelaration = 0.01f;
      public float MaxSpeed = 12f;

      public void Update()
      {
         Rigidbody2D rb2D = transform.gameObject.GetComponent<Rigidbody2D>();

         if (rb2D.velocity.magnitude > MaxSpeed)
         {
            rb2D.velocity -= rb2D.velocity.normalized * (Accelaration * rb2D.velocity.magnitude);
            }
         }
      }
   
      public class EmptiedBehaviour : MonoBehaviour
   {
      public float TargetBouncy = 0.15f;
      public AudioSource audioSource;

      public void Awake()
      {
         audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
         audioSource.transform.SetParent(transform, false);
         GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource, false);
         audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
         audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
         audioSource.spatialBlend = 1;
         audioSource.volume = 1;
         audioSource.maxDistance = 1000;
         }

      public void Shot()
      {
         StartCoroutine(EmptiedEffect());
         }
      
      public void Stabbed()
      {
         StartCoroutine(EmptiedEffect());
         }
      
      public IEnumerator EmptiedEffect()
      {
         yield return new WaitForSeconds(0.02f);

         CircleCollider2D circle = gameObject.GetComponent<CircleCollider2D>();
         PhysicsMaterial2D mat = new PhysicsMaterial2D();
         mat.bounciness = TargetBouncy;
         circle.sharedMaterial = mat;
         audioSource.PlayOneShot(Mod.Deflating);
         }
      }
   };
