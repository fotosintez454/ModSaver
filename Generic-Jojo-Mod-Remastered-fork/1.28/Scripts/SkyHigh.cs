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
    public class SkySummon : MonoBehaviour
    {
      public string StandName;
      public GameObject Stand;
      public bool Active = false;
      public AudioClip StandSummon = Mod.StandSummon;
      public AudioClip StandRetract = Mod.StandRetract;
      public AudioSource audioSource;
      public bool Enabled;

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
        if (!Active)
        {
          Active = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
          Stand.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.skyhigh;
          Stand.gameObject.FixColliders();
          gameObject.AddComponent<ArmStandAura>();
          gameObject.GetComponent<ArmStandAura>().GeneralColour = Color.magenta;
          Stand.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
          Stand.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
          Stand.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1; 
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                            audioSource.PlayOneShot(StandSummon);
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.gameObject.AddComponent<RodControl>();
                        Stand.gameObject.layer = 10;
                        Stand.gameObject.GetComponent<RodControl>().par = gameObject;
                        Stand.transform.rotation = transform.rotation;
                          Stand.gameObject.AddComponent<StandFadeIN>();
                          var DontCollideWithUser = Stand.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Stand.gameObject.GetComponentsInChildren<Collider2D>();
                           Stand.gameObject.AddComponent<FixedJoint2D>();
                           Stand.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
        }
        else
        {
          Active = false;
          audioSource.PlayOneShot(StandRetract);
          Destroy(gameObject.GetComponent<ArmStandAura>());
                    Destroy(transform.root.gameObject.transform.Find("aura").gameObject);
                    Destroy(transform.Find("ModLightPrefab(Clone)").gameObject);
          Stand.gameObject.AddComponent<StandFadeOUT>();
                        Stand = null;
        }
    }
    }
    public class rod : MonoBehaviour
    {
      private Vector2 GetHitPoint(Collider2D coll) => gameObject.GetComponent<Collider2D>().ClosestPoint(coll.ClosestPoint((Vector2) this.transform.position));
      public void Start()
      {
        gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
        gameObject.AddComponent<TrailRenderer>();
        gameObject.GetComponent<TrailRenderer>().startWidth = 0.06f;
        gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
        gameObject.GetComponent<TrailRenderer>().time = 1.3f;
        gameObject.GetComponent<TrailRenderer>().startColor = new Color(0.6f, 0f, 1f, 0.06f);
        gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
        gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
        gameObject.GetComponent<TrailRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
      }
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && !other.gameObject.GetComponent<rod>())
          {
            Vector3 hitPoint = (Vector3) GetHitPoint(other.transform.gameObject.GetComponent<Collider2D>());
                      Vector3 normalized = (transform.position - hitPoint).normalized;
                      other.transform.gameObject.GetComponent<PhysicalBehaviour>().BroadcastMessage("Shot", (object) new Shot((Vector2) normalized, (Vector2) hitPoint, 40f, false), SendMessageOptions.DontRequireReceiver);
                      Destroy(gameObject);
          }
        }
    }
    public class RodControl : MonoBehaviour
    {
      public GameObject par;
      public bool Enabled = false;
      public float multi;
      public AudioSource audioSource;
      public AudioSource audioSource2;

      public void Start()
      {
         StartCoroutine(CreateRods());
         audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 0.8f;
    audioSource2 = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource2.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource2,false);
    audioSource2.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource2.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource2.spatialBlend = 1;
    audioSource2.volume = 0.6f;
    audioSource2.loop = true;
    audioSource2.clip = Mod.skyloop;
      }

      public IEnumerator CreateRods()
      {
        GameObject rod1 = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
        rod1.gameObject.AddComponent<rod>();
        rod1.gameObject.transform.position = par.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.right * 0.6f + Vector3.up * UnityEngine.Random.Range(-0.2f, 0.5f);
        rod1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.rod;
        rod1.gameObject.FixColliders();
        rod1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
        rod1.gameObject.AddComponent<StandFadeIN>();
        foreach (var limbs in par.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var wa = limbs.gameObject.AddComponent<NoCollide>();
                        wa.NoCollideSetA = rod1.GetComponentsInChildren<Collider2D>();
                        wa.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
        yield return new WaitForSeconds(0.1f);
        GameObject rod2 = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
        rod2.gameObject.AddComponent<rod>();
        rod2.gameObject.transform.position = par.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.right * 0.8f + Vector3.up * UnityEngine.Random.Range(-0.2f, 0.5f);
        rod2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.rod;
        rod2.gameObject.FixColliders();
        rod2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
        rod2.gameObject.AddComponent<StandFadeIN>();
        foreach (var limbs in par.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var wa = limbs.gameObject.AddComponent<NoCollide>();
                        wa.NoCollideSetA = rod2.GetComponentsInChildren<Collider2D>();
                        wa.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
        yield return new WaitForSeconds(0.1f);
        GameObject rod3 = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
        rod3.gameObject.AddComponent<rod>();
        rod3.gameObject.transform.position = par.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + -Vector3.right * 0.6f + Vector3.up * UnityEngine.Random.Range(-0.2f, 0.5f);
        rod3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.rod;
        rod3.gameObject.FixColliders();
        rod3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
        rod3.gameObject.AddComponent<StandFadeIN>();
        foreach (var limbs in par.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var wa = limbs.gameObject.AddComponent<NoCollide>();
                        wa.NoCollideSetA = rod3.GetComponentsInChildren<Collider2D>();
                        wa.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
        yield return new WaitForSeconds(0.1f);
        GameObject rod4 = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
        rod4.gameObject.AddComponent<rod>();
        rod4.gameObject.transform.position = par.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + -Vector3.right * 0.8f + Vector3.up * UnityEngine.Random.Range(-0.2f, 0.5f);
        rod4.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.rod;
        rod4.gameObject.FixColliders();
        rod4.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
        rod4.gameObject.AddComponent<StandFadeIN>();
        foreach (var limbs in par.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var wa = limbs.gameObject.AddComponent<NoCollide>();
                        wa.NoCollideSetA = rod4.GetComponentsInChildren<Collider2D>();
                        wa.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        var wa1 = rod1.gameObject.AddComponent<NoCollide>();
                        wa1.NoCollideSetA = rod2.GetComponentsInChildren<Collider2D>();
                        wa1.NoCollideSetB = rod1.gameObject.GetComponentsInChildren<Collider2D>();
                        var wa2 = rod3.gameObject.AddComponent<NoCollide>();
                        wa2.NoCollideSetA = rod2.GetComponentsInChildren<Collider2D>();
                        wa2.NoCollideSetB = rod3.gameObject.GetComponentsInChildren<Collider2D>();
                        var wa3 = rod4.gameObject.AddComponent<NoCollide>();
                        wa3.NoCollideSetA = rod2.GetComponentsInChildren<Collider2D>();
                        wa3.NoCollideSetB = rod4.gameObject.GetComponentsInChildren<Collider2D>();
                        var wa4 = rod1.gameObject.AddComponent<NoCollide>();
                        wa4.NoCollideSetA = rod3.GetComponentsInChildren<Collider2D>();
                        wa4.NoCollideSetB = rod1.gameObject.GetComponentsInChildren<Collider2D>();
                        var wa5 = rod1.gameObject.AddComponent<NoCollide>();
                        wa5.NoCollideSetA = rod4.GetComponentsInChildren<Collider2D>();
                        wa5.NoCollideSetB = rod1.gameObject.GetComponentsInChildren<Collider2D>();
                        var wa6 = rod3.gameObject.AddComponent<NoCollide>();
                        wa6.NoCollideSetA = rod4.GetComponentsInChildren<Collider2D>();
                        wa6.NoCollideSetB = rod3.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(rod1, 20f);
                        Destroy(rod2, 20f);
                        Destroy(rod3, 20f);
                        Destroy(rod4, 20f);
                        yield return new WaitForSeconds(10f);
                        StartCoroutine(CreateRods());
      }

      public void Use()
      {
        audioSource.PlayOneShot(Mod.skystart);
        foreach (var item in GameObject.FindObjectsOfType<rod>())
                    {
                      item.gameObject.GetComponent<Rigidbody2D>().velocity *= 0f;
                      multi = 1f;
                    }
      }


      public void UseContinuous()
      {
          multi += 0.006f;
        foreach (var item in GameObject.FindObjectsOfType<rod>())
                    {
                      if (!item.gameObject.GetComponent<FreezeBehaviour>())
                      {
                        item.transform.rotation = par.transform.rotation;
        item.gameObject.GetComponent<Rigidbody2D>().AddForce(-par.transform.up * 0.0004f * multi, ForceMode2D.Impulse);
                      }
                    }
      }
    }
}
