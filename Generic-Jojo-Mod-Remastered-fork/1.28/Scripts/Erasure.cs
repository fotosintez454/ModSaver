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
    public class Erasure : MonoBehaviour
    {
      public AudioClip Erase = Mod.Erase;
      public AudioSource audioSource;
      public bool TeleportType;
      public Texture2D trail = Mod.trail;

      private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
  }

      public void Start()
      {
        var trailrenderer = gameObject.AddComponent<TrailRenderer>();
        trailrenderer.startWidth = 0.1f;
        trailrenderer.endWidth = 1f;
        trailrenderer.time = 0.3f;
        trailrenderer.startColor = new Color32(255, 255, 255, 10);
        trailrenderer.endColor = new Color32(255, 255, 255, 5);
        Material mat = new Material(ModAPI.FindMaterial("VeryBright"));
        mat.SetTexture("_MainTex", trail);
        trailrenderer.material = mat;
        trailrenderer.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
      }
      public void Use()
      {
          audioSource.PlayOneShot(Erase);
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.up * 21f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.up * 21f, ForceMode2D.Impulse);
                            }
                        }
      }
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            var e = ModAPI.CreateParticleEffect("BigZap", other.gameObject.transform.position);
                e.GetComponent<ParticleSystem>().startColor = new Color(0f, 35f, 100f);
                other.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
            audioSource.PlayOneShot(Erase);
          }
        }
    }
    public class rErasure : MonoBehaviour
    {
      public AudioClip rErase = Mod.rErase;
      public AudioSource audioSource;
      public bool TeleportType;
      public Texture2D trail = Mod.rtrail;

      private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
  }

      public void Start()
      {
        var trailrenderer = gameObject.AddComponent<TrailRenderer>();
        trailrenderer.startWidth = 0.1f;
        trailrenderer.endWidth = 1f;
        trailrenderer.time = 0.6f;
        trailrenderer.startColor = new Color32(255, 255, 255, 15);
        trailrenderer.endColor = new Color32(255, 255, 255, 10);
        Material mat = new Material(ModAPI.FindMaterial("VeryBright"));
        mat.SetTexture("_MainTex", trail);
        trailrenderer.material = mat;
        trailrenderer.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
      }

      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            if (!other.gameObject.GetComponent<InVoid>())
            {
              if (!transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>().InVoid)
              {
            var e = ModAPI.CreateParticleEffect("Disintegration", other.gameObject.transform.position);
                e.GetComponent<ParticleSystem>().startColor = new Color(100f, 35f, 100f);
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                  foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<InVoid>();
                        }
                }
                else
                {
                  other.gameObject.AddComponent<InVoid>();
                }
              }
            }
            else
            {
              if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>().InVoid)
              {
                var e = ModAPI.CreateParticleEffect("Disintegration", other.gameObject.transform.position);
                e.GetComponent<ParticleSystem>().startColor = new Color(100f, 35f, 100f);
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                  foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(Limbs.gameObject.GetComponent<InVoid>());
                        }
                }
                else
                {
              Destroy(other.gameObject.GetComponent<InVoid>());
                }
              }
            }
          }
        }
    }
    public class VoidSwitcher : MonoBehaviour
    {
      public bool InVoid = false;
      public LightSprite ScreenLight;
      public float anim = 50f;

      public void Start()
      {
        ScreenLight = ModAPI.CreateLight(transform, new Color(0.3f, 0.1f, 0.3f, 1));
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

      public void Use()
      {
        if (!InVoid)
        {
          StartCoroutine(animt());
          InVoid = true;
          var snow2 = MapConfig.Instance.Settings.ShallowClone();
            snow2.Floodlights = false;
            snow2.Fog = true;
            snow2.Snow = true;
            snow2.Ambient_temperature = 6f;
            MapConfig.Instance.ApplySettings(snow2);
          foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
            {
              if (item.gameObject.GetComponent<PhysicalBehaviour>() && !item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>() && !item.gameObject.GetComponent<IgnoreVoid>())
              {
              if (!item.gameObject.GetComponent<InVoid>())
              {
          item.GetComponent<SpriteRenderer>().enabled = false;
          item.gameObject.layer = 0;
          item.gameObject.AddComponent<FreezeBehaviour>();
              }
              else
              {
                item.gameObject.GetComponent<InVoid>().Void = true;
              }
            }
            }
        }
        else
        {
          var snow = MapConfig.Instance.Settings.ShallowClone();
            snow.Floodlights = true;
            snow.Fog = false;
            snow.Snow = false;
            snow.Ambient_temperature = 19f;
            MapConfig.Instance.ApplySettings(snow);
            ScreenLight.Radius = 150f;
          ScreenLight.Brightness = 5f;
            StartCoroutine(animt2());
          InVoid = false;
          foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
            {
              if (item.gameObject.GetComponent<PhysicalBehaviour>() && !item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>() && !item.gameObject.GetComponent<IgnoreVoid>())
              {
              if (!item.gameObject.GetComponent<InVoid>())
              {
          item.gameObject.GetComponent<SpriteRenderer>().enabled = true;
          item.gameObject.layer = 9;
          var g = item.gameObject.GetComponent<FreezeBehaviour>();
            Destroy(g);
              }
              else
              {
                item.gameObject.GetComponent<InVoid>().Void = false;
                item.gameObject.AddComponent<FreezeBehaviour>();
              }
            }
            }
        }
      }
    }
    public class InVoid : MonoBehaviour
    {
      public bool Void = false;

      public void Start()
      {
        gameObject.AddComponent<FreezeBehaviour>();
      }

      public void Exit()
      {
        Void = false;
      }

      public void Update()
      {
        if (!Void)
        {
          if (gameObject.GetComponent<LimbBehaviour>())
          {
            gameObject.GetComponent<LimbBehaviour>().Health -= 0.0000000001f;
            gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.RottenProgress += 0.00005f;
          }
          gameObject.GetComponent<SpriteRenderer>().enabled = false;
          gameObject.layer = 0;
        }
        else
        {
          if (gameObject.GetComponent<LimbBehaviour>())
          {
            gameObject.GetComponent<LimbBehaviour>().Health -= 0.0000000001f;
            gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.RottenProgress += 0.00009f;
          }
          gameObject.GetComponent<SpriteRenderer>().enabled = true;
          gameObject.layer = 9;
          if (gameObject.GetComponent<FreezeBehaviour>())
          {
            Destroy(gameObject.GetComponent<FreezeBehaviour>());
          }
        }
      }
    }
    public class IgnoreVoid : MonoBehaviour
    {

    }
    public class BallErasure : MonoBehaviour
    {
      public GameObject BlackHole;
      public bool Enabled = false;
      public LightSprite ScreenLight;
      public Texture2D trail = Mod.ctrail;

      public void Use()
      {
          if (!Enabled)
          {
            Enabled = true;
             BlackHole = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
        BlackHole.transform.localScale *= 2f;
                ScreenLight = ModAPI.CreateLight(BlackHole.transform, new Color(0f, 1f, 0f, 1));
        ScreenLight.Brightness = -5000f;
        ScreenLight.Radius = 0.6f;
        ScreenLight.transform.SetParent(BlackHole.transform);
        BlackHole.layer = 9;
        BlackHole.GetComponent<SpriteRenderer>().color = Color.black;
        var trailrenderer = BlackHole.gameObject.AddComponent<TrailRenderer>();
        trailrenderer.startWidth = 2f;
        trailrenderer.endWidth = 2f;
        trailrenderer.time = 3f;
        trailrenderer.startColor = new Color32(255, 255, 255, 10);
        trailrenderer.endColor = new Color32(255, 255, 255, 5);
        Material mat = new Material(ModAPI.FindMaterial("VeryBright"));
        mat.SetTexture("_MainTex", trail);
        trailrenderer.material = mat;
        trailrenderer.sortingOrder = BlackHole.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
        BlackHole.transform.position = transform.position;
        BlackHole.AddComponent<blackhole>();
        BlackHole.GetComponent<PhysicalBehaviour>().MakeWeightless();
        if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Destroy(transform.root.gameObject);
    }
    else
    {
      foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.layer = 10;
                        }
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
      BlackHole.GetComponent<blackhole>().User = true;
      BlackHole.GetComponent<blackhole>().h = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;
    }
          }
      }
    }
    public class blackhole : MonoBehaviour
    {
      public bool User = false;
      public AudioClip Erase = Mod.Erase;
      public AudioSource audioSource;
      public GameObject h;

      private void Awake()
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
    if (User)
    {
      h.GetComponent<Summon>().Use();
      Destroy(transform.root.gameObject);
    }
    else
    {
      GameObject Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>cream").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>cream"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
  }

  public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            var e = ModAPI.CreateParticleEffect("BigZap", other.gameObject.transform.position);
                e.GetComponent<ParticleSystem>().startColor = new Color(0f, 35f, 100f);
                other.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
            audioSource.PlayOneShot(Erase);
          }
        }

    }
}
