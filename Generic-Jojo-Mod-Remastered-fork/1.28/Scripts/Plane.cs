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
    public class PlaneSummon : MonoBehaviour
  {
      public string StandName;
      public GameObject Stand;
      public bool Active = false;
      public AudioClip StandSummon = Mod.StandSummon;
      public AudioClip StandRetract = Mod.StandRetract;
      public AudioSource audioSource;
      public bool Enabled = false;
      public int Rotate = 220;
      public bool Left = false;
      public bool Rotating = false;
      public GameObject Target;
      public LightSprite Aura;
      public bool AuraThing = false;
      public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int repeat = 25;
      public float Opacity = 1f;

      private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Target>();
    Aura = ModAPI.CreateLight(transform, Color.red);
        Aura.Brightness = 0f;
        Aura.Radius = 14f;
        Aura.transform.SetParent(transform);
        speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
  }

  public void Update()
  {
      if (nameTag != null)
          {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.5f;
            nameTag.transform.rotation = speech.transform.rotation;
          }
          if (AuraThing)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                  Aura.Brightness = val * 23f;
                Aura.Radius = val * 15f;
                }
  }

  IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.1f);
        }
        }


    public void Use()
    {
        if (!Active)
        {
          Active = true;
          textComponent.alpha = 1f;
            textComponent.text = "AEROSMITH!";
          StartCoroutine(namefade());
          AuraThing = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>aerosmith").Prefab);
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                            if (transform.root.transform.localScale.x < 0)
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 0.1f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.up * 0.1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 0.1f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.up * 0.1f, ForceMode2D.Impulse);
                            }
                            audioSource.PlayOneShot(StandSummon);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>aerosmith"), Stand);
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.transform.rotation = transform.rotation;
                          Stand.gameObject.AddComponent<StandFadeIN>();
                          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Stand.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
        }
        else
        {
          Active = false;
          AuraThing = false;
          Aura.Brightness = 0f;
          audioSource.PlayOneShot(StandRetract);
          Stand.gameObject.AddComponent<StandFadeOUT>();
      }
    }
  }
}
