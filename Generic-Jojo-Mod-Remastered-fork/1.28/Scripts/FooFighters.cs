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
  public class FFInvade : MonoBehaviour
  {
    public GameObject host;
    public AudioSource audioSource;
    public bool HasHost = false;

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
      if (host != null && !HasHost)
      {
        HasHost = true;
        audioSource.PlayOneShot(Mod.ff);
        host.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<FFHost>();
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var g = ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                         g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
                          Limbs.gameObject.AddComponent<StandFadeOUT>();
                        }
                        foreach (var Limbs2 in host.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var g = ModAPI.CreateParticleEffect("Vapor", Limbs2.gameObject.transform.position);
                         g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
                        }
      }
    }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && other.transform.root.gameObject.GetComponent<PersonBehaviour>())
          {
            if (!other.transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
            {
              host = other.gameObject;
            }
          }
        }
  }
  public class FFHeal : MonoBehaviour
  {
    public GameObject host;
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
      if (host != null)
      {
        foreach (var Limbs in host.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var g = ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                         g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("FFREGENJUICE"), 1f);
                        }
        host = null;
        audioSource.PlayOneShot(Mod.ff);
      }
    }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && other.transform.root.gameObject.GetComponent<PersonBehaviour>())
          {
              host = other.gameObject;
          }
        }
  }
  public class cupbehaviour : MonoBehaviour
  {
    public bool HasWater = false;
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
          if (other.gameObject.GetComponent<FFHost>() && HasWater)
          {
            HasWater = false;
            audioSource.PlayOneShot(Mod.ff);
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.ecup;
            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("FFREGENJUICE"), 1f);
                        }
          }
        }

    public void Update()
    {
            if (gameObject.GetComponent<PhysicalBehaviour>().IsUnderWater && !HasWater)
            {
              HasWater = true;
              audioSource.PlayOneShot(Mod.ff);
              gameObject.GetComponent<SpriteRenderer>().sprite = Mod.cup;
            }
    }
  }
  public class FFHost : MonoBehaviour
  {
    public GameObject goop;
    public AudioSource audioSource;
    bool h = false;

    public void Update()
    {
      if (!transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive() && h)
            {
              Use();
            }
            if (gameObject.GetComponent<PhysicalBehaviour>().IsUnderWater)
            {
              foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("FFREGENJUICE"), 1f);
                        }
            }
    }

    public void Use()
    {
      audioSource.PlayOneShot(Mod.ff);
      GameObject Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>foo fighters (stand)").Prefab);
      Stand.transform.position = transform.position;
      CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>foo fighters (stand)"), Stand);
      if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                             foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1.5f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 1.5f, ForceMode2D.Impulse);
                            }
                          Limbs.gameObject.AddComponent<StandFadeIN>();
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                          Destroy(DontCollideWithUser, 5f);
                        }
                      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PlanktonShoot>());
                      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<FFHeal>());
                      foreach (var Limbs2 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var g = ModAPI.CreateParticleEffect("Vapor", Limbs2.gameObject.transform.position);
                         g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
                          Limbs2.Damage(500f);
                        }
                        Destroy(goop);
                        Destroy(gameObject.GetComponent<FFHost>());
    }

    public void Remove()
    {
      audioSource.PlayOneShot(Mod.ff);
      GameObject Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>foo fighters (stand)").Prefab);
      Stand.transform.position = transform.position;
      CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>foo fighters (stand)"), Stand);
      if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                             foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<StandFadeOUT>();
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1.5f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 1.5f, ForceMode2D.Impulse);
                            }
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                          Destroy(DontCollideWithUser, 5f);
                        }
                      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PlanktonShoot>());
                      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<FFHeal>());
                      foreach (var Limbs2 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var g = ModAPI.CreateParticleEffect("Vapor", Limbs2.gameObject.transform.position);
                         g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
                          Limbs2.Damage(500f);
                        }
                        Destroy(goop);
                        Destroy(gameObject.GetComponent<FFHost>());
    }

    public IEnumerator goopanim()
        {
          goop = new GameObject("goop");
      goop.transform.SetParent(transform);
      goop.AddComponent<SpriteRenderer>();
      goop.GetComponent<SpriteRenderer>().sprite = Mod.goop;
      goop.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
      goop.transform.localScale = transform.localScale;
      goop.transform.position = transform.position;
      goop.transform.rotation = transform.rotation;
      goop.gameObject.AddComponent<StandFadeIN>();
      yield return new WaitForSeconds(0.2f);
      goop.GetComponent<SpriteRenderer>().sprite = Mod.goop2;
      yield return new WaitForSeconds(0.2f);
      goop.GetComponent<SpriteRenderer>().sprite = Mod.goop3;
      yield return new WaitForSeconds(0.2f);
      goop.GetComponent<SpriteRenderer>().sprite = Mod.goop4;
      yield return new WaitForSeconds(0.2f);
      Destroy(goop);
      yield return new WaitForSeconds(UnityEngine.Random.Range(5f, 7f));
      h = true;
      StartCoroutine(goopanim());
        }

    public void Start()
    {
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var g = ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                         g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("FFREGENJUICE"), 1f);
                        }
      audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<PlanktonShoot>();
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<FFHeal>();
      StartCoroutine(goopanim());
    }
  }
  public class PlanktonShoot : MonoBehaviour
  {
    public GameObject gun;
    public bool Enabled = false;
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

    public IEnumerator Shoot()
        {
          gun = new GameObject("gun");
      gun.transform.SetParent(transform);
      gun.AddComponent<SpriteRenderer>();
      gun.GetComponent<SpriteRenderer>().sprite = Mod.ffgun;
      gun.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
      gun.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
      gun.transform.localScale = transform.localScale;
      gun.transform.position = transform.position;
      gun.transform.rotation = transform.rotation;
      audioSource.PlayOneShot(Mod.ffshoot);
      GameObject qa = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                    qa.transform.position = gameObject.transform.position;
                                    qa.transform.eulerAngles = gameObject.transform.eulerAngles;
                                    qa.transform.eulerAngles += new Vector3(0, 0, 270);
                                    qa.GetComponent<BlasterboltBehaviour>().TemperatureTarget = -20f;
                                    qa.GetComponent<BlasterboltBehaviour>().createHitDecal = false;
                                    qa.GetComponent<BlasterboltBehaviour>().damage = 10f;
                                    qa.GetComponent<BlasterboltBehaviour>().Speed = 30f;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0f, 1f, 0.4f, 1f);
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.clear;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier += 0.1f;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.time = 0.05f;
                                    Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
                                    mat.SetTexture("_MainTex", Mod.ptrail);
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.material = mat;
                                    Destroy(qa.transform.Find("glow2").gameObject);
                                    yield return new WaitForSeconds(0.2f);
                                    GameObject qa2 = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                    qa2.transform.position = gameObject.transform.position;
                                    qa2.transform.eulerAngles = gameObject.transform.eulerAngles;
                                    qa2.transform.eulerAngles += new Vector3(0, 0, 270);
                                    qa2.GetComponent<BlasterboltBehaviour>().TemperatureTarget = -20f;
                                    qa2.GetComponent<BlasterboltBehaviour>().createHitDecal = false;
                                    qa2.GetComponent<BlasterboltBehaviour>().damage = 10f;
                                    qa2.GetComponent<BlasterboltBehaviour>().Speed = 30f;
                                    qa2.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0f, 1f, 0.4f, 1f);
                                    qa2.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.clear;
                                    qa2.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier += 0.1f;
                                    qa2.GetComponent<BlasterboltBehaviour>().Trail.time = 0.05f;
                                    qa2.GetComponent<BlasterboltBehaviour>().Trail.material = mat;
                                    Destroy(qa2.transform.Find("glow2").gameObject);
                                    yield return new WaitForSeconds(0.2f);
                                    GameObject qa3 = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                    qa3.transform.position = gameObject.transform.position;
                                    qa3.transform.eulerAngles = gameObject.transform.eulerAngles;
                                    qa3.transform.eulerAngles += new Vector3(0, 0, 270);
                                    qa3.GetComponent<BlasterboltBehaviour>().TemperatureTarget = -20f;
                                    qa3.GetComponent<BlasterboltBehaviour>().createHitDecal = false;
                                    qa3.GetComponent<BlasterboltBehaviour>().damage = 0f;
                                    qa3.GetComponent<BlasterboltBehaviour>().Speed = 30f;
                                    qa3.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0f, 1f, 0.4f, 1f);
                                    qa3.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.clear;
                                    qa3.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier += 0.1f;
                                    qa3.GetComponent<BlasterboltBehaviour>().Trail.time = 0.05f;
                                    qa3.GetComponent<BlasterboltBehaviour>().Trail.material = mat;
                                    Destroy(qa3.transform.Find("glow2").gameObject);
                                    yield return new WaitForSeconds(0.2f);
                                    gun.gameObject.AddComponent<StandFadeOUTg>();
                                    Enabled = false;
        }

    public void Use()
    {
      if (!Enabled)
      {
        Enabled = true;
        StartCoroutine(Shoot());
      }
    }
  }
}
