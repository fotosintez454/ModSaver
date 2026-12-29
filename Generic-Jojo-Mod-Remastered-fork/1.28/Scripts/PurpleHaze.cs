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
  public class PoisonPunch : MonoBehaviour
  {
    public AudioSource audioSource;
            public GameObject range;
            public bool Enabled = false;
            public Sprite rangesprite = Mod.range;
            private GameObject Particles = new GameObject();
            public int repeat = 25;
      public float Opacity = 0f;
      public bool AU = false;

      IEnumerator FadeIN()
        {
          for (int i = 0; i < repeat; i++)
        {
            Opacity += 0.05f;
            if (AU)
            {
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              range.gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            }
            else
            {
            range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, Opacity);
            }
            yield return new WaitForSeconds(0.025f);
        }
        for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            if (AU)
            {
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              range.gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            }
            else
            {
              range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, Opacity);
            }
            yield return new WaitForSeconds(0.025f);
        }
        }

            
      public void Start()
        {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    range = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                range.transform.localScale *= 5f;
                range.gameObject.GetComponent<SpriteRenderer>().sprite = rangesprite;
                range.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                range.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                range.gameObject.AddComponent<VirusRange>();
                range.transform.SetParent(transform.root.transform);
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
              StartCoroutine(FadeIN());
              range.gameObject.GetComponent<VirusRange>().Burst();
              audioSource.PlayOneShot(Mod.cap);
              ModAPI.CreateParticleEffect("Spark", transform.position);
                 var smok = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/SmokeParticle"), transform.position, Quaternion.identity);
                    smok.AddComponent<Optout>();
                    var part = smok.GetComponent<ParticleSystem>();
                    var main = part.main;
                    main.playOnAwake = false;
                    main.loop = false;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;
                    var shape = part.shape;
                    shape.spriteRenderer = Particles.GetComponent<SpriteRenderer>();
                    smok.transform.localScale *= 3f;
                    var render = smok.GetComponent<ParticleSystemRenderer>();
                    render.material.color = new Color32(200, 0, 255, 255);
                    ParticleSystem.EmitParams par = new ParticleSystem.EmitParams()
                    {
                        position = transform.position
                    };
                    part.Emit(par, 5);
                    Destroy(smok, 3f);
            }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            if (gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 3f & other.gameObject.GetComponent<LimbBehaviour>())
            {
              foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
              {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("ACIDJUICE"), 1f);
                          var g = ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                         g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f);
                          if (Limbs.gameObject.GetComponent<InVirus>())
                          {
                          Destroy(Limbs.gameObject.GetComponent<InVirus>());
                          }
                }
              audioSource.PlayOneShot(Mod.cap);
              ModAPI.CreateParticleEffect("Spark", transform.position);
            }
          }
        }
  }
  public class CapShoot : MonoBehaviour
  {
    public GameObject Projectile;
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
      audioSource.PlayOneShot(Mod.cap);
      Projectile = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                Projectile.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.capa;
                Projectile.gameObject.FixColliders();
                Projectile.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile.transform.rotation = transform.rotation;
                Projectile.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile.transform.position = transform.position + (-transform.up * 0.5f);
                Projectile.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile.transform.up * 50);
                Projectile.gameObject.AddComponent<CapBreak>();
                var DontCollideWithUser = Projectile.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Projectile.gameObject.GetComponentsInChildren<Collider2D>();
    }
  }
  public class CapBreak : MonoBehaviour
  {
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
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
              foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
              {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("ACIDJUICE"), 1f);
                          var g = ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                         g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0.3f, 1f);
                          if (Limbs.gameObject.GetComponent<InVirus>())
                          {
                          Destroy(Limbs.gameObject.GetComponent<InVirus>());
                          }
                }
              audioSource.PlayOneShot(Mod.cap);
              gameObject.layer = 0;
              Destroy(gameObject, 3f);
            }
          }
        }
  }
  public class DPoisonPunch : MonoBehaviour
  {
    public AudioSource audioSource;
            public GameObject range;
            public bool Enabled = false;
            public Sprite rangesprite = Mod.range;
            private GameObject Particles = new GameObject();
            public int repeat = 25;
      public float Opacity = 0f;
      public bool AU = false;

      IEnumerator FadeIN()
        {
          for (int i = 0; i < repeat; i++)
        {
            Opacity += 0.05f;
            if (AU)
            {
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              range.gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            }
            else
            {
            range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, Opacity);
            }
            yield return new WaitForSeconds(0.025f);
        }
        for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            if (AU)
            {
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              range.gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            }
            else
            {
              range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, Opacity);
            }
            yield return new WaitForSeconds(0.025f);
        }
        }

            
      public void Start()
        {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    range = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                range.transform.localScale *= 6f;
                range.gameObject.GetComponent<SpriteRenderer>().sprite = rangesprite;
                range.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                range.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                range.gameObject.AddComponent<VirusRange>();
                range.transform.SetParent(transform);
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
              StartCoroutine(FadeIN());
              range.gameObject.GetComponent<VirusRange>().Burst();
              audioSource.PlayOneShot(Mod.cap);
              ModAPI.CreateParticleEffect("Spark", transform.position);
                 var smok = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/SmokeParticle"), transform.position, Quaternion.identity);
                    smok.AddComponent<Optout>();
                    var part = smok.GetComponent<ParticleSystem>();
                    var main = part.main;
                    main.playOnAwake = false;
                    main.loop = false;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;
                    var shape = part.shape;
                    shape.spriteRenderer = Particles.GetComponent<SpriteRenderer>();
                    smok.transform.localScale *= 3f;
                    var render = smok.GetComponent<ParticleSystemRenderer>();
                    render.material.color = new Color32(255, 100, 255, 255);
                    ParticleSystem.EmitParams par = new ParticleSystem.EmitParams()
                    {
                        position = transform.position
                    };
                    part.Emit(par, 5);
                    Destroy(smok, 3f);
            }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            if (gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 3f & other.gameObject.GetComponent<LimbBehaviour>())
            {
              foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
              {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("ACIDJUICE"), 1f);
                          var g = ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                         g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0.3f, 1f);
                          if (Limbs.gameObject.GetComponent<InVirus>())
                          {
                          Destroy(Limbs.gameObject.GetComponent<InVirus>());
                          }
                }
              audioSource.PlayOneShot(Mod.cap);
              ModAPI.CreateParticleEffect("Spark", transform.position);
            }
          }
        }
  }
  public class VirusRange : MonoBehaviour
  {
    public void OnTriggerEnter2D(Collider2D other)
        {
          if (other.gameObject.layer == 9 && other.gameObject.GetComponent<LimbBehaviour>() && other.transform.root.gameObject != transform.root.gameObject)
          {
            other.gameObject.AddComponent<InVirus>();
          }
        }
        public void Burst()
        {
          foreach (var item in GameObject.FindObjectsOfType<InVirus>())
                    {
                      item.Burst();
                    }
        }
        public void OnTriggerExit2D(Collider2D other)
        {
          if (other.gameObject.layer == 9 && other.gameObject.GetComponent<LimbBehaviour>() && other.transform.root.gameObject != transform.root.gameObject && other.gameObject.GetComponent<InVirus>())
          {
            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
              {
                if (Limbs.gameObject.GetComponent<InVirus>())
                {
            Destroy(Limbs.gameObject.GetComponent<InVirus>());
                }
              }
          }
        }
  }
  public class InVirus : MonoBehaviour
  {
    public void Burst()
    {
       foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
              {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("ACIDJUICE"), 1f);
                          if (Limbs.gameObject.GetComponent<InVirus>())
                          {
                          Destroy(Limbs.gameObject.GetComponent<InVirus>());
                          }
                }
    }
  }
}
