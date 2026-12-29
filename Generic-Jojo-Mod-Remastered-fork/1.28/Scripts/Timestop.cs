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

  public class timestopanim : MonoBehaviour
  {

    public float length;
    public GameObject follow;

    public void Update()
    {
      transform.position = follow.transform.position;
    }


    public void Start()
      {
         StartCoroutine(RRRRRRR());
      }

      public IEnumerator RRRRRRR() 
        {
          transform.root.localScale *= 0.8f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time1;

            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time2;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time3;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time4;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time5;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time6;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time7;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time8;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time9;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time10;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time11;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time12;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time13;
            yield return new WaitForSeconds(0.03f);
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time14;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time15;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time16;
            yield return new WaitForSeconds(0.03f);

            gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            yield return new WaitForSeconds(length);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time16;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time15;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time14;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time13;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time12;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time11;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time10;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time9;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time8;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time7;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time6;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time5;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time4;
            yield return new WaitForSeconds(0.03f);
            transform.root.localScale /= 1.25f;
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time3;
            yield return new WaitForSeconds(0.03f);
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time2;
            yield return new WaitForSeconds(0.03f);
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.time1;
            yield return new WaitForSeconds(0.03f);
            Destroy(gameObject);
        }

  }


    public class stopthbing : MonoBehaviour
    {
      public void Start()
      {
         StartCoroutine(RRRRRRR());
      }
      public IEnumerator RRRRRRR() 
        {
         Destroy(gameObject.GetComponent<FreezeBehaviour>());
            yield return new WaitForSeconds(0.1f);
            gameObject.GetOrAddComponent<FreezeBehaviour>();
            if (gameObject.GetComponent<LimbBehaviour>())
            {
              foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<stopthbing>());
                        }
            }
            Destroy(gameObject.GetComponent<stopthbing>());
        }
    }
    public class stopthbing2 : MonoBehaviour
    {
      public void Start()
      {
         StartCoroutine(RRRRRRR());
      }
      public void Update()
      {
        if (!Mod.TimeStopped)
        {
          Destroy(gameObject.GetComponent<FreezeBehaviour>());
          Destroy(gameObject.GetComponent<stopthbing2>());
        }
      }
      public IEnumerator RRRRRRR() 
        {
            yield return new WaitForSeconds(0.1f);
            gameObject.GetOrAddComponent<FreezeBehaviour>();
        }
    }
    public class Timestop : MonoBehaviour
    {
        public bool Enabled = false;
        public GameObject speech;
        public GameObject nameTag;
        public TextMeshPro textComponent;
        public AudioClip Tick = Mod.Tick;
        public AudioClip Stop = Mod.Stop;
        public AudioClip Resume = Mod.Resume;
        public AudioSource audioSource;
        public LightSprite ScreenLight;
        public Sprite ClockSprite = Mod.ClockSprite;
        public float Length = 7;
        public GameObject clock;
        public float anim = 50f;
        public GameObject p = FindObjectOfType<Global>().gameObject;
        public float LengthInRealTime;
        public bool AuraR = false;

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
        ScreenLight = ModAPI.CreateLight(transform, new Color(0.7f, 0.7f, 1f, 0.2f));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
        speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 4;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = Color.black;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                clock = new GameObject("Clock");
        clock.transform.SetParent(speech.transform);
        clock.gameObject.AddComponent<SpriteRenderer>();
        clock.gameObject.GetComponent<SpriteRenderer>().sprite = ClockSprite;
        clock.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
        clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
        }

        public void Update()
        {
          if (nameTag != null)
          {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
            clock.transform.position = speech.transform.position + Vector3.up * 0.75f;
            clock.transform.rotation = nameTag.transform.rotation;
          }
          if (AuraR)
          {
            ScreenLight.Color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value, 1f);
          }
        }

        public void Use()
        {
            if (!Enabled)
            {
              ScreenLight.Radius = 0f;
                StartCoroutine(animt());
                StartCoroutine(RRRRRRR());
                StartCoroutine(Ticke());
                StartCoroutine(Tge());
            ModAPI.CreateParticleEffect("HugeZap", this.transform.position);
            GameObject overlay = new GameObject("Overlay");
            overlay.gameObject.AddComponent<SpriteRenderer>();
        overlay.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.test;
        overlay.transform.position = transform.position;
        AuraR = true;
        overlay.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
        overlay.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
        overlay.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.6f);
        overlay.transform.localScale *= 100f;
        Destroy(overlay, Length);
            GameObject effect = new GameObject("effect");
            effect.gameObject.layer = 0;
            effect.gameObject.AddComponent<SpriteRenderer>();
            effect.gameObject.AddComponent<timestopanim>();
            effect.transform.position = transform.position;
            effect.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            effect.gameObject.GetComponent<timestopanim>().length = Length;
            effect.gameObject.GetComponent<timestopanim>().follow = transform.gameObject;
            foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (!item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>() && !item.gameObject.GetComponent<IgnoreTimestop>())
            {
               item.gameObject.AddComponent<Timestopped>();
               item.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
               item.gameObject.GetComponent<Timestopped>().Length = Length;
            }
            }
            effect.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            }
            else
            {
              ModAPI.CreateParticleEffect("HugeZap", this.transform.position);
            clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<touch>());
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<touch>());
            var sharp2 = ModAPI.FindPhysicalProperties("AndroidArmour");
          sharp2.Sharp = false;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp2;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp2;
            StartCoroutine(animt2());
            audioSource.PlayOneShot(Resume);
            textComponent.text = " ";
            this.Enabled = false;
            foreach (var item in GameObject.FindObjectsOfType<Timestopped>())
                    {
                      item.gameObject.GetComponent<Timestopped>().End();
                    }
            }
        }
        public IEnumerator Tge()
        {
          yield return new WaitForSeconds(0.5f);
          AuraR = false;
          ScreenLight.Color = new Color(0.7f, 0.7f, 1f, 0.2f);
        }
        public IEnumerator animt()
        {
          ScreenLight.Brightness = 2f;
          for (float i = 0f; i < anim; i++)
        {
          ScreenLight.Radius += 2f; 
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
        public IEnumerator Ticke()
        {
          if (Enabled)
          {
          Mod.TimeStopped = true;
          LengthInRealTime = Length;
          for (float i = 0f; i < Length; i++)
        {
          float g = Length - i;
          textComponent.text = g.ToString();
          audioSource.PlayOneShot(Tick);
          yield return new WaitForSeconds(1f);
          ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 0f;
          LengthInRealTime -= 1f;
        }
          }
        Mod.TimeStopped = false;
        }

        public void stop()
        {
          ModAPI.CreateParticleEffect("HugeZap", this.transform.position);
            clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<touch>());
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<touch>());
            var sharp2 = ModAPI.FindPhysicalProperties("AndroidArmour");
          sharp2.Sharp = false;
          foreach (var item in GameObject.FindObjectsOfType<Timestopped>())
                    {
                      item.gameObject.GetComponent<Timestopped>().End();
                    }
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp2;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp2;
            StartCoroutine(animt2());
            StopAllCoroutines();
            textComponent.text = " ";
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 0f;
            this.Enabled = false;
        }


        public IEnumerator RRRRRRR() 
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<touch>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<touch>();
          var sharp = ModAPI.FindPhysicalProperties("AndroidArmour");
          sharp.Sharp = true;
          sharp.SharpAxes = new[]
          {
                                  new SharpAxis(Vector2.down, 0f, 0.55f, false, true),
                              };
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;
          audioSource.PlayOneShot(Stop);
          clock.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            ScreenLight.Brightness = 5f;
            this.Enabled = true;
            yield return new WaitForSeconds(Length);
            ModAPI.CreateParticleEffect("HugeZap", this.transform.position);
            clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<touch>());
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<touch>());
            var sharp2 = ModAPI.FindPhysicalProperties("AndroidArmour");
          sharp2.Sharp = false;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp2;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp2;
            StartCoroutine(animt2());
            audioSource.PlayOneShot(Resume);
            textComponent.text = " ";
            this.Enabled = false;
        }
    }
    public class ClockControl : MonoBehaviour
    {
      public GameObject clock;
      public float clockn = 0f;

      public void Update()
      {
        if (clockn == 0f)
        {
          clock.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spr1;
        }
        else
        {
          if (clockn == 1f)
        {
           clock.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spr2;
        }
        else
        {
          if (clockn == 2f)
        {
           clock.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spr3;
        }
        else
        {
          if (clockn == 3f)
        {
           clock.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spr4;
        }
        if (clockn == 4f)
        {
           clock.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spr5;
        }
        }
        }
        }
      }

      public void Use()
      {
         if (clockn <= 2)
         {
           clockn += 1f;
           ModAPI.CreateParticleEffect("Spark", clock.transform.position);
         }
         else
         {
           clockn = 0f;
           ModAPI.CreateParticleEffect("Spark", clock.transform.position);
         }
      }
    }
    public class SprHead : MonoBehaviour
    {
      public GameObject clock;
      public AudioClip Stop = Mod.Stop;
      public AudioClip Resume = Mod.Resume;
      public bool Enabled = false;
      public bool REnabled = false;
      public AudioSource audioSource;
      public GameObject range;
      public bool SEnabled = false;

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


        public void Update()
        {
            if (!REnabled && clock.gameObject.GetComponent<SpriteRenderer>().sprite == Mod.spr3)
            {
                StartCoroutine(RRRRRRR());
            }
        }

        public IEnumerator RRRRRRR() 
        {
            var g = ModAPI.CreateParticleEffect("Flash", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f);
            REnabled = true;
            foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (item.gameObject.GetComponent<RewindTime>())
            {
                Destroy(item.gameObject.GetComponent<RewindTime>());
            }
            if (!item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>() && item.transform.root.gameObject != transform.root.gameObject)
            {
              if (transform.root.gameObject.GetComponent<StandToUser>())
              {
                  if (item.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject)
                  {
                    item.gameObject.AddComponent<RewindTime>();
                  }
              }
              else
              {
                item.gameObject.AddComponent<RewindTime>();
              }
            }
                    }
                               yield return new WaitForSeconds(10f);
                    REnabled = false;
        }


      public void Use()
      {
        if (clock.gameObject.GetComponent<SpriteRenderer>().sprite == Mod.spr2)
        {
          if (!Enabled)
          {
            Enabled = true;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<touch>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<touch>();
          ModAPI.CreateParticleEffect("HugeZap", transform.position);
          audioSource.PlayOneShot(Stop);
          range.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.sbubble;
          range.gameObject.AddComponent<HueShifter>();
          var sharp = ModAPI.FindPhysicalProperties("AndroidArmour");
          sharp.Sharp = true;
          sharp.SharpAxes = new[]
          {
                                  new SharpAxis(Vector2.down, 0f, 0.55f, false, true),
                              };
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;
            foreach (var item in GameObject.FindObjectsOfType<InSprField>())
                    {
            if (!item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>() && !item.gameObject.GetComponent<IgnoreTimestop>())
            {
               item.gameObject.AddComponent<OHTimestopped>();
            }
            }
          }
          else
          {
            Enabled = false;
            ModAPI.CreateParticleEffect("HugeZap", transform.position);
            Destroy(range.gameObject.GetComponent<HueShifter>());
            range.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.grange;
            range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, 0.1f);
             audioSource.PlayOneShot(Resume);
             var sharp2 = ModAPI.FindPhysicalProperties("AndroidArmour");
          sharp2.Sharp = false;
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<touch>());
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<touch>());
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp2;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp2;
            foreach (var item in GameObject.FindObjectsOfType<OHTimestopped>())
                    {
               item.gameObject.GetComponent<OHTimestopped>().Remove();
                   }
          }
      }
      else
      {
        if (clock.gameObject.GetComponent<SpriteRenderer>().sprite == Mod.spr3)
        {
          var g = ModAPI.CreateParticleEffect("Spark", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f);
            foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (item.gameObject.GetComponent<RewindTime>())
            {
                item.gameObject.GetComponent<RewindTime>().Reverse();
            }
        }
        }
        else
        {
          if (clock.gameObject.GetComponent<SpriteRenderer>().sprite == Mod.spr4)
          {
            if (!SEnabled)
            {
              SEnabled = true;
              var g = ModAPI.CreateParticleEffect("Spark", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f);
                foreach (var item in GameObject.FindObjectsOfType<InSprField>())
                    {
                      item.Slow = true;
                    }
            }
            else
            {
              SEnabled = false;
              foreach (var item in GameObject.FindObjectsOfType<InSprField>())
                    {
                      item.Slow = false;
                    }
            }
          }
        }
      }
    }
    }
    public class GravControl : MonoBehaviour
    {
      public GameObject clock;
      public float multi;

      public void Use()
      {
        multi = 1f;
      }

      public void UseContinuous()
      {
        if (clock.gameObject.GetComponent<SpriteRenderer>().sprite == Mod.spr1)
        {
          multi += 0.05f;
        foreach (var item in GameObject.FindObjectsOfType<InSprField>())
                    {
                      if (item.gameObject.layer == 9 && !item.gameObject.GetComponent<FreezeBehaviour>())
                      {
        item.gameObject.GetComponent<Rigidbody2D>().AddForce(-transform.up * 0.05f * multi, ForceMode2D.Impulse);
                      }
                    }
        }
      }
    }
    public class SprTimestop : MonoBehaviour
    {
      public LightSprite ScreenLight;
            public float anim = 50f;
            public GameObject range;
            public bool Enabled = false;
            public Sprite rangesprite = Mod.grange;
            public AudioSource audioSource;
            public GameObject clock;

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
                ScreenLight = ModAPI.CreateLight(transform, new Color(0.6f, 0f, 1f, 1f));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
        clock = new GameObject("clock");
        clock.transform.SetParent(transform);
        clock.gameObject.AddComponent<SpriteRenderer>();
        clock.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spr1;
        clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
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
          ScreenLight.Brightness = 10f;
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
          clock.transform.position = transform.position + Vector3.up * 1.2f;
          clock.transform.eulerAngles = new Vector3(0, 0, 0);
            if (range != null)
            {
                range.transform.position = transform.position;
            }
        }

            public void Use()
            {
                if (!Enabled)
                {
                  audioSource.PlayOneShot(Mod.sprstart);
                    Enabled = true;
                ScreenLight.Radius = 0f;
                range = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                range.transform.SetParent(transform);
                clock.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                range.transform.localScale *= 20f;
                range.gameObject.GetComponent<SpriteRenderer>().sprite = rangesprite;
                range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, 0.1f);
                range.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                range.gameObject.AddComponent<SprField>();
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<ClockControl>();
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<GravControl>();
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GravControl>().clock = clock;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<ClockControl>().clock = clock;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<SprHead>();
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SprHead>().clock = clock;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SprHead>().range = range;
                StartCoroutine(animt());
                }
                else
                {
                    Enabled = false;
                    foreach (var item in FindObjectsOfType<InSprField>())
                    {
              item.gameObject.GetComponent<InSprField>().End();
                     }
                    Destroy(range);
                    range = null;
                    StartCoroutine(animt2());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<ClockControl>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GravControl>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SprHead>());
                    clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                }
            }
        }
    public class SprField : MonoBehaviour
    {
      public void OnTriggerExit(Collider2D other)
          {
            if (other.gameObject.GetComponent<InSprField>());
            {
              other.gameObject.GetComponent<InSprField>().End();
              other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
            }
          }

            public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.transform.root.gameObject != transform.root.gameObject)
            {
              if (transform.root.gameObject.GetComponent<StandToUser>())
              {

              if (other.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User)
              {

              if (!other.gameObject.GetComponent<InSprField>() && !other.gameObject.GetComponent<FreezeBehaviour>() && other.gameObject.GetComponent<PhysicalBehaviour>())
              {
                other.gameObject.AddComponent<InSprField>();
              }
              else
              {
                other.gameObject.GetComponent<InSprField>().End();
              }

              }

              }
              else
              {
                if (!other.gameObject.GetComponent<InSprField>())
              {
                other.gameObject.AddComponent<InSprField>();
              }
              else
              {
                other.gameObject.GetComponent<InSprField>().End();
              }
              }
            }
        }
    }
    public class InSprField : MonoBehaviour
        {
          public LightSprite ScreenLight;
          public bool Slow = false;

           public void End()
  {
    ScreenLight.Brightness = 0f;
    ScreenLight.Radius = 0f;
    Destroy(ScreenLight);
    Destroy(gameObject.GetComponent<InSprField>());
  }

  public void Update()
  {
    float val = Mathf.Clamp01((Mathf.Sin(Time.time * 3f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 5f;
                ScreenLight.Radius = val * 5f;
                if (Slow)
                {
      float x1 = gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.4f;
      float y1 = gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.4f;
      Vector2 vel = new Vector2(x1, y1);
      gameObject.GetComponent<Rigidbody2D>().velocity = vel;
                }
  }

          public void Start()
    {
      ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 0f, 1f, 0.1f));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 10f;
        ScreenLight.transform.SetParent(gameObject.transform);
    }
        }
    public class IgnoreOHTimestop : MonoBehaviour
    {

    }
    public class OHTimestopped : MonoBehaviour
    {
      public void Start()
      {
        gameObject.AddComponent<FreezeBehaviour>();
      }

      public void Remove()
      {
        Destroy(gameObject.GetComponent<FreezeBehaviour>());
        Destroy(gameObject.GetComponent<OHTimestopped>());
      }
    }
    public class OHTimestop : MonoBehaviour
    {
        public bool Enabled = false;
        public GameObject speech;
        public AudioClip Tick = Mod.Tick;
        public AudioClip Stop = Mod.Stop;
        public AudioClip Resume = Mod.Resume;
        public AudioSource audioSource;
        public LightSprite ScreenLight;
        public Sprite ClockSprite = Mod.OHClock;
        public GameObject clock;
        public float anim = 50f;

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
        ScreenLight = ModAPI.CreateLight(transform, new Color(1.5f, 1f, 2f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
        speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
                clock = new GameObject("Clock");
        clock.transform.SetParent(speech.transform);
        clock.gameObject.AddComponent<SpriteRenderer>();
        clock.gameObject.GetComponent<SpriteRenderer>().sprite = ClockSprite;
        clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
        }

        public void Update()
        {
            clock.transform.position = speech.transform.position + Vector3.up * 0.75f;
            clock.transform.rotation = speech.transform.rotation;
        }

        public void Use()
        {
            if (!Enabled)
            {
              ScreenLight.Radius = 0f;
              Enabled = true;
                StartCoroutine(animt());
            ModAPI.CreateParticleEffect("HugeZap", this.transform.position);
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<touch>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<touch>();
          audioSource.PlayOneShot(Stop);
          clock.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (!item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>() && !item.gameObject.GetComponent<IgnoreOHTimestop>())
            {
               item.gameObject.AddComponent<OHTimestopped>();
            }
            }
            }
            else
            {
              Enabled = false;
              StartCoroutine(animt2());
              ModAPI.CreateParticleEffect("HugeZap", this.transform.position);
              audioSource.PlayOneShot(Resume);
              clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<touch>());
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<touch>());
            foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (item.gameObject.GetComponent<OHTimestopped>())
            {
               item.gameObject.GetComponent<OHTimestopped>().Remove();
            }
            }
            }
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
    }
    public class IgnoreTimestop : MonoBehaviour
    {

    }
    public class Timestopped : MonoBehaviour
    {
        public Vector2 velocity;
        public float Length;
        
        public void Start()
        {
            this.velocity = this.gameObject.GetComponent<Rigidbody2D>().velocity;
            StartCoroutine(limbstop());
        }

        public void Update()
        {
      
        }

        public void End()
        {
          Destroy(this.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(this.gameObject.GetComponent<Timestopped>());
        }

        public IEnumerator limbstop() 
        {
          this.gameObject.AddComponent<FreezeBehaviour>();
                yield return new WaitForSeconds(Length);
          Destroy(this.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(this.gameObject.GetComponent<Timestopped>());
                
        }

        public IEnumerator RRRRRRR() 
        {
          this.gameObject.GetComponent<Rigidbody2D>().velocity = this.velocity * 0.00005f;
          this.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 0f;
                yield return new WaitForSeconds(Length);
                this.gameObject.GetComponent<Rigidbody2D>().velocity = this.velocity * 1.5f;
          this.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 1f;
                Destroy(this.gameObject.GetComponent<Timestopped>());
                
        }
    
    }
    public class touch : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && !other.gameObject.GetComponent<stopthbing>() && !other.gameObject.GetComponent<IgnoreTimestop>() && !other.gameObject.GetComponent<Knife>())
          {
          other.gameObject.AddComponent<stopthbing>();
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<stopthbing>();
                          }
          }
          }
        }
    }
}
