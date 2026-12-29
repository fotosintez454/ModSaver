using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;
namespace Mod
{
    public class Weather : MonoBehaviour
    {
        public AudioClip lightning = Mod.lightning;
        public AudioSource audioSource;

        public void Start()
        {
            audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
        }

        public void Use()
        {
            var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        audioSource.PlayOneShot(lightning);
        GameObject Item = GameObject.Instantiate(ModAPI.FindSpawnable("Stormbaan").Prefab);
         Item.transform.position = new Vector3(cast.transform.position.x, cast.transform.position.y + 6f, cast.transform.position.z);
         Item.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
         Item.gameObject.layer = 0;
         Item.transform.eulerAngles += new Vector3(0, 0, 270);
         Item.gameObject.BroadcastMessage("UseContinuous", Item, SendMessageOptions.DontRequireReceiver);
         Item.gameObject.AddComponent<FreezeBehaviour>();
         Item.gameObject.GetComponent<LightningGunBehaviour>().LoopSource.volume = 0f;
         Item.gameObject.GetComponent<LightningGunBehaviour>().Range = 100;
         Item.transform.SetParent(transform);
         var bawl = Item.transform.Find("bolts").transform.Find("Flash");
         bawl.gameObject.SetActive(false);
         Destroy(Item, 5);
                    }
        }
        }
        public class CloudGiver : MonoBehaviour
    {

        public void Use()
        {
            var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root && !cast.transform.root.gameObject.GetComponent<CloudSuit>())
                    {
                        cast.transform.root.gameObject.AddComponent<CloudSuit>();
                    }
        }
        }
        public class CloudSuit : MonoBehaviour
        {
            public GameObject Stand;

            public void Update()
            {
                gameObject.GetComponent<PersonBehaviour>().OxygenLevel += 0.25f;
                Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
            }

            public void Start()
            {
                gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<UseEventTrigger>().Action = () =>
                {
                    Destroy(Stand);
                    foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 1f;
                        Limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
                        ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                        Limbs.gameObject.GetComponent<BoxCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                    {
                                        bounciness = 0f
                                    };
                        }
                        if (gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea"))
                {
                    gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                }
                    Destroy(gameObject.GetComponent<CloudSuit>());
                };
                Stand = GameObject.Instantiate(ModAPI.FindSpawnable("cloud suit").Prefab);
                if (gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea"))
                {
                    gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                }
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limbs.transform.gameObject.layer = 0;
                        }
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 0.1f;
                        Limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Snow");
                        ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                        Limbs.gameObject.GetComponent<BoxCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                    {
                                        bounciness = 0.3f
                                    };
                        }
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("cloud suit"), Stand);
                Stand.transform.localScale = transform.root.transform.localScale * 1.003f;
            }
        }
        public class LightningImmune : MonoBehaviour
        {
            public void Update()
            {
                gameObject.GetComponent<PhysicalBehaviour>().Charge = 0f;
            }
        }
        public class OxygenDrain : MonoBehaviour
        {
            public LightSprite ScreenLight;
            public float anim = 50f;
            public GameObject range;
            public bool Enabled = false;
            public Sprite rangesprite = Mod.range;
            
            public void Start()
            {
                ScreenLight = ModAPI.CreateLight(transform, new Color(0.7f, 0.7f, 1f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
            }

            public IEnumerator animt()
        {
          ScreenLight.Brightness = 5f;
          for (float i = 0f; i < anim; i++)
        {
          ScreenLight.Radius += 3f; 
          yield return new WaitForSeconds(0.04f);
        }
        }
        public IEnumerator animt2()
        {
          ScreenLight.Radius = 50f;
          ScreenLight.Brightness = 5f;
          for (float i = 0f; i < anim; i++)
        {
          if (ScreenLight.Radius < 0)
          {
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 0f;
          }
          else
          {
            ScreenLight.Radius -= 3f; 
          }
          yield return new WaitForSeconds(0.04f);
        }
        }

        public void Update()
        {
            if (range != null)
            {
                range.transform.position = transform.position;
            }
        }

            public void Use()
            {
                if (!Enabled)
                {
                    Enabled = true;
                ScreenLight.Radius = 0f;
                range = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                range.transform.localScale *= 20f;
                range.gameObject.GetComponent<SpriteRenderer>().sprite = rangesprite;
                range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.1f);
                range.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                range.gameObject.AddComponent<DrainOxy>();
                StartCoroutine(animt());
                }
                else
                {
                    Enabled = false;
                    range.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                    range = null;
                    StartCoroutine(animt2());
                }
            }
        }
        public class DrainOxy : MonoBehaviour
        {
            public void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>weather report") || !other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName.Equals("<color=#d9caf2>GJMR <color=white>weather report"))
            {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    other.gameObject.GetComponent<LimbBehaviour>().Health -= 32f;
                }
            }
        }
        }
        public class FrogRain : MonoBehaviour
        {
            public bool Enabled = false;

            public IEnumerator Rain()
        {
          if (Enabled)
          {
              GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.wrfrog;
                        Frog.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
                        Frog.transform.SetParent(transform);
                        Frog.FixColliders();
                        Frog.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(6f, 12f) + Vector3.right * UnityEngine.Random.Range(-6f, 6f);
                        Frog.transform.eulerAngles = new Vector3(0, 0, UnityEngine.Random.Range(-360f, 360f));
                        Frog.gameObject.AddComponent<FrogExplode>();
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Frog.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Frog.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }

              yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 0.9f));
              StartCoroutine(Rain());
          }
        }

            public void Use()
            {
                if (!Enabled)
                {
                    Enabled = true;
                    StartCoroutine(Rain());
                    var snow = MapConfig.Instance.Settings.ShallowClone();
            snow.Rain = true;
            MapConfig.Instance.ApplySettings(snow);
                }
                else
                {
                    Enabled = false;
                    var snow = MapConfig.Instance.Settings.ShallowClone();
            snow.Rain = false;
            MapConfig.Instance.ApplySettings(snow);
                }
            }
        }
        public class WaterRain : MonoBehaviour
        {
            public bool Enabled = false;

            public void Start()
            {
                if (transform.root.gameObject.GetComponent<StandToUser>())
                {
                    foreach (var Limbs in transform.root.gameObject.transform.Find("bru").gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                }
            }

            public IEnumerator Rain()
        {
          if (Enabled)
          {
              GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog.gameObject.GetComponent<PhysicalBehaviour>().InitialMass = 500f;
                        Frog.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 500f;
                        Frog.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.drop;
                        Frog.transform.SetParent(transform);
                        Frog.FixColliders();
                        Frog.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(-1f, 0f) + Vector3.right * UnityEngine.Random.Range(-1.5f, 1.5f);
                        Frog.transform.eulerAngles = new Vector3(0, 0, UnityEngine.Random.Range(-360f, 360f));
                        Frog.gameObject.AddComponent<RainDrop>();
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Frog.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        foreach (var Limbs in transform.root.gameObject.transform.Find("bru").gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Frog.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Frog.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }

              yield return new WaitForSeconds(UnityEngine.Random.Range(0.2f, 0.4f));
              StartCoroutine(Rain());
          }
        }

            public void Use()
            {
                if (!Enabled)
                {
                    Enabled = true;
                    StartCoroutine(Rain());
                }
                else
                {
                    Enabled = false;
                }
            }
        }
        public class RainDrop : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
        { 
            if (other.gameObject.layer == 9)
            {
Destroy(gameObject, 0.3f);
            }
            else
            {
Destroy(gameObject);
            }
        }
        }
        public class FrogExplode : MonoBehaviour
        {
            
            public void OnCollisionEnter2D(Collision2D other)
        {
          var project = ModAPI.FindSpawnable("Gorse").Prefab.GetComponentInChildren<GorseDroolingBehaviour>();
           GameObject saliva = UnityEngine.Object.Instantiate<GameObject>(project.Projectile, gameObject.transform.position, Quaternion.identity);
          saliva.GetComponent<Rigidbody2D>().gravityScale = 1f;
           saliva.GetComponent<Rigidbody2D>().simulated = true;
           saliva.transform.position = transform.position;
           foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = saliva.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = saliva.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }
          Destroy(transform.gameObject);
        }

        }
        public class HeavyWeather : MonoBehaviour
        {
            public AudioSource audioSource;


        public IEnumerator Rain()
        {
              GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
                        Frog.transform.localScale *= 1.5f;
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Destroy(Frog.gameObject.GetComponent<SpriteRenderer>());
                        Frog.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
                        Frog.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
                        Frog.transform.eulerAngles = new Vector3(0, 0, UnityEngine.Random.Range(-360f, 360f));
                        Frog.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(-2f, -1.5f) + Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f);
                        Frog.GetComponent<Rigidbody2D>().AddRelativeForce(Frog.transform.up * UnityEngine.Random.Range(50f, 70f));
                        Frog.gameObject.AddComponent<RainbowHit>();
                        var trailrenderer = Frog.gameObject.AddComponent<TrailRenderer>();
                      trailrenderer.startWidth = 0.3f;
                      trailrenderer.endWidth = 0.3f;
                    trailrenderer.time = 4f;
                  trailrenderer.startColor = new Color(1f, 1f, 1f, 0.015f);
                  trailrenderer.endColor = new Color(1f, 1f, 1f, 0.01f);
                  Material mat = new Material(ModAPI.FindMaterial("VeryBright"));
                  mat.SetTexture("_MainTex", Mod.rainbow);
                  trailrenderer.material = mat;
                  trailrenderer.sortingOrder += 1000;
                  Destroy(Frog, 30f);
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Frog.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Frog.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }
              yield return new WaitForSeconds(UnityEngine.Random.Range(0.6f, 0.8f));
              StartCoroutine(Rain());
        }

         public void Start()
        {
          StartCoroutine(Rain());
           audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
        }
        }
        public class RainbowHit : MonoBehaviour
        {
            public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
                if (!other.transform.root.gameObject.GetComponent<Snailed>())
                {
                    other.transform.root.gameObject.AddComponent<Snailed>();
                    UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            UnityEngine.Object effect = (UnityEngine.Object)null;
            foreach(UnityEngine.Object prefab in prefabs)
            {
            if(prefab.name == "BloodExplosion")
            {
            effect = prefab;
            break;
            }
            }
            GameObject BloodExplosion = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject;
            BloodExplosion.gameObject.GetComponent<BloodExplosionBehaviour>().SetColor(new Color(0.7f, 1f, 0.5f));
                }
                else
            {
                gameObject.GetComponent<Rigidbody2D>().velocity *= -1.05f;
                var DontCollideWithUser = other.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = other.gameObject.GetComponentsInChildren<Collider2D>();
                          Destroy(DontCollideWithUser, 1f);
            }
            }
            else
            {
                gameObject.GetComponent<Rigidbody2D>().velocity *= -1.05f;
                var DontCollideWithUser = other.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = other.gameObject.GetComponentsInChildren<Collider2D>();
                          Destroy(DontCollideWithUser, 1f);
            }
        }
        }
        public class Snailed : MonoBehaviour
        {
      public AudioSource audioSource;
      public int repeat = 25;
      public float time = 1f;

      public void Start()
      {
          audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    audioSource.PlayOneShot(Mod.snaileds);
        StartCoroutine(FadeOUT());
      }

      public void Update()
      {
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
      float x1 = Limbs.gameObject.GetComponent<Rigidbody2D>().velocity.x * time;
      float y1 = Limbs.gameObject.GetComponent<Rigidbody2D>().velocity.y * time;
      Vector2 vel = new Vector2(x1, y1);
      Limbs.gameObject.GetComponent<Rigidbody2D>().gravityScale = 3f;
      Limbs.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
                        }
      }

      IEnumerator FadeOUT()
        {
            System.Random rand = new System.Random();
            var number = rand.Next(13);
            var snailer = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[number];
            GameObject disk = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            disk.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                        disk.transform.SetParent(snailer.transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shell;
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 10;
                    disk.transform.position = snailer.transform.position;
                    disk.transform.eulerAngles = snailer.transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = snailer.gameObject.GetComponent<Rigidbody2D>();
                        if (transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
                            disk.transform.localScale *= 0f;
          for (int i = 0; i < repeat; i++)
        {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
            Limbs.gameObject.GetComponent<SpriteRenderer>().color = new Color(Limbs.gameObject.GetComponent<SpriteRenderer>().color.r - 0.025f, Limbs.gameObject.GetComponent<SpriteRenderer>().color.g + 0.25f, Limbs.gameObject.GetComponent<SpriteRenderer>().color.b - 0.005f);
            time -= 0.005f;
            if (transform.root.transform.localScale.x < 0)
                            {
            disk.transform.localScale = new Vector3(disk.transform.localScale.x - 0.002f, disk.transform.localScale.y + 0.002f, disk.transform.localScale.z);
                            }
                            else
                            {
            disk.transform.localScale = new Vector3(disk.transform.localScale.x + 0.002f, disk.transform.localScale.y + 0.002f, disk.transform.localScale.z);
                            }
            yield return new WaitForSeconds(0.25f);
                        }
        }
        }
        }
}
