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
  public class IgnoreDimension : MonoBehaviour
  {

  }
    public class DimensionSwitcher : MonoBehaviour
    {
      public GameObject Canvas;
      public bool Main = true;
      public int rotation;
      public bool RotateCam = false;
      public bool LockCam = false;
      public GameObject Camera;
      public int SporeAmount = 180; 
      public GameObject flag;

      public void Update()
        {
            if (LockCam)
            {
              Camera.transform.eulerAngles = new Vector3(rotation, 0, rotation);
        }
        }

        public void Use()
        {
          Debug.Log("1");
          StartCoroutine(User());
        }

      public void Start()
      {
        Canvas = FindObjectOfType<Canvas>().gameObject;
        Camera = FindObjectOfType<Camera>().gameObject;
      }

      IEnumerator User()
      {
        if (Main)
        {
          flag = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>flag").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>flag"), flag);
          flag.gameObject.layer = 0;
          flag.transform.localScale *= 2f;
          flag.transform.position = new Vector3(gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.x, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.y + 2f, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.z);
          this.rotation = 0;
          LockCam = true;
            Canvas.SetActive(false);
            for (int i = 0; i < SporeAmount; i++)
        {
           this.rotation = this.rotation - 1;
           yield return new WaitForSeconds(0.008f);
        }
         var snow = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(false);
            snow.Fog = false;
            snow.Snow = true;
            snow.Floodlights = false;
            snow.Lightning_chance = 0f;
            MapConfig.Instance.ApplySettings(snow);
            Canvas.SetActive(true);
            for (int i = 0; i < SporeAmount; i++)
        {
           this.rotation = this.rotation - 1;
           yield return new WaitForSeconds(0.008f);
        }
        LockCam = false;
          Main = false;
          foreach (var item in FindObjectsOfType<PhysicalBehaviour>())
            {
              if (item.gameObject.layer != 11 && !item.gameObject.GetComponent<IgnoreDimension>())
              {
                Color newColor = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
                Color newStandColor = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value); 
                item.transform.root.gameObject.AddComponent<h>();
                var clone = Instantiate(item.transform.root.gameObject);
                clone.gameObject.AddComponent<d>();
                clone.transform.root.gameObject.name = item.transform.root.gameObject.name + ": Alternate Universe";
                if (item.transform.root.transform.localScale.x < 0)
                            {
                            clone.transform.localScale = new Vector3(-clone.transform.localScale.x, clone.transform.localScale.y, clone.transform.localScale.z);
                            }
                if (clone.gameObject.GetComponent<PersonBehaviour>())
                {
                  foreach (var Limbs in clone.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.GetComponent<SkinChanger>())
              {
                clone.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SkinChanger>().RandomSkin();
              }
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = newColor;
                          if (Limbs.gameObject.GetComponent<Summon>())
                          {
                            Limbs.gameObject.GetComponent<Summon>().StandColour = newStandColor;
                            Limbs.gameObject.GetComponent<Summon>().AU = true;
                          }
                          if (Limbs.transform.childCount > 0)
                    {
                        foreach (Transform child in Limbs.transform)
                        {
                            if (child.gameObject.GetComponent<SpriteRenderer>())
                            {
                                child.gameObject.GetComponent<SpriteRenderer>().color = newColor;
                            }
                        }
                    }
                        }
                }
                else
                {
                  clone.gameObject.GetComponent<SpriteRenderer>().color = newColor;
                   if (clone.transform.childCount > 0)
                    {
                        foreach (Transform child in clone.transform)
                        {
                            if (child.gameObject.GetComponent<SpriteRenderer>())
                            {
                                child.gameObject.GetComponent<SpriteRenderer>().color = newColor;
                            }
                        }
                    }
                }
                item.transform.root.gameObject.SetActive(false);
              }
            }
            for (int i = 0; i < SporeAmount; i++)
        {
           this.rotation = this.rotation - 1;
           yield return new WaitForSeconds(0.008f);
        }
        }
        else
        {
          this.rotation = 0;
          LockCam = true;
            Canvas.SetActive(false);
            for (int i = 0; i < SporeAmount; i++)
        {
           this.rotation = this.rotation - 1;
           yield return new WaitForSeconds(0.008f);
        }
         var snow = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(false);
            snow.Fog = false;
            snow.Floodlights = true;
            snow.Snow = false;
            snow.Lightning_chance = 0f;
            MapConfig.Instance.ApplySettings(snow);
            Canvas.SetActive(true);
            for (int i = 0; i < SporeAmount; i++)
        {
           this.rotation = this.rotation - 1;
           yield return new WaitForSeconds(0.008f);
        }
        LockCam = false;
          Main = true;
          foreach (var item in Global.main.PhysicalObjectsInWorld)
            {
              if (item.transform.root.gameObject.GetComponent<h>())
              {
              item.transform.root.gameObject.SetActive(true);
              var cols = item.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                        foreach (var col1 in cols)
                        {
                            foreach (var col2 in cols)
                            {
                                Physics2D.IgnoreCollision(col1, col2);
                            }
                        }
              }
            }
            foreach (var item in FindObjectsOfType<d>())
            {
              UnityEngine.Object.Destroy(item.gameObject);
            }
        }
      }
    }
    public class h : MonoBehaviour
    {

    }
    public class d : MonoBehaviour
    {

    }
    public class Remover : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.transform.root.gameObject.GetComponent<d>())
          {
            Destroy(other.transform.root.gameObject.GetComponent<d>());
          }
    }
    }
    public class D4C : MonoBehaviour
    {
        public bool Active = false;
        public GameObject Canvas;
        public GameObject human;
        public AudioClip ha = Mod.d4c;
        public AudioSource audioSource;
        public GameObject Camera;
        public GameObject decoy;
        public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public GameObject flag;
      public int repeat = 25;
      public float Opacity = 1f;
      public int SporeAmount = 180;
      public int rotation;
      public bool RotateCam = false;
      public LightSprite ScreenLight;

        IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.04f);
        }
        }

        public void Update()
        {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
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
        Canvas = FindObjectOfType<Canvas>().gameObject;
        Camera = FindObjectOfType<Camera>().gameObject;
        speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 3;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = new Color(0f, 0.7f, 1f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                ScreenLight = ModAPI.CreateLight(transform, new Color(0f, 0.7f, 1f, 1));

        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 150f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
      }

        public void Use()
        {
            if (!Active)
            {
                    var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                        {
                            Active = true;
                            human = cast.transform.root.gameObject;
                        StartCoroutine(OoglyBoogly());
                        }
                    }
                    }
        }

        public IEnumerator OoglyBoogly() 
        {
          StartCoroutine(namefade());
        decoy = GameObject.Instantiate(human);
        decoy.transform.position = transform.position;
        foreach (var Limbs in decoy.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<ExplosiveBehaviour>();
                          Limbs.gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
                          Limbs.gameObject.GetComponent<ExplosiveBehaviour>().Delay = 10f;
                        }
         foreach (var Limbs in human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          foreach (var Limbs2 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWit2hUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWit2hUser.NoCollideSetA = Limbs2.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWit2hUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                          if (human.transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-Limbs.gameObject.transform.right * 0.1f, ForceMode2D.Impulse);
                              foreach (var Limbs2 in decoy.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs2.gameObject.GetComponent<Rigidbody2D>().AddForce(Limbs2.gameObject.transform.right * 0.1f, ForceMode2D.Impulse);
                        }
                            }
                            else
                            {
                               Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(Limbs.gameObject.transform.right * 0.1f, ForceMode2D.Impulse);
                               foreach (var Limbs2 in decoy.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs2.gameObject.GetComponent<Rigidbody2D>().AddForce(-Limbs2.gameObject.transform.right * 0.1f, ForceMode2D.Impulse);
                        }
                            }
                        }
                if (transform.root.transform.localScale.x < 0)
                            {
                              decoy.transform.position = human.transform.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                            }
                            yield return new WaitForSeconds(0.07f);
                            Active = false;
        }

        public void UseContinuous(ActivationPropagation prop)
        {

        }
    }
}
