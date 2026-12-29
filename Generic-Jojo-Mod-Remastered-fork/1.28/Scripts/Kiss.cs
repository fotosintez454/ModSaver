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
  public class Kiss : MonoBehaviour
  {
    public bool Kissed = false;
    public GameObject ToKiss;
    public bool Sticker = false;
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
          if (other.gameObject.layer == 9 && !other.gameObject.GetComponent<Kissed>())
          {
            if (!Kissed)
            {
              Kissed = true;
              ToKiss = other.gameObject;
            }
          }
        }

        public void Use()
        {
          if (Kissed && !Sticker)
          {
            Sticker = true;
            audioSource.PlayOneShot(Mod.stick);
            ToKiss.gameObject.AddComponent<Kissed>();
          }
          else
          {
            if (Kissed && Sticker)
            {
              audioSource.PlayOneShot(Mod.peel);
              UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
                                                UnityEngine.Object effect = (UnityEngine.Object)null;
                                                foreach(UnityEngine.Object prefab in prefabs)
                                              {
                                                if(prefab.name == "SpawnParticles")
                                              {
                                                effect = prefab;
                                                break;
                                              }
                                              }
                                                GameObject p = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 15f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = -0.3f;
                                                p.GetComponent<DeleteAfterTime>().Life = 1f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f, 0.1f);
                                                ToKiss.gameObject.AddComponent<TrailRenderer>();
        ToKiss.gameObject.GetComponent<TrailRenderer>().startWidth = 0.3f;
        ToKiss.gameObject.GetComponent<TrailRenderer>().endWidth = 0.1f;
        ToKiss.gameObject.GetComponent<TrailRenderer>().time = 0.8f;
        ToKiss.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 0.3f, 0.6f, 0.1f);
        ToKiss.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
        ToKiss.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
        ToKiss.gameObject.GetComponent<TrailRenderer>().sortingOrder = ToKiss.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
              ToKiss.gameObject.GetComponent<Kissed>().Move = true;
              Sticker = false;
              Kissed = false;
              ToKiss = null;
            }
          }
        }
  }
  public class Kissed : MonoBehaviour
  {
    public GameObject bombicon;
    public GameObject Clone;
    public bool Move = false;
    public GameObject p = FindObjectOfType<Global>().gameObject;
    public float sped = 30f;

    public void Update()
        {
            bombicon.transform.position = transform.position;
            bombicon.transform.rotation = transform.rotation;
            
            if (Move && !p.GetComponent<Global>().Paused)
            {
              sped += 0.25f;
              var DontCollideWithArm2 = gameObject.AddComponent<NoCollide>();
                DontCollideWithArm2.NoCollideSetA = Clone.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithArm2.NoCollideSetB = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
              float step = sped * Time.deltaTime;
              transform.position = Vector2.MoveTowards(transform.position, Clone.transform.position, step);
              if (transform.position.x == Clone.transform.position.x || Clone.transform.position.x == transform.position.x || transform.position.y == Clone.transform.position.y || Clone.transform.position.y == transform.position.y)
              {
                gameObject.AddComponent<ExplosiveBehaviour>();
         gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
         gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 128;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentForce = 1;
         gameObject.GetComponent<ExplosiveBehaviour>().Range = 4;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 0.2f;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 0.8f;
         ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
          Destroy(Clone, 0.5f);
          Destroy(bombicon);
          Destroy(gameObject, 0.5f);
              }
            }
        }

    
    public void Start()
        {
        bombicon = new GameObject("bombicon");
        bombicon.transform.SetParent(transform);
        bombicon.gameObject.AddComponent<SpriteRenderer>();
        bombicon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.KissIcon;
        bombicon.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        bombicon.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        Clone = GameObject.Instantiate(ModAPI.FindSpawnable(gameObject.name).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(gameObject.name), Clone);
        Clone.transform.position = transform.position;
        UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
                                                UnityEngine.Object effect = (UnityEngine.Object)null;
                                                foreach(UnityEngine.Object prefab in prefabs)
                                              {
                                                if(prefab.name == "SpawnParticles")
                                              {
                                                effect = prefab;
                                                break;
                                              }
                                              }
                                                GameObject p = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 15f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = -0.3f;
                                                p.GetComponent<DeleteAfterTime>().Life = 1f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f, 0.1f);
        }
  }
}
