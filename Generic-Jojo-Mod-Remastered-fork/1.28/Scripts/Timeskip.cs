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
  public class DoppioDiavolo : MonoBehaviour
  {
    public bool Active = false;
    public AudioSource audioSource;
    public GameObject Canvas;
    public GameObject nameTag;
    public TextMeshPro textComponent;
    public AudioClip speechv = Mod.doppio;
    public bool h = false;
    public int repeat = 25;
      public float Opacity = 1f;
      public GameObject speech;
      public GameObject Aura;
      public GameObject light;
      public GameObject skipthing;

    public void Start()
    {
      Canvas = FindObjectOfType<Canvas>().gameObject;
      audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
                textComponent.color = new Color(1f, 0f, 0f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
    }

    private IEnumerator g()
{
  Global.main.CameraControlBehaviour.CurrentlyFollowing.Clear();
          Global.main.CameraControlBehaviour.CurrentlyFollowing.Add(gameObject.GetComponent<PhysicalBehaviour>());
                    audioSource.PlayOneShot(speechv);
                    yield return new WaitForSeconds(7f);
                    h = false;
                    textComponent.text = "This is a test..";
                    StartCoroutine(namefade());
                    yield return new WaitForSeconds(3f);
                    Aura = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Aura.gameObject.layer = 0;
                        Aura.gameObject.AddComponent<auranim>();
                        Aura.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        Aura.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                        Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 0.4f, 0.3f);
                        Aura.transform.localScale *= 3.2f;
                        Aura.gameObject.name = "aura";
                        Aura.transform.SetParent(transform.root.transform);
                     yield return new WaitForSeconds(1f);
            skipthing = new GameObject("skipthing");
        skipthing.transform.SetParent(transform);
        skipthing.transform.position = transform.position;
        skipthing.gameObject.AddComponent<SpriteRenderer>();
        skipthing.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.SkipSprite;
        skipthing.gameObject.AddComponent<skipthinga>();
        skipthing.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        skipthing.transform.localScale *= 0.5f;
        skipthing.layer = 16;
                    var snow = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(false);
            snow.Fog = true;
            snow.Rain = false;
            snow.Snow = true;
            snow.Floodlights = true;
            MapConfig.Instance.ApplySettings(snow);
            foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                       if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 0.6f, 0.3f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 0.6f, 0.3f);
                            }
                        }
                      }
                    }
                    Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 0.4f, 0.002f);
                    GameObject pillar = GameObject.Instantiate(ModAPI.FindSpawnable("Stone Brick Wall").Prefab);
                    pillar.gameObject.layer = 0;
                    pillar.transform.localScale *= 2.5f;
                    pillar.gameObject.AddComponent<FreezeBehaviour>();
                    pillar.transform.position = transform.position + Vector3.right * 8.2f;
                    pillar.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    h = true;
                    yield return new WaitForSeconds(3f);
                    textComponent.text = "I've accepted this test to stand victorious against my past.";
                    StartCoroutine(namefade());
                    yield return new WaitForSeconds(5f);
                    transform.root.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.sdia);
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite = Mod.sdiah;
                    Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 0.4f, 0.03f);
                    textComponent.text = "A person grows once they are able to defeat their weaker self.";
                    StartCoroutine(namefade());
                    yield return new WaitForSeconds(5f);
  var snow2 = MapConfig.Instance.Settings.ShallowClone();
  transform.root.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.dia);
            snow2.Fog = false;
            h = false;
            snow2.Rain = false;
            snow2.Snow = false;
            snow2.Floodlights = true;
            snow2.Lightning_chance = 0f;
            MapConfig.Instance.ApplySettings(snow2);
            yield return new WaitForSeconds(3f);
            Canvas.SetActive(true);
            foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                      if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.61f, 0.61f, 1f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.61f, 0.61f, 1f);
                            }
                        }
                      }
                    }
            Destroy(pillar);
            transform.root.gameObject.name = "<color=#d9caf2>GJMR <color=white>diavolo";
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (limbs.gameObject.GetComponent<Epitaph>())
                          {
                            Destroy(limbs.gameObject.GetComponent<Epitaph>());
                          }
                          if (limbs.gameObject.GetComponent<DArmSummon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<DArmSummon>());
                          }
                          if (limbs.gameObject.GetComponent<DoppioDiavolo>())
                          {
                            Destroy(limbs.gameObject.GetComponent<DoppioDiavolo>());
                            limbs.gameObject.AddComponent<Summon>();
                            limbs.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>king crimson");
                            limbs.gameObject.GetComponent<Summon>().GeneralColour = Color.red;
                          }
                        }
}

IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.5f);
        }
        }

    public void Use()
    {
      if (!Active)
      {
        Active = true;
        h = true;
        StartCoroutine(g());
      }
    }

    public void Update()
    {
      if (Active && h)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().DesiredWalkingDirection = 1;
      }
      if (Active)
      {
        nameTag.transform.position = speech.transform.position + Vector3.up * 0.5f;
            nameTag.transform.rotation = speech.transform.rotation;
            if (Aura != null)
            {
        Aura.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
          Aura.transform.eulerAngles = new Vector3(0, 0, 0);
            }
      }
    }
  }
    public class Epitaph : MonoBehaviour
    {
        public GameObject speech;
        public GameObject nameTag;
        public TextMeshPro textComponent;
        public bool Enabled = false;
        public GameObject clock;
        public LightSprite ScreenLight;
        public float Length = 10f;
        public AudioClip eTick = Mod.eTick;
        public AudioSource audioSource;
        
        public void Start()
        {
            ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 0f, 0f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 9999999f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
            audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
            speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 4;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = Color.red;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                clock = new GameObject("Clock");
        clock.transform.SetParent(speech.transform);
        clock.gameObject.AddComponent<SpriteRenderer>();
        clock.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
        clock.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.EpitaphSprite;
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
        }

        public IEnumerator Ticke()
        {
          for (float i = 0f; i < Length; i++)
        {
          float g = Length - i;
          textComponent.text = g.ToString();
          audioSource.PlayOneShot(eTick);
          yield return new WaitForSeconds(1f);
        }
        }

        public void stop()
        {
          clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            textComponent.text = " ";
            ModAPI.CreateParticleEffect("HugeZap", this.transform.position);
            ScreenLight.Brightness = 0f;
            foreach (var item in GameObject.FindObjectsOfType<IgnoreTimeSkip>())
            {
              item.gameObject.layer = 9;
              Destroy(item.gameObject.GetComponent<TrailRenderer>());
            }
            foreach (var item in GameObject.FindObjectsOfType<FlowTime>())
            {
              Destroy(item.gameObject.GetComponent<FlowTime>());
              Destroy(item.gameObject.GetComponent<TrailRenderer>());
            }
            Enabled = false;
            Mod.EpitaphTime = false;
            StopAllCoroutines();
        }

        public void Use()
        {
            if (!Enabled)
            {
              Mod.EpitaphTime = true;
                ScreenLight.Brightness = 5f;
                StartCoroutine(RRRRRRR());
                StartCoroutine(Ticke());
            ModAPI.CreateParticleEffect("HugeZap", this.transform.position);
            foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (!item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>() && !item.gameObject.GetComponent<IgnoreTimeSkip>())
            {
               item.gameObject.AddComponent<FlowTime>();
               item.gameObject.GetComponent<FlowTime>().Length = Length;
            }
            }
            }
        }
        public IEnumerator RRRRRRR() 
        {
            this.Enabled = true;
            clock.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            foreach (var item in GameObject.FindObjectsOfType<IgnoreTimeSkip>())
            {
              item.gameObject.layer = 10;
              item.gameObject.AddComponent<TrailRenderer>();
                            item.gameObject.GetComponent<TrailRenderer>().startWidth = 1f;
                            item.gameObject.GetComponent<TrailRenderer>().endWidth = 1f;
                            item.gameObject.GetComponent<TrailRenderer>().time = 3f;
                            item.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 0f, 0f, 0.1f);
                            item.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            item.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
                            item.gameObject.GetComponent<TrailRenderer>().sortingOrder = item.gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
            }
            yield return new WaitForSeconds(Length);
            clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            textComponent.text = " ";
            ModAPI.CreateParticleEffect("HugeZap", this.transform.position);
            ScreenLight.Brightness = 0f;
            foreach (var item in GameObject.FindObjectsOfType<IgnoreTimeSkip>())
            {
              item.gameObject.layer = 9;
              Destroy(item.gameObject.GetComponent<TrailRenderer>());
            }
            this.Enabled = false;
            Mod.EpitaphTime = false;
        }
    }
    public class Skip : MonoBehaviour
    {
      public bool Enabled = false;
      public GameObject Canvas;
      public GameObject skipthing;
      public bool Timea = false;
      public GameObject p = FindObjectOfType<Global>().gameObject;
      public AudioSource audioSource;

      public void Start()
      {
        Canvas = FindObjectOfType<Canvas>().gameObject;
        audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
                var sharp = ModAPI.FindPhysicalProperties("AndroidArmour");
          sharp.Sharp = true;
          sharp.SharpAxes = new[]
          {
                                  new SharpAxis(Vector2.down, 0f, 0.55f, false, true),
                              };
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;
      }

      public void Use()
      {
        if (!Enabled)
        {
          StartCoroutine(RRRRRRR());
          Enabled = true;
          Mod.TimeSkipped = true;
        }
      }

      public void Update()
      {
        if (Timea)
        {
          if (!p.GetComponent<Global>().Paused)
          {
            Time.timeScale = 0.5f;
          }
          foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
            {
              float x1 = gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.6f;
      float y1 = gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.6f;
      Vector2 vel = new Vector2(x1, y1);
      gameObject.GetComponent<Rigidbody2D>().velocity = vel;
            }

        }
      }

      public void stop()
      {
        StopAllCoroutines();
          Timea = false;
            Destroy(skipthing);
        foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                       if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.61f, 0.61f, 1f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.61f, 0.61f, 1f);
                            }
                        }
                      }
                    }
                foreach (var item in GameObject.FindObjectsOfType<IgnoreTimeSkip>())
            {
              Destroy(item.gameObject.GetComponent<TrailRenderer>());
            }
            var snow2 = MapConfig.Instance.Settings.ShallowClone();
            snow2.Snow = false;
            MapConfig.Instance.ApplySettings(snow2);
        Enabled = false;
        Mod.TimeSkipped = false;
      }

      public IEnumerator RRRRRRR() 
        {
          audioSource.PlayOneShot(Mod.terase);
          skipthing = new GameObject("skipthing");
        skipthing.transform.SetParent(transform);
        skipthing.transform.position = transform.position;
        skipthing.gameObject.AddComponent<SpriteRenderer>();
        skipthing.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.SkipSprite;
        skipthing.gameObject.AddComponent<skipthinga>();
        skipthing.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        skipthing.transform.localScale *= 0.5f;
        skipthing.layer = 16;
        yield return new WaitForSeconds(0.06f);
        Timea = true;
        foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                      if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 0.6f, 0.3f);
                            }
                    }
                    else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 0.6f, 0.3f);
                            }
                        }
                      }
                    }
                foreach (var item in GameObject.FindObjectsOfType<IgnoreTimeSkip>())
            {
              item.gameObject.AddComponent<TrailRenderer>();
                            item.gameObject.GetComponent<TrailRenderer>().startWidth = 1f;
                            item.gameObject.GetComponent<TrailRenderer>().endWidth = 1f;
                            item.gameObject.GetComponent<TrailRenderer>().time = 2f;
                            item.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 0f, 0f, 0.1f);
                            item.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            item.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
                            item.gameObject.GetComponent<TrailRenderer>().sortingOrder = item.gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
            }
            var snow = MapConfig.Instance.Settings.ShallowClone();
            snow.Snow = true;
            MapConfig.Instance.ApplySettings(snow);
            yield return new WaitForSeconds(14f);
            Timea = false;
            Destroy(skipthing);
            skipthing = new GameObject("skipthing");
        skipthing.transform.SetParent(transform);
        skipthing.transform.position = transform.position;
        skipthing.gameObject.AddComponent<SpriteRenderer>();
        skipthing.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.SkipSprite;
        skipthing.gameObject.AddComponent<skipthinga>();
        skipthing.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        skipthing.transform.localScale *= 0.5f;
        skipthing.layer = 16;
        foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                      if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.61f, 0.61f, 1f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.61f, 0.61f, 1f);
                            }
                        }
                      }
                    }
                foreach (var item in GameObject.FindObjectsOfType<IgnoreTimeSkip>())
            {
              Destroy(item.gameObject.GetComponent<TrailRenderer>());
            }
            var snow2 = MapConfig.Instance.Settings.ShallowClone();
            snow2.Snow = false;
            MapConfig.Instance.ApplySettings(snow2);
        Enabled = false;
        Mod.TimeSkipped = false;
        audioSource.PlayOneShot(Mod.tres);
        yield return new WaitForSeconds(4f);
        Destroy(skipthing);
        }
    }
    public class skipthinga : MonoBehaviour
    {
      public void Update()
      {
       transform.position = transform.position + Vector3.right * 0.1f;
      }
    }
    public class IgnoreTimeSkip : MonoBehaviour
    {

    }
    public class FlowTime : MonoBehaviour
    {
        public Vector2 spot;
        public Vector2 rotation;
        public Vector2 velocity;
        public float Length;
        
        public void Start()
        {
            this.spot = this.gameObject.transform.position;

            this.velocity = this.gameObject.GetComponent<Rigidbody2D>().velocity;
            var trailrenderer = this.gameObject.AddComponent<TrailRenderer>();
                            trailrenderer.startWidth = 0.1f;
                            trailrenderer.endWidth = 0.05f;
                            trailrenderer.time = 10f;
                            trailrenderer.startColor = Color.clear;
                            trailrenderer.endColor = Color.clear;
                            trailrenderer.material = ModAPI.FindMaterial("VeryBright");
                            trailrenderer.sortingOrder = this.gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
            StartCoroutine(RRRRRRR());
        }

        public IEnumerator RRRRRRR() 
        {
            Vector3 eulerRotation = this.transform.rotation.eulerAngles;
            Quaternion quaternionRotation = Quaternion.Euler(eulerRotation);
            this.gameObject.GetComponent<TrailRenderer>().startColor = new Color32(100, 0, 0, 100);
                this.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                yield return new WaitForSeconds(Length);
                this.gameObject.transform.position = this.spot;
                this.gameObject.GetComponent<Rigidbody2D>().velocity = this.velocity;
            this.gameObject.GetComponent<TrailRenderer>().startColor = Color.clear;
                this.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                this.transform.rotation = quaternionRotation;
                if (gameObject.GetComponent<LimbBehaviour>())
                {
                  gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                }
                Destroy(this.gameObject.GetComponent<FlowTime>());
                Destroy(this.gameObject.GetComponent<TrailRenderer>());
        }
    }
}
