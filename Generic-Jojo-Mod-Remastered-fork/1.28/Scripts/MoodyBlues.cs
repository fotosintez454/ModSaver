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
  public class MoodyBlues : MonoBehaviour
  {
    public GameObject clone;
    public AudioSource audioSource;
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
        var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                      ModAPI.Notify(cast.transform.root.gameObject.name);
                        clone = GameObject.Instantiate(cast.transform.root.gameObject);
                        CatalogBehaviour.PerformMod(cast.transform.root.gameObject.name, clone);
                        clone.transform.position = transform.position;
                        clone.transform.localScale = transform.root.transform.localScale;
                        clone.gameObject.AddComponent<RewindTimer>();
                        clone.gameObject.GetComponent<RewindTimer>().blue = gameObject;
                        Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<StandAura>());
                        audioSource.PlayOneShot(Mod.blues);
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.layer = 0;
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          Limbs.gameObject.AddComponent<FreezeBehaviour>();
                        }

    }
  }
  public class RewindTimer : MonoBehaviour
  {
    public GameObject blue;
    public GameObject Aura;

          public void Update()
          {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>())
            {
              Aura.transform.position = new Vector3(gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position.x, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position.y - 1.8f, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position.z);
            }
            else
            {
              Aura.transform.position = new Vector3(transform.position.x, transform.position.y - 1.8f, transform.position.z);
            }
              Aura.transform.eulerAngles = new Vector3(0, 0, 0);
              Aura.transform.Find("smoke").gameObject.GetComponent<ParticleSystem>().Play();
          }

    IEnumerator timer()
        {
            yield return new WaitForSeconds(15f);
            foreach (var Limbs in blue.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.layer = 9;
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                          Destroy(Limbs.gameObject.GetComponent<FreezeBehaviour>());
                        }
                        blue.transform.root.gameObject.transform.position = transform.position;
                        blue.gameObject.GetComponent<MoodyBlues>().clone = null;
                        Destroy(transform.gameObject);
        }

    public void Start()
    {
            Aura = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab);
                        Aura.gameObject.layer = 0;
                        Aura.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                        var l = Aura.transform.Find("smoke");
                        l.GetComponent<ParticleSystem>().playbackSpeed = 2f;
          l.GetComponent<ParticleSystem>().gravityModifier = 0f;
          l.GetComponent<ParticleSystem>().startSpeed = 2f;
          l.GetComponent<ParticleSystem>().startSize = 10f;
          l.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0.5f, 0.005f);
          l.GetComponent<ParticleSystem>().emissionRate = 25f;
      StartCoroutine(timer());
    }


  }
  }
